using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Monitoring;
using SupplyChainApplication.Client.Services.Monitoring;
using Microsoft.JSInterop;
using System.Globalization;

namespace SupplyChainApplication.Client.Pages.Monitoring
{
    public partial class SummaryDetail : ComponentBase
    {
        [Inject]
        private IJSRuntime JSRuntime { get; set; }


        [Parameter]
        public string idHead { get; set; } = string.Empty;

        Header headers = new Header();
        List<Detail> details = new List<Detail>();
        bool isLoading = false;
        string a = "f";
        bool popupstat = false;
        List<GetProcess> historyStat = new List<GetProcess>();

        protected override async Task OnInitializedAsync()
        {
            GetIdHead(idHead);
            await LoadData();
        }

        internal string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        private void GetIdHead(string urlnya)
        {
            try
            {
                idHead = Base64Decode(urlnya);
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();
        }

        private async Task LoadData()
        {
            await GetHeaders(idHead);
            await GetDetail(idHead);
            StateHasChanged();
        }

        private void NavigateToOutstandingPage()
        {
            navigate.NavigateTo("/summarymonitoring");
            StateHasChanged();
        }

        private async Task GetHeaders(string idhead)
        {
            try
            {
                int inId = Convert.ToInt32(idhead);
                headers = new Header();
                QueryModel<string> reqDo = new QueryModel<string>();
                reqDo.Data = a;
                var dataheader = await Imonitoringservices.GetHeader(reqDo, loginService.activeUser.token);
                var headerWithId2 = dataheader.Data.FirstOrDefault(h => h.Id == inId);
                headers = headerWithId2; //= headerWithId2;
            }
            catch (Exception ex)
            {

            }
        }
        private async Task GetDetail(string idhead)
        {
            try
            {
                details.Clear();
                int idh = Convert.ToInt32(idhead);
                QueryModel<Id> reqdet = new QueryModel<Id>();
                reqdet.Data = new Id();
                reqdet.Data.Ids = idh;
                var w = await Imonitoringservices.GetDetail(reqdet, loginService.activeUser.token);
                details = w.Data;
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();
        }

        private async Task DownloadFileUpdate(string idhead)
        {
            int idh = Convert.ToInt32(idhead);
            QueryModel<Id> reqdet = new QueryModel<Id>();
            reqdet.Data = new Id();
            reqdet.Data.Ids = idh;
            string hournow = DateTime.Now.ToString("HHmmss");
            QueryModel<string> reqHeader = new QueryModel<string>();
            reqHeader.Data = a;
            var f = await Imonitoringservices.GetHeader(reqHeader, loginService.activeUser.token);
            var fg = f.Data.FirstOrDefault(h => h.Id == idh);
            var result = await Imonitoringservices.DownloadUpdateTemplate(reqdet, loginService.activeUser.token);
            if (result.isSuccess && result.Data != null)
            {
                using (var stream = new MemoryStream(result.Data))
                {
                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "Monitoring_" + fg.IdCode.ToString() + "_" + hournow + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", stream.ToArray());
                }
            }
            else Console.WriteLine("Error: " + result.ErrorMessage);
        }

        private async Task showstat(int iddetail)
        {
            isLoading = true;
            popupstat = !popupstat;
            QueryModel<Id> req = new QueryModel<Id>();
            req.Data = new Id();
            req.Data.Ids = iddetail;
            if (popupstat = true)
            {
                var xz = await Imonitoringservices.GetProcess(req, loginService.activeUser.token);
                historyStat = xz.Data;
            }
            StateHasChanged();
            isLoading = false;
        }

        private async Task Closeshowstat()
        {
            popupstat = !popupstat;
            StateHasChanged();
        }
    }
}
