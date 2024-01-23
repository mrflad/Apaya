using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.PurchaseImport;
using SupplyChainApplication.Shared.DbModel;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Pages.LoginPages;
using Microsoft.AspNetCore.Components.Web;
using SupplyChainApplication.Client.Services.PurchaseImportServices;
using System.Runtime.Intrinsics.Arm;
using SupplyChainApplication.Shared.MainModel.Login;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;

namespace SupplyChainApplication.Client.Pages.PurchaseImportPages.Finance
{
    public partial class BalanceEstimation : ComponentBase
    {
        private ImportBalance DP = new ImportBalance();

        private List<ImportHeaderPI> PIHeaderResult = new List<ImportHeaderPI>();
        private bool otherCost = false;
        decimal percentValue = 0;
        private bool isLoading = false;
        private string alertMessage = "";
        private int isConfirmButtonClicked;
        private bool isModalVisible = false;
        private bool userChoice;
        private string IdSystem = string.Empty;
        private string PoNumber = string.Empty;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        private List<fundReturnFilterValue> advanceFilter = new();
        private bool isAdvancedFilterActive { get; set; } = false;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;

        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;
        IJSObjectReference _jsModule;

        public class fundReturnFilterValue
        {
            public string type { get; set; } = string.Empty;
            public string value { get; set; } = string.Empty;
        }

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            DP.Type = 1;
            //_jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/PurchaseImportPages/Import/OTSTaskImport.razor.js");
            fuelStockPageActive = 1;
            var restRow = await PurchaseImportServices.GetImportOutstandingBalanceTotalRow(DP.Type.ToString(), loginService.activeUser.token, "|*|");
            fuelStockNumberofPages = restRow.Data;
            await LoadData("|*|");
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/BalanceEstimation")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/BalanceEstimation")).moduleId);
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

        private async Task LoadData(string Filter)
        {
            PIHeaderResult.Clear();
            var data = await PurchaseImportServices.GetImportOutstandingBalance(loginService.activeUser.token, DP.Type.ToString(), fuelStockPageActive.ToString(), Filter);
            if (data.Data != null)
            {
                foreach (var item in data.Data)
                {
                    PIHeaderResult.Add(item);
                }
            }
            StateHasChanged();
        }

        private async void Getdata(int id)
        {
            alertMessage = "";
            var data = PIHeaderResult.Where(i => i.Id == id).FirstOrDefault();
            if (data != null)
            {
                DP.IdImportPIHeader = data.Id;
                DP.PINumber = data.InvoiceNumber;
                DP.IdVendor = data.IdVendor;
                DP.VendorName = data.VendorName;
                DP.PIValue = data.TotalAmount;
                DP.FreightCost = data.FreightCost;
                DP.InsuranceCost = data.InsuranceCost;
                DP.RowMD1 = data.RowMD1;
                DP.RowMD1Value = data.RowMD1Value;
                DP.RowMD2 = data.RowMD2;
                DP.RowMD2Value = data.RowMD2Value;
                DP.RowMD3 = data.RowMD3;
                DP.RowMD3Value = data.RowMD3Value;
                DP.GrandTotal = data.GrandTotal;
                IdSystem = data.IdCode;
                PoNumber = data.PONumber;
            }
            GetDPTotal(id.ToString());
            StateHasChanged();
        }

        private void UpdateDPValue()
        {
            DP.BalanceValue = DP.GrandTotal;
            DP.BalanceValueIDR = DP.BalanceValue * DP.Kurs;

            StateHasChanged();
        }

        private void UpdateDPValueIDR(FocusEventArgs e)
        {
            DP.BalanceValueIDR = DP.BalanceValue * DP.Kurs;
            StateHasChanged();
        }

        private async void GetDPTotal(string Id)
        {
            try
            {
                var result = await PurchaseImportServices.GetImportTotalDP(Id, loginService.activeUser.token);
                if (result.isSuccess == true)
                {
                    DP.DPValue = result.Data.DPValue;
                }
                else
                {
                    DP.DPValue = 0;
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
            }
            StateHasChanged();
        }

        private async void ShowOtherCost(bool val)
        {
            otherCost = val;
            UpdateDPValue();
            StateHasChanged();
        }

        private async void SaveData()
        {
            isLoading = true;
            try
            {
                QueryModel<ImportBalance> ImportDP = new QueryModel<ImportBalance>();
                ImportDP.Data = new ImportBalance();

                if (DP.PINumber != "" & DP.IdVendor != "" && DP.Kurs != 0 && DP.BalanceValueIDR != 0 && DP.NoGL != 0)
                {
                    DP.Type = 1;
                    ImportDP.Data = DP;
                    ImportDP.userEmail = loginService.activeUser.userName;
                    ImportDP.userAction = "I";
                    ImportDP.userActionDate = DateTime.Now;
                    var result = await PurchaseImportServices.InsertImportBalance(ImportDP, loginService.activeUser.token);
                    if (result.isSuccess == true)
                    {
                        navigate.NavigateTo("/SummaryBalance");
                        StateHasChanged();
                    }
                    else
                    {
                        alertMessage = result.ErrorMessage;
                        StateHasChanged();
                    }
                }
                else
                {
                    alertMessage = "Data not completed..!!";
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
            }
            isLoading = false;
        }

        private async void Clear()
        {
            isLoading = true;
            try
            {
                DP.PINumber = "";
                PoNumber = "";
                IdSystem = "";
                DP.IdVendor = "";
                DP.VendorName = "";
                DP.Kurs = 0;
                DP.PIValue = 0;
                DP.FreightCost = 0;
                DP.InsuranceCost = 0;
                DP.DPValue = 0;
                DP.RowMD1 = "";
                DP.RowMD1Value = 0;
                DP.RowMD2 = "";
                DP.RowMD2Value = 0;
                DP.RowMD3 = "";
                DP.RowMD3Value = 0;
                DP.BalanceValue = 0;
                DP.BalanceValueIDR = 0;
                DP.GrandTotal = 0;
                DP.NoGL = 0;
                DP.GLDate = DateTime.MinValue;
                alertMessage = "";

            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private void ApproveHeaderAsync()
        {
            isConfirmButtonClicked = 1;
            isModalVisible = true;

            StateHasChanged();
        }

        private async Task HandleUserChoiceAsync(bool choice)
        {
            userChoice = choice;

            if (userChoice == true)
            {
                SaveData();
            }


            isModalVisible = false;

            await LoadData("|*|");
            StateHasChanged();

        }


        private async Task GetPage(int page)
        {
            fundReturnPageActive = page;
            isLoading = true;
            string getFundReturnDocumentParam = string.Empty;

            if (isAdvancedFilterActive)
            {
                string compileCond = "WHERE ";

                foreach (var fil in advanceFilter)
                {
                    if (fil.type.Equals("VendorName"))
                    {
                        compileCond += $"ih.VendorName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("CategoryName"))
                    {
                        compileCond += $"ih.CategoryName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("IdCode"))
                    {
                        compileCond += $"ih.IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("SiteName"))
                    {
                        compileCond += $"ih.SiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("InvoiceNumber"))
                    {
                        compileCond += $"ihpi.InvoiceNumber LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("PONumber"))
                    {
                        compileCond += $"ihpo.PONumber LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Status"))
                    {
                        compileCond += $"mt.StatusName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                }

                compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                //compileCond = $"{activeUser.location}!_!" + compileCond;
                fuelStockPageActive = page;
                await LoadData(compileCond);

            }
            else
            {
                fuelStockPageActive = page;
                await LoadData("|*|");
            }

            isLoading = false;
            StateHasChanged();
        }

        private async Task fundReturnAdvanceFilter()
        {
            try
            {
                if (!advanceFilter.Any(x => x.type.Length < 1))
                {
                    if (advanceFilter.Any(x => !validateInputFilter(x.value)))
                    {
                        await _jsModule.InvokeVoidAsync("showAlert", "Input Value is not Valid !");
                        return;
                    }

                    QueryModel<string> param = new();
                    //fundReturnFilterActive = true;
                    isAdvancedFilterActive = true;
                    isLoading = true;
                    //FundReturnService.fundReturns = new();
                    //FundReturnService.fundReturns.Clear();
                    fundReturnPageActive = 1;

                    string compileCond = "WHERE ";

                    foreach (var fil in advanceFilter)
                    {
                        if (fil.type.Equals("VendorName"))
                        {
                            compileCond += $"ih.VendorName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("CategoryName"))
                        {
                            compileCond += $"ih.CategoryName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("IdCode"))
                        {
                            compileCond += $"ih.IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("SiteName"))
                        {
                            compileCond += $"ih.SiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("InvoiceNumber"))
                        {
                            compileCond += $"ipih.InvoiceNumber LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("PONumber"))
                        {
                            compileCond += $"ipoh.PONumber LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("Status"))
                        {
                            compileCond += $"ms.StatusName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await LoadData(compileCond);


                    var frpz = await PurchaseImportServices.GetImportOutstandingBalanceTotalRow(DP.Type.ToString(), loginService.activeUser.token, compileCond);
                    fuelStockNumberofPages = frpz.Data;

                    isLoading = false;
                    StateHasChanged();
                }
                else
                {
                    await _jsModule.InvokeVoidAsync("showAlert", "Please Select Filter Type !");
                }
            }
            catch (Exception ex)
            {
                isLoading = false;
                StateHasChanged();
                await _jsModule.InvokeVoidAsync("showAlert", $"Error : {ex.Message} from {ex.Source} {ex.InnerException} !");
            }
        }

        private async Task resetFundReturnFilter()
        {
            try
            {
                isLoading = true;
                //fundReturnFilterActive = false;
                isAdvancedFilterActive = false;
                fundReturnPageActive = 1;
                QueryModel<string> param = new();


                var restRow = await PurchaseImportServices.GetImportOutstandingBalanceTotalRow(DP.Type.ToString(), loginService.activeUser.token, "|*|");
                fuelStockNumberofPages = restRow.Data;

                await LoadData("|*|");

                isLoading = false;
                advanceFilter.Clear();
                advanceFilter.Add(new());
                StateHasChanged();
            }
            catch (Exception ex)
            {
                isLoading = false;
                StateHasChanged();
                await _jsModule.InvokeVoidAsync("showAlert", $"Error : {ex.Message} from {ex.Source} {ex.InnerException} !");
            }
        }

        private bool validateInputFilter(string paramValue)
        {
            //if (paramValue.Any(x => !char.IsLetterOrDigit(x)))
            //    return false;

            if (paramValue.Length < 1)
                return false;

            return true;
        }



    }
}
