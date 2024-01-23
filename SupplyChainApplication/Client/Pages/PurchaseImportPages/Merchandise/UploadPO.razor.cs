using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using SupplyChainApplication.Shared.MainModel.PurchaseImport;
using SupplyChainApplication.Shared.DbModel;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;
using SupplyChainApplication.Shared.MainModel.Stream;
using SupplyChainApplication.Shared.MainModel;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Globalization;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Charts;
using ClosedXML.Excel;
using static SupplyChainApplication.Client.Pages.PurchaseImportPages.Merchandise.UploadPI;
using DocumentFormat.OpenXml.Spreadsheet;
using SupplyChainApplication.Shared.MainModel.Login;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;

namespace SupplyChainApplication.Client.Pages.PurchaseImportPages.Merchandise
{
    public partial class UploadPO : ComponentBase
    {
        IBrowserFile FileImportPO;
        IBrowserFile FileAdditional1;
        IBrowserFile FileAdditional2;

        private string alertMessage = "";
        public List<ImportDetailPO> ResultDetail = new List<ImportDetailPO>();
        public List<ImportDetailPOGL> ResultDetailGL = new List<ImportDetailPOGL>();
        private ImportHeaderPO ResultHeader = new ImportHeaderPO();

        ImportHeader Header = new ImportHeader();
        List<ImportDetailPO> TmpDetail = new List<ImportDetailPO>();
        List<ImportDetailPOGL> TmpDetailGL = new List<ImportDetailPOGL>();
        List<ImportHeaderPO> TmpdataHeader = new List<ImportHeaderPO>();
        string IdCode = string.Empty;
        string InvoiceNumber = string.Empty;

        HttpClient http;
        private bool isModalVisible = false;
        private bool isConfirmButtonClicked = false;
        private bool userChoice;
        int maxFileSize = 5242880;
        private bool isLoading = false;

        private Guid inputFileId1 = Guid.NewGuid();
        private Guid inputFileId2 = Guid.NewGuid();
        private Guid inputFileId3 = Guid.NewGuid();

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/UploadPO")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/UploadPO")).moduleId);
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

        public async Task OnInputFileChange(InputFileChangeEventArgs e)
        {
            isLoading = true;
            alertMessage = "";
            ResultDetail.Clear();
            ResultDetailGL.Clear();
            ResultHeader = new ImportHeaderPO();
            try
            {

                var FileExist = await PurchaseImportServices.GetImportPOFile(e.File.Name, loginService.activeUser.token);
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
                             await SplitCSV(e.File);
                        }
                        var SiteCateVendBy = TmpdataHeader.GroupBy(p => new { p.IdVendor, p.IdSite, p.InvoiceNumber, p.IdCode, p.PODate, p.PONumber });

                        if (SiteCateVendBy.Count() == 1)
                        {
                            FileImportPO = e.File;
                            ResultDetail = TmpDetail;
                            ResultDetailGL = TmpDetailGL;

                            var firstGroup = SiteCateVendBy.First();
                            var IdVendor = firstGroup.Key.IdVendor;
                            var idSite = firstGroup.Key.IdSite;                          
                            var PONumber = TmpdataHeader.FirstOrDefault(p => p.PONumber != null)?.PONumber;
                            var IdCode = TmpdataHeader.FirstOrDefault(p => p.IdCode != null)?.IdCode;
                            var InvoiceNumber = TmpdataHeader.FirstOrDefault(p => p.InvoiceNumber != null)?.InvoiceNumber;
                            var PODate = TmpdataHeader.FirstOrDefault(p => p.PODate != null).PODate;
                            var Kurs = TmpdataHeader.FirstOrDefault(p => p.Kurs != null).Kurs;
                            var VendorName = TmpdataHeader.FirstOrDefault(p => p.VendorName != null)?.VendorName;

                            ResultHeader.IdVendor = IdVendor;
                            ResultHeader.PONumber = PONumber;
                            ResultHeader.IdSite = Convert.ToInt32(idSite);
                            ResultHeader.IdCode = IdCode;
                            ResultHeader.InvoiceNumber = InvoiceNumber;
                            ResultHeader.PODate = PODate;
                            ResultHeader.Kurs = Kurs;
                            ResultHeader.VendorName = VendorName;

                            //var idSite = firstGroup.Key.IdSite;
                            //var siteName = TmpdataHeader.FirstOrDefault(p => p.SiteName != null)?.SiteName;
                            //var categoryName = TmpdataHeader.FirstOrDefault(p => p.CategoryName != null)?.CategoryName;
                            //var SubcategoryName = TmpdataHeader.FirstOrDefault(p => p.SubCategoryName != null)?.SubCategoryName;
                            //var FunctionName = TmpdataHeader.FirstOrDefault(p => p.FunctionName != null)?.FunctionName;
                            //var SubFunctionName = TmpdataHeader.FirstOrDefault(p => p.SubFunctionName != null)?.SubFunctionName;
                            //var MasterBrandName = TmpdataHeader.FirstOrDefault(p => p.MasterbrandName != null)?.MasterbrandName;
                            //var BrandName = TmpdataHeader.FirstOrDefault(p => p.BrandName != null)?.BrandName;
                            //var IdVendor = firstGroup.Key.IdVendor;
                            //var VendorName = TmpdataHeader.FirstOrDefault(p => p.VendorName != null)?.VendorName;
                            //var PONumber = TmpdataHeader.FirstOrDefault(p => p.PONumber != null)?.PONumber;
                            //var PODate = TmpdataHeader.FirstOrDefault(p => p.PODate != null).PODate;
                            //var LeadTimeSupplier = TmpdataHeader.FirstOrDefault(p => p.LeadTimeSupplier != null)?.LeadTimeSupplier;
                            //var LeadTimeTolerance = TmpdataHeader.FirstOrDefault(p => p.LeadTimeTolerance != null)?.LeadTimeTolerance;
                            //var AgedPO = TmpdataHeader.FirstOrDefault(p => p.AgedPO != 0).AgedPO;
                            //var IdCode = TmpdataHeader.FirstOrDefault(p => p.IdCode != null)?.IdCode;
                            //var InvoiceNumber = TmpdataHeader.FirstOrDefault(p => p.InvoiceNumber != null)?.InvoiceNumber;

                            //ResultHeader.IdSite = Convert.ToInt32(idSite);
                            //ResultHeader.SiteName = siteName;
                            //ResultHeader.CategoryName = categoryName;
                            //ResultHeader.SubCategoryName = SubcategoryName;
                            //ResultHeader.FunctionName = FunctionName;
                            //ResultHeader.SubFunctionName = SubFunctionName;
                            //ResultHeader.MasterbrandName = MasterBrandName;
                            //ResultHeader.BrandName = BrandName;
                            //ResultHeader.IdVendor = IdVendor;
                            //ResultHeader.VendorName = VendorName;
                            //ResultHeader.PONumber = PONumber;
                            //ResultHeader.PODate = PODate;
                            //ResultHeader.LeadTimeSupplier = LeadTimeSupplier;
                            //ResultHeader.LeadTimeTolerance = LeadTimeTolerance;
                            //ResultHeader.AgedPO = AgedPO;
                            //ResultHeader.IdCode = IdCode;
                            //ResultHeader.InvoiceNumber = InvoiceNumber;
                        }
                        else
                        {
                            alertMessage = "Site, vendor, InvoiceNumber, PONumber and IdCode must be equal..!";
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
                ex.Message.ToString();
            }
            isLoading = false;
        }

        public async Task OnInputFileAdditional1(InputFileChangeEventArgs e)
        {
            isLoading = true;
            alertMessage = "";
            try
            {
                var FileExist = await PurchaseImportServices.GetImportPOFile(e.File.Name, loginService.activeUser.token);
                if (FileExist.Data == null)
                {
                    if (e.File != null && e.File.Size > 5242880)
                    {
                        alertMessage = "Maximum File Size 5Mb !";
                    }
                    else
                    {
                        Regex regex = new Regex(".+\\.pdf", RegexOptions.Compiled);
                        if (!regex.IsMatch(e.File.Name))
                        {
                            alertMessage = "Only PDF File !";
                        }
                        else
                        {
                            FileAdditional1 = e.File;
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
                ex.Message.ToString();
            }
            isLoading = false;
        }

        public async Task OnInputFileAdditional2(InputFileChangeEventArgs e)
        {
            isLoading = true;
            alertMessage = "";
            try
            {
                var FileExist = await PurchaseImportServices.GetImportPOFile(e.File.Name, loginService.activeUser.token);
                if (FileExist.Data == null)
                {
                    if (e.File != null && e.File.Size > 5242880)
                    {
                        alertMessage = "Maximum File Size 5Mb !";
                    }
                    else
                    {
                        Regex regex = new Regex(".+\\.pdf", RegexOptions.Compiled);
                        if (!regex.IsMatch(e.File.Name))
                        {
                            alertMessage = "Only PDF File !";
                        }
                        else
                        {
                            FileAdditional2 = e.File;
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
                ex.Message.ToString();
            }
            isLoading = false;
        }

        private async Task UploadFile()
        {
            isLoading = true;
            try
            {
                if (FileImportPO != null && FileAdditional1 != null && FileAdditional2 != null && ResultDetail.Count != 0 && ResultHeader != null)
                {
                    if (FileImportPO.Name == FileAdditional1.Name || FileAdditional1.Name == FileAdditional2.Name || FileImportPO.Name == FileAdditional2.Name)
                    {
                        alertMessage = "The file names cannot be the same..!";
                    }
                    else
                    {
                        var datafilePO = FileImportPO.OpenReadStream(maxFileSize);
                        var fileBytesPO = new byte[datafilePO.Length];
                        await datafilePO.ReadAsync(fileBytesPO, 0, (int)fileBytesPO.Length);


                        var datafileAdd1 = FileAdditional1.OpenReadStream(maxFileSize);
                        var fileBytesAdd1 = new byte[datafileAdd1.Length];
                        await datafileAdd1.ReadAsync(fileBytesAdd1, 0, (int)fileBytesAdd1.Length);

                        var datafileAdd2 = FileAdditional2.OpenReadStream(maxFileSize);
                        var fileBytesAdd2 = new byte[datafileAdd2.Length];
                        await datafileAdd2.ReadAsync(fileBytesAdd2, 0, (int)fileBytesAdd2.Length);

                        QueryModel<ImportDataPO> Import = new QueryModel<ImportDataPO>();
                        Import.Data = new ImportDataPO();


                        Import.Data.ImportDetailPO = ResultDetail;
                        Import.Data.ImportDetailPOGL = ResultDetailGL;
                        Import.Data.ImportHeadersPO = ResultHeader;

                        Import.Data.Stream1.fileContent = fileBytesPO;
                        Import.Data.Stream1.fileSize = FileImportPO.Size;
                        Import.Data.Stream1.fileName = FileImportPO.Name;
                        Import.Data.Stream1.fileType = FileImportPO.ContentType;

                        Import.Data.Stream2.fileContent = fileBytesAdd1;
                        Import.Data.Stream2.fileSize = FileAdditional1.Size;
                        Import.Data.Stream2.fileName = FileAdditional1.Name;
                        Import.Data.Stream2.fileType = FileAdditional1.ContentType;

                        Import.Data.Stream3.fileContent = fileBytesAdd2;
                        Import.Data.Stream3.fileSize = FileAdditional2.Size;
                        Import.Data.Stream3.fileName = FileAdditional2.Name;
                        Import.Data.Stream3.fileType = FileAdditional2.ContentType;

                        Import.userEmail = loginService.activeUser.userName;
                        Import.userAction = "I";
                        Import.userActionDate = DateTime.Now;
                        var result = await PurchaseImportServices.InsImportPO(Import, loginService.activeUser.token);
                        if (result.isSuccess == true)
                        {
                            navigate.NavigateTo("/OutstandingMerchandise");
                            StateHasChanged();
                        }
                        else
                        {
                            alertMessage = result.ErrorMessage;
                            //ResultDetail.Clear();
                            //ResultHeader = new ImportHeaderPO();
                            StateHasChanged();
                        }
                    }

                }
                else
                {
                    alertMessage = "Data null. Please check data..!!";
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private void Clear()
        {
            isLoading = true;
            ResultDetail.Clear();
            ResultDetailGL.Clear();
            ResultHeader = new ImportHeaderPO();
            TmpDetail.Clear();
            TmpDetailGL.Clear();
            TmpdataHeader.Clear();
            alertMessage = "";
            inputFileId1 = Guid.NewGuid();
            inputFileId2 = Guid.NewGuid();
            inputFileId3 = Guid.NewGuid();
            isLoading = false;
            StateHasChanged();
        }

        //private async Task SplitCSV(string input)
        //{
        //    ImportDetailPO Detail = new ImportDetailPO();
        //    ImportHeaderPO Headerdata = new ImportHeaderPO();
        //    ImportDetailPOGL DetailGL = new ImportDetailPOGL();


        //    try
        //    {
        //        input = input.Trim();

        //        if (input.Contains("UserID") == false && input.Contains("Purchase Detail PO Import") == false && input.Contains("Date") == false && input.Contains("No_,Performa_Invoice_No_") == false && input != string.Empty)
        //        {
        //            string[] parts = Regex.Split(input, @",(?=(?:[^""]*""[^""]*"")*[^""]*$)");
        //            if (parts.Length != 0)
        //            {
        //                if (parts.All(string.IsNullOrEmpty) == false)
        //                {
        //                    if (parts[3].ToString() == "Item")
        //                    {
        //                        Headerdata.IdVendor = "SP00001285";
        //                        Headerdata.VendorName = "YOTO IMPORT & EXPORT CO.LTD";
        //                        Headerdata.PODate = IsDatetime("2023-08-08");
        //                        //Headerdata.VendorName = parts[1].ToString().Replace(",", "").Replace("\"", "");
        //                        Headerdata.IdSite = IsIntegerVal(parts[7].ToString().Replace(",", "").Replace("\"", ""));
        //                        Headerdata.PONumber = parts[0].ToString().Replace(",", "").Replace("\"", "");
        //                        //Headerdata.PODate = IsDatetime(parts[2].ToString().Replace(",", "").Replace("\"", ""));
        //                        Headerdata.InvoiceNumber = parts[1].ToString().Replace(",", "").Replace("\"", "");
        //                        Headerdata.IdCode = (getIdCode(parts[15].ToString().Replace(",", "").Replace("\"", "")));
        //                        Headerdata.Kurs = IsIntegerVal(parts[11].ToString().Replace(",", "").Replace("\"", ""));

        //                        if (parts[4].ToString().Replace(",", "").Replace("\"", "").Length <= 10)
        //                        {
        //                            Detail.IdItem = "0" + parts[4].ToString().Replace(",", "").Replace("\"", "");
        //                        }
        //                        else
        //                        {
        //                            Detail.IdItem = parts[4].ToString().Replace(",", "").Replace("\"", "");
        //                        }


        //                        Detail.ItemName = parts[5].ToString().Replace(",", "").Replace("\"", "");
        //                        Detail.Qty = IsIntegerVal(parts[6].ToString().Replace(",", "").Replace("\"", ""));
        //                        Detail.UOM = parts[8].ToString().Replace(",", "").Replace("\"", "");
        //                        Detail.UnitPrice = IsDecimal(parts[9].ToString().Replace(",", "").Replace("\"", ""));
        //                        Detail.Amount = IsDecimal(parts[10].ToString().Replace(",", "").Replace("\"", ""));
        //                        Detail.DirectUnitCost = IsDecimal(parts[12].ToString().Replace(",", "").Replace("\"", ""));
        //                        Detail.VAT = parts[13].ToString().Replace(",", "").Replace("\"", "");
        //                        Detail.AmountExclVAT = IsDecimal(parts[14].ToString().Replace(",", "").Replace("\"", ""));

        //                        TmpDetail.Add(Detail);
        //                        TmpdataHeader.Add(Headerdata);
        //                    }
        //                    else
        //                    {
        //                        Headerdata.IdVendor = "SP00001285";
        //                        Headerdata.VendorName = "YOTO IMPORT & EXPORT CO.LTD";
        //                        Headerdata.PODate = IsDatetime("2023-08-08");
        //                        Headerdata.IdSite = IsIntegerVal(parts[7].ToString().Replace(",", "").Replace("\"", ""));
        //                        Headerdata.PONumber = parts[0].ToString().Replace(",", "").Replace("\"", "");
        //                        Headerdata.InvoiceNumber = parts[1].ToString().Replace(",", "").Replace("\"", "");
        //                        Headerdata.IdCode = (getIdCode(parts[15].ToString().Replace(",", "").Replace("\"", "")));
        //                        Headerdata.Kurs = IsIntegerVal(parts[11].ToString().Replace(",", "").Replace("\"", ""));

        //                        DetailGL.Type = parts[3].ToString().Replace(",", "").Replace("\"", "");
        //                        DetailGL.IdItem = parts[4].ToString().Replace(",", "").Replace("\"", "");
        //                        DetailGL.ItemName = parts[5].ToString().Replace(",", "").Replace("\"", "");
        //                        DetailGL.Qty = IsIntegerVal(parts[6].ToString().Replace(",", "").Replace("\"", ""));
        //                        DetailGL.UnitPrice = IsDecimal(parts[9].ToString().Replace(",", "").Replace("\"", ""));
        //                        DetailGL.Amount = IsDecimal(parts[10].ToString().Replace(",", "").Replace("\"", ""));
        //                        DetailGL.DirectUnitCost = IsDecimal(parts[12].ToString().Replace(",", "").Replace("\"", ""));
        //                        DetailGL.VAT = parts[13].ToString().Replace(",", "").Replace("\"", "");
        //                        DetailGL.AmountExclVAT = IsDecimal(parts[14].ToString().Replace(",", "").Replace("\"", ""));

        //                        TmpDetailGL.Add(DetailGL);
        //                        TmpdataHeader.Add(Headerdata);
        //                    }


        //                }
        //            }  
        //        }

        //    }
        //    catch (Exception)
        //    {
        //        alertMessage = "Format Data Failed..!!";
        //        throw;
        //    }
        //}

        private async Task SplitCSV(IBrowserFile file)
        {
            ImportDetailPO Detail = new ImportDetailPO();
            ImportHeaderPO Headerdata = new ImportHeaderPO();
            ImportDetailPOGL DetailGL = new ImportDetailPOGL();


 

            int tmpVal = 5;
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

                            Detail = new ImportDetailPO();
                            Headerdata = new ImportHeaderPO();
                            DetailGL = new ImportDetailPOGL();

                            if (worksheet.Cell("A" + tmpVal).Value.ToString() != "")
                            {
                                Headerdata.IdVendor = worksheet.Cell("A" + tmpVal).Value.ToString();
                                Headerdata.VendorName = worksheet.Cell("B" + tmpVal).Value.ToString();
                                Headerdata.PODate = IsDatetime(worksheet.Cell("C" + tmpVal).Value.ToString());

                                Headerdata.PONumber = worksheet.Cell("D" + tmpVal).Value.ToString();
                                Headerdata.InvoiceNumber = worksheet.Cell("E" + tmpVal).Value.ToString();

                                if (worksheet.Cell("G" + tmpVal).Value.ToString() == "Item")
                                {
                                    Detail.IdItem = worksheet.Cell("H" + tmpVal).Value.ToString();
                                    Detail.ItemName = worksheet.Cell("I" + tmpVal).Value.ToString();
                                    Detail.Qty = IsDecimal(worksheet.Cell("J" + tmpVal).Value.ToString());
                                    Headerdata.IdSite = IsIntegerVal(worksheet.Cell("K" + tmpVal).Value.ToString());
                                    Detail.UOM = worksheet.Cell("L" + tmpVal).Value.ToString();
                                    Detail.UnitPrice = IsDecimal(worksheet.Cell("M" + tmpVal).Value.ToString());
                                    Detail.Amount = IsDecimal(worksheet.Cell("N" + tmpVal).Value.ToString());
                                    Headerdata.Kurs = IsIntegerVal(worksheet.Cell("O" + tmpVal).Value.ToString());
                                    Detail.DirectUnitCost = IsDecimal(worksheet.Cell("P" + tmpVal).Value.ToString());
                                    Detail.VAT = worksheet.Cell("Q" + tmpVal).Value.ToString();
                                    Detail.AmountExclVAT = IsDecimal(worksheet.Cell("R" + tmpVal).Value.ToString());
                                    Headerdata.IdCode = getIdCode(worksheet.Cell("S" + tmpVal).Value.ToString());

                                    TmpDetail.Add(Detail);
                                    TmpdataHeader.Add(Headerdata);
                                }
                                else
                                {
                                    DetailGL.Type = worksheet.Cell("G" + tmpVal).Value.ToString();
                                    DetailGL.IdItem = worksheet.Cell("H" + tmpVal).Value.ToString();
                                    DetailGL.ItemName = worksheet.Cell("I" + tmpVal).Value.ToString();
                                    DetailGL.Qty = IsDecimal(worksheet.Cell("J" + tmpVal).Value.ToString());
                                    Headerdata.IdSite = IsIntegerVal(worksheet.Cell("K" + tmpVal).Value.ToString());
                                    DetailGL.UnitPrice = IsDecimal(worksheet.Cell("M" + tmpVal).Value.ToString());
                                    DetailGL.Amount = IsDecimal(worksheet.Cell("N" + tmpVal).Value.ToString());
                                    Headerdata.Kurs = IsIntegerVal(worksheet.Cell("O" + tmpVal).Value.ToString());
                                    DetailGL.DirectUnitCost = IsDecimal(worksheet.Cell("P" + tmpVal).Value.ToString());
                                    DetailGL.VAT = worksheet.Cell("Q" + tmpVal).Value.ToString();
                                    DetailGL.AmountExclVAT = IsDecimal(worksheet.Cell("R" + tmpVal).Value.ToString());
                                    Headerdata.IdCode = getIdCode(worksheet.Cell("S" + tmpVal).Value.ToString());

                                    TmpDetailGL.Add(DetailGL);
                                    TmpdataHeader.Add(Headerdata);
                                }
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

        private string getIdCode(string data)
        {
            string result = string.Empty;
            try
            {
                bool containsSemicolon = data.Contains("|");

                if (containsSemicolon)
                {
                    string[] idCode = data.Split('|');
                    result = idCode[0].ToString();
                }
                else
                {
                    result = data;
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
            }
            return result;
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
            //decimal Result = 0;
            //decimal number;

            //bool IsInt = decimal.TryParse(val.Trim('(', ')'), out number);

            //if (IsInt)
            //{
            //    Result = Convert.ToDecimal(val);
            //}
            //return Result;

            decimal result = 0;

       
            bool isNegative = val.StartsWith("(");
            if (isNegative)
            {
                val = val.Replace("(", "-").Replace(")", "");
            }

            // Mengkonversi menjadi decimal
            bool isDecimal = decimal.TryParse(val, out decimal number);

            if (isDecimal)
            {
                result = Convert.ToDecimal(val);
            }

            return result;



        }

        private DateTime IsDatetime(string val)
        {
            DateTime Result = DateTime.Now;

            double excelSerialDate;
            if (double.TryParse(val, out excelSerialDate))
            {
                DateTime dateValue = DateTime.FromOADate(excelSerialDate);
                Result = dateValue;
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
