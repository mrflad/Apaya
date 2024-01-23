using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.PurchaseImport;
using SupplyChainApplication.Shared.DbModel;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Pages.LoginPages;
using Microsoft.AspNetCore.Components.Web;
using SupplyChainApplication.Shared.MainModel.Login;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.Globalization;

namespace SupplyChainApplication.Client.Pages.PurchaseImportPages.Finance
{
    public partial class DownPayment : ComponentBase
    {
        private ImportDownPayment DP = new ImportDownPayment();

        private List<ImportHeaderPI> PIHeaderResult = new List<ImportHeaderPI>();
        private string selectedDPType = "1";
        private bool otherCost = false;
        decimal percentValue = 0;
        private bool isLoading = false;
        private string alertMessage = "";
        private string IdSystem = string.Empty;
        private string PoNumber = string.Empty;
        private bool isModalVisible = false;
        private bool userChoice;
        private int kurs = 0;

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
            //_jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/PurchaseImportPages/Import/OTSTaskImport.razor.js");
            fuelStockPageActive = 1;
            var restRow = await PurchaseImportServices.GetImportOutstandingDownPaymentTotalRow(loginService.activeUser.token, "|*|");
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/DownPayment")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/DownPayment")).moduleId);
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
            var data = await PurchaseImportServices.GetImportOutstandingDownPayment(loginService.activeUser.token, fuelStockPageActive.ToString(), Filter);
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
            var data = PIHeaderResult.Where(i => i.Id == id);
            if (data != null)
            {
                foreach (var value in data)
                {
                    DP.IdImportPIHeader = value.Id;
                    DP.PINumber = value.InvoiceNumber;
                    DP.IdVendor = value.IdVendor;
                    DP.VendorName = value.VendorName;
                    DP.PIValue = value.TotalAmount;
                    DP.FreightCost = value.FreightCost;
                    DP.InsuranceCost = value.InsuranceCost;
                    DP.RowMD1 = value.RowMD1;
                    DP.RowMD1Value = value.RowMD1Value;
                    DP.RowMD2 = value.RowMD2;
                    DP.RowMD2Value = value.RowMD2Value;
                    DP.RowMD3 = value.RowMD3;
                    DP.RowMD3Value = value.RowMD3Value;
                    DP.GrandTotal = value.GrandTotal;
                    IdSystem = value.IdCode;
                    PoNumber = value.PONumber;
                }
            }
            StateHasChanged();
        }

        private void UpdateDPValue(FocusEventArgs e)    
        {
            if (selectedDPType == "1")
            {
                decimal percentage = (percentValue / 100);
                DP.DPValue = Math.Round((percentage * DP.GrandTotal),2);

            }
            StateHasChanged();
        }


        private void UpdateDPValueIDR()
        {
            if (selectedDPType == "1")
            {
                decimal percentage = (percentValue / 100);
                DP.DPValue = Math.Round((percentage * DP.GrandTotal), 2);
            }
            DP.DPValueIDR = DP.DPValue * DP.Kurs;
            StateHasChanged();

        }


        private string DPFormattedKurs
        {
            get => DP.Kurs.ToString("N2");
            set
            {
                if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedValue))
                {
                    DP.Kurs = parsedValue;
                }
                else
                {
                    DP.Kurs = 0; 
                }
            }
        }


        private async void ShowOtherCost(bool val)
        {
            //DP.Others = "";
            //DP.OthersValue = 0;
            otherCost = val;
            StateHasChanged();
        }

        private async void SaveData()
        {
            isLoading = true;
            try
            {
                QueryModel<ImportDownPayment> ImportDP = new QueryModel<ImportDownPayment>();
                ImportDP.Data = new ImportDownPayment();

                if (DP.IdImportPIHeader != 0  && DP.Kurs != 0 && DP.DPValueIDR != 0)
                {
                    ImportDP.Data = DP;
                    ImportDP.userEmail = loginService.activeUser.userName;
                    ImportDP.userAction = "I";
                    ImportDP.userActionDate = DateTime.Now;
                    var result = await PurchaseImportServices.InsertImportDP(ImportDP, loginService.activeUser.token);
                    if (result.isSuccess == true)
                    {
                        navigate.NavigateTo("/SummaryDP");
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
            StateHasChanged();
        }

        private async void Clear()
        {
            isLoading = true;
            try
            {
                DP.IdImportPIHeader = 0;
                DP.PINumber = string.Empty;
                DP.IdVendor = string.Empty;
                DP.VendorName = string.Empty;
                DP.PIValue = 0;
                DP.FreightCost = 0;
                DP.InsuranceCost = 0;
                DP.RowMD1 = string.Empty;
                DP.RowMD1Value = 0;
                DP.RowMD2 = string.Empty;
                DP.RowMD2Value = 0;
                DP.RowMD3 = string.Empty;
                DP.RowMD3Value = 0;
                DP.GrandTotal = 0;
                DP.DPValue = 0;
                DP.DPValueIDR = 0;
                DP.NoGL = 0;
                DP.GLDate = DateTime.MinValue;
                DP.Kurs = 0;
                IdSystem = string.Empty;
                PoNumber = string.Empty;
                alertMessage = "";
               
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
            }
            isLoading = false;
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
            StateHasChanged();

        }

        private void ApproveHeaderAsync()
        {
            if (DP.DPValue > DP.GrandTotal)
            {
                alertMessage = "The DP Value cannot be greater than Grand Total..!";
            }
            else
            {
                isModalVisible = true;
            }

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


                    var frpz = await PurchaseImportServices.GetImportOutstandingDownPaymentTotalRow(loginService.activeUser.token, compileCond);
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


                var restRow = await PurchaseImportServices.GetImportOutstandingDownPaymentTotalRow(loginService.activeUser.token, "|*|");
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
