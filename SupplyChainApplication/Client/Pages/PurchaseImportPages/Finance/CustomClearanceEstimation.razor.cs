using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.PurchaseImport;
using System.Runtime.Intrinsics.Arm;

namespace SupplyChainApplication.Client.Pages.PurchaseImportPages.Finance
{
    public partial class CustomClearanceEstimation : ComponentBase
    {
        ImportCustomClearance Clearance = new ImportCustomClearance();
        List<ImportHeaderPI> PIHeaderResult = new List<ImportHeaderPI>();
        private List<ImportDetailCustomClearance> DetailClearance = new List<ImportDetailCustomClearance>();
        List<ImportMaster> Master = new List<ImportMaster>();

        private string alertMessage = "";
        private bool isLoading = false;
        private string IdSystem = string.Empty;
        private string PoNumber = string.Empty;
        private int isConfirmButtonClicked;
        private bool isModalVisible = false;
        private bool userChoice;
        private string selectedValue = "";
        private int selectedId = 1;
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
            Clearance.Type = 1;
            //_jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/PurchaseImportPages/Import/OTSTaskImport.razor.js");
            fuelStockPageActive = 1;
            var restRow = await PurchaseImportServices.GetImportOutstandingClearanceTotalRow(loginService.activeUser.token, "|*|");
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/CustomClearanceEstimation")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/CustomClearanceEstimation")).moduleId);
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
            Master.Clear();
            var data = await PurchaseImportServices.GetImportOutstandingClearance(loginService.activeUser.token, fuelStockPageActive.ToString(), Filter);
            if (data.Data != null)
            {
                foreach (var item in data.Data)
                {
                    PIHeaderResult.Add(item);
                }
            }

            var dataMaster = await PurchaseImportServices.GetImportMasterCustomClearance(loginService.activeUser.token);
            if (dataMaster.Data != null)
            {
                foreach (var item in dataMaster.Data)
                {
                    Master.Add(item);
                }
            }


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
        private async void Clear()
        {
            isLoading = true;
            try
            {
                Clearance.PINumber = "";
                Clearance.PONumber = "";
                PoNumber = "";
                IdSystem = "";
                Clearance.IdVendor = "";
                Clearance.VendorName = "";
                Clearance.Kurs = 0;
                alertMessage = "";

            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async void Getdata(int id)
        {
            alertMessage = "";
            var data = PIHeaderResult.Where(i => i.Id == id).FirstOrDefault();
            if (data != null)
            {
                Clearance.IdImportPIHeader = data.Id;
                Clearance.PINumber = data.InvoiceNumber;
                Clearance.IdVendor = data.IdVendor;
                Clearance.VendorName = data.VendorName;
                IdSystem = data.IdCode;
                PoNumber = data.PONumber;
            }
            StateHasChanged();
        }

        private void HandleInput(ChangeEventArgs e)
        {
            selectedValue = e.Value.ToString();
            var selectedOption = Master.FirstOrDefault(proc => proc.Value == selectedValue);
            if (selectedOption != null)
            {
                selectedId = selectedOption.Id;
            }
        }

        private void addLine()
        {

            ImportDetailCustomClearance newData = new ImportDetailCustomClearance();
            var selectedOption = Master.FirstOrDefault(proc => proc.Id == selectedId);
            if (selectedOption != null)
            {
                newData.IdMasterCustomClearance = selectedOption.Id;
                newData.MasterCustomClearanceName = selectedOption.Value;

                DetailClearance.Add(

                    newData

                );
            }
        }

        private void deleteLine(ImportDetailCustomClearance data)
        {
            DetailClearance.Remove(data);
        }

        private async void SaveData()
        {
            isLoading = true;
            try
            {
                QueryModel<ImportDataCustomClearance> ImportClearance = new QueryModel<ImportDataCustomClearance>();
                ImportClearance.Data = new ImportDataCustomClearance();

                if (Clearance.PINumber != "" && Clearance.Kurs != 0 && DetailClearance.Count != 0)
                {
                    ImportClearance.Data.ImportDetail = DetailClearance;
                    ImportClearance.Data.ImportHeaders = Clearance;
                    ImportClearance.userEmail = loginService.activeUser.userName;
                    ImportClearance.userAction = "I";
                    ImportClearance.userActionDate = DateTime.Now;
                    var result = await PurchaseImportServices.InsertImportCustomClearance(ImportClearance, loginService.activeUser.token);
                    if (result.isSuccess == true)
                    {
                        navigate.NavigateTo("/SummaryClearance");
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

                    var frpz = await PurchaseImportServices.GetImportOutstandingClearanceTotalRow(loginService.activeUser.token, compileCond);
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
                //isAdvancedFilterActive = false;
                fundReturnPageActive = 1;
                QueryModel<string> param = new();


                var restRow = await PurchaseImportServices.GetImportOutstandingClearanceTotalRow(loginService.activeUser.token, "|*|");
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
