using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Monitoring;
using SupplyChainApplication.Client.Services.Monitoring;
using Microsoft.JSInterop;
using System.Runtime.CompilerServices;
using System.Globalization;

namespace SupplyChainApplication.Client.Pages.Monitoring.MD
{
    public partial class OutDetailMD : ComponentBase
    {
        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        [Parameter]
        public string idHead { get; set; } = string.Empty;

        NumberFormatInfo nfi = new CultureInfo("en-US", false).NumberFormat;
        bool RejectConfirm = false;
        bool UpdateOutstanding = false;
        bool Reject = false;
        bool isLoading = false;
        string a = "f";
        Header headers = new Header();
        List<Detail> details = new List<Detail>();
        Detail detailpilihan = new Detail();
        private string alertMessage = null;
        private string successMessage = null;
        
        protected override async Task OnInitializedAsync()
        {
            GetIdHead(idHead);
            QueryModel<Header> c = new QueryModel<Header>();
            c.Data = new Header();
            c.Data.Id = Convert.ToInt32(idHead);
            c.Data.Email = loginService.activeUser.userName;
            var x = await Imonitoringservices.TrigerRead(c, loginService.activeUser.token);
            await LoadData();
        }
        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }
        internal string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        private async Task LoadData()
        {
            await GetHeaders(idHead);
            await GetDetail(idHead);
            StateHasChanged();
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
        private void NavigateToOutstandingPage()
        {
            navigate.NavigateTo("/outstandingMD");
            StateHasChanged();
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
                details = w.Data.Where(x => x.IdStatus == 1).ToList();
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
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
        private async Task DirectUpload(string id)
        {
            int idh = Convert.ToInt32(id);
            string tmpUrl = Base64Encode(idHead);
            navigate.NavigateTo($"/updatemdbyuploadfile/{tmpUrl}");
            StateHasChanged();
        }
        private async Task DownloadFileUpdate(string idhead, int idstat)
        {
            int idh = Convert.ToInt32(idhead);
            QueryModel<Id> reqdet = new QueryModel<Id>();
            reqdet.Data = new Id();
            reqdet.Data.Ids = idh;
            reqdet.Data.IdStatz = idstat;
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
                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "Monitoring_" + fg.IdCode.ToString() +"_"+hournow+ ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", stream.ToArray());
                }
            }
            else Console.WriteLine("Error: " + result.ErrorMessage);
        }
        private async Task PopUpUpdates(bool choice, int iddetail)
        {
            detailpilihan = new Detail();
            UpdateOutstanding = choice;
            var detailview = details.FirstOrDefault(h => h.Id == iddetail);
            detailpilihan = detailview ?? new Detail();
            StateHasChanged();
        }

        //private async Task PopupReject(bool choice, int iddetail, int status)
        //{
        //    detailpilihan = new Detail();
        //    Reject = choice;
        //    var detailview = details.FirstOrDefault(h => h.Id == iddetail);
        //    detailpilihan = detailview ?? new Detail();
        //    detailpilihan.IdStatus = status;
        //    StateHasChanged() ;
        //}
        private async Task PopupReject(bool choice, int iddetail)
        {
            detailpilihan = new Detail();
            detailpilihan.Id = iddetail;
            Reject = choice;
            StateHasChanged();
        }

        private async Task closepopup(bool choice)
        {
            UpdateOutstanding = choice;
            StateHasChanged();
        }

        private async Task ClosePopupReject(bool choice)
        {
            Reject = choice;
            StateHasChanged();
        }

        private async Task UpdateIcId(int id, string feedIc)
        {

            QueryModel<Detail> query = new QueryModel<Detail>();
            Detail f = new Detail();
            f.Id = id;
            f.Feedback = feedIc;
            f.Description = loginService.activeUser.userName;

            query.Data = f;

            try
            {
                var a = await Imonitoringservices.UpdateMDbyId(query, loginService.activeUser.token);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            await GetDetail(idHead);
            StateHasChanged();
            UpdateOutstanding = false;
        }

        private async Task RejectIdMD(int id, string Reason, int idstatus)
        {
            isLoading = true;
            QueryModel<Detail> query = new QueryModel<Detail>();
            Detail f = new Detail();
            string username = loginService.activeUser.userName;
            f.Id = id;
            f.Reason = string.Concat(username+": "+ Reason);
            f.IdStatus = idstatus;
            f.Description = loginService.activeUser.userName;

            query.Data = f;
            try
            {
                var d = await Imonitoringservices.RejectbyId(query, loginService.activeUser.token);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            await GetDetail(idHead);
            StateHasChanged();
            RejectConfirm = false;
            Reject = false;
            isLoading = false;
        }

        private async Task RejectCek(bool choice)
        {
            isLoading = true;
            RejectConfirm = choice;
            StateHasChanged();
            isLoading = false;
        }
    }
}
