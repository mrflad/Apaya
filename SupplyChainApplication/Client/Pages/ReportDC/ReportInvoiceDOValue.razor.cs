using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.DbModel;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.MainModel.ReportDC;
using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
using DocumentFormat.OpenXml.Wordprocessing;

namespace SupplyChainApplication.Client.Pages.ReportDC
{
    public partial class ReportInvoiceDOValue : ComponentBase
    {
        [Parameter]
        public string Data { get; set; }

        List<ReportDOValue> Val = new List<ReportDOValue>();
        bool isLoading = false;
        string IdSiteData = string.Empty;
        string Destination = string.Empty;
        string NoLMSupplierToko = string.Empty;
        string StartDate = string.Empty;
        string EndDate = string.Empty;
        DateTime DODate;
        string Address = string.Empty;
        string Phone = string.Empty;
        string TransporterName = string.Empty;
        string Invoice = string.Empty;

        private IJSObjectReference _jsModule;

        protected override async void OnInitialized()
        {
            isLoading = true;
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ReportDC/ReportInvoiceDOValue.razor.js");
            if (!string.IsNullOrEmpty(Data))
            {
                await SplitData(Base64Decode(Data));
                await CheckDtaLM();
            }
            isLoading = false;
            StateHasChanged();
        }
        private async Task CheckDtaLM()
        {
            isLoading = true;
            try
            {
                QueryModel<ReportDOValue> dataDetail = new QueryModel<ReportDOValue>();
                dataDetail.Data = new ReportDOValue();
                dataDetail.Data.DepartureSite = IdSiteData;
                dataDetail.Data.DestinationSite = Destination;
                dataDetail.Data.LoadManifestNo = NoLMSupplierToko;
                dataDetail.Data.StartDate = StartDate;
                dataDetail.Data.EndDate = EndDate;

                var result = await ReportDCServices.GetDataDOWithValue(loginService.activeUser?.token ?? string.Empty, dataDetail);
                if (result.isSuccess == true)
                {
                    Val = result.Data;
                    DODate = new DateTime(1900, 1, 1).AddDays(Convert.ToInt64(Val?.FirstOrDefault()?.DODate ) - 2);

                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", ex.Message);
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task SplitData(string Data)
        {
            try
            {
                string[] val = Data.Split('|');
                IdSiteData = val[0].ToString();
                Destination = val[1].ToString();
                NoLMSupplierToko = val[2].ToString();
                StartDate = val[3].ToString();
                EndDate = val[4].ToString();
                Address = val[5].ToString();
                Phone = val[6].ToString();
                TransporterName = val[7].ToString();
                Invoice = val[8].ToString();
            }
            catch (Exception ex)
            {
                await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", ex.Message);
            }
        }

        private string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = Convert.FromBase64String(base64EncodedData);
            return Encoding.UTF8.GetString(base64EncodedBytes);
        }


    }
}
