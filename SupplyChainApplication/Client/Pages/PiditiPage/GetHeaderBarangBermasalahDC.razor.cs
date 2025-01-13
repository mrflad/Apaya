using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.PiditiServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.Piditi;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class GetHeaderBarangBermasalahDC : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }



        private bool showMessageModal = false;
        private bool isRejectPopupVisible = false;

    
        private bool isLoading = true;
        private bool isAdvancedFilterActive { get; set; } = false;
        public string SearchTerm { get; set; } = "";

        private List<int> selectedIds = new List<int>();

    

        private string message = "";

        private string iDStatus = "4";

 

        private List<HistoryInitialWithStatus> historyData = new List<HistoryInitialWithStatus>();
        private bool isHistoryPopupVisible = false;
        public string token;

        public List<GetHeaderBarangBermasalah> FileResult { get; set; } = new List<GetHeaderBarangBermasalah>();

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;

        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;
        private List<fundReturnFilterValue> advanceFilter = new();
        IJSObjectReference _jsModule;
        private List<ADetailRejectBarangRusak> historyReject;
        private bool isHistoryRejectPopupVisible = false;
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
          
            //await GetCrossDockHeaderTotalRow("");
            fuelStockPageActive = 1;
            await LoadData(fuelStockPageActive, "");
            await GetCrossDockHeaderTotalRow("");
            isLoading = false;
        }



        private async Task LoadData(int PageNumber, string filter)
        {
            FileResult.Clear();


            QueryModel<SummaryHeaderBarangBermasalahData> updateModel = new QueryModel<SummaryHeaderBarangBermasalahData>();
            updateModel.Data = new SummaryHeaderBarangBermasalahData();
            updateModel.Data.GetHeaderBarangBermasalahDC.DepartureSite = loginService.activeUser.location;
            updateModel.Data.GetHeaderBarangBermasalahDC.IdStatus = "0";
            updateModel.Data.PageNumber = PageNumber;
            updateModel.Data.Condition = filter;

            var data = await PiditiService.GetHeaderBarangBermasalahDC(token, updateModel);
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
            // Cari data lokasi di loginService.locationsList berdasarkan siteId
            // Misalnya property bernama locationId dan locationName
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





        private async Task GetCrossDockHeaderTotalRow(string filter)
        {
            try
            {
                QueryModel<SummaryHeaderBarangBermasalahData> updateModel = new QueryModel<SummaryHeaderBarangBermasalahData>();
                updateModel.Data = new SummaryHeaderBarangBermasalahData();
                updateModel.Data.GetHeaderBarangBermasalahDC.DepartureSite = loginService.activeUser.location;
                updateModel.Data.GetHeaderBarangBermasalahDC.IdStatus = "0";
                updateModel.Data.Condition = filter;

                var restRow = await PiditiService.GetTotalPagesForSuggestBarangRusakDC(token, updateModel);
                fuelStockNumberofPages = restRow.Data;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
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
                    else if (fil.type.Equals("NomorBA"))
                    {
                        compileCond += $"hp.NomorBA LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("LocationId"))
                    {
                        compileCond += $"hp.ToSiteId LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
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
                        else if (fil.type.Equals("NomorBA"))
                        {
                            compileCond += $"hp.NomorBA LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("LocationId"))
                        {
                            compileCond += $"hp.ToSiteId LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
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



        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        public async Task NavigateToDetailBarsak(string initial, string nomorBA, string toSiteId, string idStatus)
        {
            string tempurl = Base64Encode($"{loginService.activeUser.location};{initial};{nomorBA};{toSiteId};{idStatus}");

            NavigationManager.NavigateTo($"/DetailSuggestBADC/{tempurl}");

            var updateModel = new AllApprovedModelcs
            {
                Initial = initial
            };

            QueryModel<AllApprovedModelcs> acong = new QueryModel<AllApprovedModelcs>
            {
                Data = updateModel,
                userEmail = loginService.activeUser.userName.ToString(),
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var queryModel = acong;
            var results = await PiditiService.UpdateReadBarangRusakDC(token, queryModel);

            if (results.isSuccess)
            {
                message = "Data successfully updated.";
            }
            else
            {
                message = "Error occurred: " + results.ErrorMessage;
            }
        }



        private string GetRowStyle(IGrouping<string, GetHeaderBarangBermasalah> group)
        {
            var item = group.FirstOrDefault(); // Mengambil item pertama dari grup

            if (item == null)
            {
                return "background-color: transparent;";
            }

            if (item.IdStatusRead == 0)
            {
                return "background-color: #B0E0E6";
            }
            else if (item.IdStatusRead != 0)
            {
                return "background-color: transparent; color: black;";
            }

            return "background-color: transparent;";
        }

        private async Task ViewHistoryEditBarangRusak()
        {
            isLoading = true;
            var suggestDetailmodel = new DataSuggestBA
            {

                NomorBA = FileResult.FirstOrDefault()?.NomorBA
            };


            QueryModel<DataSuggestBA> acong = new QueryModel<DataSuggestBA>();
            acong = new QueryModel<DataSuggestBA>();
            acong.Data = new DataSuggestBA();
            acong.Data = suggestDetailmodel;
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            var result = await PiditiService.GetDetailHistoryRejectBarangRusak(acong, token);

            if (result.isSuccess && result.Data != null)
            {
                historyReject = result.Data;
                isHistoryRejectPopupVisible = true;
                isLoading = false;
            }
            else
            {
                isLoading = false;
            }

        }
    }
}
