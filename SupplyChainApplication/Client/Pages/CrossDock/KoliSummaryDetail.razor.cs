using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.CrossDock;
using System.Globalization;
using System.Numerics;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
using SupplyChainApplication.Client.Services.PurchaseImportServices;
using DocumentFormat.OpenXml.Wordprocessing;

namespace SupplyChainApplication.Client.Pages.CrossDock
{
    public partial class KoliSummaryDetail : ComponentBase
    {
        [Parameter]
        public string Id { get; set; }

        [Parameter]
        public string FromSiteId { get; set; }

        [Parameter]
        public string Priv { get; set; }

        List<CrossDockHeaderTracking> CrossDockHeaderTracking = new List<CrossDockHeaderTracking>();
        List<CrossDockInbondDetail> FileResult = new List<CrossDockInbondDetail>();
        List<CrossDockOutbondDetail> FileResultOutbond = new List<CrossDockOutbondDetail>();
        List<CrossDockTypeFile> FileImages = new List<CrossDockTypeFile>();
        List<CrossDockTypeFile> FileImagesOutBond = new List<CrossDockTypeFile>();
        CrossDockInbondDetail EditTmpData = new CrossDockInbondDetail();
        CrossDockHeader CrossDockHeader = new CrossDockHeader();
        CrossDockOutbondDetail OutbnondDetail = new CrossDockOutbondDetail();
        List<CrossDockTrackingFile> CrossDockTrackingFile = new List<CrossDockTrackingFile>();
        List<CrossDockHeaderTR> TR = new List<CrossDockHeaderTR>();
        List<CrossDockVendor> CrossDockVendor = new List<CrossDockVendor>();

        private string ItemNo;
        private string ItemName;
        private decimal CurrQty;
        private decimal EditQty;
        private int EditId;
        private string alertMessage;
        private bool userChoice;
        private bool isConfirmButtonClicked = false;
        private bool isModalVisible = false;
        private bool isLoading = false;

        string Remark = string.Empty;


        private bool isConfirmButtonClickedStatus = false;
        private bool isModalVisibleStatus = false;
        private int TypeDataStatus = 0;

        private bool remarkLD = false;
        private string alertMessageRemarkLD = string.Empty;
        private string NoLD = string.Empty;

        private string TransitToTmp = string.Empty;
        private string LoadingDocumentTmp = string.Empty;


        IJSObjectReference _jsModule;


        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/CrossDock/KoliSummaryDetail.razor.js");
            await LoadData();
            isLoading = false;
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

                CrossDockHeaderTracking.Clear();
                QueryModel<CrossDockHeaderData> CrossDockTracking = new QueryModel<CrossDockHeaderData>();
                CrossDockTracking.Data = new CrossDockHeaderData();
                CrossDockTracking.Data.CrossDockHeader.Id = CrossDockHeader.Id;
                CrossDockTracking.Data.CrossDockHeader.FromSiteId = FromSiteId;

                var dataTracking = await CrossDockServices.GetCrossDockHeaderTracking(loginService.activeUser.token, CrossDockTracking);
                if (dataTracking.Data != null)
                {
                    CrossDockHeaderTracking = dataTracking.Data;
                }

                QueryModel<CrossDockHeaderData> dataDetail = new QueryModel<CrossDockHeaderData>();
                dataDetail.Data = new CrossDockHeaderData();
                dataDetail.Data.CrossDockHeader.Id = CrossDockHeader.Id;
                dataDetail.Data.CrossDockHeader.FromSiteId = FromSiteId;

                var result = await CrossDockServices.GetCrossDockHeaderTR(loginService.activeUser.token, dataDetail);
                if (result.Data != null)
                {
                    TR = result.Data;
                }

                var VendorData = await CrossDockServices.GetCrossDockVendor(loginService.activeUser.token);
                if (VendorData.Data != null)
                {
                    CrossDockVendor = VendorData.Data;
                }


                StateHasChanged();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private async void TrackingImage(int Id)
        {
            CrossDockTrackingFile.Clear();
            QueryModel<CrossDockHeader> CrossDockTrackingFileData = new QueryModel<CrossDockHeader>();
            CrossDockTrackingFileData.Data = new CrossDockHeader();
            CrossDockTrackingFileData.Data.Id = Convert.ToInt32(Id);
            CrossDockTrackingFileData.Data.FromSiteId = FromSiteId;

            var data = await CrossDockServices.GetCrossDockAllFiles(loginService.activeUser.token, CrossDockTrackingFileData);
            if (data.Data != null)
            {
                CrossDockTrackingFile = data.Data;
            }

            StateHasChanged();
        }

        private async void DownloadFileAllFiles(CrossDockTrackingFile File)
        {
            isLoading = true;
            alertMessage = null;
            try
            {
                QueryModel<CrossDockTypeFile> CrossDockTypeFile = new QueryModel<CrossDockTypeFile>();
                CrossDockTypeFile.Data = new CrossDockTypeFile();
                CrossDockTypeFile.Data.FileName = File.FileName;
                CrossDockTypeFile.Data.FilePath = File.FilePath;

                var data = await CrossDockServices.GetCrossDockDownloadFile(loginService.activeUser.token, CrossDockTypeFile);
                if (data.Data != null)
                {
                    var contentType = new MemoryStream(data.Data.fileContent);
                    using var streamRef = new DotNetStreamReference(stream: contentType);

                    await _jsModule.InvokeVoidAsync("exportStream", data.Data.FileName, streamRef);
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            isLoading = false;

            StateHasChanged();
        }

        private async Task ReportKoli()
        {
            string Id = CrossDockHeader.Id.ToString();
            string FromSiteId = CrossDockHeader.FromSiteId.ToString();
            string url = navigate.ToAbsoluteUri($"/ReportKoli/{Id}/{FromSiteId}").ToString();
            iJSRuntime.InvokeVoidAsync("open", url, "_blank");
        }

        private async Task ReportResi()
        {
            string Id = CrossDockHeader.Id.ToString();
            string FromSiteId = CrossDockHeader.FromSiteId.ToString();
            string url = navigate.ToAbsoluteUri($"/ReportResi/{Id}/{FromSiteId}").ToString();
            iJSRuntime.InvokeVoidAsync("open", url, "_blank");
        }

        private async Task SuratJalan()
        {
            string Id = CrossDockHeader.Id.ToString();
            string FromSiteId = CrossDockHeader.FromSiteId.ToString();
            string url = navigate.ToAbsoluteUri($"/ReportSuratJalan/{Id}/{FromSiteId}").ToString();
            iJSRuntime.InvokeVoidAsync("open", url, "_blank");
        }

    }
}
