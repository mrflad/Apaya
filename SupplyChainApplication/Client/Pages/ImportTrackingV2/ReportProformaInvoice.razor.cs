using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using SupplyChainApplication.Shared.MainModel.ImportTracking;
using SupplyChainApplication.Shared.DbModel;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;
using SupplyChainApplication.Shared.MainModel.Stream;
using SupplyChainApplication.Shared.MainModel;
using ClosedXML.Excel;
using System.Xml.Linq;
using ClosedXML.Graphics;
using System.IO;
using ClosedXML.Excel.Drawings;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using SupplyChainApplication.Shared.MainModel.Login;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Linq;
using System.ComponentModel;
using AntDesign;
using DocumentFormat.OpenXml.Vml;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.PurchaseImportServices;

namespace SupplyChainApplication.Client.Pages.ImportTrackingV2
{
    public partial class ReportProformaInvoice : ComponentBase
    {
        [Parameter]
        public string Id { get; set; }

        private ImportPIDataV2 FileResult = new ImportPIDataV2();
        private ImportRequestVendorResultV2 ImportRequestVendorResult = new ImportRequestVendorResultV2();
       // private ImportRequestItemResultV2 ImportRequestItemResult = new ImportRequestItemResultV2();
        private ImportPortResultV2 ImportPortResult = new ImportPortResultV2();
        IJSObjectReference _jsModule;
        List<ImportPOHeaderV2> ImportPOHeaderData = new List<ImportPOHeaderV2>();
        ImportPIDataV2 Result = new ImportPIDataV2();
        List<ImportMasterCurrencyV2> MasterCurrency = new List<ImportMasterCurrencyV2>();
        //ImportPOData POData = new ImportPOData();
        private bool isLoading = false;
        private string DestinationName = string.Empty;


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            //_jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ImportTrackingV2/ReportSeuggestPOImport.razor.js");
            await GetMasterCurrency();
            await LoadData();
            isLoading = false;
            StateHasChanged();
        }

        private async Task GetMasterCurrency()
        {
            try
            {
                var data = await ImportTrackingServices.GetImportMasterCurrency(loginService.activeUser.token);

                if (data.isSuccess)
                {
                    MasterCurrency = data.Data;
                }


                var getPort = await ImportTrackingServices.GetPort(loginService.activeUser.token);
                if (getPort.Data != null)
                {
                    ImportPortResult = getPort.Data;
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private async Task LoadData()
        {
            try
            {
                //QueryModel<ImportPOHeader> PoVal = new QueryModel<ImportPOHeader>();
                //PoVal.Data = new ImportPOHeader();
                //PoVal.Data.Id = Id;

                //var tmpVal = await ImportTrackingServices.GetImportPOHeaderById(loginService.activeUser.token, PoVal);
                //if (tmpVal.Data != null)
                //{
                //    POData = tmpVal.Data;
                //}

                Result = new ImportPIDataV2();

                QueryModel<ImportPIHeaderV2> ImportDataV2 = new QueryModel<ImportPIHeaderV2>();
                ImportDataV2.Data = new ImportPIHeaderV2();
                ImportDataV2.Data.Id = Convert.ToInt32(Id);

                var PiData = await ImportTrackingServices.GetImportPIHeaderById(loginService.activeUser.token, ImportDataV2);
                if (PiData.Data != null)
                {
                    Result = PiData.Data;
                }


                QueryModel<ImportDataV2> vendor = new QueryModel<ImportDataV2>();
                vendor.Data = new ImportDataV2();
                vendor.Data.ImportHeader.IdVendor = Result.ImportPIHeader.IdVendor;

                var getVendor = await ImportTrackingServices.GetVendor(loginService.activeUser.token, vendor);
                if (getVendor.Data != null)
                {
                    ImportRequestVendorResult = getVendor.Data;
                }

                //QueryModel<ImportDataV2> item = new QueryModel<ImportDataV2>();
                //item.Data = new ImportDataV2();

                //foreach (var data in Result.ImportPIDetail)
                //{
                //    if (data.IdItem != "SAMPLE")
                //    {
                //        ImportDetailV2 valData = new ImportDetailV2();
                //        valData.IdItem = data.IdItem;
                //        item.Data.ImportDetail.Add(valData);
                //    }
                //}

                //var getItem = await ImportTrackingServices.GetItem(loginService.activeUser.token, item);
                //if (getItem.Data != null)
                //{
                //    ImportRequestItemResult = getItem.Data;
                //}

                DestinationName = loginService.locationsList.Where(x => x.locationId == Result.ImportHeader.IdSite).FirstOrDefault()?.locationName ?? string.Empty;

            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }


    }
}
