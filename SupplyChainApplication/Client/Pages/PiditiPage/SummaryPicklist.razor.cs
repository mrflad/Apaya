using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Generic;
using System.Threading.Tasks;
using SupplyChainApplication.Client.Services.PiditiServices;
using Microsoft.JSInterop;
using System.IO;
using System.Linq;
using SupplyChainApplication.Shared.DbModel;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class SummaryPicklist : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        List<GetHeaderPicklist> FileResult = new List<GetHeaderPicklist>();
        private bool isLoading = false;
        public IEnumerable<IGrouping<string, GetHeaderPicklist>> groupedFileResults;
        public string SearchTerm { get; set; } = "";
        public List<GetHeaderPicklist> GetHeaderPicklists { get; set; }
       
        private GetHeaderPicklist currentItemForReject;
        public List<GetHeaderPicklist> HeaderPicklistNew { get; set; }
        private GetHeaderPicklist currentItemForApproved;
        private bool isRejectPopupVisible = false;

        private bool isApprovedPopupVisible = false;
        private string reasonnya;
        //private int totalItems => groupedFileResults.Count();
       
        //private int totalPages => (int)Math.Ceiling((decimal)totalItems / pageSize);
        private bool showMessageModal = false;
        private string message = "";
        private List<int> selectedIds = new List<int>();

        private List<HistoryInitialWithStatus> historyData;
        private bool isHistoryPopupVisible = false;
        public string token;
        private string selectedInitial;
        private int currentPage = 1;
        private int pageSize = 15;
        private int _totalItems;
        private int _totalPages;
        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;
        private List<fundReturnFilterValue> advanceFilter = new();
        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;
        private bool isAdvancedFilterActive { get; set; } = false;
        private DateTime? tanggalAwal;
        private DateTime? tanggalAkhir;
        private DateTime? tanggalAkhirLimit;


        int IdSiteData = 0; //harus diganti
        private IJSObjectReference _jsModule;
        public bool ShowPopup { get; set; }
        public bool ShowPopupScale { get; set; }

        //[Parameter]
        //public int days { get; set; }

        private class fundReturnFilterValue
        {
            public string type { get; set; } = string.Empty;
            public string value { get; set; } = string.Empty;
        }


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            if (loginService.activeUser.location != string.Empty)
            {
                IdSiteData = Convert.ToInt32(loginService.activeUser.location);
                //SiteNameData = loginService.locationName;
            }
            fuelStockPageActive = 1;
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ELogBook/OTSLogBook.razor.js");
            fuelStockNumberofPages = await GetfuelStockNumberofPages("", Convert.ToInt32(loginService.activeUser.location));
            await LoadData("");
         
            isLoading = false;

        }

        private async Task LoadData(string FilterData)
        {
            FileResult.Clear();
            try
            {
                token = sessionStorage.GetItem<string>("token");
                QueryModel<GetHeaderPicklistModel> acong = new QueryModel<GetHeaderPicklistModel>();
                acong = new QueryModel<GetHeaderPicklistModel>();
                acong.Data = new GetHeaderPicklistModel();

                acong.locationid = Convert.ToInt32(loginService.activeUser.location);
                acong.Data.IdStatus = 0;
                acong.Data.PageNumber = fuelStockPageActive;
                acong.Data.Condition = FilterData;

                var result = await PiditiService.GetHeaderPicklist(acong, token);
                if (result.Data != null)
                {
                    FileResult = result.Data;

                   
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();
        }


        private void HandleTanggalAwalChange(ChangeEventArgs e)
        {
            if (DateTime.TryParse(e.Value?.ToString(), out DateTime selectedTanggalAwal))
            {
                tanggalAwal = selectedTanggalAwal;

               
                tanggalAkhirLimit = selectedTanggalAwal.AddDays(FileResult.First()?.days ?? 1);

              
                if (tanggalAkhir.HasValue && (tanggalAkhir < tanggalAwal || tanggalAkhir > tanggalAkhirLimit))
                {
                    tanggalAkhir = null; 
                }

                StateHasChanged(); 
            }
        }




        public void NavigateToReconsileDC(string initial)
        {
            string tempurl = Base64Encode(loginService.activeUser.location.ToString() + ";" + initial);

            NavigationManager.NavigateTo($"/ReconsileDC/{tempurl}");
        }

        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        private async Task DownloadInitialQRCode(string initial)
        {
            isLoading = true;
            var updateModelsss = new KoliDataModel
            {


                Initial = initial

            };


            QueryModel<KoliDataModel> acong = new QueryModel<KoliDataModel>();
            acong = new QueryModel<KoliDataModel>();
            acong.Data = new KoliDataModel();
            acong.Data = updateModelsss;
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            var result = await PiditiService.GetInitialByIdHeaderPicklist(acong, token);
            if (result.isSuccess && result.Data != null)
            {
                using (var stream = new MemoryStream(result.Data))
                {
                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", $"QRCode-{initial}.pdf", "application/pdf", stream.ToArray());
                }
            }
            isLoading = false;
        }
        //private void NextPage()
        //{
        //    if (CanNext)
        //    {
        //        currentPage++;
        //        UpdateGroupedFileResults();
        //    }
        //}

        //private void PrevPage()
        //{
        //    if (CanPrev)
        //    {
        //        currentPage--;
        //        UpdateGroupedFileResults();
        //    }
        //}

        //private bool CanNext => currentPage < totalPages;
        //private bool CanPrev => currentPage > 1;


        //public int totalItems
        //{
        //    get => _totalItems;
        //    private set => _totalItems = value;
        //}

        //public int totalPages
        //{
        //    get => _totalPages;
        //    private set => _totalPages = value;
        //}


        private void UpdateGroupedFileResults()
        {
            var filteredData = GetHeaderPicklists
                .Where(item => item.IdStatus != 1 &&
                               (item.Initial?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true ||
                                item.WaveNumber.ToString().Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                                item.ToSiteName?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true));

            // Sort by descending order to get newest data first
            var sortedData = filteredData.OrderByDescending(x => x.IdHeaderPicklist);

            // Group by Initial and sort groups by the highest IdHeaderPicklist
            groupedFileResults = sortedData
                .GroupBy(x => x.Initial)
                .OrderByDescending(group => group.Max(x => x.IdHeaderPicklist));
        }


        //private void UpdateGroupedFileResults()
        //{
        //    var filteredData = GetHeaderPicklists
        //        .Where(item => item.IdStatus != 1 &&
        //                       (item.Initial?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true ||
        //                        item.WaveNumber.ToString().Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
        //                        item.ToSiteName?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true));

        //    // Sort by descending order to get newest data first
        //    var sortedData = filteredData.OrderByDescending(x => x.IdHeaderPicklist);

        //    // Paginate the sorted data
        //    var paginatedData = sortedData
        //        .Skip((currentPage - 1) * pageSize)
        //        .Take(pageSize)
        //        .GroupBy(x => x.Initial)
        //        .OrderByDescending(group => group.Max(x => x.IdHeaderPicklist)); // Keep the sorting consistent within groups

        //    groupedFileResults = paginatedData;

        //    // Update totalItems after filtering to ensure correct pagination calculation
        //    //totalItems = filteredData.Count();
        //    //totalPages = (int)Math.Ceiling((decimal)totalItems / pageSize);
        //}



        //  private IEnumerable<GetHeaderPicklist> FilteredData => HeaderPicklistNew?
        //.Where(item =>
        // item.Initial?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true ||
        // item.WaveNumber.ToString().Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) || // Removed the null-conditional operator
        // item.ToSiteName?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true);







        public async Task SaveEdit()
        {
            if (string.IsNullOrWhiteSpace(reasonnya))
            {
                await JSRuntime.InvokeVoidAsync("alert", "Alasan harus diisi.");
                return;
            }
            var updateModel = new AllUpdateModelcs
            {
                
                Reasonnya = reasonnya,
                Initial = currentItemForReject.Initial,
            };

            var queryModel = new QueryModel<AllUpdateModelcs> { Data = updateModel };
            var result = await PiditiService.UpdatePicklistStatus(token,queryModel);

            if (result.isSuccess)
            {
                isRejectPopupVisible = false;
                message = "Data successfully updated.";
                showMessageModal = true;
                await OnInitializedAsync();
            }
            else
            {
                message = "Error occurred: " + result.ErrorMessage;
                showMessageModal = true;
            }
        }

       

      

        public async Task SaveEditApproved()
        {
            if (string.IsNullOrWhiteSpace(reasonnya))
            {
                await JSRuntime.InvokeVoidAsync("alert", "Alasan harus diisi.");
                return;
            }
            var updateModel = new AllApprovedModelcs
            {
                
               
                Initial = currentItemForApproved.Initial,
            };

            var queryModel = new QueryModel<AllApprovedModelcs> { Data = updateModel };
            var result = await PiditiService.UpdateApprovedStatus(token,queryModel);

            if (result.isSuccess)
            {
                isRejectPopupVisible = false;
                message = "Data successfully updated.";
                showMessageModal = true;
                await OnInitializedAsync();
            }
            else
            {
                message = "Error occurred: " + result.ErrorMessage;
                showMessageModal = true;
            }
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
                selectedInitial = initial; // Set selected initial here
            }
            else
            {
                // Handle error
            }
        }
        private async Task downloadexcel()
        {
            var downloadhistoryinitial = new KoliDataModel
            {


                Initial = selectedInitial

            };


            QueryModel<KoliDataModel> printkoli = new QueryModel<KoliDataModel>();
            printkoli = new QueryModel<KoliDataModel>();
            printkoli.Data = new KoliDataModel();
            printkoli.Data = downloadhistoryinitial;
            printkoli.locationid = Convert.ToInt32(loginService.activeUser.location);


            var result = await PiditiService.GetHistoryInitialWithStatusDownload(printkoli, token);
            if (result.isSuccess && result.Data != null)
            {
                using (var stream = new MemoryStream(result.Data))
                {
                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "HistoryInitial.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", stream.ToArray());
                }
            }
            else Console.WriteLine("Error: " + result.ErrorMessage);
        }

        private async Task<int?> GetfuelStockNumberofPages(string FilterData, int IdSite)
        {
            int? val = 0;
            try
            {
                QueryModel<GetHeaderPicklistModel> data = new QueryModel<GetHeaderPicklistModel>();
                data.Data = new GetHeaderPicklistModel();
                data.Data.Condition = FilterData;
                data.Data.IdStatus = 0;
                data.locationid = IdSite;

                var restRow = await PiditiService.GetHeaderPicklistALL(data, loginService.activeUser.token);
                if (restRow.isSuccess)
                {
                    val = restRow.Data;
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return val;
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
                        compileCond += $"HP.Initial LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("WaveNumber"))
                    {
                        compileCond += $"DP.WaveNumber LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("ToSiteName"))
                    {
                        compileCond += $"DP.ToSiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                }

                compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                fuelStockPageActive = page;
                await LoadData(compileCond);

            }
            else
            {
                fuelStockPageActive = page;
                await LoadData("");
            }

            isLoading = false;
            StateHasChanged();
        }

        private async Task fundReturnAdvanceFilter()
        {
            isLoading = true;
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
                    //FundReturnService.fundReturns = new();
                    //FundReturnService.fundReturns.Clear();
                    fundReturnPageActive = 1;

                    string compileCond = "WHERE ";

                    foreach (var fil in advanceFilter)
                    {
                        if (fil.type.Equals("Initial"))
                        {
                            compileCond += $"HP.Initial LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("WaveNumber"))
                        {
                            compileCond += $"DP.WaveNumber LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("ToSiteName"))
                        {
                            compileCond += $"DP.ToSiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await LoadData(compileCond);

                    fuelStockNumberofPages = await GetfuelStockNumberofPages(compileCond, IdSiteData);
                    StateHasChanged();
                }
                else
                {
                    await _jsModule.InvokeVoidAsync("showAlert", "Please Select Filter Type !");
                }
            }
            catch (Exception ex)
            {
                StateHasChanged();
                await _jsModule.InvokeVoidAsync("showAlert", $"Error : {ex.Message} from {ex.Source} {ex.InnerException} !");
            }
            isLoading = false;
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

                fuelStockNumberofPages = await GetfuelStockNumberofPages("", IdSiteData);
                await LoadData("");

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
            

            if (paramValue.Length < 1)
                return false;

            return true;
        }

        public async Task ClosePopUP()
        {
            ShowPopup = false;
            tanggalAwal = null;
            tanggalAkhir = null;
        }

        public async Task OpenPopUpReport()
        {
            ShowPopup = true;
        }

            private async Task GetReportChecker()
        {
            if (!tanggalAwal.HasValue || !tanggalAkhir.HasValue)
            {
                await JSRuntime.InvokeVoidAsync("alert", "Tanggal awal dan akhir harus dipilih.");
                return;
            }

            isLoading = true;
            var updateModelNoKoli = new GetDataCheckerDC
            {
                TanggalAwal = tanggalAwal.Value.ToString("yyyy-MM-dd"),
                TanggalAkhir = tanggalAkhir.Value.ToString("yyyy-MM-dd")
            };

            var queryModel = new QueryModel<GetDataCheckerDC> { Data = updateModelNoKoli };
            queryModel.locationid = Convert.ToInt32(loginService.activeUser.location);

            var result = await PiditiService.GetDatCheckerDC(queryModel, token);
            if (result.isSuccess && result.Data != null)
            {
                using (var stream = new MemoryStream(result.Data))
                {
                  

                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "ReportCheckerDC" + " ("+tanggalAwal.Value.ToString("dd-MM-yyyy") + " - " +tanggalAkhir.Value.ToString("dd-MM-yyyy")+")"+".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", stream.ToArray());




                    ShowPopup = false;
                    tanggalAwal = null;
                    tanggalAkhir = null;
                }
            }
            else
            {
                Console.WriteLine("Error: " + result.ErrorMessage);
            }
            isLoading = false;
        }

        public async Task OpenPopUpReportScale()
        {
            ShowPopupScale = true;
        }


        private async Task GetReportScale()
        {
            if (!tanggalAwal.HasValue || !tanggalAkhir.HasValue)
            {
                await JSRuntime.InvokeVoidAsync("alert", "Tanggal awal dan akhir harus dipilih.");
                return;
            }

            isLoading = true;
            var updateModelNoKoli = new GetDataCheckerDC
            {
                TanggalAwal = tanggalAwal.Value.ToString("yyyy-MM-dd"),
                TanggalAkhir = tanggalAkhir.Value.ToString("yyyy-MM-dd")
            };

            var queryModel = new QueryModel<GetDataCheckerDC> { Data = updateModelNoKoli };
            queryModel.locationid = Convert.ToInt32(loginService.activeUser.location);

            var result = await PiditiService.GetDataScaleDC(queryModel, token);
            if (result.isSuccess && result.Data != null)
            {
                using (var stream = new MemoryStream(result.Data))
                {


                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "Report Data Scale" + " (" + tanggalAwal.Value.ToString("dd-MM-yyyy") + " - " + tanggalAkhir.Value.ToString("dd-MM-yyyy") + ")" + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", stream.ToArray());




                    ShowPopupScale = false;
                    tanggalAwal = null;
                    tanggalAkhir = null;
                }
            }
            else
            {
                Console.WriteLine("Error: " + result.ErrorMessage);
            }
            isLoading = false;
        }

        public async Task ClosePopUPScale()
        {
            ShowPopupScale = false;
            tanggalAwal = null;
            tanggalAkhir = null;
        }
    }
}
