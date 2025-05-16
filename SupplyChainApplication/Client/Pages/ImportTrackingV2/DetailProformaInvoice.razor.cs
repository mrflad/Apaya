using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using SupplyChainApplication.Shared.MainModel.ImportTracking;
using SupplyChainApplication.Shared.DbModel;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;
using SupplyChainApplication.Shared.MainModel.Stream;
using SupplyChainApplication.Shared.MainModel;
using ClosedXML.Excel;
using System.Xml.Linq;
using ClosedXML.Graphics;
using System.IO;
using ClosedXML.Excel.Drawings;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using SupplyChainApplication.Shared.MainModel.Login;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Linq;
using System.ComponentModel;
using AntDesign;
using DocumentFormat.OpenXml.Vml;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.PurchaseImportServices;
using Microsoft.AspNetCore.Components.Web;
using System.Reflection.Emit;
using System.Drawing;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml.ExtendedProperties;
using OneOf.Types;

namespace SupplyChainApplication.Client.Pages.ImportTrackingV2
{
    public partial class DetailProformaInvoice : ComponentBase
    {
        [Parameter]
        public string Id { get; set; }

        private string alertMessage = "";
        ImportPODataV2 POData = new ImportPODataV2();
        ImportDataV2 ImportDataVal = new ImportDataV2();
        List<ImportPOHeaderV2> ImportPOHeaderData = new List<ImportPOHeaderV2>();
        ImportPIDataV2 Result = new ImportPIDataV2();
        List<MasterCostV2> MasterCostV2 = new List<MasterCostV2>();
        List<ImportPOReceivingV2> Receiving = new List<ImportPOReceivingV2>();

        ImportHeaderV2 HeaderSuggest = new ImportHeaderV2();
        private int selectedHeaderType = 1;
        HttpClient http;
        List<ImportMasterCurrencyV2> MasterCurrency = new List<ImportMasterCurrencyV2>();
        private List<ImportPODetailV2> ImportPOCost = new List<ImportPODetailV2>();
        List<ImportMasterStatusV2> ImportMasterStatusV2 = new List<ImportMasterStatusV2>();
        List<ImportMasterDestinationV2> MasterIncoTerm = new List<ImportMasterDestinationV2>();
        List<ImportMasterDestinationV2> MasterLoading = new List<ImportMasterDestinationV2>();
        List<ImportMasterDestinationV2> MasterTOP = new List<ImportMasterDestinationV2>();
        List<ImportMasterDestinationV2> MasterEBSCIC = new List<ImportMasterDestinationV2>();


        List<ImportPIOtherCostV2> ImportPICostTemp = new List<ImportPIOtherCostV2>();

        private bool isModalVisible = false;
        private bool isConfirmButtonClicked = false;
        private bool userChoice;
        private byte[] imageData;
        string activeKey { get; set; } = "1";
        //private ImportRequestItemResultV2 ImportRequestItemResult = new ImportRequestItemResultV2();
        //private ImportRequestItemResultV2 ImportRequestItemResultPO = new ImportRequestItemResultV2();

        private ImportPIPriceRespond ImportRequestPriceResult = new ImportPIPriceRespond();
        ImportPortResultV2 MasterPort = new ImportPortResultV2();
        List<ImportPIHeaderTrackingV2> StatusResult = new List<ImportPIHeaderTrackingV2>();

        public bool showModal = false;
        private bool isLoading = false;
        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();
        private int selectedId = 1;
        string Remark = string.Empty;


        decimal TotalInvoicePI = 0;

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        private bool isConfirmCost = false;
        private bool isModalCost = false;
        private IJSObjectReference _jsModule;
        IBrowserFile FileImportAnalisa;
        private Guid inputFileId = Guid.NewGuid();

        private bool remarkReject = false;
        private string alertMessageRemark = string.Empty;
        private DateTime DP;
        private DateTime Payment;
        private DateTime ETD;
        private DateTime ETA;
        string Item = string.Empty;
        string ItemName = string.Empty;
        string IdCategory = string.Empty;
        string CategoryName = string.Empty;
        string UOM = string.Empty;
        string HSCode = string.Empty;
        string ItemMasterBrand = string.Empty;
        string Size = string.Empty;


        decimal Qty = 0;
        private string FormattedQty
        {
            get => Qty.ToString("#,##0.00");
            set
            {
                if (decimal.TryParse(value, out var result))
                {
                    Qty = result;
                }
            }
        }

        decimal UnitPrice = 0;
        private string FormattedUnitPrice
        {
            get => UnitPrice.ToString("#,##0.00");
            set
            {
                if (decimal.TryParse(value, out var result))
                {
                    UnitPrice = result;
                }
            }
        }

        decimal Box = 0;
        private string FormattedBox
        {
            get => Box.ToString("#,##0.00");
            set
            {
                if (decimal.TryParse(value, out var result))
                {
                    Box = result;
                }
            }
        }

        decimal NetWeight = 0;
        private string FormattedNetWeight
        {
            get => NetWeight.ToString("#,##0.00");
            set
            {
                if (decimal.TryParse(value, out var result))
                {
                    NetWeight = result;
                }
            }
        }

        decimal GrossWeight = 0;
        private string FormattedGrossWeight
        {
            get => GrossWeight.ToString("#,##0.00");
            set
            {
                if (decimal.TryParse(value, out var result))
                {
                    GrossWeight = result;
                }
            }
        }

        decimal TotalNetWeight = 0;
        private string FormattedTotalNetWeight
        {
            get => TotalNetWeight.ToString("#,##0.00");
            set
            {
                if (decimal.TryParse(value, out var result))
                {
                    TotalNetWeight = result;
                }
            }
        }

        decimal TotalGrossWeight = 0;
        private string FormattedTotalGrossWeight
        {
            get => TotalGrossWeight.ToString("#,##0.00");
            set
            {
                if (decimal.TryParse(value, out var result))
                {
                    TotalGrossWeight = result;
                }
            }
        }

        decimal TotalAmount = 0;
        private string FormattedTotalAmount
        {
            get => TotalAmount.ToString("#,##0.00");
            set
            {
                if (decimal.TryParse(value, out var result))
                {
                    TotalAmount = result;
                }
            }
        }

        decimal PcsBox = 0;
        private string FormattedPcsBox
        {
            get => PcsBox.ToString("#,##0.00");
            set
            {
                if (decimal.TryParse(value, out var result))
                {
                    PcsBox = result;
                }
            }
        }

        decimal SqmBox = 0;
        private string FormattedSqmBox
        {
            get => SqmBox.ToString("#,##0.00");
            set
            {
                if (decimal.TryParse(value, out var result))
                {
                    SqmBox = result;
                }
            }
        }

        decimal TotalPcs = 0;
        private string FormattedTotalPcs
        {
            get => TotalPcs.ToString("#,##0.00");
            set
            {
                if (decimal.TryParse(value, out var result))
                {
                    TotalPcs = result;
                }
            }
        }

        decimal TotalSqm = 0;
        private string FormattedTotalSqm
        {
            get => TotalSqm.ToString("#,##0.00");
            set
            {
                if (decimal.TryParse(value, out var result))
                {
                    TotalSqm = result;
                }
            }
        }


        string IdPO = string.Empty;
        int LinePO = 0;
        string itemPO = string.Empty;
        string DescriptPO = string.Empty;
        decimal PricePO = 0;
        private bool ExcludePrint { get; set; } = false;
        bool _visibleEditPONotes = false;
        bool _confirmLoadingEditPONotes= false;

        bool _visibleDP = false;
        bool _confirmLoadingDP = false;

        bool _visiblePayment = false;
        bool _confirmLoadingPayment = false;

        bool _visibleETD = false;
        bool _confirmLoadingETD = false;

        bool _visibleETA = false;
        bool _confirmLoadingETA = false;

        bool _visibleHistoryETD = false;
        bool _confirmLoadingHistoryETD = false;

        bool _visibleHistoryETA = false;
        bool _confirmLoadingHistoryETA = false;

        bool _visibleHistoryPO = false;
        bool _confirmLoadingHistoryPO = false;

        bool _visibleCost = false;
        bool _confirmLoadingCost= false;

        bool _visibleItem = false;
        bool _confirmLoadingItem = false;

        bool _visibleDeleteItem = false;
        bool _confirmLoadingDeleteItem = false;

        bool _visibleEditPOCost = false;
        bool _confirmLoadingEditPOCost= false;

        bool _visibleDeletePOCost = false;
        bool _confirmLoadingDeletePOCost = false;

        bool _visibleEditItem = false;
        bool _confirmLoadingEditItem = false;

        bool _visibleHistoryStatus = false;
        bool _confirmLoadingHistoryStatus = false;

        bool _visibleHistoryAnalisa = false;
        bool _confirmLoadingHistoryAnalisa = false;

        bool _visibleAddAnalisa= false;
        bool _confirmLoadingAddAnalisa = false;


        #region var remark

        bool _visibleEditRemarks = false;
        bool _confirmLoadingEditRemarks = false;

        string Incoterm = string.Empty;
        string TermOfPayment = string.Empty;
        string PortOfLoading = string.Empty;
        string Destination = string.Empty;
        string DeliveryTime = string.Empty;
        string PartialShipment = string.Empty;
        string Transhipment = string.Empty;
        string BrandMarks = string.Empty;
        string EBSCIC = string.Empty;
        string NotesPI = string.Empty;

        #endregion

        #region var seller

        bool _visibleEditSeller = false;
        bool _confirmLoadingEditSeller = false;
        string Beneficiary = string.Empty;
        string Address = string.Empty;
        string Bank = string.Empty;
        string BankAddress = string.Empty;
        string BillTo = string.Empty;
        string AccountNo = string.Empty;
        string SwiftCode = string.Empty;

        #endregion

        #region var container

        bool _visibleEditContainer = false;
        bool _confirmLoadingEditContainer = false;

        int IdCont = 0;
        int Sizes = 0;
        int Total = 0;
        string Type = string.Empty;


        #endregion

        #region var PI Other

        bool _visibleEditPIOther = false;
        bool _confirmLoadingEditPIOther = false;

        int TypeCeramic = 0;
        int IdCurrency = 0;
        string IdSite = string.Empty;
        string SiteName = string.Empty;
        string InvoiceNumber = string.Empty;
        string InvoiceDate = string.Empty;
        string SellerTelp = string.Empty;
        string SellerSalesPerson = string.Empty;

        string Notes = string.Empty;

        #endregion

        #region var Edit OtherCost

        bool _visibleEditPIOtherCost = false;
        bool _confirmLoadingEditPIOtherCost = false;

        int IdCost = 0;
        string ValueName = string.Empty;
        decimal ValueCost = 0;
        bool PrintTotalPIAmount = false;
        string PrintText = string.Empty;

        #endregion

        #region var delete PI Other Cost

        bool _visibleDeletePIOther = false;
        bool _confirmLoadingDeletePIOther = false;

        #endregion

        #region var delete Container

        bool _visibleDeleteContainer = false;
        bool _confirmLoadingDeleteContainer = false;

        #endregion

        public string item
        {
            get => Item;
            set => Item = value;
        }
        bool loading = false;
        bool loadingitem = false;
        bool itemActive = false;

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await LoadData();
            await GetDataGeneral();
            await GetPriv2();
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ImportTrackingV2/DetailProformaInvoice.razor.js");
            StateHasChanged();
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/OutstandingProformaInvoice")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/OutstandingProformaInvoice")).moduleId);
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

        private async Task GetPriv2()
        {
            try
            {
                //if (!loginService.activeUser.userPrivileges.IsNullOrEmpty())
                //{
                //    loginService.activeUser.userPrivileges.Clear();
                //}


                //if (sessionStorage.ContainKey("PagePrivileges"))
                //    sessionStorage.RemoveItem("PagePrivileges");

                string tkn = sessionStorage.GetItem<string>("token");

                if (sessionStorage.ContainKey("userName"))
                {
                    int moduleid = 0;
                    if (loginService.moduleList.Count != 0)
                    {
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/OutstandingImportTask")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/OutstandingImportTask")).moduleId);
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

                //userPriv.Clear();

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

        private async Task GetMasterStatus()
        {
            try
            {
                var restRow = await ImportTrackingServices.GetImportMasterStatus(loginService.activeUser.token);
                ImportMasterStatusV2 = restRow.Data;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private async Task GetMasterCurrency()
        {
            try
            {
                var data = await ImportTrackingServices.GetImportMasterCurrency(loginService.activeUser.token);

                if (data.isSuccess)
                {
                    MasterCurrency = data.Data;
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private async Task GetIncoterm()
        {
            try
            {
                var data = await ImportTrackingServices.GetImportMasterIncoTerm(loginService.activeUser.token);

                if (data.isSuccess)
                {
                    MasterIncoTerm = data.Data;
                }
                else
                {
                    await NoticeWithIcon(NotificationType.Error, "Invalid get data Incoterm..!");
                    StateHasChanged();
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private async Task GetLoading()
        {
            try
            {
                var data = await ImportTrackingServices.GetImportMasterLoading(loginService.activeUser.token);

                if (data.isSuccess)
                {
                    MasterLoading = data.Data;
                }
                else
                {
                    await NoticeWithIcon(NotificationType.Error, "Invalid get data Loading..!");
                    StateHasChanged();
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private async Task GetTOP()
        {
            try
            {
                var data = await ImportTrackingServices.GetImportMasterTOP(loginService.activeUser.token);

                if (data.isSuccess)
                {
                    MasterTOP = data.Data;
                }
                else
                {
                    await NoticeWithIcon(NotificationType.Error, "Invalid get data TOP..!");
                    StateHasChanged();
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private async Task GetEBSCIC()
        {
            try
            {
                var data = await ImportTrackingServices.GetImportMasterEBSCIC(loginService.activeUser.token);

                if (data.isSuccess)
                {
                    MasterEBSCIC = data.Data;
                }
                else
                {
                    await NoticeWithIcon(NotificationType.Error, "Invalid get data EBSCIC..!");
                    StateHasChanged();
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private async Task GetDataGeneral()
        {
            try
            {
                await Task.WhenAll(
                       GetMasterStatus(),
                       GetMasterCurrency(),
                       GetMasterPort(),
                       GetIncoterm(),
                       GetLoading(),
                       GetTOP(),
                       GetEBSCIC(),
                       GetPriv()
                   );
                StateHasChanged();
            }
            catch (Exception ex)
            {
                await NoticeWithIcon(NotificationType.Error, ex.Message);
            }
        }

        private async Task LoadData()
        {
            List<Task> tasks = new List<Task>();

            Result = new ImportPIDataV2();

            QueryModel<ImportPIHeaderV2> ImportDataV2 = new QueryModel<ImportPIHeaderV2>();
            ImportDataV2.Data = new ImportPIHeaderV2();
            ImportDataV2.Data.Id = Convert.ToInt32(Id);

            var data = await ImportTrackingServices.GetImportPIHeaderById(loginService.activeUser.token, ImportDataV2);
            if (data.Data != null)
            {
                Result = data.Data;
            }

            //tasks.Add(Task.Run(async () =>
            //{
            //    QueryModel<ImportDataV2> item = new QueryModel<ImportDataV2>();
            //    item.Data = new ImportDataV2();

            //    foreach (var valdataitem in Result.ImportPIDetail)
            //    {
            //        ImportDetailV2 valData = new ImportDetailV2();
            //        valData.IdItem = valdataitem.IdItem;
            //        item.Data.ImportDetail.Add(valData);
            //    }

            //    var getItem = await ImportTrackingServices.GetItem(loginService.activeUser.token, item);
            //    if (getItem.Data != null)
            //    {
            //        ImportRequestItemResult = getItem.Data;
            //    }
            //}));

            tasks.Add(Task.Run(async () =>
            {
                ImportPOHeaderData.Clear();
                QueryModel<ImportPIHeaderV2> ImportDataTmp = new QueryModel<ImportPIHeaderV2>();
                ImportDataTmp.Data = new ImportPIHeaderV2();
                ImportDataTmp.Data.Id = Result.ImportPIHeader.Id;

                var dataPO = await ImportTrackingServices.GetImportPOHeaderByIdPI(loginService.activeUser.token, ImportDataTmp);
                if (dataPO.Data != null)
                {
                    ImportPOHeaderData = dataPO.Data;
                }
            }));

            await Task.WhenAll(tasks);

        }

        private async Task<bool> CheckDataCost()
        {
            bool result = false;
            try
            {
                ImportPODataV2 CheckPO = new ImportPODataV2();

                foreach (var data in ImportPOHeaderData)
                {
                    result = false;
                    QueryModel<ImportPOHeaderV2> PoVal = new QueryModel<ImportPOHeaderV2>();
                    PoVal.Data = new ImportPOHeaderV2();
                    PoVal.Data.Id = data.Id;

                    var tmpVal = await ImportTrackingServices.GetImportPOHeaderById(loginService.activeUser.token, PoVal);
                    if (tmpVal.Data != null)
                    {
                        CheckPO = tmpVal.Data;
                    }

                    var duplicates = CheckPO.ImportPODetail.Where(item => item.LineType == 1).GroupBy(item => item.Description).Where(group => group.Count() > 1).Select(group => group.Key).ToList();

                    if (duplicates.Any())
                    {
                        result = false;
                        break;
                    }
                    else
                    {

                        QueryModel<ImportDataV2> item = new QueryModel<ImportDataV2>();
                        item.Data = new ImportDataV2();

                        foreach (var valdataitem in CheckPO.ImportPODetail)
                        {
                            if (valdataitem.LineType == 1)
                            {
                                result = true;
                            }



                            if (valdataitem.Price == 0)
                            {
                                result = false;
                                break;
                            }
                        }

                        if (!result)
                        {
                            break;
                        }
                    }




                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return result;
        }


        private async Task GetDataPO(string Id)
        {
            try
            {
                POData = new();
                //ImportRequestItemResultPO = new();  

                QueryModel<ImportPOHeaderV2> PoVal = new QueryModel<ImportPOHeaderV2>();
                PoVal.Data = new ImportPOHeaderV2();
                PoVal.Data.Id = Id;

                var tmpVal = await ImportTrackingServices.GetImportPOHeaderById(loginService.activeUser.token, PoVal);
                if (tmpVal.Data != null)
                {
                    POData = tmpVal.Data;
                }


                //QueryModel<ImportDataV2> item = new QueryModel<ImportDataV2>();
                //item.Data = new ImportDataV2();

                //foreach (var valdataitem in POData.ImportPODetail)
                //{
                //    if (valdataitem.LineType == 2)
                //    {
                //        ImportDetailV2 valData = new ImportDetailV2();
                //        valData.IdItem = valdataitem.ItemNo;
                //        item.Data.ImportDetail.Add(valData);
                //    }
                //}

                //var getItem = await ImportTrackingServices.GetItem(loginService.activeUser.token, item);
                //if (getItem.Data != null)
                //{
                //    ImportRequestItemResultPO = getItem.Data;
                //}


            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private async Task OnTabChange(string key)
        {
            isLoading = true;
            if (key != "PI")
            {
                await GetDataPO(key);
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task GetDataMasterCost()
        {
            try
            {
                ImportPICostTemp.Clear();
                ImportPOCost.Clear();

                QueryModel<ImportPOCost_2_V2> Cost = new QueryModel<ImportPOCost_2_V2>();
                Cost.Data = new ImportPOCost_2_V2();
                Cost.Data.IdImportPI = Convert.ToInt32(Id);


                TotalInvoicePI = Result.ImportPIHeaderTotal.SumTotalAmount;

                ShowModalCost();




                //QueryModel<MasterCostV2> Cost = new QueryModel<MasterCostV2>();
                //Cost.Data = new MasterCostV2();
                //Cost.Data.IdCurrency = POData.ImportPOSourceOtherInformation.CurrencyType;
                //Cost.Data.IdArea = 1 ;

                //var tmpVal = await ImportTrackingServices.GetImportMasterCost(loginService.activeUser.token, Cost);
                //if (tmpVal.Data != null)
                //{
                //    MasterCostV2 = tmpVal.Data.Where(x => x.TypeContainer == 0 || Result.ImportPIContainer.Any(y => y.Sizes == x.TypeContainer)).ToList();

                //    foreach (MasterCostV2 val in MasterCostV2)
                //    {
                //        ImportPODetailV2 tmpval = new ImportPODetailV2();
                //        tmpval.LineType = 1;
                //        tmpval.Id = POData.ImportPOHeader.Id;
                //        tmpval.LineNo = 0;
                //        tmpval.ItemNo = "1109300";
                //        tmpval.Quantity = 1;
                //        tmpval.Price = val.CostValue;
                //        tmpval.Description = val.CostName;
                //        tmpval.ExcludePrint = true;
                //        ImportPOCost.Add(tmpval);
                //    }
                //    ShowModalCost();
                //}
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private void deleteLine(ImportPODetailV2 data)
        {
            ImportPOCost.Remove(data);
        }

        private void addLine()
        {
            ImportPODetailV2 newData = new ImportPODetailV2();

            int valLine = 0;

            valLine = ImportPOCost.OrderByDescending(x => x.LineNo).Select(x => x.LineNo).FirstOrDefault();
            valLine = valLine + 1;

            var selectedOption = MasterCostV2.FirstOrDefault(proc => proc.Id == selectedId);
            if (selectedOption != null)
            {
                newData.LineType = 1;
                newData.Id = POData.ImportPOHeader.Id;
                newData.LineNo = valLine;
                newData.ItemNo = "1109300";
                newData.Quantity = 1;
                newData.Price = selectedOption.CostValue;
                newData.Description = selectedOption.CostName;
                newData.ExcludePrint = true;

                ImportPOCost.Add(

                    newData

                );
            }
        }

        private async Task PIImport(string Id)
        {
            string url = navigate.ToAbsoluteUri($"/ReportProformaInvoice/{Id}").ToString();
            await iJSRuntime.InvokeVoidAsync("open", url, "_blank");
        }

        private async Task POImport(string Id)
        {
            string url = navigate.ToAbsoluteUri($"/ReportSuggestPOImport/{Id}").ToString();
            await iJSRuntime.InvokeVoidAsync("open", url, "_blank");
        }

        private async Task POImportLocal(string Id)
        {
            string url = navigate.ToAbsoluteUri($"/ReportSuggestPOLocal/{Id}").ToString();
            await iJSRuntime.InvokeVoidAsync("open", url, "_blank");
        }

        private async Task HistoryPO(string Id)
        {
            isLoading = true;

            QueryModel<ImportPOReceivingV2> HeaderData = new QueryModel<ImportPOReceivingV2>();
            HeaderData.Data = new ImportPOReceivingV2();
            HeaderData.Data.Id = Id;

            HeaderData.userEmail = loginService.activeUser.userName;
            var result = await ImportTrackingServices.GetImportPOReceiving(loginService.activeUser.token, HeaderData);
            if (result.isSuccess == true)
            {
                Receiving = result.Data;
            }

            ShowModalHistoryPO();
            isLoading = false;
            StateHasChanged();
        }

        private void ApproveHeaderAsync()
        {

            isConfirmButtonClicked = true;
            isModalVisible = true;
            Remark = string.Empty;
     
            StateHasChanged();
        }

        private void RejectHeaderAsync()
        {

            isConfirmButtonClicked = false;
            isModalVisible = true;
            Remark = string.Empty;

            StateHasChanged();

        }

        private async Task HandleUserChoiceAsync(bool choice, string remark)
        {
            alertMessageRemark = "";
            userChoice = choice;

            if (userChoice == true && isConfirmButtonClicked == true)
            {
                remarkReject = false;
                isModalVisible = false;
                await ConfirmAction(remark);
                await LoadData();
            }

            if (userChoice == true && isConfirmButtonClicked == false && remark.Replace(" ", "") != "")
            {
                remarkReject = false;
                isModalVisible = false;
                await RejectAction(remark);
                await LoadData();
            }
            else if (userChoice == true && isConfirmButtonClicked == false && remark.Replace(" ", "") == "")
            {
                isModalVisible = true;
                remarkReject = true;
                alertMessageRemark = "Remark Mandatory..!!";
            }

            if (userChoice == false)
            {
                remarkReject = false;
                isModalVisible = false;
                await LoadData();
            }

            StateHasChanged();

        }

        private async Task ConfirmAction(string remark)
        {
            isLoading = true;

           
            QueryModel<ImportPIDataV2> HeaderData = new QueryModel<ImportPIDataV2>();
            HeaderData.Data = new ImportPIDataV2();

            HeaderData.Data.Condition = remark;
            HeaderData.Data.ImportPIHeader.Id = Convert.ToInt32(Id);


            if (Result.ImportPIHeader.IdStatus == 1 || Result.ImportPIHeader.IdStatus == 5)
            {
                if (await CheckDataCost() == false)
                {
                    isLoading = false;
                    StateHasChanged();
                    await NoticeWithIcon(NotificationType.Error, "There is no cost data, duplicate cost, or the cost data is zero in the Purchase Order..!");
                    return;
                }
            }

            if (Result.ImportPIHeader.IdStatus == 1)
            {
                HeaderData.Data.ImportPIHeader.IdStatus = 2;
            }
            else if (Result.ImportPIHeader.IdStatus == 5)
            {
                HeaderData.Data.ImportPIHeader.IdStatus = 2;
            }
            else if (Result.ImportPIHeader.IdStatus == 2)
            {
                HeaderData.Data.ImportPIHeader.IdStatus = 4;
            }
            
            HeaderData.userEmail = loginService.activeUser.userName;
            var result = await ImportTrackingServices.UpdateImportPIHeaderStatus(loginService.activeUser.token, HeaderData);
            if (result.isSuccess == true)
            {
                if (Result.ImportPIHeader.IdStatus == 1 || Result.ImportPIHeader.IdStatus == 5)
                {
                    navigate.NavigateTo("/OutstandingProformaInvoice");
                }
            }
            else
            {
                await NoticeWithIcon(NotificationType.Error, result.ErrorMessage);
            }
       
            isLoading = false;
            StateHasChanged();
        }

        private async Task RejectAction(string remark)
        {
            isLoading = true;

            QueryModel<ImportPIDataV2> HeaderData = new QueryModel<ImportPIDataV2>();
            HeaderData.Data = new ImportPIDataV2();

            HeaderData.Data.Condition = remark;
            HeaderData.Data.ImportPIHeader.Id = Convert.ToInt32(Id);
            if (Result.ImportPIHeader.IdStatus == 1)
            {
                HeaderData.Data.ImportPIHeader.IdStatus = 3;
            }
            else if (Result.ImportPIHeader.IdStatus == 5)
            {
                HeaderData.Data.ImportPIHeader.IdStatus = 3;
            }
            else if (Result.ImportPIHeader.IdStatus == 2)
            {
                HeaderData.Data.ImportPIHeader.IdStatus = 5;
            }
            else if (Result.ImportPIHeader.IdStatus == 4)
            {
                HeaderData.Data.ImportPIHeader.IdStatus = 5;
            }

            HeaderData.userEmail = loginService.activeUser.userName;
            var result = await ImportTrackingServices.UpdateImportPIHeaderStatus(loginService.activeUser.token, HeaderData);
            if (result.isSuccess == true)
            {
                if (Result.ImportPIHeader.IdStatus == 1 || Result.ImportPIHeader.IdStatus == 5)
                {
                    navigate.NavigateTo("/OutstandingProformaInvoice");
                }
                else
                {
                    navigate.NavigateTo("/OutstandingImportTask");
                }

            }
            else
            {
                await NoticeWithIcon(NotificationType.Error, result.ErrorMessage);
            }

            isLoading = false;
        }

        private void OnSelect(DateTime value)
        {
            DP = value;
        }

        private void OnSelectPayment(DateTime value)
        {
            Payment = value;
        }

        private void OnSelectETD(DateTime value)
        {
            ETD = value;
        }

        private void OnSelectETA(DateTime value)
        {
            ETA = value;
        }

        private async Task SaveDP()
        {
            isLoading = true;

            QueryModel<ImportPIHeaderV2> HeaderData = new QueryModel<ImportPIHeaderV2>();
            HeaderData.Data = new ImportPIHeaderV2();
            HeaderData.Data.Id = Convert.ToInt32(Id);
            HeaderData.Data.DP = DP;

            HeaderData.userEmail = loginService.activeUser.userName;
            await ImportTrackingServices.UpdateImportPIHeaderDP(loginService.activeUser.token, HeaderData);
            await LoadData();
     
            isLoading = false;
            StateHasChanged();
        }

        private async Task SavePayment()
        {
            isLoading = true;

            QueryModel<ImportPIHeaderV2> HeaderData = new QueryModel<ImportPIHeaderV2>();
            HeaderData.Data = new ImportPIHeaderV2();
            HeaderData.Data.Id = Convert.ToInt32(Id);
            HeaderData.Data.Payment = Payment;

            HeaderData.userEmail = loginService.activeUser.userName;
            await ImportTrackingServices.UpdateImportPIHeaderPayment(loginService.activeUser.token, HeaderData);
            await LoadData();

            isLoading = false;
            StateHasChanged();
        }

        private async Task SaveETD()
        {
            isLoading = true;

            QueryModel<ImportPIHeaderETDV2> HeaderData = new QueryModel<ImportPIHeaderETDV2>();
            HeaderData.Data = new ImportPIHeaderETDV2();
            HeaderData.Data.IdImportPIHeader = Convert.ToInt32(Id);
            HeaderData.Data.ValueDate = ETD;

            HeaderData.userEmail = loginService.activeUser.userName;
            await ImportTrackingServices.InsertImportPIHeaderETD(loginService.activeUser.token, HeaderData);
            await LoadData();

            isLoading = false;
            StateHasChanged();
        }

        private async Task SaveETA()
        {
            isLoading = true;

            QueryModel<ImportPIHeaderETDV2> HeaderData = new QueryModel<ImportPIHeaderETDV2>();
            HeaderData.Data = new ImportPIHeaderETDV2();
            HeaderData.Data.IdImportPIHeader = Convert.ToInt32(Id);
            HeaderData.Data.ValueDate = ETA;

            HeaderData.userEmail = loginService.activeUser.userName;
            await ImportTrackingServices.InsertImportPIHeaderETA(loginService.activeUser.token, HeaderData);
            await LoadData();

            isLoading = false;
            StateHasChanged();
        }
            
        private void ShowModalDP()
        {
            _visibleDP = true;
        }

        private async Task HandleOkDP(MouseEventArgs e)
        {
            _confirmLoadingDP = true;
            await SaveDP();
            StateHasChanged();
            _visibleDP = false;
            _confirmLoadingDP = false;
        }

        private void HandleCancelDP(MouseEventArgs e)
        {
            _visibleDP = false;
        }

        private void ShowModalPayment()
        {
            _visiblePayment = true;
        }

        private async Task HandleOkPayment(MouseEventArgs e)
        {
            _confirmLoadingPayment = true;
            await SavePayment();
            StateHasChanged();
            _visiblePayment = false;
            _confirmLoadingPayment = false;
        }

        private void HandleCancelPayment(MouseEventArgs e)
        {
            _visiblePayment = false;
        }

        private void ShowModalETD()
        {
            _visibleETD = true;
        }

        private async Task HandleOkETD(MouseEventArgs e)
        {
            _confirmLoadingETD = true;
            await SaveETD();
            StateHasChanged();
            _visibleETD = false;
            _confirmLoadingETD = false;
        }

        private void HandleCancelETD(MouseEventArgs e)
        {
            _visibleETD = false;
        }

        private void ShowModalETA()
        {
            _visibleETA = true;
        }

        private async Task HandleOkETA(MouseEventArgs e)
        {
            _confirmLoadingETA = true;
            await SaveETA();
            StateHasChanged();
            _visibleETA = false;
            _confirmLoadingETA = false;
        }

        private void HandleCancelETA(MouseEventArgs e)
        {
            _visibleETA = false;
        }

        private void ShowModalHistoryETD()
        {
            _visibleHistoryETD = true;
        }

        private void ShowModalHistoryAnalisa()
        {
            _visibleHistoryAnalisa = true;
        }

        private void HandleCancelHistoryAnalisa(MouseEventArgs e)
        {
            _visibleHistoryAnalisa = false;
        }

        private async Task HandleOkHistoryETD(MouseEventArgs e)
        {
            _confirmLoadingHistoryETD = true;
            //await SaveETA();
            StateHasChanged();
            _visibleHistoryETD = false;
            _confirmLoadingHistoryETD = false;
        }

        private void HandleCancelHistoryETD(MouseEventArgs e)
        {
            _visibleHistoryETD = false;
        }

        private void ShowModalHistoryETA()
        {
            _visibleHistoryETA = true;
        }

        private async Task HandleOkHistoryETA(MouseEventArgs e)
        {
            _confirmLoadingHistoryETA = true;
            //await SaveETA();
            StateHasChanged();
            _visibleHistoryETA = false;
            _confirmLoadingHistoryETA = false;
        }

        private void HandleCancelHistoryETA(MouseEventArgs e)
        {
            _visibleHistoryETA = false;
        }

        private void ShowModalHistoryPO()
        {
            _visibleHistoryPO = true;
        }

        private async Task HandleOkHistoryPO(MouseEventArgs e)
        {
            _confirmLoadingHistoryPO = true;
            //await SaveETA();
            StateHasChanged();
            _visibleHistoryPO = false;
            _confirmLoadingHistoryPO = false;
        }

        private void HandleCancelHistoryPO(MouseEventArgs e)
        {
            _visibleHistoryPO = false;
        }

        #region AddCost

        private void ShowModalCost()
        {
            _visibleCost = true;
        }

        private async Task HandleOkCost(MouseEventArgs e)
        {
            _confirmLoadingCost= true;
            await SaveCost();
            await LoadData();
            StateHasChanged();
            _visibleCost = false;
            _confirmLoadingCost= false;

        }

        private void HandleCancelCost(MouseEventArgs e)
        {
            _visibleCost= false;
        }

        private async Task SaveCost()
        {
            isLoading = true;


            QueryModel<ImportPODataV2> CostData = new QueryModel<ImportPODataV2>();
            CostData.Data = new ImportPODataV2();

            int valLine = POData.ImportPODetail.OrderByDescending(x => x.LineNo).Select(x => x.LineNo).FirstOrDefault();
            foreach (var valdata in ImportPOCost)
            {
                valLine = valLine + 1;
                valdata.LineNo = valLine;
                valdata.Price = -Math.Abs(valdata.Price);
            }

            CostData.Data.ImportPODetail = ImportPOCost;
            CostData.userEmail = loginService.activeUser.userName;
            var result = await ImportTrackingServices.InsertImportPODetail(loginService.activeUser.token, CostData);
            if (result.isSuccess == true)
            {
                await _jsModule.InvokeVoidAsync("closePreviewModalImportV2");
                await GetDataPO(ImportPOHeaderData[0].Id);
            }
            else
            {
                await NoticeWithIcon(NotificationType.Error, result.ErrorMessage);

            }

            isLoading = false;
            StateHasChanged();
        }

        #endregion

        #region Add Item

        private void ShowModalItem()
        {
            _visibleItem = true;
            Item = string.Empty;
            ItemName = string.Empty;
            Size = string.Empty;
            IdCategory = string.Empty;
            CategoryName = string.Empty;
            UOM = string.Empty;
            HSCode = string.Empty;
            ItemMasterBrand = string.Empty;
            Qty = 0;
            UnitPrice = 0;
            Box = 0;
            NetWeight = 0;
            GrossWeight = 0;
            TotalNetWeight = 0;
            TotalGrossWeight = 0;
            TotalAmount = 0;
            PcsBox = 0;
            SqmBox = 0;
            TotalPcs = 0;
            TotalSqm = 0;

        }

        private async Task HandleOkItem(MouseEventArgs e)
        {
            _confirmLoadingItem = true;
            await SaveItem();
            await LoadData();
            StateHasChanged();
            _visibleItem = false;
            _confirmLoadingItem = false;

        }

        private void HandleCancelItem(MouseEventArgs e)
        {
            _visibleItem = false;
        }

        private async Task SaveItem()
        {
            var value = Result.ImportPIDetail.Any(item => item.IdCategory == IdCategory);

            if (value == true)
            {
                var checkexist = Result.ImportPIDetail.Any(item => item.IdItem == Item);
                if (checkexist == true)
                {
                    await NoticeWithIcon(NotificationType.Error, "This item already exists..!");
                }
                else if (UnitPrice == 0)
                {
                    await NoticeWithIcon(NotificationType.Error, "Item Price is null..!");
                }
                else
                {
                    QueryModel<ImportPIDetailV2> HeaderData = new QueryModel<ImportPIDetailV2>();
                    HeaderData.Data = new ImportPIDetailV2();
                    HeaderData.Data.IdImportPIHeader = Convert.ToInt32(Id);
                    HeaderData.Data.IdItem = Item;
                    HeaderData.Data.ItemName = ItemName;
                    HeaderData.Data.Size = Size;
                    HeaderData.Data.UOM = UOM;
                    HeaderData.Data.HSCode = HSCode;
                    HeaderData.Data.UnitPrice = UnitPrice;
                    HeaderData.Data.CartonBox = Box;
                    HeaderData.Data.PcsBox = PcsBox;
                    HeaderData.Data.SqmBox = SqmBox;
                    HeaderData.Data.Qty = Qty;
                    HeaderData.Data.NetWeight = NetWeight;
                    HeaderData.Data.GrossWeight = GrossWeight;
                    HeaderData.Data.TotalNetWeight = TotalNetWeight;
                    HeaderData.Data.TotalGrossWeight = TotalGrossWeight;
                    HeaderData.Data.TotalPcs = TotalPcs;
                    HeaderData.Data.TotalSqm = TotalSqm;
                    HeaderData.Data.Amount = TotalAmount;
                    HeaderData.Data.IdCategory = IdCategory;
                    HeaderData.Data.CategoryName = CategoryName;
                    HeaderData.Data.ItemMasterBrand = ItemMasterBrand;

                    HeaderData.userEmail = loginService.activeUser.userName;
                    await ImportTrackingServices.InsertImportPIDetail(loginService.activeUser.token, HeaderData);
                }
            }
            else
            {
                await NoticeWithIcon(NotificationType.Error, "The category must be the same as the PI..!");
            }



            StateHasChanged();
        }

        private async Task HandleInputItem(ChangeEventArgs e)
        {
            item = e.Value.ToString();
            await CheckItem();
        }

        private async Task CheckItem()
        {
            loadingitem = true;

            QueryModel<ImportDataV2> valdata = new QueryModel<ImportDataV2>();
            valdata.Data = new ImportDataV2();

            ImportDetailV2 valData = new ImportDetailV2();
            valData.IdItem = item;
            valdata.Data.ImportDetail.Add(valData);

            var getItem = await ImportTrackingServices.GetItem(loginService.activeUser.token, valdata);
            if (getItem.Data != null)
            {
                foreach (var valitem in getItem.Data.Data)
                {
                    ItemName = valitem.itemName;
                    UOM = valitem.purchaseUOM;
                    HSCode = valitem.hSCode;
                    IdCategory = valitem.categoryCode;
                    CategoryName = valitem.categoryName;
                    ItemMasterBrand = valitem.masterBrandName;
                }
                itemActive = true;


                ImportPIPriceRequest value = new ImportPIPriceRequest();
                QueryModel<List<ImportPIPriceRequest>> Reitem = new QueryModel<List<ImportPIPriceRequest>>();
                Reitem.Data = new List<ImportPIPriceRequest>();

                value.ItemNo = item;
                value.VendorNo = Result.ImportPIHeader.IdVendor;
                value.StoreGroup = Result.ImportPIHeader.IdSite;
                value.StartDate = DateTime.Now;
                value.PurhaseUOM = UOM;
                value.SalesUOM = string.Empty;
                value.FphNo = string.Empty;
                value.Currency = Result.ImportPIHeader.IdCurrency;
                Reitem.Data.Add(value);

                var getDataPrice = await ImportTrackingServices.GetPrice(loginService.activeUser.token, Reitem);
                if (getDataPrice.Data != null)
                {
                    UnitPrice = getDataPrice?.Data?.Data?.FirstOrDefault()?.DirectUnitCost ?? 0;
                }

            }
            else
            {
                itemActive = false;
            }
            loadingitem = false;
            StateHasChanged();
        }

        #endregion

        #region Edit Item

        private void ShowModalEditItem(string item, string itemname, string idcategory, string categoryname, string size, string uom, string hscode, string masterbrand, decimal qty,
            decimal unitprice, decimal box, decimal netweight, decimal grossweight, decimal totalnetweight, decimal totalgrossweight, decimal totalamaount, decimal pcsbox, decimal sqmbox, decimal totalpcs, decimal totalsqm)
        {
            _visibleEditItem = true;
            Item = item;
            ItemName = itemname;
            IdCategory = idcategory;
            CategoryName = categoryname;
            Size = size;
            UOM = uom;
            HSCode = hscode;
            ItemMasterBrand = masterbrand;
            Qty = qty;
            UnitPrice = unitprice;
            Box = box;
            NetWeight = netweight;
            GrossWeight = grossweight;
            TotalNetWeight = totalnetweight;
            TotalGrossWeight = totalgrossweight;
            TotalAmount = totalamaount;

            PcsBox = pcsbox;
            SqmBox = sqmbox;
            TotalPcs = totalpcs;
            TotalSqm = totalsqm;


        }

        private async Task HandleOkEditItem(MouseEventArgs e)
        {
            _confirmLoadingEditItem = true;

            await EditItem();
            await LoadData();
         
            _visibleEditItem = false;
            _confirmLoadingEditItem = false;

            Item = string.Empty;
            ItemName = string.Empty;
            IdCategory = string.Empty;
            CategoryName = string.Empty;
            Size = string.Empty;
            UOM = string.Empty;
            HSCode = string.Empty;
            ItemMasterBrand = string.Empty;
            Qty = 0;
            UnitPrice = 0;
            Box = 0;
            NetWeight = 0;
            GrossWeight = 0;
            TotalNetWeight = 0;
            TotalGrossWeight = 0;
            TotalAmount = 0;

            PcsBox = 0;
            SqmBox = 0;
            TotalPcs = 0;
            TotalSqm = 0;

            StateHasChanged();

        }

        private void HandleCancelEditItem(MouseEventArgs e)
        {
            _visibleEditItem = false;
            Item = string.Empty;
            ItemName = string.Empty;
            IdCategory = string.Empty;
            CategoryName = string.Empty;
            Size = string.Empty;
            UOM = string.Empty;
            HSCode = string.Empty;
            ItemMasterBrand = string.Empty;
            Qty = 0;
            UnitPrice = 0;
            Box = 0;
            NetWeight = 0;
            GrossWeight = 0;
            TotalNetWeight = 0;
            TotalGrossWeight = 0;
            TotalAmount = 0;

            PcsBox = 0;
            SqmBox = 0;
            TotalPcs = 0;
            TotalSqm = 0;
        }

        private async Task EditItem()
        {      
            QueryModel<ImportPIDetailV2> HeaderData = new QueryModel<ImportPIDetailV2>();
            HeaderData.Data = new ImportPIDetailV2();
            HeaderData.Data.IdImportPIHeader = Convert.ToInt32(Id);
            HeaderData.Data.IdItem = Item;
            HeaderData.Data.ItemName = ItemName;
            HeaderData.Data.Size = Size;
            HeaderData.Data.UOM = UOM;
            HeaderData.Data.HSCode = HSCode;
            HeaderData.Data.UnitPrice = UnitPrice;
            HeaderData.Data.CartonBox = Box;
            HeaderData.Data.PcsBox = PcsBox;
            HeaderData.Data.SqmBox = SqmBox;
            HeaderData.Data.Qty = Qty;
            HeaderData.Data.NetWeight = NetWeight;
            HeaderData.Data.GrossWeight = GrossWeight;
            HeaderData.Data.TotalNetWeight = TotalNetWeight;
            HeaderData.Data.TotalGrossWeight = TotalGrossWeight;
            HeaderData.Data.TotalPcs = TotalPcs;
            HeaderData.Data.TotalSqm = TotalSqm;
            HeaderData.Data.Amount = TotalAmount;
            HeaderData.Data.IdCategory = IdCategory;
            HeaderData.Data.CategoryName = CategoryName;
            HeaderData.Data.ItemMasterBrand = ItemMasterBrand;

            HeaderData.userEmail = loginService.activeUser.userName;
            await ImportTrackingServices.UpdateImportPIDetail(loginService.activeUser.token, HeaderData);
              
            StateHasChanged();
        }

        private void OnchangeDataNonCeramic()
        {
            try
            {
                //TotalNetWeight = NetWeight * Qty;
                //TotalGrossWeight = GrossWeight * Qty;
                TotalAmount = Qty * UnitPrice;
            }
            catch(Exception ex) 
            {
                NoticeWithIcon(NotificationType.Error, ex.Message);
            }
            StateHasChanged();
        }

        private void OnchangeDataCeramic()
        {
            try
            {
                GrossWeight = NetWeight * Qty;
                TotalPcs = PcsBox * Qty;
                TotalSqm = SqmBox * Qty;
                TotalAmount = TotalSqm * UnitPrice;
            }
            catch (Exception ex)
            {
                NoticeWithIcon(NotificationType.Error, ex.Message);
            }
            StateHasChanged();
        }


        #endregion

        #region DeleteItem

        private void ShowModalDeleteItem(string valdataitem, string idCategory)
        {
            _visibleDeleteItem = true;
            Item = valdataitem;
            IdCategory= idCategory;
        }

        private async Task HandleOkDeleteItem(MouseEventArgs e)
        {
            loading = true;
            await DeleteItem();
            await LoadData();
            StateHasChanged();
            _visibleDeleteItem = false;
            Item = string.Empty;
            IdCategory = string.Empty;
            loading = false;

        }

        private void HandleCancelDeleteItem(MouseEventArgs e)
        {
            _visibleDeleteItem = false;
            Item = string.Empty;
            IdCategory = string.Empty;
        }

        private async Task DeleteItem()
        {
            QueryModel<ImportPIDetailV2> HeaderData = new QueryModel<ImportPIDetailV2>();
            HeaderData.Data = new ImportPIDetailV2();
            HeaderData.Data.IdImportPIHeader = Convert.ToInt32(Id);
            HeaderData.Data.IdItem = Item;
            HeaderData.Data.IdCategory = IdCategory;

            HeaderData.userEmail = loginService.activeUser.userName;
            await ImportTrackingServices.UpdateImportPIDetailStatus(loginService.activeUser.token, HeaderData);
             
            StateHasChanged();
        }

        #endregion

        #region EditPOCost
        private void ShowModalEditPOCost(string idpo, int LineNo, string item, string des, decimal price, bool excludeprint)
        {
            _visibleEditPOCost = true;
            IdPO = idpo;
            LinePO = LineNo;
            itemPO = item;
            DescriptPO = des;
            PricePO = price;
            ExcludePrint = excludeprint;
        }

        private async Task HandleOkEditPOCost(MouseEventArgs e)
        {
            isLoading = true;
            await EditPOCost();
            await GetDataPO(IdPO);
            StateHasChanged();
            _visibleEditPOCost = false;
            IdPO = string.Empty;
            LinePO = 0;
            DescriptPO = string.Empty;
            PricePO = 0;
            ExcludePrint = false;
            isLoading = false;

        }

        private void HandleCancelEditPOCost(MouseEventArgs e)
        {
            _visibleEditPOCost = false;
            IdPO = string.Empty;
            LinePO = 0;
            itemPO = string.Empty;
            DescriptPO = string.Empty;
            PricePO = 0;
            ExcludePrint = false;
        }

        private async Task EditPOCost()
        {
            QueryModel<ImportPODetailV2> HeaderData = new QueryModel<ImportPODetailV2>();
            HeaderData.Data = new ImportPODetailV2();
            HeaderData.Data.Id = IdPO;
            HeaderData.Data.LineNo = LinePO;
            HeaderData.Data.Price = -Math.Abs(PricePO);
            HeaderData.Data.ExcludePrint = ExcludePrint;

            HeaderData.userEmail = loginService.activeUser.userName;
            await ImportTrackingServices.UpdateImportPODetailCost(loginService.activeUser.token, HeaderData);

            StateHasChanged();
        }

        #endregion

        #region AddAnalisa
        private void ShowModalAddAnalisa()
        {
            _visibleAddAnalisa = true;
        }

        private async Task HandleOkAddAnalisa(MouseEventArgs e)
        {
            loading = true;
            await AddAnalisa();
            await LoadData();
            StateHasChanged();
            _visibleAddAnalisa = false;
            inputFileId = Guid.NewGuid();
            loading = false;

        }

        private void HandleCancelAddAnalisa(MouseEventArgs e)
        {
            _visibleAddAnalisa = false;
            inputFileId = Guid.NewGuid();
            StateHasChanged();
        }

        private async Task AddAnalisa()
        {
            try
            {
                ImportPIHeaderFileV2 File = new();
                var datafileanalisa = FileImportAnalisa.OpenReadStream(5242880);
                var fileBytesanalisa = new byte[datafileanalisa.Length];
                await datafileanalisa.ReadAsync(fileBytesanalisa, 0, (int)fileBytesanalisa.Length);

                File.fileContent = fileBytesanalisa;
                File.Size = Convert.ToInt32(FileImportAnalisa.Size);
                File.FileName = FileImportAnalisa.Name;
                File.FileType = FileImportAnalisa.ContentType;

                QueryModel<ImportPIDataV2> Import = new QueryModel<ImportPIDataV2>();
                Import.Data = new ImportPIDataV2();
                Import.Data.ImportPIHeader.Id = Convert.ToInt32(Id);
                Import.Data.ImportAnalisaFile.Add(File);
                Import.userEmail = loginService.activeUser.userName;
                var result = await ImportTrackingServices.InsertImportAnalisa(loginService.activeUser.token, Import);
            }
            catch (Exception ex)
            {
                await NoticeWithIcon(NotificationType.Error, ex.Message);
            }

            StateHasChanged();
        }

        public async Task OnInputFileChangeAnalisa(InputFileChangeEventArgs e)
        {
            isLoading = true;
            alertMessage = null;
            try
            {
                if (e.File != null && e.File.Size > 5242880)
                {
                    isLoading = false;
                    inputFileId = Guid.NewGuid();
                    StateHasChanged();
                    await NoticeWithIcon(NotificationType.Error, "Maximum File Size 5Mb !");
                }
                else
                {                
                    FileImportAnalisa = e.File;
                }
            }
            catch (Exception ex)
            {
                await NoticeWithIcon(NotificationType.Error, ex.Message.ToString());
                StateHasChanged();
            }
            isLoading = false;
        }

        #endregion

        #region DeletePoCost
        private void ShowModalDeletePOCost(string idpo, int LineNo, string item, string des, decimal price)
        {
            _visibleDeletePOCost = true;
            IdPO = idpo;
            LinePO = LineNo;
            itemPO = item;
            DescriptPO = des;
            PricePO = price;

        }

        private async Task HandleOkDeletePOCost(MouseEventArgs e)
        {
            loading = true;
            await DeletePOCost();
            await GetDataPO(IdPO);
            StateHasChanged();
            _visibleDeletePOCost = false;
            IdPO = string.Empty;
            LinePO = 0;
            DescriptPO = string.Empty;
            PricePO = 0;
            loading = false;

        }

        private void HandleCancelDeletePOCost(MouseEventArgs e)
        {
            _visibleDeletePOCost = false;
            IdPO = string.Empty;
            LinePO = 0;
            itemPO = string.Empty;
            DescriptPO = string.Empty;
            PricePO = 0;
        }

        private async Task DeletePOCost()
        {
            QueryModel<ImportPODetailV2> HeaderData = new QueryModel<ImportPODetailV2>();
            HeaderData.Data = new ImportPODetailV2();
            HeaderData.Data.Id = IdPO;
            HeaderData.Data.LineNo = LinePO;

            HeaderData.userEmail = loginService.activeUser.userName;
            await ImportTrackingServices.UpdateImportPODetailCostStatus(loginService.activeUser.token, HeaderData);

            StateHasChanged();
        }

        #endregion

        #region Edit Remarks

        private void ShowModalEditRemarks()
        {
            _visibleEditRemarks = true;
            Incoterm = Result.ImportPIRemarks.Incoterm;
            TermOfPayment = Result.ImportPIRemarks.TermOfPayment;
            PortOfLoading = Result.ImportPIRemarks.PortOfLoading;
            Destination = Result.ImportPIRemarks.Destination;
            DeliveryTime = Result.ImportPIRemarks.DeliveryTime;
            PartialShipment = Result.ImportPIRemarks.PartialShipment;
            Transhipment = Result.ImportPIRemarks.Transhipment;
            BrandMarks = Result.ImportPIRemarks.BrandMarks;
            EBSCIC = Result.ImportPIRemarks.EBSCIC;
            NotesPI = Result.ImportPIRemarks.Notes;

        }

        private async Task HandleOkEditRemarks(MouseEventArgs e)
        {
            loading = true;
            await EditRemarks();
            await LoadData();
            StateHasChanged();
            _visibleEditRemarks = false;
            Incoterm = string.Empty;
            TermOfPayment = string.Empty;
            PortOfLoading = string.Empty;
            Destination = string.Empty;
            DeliveryTime = string.Empty;
            PartialShipment = string.Empty;
            Transhipment = string.Empty;
            BrandMarks = string.Empty;
            EBSCIC = string.Empty;
            NotesPI = string.Empty;

            loading = false;

        }

        private void HandleCancelEditRemarks(MouseEventArgs e)
        {
            _visibleEditRemarks = false;
            Incoterm = string.Empty;
            TermOfPayment = string.Empty;
            PortOfLoading = string.Empty;
            Destination = string.Empty;
            DeliveryTime = string.Empty;
            PartialShipment = string.Empty;
            Transhipment = string.Empty;
            BrandMarks = string.Empty;
            EBSCIC = string.Empty;
            NotesPI = string.Empty;
        }

        private async Task EditRemarks()
        {
            QueryModel<ImportPIRemarksV2> HeaderData = new QueryModel<ImportPIRemarksV2>();
            HeaderData.Data = new ImportPIRemarksV2();
            HeaderData.Data.IdImportPIHeader = Convert.ToInt32(Id);
            HeaderData.Data.Incoterm = Incoterm;
            HeaderData.Data.TermOfPayment = TermOfPayment;
            HeaderData.Data.PortOfLoading = PortOfLoading;
            HeaderData.Data.Destination = Destination;
            HeaderData.Data.DeliveryTime = DeliveryTime;
            HeaderData.Data.PartialShipment = PartialShipment;
            HeaderData.Data.Transhipment = Transhipment;
            HeaderData.Data.BrandMarks = BrandMarks;
            HeaderData.Data.EBSCIC = EBSCIC;
            HeaderData.Data.Notes = NotesPI;

            HeaderData.userEmail = loginService.activeUser.userName;
            await ImportTrackingServices.UpdateImportPIRemarks(loginService.activeUser.token, HeaderData);

            StateHasChanged();
        }

        #endregion

        #region Edit Seller Bank

        private void ShowModalEditSeller()
        {
            _visibleEditSeller = true;
            Beneficiary = Result.ImportPISellerBank.Beneficiary;
            Address = Result.ImportPISellerBank.Address;
            Bank = Result.ImportPISellerBank.Bank;
            BankAddress = Result.ImportPISellerBank.BankAddress;
            BillTo = Result.ImportPISellerBank.BillTo;
            AccountNo = Result.ImportPISellerBank.AccountNo;
            SwiftCode = Result.ImportPISellerBank.SwiftCode;


        }

        private async Task HandleOkEditSeller(MouseEventArgs e)
        {
            loading = true;
            await EditSeller();
            await LoadData();
            StateHasChanged();
            _visibleEditSeller = false;
            Beneficiary = string.Empty;
            Address = string.Empty;
            Bank = string.Empty;
            BankAddress = string.Empty;
            BillTo = string.Empty;
            AccountNo = string.Empty;
            SwiftCode = string.Empty;

            loading = false;

        }

        private void HandleCancelEditSeller(MouseEventArgs e)
        {
            _visibleEditSeller = false;
            Beneficiary = string.Empty;
            Address = string.Empty;
            Bank = string.Empty;
            BankAddress = string.Empty;
            BillTo = string.Empty;
            AccountNo = string.Empty;
            SwiftCode = string.Empty;
        }

        private async Task EditSeller()
        {
            QueryModel<ImportPISellerBankV2> HeaderData = new QueryModel<ImportPISellerBankV2>();
            HeaderData.Data = new ImportPISellerBankV2();
            HeaderData.Data.IdImportPIHeader = Convert.ToInt32(Id);
            HeaderData.Data.Beneficiary = Beneficiary;
            HeaderData.Data.Address = Address;
            HeaderData.Data.Bank = Bank;
            HeaderData.Data.BankAddress = BankAddress;
            HeaderData.Data.BillTo = BillTo;
            HeaderData.Data.AccountNo = AccountNo;
            HeaderData.Data.SwiftCode = SwiftCode;

            HeaderData.userEmail = loginService.activeUser.userName;
            await ImportTrackingServices.UpdateImportPISellerBank(loginService.activeUser.token, HeaderData);

            StateHasChanged();
        }

        #endregion

        #region Edit Container

        private void ShowModalEditContainer(int id)
        {
            _visibleEditContainer = true;
            IdCont = id;

            Sizes = Result.ImportPIContainer.Where(x => x.Id == id).FirstOrDefault()?.Sizes ?? 0;
            Total = Result.ImportPIContainer.Where(x => x.Id == id).FirstOrDefault()?.Total ?? 0;
            Type = Result.ImportPIContainer.Where(x => x.Id == id).FirstOrDefault()?.Type ?? string.Empty;
        }

        private async Task HandleOkEditContainer(MouseEventArgs e)
        {
            loading = true;
            await EditContainer();
            await LoadData();
            StateHasChanged();
            _visibleEditContainer = false;
            IdCont = 0;
            Sizes = 0;
            Total = 0;
            Type = string.Empty;

            loading = false;

        }

        private void HandleCancelEditContainer(MouseEventArgs e)
        {
            _visibleEditContainer = false;
            IdCont = 0;
            Sizes = 0;
            Total = 0;
            Type = string.Empty;
        }

        private async Task EditContainer()
        {
            QueryModel<ImportPIContainerV2> HeaderData = new QueryModel<ImportPIContainerV2>();
            HeaderData.Data = new ImportPIContainerV2();
            HeaderData.Data.IdImportPIHeader = Convert.ToInt32(Id);
            HeaderData.Data.Id = IdCont;
            HeaderData.Data.Sizes = Sizes;
            HeaderData.Data.Total = Total;
            HeaderData.Data.Type = Type;

            HeaderData.userEmail = loginService.activeUser.userName;
            await ImportTrackingServices.UpdateImportPIContainer(loginService.activeUser.token, HeaderData);

            StateHasChanged();
        }


        #endregion

        #region history status

        private async void ShowModalHistoryStatus()
        {
            _visibleHistoryStatus = true;
            await GetImportTrackingPI();
        }

        private async Task HandleOkHistoryStatus(MouseEventArgs e)
        {
            _confirmLoadingHistoryStatus = true;
            StateHasChanged();
            _visibleHistoryStatus = false;
            _confirmLoadingHistoryStatus = false;
        }

        private void HandleCancelHistoryStatus(MouseEventArgs e)
        {
            _visibleHistoryStatus = false;
        }



        #endregion

        #region Edit PI Other

        private void ShowModalEditPIOther()
        {
            _visibleEditPIOther= true;

            IdCurrency = Result.ImportPIHeader.IdCurrency;
            IdSite = Result.ImportPIHeader.IdSite;
            SiteName = Result.ImportPIHeader.SiteName;
            InvoiceNumber = Result.ImportPIHeader.InvoiceNumber;
            InvoiceDate = Result.ImportPIHeader.InvoiceDate;
            SellerTelp = Result.ImportPIHeader.SellerTelp;
            SellerSalesPerson = Result.ImportPIHeader.SellerSalesPerson;
            TypeCeramic = Result.ImportPIHeader.Type;
        }

        private async Task HandleOkEditPIOther(MouseEventArgs e)
        {
            loading = true;
            await EditPIOther();
            await LoadData();
            StateHasChanged();
            _visibleEditPIOther = false;
            IdCurrency = 0;
            TypeCeramic = 0;
            IdSite = string.Empty;
            SiteName = string.Empty;
            InvoiceNumber = string.Empty;
            InvoiceDate = string.Empty;
            SellerTelp = string.Empty;
            SellerSalesPerson = string.Empty;

            loading = false;

        }

        private void HandleCancelEditPIOther(MouseEventArgs e)
        {
            _visibleEditPIOther = false;
            IdCurrency = 0;
            TypeCeramic = 0;
            IdSite = string.Empty;
            SiteName = string.Empty;
            InvoiceNumber = string.Empty;
            InvoiceDate = string.Empty;
            SellerTelp = string.Empty;
            SellerSalesPerson = string.Empty;

        }

        private async Task EditPIOther()
        {
            QueryModel<ImportPIHeaderV2> HeaderData = new QueryModel<ImportPIHeaderV2>();
            HeaderData.Data = new ImportPIHeaderV2();
            HeaderData.Data.Id = Convert.ToInt32(Id);
            HeaderData.Data.Type = TypeCeramic;
            HeaderData.Data.IdCurrency = IdCurrency;
            HeaderData.Data.IdSite = IdSite;
            HeaderData.Data.SiteName = loginService.locationsList.Where(x => x.locationId == IdSite)?.FirstOrDefault().locationName ?? string.Empty;
            HeaderData.Data.InvoiceNumber = InvoiceNumber;
            HeaderData.Data.InvoiceDate = InvoiceDate;
            HeaderData.Data.SellerTelp = SellerTelp;
            HeaderData.Data.SellerSalesPerson = SellerSalesPerson;

            HeaderData.userEmail = loginService.activeUser.userName;
            await ImportTrackingServices.UpdateImportPIHeaderOther(loginService.activeUser.token, HeaderData);

            StateHasChanged();
        }


        #endregion

        #region Edit OtherCost

        private void ShowModalEditPIOtherCost(int id)
        {
            _visibleEditPIOtherCost = true;
            IdCost = id;

            ValueName = Result.ImportPIOtherCost.Where(x => x.Id == id).FirstOrDefault()?.ValueName ?? string.Empty;
            ValueCost = Result.ImportPIOtherCost.Where(x => x.Id == id).FirstOrDefault()?.ValueCost ?? 0;
            PrintTotalPIAmount = Result.ImportPIOtherCost.Where(x => x.Id == id).FirstOrDefault()?.PrintTotalPIAmount ?? false;
            PrintText = Result.ImportPIOtherCost.Where(x => x.Id == id).FirstOrDefault()?.PrintText ?? string.Empty;

        }

        private async Task HandleOkEditPIOtherCost(MouseEventArgs e)
        {
            loading = true;
            await EditPIOtherCost();
            await LoadData();
            StateHasChanged();
            _visibleEditPIOtherCost = false;
            IdCost = 0;
            ValueName = string.Empty;
            ValueCost =  0;
            PrintTotalPIAmount = false;
            PrintText = string.Empty;
            loading = false;

        }

        private void HandleCancelEditPIOtherCost(MouseEventArgs e)
        {
            _visibleEditPIOtherCost = false;
            IdCost = 0;
            ValueName = string.Empty;
            ValueCost = 0;
            PrintTotalPIAmount = false;
            PrintText = string.Empty;
        }

        private async Task EditPIOtherCost()
        {
            QueryModel<ImportPIOtherCostV2> HeaderData = new QueryModel<ImportPIOtherCostV2>();
            HeaderData.Data = new ImportPIOtherCostV2();
            HeaderData.Data.IdImportPIHeader = Convert.ToInt32(Id);
            HeaderData.Data.Id = IdCost;
            HeaderData.Data.ValueName = ValueName;
            HeaderData.Data.ValueCost = ValueCost;
            HeaderData.Data.PrintTotalPIAmount = PrintTotalPIAmount;
            HeaderData.Data.PrintText = PrintText;

            HeaderData.userEmail = loginService.activeUser.userName;
            await ImportTrackingServices.UpdateImportPIOtherCost(loginService.activeUser.token, HeaderData);

            StateHasChanged();
        }


        #endregion

        #region Delete PI OtherCost

        private void ShowModalDeletePIOtherCost(int idcost)
        {
            _visibleDeletePIOther = true;
            IdCost = idcost;

        }

        private async Task HandleOkDeletePIOtherCost(MouseEventArgs e)
        {
            _confirmLoadingDeletePIOther = true;
            await DeletePIOtherCost();
            await LoadData();
            StateHasChanged();
            _visibleDeletePIOther = false;
            IdCost = 0;
            _confirmLoadingDeletePIOther = false;

        }

        private void HandleCancelDeletePIOtherCost(MouseEventArgs e)
        {
            _visibleDeletePIOther = false;
            IdCost = 0;

        }

        private async Task DeletePIOtherCost()
        {
            QueryModel<ImportPIOtherCostV2> HeaderData = new QueryModel<ImportPIOtherCostV2>();
            HeaderData.Data = new ImportPIOtherCostV2();
            HeaderData.Data.IdImportPIHeader = Convert.ToInt32(Id);
            HeaderData.Data.Id = IdCost;

            HeaderData.userEmail = loginService.activeUser.userName;
            await ImportTrackingServices.UpdateImportPIOtherCostStatus(loginService.activeUser.token, HeaderData);

            StateHasChanged();
        }

        #endregion

        #region Delete Container

        private void ShowModalDeleteContainer(int idcost)
        {
            _visibleDeleteContainer = true;
            IdCont = idcost;

        }

        private async Task HandleOkDeleteContainer(MouseEventArgs e)
        {
            _confirmLoadingDeleteContainer = true;
            await DeleteContainer();
            await LoadData();
            StateHasChanged();
            _visibleDeleteContainer = false;
            _confirmLoadingDeleteContainer = false;
            IdCont = 0;

        }

        private void HandleCancelDeleteContainer(MouseEventArgs e)
        {
            _visibleDeleteContainer = false;
            IdCont = 0;

        }

        private async Task DeleteContainer()
        {
            QueryModel<ImportPIContainerV2> HeaderData = new QueryModel<ImportPIContainerV2>();
            HeaderData.Data = new ImportPIContainerV2();
            HeaderData.Data.IdImportPIHeader = Convert.ToInt32(Id);
            HeaderData.Data.Id = IdCont;

            HeaderData.userEmail = loginService.activeUser.userName;
            await ImportTrackingServices.UpdateImportPIContainerStatus(loginService.activeUser.token, HeaderData);

            StateHasChanged();
        }

        #endregion

        #region Edit Notes

        private void ShowModalEditPONotes(string idPO, string notes)
        {
            _visibleEditPONotes = true;

            IdPO = idPO;
            Notes = notes;

        }

        private async Task HandleOkEditPONotes(MouseEventArgs e)
        {
            loading = true;
            await EditPONotes();
            await LoadData();
            await GetDataPO(IdPO);
            StateHasChanged();
            _visibleEditPONotes = false;
            IdPO = string.Empty;
            Notes = string.Empty;
            loading = false;

        }

        private void HandleCancelEditPONotes(MouseEventArgs e)
        {
            _visibleEditPONotes = false;
            IdPO = string.Empty;
            Notes = string.Empty;

        }

        private async Task EditPONotes()
        {
            if (Notes.Length < 160)
            {
                QueryModel<ImportPOHeaderV2> HeaderData = new QueryModel<ImportPOHeaderV2>();
                HeaderData.Data = new ImportPOHeaderV2();
                HeaderData.Data.Id = IdPO;
                HeaderData.Data.Notes = Notes;

                HeaderData.userEmail = loginService.activeUser.userName;
                await ImportTrackingServices.UpdateImportPONotes(loginService.activeUser.token, HeaderData);
            }


            StateHasChanged();
        }

        #endregion

        private async Task QuotationNonCeramic()
        {
            isLoading = true;
            alertMessage = null;

            QueryModel<ImportPIHeaderV2> ImportDataV2 = new QueryModel<ImportPIHeaderV2>();
            ImportDataV2.Data = new ImportPIHeaderV2();
            ImportDataV2.Data.Id = Convert.ToInt32(Id);

            var data = await ImportTrackingServices.QuotationNonCeramic(loginService.activeUser.token, ImportDataV2);
            if (data.Data != null)
            {
                var contentType = new MemoryStream(data.Data);
                using var streamRef = new DotNetStreamReference(stream: contentType);
                string filename = DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
            }
            else
            {
                alertMessage = data.ErrorMessage.ToString();
            }
           

            isLoading = false;
        }

        private async Task QuotationCeramic()
        {
            isLoading = true;
            alertMessage = null;

            QueryModel<ImportPIHeaderV2> ImportDataV2 = new QueryModel<ImportPIHeaderV2>();
            ImportDataV2.Data = new ImportPIHeaderV2();
            ImportDataV2.Data.Id = Convert.ToInt32(Id);

            var data = await ImportTrackingServices.QuotationCeramic(loginService.activeUser.token, ImportDataV2);
            if (data.Data != null)
            {
                var contentType = new MemoryStream(data.Data);
                using var streamRef = new DotNetStreamReference(stream: contentType);
                string filename = DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
            }
            else
            {
                alertMessage = data.ErrorMessage.ToString();
            }


            isLoading = false;
        }

        private async Task NoticeWithIcon(NotificationType type, string Desc)
        {
            await _notice.Open(new NotificationConfig()
            {
                Message = "Notification",
                Description = Desc,
                Duration = 3,
                NotificationType = type
            });
        }

        private async Task GetMasterPort()
        {
            try
            {
                var data = await ImportTrackingServices.GetPort(loginService.activeUser.token);

                if (data.isSuccess)
                {
                    MasterPort = data.Data;
                }
                else
                {
                    await NoticeWithIcon(NotificationType.Error, "Invalid get data Port from IT..!");
                    StateHasChanged();
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private async Task GetImportTrackingPI()
        {
            StatusResult.Clear();

            QueryModel<ImportPIHeaderTrackingV2> tracking = new QueryModel<ImportPIHeaderTrackingV2>();
            tracking.Data = new ImportPIHeaderTrackingV2();
            tracking.Data.IdImportPIHeader = Convert.ToInt32(Id);

            var data = await ImportTrackingServices.GetImportPIHeaderTracking(loginService.activeUser.token, tracking);
            foreach (var item in data.Data)
            {
                if (item != null)
                {
                    StatusResult.Add(item);
                }
            }

            StateHasChanged();
        }

        private async void DownloadFileSuggest(string path, string fileName, string IdCode)
        {
            isLoading = true;

            try
            {
                QueryModel<ImportPIDataV2> Suggest = new QueryModel<ImportPIDataV2>();
                Suggest.Data = new ImportPIDataV2();
                Suggest.Data.ImportSuggestFile.FilePath = path;

                var tmpVal = await ImportTrackingServices.GetImportSuggestFile(loginService.activeUser.token, Suggest);
                if (tmpVal.Data != null)
                {
                    var contentType = new MemoryStream(tmpVal.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);

                    await _jsModule.InvokeVoidAsync("exportStream", "SuggetsFile_" + IdCode + "_" + fileName, streamRef);
                }

            }
            catch (Exception ex)
            {
                await NoticeWithIcon(NotificationType.Error, ex.Message);
            }
            isLoading = false;

            StateHasChanged();
        }

        private async void DownloadFileAnalisa(string path, string fileName, string IdCode)
        {
            isLoading = true;

            try
            {
                ImportPIHeaderFileV2 File = new ImportPIHeaderFileV2();
                File.FilePath = path;

                QueryModel<ImportPIDataV2> Suggest = new QueryModel<ImportPIDataV2>();
                Suggest.Data = new ImportPIDataV2();
                Suggest.Data.ImportAnalisaFile.Add(File);

                var tmpVal = await ImportTrackingServices.GetImportAnalisaFile(loginService.activeUser.token, Suggest);
                if (tmpVal.Data != null)
                {
                    var contentType = new MemoryStream(tmpVal.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);

                    await _jsModule.InvokeVoidAsync("exportStream", "AnalisaFile_" + IdCode + "_" + fileName, streamRef);
                }

            }
            catch (Exception ex)
            {
                await NoticeWithIcon(NotificationType.Error, ex.Message);
            }
            isLoading = false;

            StateHasChanged();
        }

        private async void DeleteFileAnalisa(int Id)
        {
            isLoading = true;

            try
            {
                QueryModel<ImportPIHeaderFileV2> File = new QueryModel<ImportPIHeaderFileV2>();
                File.Data = new ImportPIHeaderFileV2();
                File.Data.Id = Id;

                var tmpVal = await ImportTrackingServices.DeleteImportAnalisaFile(loginService.activeUser.token, File);
                await LoadData();
                StateHasChanged();
            }
            catch (Exception ex)
            {
                await NoticeWithIcon(NotificationType.Error, ex.Message);
            }
            isLoading = false;

            StateHasChanged();
        }

        private async void DownloadFilePI(string path, string fileName)
        {
            isLoading = true;

            try
            {
                QueryModel<ImportPIDataV2> Suggest = new QueryModel<ImportPIDataV2>();
                Suggest.Data = new ImportPIDataV2();
                Suggest.Data.ImportPIHeaderFile.FilePath = path;

                var tmpVal = await ImportTrackingServices.GetImportPIFile(loginService.activeUser.token, Suggest);
                if (tmpVal.Data != null)
                {
                    var contentType = new MemoryStream(tmpVal.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);

                    await _jsModule.InvokeVoidAsync("exportStream", fileName, streamRef);
                }

            }
            catch (Exception ex)
            {
                await NoticeWithIcon(NotificationType.Error, ex.Message);
            }
            isLoading = false;

            StateHasChanged();
        }

        private void addLineCost()
        {
            ImportPIOtherCostV2 newData = new ImportPIOtherCostV2();

            var selectedOption = Result.ImportPIOtherCost.FirstOrDefault(proc => proc.Id == selectedId);
            if (selectedOption != null)
            {
                var checkdata = ImportPICostTemp.Any(x => x.ValueName == selectedOption.ValueName);
                if (checkdata == false)
                {
                    newData.ValueName = selectedOption.ValueName;
                    newData.ValueCost = selectedOption.ValueCost;
                    ImportPICostTemp.Add(newData);
                    TotalInvoicePI = TotalInvoicePI + selectedOption.ValueCost;
                }
            }
            StateHasChanged();
        }

        private void deleteLineCost(ImportPIOtherCostV2 data)
        {
            ImportPICostTemp.Remove(data);
            TotalInvoicePI = TotalInvoicePI - data.ValueCost;
            StateHasChanged();
        }

        private async Task CalcultePOCost()
        {
            try
            {
                ImportPOCost.Clear();

                QueryModel<ImportPOCost_2_V2> Cost = new QueryModel<ImportPOCost_2_V2>();
                Cost.Data = new ImportPOCost_2_V2();
                Cost.Data.IdImportPI = Convert.ToInt32(Id);
                Cost.Data.OtherCost = TotalInvoicePI;

                var tmpVal = await ImportTrackingServices.GetImportPOCost(loginService.activeUser.token, Cost);
                if (tmpVal.Data != null)
                {
                    var groupData = tmpVal.Data.GroupBy(x => new { x.CostName, x.CostValue })
                        .Select(g => new
                        {
                            CostName = g.Key.CostName,
                            CostValue = g.Key.CostValue
                        }).ToList().OrderBy(x => x.CostValue);

                    foreach (var val in groupData)
                    {
                        ImportPODetailV2 tmpval = new ImportPODetailV2();
                        tmpval.LineType = 1;
                        tmpval.Id = POData.ImportPOHeader.Id;
                        tmpval.LineNo = 0;
                        tmpval.ItemNo = "1109300";
                        tmpval.Quantity = 1;
                        tmpval.Price = val.CostValue;
                        tmpval.Description = val.CostName;
                        tmpval.ExcludePrint = true;
                        ImportPOCost.Add(tmpval);
                    }
                    ShowModalCost();
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private async Task GoBack()
        {
            await JSRuntime.InvokeVoidAsync("history.go", -1);
        }



    }
}
