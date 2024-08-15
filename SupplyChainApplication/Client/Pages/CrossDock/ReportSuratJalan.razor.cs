using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.CrossDock;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.CrossDock;


namespace SupplyChainApplication.Client.Pages.CrossDock
{
    public partial class ReportSuratJalan : ComponentBase
    {
        [Parameter]
        public string Id { get; set; }
        [Parameter]
        public string FromSiteId { get; set; }

        List<CrossDockInbondDetail> FileResult = new List<CrossDockInbondDetail>();
        CrossDockHeader CrossDockHeader = new CrossDockHeader();

        IJSObjectReference _jsModule;

        protected override async Task OnInitializedAsync()
        {
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/CrossDock/ReportKoli.razor.js");
            await LoadData();
            StateHasChanged();
        }

        private async Task LoadData()
        {
            try
            {
                FileResult.Clear();
                QueryModel<CrossDockInbondDetail> CrossDockInbondDetail = new QueryModel<CrossDockInbondDetail>();
                CrossDockInbondDetail.Data = new CrossDockInbondDetail();
                CrossDockInbondDetail.Data.CrossDockHeaderId = Convert.ToInt32(Id);
                CrossDockInbondDetail.Data.FromSiteId = FromSiteId;

                var data = await CrossDockServices.GetCrossDockInbondDetail(loginService.activeUser.token, CrossDockInbondDetail);
                if (data.Data != null)
                {
                    FileResult = data.Data;
                }

                QueryModel<CrossDockHeaderData> CrossDockHeaderData = new QueryModel<CrossDockHeaderData>();
                CrossDockHeaderData.Data = new CrossDockHeaderData();
                CrossDockHeaderData.Data.CrossDockHeader.FromSiteId = FromSiteId;
                CrossDockHeaderData.Data.CrossDockHeader.Id = Convert.ToInt32(Id);

                var dataHeader = await CrossDockServices.GetCrossDockHeaderId(loginService.activeUser.token, CrossDockHeaderData);
                if (dataHeader.Data != null)
                {
                    CrossDockHeader = dataHeader.Data;
                }


                StateHasChanged();

                await Task.Run(async () =>
                {
                    await _jsModule.InvokeVoidAsync("triggerPrintPage");
                });

            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
    }
}
