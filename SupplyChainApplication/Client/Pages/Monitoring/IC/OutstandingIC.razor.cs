using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Monitoring;
using SupplyChainApplication.Client.Services.Monitoring;
using ClosedXML.Excel;
using Microsoft.JSInterop;

namespace SupplyChainApplication.Client.Pages.Monitoring.IC
{
    public partial class OutstandingIC : ComponentBase
    {
        bool Uploads = false;
        string a = "f";
        List<HeaderV1> headers = new List<HeaderV1>();
        List<Detail> details = new List<Detail>();
        List<ReadMonitoring> kepo = new List<ReadMonitoring>();

        List<HeaderV1> headerV1s = new List<HeaderV1>();
        //private IJSObjectReference _jsModule;
        //string ar = "asda";
        public IEnumerable<IGrouping<string, HeaderV1>> groupedFileResults;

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
            headers = d.Data.Where(x => x.Feedback != 0).ToList();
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

            navigate.NavigateTo($"/outstandingIC/detail/{tmpUrl}");
            StateHasChanged();
        }

        

    }
}
