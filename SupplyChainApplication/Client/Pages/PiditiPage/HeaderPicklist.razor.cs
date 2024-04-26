using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Generic;
using System.Threading.Tasks;
using SupplyChainApplication.Client.Services.PiditiServices;
using Microsoft.JSInterop;
using System.IO;
using System.Linq;
using SupplyChainApplication.Shared.DbModel;
using DocumentFormat.OpenXml.EMMA;
using Microsoft.IdentityModel.Tokens;
using SupplyChainApplication.Shared.MainModel.Login;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class HeaderPicklist : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        [Parameter]
        public string Initial { get; set; }

        private string selectedInitial;
        public List<GetHeaderPicklist> HeaderPicklistNew { get; set; }


        public List<GetHeaderPicklist> FileResult { get; set; }
        private bool isLoading = false;

        public IEnumerable<IGrouping<string, GetHeaderPicklist>> groupedFileResults;
        public string SearchTerm { get; set; } = "";
        public List<GetHeaderPicklist> GetHeaderPicklists { get; set; }
        private int currentPage = 1;
        private int pageSize = 5;
        private GetHeaderPicklist currentItemForReject;

        private GetHeaderPicklist currentItemForApproved;
        private bool isRejectPopupVisible = false;

        private bool isApprovedPopupVisible = false;
        private string reasonnya;
        private bool showMessageModal = false;
        private string message = "";

        private int _totalItems;
        private int _totalPages;

        private List<HistoryInitialWithStatus> historyData;
        private bool isHistoryPopupVisible = false;
        public string token;
        private List<GetHeaderPicklist> selectedItems = new List<GetHeaderPicklist>();
        //private int totalItems => FilteredData.Count();
        //private int totalPages => (int)Math.Ceiling((decimal)totalItems / pageSize);
        private List<int> selectedIds = new List<int>(); // Contoh inisialisasi


        protected override async Task OnInitializedAsync()
        {

            token = sessionStorage.GetItem<string>("token");

            isLoading = true;

            QueryModel<GetHeaderPicklistModel> acong = new QueryModel<GetHeaderPicklistModel>();
            acong = new QueryModel<GetHeaderPicklistModel>();
            acong.Data = new GetHeaderPicklistModel();
           
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);



            var result = await PiditiService.GetHeaderPicklist(acong, token);


            if (result.isSuccess && result.Data != null && result.Data.Any())
            {
                FileResult = result.Data;
                GetHeaderPicklists = FileResult;
                UpdateGroupedFileResults();
                
            }
            isLoading = false;
        }

        private void OnSearchTermChanged(string newTerm)
        {
            SearchTerm = newTerm;
            UpdateGroupedFileResults();
        }

        private void OnPageChanged(int newPage)
        {
            currentPage = newPage;
            UpdateGroupedFileResults();
        }

        private void OnPageSizeChanged(int newSize)
        {
            pageSize = newSize;
            UpdateGroupedFileResults();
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

        private IEnumerable<GetHeaderPicklist> FilteredData => HeaderPicklistNew?
        .Where(item =>
         item.Initial?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true ||
         item.WaveNumber.ToString().Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) || // Removed the null-conditional operator
         item.ToSiteName?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true);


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


        public void NavigateToReconsileDC(string initial)
        {
            string tempurl = Base64Encode(loginService.activeUser.location.ToString() + ";"+ initial);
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

        private void UpdateGroupedFileResults()
        {
            var filteredData = GetHeaderPicklists
                .Where(item => item.IdStatus == 1 &&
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
        //        .Where(item => item.IdStatus == 1 &&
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






        //private void UpdateGroupedFileResults()
        //{
        //    groupedFileResults = GetHeaderPicklists
        //        .Where(item => item.Initial?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true
        //        && item.IdStatus == 1 && item.Initial?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true ||
        //        item.WaveNumber.ToString().Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
        //        item.ToSiteName?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true)
        //        .GroupBy(x => x.Initial);
        //}


        private void SelectRow(GetHeaderPicklist item)
        {
            selectedIds.Clear(); // Kosongkan list
            if (item != null)
            {
                selectedIds.Add(item.IdHeaderPicklist); // Tambahkan item baru ke list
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
            if (string.IsNullOrWhiteSpace(reasonnya))
            {
                await JSRuntime.InvokeVoidAsync("alert", "Alasan harus diisi.");
                return;
            }
            var updateModel = new AllUpdateModelcs
            {
             
                Reasonnya = reasonnya,
                Initial = currentItemForReject.Initial
            };

            QueryModel<AllUpdateModelcs> acong = new QueryModel<AllUpdateModelcs>();
            acong = new QueryModel<AllUpdateModelcs>();
            acong.Data = new AllUpdateModelcs();
            acong.Data = updateModel;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            var result = await PiditiService.UpdatePicklistStatus(token, acong);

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
            var updateModel = new AllApprovedModelcs
            {
                
               
                Initial = currentItemForApproved.Initial
            };

            QueryModel<AllApprovedModelcs> acong = new QueryModel<AllApprovedModelcs>();
            acong = new QueryModel<AllApprovedModelcs>();
            acong.Data = new AllApprovedModelcs();
            acong.Data = updateModel;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);



            var result = await PiditiService.UpdateApprovedStatus(token, acong);

            if (result.isSuccess)
            {
                isApprovedPopupVisible = false;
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

    }
}
