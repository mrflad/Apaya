using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Client.Services.Monitoring;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Monitoring;
using ClosedXML.Excel;
using Microsoft.JSInterop;

namespace SupplyChainApplication.Client.Pages.Monitoring
{
    public partial class Summary : ComponentBase
    {
        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        bool Uploads = false;
        string a = "f";
        List<HeaderV1> headers = new List<HeaderV1>();
        List<Detail> details = new List<Detail>();
        List<ReadMonitoring> kepo = new List<ReadMonitoring>();
        List<ReadMonitoring> keps = new List<ReadMonitoring>();
        bool isLoading = false;
        bool popupread = false;
        int chosedID = 0;
        string chosedIDCODE = "";
        //private IJSObjectReference _jsModule;
        //string ar = "asda";
        public IEnumerable<IGrouping<string, HeaderV1>> groupedFileResults;

        private DateTime StartDate { get; set; } = DateTime.Now;
        private DateTime EndDate { get; set; } = DateTime.Now;

        private int currentPage = 1;
        private int pageSize = 10;
        private int _totalItems;
        private int _totalPages;

        public string SearchTerm { get; set; } = "";

        private void NextPage()
        {
            if (CanNext)
            {
                currentPage++;
                UpdateGroupedFileResults();
            }
        }

        private void PrevPage()
        {
            if (CanPrev)
            {
                currentPage--;
                UpdateGroupedFileResults();
            }
        }

        private bool CanNext => currentPage < totalPages;
        private bool CanPrev => currentPage > 1;

        public int totalItems
        {
            get => _totalItems;
            private set => _totalItems = value;
        }

        public int totalPages
        {
            get => _totalPages;
            private set => _totalPages = value;
        }


        private void UpdateGroupedFileResults()
        {
            var filteredData = headers
                .Where(item => item.IdCode?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true);

            // Sort by descending order to get newest data first
            var sortedData = filteredData.OrderByDescending(x => x.IdCode);

            var paginatedData = sortedData
     .Skip((currentPage - 1) * pageSize)
     .Take(pageSize)
     .GroupBy(x => x.IdCode)
     .OrderByDescending(group => group.Max(x => x.IdCode)); // Keep the sorting consistent within groups

            groupedFileResults = paginatedData;

            // Update totalItems after filtering to ensure correct pagination calculation
            totalItems = filteredData.Count();
            totalPages = (int)Math.Ceiling((decimal)totalItems / pageSize);
        }
        protected override async Task OnInitializedAsync()
        {
            string a = "a";
            await LoadData();
            UpdateGroupedFileResults();
        }
        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }
        private async Task LoadData()
        {
            kepo.Clear();
            QueryModel<Header> req = new QueryModel<Header>();
            req.Data = new Header();
            req.Data.Id = 0;
            req.Data.IdCode = "";
            req.Data.Email = "";
            req.Data.EmailTo = "";
            req.Data.StatusRead = 0;
            var q = await Imonitoringservices.GetReader(req, loginService.activeUser.token);
            kepo = q.Data;



            headers.Clear();
            QueryModel<string> reqDo = new QueryModel<string>();
            reqDo.Data = a;
            var d = await Imonitoringservices.GetHeaderV1(reqDo, loginService.activeUser.token);
            headers = d.Data;
            StateHasChanged();
        }

        private async Task GetDetail(string idHead)
        {
            string tmpUrl = Base64Encode(idHead);
            QueryModel<Header> j = new QueryModel<Header>();
            j.Data = new Header();
            j.Data.Id = Convert.ToInt32(idHead);
            j.Data.Email = loginService.activeUser.userName;
            var Trigeraread = await Imonitoringservices.TrigerRead(j, loginService.activeUser.token);

            navigate.NavigateTo($"/summarymonitoring/detail/{tmpUrl}");
            StateHasChanged();
        }

        private async Task OpenRead(int Id, string Idcode)
        {

            chosedID = Id;
            chosedIDCODE = Idcode;
            QueryModel<Id> rex = new QueryModel<Id>();
            rex.Data = new Id();
            rex.Data.Ids = chosedID;
            var s = await Imonitoringservices.GetReaderByIdHead(rex, loginService.activeUser.token);
            keps = s.Data;
            popupread = true;
            StateHasChanged();
        }

        private async Task Xpopupread()
        {
            popupread = !popupread;
            StateHasChanged();
        }

        private async Task DownloadAll()
        {
            
            string a = StartDate.ToString("yyyy-MM-dd");
            string b = EndDate.ToString("yyyy-MM-dd");
            QueryModel<ReqDS> d = new QueryModel<ReqDS>();
            d.Data = new ReqDS();
            d.Data.StartDate = a;
            d.Data.EndDate = b;
            string hournow = DateTime.Now.ToString("HHmmss");
            var result = await Imonitoringservices.GetDownloadSummary(d, loginService.activeUser.token);
            if(result != null)
            {
                using (var stream = new MemoryStream(result.Data))
                {
                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "Summary_" + hournow + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", stream.ToArray());
                }
            }
            else Console.WriteLine("Error: " + result.ErrorMessage);

            StateHasChanged() ;
        }

        private async Task DownloadReportSummarybyDate()
        {

            string a = StartDate.ToString("yyyy-MM-dd");
            string b = EndDate.ToString("yyyy-MM-dd");
            QueryModel<ReqDS> d = new QueryModel<ReqDS>();
            d.Data = new ReqDS();
            d.Data.StartDate = a;
            d.Data.EndDate = b;
            string hournow = DateTime.Now.ToString("HHmmss");
            var result = await Imonitoringservices.DownloadReportSummarybyDate(d, loginService.activeUser.token);
            if (result != null)
            {
                using (var stream = new MemoryStream(result.Data))
                {
                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "Summary_" + hournow + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", stream.ToArray());
                }
            }
            else Console.WriteLine("Error: " + result.ErrorMessage);

            StateHasChanged();
        }
    }
}
