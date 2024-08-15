using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using SupplyChainApplication.Client.Services.PiditiServices;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.DbModel;
using Irony.Parsing;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class ScaleDC : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        List<GetHeaderPicklist> FileResult = new List<GetHeaderPicklist>();
        List<GetHeaderPicklist> TmpFileResult = new List<GetHeaderPicklist>();
        private bool isLoading = false;

        IEnumerable<IGrouping<string, GetHeaderPicklist>> groupedFileResults  ;
        public string SearchTerm { get; set; } = "";
        List<GetHeaderPicklist> GetHeaderPicklists = new List<GetHeaderPicklist>();
        private int currentPage = 1;
        private int pageSize = 10;
        private GetHeaderPicklist currentItemForReject;

        private GetHeaderPicklist currentItemForApproved;
        private bool isRejectPopupVisible = false;

        private bool isApprovedPopupVisible = false;
        private string reasonnya;
        private bool showMessageModal = false;
        private string message = "";
        private List<int> selectedIds = new List<int>();
        private string token;

        public string Filter { get; set; }
        private int CurrentPage { get; set; } = 1;
        private int PageSize { get; set; } = 10;
        private int TotalPages = 0;
        private bool IsFirstPage => CurrentPage == 1;
        private bool IsLastPage => CurrentPage == TotalPages;

        Dictionary<int, List<int>> waveNumbersByHeaderPicklist = new Dictionary<int, List<int>>();
        int lastIdHeaderPicklist = 0;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;
        private List<fundReturnFilterValue> advanceFilter = new();
        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;
        private bool isAdvancedFilterActive { get; set; } = false;


        int IdSiteData = 0; //harus diganti
        private IJSObjectReference _jsModule;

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
                acong.Data.IdStatus = 2;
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

        private List<GetHeaderPicklist> GetPagedData()
        {
            int startIndex = (CurrentPage - 1) * PageSize;
            return FileResult.Skip(startIndex).Take(PageSize).ToList();
        }

        private void ChangePage(int pageNumber)
        {
            CurrentPage = pageNumber;
            TmpFileResult = GetPagedData();
            StateHasChanged();
        }

        private void PreviousPage()
        {
            if (!IsFirstPage)
            {
                CurrentPage--;
                TmpFileResult = GetPagedData();
                StateHasChanged();
            }
        }

        private void NextPage()
        {
            if (!IsLastPage)
            {
                CurrentPage++;
                TmpFileResult = GetPagedData();
                StateHasChanged();
            }
        }

        public bool IsVisible(GetHeaderPicklist item)
        {
            if (string.IsNullOrEmpty(Filter))
                return true;

            if (item.Initial.ToString().Contains(Filter, StringComparison.OrdinalIgnoreCase))
                return true;

            if (item.WaveNumber.ToString().StartsWith(Filter) || item.WaveNumber.ToString().StartsWith(Filter))
                return true;

            return false;
        }


        //private void OnSearchTermChanged(string newTerm)
        //{
        //    SearchTerm = newTerm;
        //    UpdateGroupedFileResults();
        //}

        //private void OnPageChanged(int newPage)
        //{
        //    currentPage = newPage;
        //    UpdateGroupedFileResults();
        //}

        //private void OnPageSizeChanged(int newSize)
        //{
        //    pageSize = newSize;
        //    UpdateGroupedFileResults();
        //}

        public async void NavigateToReconsileDC(string IdHeaderPicklist)
        {
            isLoading = true;

            QueryModel<DataScale> scaleDC = new QueryModel<DataScale>();
            scaleDC.Data = new DataScale();
            scaleDC.Data.Initial = FileResult.Where(data => data.IdHeaderPicklist == Convert.ToInt32(IdHeaderPicklist)).FirstOrDefault().Initial;
            scaleDC.Data.DepartureSite = Convert.ToInt32(loginService.activeUser.location);
            scaleDC.userEmail = loginService.activeUser.userName;

            var result = await PiditiServices.InsertDataRekonsileDCScale(scaleDC, token);

            if (result != null )
            {
                NavigationManager.NavigateTo($"/ScaleDCDetail/{IdHeaderPicklist}");
            }
            isLoading = false;
        }

        private async Task DownloadInitialQRCode(int idHeaderPicklist)
        {
            //isLoading = true;
            //var result = await PiditiService.GetInitialByIdHeaderPicklist(idHeaderPicklist);
            //if (result.isSuccess && result.Data != null)
            //{
            //    using (var stream = new MemoryStream(result.Data))
            //    {
            //        await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", $"QRCode-{idHeaderPicklist}.pdf", "application/pdf", stream.ToArray());
            //    }
            //}
            //isLoading = false;
        }

        //private void UpdateGroupedFileResults()
        //{
        //    groupedFileResults = GetHeaderPicklists
        //        .Where(item => item.Initial?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true && item.IdStatus == 2)
        //        .GroupBy(x => x.IdHeaderPicklist.ToString());

        //    StateHasChanged();
        //}


        private void SelectRow(GetHeaderPicklist item)
        {
            if (item != null)
            {
                if (selectedIds.Contains(item.IdHeaderPicklist))
                    selectedIds.Remove(item.IdHeaderPicklist);
                else
                    selectedIds.Add(item.IdHeaderPicklist);

                StateHasChanged();
            }
        }

        private void OpenRejectPopupForSelected()
        {
            if (selectedIds.Any())
            {
                var firstSelectedItem = FileResult.FirstOrDefault(x => selectedIds.Contains(x.IdHeaderPicklist));
                OpenRejectPopup(firstSelectedItem);
            }
        }

        private void OpenRejectPopup(GetHeaderPicklist item)
        {
            currentItemForReject = item;
            isRejectPopupVisible = true;
        }

        public async Task SaveEdit()
        {
            //if (string.IsNullOrWhiteSpace(reasonnya))
            //{
            //    await JSRuntime.InvokeVoidAsync("alert", "Alasan harus diisi.");
            //    return;
            //}
            //var updateModel = new AllUpdateModelcs
            //{
            //    IdHeaderPicklist = currentItemForReject.IdHeaderPicklist,
            //    Reasonnya = reasonnya,
            //    AuditUsername = "tegar.wirawan@mitra10.com"
            //};

            //var queryModel = new QueryModel<AllUpdateModelcs> { Data = updateModel };
            //var result = await PiditiService.UpdatePicklistStatus(queryModel);

            //if (result.isSuccess)
            //{
            //    isRejectPopupVisible = false;
            //    message = "Data successfully updated.";
            //    showMessageModal = true;
            //    await OnInitializedAsync();
            //}
            //else
            //{
            //    message = "Error occurred: " + result.ErrorMessage;
            //    showMessageModal = true;
            //}
        }

        private bool IsAnySelectedBalanced => FileResult.Any(x => selectedIds.Contains(x.IdHeaderPicklist) && x.IsBalanced);
        private void ConfirmSelected()
        {
            var selectedItem = FileResult.FirstOrDefault(x => selectedIds.Contains(x.IdHeaderPicklist) && x.IsBalanced);
            if (selectedItem != null)
            {
                OpenApprovedPopup(selectedItem);
            }
        }

        private void OpenApprovedPopup(GetHeaderPicklist item)
        {
            currentItemForApproved = item;
            isApprovedPopupVisible = true; // Assuming isRejectPopupVisible is a boolean field controlling the visibility of the popup
        }

        public async Task SaveEditApproved()
        {
            //if (string.IsNullOrWhiteSpace(reasonnya))
            //{
            //    await JSRuntime.InvokeVoidAsync("alert", "Alasan harus diisi.");
            //    return;
            //}
            //var updateModel = new AllApprovedModelcs
            //{
            //    IdHeaderPicklist = currentItemForApproved.IdHeaderPicklist,
            //    Reasonnya = reasonnya,
            //    AuditUsername = "tegar.wirawan@mitra10.com"
            //};

            //var queryModel = new QueryModel<AllApprovedModelcs> { Data = updateModel };
            //var result = await PiditiService.UpdateApprovedStatus(queryModel);

            //if (result.isSuccess)
            //{
            //    isRejectPopupVisible = false;
            //    message = "Data successfully updated.";
            //    showMessageModal = true;
            //    await OnInitializedAsync();
            //}
            //else
            //{
            //    message = "Error occurred: " + result.ErrorMessage;
            //    showMessageModal = true;
            //}
        }


        private async Task<int?> GetfuelStockNumberofPages(string FilterData, int IdSite)
        {
            int? val = 0;
            try
            {
                QueryModel<GetHeaderPicklistModel> data = new QueryModel<GetHeaderPicklistModel>();
                data.Data = new GetHeaderPicklistModel();
                data.Data.Condition = FilterData;
                data.Data.IdStatus = 2;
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
            //if (paramValue.Any(x => !char.IsLetterOrDigit(x)))
            //    return false;

            if (paramValue.Length < 1)
                return false;

            return true;
        }




    }
}
