using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Client.Services.PurchaseImportServices;
using SupplyChainApplication.Shared.MainModel.PurchaseImport;

namespace SupplyChainApplication.Client.Pages.PurchaseImportPages
{
    public partial class Dashboard : ComponentBase
    {
        ImportDashboard FileResult = new ImportDashboard(); 

        protected override async Task OnInitializedAsync()
        {
            FileResult = new ImportDashboard();
            var data = await PurchaseImportServices.GetImportDashboard(loginService.activeUser.token);
            if (data.Data != null)
            {
                FileResult = data.Data;
            }
        }
        private  void SummaryNew()
        {
            navigate.NavigateTo($"/Summary/1");

        }
        private  void SummaryApprove()
        {
            navigate.NavigateTo($"/Summary/2");

        }
        private  void SummaryReject()
        {
            navigate.NavigateTo($"/Summary/3");

        }
        private  void SummaryRevise()
        {
            navigate.NavigateTo($"/Summary/6");

        }
    }
}
