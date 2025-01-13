using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SupplyChainApplication.Client.Services.PiditiServices;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class SummaryPicklistToko : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        public List<GetHeaderPicklistToko> FileResult { get; set; } = new List<GetHeaderPicklistToko>();

        private bool showMessageModal = false;



        private bool isLoading = true;


        private string message = "";

        private string iDStatus = "2";



        private List<HistoryInitialWithStatus> historyData = new List<HistoryInitialWithStatus>();
        private bool isHistoryPopupVisible = false;
        public string token;

        public List<GetHeaderPicklistToko> GetHeaderPicklistsToko { get; set; }
        private bool isAdvancedFilterActive { get; set; } = false;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;

        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;
        private List<fundReturnFilterValue> advanceFilter = new();
        IJSObjectReference _jsModule;

        private List<LocationResp> filteredLocations = new();
        private class fundReturnFilterValue
        {
            public string type { get; set; } = string.Empty;
            public string value { get; set; } = string.Empty; // LocationId atau lainnya
            public string displayValue { get; set; } = string.Empty; // Nama lokasi untuk ditampilkan
        }


        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            isLoading = true;

            fuelStockPageActive = 1;
            await LoadData(fuelStockPageActive, "");
            await GetCrossDockHeaderTotalRow("");
            isLoading = false;
        }

        private async Task LoadData(int PageNumber, string filter)
        {
            FileResult.Clear();


            QueryModel<AGetHeaderPicklistTokoModel> updateModel = new QueryModel<AGetHeaderPicklistTokoModel>();
            updateModel.Data = new AGetHeaderPicklistTokoModel();
            updateModel.Data.GetHeaderBarangBermasalahDC.DepartureSite = loginService.activeUser.location;
            updateModel.Data.GetHeaderBarangBermasalahDC.IdStatus = "0";
            updateModel.Data.PageNumber = PageNumber;
            updateModel.Data.Condition = filter;

            var data = await PiditiService.GetHeaderPicklistTokoSummary(loginService.activeUser.token, updateModel);
            if (data.Data != null)
            {
                FileResult = data.Data;
            }
            StateHasChanged();
        }



        private void SearchLocations(string searchTerm)
        {
            // Cari lokasi berdasarkan nama (case-insensitive)
            filteredLocations = loginService.locationsList
                .Where(loc => loc.locationName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        private void SelectLocation(fundReturnFilterValue advFilter, LocationResp location)
        {
            advFilter.value = location.locationId; // Simpan LocationId untuk query
            advFilter.displayValue = location.locationName; // Simpan nama lokasi untuk ditampilkan
            filteredLocations.Clear(); // Hapus daftar suggestion
        }


        private string ResolveLocationName(string siteId)
        {

            var matchedLocation = loginService.locationsList
                .FirstOrDefault(loc => loc.locationId == siteId);

            // Jika ketemu, tampilkan locationName
            if (matchedLocation != null)
            {
                return matchedLocation.locationName;
            }

            // Kalau tidak ketemu, fallback ke nilai siteId
            return siteId;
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

                await GetCrossDockHeaderTotalRow("");
                await LoadData(1, "");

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



        private async Task GetCrossDockHeaderTotalRow(string filter)
        {
            try
            {
                QueryModel<AGetHeaderPicklistTokoModel> updateModel = new QueryModel<AGetHeaderPicklistTokoModel>();
                updateModel.Data = new AGetHeaderPicklistTokoModel();
                updateModel.Data.GetHeaderBarangBermasalahDC.DepartureSite = loginService.activeUser.location;
                updateModel.Data.GetHeaderBarangBermasalahDC.IdStatus = "0";
                updateModel.Data.Condition = filter;

                var restRow = await PiditiService.GetTotalPagesForHeaderPicklistTokoSummary(token, updateModel);
                fuelStockNumberofPages = restRow.Data;
            }
            catch (Exception ex)
            {
                ex.ToString();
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
                    if (fil.type.Equals("Initial"))
                    {
                        compileCond += $"hp.Initial LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("LocationId"))
                    {
                        compileCond += $"HP.DepartureSite LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("IdStatus"))
                    {
                        compileCond += $"HP.IdStatus = {fil.value} {advanceFilterOperandi} "; // Gunakan nilai langsung (2 atau 4)
                    }


                }

                compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                //compileCond = $"{activeUser.location}!_!" + compileCond;
                fuelStockPageActive = page;
                await LoadData(fuelStockPageActive, compileCond);

            }
            else
            {
                fuelStockPageActive = page;
                await LoadData(fuelStockPageActive, "");
            }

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
                        if (fil.type.Equals("Initial"))
                        {
                            compileCond += $"hp.Initial LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("LocationId"))
                        {
                            compileCond += $"HP.DepartureSite LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("IdStatus"))
                        {
                            compileCond += $"HP.IdStatus = {fil.value} {advanceFilterOperandi} "; // Gunakan nilai langsung (2 atau 4)
                        }

                    }


                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await LoadData(fuelStockPageActive, compileCond);

                    await GetCrossDockHeaderTotalRow(compileCond);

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



        public void NavigateToReconsileDC(string initial, string IdStatus)
        {



            string tempUrl = Base64Encode($"{loginService.activeUser.location};{initial};{IdStatus}");
            NavigationManager.NavigateTo($"/ReconsileToko/{tempUrl}");
        }

        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }



        private async Task FetchHistory(string initial)
        {
            var HistoryInitialnya = new KoliDataModel
            {
                Initial = initial
            };

            QueryModel<KoliDataModel> acong = new QueryModel<KoliDataModel>();
            acong = new QueryModel<KoliDataModel>();
            acong.Data = new KoliDataModel();
            acong.Data = HistoryInitialnya;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);

            var result = await PiditiService.GetHistoryInitialWithStatus(acong, token);

            if (result.isSuccess && result.Data != null)
            {
                historyData = result.Data;
                isHistoryPopupVisible = true;
            }
            else
            {
                // Handle the case where fetching history fails
            }
        }
    }
}
