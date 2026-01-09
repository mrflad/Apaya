using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.FlowThru;
using SupplyChainApplication.Shared.MainModel.ImportTracking;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using SupplyChainApplication.Client.Services.Shrinkage;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ClosedXML.Excel.Drawings;
using ClosedXML.Excel;
using ClosedXML.Graphics;

namespace SupplyChainApplication.Client.Pages.FlowThru
{
    public partial class MasterSupplier : ComponentBase
    {
        public List<ModelFlowThruMasterSupplier> FileResult = new List<ModelFlowThruMasterSupplier>();
        private List<ImportRequestVendorResultV2> ImportRequestVendorResult = new List<ImportRequestVendorResultV2>();
        private ImportRequestItemResultV2 ImportRequestItemResult = new ImportRequestItemResultV2();
        private List<fundReturnFilterValue> advanceFilter = new();
        public string? alertMessage;
        public bool showModal = false;

        private List<ImportRequestVendorResultV2> UploadImportRequestVendorResult = new List<ImportRequestVendorResultV2>();
        private ImportRequestItemResultV2 UploadImportRequestItemResult = new ImportRequestItemResultV2();

        private List<int> selectedItems = new List<int>();
        private bool isAdvancedFilterActive { get; set; } = false;

        private bool isConfirmButtonClicked = false;
        bool isModalVisible = false;
        bool isBatchDelete = false;
        int IdDelete = -1;
        private bool userChoice;
        private bool isLoading = false;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;

        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;
        private bool remarkReject = false;
        private string alertMessageRemark = string.Empty;
        private string pageActive = string.Empty;

        IJSObjectReference _jsModule;
        int Type = 1;

        string Remark = string.Empty;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        private DateTime FromDate { get; set; } = DateTime.Today;
        private DateTime EndDate { get; set; } = DateTime.Today;
        private string ErrorMessage { get; set; } = string.Empty;
        private bool IsDownloadDisabled => EndDate < FromDate || (EndDate - FromDate).TotalDays > 30;

        List<int> MasterType = new List<int> { 1, 2};
        string Site = string.Empty;
        string SupplierId = string.Empty;
        string SupplierName = string.Empty;
        string ItemNo = string.Empty;
        string ItemName = string.Empty;
        string UOM = string.Empty;
        public List<ModelFlowThruMasterSupplier> UploadFile = new();
        public List<ModelFlowThruMasterSupplier> BatchDeleteFile = new();
        string SiteDelete = string.Empty;
        string SupplierIdDelete = string.Empty;
        string SupplierNameDelete = string.Empty;
        string ItemNoDelete = string.Empty;
        string ItemNameDelete = string.Empty;
        string UOMDelete = string.Empty;

        public class fundReturnFilterValue
        {
            public string type { get; set; } = string.Empty;
            public string value { get; set; } = string.Empty;
        }

        public class FlowThruPageState
        {
            public int fuelStockPageActive { get; set; }
            public int fundReturnPageActive { get; set; }
            public bool isAdvancedFilterActive { get; set; }
            public List<fundReturnFilterValue> advanceFilter { get; set; } = new();
            public string advanceFilterOperandi { get; set; } = "AND";
            public string pageActive { get; set; } = string.Empty;
        }

        internal class NoGraphicsEngine : IXLGraphicEngine
        {
            private NoGraphicsEngine() { }
            public static NoGraphicsEngine Instance { get; } = new();
            public double GetDescent(IXLFontBase font, double dpiY) => default;
            public GlyphBox GetGlyphBox(ReadOnlySpan<int> graphemeCluster, IXLFontBase font, Dpi dpi) => default;
            public double GetMaxDigitWidth(IXLFontBase font, double dpiX) => default;
            public XLPictureInfo GetPictureInfo(Stream imageStream, XLPictureFormat expectedFormat) => default;
            public double GetTextHeight(IXLFontBase font, double dpiY) => default;
            public double GetTextWidth(string text, IXLFontBase font, double dpiX) => default;

        }

        private Guid inputFileId = Guid.NewGuid();


        //protected override async Task OnInitializedAsync()
        //{
        //    isLoading = true;
        //    await GetPriv();
        //    _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ELogBook/SummaryLogBookPages.razor.js");
        //    fuelStockPageActive = 1;
        //    await FlowThruGetMasterSupplier_UI_2TotalRow("");
        //    await LoadData(fuelStockPageActive, "");
        //    //await CheckVendor();
        //    //await CheckItem();
        //    isLoading = false;
        //}
        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            sessionStorage.RemoveItem("paginationState");
            await GetPriv();

            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>(
                "import", "./Pages/ELogBook/SummaryLogBookPages.razor.js"
            );

            var paginationStateJson = sessionStorage.GetItem<string>("paginationState");

            if (!string.IsNullOrEmpty(paginationStateJson))
            {
                LoadPaginationState();

                if (pageActive == "SummaryFlowThru")
                {
                    if (isAdvancedFilterActive && advanceFilter.Any())
                    {
                        await fundReturnAdvanceFilterPaginationState();
                    }
                    else
                    {
                        await FlowThruGetMasterSupplier_UI_2TotalRow("");
                        await LoadData(fuelStockPageActive, "");
                    }
                }
                else
                {
                    resetPagination();
                    fuelStockPageActive = 1;
                    await FlowThruGetMasterSupplier_UI_2TotalRow("");
                    await LoadData(1, "");
                }
            }
            else
            {
                fuelStockPageActive = 1;
                await FlowThruGetMasterSupplier_UI_2TotalRow("");
                await LoadData(1, "");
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/MasterSupplier")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/MasterSupplier")).moduleId);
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

        private async Task LoadData(int PageNumber, string filter)
        {
    
            FileResult.Clear();

            QueryModel<ModelFlowThruMasterSupplier> FlowThruData = new QueryModel<ModelFlowThruMasterSupplier>();
            FlowThruData.Data = new ModelFlowThruMasterSupplier();
            FlowThruData.Data.PageNumber = PageNumber;
            FlowThruData.Data.Condition = filter;


            var data = await FlowThruServices.FlowThruGetMasterSupplier_UI_2(loginService.activeUser.token, FlowThruData);
            if (data.Data != null)
            {
                FileResult = data.Data;
            }


            await CheckVendor();
            await CheckItem();
            StateHasChanged();
        }

        private async Task FlowThruGetMasterSupplier_UI_2TotalRow(string filter)
        {
            try
            {
                QueryModel<ModelFlowThruMasterSupplier> FlowThruData = new QueryModel<ModelFlowThruMasterSupplier>();
                FlowThruData.Data = new ModelFlowThruMasterSupplier();
                FlowThruData.Data.Condition = filter;

                var restRow = await FlowThruServices.FlowThruGetMasterSupplier_UI_2TotalRow(loginService.activeUser.token, FlowThruData);
                fuelStockNumberofPages = restRow.Data;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private async Task CheckVendor()
        {
            try
            {
                ImportRequestVendorResult.Clear();
                foreach (var data in FileResult.GroupBy(x => x.VendorNo))
                {
                    QueryModel<ImportDataV2> Vendor = new QueryModel<ImportDataV2>();
                    Vendor.Data = new ImportDataV2();
                    Vendor.Data.ImportHeader.IdVendor = data.Key;


                    var getVendor = await ImportTrackingServices.GetVendor(loginService.activeUser.token, Vendor);
                    if (getVendor.Data != null)
                    {
                        ImportRequestVendorResult.Add(getVendor.Data);
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private async Task CheckItem()
        {
            try
            {
                ImportRequestItemResult = new();

                QueryModel<ImportDataV2> item = new QueryModel<ImportDataV2>();
                item.Data = new ImportDataV2();

                foreach (var data in FileResult.GroupBy(x => x.ItemNo))
                {
                    if (data.Key != "SAMPLE")
                    {
                        ImportDetailV2 valData = new ImportDetailV2();
                        valData.IdItem = data.Key;
                        item.Data.ImportDetail.Add(valData);
                    }
                }

                var getItem = await ImportTrackingServices.GetItem(loginService.activeUser.token, item);
                if (getItem.Data != null)
                {
                    ImportRequestItemResult = getItem.Data;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private async Task GetPage(int page)
        {
            isLoading = true;
            fuelStockPageActive = page;

            if (isAdvancedFilterActive)
            {
                string compileCond = BuildWhereClause();
                await LoadData(page, compileCond);
            }
            else
            {
                await LoadData(page, "");
            }

            SavePaginationState();
            isLoading = false;
            StateHasChanged();
        }


        private async Task fundReturnAdvanceFilter()
        {
            try
            {
                if (advanceFilter.Any(x => string.IsNullOrEmpty(x.type)))
                {
                    await _jsModule.InvokeVoidAsync("showAlert", "Please Select Filter Type !");
                    return;
                }

                if (advanceFilter.Any(x => !validateInputFilter(x.value)))
                {
                    await _jsModule.InvokeVoidAsync("showAlert", "Input Value is not Valid !");
                    return;
                }

                isAdvancedFilterActive = true;
                isLoading = true;
                fundReturnPageActive = 1;
                fuelStockPageActive = 1;

                string compileCond = BuildWhereClause();

                await LoadData(fuelStockPageActive, compileCond);
                await FlowThruGetMasterSupplier_UI_2TotalRow(compileCond);

                SavePaginationState(); // 🔥 WAJIB

                isLoading = false;
                StateHasChanged();
            }
            catch (Exception ex)
            {
                isLoading = false;
                StateHasChanged();
                await _jsModule.InvokeVoidAsync(
                    "showAlert",
                    $"Error : {ex.Message} from {ex.Source} {ex.InnerException} !"
                );
            }
        }
        private string BuildWhereClause()
        {
            if (!advanceFilter.Any())
                return string.Empty;

            string compileCond = "WHERE ";

            foreach (var fil in advanceFilter)
            {
                if (fil.type == "Site Id")
                {
                    compileCond += $"SiteMaster LIKE '%{fil.value}%' {advanceFilterOperandi} ";
                }
                else if (fil.type == "ItemNo")
                {
                    compileCond += $"ItemNo LIKE '%{fil.value}%' {advanceFilterOperandi} ";
                }
                else if (fil.type == "SupplierId")
                {
                    compileCond += $"VendorNo LIKE '%{fil.value}%' {advanceFilterOperandi} ";
                }
            }

            return compileCond.Substring(
                0,
                compileCond.Length - (advanceFilterOperandi.Length + 2)
            );
        }

        private async Task resetFundReturnFilter()
        {
            isLoading = true;

            isAdvancedFilterActive = false;
            fuelStockPageActive = 1;
            fundReturnPageActive = 1;

            advanceFilter.Clear();
            advanceFilter.Add(new());

            sessionStorage.RemoveItem("paginationState");

            await FlowThruGetMasterSupplier_UI_2TotalRow("");
            await LoadData(1, "");

            isLoading = false;
            StateHasChanged();
        }

        private bool validateInputFilter(string paramValue)
        {
            //if (paramValue.Any(x => !char.IsLetterOrDigit(x)))
            //    return false;

            if (paramValue.Length < 1)
                return false;

            return true;
        }

        private async Task DownloadAsync()
        {
            isLoading = true;
            try
            {
                QueryModel<string> FlowThruData = new QueryModel<string>();
                FlowThruData = new(); 

                var data = await FlowThruServices.FlowThruGetMasterItemSupplier(loginService.activeUser.token, FlowThruData);
                if (data.Data != null)
                {
                    var contentType = new MemoryStream(data.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);
                    string filename = "FlowThruItem" + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                    await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
                }
                else
                {
                    alertMessage = data.ErrorMessage.ToString();
                }
                
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task DownloadTemplateAsync()
        {
            isLoading = true;
            try
            {
                QueryModel<string> FlowThruData = new QueryModel<string>();
                FlowThruData = new();

                var data = await FlowThruServices.FlowThruTemplateUpload(loginService.activeUser.token, FlowThruData);
                if (data.Data != null)
                {
                    var contentType = new MemoryStream(data.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);
                    string filename = "FlowThruTemplate" + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                    await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
                }
                else
                {
                    alertMessage = data.ErrorMessage.ToString();
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private void ClearData()
        {
            SupplierName = string.Empty;
            SupplierId = string.Empty;
            ItemNo = string.Empty;
            ItemName = string.Empty;
            Site = string.Empty;
            UOM = string.Empty;

            UploadFile.Clear();
            BatchDeleteFile.Clear();
            inputFileId = Guid.NewGuid();
            Type = 1;
            StateHasChanged();
        }

        private async Task CheckVendorData(FocusEventArgs e)
        {
            isLoading = true;
            try
            {
                QueryModel<ImportDataV2> Vendor = new QueryModel<ImportDataV2>();
                Vendor.Data = new ImportDataV2();
                Vendor.Data.ImportHeader.IdVendor = SupplierId;


                var getVendor = await ImportTrackingServices.GetVendor(loginService.activeUser.token, Vendor);
                if (getVendor.Data != null)
                {
                    SupplierName = getVendor.Data.Data.FirstOrDefault()?.Name ?? string.Empty;
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;

            StateHasChanged();
        }

        private async Task CheckItemData(FocusEventArgs e)
        {
            isLoading = true;
            try
            {
                QueryModel<ImportDataV2> item = new QueryModel<ImportDataV2>();
                item.Data = new ImportDataV2();

                ImportDetailV2 valData = new ImportDetailV2();
                valData.IdItem = ItemNo;
                item.Data.ImportDetail.Add(valData);

                var getItem = await ImportTrackingServices.GetItem(loginService.activeUser.token, item);
                if (getItem.Data != null)
                {
                    ItemName = getItem.Data.Data.FirstOrDefault()?.itemName ?? string.Empty;
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task AddNewItem()
        {
            isLoading = true;
            try
            {
                if (Type == 1)
                {
                   if (!string.IsNullOrEmpty(SupplierName) && !string.IsNullOrEmpty(ItemName) && !string.IsNullOrEmpty(Site) && !string.IsNullOrEmpty(UOM))
                    {
                        QueryModel<List<ModelFlowThruMasterSupplier>> Val = new();
                        Val.Data = new();

                        ModelFlowThruMasterSupplier TmpData = new();
                        TmpData.VendorNo = SupplierId;
                        TmpData.ItemNo = ItemNo;
                        TmpData.IdCategory = ItemNo.Substring(0, 2);
                        TmpData.SiteMaster = Site;
                        TmpData.UnitofMeasureCode = UOM;
                        TmpData.AuditDateTime = DateTime.Now;

                        Val.Data.Add(TmpData);

                        var result = await FlowThruServices.FlowThruInsertMasterItem(loginService.activeUser?.token ?? string.Empty, Val);
                        if (result.isSuccess == true)
                        {
                            await OnInitializedAsync();
                            ClearData();

                        }
                        else
                        {
                            await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
                            StateHasChanged();
                            ClearData();
                        }

                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data is null..!");
                        StateHasChanged();
                        ClearData();
                    }
                }
                else
                {
                    QueryModel<List<ModelFlowThruMasterSupplier>> DataVal = new QueryModel<List<ModelFlowThruMasterSupplier>>();
                    DataVal.Data = new();

                    if (UploadFile.Count() != 0)
                    {


                        foreach (var tmpData in UploadFile)
                        {

                            ModelFlowThruMasterSupplier data = new();

                            data.SiteMaster = tmpData.SiteMaster;
                            data.VendorNo = tmpData.VendorNo;
                            data.ItemNo = tmpData.ItemNo;
                            data.IdCategory = tmpData.IdCategory;
                            data.UnitofMeasureCode = tmpData.UnitofMeasureCode;
                            data.AuditDateTime = DateTime.Now;

                            DataVal.Data.Add(data);
                              
  
                        }

                        if (DataVal.Data.Count() != 0)
                        {
                            var result = await FlowThruServices.FlowThruInsertMasterItem(loginService.activeUser.token, DataVal);
                            if (result.isSuccess == true)
                            {
                                await OnInitializedAsync();
                                ClearData();
                                StateHasChanged();
                            }
                            else
                            {
                                await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
                                ClearData();
                                StateHasChanged();
                            }
                        }
                        else
                        {
                            await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data Null..!");
                            DataVal.Data.Clear();
                            ClearData();
                        }
                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data File Null..");
                        ClearData();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        public async Task OnInputFileChange(InputFileChangeEventArgs e)
        {
            isLoading = true;
            UploadFile.Clear();
            //ResultHeader = new ImportPIHeaderV2();
            try
            {
                if (e.File != null && e.File.Size > 5242880)
                {
                    UploadFile.Clear();
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Maximum File Size 5Mb !");
                }
                else
                {
                    Regex regex = new Regex(".+\\.xlsx", RegexOptions.Compiled);
                    if (!regex.IsMatch(e.File.Name))
                    {
                        UploadFile.Clear();
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Only Excel File !");
                    }
                    else
                    {
                        await SplitExcel(e.File);

                    }

                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task SplitExcel(IBrowserFile file)
        {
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

                            ModelFlowThruMasterSupplier tmp = new();

                            if (worksheet.Cell("A" + tmpVal).Value.ToString() != "")
                            {
                                tmp.SiteMaster = worksheet.Cell("A" + tmpVal).Value.ToString();
                                tmp.VendorNo = worksheet.Cell("B" + tmpVal).Value.ToString();
                                tmp.IdCategory = worksheet.Cell("C" + tmpVal).Value.ToString();
                                tmp.ItemNo = worksheet.Cell("D" + tmpVal).Value.ToString();
                                tmp.UnitofMeasureCode = worksheet.Cell("E" + tmpVal).Value.ToString();
                                UploadFile.Add(tmp);
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                }

                if (UploadFile.Count() != 0)
                {
                    UploadImportRequestVendorResult.Clear();
                    foreach (var data in UploadFile.GroupBy(x => x.VendorNo))
                    {
                        QueryModel<ImportDataV2> Vendor = new QueryModel<ImportDataV2>();
                        Vendor.Data = new ImportDataV2();
                        Vendor.Data.ImportHeader.IdVendor = data.Key;


                        var getVendor = await ImportTrackingServices.GetVendor(loginService.activeUser.token, Vendor);
                        if (getVendor.Data != null)
                        {
                            UploadImportRequestVendorResult.Add(getVendor.Data);
                        }
                    }


                    UploadImportRequestItemResult = new();

                    QueryModel<ImportDataV2> item = new QueryModel<ImportDataV2>();
                    item.Data = new ImportDataV2();

                    foreach (var data in UploadFile.GroupBy(x => x.ItemNo))
                    {
                        if (data.Key != "SAMPLE")
                        {
                            ImportDetailV2 valData = new ImportDetailV2();
                            valData.IdItem = data.Key;
                            item.Data.ImportDetail.Add(valData);
                        }
                    }

                    var getItem = await ImportTrackingServices.GetItem(loginService.activeUser.token, item);
                    if (getItem.Data != null)
                    {
                        UploadImportRequestItemResult = getItem.Data;
                    }


                }


            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
                throw;
            }
        }
        private async Task HandleUserChoiceAsync(bool confirm)
        {
            if (!confirm)
            {
                ResetDeleteState();
                return;
            }

            if (isBatchDelete)
            {
                await ActionBatchDelete();   // 🔥 batch delete
            }
            else
            {
                await Cancel();              // 🔥 single delete
            }

            ResetDeleteState();
        }
        private void ResetDeleteState()
        {
            isModalVisible = false;
            isBatchDelete = false;
            IdDelete = -1;
            StateHasChanged();
        }
        public async Task OnBatchDeleteFileChange(InputFileChangeEventArgs e)
        {
            isLoading = true;
            BatchDeleteFile.Clear();

            try
            {
                if (e.File == null || e.File.Size > 5242880)
                {
                    await _jsModule.InvokeVoidAsync("showAlert", "Maximum File Size 5Mb!");
                    return;
                }

                if (!Regex.IsMatch(e.File.Name, ".+\\.xlsx"))
                {
                    await _jsModule.InvokeVoidAsync("showAlert", "Only Excel File!");
                    return;
                }

                await SplitBatchDeleteExcel(e.File);
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }

            isLoading = false;
            StateHasChanged();
        }

        private async Task SplitBatchDeleteExcel(IBrowserFile file)
        {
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

                            ModelFlowThruMasterSupplier tmp = new();

                            if (worksheet.Cell("A" + tmpVal).Value.ToString() != "")
                            {
                                tmp.SiteMaster = worksheet.Cell("A" + tmpVal).Value.ToString();
                                tmp.VendorNo = worksheet.Cell("B" + tmpVal).Value.ToString();
                                tmp.IdCategory = worksheet.Cell("C" + tmpVal).Value.ToString();
                                tmp.ItemNo = worksheet.Cell("D" + tmpVal).Value.ToString();
                                tmp.UnitofMeasureCode = worksheet.Cell("E" + tmpVal).Value.ToString();
                                BatchDeleteFile.Add(tmp);
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                }

                if (BatchDeleteFile.Count() != 0)
                {
                    UploadImportRequestVendorResult.Clear();
                    foreach (var data in BatchDeleteFile.GroupBy(x => x.VendorNo))
                    {
                        QueryModel<ImportDataV2> Vendor = new QueryModel<ImportDataV2>();
                        Vendor.Data = new ImportDataV2();
                        Vendor.Data.ImportHeader.IdVendor = data.Key;


                        var getVendor = await ImportTrackingServices.GetVendor(loginService.activeUser.token, Vendor);
                        if (getVendor.Data != null)
                        {
                            UploadImportRequestVendorResult.Add(getVendor.Data);
                        }
                    }


                    UploadImportRequestItemResult = new();

                    QueryModel<ImportDataV2> item = new QueryModel<ImportDataV2>();
                    item.Data = new ImportDataV2();

                    foreach (var data in BatchDeleteFile.GroupBy(x => x.ItemNo))
                    {
                        if (data.Key != "SAMPLE")
                        {
                            ImportDetailV2 valData = new ImportDetailV2();
                            valData.IdItem = data.Key;
                            item.Data.ImportDetail.Add(valData);
                        }
                    }

                    var getItem = await ImportTrackingServices.GetItem(loginService.activeUser.token, item);
                    if (getItem.Data != null)
                    {
                        UploadImportRequestItemResult = getItem.Data;
                    }
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
                throw;
            }
        }
        private void ConfirmBatchDelete()
        {
            if (BatchDeleteFile == null || !BatchDeleteFile.Any())
            {
                _ = iJSRuntime.InvokeVoidAsync("alert", "No data to delete");
                return;
            }

            isBatchDelete = true;
            isModalVisible = true;
        }

        private async Task Cancel()
        {
            isLoading = true;
            try
            {
                QueryModel<ModelFlowThruMasterSupplier> dataDetail = new QueryModel<ModelFlowThruMasterSupplier>();
                dataDetail.Data = new ModelFlowThruMasterSupplier();

                dataDetail.Data.Id = IdDelete;

                var result = await FlowThruServices.FlowThruDeleteMasterItem(loginService.activeUser.token, dataDetail);
                if (result.isSuccess == true)
                {
                    await OnInitializedAsync();
                }
                else
                {
                    alertMessage = result.ErrorMessage;
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            isLoading = false;
          
            StateHasChanged();
        }

        private async Task ActionBatchDelete()
        {
            if (!BatchDeleteFile.Any())
            {
                await _jsModule.InvokeVoidAsync("showAlert", "No data to delete!");
                return;
            }

            isLoading = true;

            QueryModel<List<ModelFlowThruMasterSupplier>> DataVal = new();
            DataVal.Data = BatchDeleteFile.Select(x => new ModelFlowThruMasterSupplier
            {
                SiteMaster = x.SiteMaster,
                VendorNo = x.VendorNo,
                ItemNo = x.ItemNo,
                IdCategory = x.IdCategory,
                UnitofMeasureCode = x.UnitofMeasureCode,
                AuditDateTime = DateTime.Now
            }).ToList();

            var result = await FlowThruServices.FlowThruBatchDeleteMasterItem(
                loginService.activeUser.token, DataVal
            );

            if (result.isSuccess)
            {
                await OnInitializedAsync();
                ClearData();
            }
            else
            {
                await _jsModule.InvokeVoidAsync("showAlert", result.ErrorMessage);
            }

            isLoading = false;
            StateHasChanged();
        }

        private void CancelAsync(int Id)
        {
            isConfirmButtonClicked = true;
            isModalVisible = true;

            IdDelete = Id;

            StateHasChanged();
        }

        private void SavePaginationState()
        {
            try
            {
                FlowThruPageState state = new();

                state.fuelStockPageActive = fuelStockPageActive;
                state.fundReturnPageActive = fundReturnPageActive;
                state.isAdvancedFilterActive = isAdvancedFilterActive;
                state.advanceFilter = advanceFilter;
                state.advanceFilterOperandi = advanceFilterOperandi;
                state.pageActive = "SummaryFlowThru";

                var json = System.Text.Json.JsonSerializer.Serialize(state);
                sessionStorage.SetItem("paginationState", json);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
        private void LoadPaginationState()
        {
            try
            {
                var json = sessionStorage.GetItem<string>("paginationState");

                if (!string.IsNullOrEmpty(json))
                {
                    var state = System.Text.Json.JsonSerializer.Deserialize<FlowThruPageState>(json);

                    fuelStockPageActive = state.fuelStockPageActive;
                    fundReturnPageActive = state.fundReturnPageActive;
                    isAdvancedFilterActive = state.isAdvancedFilterActive;
                    advanceFilter = state.advanceFilter ?? new();
                    advanceFilterOperandi = state.advanceFilterOperandi;
                    pageActive = state.pageActive;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private async Task fundReturnAdvanceFilterPaginationState()
        {
            isAdvancedFilterActive = true;
            isLoading = true;

            string compileCond = BuildWhereClause();

            await LoadData(fuelStockPageActive, compileCond);
            await FlowThruGetMasterSupplier_UI_2TotalRow(compileCond);

            SavePaginationState();
            isLoading = false;
            StateHasChanged();
        }

        private void resetPagination()
        {
            fuelStockPageActive = 1;
            fundReturnPageActive = 1;
            isAdvancedFilterActive = false;
            advanceFilter.Clear();
            sessionStorage.RemoveItem("paginationState");
        }
    }
}
