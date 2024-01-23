using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using SupplyChainApplication.Shared.MainModel.PurchaseImport;
using SupplyChainApplication.Shared.DbModel;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;
using SupplyChainApplication.Shared.MainModel.Stream;
using SupplyChainApplication.Shared.MainModel;
using ClosedXML.Excel;
using static SupplyChainApplication.Client.Pages.PurchaseImportPages.Merchandise.UploadPI;
using SupplyChainApplication.Shared.MainModel.Login;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;

namespace SupplyChainApplication.Client.Pages.PurchaseImportPages.InventoryControl
{
    public partial class UploadPurchase : ComponentBase
    {
        IBrowserFile FileImport;

        private string alertMessage = "";
        public List<ImportDetail> ResultDetail = new List<ImportDetail>();
        private ImportHeader ResultHeader = new ImportHeader();

        ImportHeader Header = new ImportHeader();
        List<ImportDetail> TmpDetail = new List<ImportDetail>();
        List<ImportHeader> TmpdataHeader = new List<ImportHeader>();

        HttpClient http;
        private bool isModalVisible = false;
        private bool isConfirmButtonClicked = false;
        private bool userChoice;
        int maxFileSize = 5242880;

        private Guid inputFileId = Guid.NewGuid();
        private bool isLoading = false;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            isLoading = false;
        }

        public async Task OnInputFileChange(InputFileChangeEventArgs e)
        {
            isLoading = true;
            alertMessage = null;
            ResultDetail.Clear();
            ResultHeader = new ImportHeader();
            try
            {

                var FileExist = await PurchaseImportServices.GetImportFile(e.File.Name, loginService.activeUser.token);
                if (FileExist.Data == null)
                {
                    if (e.File != null && e.File.Size > 5242880)
                    {
                        alertMessage = "Maximum File Size 5Mb !";
                    }
                    else
                    {
                        Regex regex = new Regex(".+\\.xlsx", RegexOptions.Compiled);
                        if (!regex.IsMatch(e.File.Name))
                        {
                            alertMessage = "Only Excel File !";
                        }
                        else
                        {
                            await SplitExcel(e.File);

                        }

                        var SiteCateVendBy = TmpdataHeader.GroupBy(p => new { p.IdSite, p.IdCategory, p.IdVendor, p.PlanETA });

                        if (SiteCateVendBy.Count() == 1)
                        {
                            FileImport = e.File;
                            ResultDetail = TmpDetail;

                            var firstGroup = SiteCateVendBy.First();
                            var idSite = firstGroup.Key.IdSite;
                            var idCategory = firstGroup.Key.IdCategory;
                            var idVendor = firstGroup.Key.IdVendor;
                            var siteName = TmpdataHeader.FirstOrDefault(p => p.SiteName != null)?.SiteName;
                            var categoryName = TmpdataHeader.FirstOrDefault(p => p.CategoryName != null)?.CategoryName;
                            var VendorName = TmpdataHeader.FirstOrDefault(p => p.VendorName != null)?.VendorName;
                            var PlanETA = TmpdataHeader.FirstOrDefault(p => p.PlanETA != null)?.PlanETA;

                            ResultHeader.IdVendor = idVendor;
                            ResultHeader.IdSite = Convert.ToInt32(idSite);
                            ResultHeader.IdCategory = idCategory;
                            ResultHeader.Status = 1;
                            ResultHeader.CreateDate = DateTime.Now;
                            ResultHeader.CreateBy = loginService.activeUser.userName;
                            ResultHeader.SiteName = siteName;
                            ResultHeader.CategoryName = categoryName;
                            ResultHeader.VendorName = VendorName;
                            ResultHeader.PlanETA = PlanETA;
                        }
                        else
                        {
                            alertMessage = "Site, vendor, category, and Plan ETA must be equal..!";
                        }
                    }
                }
                else
                {
                    alertMessage = "File " + e.File.Name + " already exist..!";
                }

            }
            catch (Exception ex)
            {
                alertMessage =  ex.Message.ToString();
            }
            isLoading = false;
        }

        private async Task GetPriv()
        {
            try
            {
                if (!loginService.activeUser.userPrivileges.IsNullOrEmpty())
                {
                    loginService.activeUser.userPrivileges.Clear();
                }


                if (sessionStorage.ContainKey("PagePrivileges"))
                    sessionStorage.RemoveItem("PagePrivileges");

                string tkn = sessionStorage.GetItem<string>("token");

                if (sessionStorage.ContainKey("userName"))
                {
                    int moduleid = 0;
                    if (loginService.moduleList.Count != 0)
                    {
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/UploadPurchase")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/UploadPurchase")).moduleId);
                            }
                        }
                    }

                    privilegeDataParam.moduleId = moduleid;
                    privilegeDataParam.UserName = sessionStorage.GetItem<string>("userName");
                    privilegeDataParam.userLocationParam = new();
                    privilegeDataParam.userLocationParam.SessionId = sessionStorage.GetItem<string>("SessionId");
                    privilegeDataParam.userLocationParam.MacAddress = "";
                    privilegeDataParam.userLocationParam.IpClient = "";
                    privilegeDataParam.userLocationParam.ApplicationId = Convert.ToInt32(sessionStorage.GetItem<string>("AppV"));
                    privilegeDataParam.userLocationParam.LocationId = sessionStorage.GetItem<string>("CompLoc").Split("_")[1];
                    privilegeDataParam.userLocationParam.Name = sessionStorage.GetItem<string>("userName");
                    privilegeDataParam.userLocationParam.CompanyId = Convert.ToInt32(sessionStorage.GetItem<string>("CompLoc").Split("_")[0]);
                    privilegeDataParam.userLocationParam.PageIndex = 1;
                    privilegeDataParam.userLocationParam.PageSize = 100;
                    privilegeDataParam.privileges = new();
                }

                var res = await loginService.frameworkApiFacadePrivilege(privilegeDataParam, tkn);

                userPriv.Clear();

                if (res.isSuccess)
                {
                    if (res.Data.privileges.Any())
                    {
                        foreach (var priv in res.Data.privileges)
                        {
                            userPriv.Add(priv.privilegeId);
                        }
                    }

                    sessionStorage.SetItem("PagePrivileges", userPriv);

                    loginService.activeUser.userPrivileges = userPriv;
                    sessionStorage.RemoveItem("ModuleId");

                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
            }
            StateHasChanged();
        }

        private async Task UploadFile()
        {
            isLoading = true;
            try
            {
                QueryModel<ImportData> Import = new QueryModel<ImportData>();
                Import.Data = new ImportData();

                if (ResultDetail.Count != 0)
                {

                    var datafile = FileImport.OpenReadStream(maxFileSize);
                    var fileBytes = new byte[datafile.Length];
                    await datafile.ReadAsync(fileBytes, 0, (int)fileBytes.Length);

                    Import.Data.ImportDetail = ResultDetail;
                    Import.Data.ImportHeaders = ResultHeader;
                    Import.Data.Stream.fileContent = fileBytes;
                    Import.Data.Stream.fileSize = FileImport.Size;
                    Import.Data.Stream.fileName = FileImport.Name;
                    Import.Data.Stream.fileType = FileImport.ContentType;
                    Import.userEmail = loginService.activeUser.userName;
                    Import.userAction = "I";
                    Import.userActionDate = DateTime.Now;
                    var result = await PurchaseImportServices.InsImport(Import, loginService.activeUser.token);
                    if (result.isSuccess == true)
                    {
                        navigate.NavigateTo("/OutstandingTask");
                        StateHasChanged();
                    }
                    else
                    {
                        alertMessage = result.ErrorMessage;
                        ResultDetail.Clear();
                        ResultHeader = new ImportHeader();
                        StateHasChanged();
                    }
                }
                else
                {
                    alertMessage = "Data null..!!";
                }
            }
            catch (Exception ex)
            { 
                 alertMessage = ex.Message.ToString();
            }
            isLoading = false;
        }

        private void Clear()
        {
            isLoading = true;
            ResultDetail.Clear();
            ResultHeader = new ImportHeader();
            TmpDetail.Clear();
            TmpdataHeader.Clear();
            alertMessage = null;
            inputFileId = Guid.NewGuid();
            isLoading = false;
            StateHasChanged();
        }

        private async Task SplitCSV(string input)
        {
            ImportDetail Detail = new ImportDetail();
            ImportHeader Headerdata = new ImportHeader();
            ResultModel<decimal> Cubage = new ResultModel<decimal>();

            try
            {
                string[] tmp = input.Split(';');
                if (tmp[6].ToString() != "SAMPLE")
                {
                    Cubage = await PurchaseImportServices.GetItemCubage(tmp[6].ToString(), loginService.activeUser.token);
                }
     

                if (tmp.Length != 0)
                {
                    //list.NoFile = tmp[0].ToString();
                    Headerdata.IdSite = Convert.ToInt32(tmp[1]);
                    Headerdata.SiteName = tmp[2].ToString();
                    Headerdata.IdCategory = tmp[3].ToString();
                    Headerdata.CategoryName = tmp[4].ToString();
                    Detail.ItemMasterBrand = tmp[5].ToString();
                    Detail.IdItem = tmp[6].ToString();
                    Detail.ItemName = tmp[7].ToString();
                    Detail.UOM = tmp[8].ToString();
                    Headerdata.IdVendor = tmp[9].ToString();
                    Headerdata.VendorName = tmp[10].ToString();
                    Detail.QtyPO = IsIntegerVal(tmp[11].ToString());
                    Detail.MaxStock = IsIntegerVal(tmp[12].ToString());
                    Detail.StockOnHand = IsIntegerVal(tmp[13].ToString());
                    Detail.OutstandingPO = IsIntegerVal(tmp[14].ToString());
                    Detail.OutstandingTR = IsIntegerVal(tmp[15].ToString());
                    Detail.OutstandingTO = IsIntegerVal(tmp[16].ToString());
                    Headerdata.PlanETA = tmp[18].ToString();
                    Detail.Cubage = IsDecimal(Cubage.Data.ToString());
                }
                TmpDetail.Add(Detail);
                TmpdataHeader.Add(Headerdata);
            }
            catch (Exception)
            {
                alertMessage = "Format Data Failed..!!";
                throw;
            }
        }

        private async Task SplitExcel(IBrowserFile file)
        {
            ImportDetail Detail = new ImportDetail();
            ImportHeader Headerdata = new ImportHeader();
            ResultModel<decimal> Cubage = new ResultModel<decimal>();




            int tmpVal = 1;
            try
            {
                var buffer = new byte[file.Size];
                await file.OpenReadStream().ReadAsync(buffer);

                using (var ms = new MemoryStream(buffer))
                {
                    var loadOptions = new ClosedXML.Excel.LoadOptions
                    {
                        GraphicEngine = NoGraphicsEngine.Instance
                    };

                    using (var workbook = new XLWorkbook(ms, loadOptions))
                    {
                        var worksheet = workbook.Worksheet(1);
                        while (true)
                        {
                            tmpVal++;

                            Detail = new ImportDetail();
                            Headerdata = new ImportHeader();


                            if (worksheet.Cell("A" + tmpVal).Value.ToString() != "")
                            {

                                if (worksheet.Cell("F" + tmpVal).Value.ToString() != "SAMPLE")
                                {
                                    Cubage = await PurchaseImportServices.GetItemCubage(worksheet.Cell("F" + tmpVal).Value.ToString(), loginService.activeUser.token);
                                }

                                Headerdata.IdSite = Convert.ToInt32(worksheet.Cell("A" + tmpVal).Value.ToString());
                                Headerdata.SiteName = worksheet.Cell("B" + tmpVal).Value.ToString();
                                Headerdata.IdCategory = worksheet.Cell("C" + tmpVal).Value.ToString();
                                Headerdata.CategoryName = worksheet.Cell("D" + tmpVal).Value.ToString();
                                Detail.ItemMasterBrand = worksheet.Cell("E" + tmpVal).Value.ToString();
                                Detail.IdItem = worksheet.Cell("F" + tmpVal).Value.ToString();
                                Detail.ItemName = worksheet.Cell("G" + tmpVal).Value.ToString();
                                Detail.UOM = worksheet.Cell("H" + tmpVal).Value.ToString();
                                Headerdata.IdVendor = worksheet.Cell("I" + tmpVal).Value.ToString();
                                Headerdata.VendorName = worksheet.Cell("J" + tmpVal).Value.ToString();
                                Detail.QtyPO = IsIntegerVal(worksheet.Cell("K" + tmpVal).Value.ToString());
                                Detail.MaxStock = IsIntegerVal(worksheet.Cell("L" + tmpVal).Value.ToString());
                                Detail.StockOnHand = IsIntegerVal(worksheet.Cell("M" + tmpVal).Value.ToString());
                                Detail.OutstandingPO = IsIntegerVal(worksheet.Cell("N" + tmpVal).Value.ToString());
                                Detail.OutstandingTR = IsIntegerVal(worksheet.Cell("O" + tmpVal).Value.ToString());
                                Detail.OutstandingTO = IsIntegerVal(worksheet.Cell("P" + tmpVal).Value.ToString());
                                Headerdata.PlanETA = worksheet.Cell("Q" + tmpVal).Value.ToString();
                                Detail.Cubage = IsDecimal(Cubage.Data.ToString());

                                TmpDetail.Add(Detail);
                                TmpdataHeader.Add(Headerdata);

                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
                throw;
            }
        }

        private int IsIntegerVal(string val)
        {
            int Result = 0;
            int number;
            bool IsInt = int.TryParse(val, out number);

            if (IsInt)
            {
                Result = Convert.ToInt32(val);
            }
            return Result;

        }

        private decimal IsDecimal(string val)
        {
            decimal Result = 0;
            decimal number;
            bool IsInt = decimal.TryParse(val, out number);

            if (IsInt)
            {
                Result = Convert.ToDecimal(val);
            }
            return Result;

        }

        private async Task HandleUserChoiceAsync(bool choice)
        {
            userChoice = choice;

            if (userChoice == true && isConfirmButtonClicked == true)
            {
                await UploadFile();
            }

            isModalVisible = false;
            StateHasChanged();

        }

        private void ApproveHeaderAsync()
        {
            isConfirmButtonClicked = true;
            isModalVisible = true;
            StateHasChanged();
        }



    }
}