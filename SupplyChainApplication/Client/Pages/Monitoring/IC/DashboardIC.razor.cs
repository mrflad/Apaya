using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.Monitoring;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Monitoring;
using SupplyChainApplication.Shared.MainModel.Piditi;

namespace SupplyChainApplication.Client.Pages.Monitoring.IC
{
    public partial class DashboardIC : ComponentBase
    {
        bool Uploads = false;
        string a = "f";
        List<Header> headers = new List<Header>();
        //private IJSObjectReference _jsModule;
        //string ar = "asda";
        protected override async Task OnInitializedAsync()
        {
            string a = "a";
            await LoadData();
        }

        private async Task Upload()
        {
            Uploads = ! Uploads;
            StateHasChanged();
        }



        private async Task LoadData()
        {
            headers.Clear();
            QueryModel<string> reqDo = new QueryModel<string>();
            reqDo.Data = a;
            var d = await Imonitoringservices.GetHeader(reqDo, loginService.activeUser.token);
            headers = d.Data;
            StateHasChanged();
        }
    }
}
