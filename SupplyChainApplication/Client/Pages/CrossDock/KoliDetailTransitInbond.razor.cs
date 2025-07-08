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
using DocumentFormat.OpenXml.Drawing.Diagrams;

namespace SupplyChainApplication.Client.Pages.CrossDock
{
    public partial class KoliDetailTransitInbond : ComponentBase
    {
        [Parameter]
        public string Id { get; set; }

        [Parameter]
        public string FromSiteId { get; set; }

        [Parameter]
        public string Priv { get; set; }

        //public ImportData FileResult = new ImportData();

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
        CrossDockHeaderDeliveryTransit RejectCheck = new CrossDockHeaderDeliveryTransit();

        private string ItemNo;
        private string ItemName;
        private decimal CurrQty;
        private decimal EditQty;
        private int EditId;
        private string alertMessage;
        private bool userChoice;
        private bool isConfirmButtonClicked = false;
        private bool isCancelBackButtonClicked = false;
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
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/CrossDock/KoliDetailTransitInbond.razor.js");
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

                FileResultOutbond.Clear();
                QueryModel<CrossDockInbondDetail> CrossDockOutbondDetail = new QueryModel<CrossDockInbondDetail>();
                CrossDockOutbondDetail.Data = new CrossDockInbondDetail();
                CrossDockOutbondDetail.Data.CrossDockHeaderId = Convert.ToInt32(Id);
                CrossDockOutbondDetail.Data.FromSiteId = FromSiteId;
                CrossDockOutbondDetail.Data.SourceSiteId = loginService.activeUser.location;

                var dataoutbond = await CrossDockServices.GetCrossDockTransitInbondDetailByCrossDockID(loginService.activeUser.token, CrossDockOutbondDetail);
                if (dataoutbond.Data != null)
                {
                    FileResultOutbond = dataoutbond.Data;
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

        private void EditStatus(int Id)
        {
            var data = FileResult.Where(x => x.Id == Id).FirstOrDefault();
            if (data != null)
            {
                EditTmpData = data;
            }

            StateHasChanged();
        }

        private async void GetFile(int Id)
        {
            FileImages.Clear();
            QueryModel<CrossDockInbondDetail> CrossDockInbondDetail = new QueryModel<CrossDockInbondDetail>();
            CrossDockInbondDetail.Data = new CrossDockInbondDetail();
            CrossDockInbondDetail.Data.Id = Convert.ToInt32(Id);
            CrossDockInbondDetail.Data.FromSiteId = loginService.activeUser.location;

            var data = await CrossDockServices.GetCrossDockInbondDetailFile(loginService.activeUser.token, CrossDockInbondDetail);
            if (data.Data != null)
            {
                FileImages = data.Data;
            }

            StateHasChanged();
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

        private async void GetFileOutbonnd(int Id)
        {
            FileImagesOutBond.Clear();
            QueryModel<CrossDockOutbondDetail> CrossDockOutbondDetail = new QueryModel<CrossDockOutbondDetail>();
            CrossDockOutbondDetail.Data = new CrossDockOutbondDetail();
            CrossDockOutbondDetail.Data.Id = Convert.ToInt32(Id);
            CrossDockOutbondDetail.Data.FromSiteId = loginService.activeUser.location;

            var data = await CrossDockServices.GetCrossDockOutbondDetailFile(loginService.activeUser.token, CrossDockOutbondDetail);
            if (data.Data != null)
            {
                FileImagesOutBond = data.Data;
            }

            StateHasChanged();
        }

        private void UpdateStatusAsync(int Type)
        {
            isConfirmButtonClickedStatus = true;
            isModalVisibleStatus = true;
            TypeDataStatus = Type;

            StateHasChanged();
        }

        private async Task HandleUserChoiceAsyncStatus(bool choice)
        {
            isLoading = true;

            if (choice == true && isConfirmButtonClickedStatus == true)
            {

                isModalVisibleStatus = false;

                QueryModel<CrossDockHeaderDeliveryTransit> data = new QueryModel<CrossDockHeaderDeliveryTransit>();
                data.Data = new CrossDockHeaderDeliveryTransit();
                data.Data = RejectCheck;
                data.userEmail = loginService.activeUser.userName;

                await CrossDockServices.UpdateCrossDockInbondDetailTransit(loginService.activeUser.token, data);
                await LoadData();

            }

            if (choice == false)
            {
                isModalVisibleStatus = false;
                await LoadData();
            }

            isLoading = false;
            StateHasChanged();

        }

        private async void DownloadFile(CrossDockTypeFile File)
        {
            isLoading = true;
            alertMessage = null;
            try
            {
                QueryModel<CrossDockTypeFile> CrossDockTypeFile = new QueryModel<CrossDockTypeFile>();
                CrossDockTypeFile.Data = new CrossDockTypeFile();
                CrossDockTypeFile.Data = File;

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

        private async Task ConfirmAsync()
        {
            try
            {
                var data = FileResult.Where(x => x.IdStatus == 11).ToList();
                bool result = true;

                foreach (var valdata in data)
                {
                    if (FileResultOutbond.Any(x => x.CrossDockInbondDetailId == valdata.Id && x.IdStatus == 11) == false)
                    {
                        result = false;
                        break;
                    }
                }

                if (result == false)
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data Belum Selesai..!");
                }
                else
                {
                    isConfirmButtonClicked = true;
                    isModalVisible = true;
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }


            StateHasChanged();
        }

        private void CancelAsync()
        {
            isConfirmButtonClicked = false;
            isModalVisible = true;
            isCancelBackButtonClicked = false;

            StateHasChanged();
        }

        private void CancelBackAsync()
        {
            isConfirmButtonClicked = false;
            isModalVisible = true;
            isCancelBackButtonClicked = true;

            StateHasChanged();
        }

        private async Task HandleUserChoiceAsync(bool choice)
        {
            userChoice = choice;

            if (choice == true && isConfirmButtonClicked == true && isCancelBackButtonClicked == false)
            {
                await Confirm();
                isModalVisible = false;
            }

            if (choice == true && isConfirmButtonClicked == false && isCancelBackButtonClicked == false)
            {
                await Cancel(); //Cancel
                isModalVisible = false;
            }

            if (choice == true && isConfirmButtonClicked == false && isCancelBackButtonClicked == true)
            {
                await CancelBack();
                isModalVisible = false;
            }

            if (choice == false)
            {
                isModalVisible = false;
                isCancelBackButtonClicked = false;
            }

            StateHasChanged();

        }

        private async Task Confirm()
        {
            isLoading = true;
            try
            {
                QueryModel<CrossDockHeaderData> dataDetail = new QueryModel<CrossDockHeaderData>();
                dataDetail.Data = new CrossDockHeaderData();

                dataDetail.Data.CrossDockHeader.FromSiteId = CrossDockHeader.FromSiteId;
                dataDetail.Data.CrossDockHeader.FromSiteName = CrossDockHeader.FromSiteName;
                dataDetail.Data.CrossDockHeader.ToSiteId = loginService.activeUser.location;
                dataDetail.Data.CrossDockHeader.ToSiteName = loginService.locationName;
                dataDetail.Data.CrossDockHeader.Id = CrossDockHeader.Id;
                if (CrossDockHeader.ToSiteId == loginService.activeUser.location)
                {
                    dataDetail.Data.CrossDockHeader.IdStatus = 9;
                }
                else
                {
                    dataDetail.Data.CrossDockHeader.IdStatus = 7;
                }


                dataDetail.userEmail = loginService.activeUser.userName;

                var result = await CrossDockServices.UpdateCrossDockHeaderTransit(loginService.activeUser.token, dataDetail);
                if (result.isSuccess == true)
                {
                    navigate.NavigateTo($"/SummaryCrossDockTransit");
                }
                else
                {
                    alertMessage = result.ErrorMessage;
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task Cancel()
        {
            isLoading = true;
            try
            {
                QueryModel<CrossDockHeaderData> dataDetail = new QueryModel<CrossDockHeaderData>();
                dataDetail.Data = new CrossDockHeaderData();

                dataDetail.Data.CrossDockHeader.FromSiteId = CrossDockHeader.FromSiteId;
                dataDetail.Data.CrossDockHeader.FromSiteName = CrossDockHeader.FromSiteName;
                dataDetail.Data.CrossDockHeader.ToSiteId = loginService.activeUser.location;
                dataDetail.Data.CrossDockHeader.ToSiteName = loginService.locationName;
                dataDetail.Data.CrossDockHeader.Id = CrossDockHeader.Id;
                dataDetail.Data.CrossDockHeader.IdStatus = 10;

                dataDetail.userEmail = loginService.activeUser.userName;

                var result = await CrossDockServices.UpdateCrossDockHeaderTransit(loginService.activeUser.token, dataDetail);
                if (result.isSuccess == true)
                {
                    navigate.NavigateTo($"/SummaryCrossDockTransit");
                }
                else
                {
                    alertMessage = result.ErrorMessage;
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task CancelBack()
        {
            isLoading = true;

            if (CrossDockHeader == null ||
                CrossDockHeaderTracking == null ||
                loginService?.activeUser == null ||
                string.IsNullOrEmpty(loginService.locationName))
            {
                alertMessage = "Required data is missing. Please refresh or contact support.";
                isLoading = false;
                StateHasChanged();
                return;
            }

            try
            {
                QueryModel<CrossDockHeaderData> dataDetail = new QueryModel<CrossDockHeaderData>();
                dataDetail.Data = new CrossDockHeaderData();
                dataDetail.Data.CrossDockHeader = new CrossDockHeader();

                // Get last relevant tracking from current location with status 5
                var CheckTrackLast = CrossDockHeaderTracking
                    .Where(x =>
                        x.CrossDockHeaderId == CrossDockHeader.Id &&
                        x.IdStatus == 5 &&
                        x.ToTransitId == loginService.activeUser.location)
                    .OrderByDescending(x => x.Id)
                    .FirstOrDefault();

                string previousFromSiteId = CheckTrackLast?.FromSiteId;
                string originalFromSiteId = CrossDockHeader.FromSiteId;

                if (CheckTrackLast.ToTransitId == loginService.activeUser.location)
                {
                    if (previousFromSiteId == originalFromSiteId)
                    {
                        // Outbound Process
                        dataDetail.Data.CrossDockHeader.IdStatus = 4;
                        dataDetail.Data.CrossDockHeader.Id = CrossDockHeader.Id;
                        dataDetail.Data.CrossDockHeader.IdCode = CrossDockHeader.IdCode;
                        dataDetail.Data.CrossDockHeader.FromSiteId = CrossDockHeader.FromSiteId;
                        dataDetail.Data.CrossDockHeader.FromSiteName = CrossDockHeader.FromSiteName;
                        dataDetail.Data.CrossDockHeader.ToSiteId = loginService.activeUser.location;
                        dataDetail.Data.CrossDockHeader.ToSiteName = loginService.locationName;
                    }
                    else
                    {
                        // Transit Outbound Process
                        dataDetail.Data.CrossDockHeader.IdStatus = 8;
                        dataDetail.Data.CrossDockHeader.Id = CrossDockHeader.Id;
                        dataDetail.Data.CrossDockHeader.IdCode = CrossDockHeader.IdCode;
                        dataDetail.Data.CrossDockHeader.FromSiteId = CrossDockHeader.FromSiteId;
                        dataDetail.Data.CrossDockHeader.FromSiteName = CrossDockHeader.FromSiteName;
                        dataDetail.Data.CrossDockHeader.ToSiteId = CheckTrackLast.FromSiteId; //ini ganti ke 10036
                        dataDetail.Data.CrossDockHeader.ToSiteName = CheckTrackLast.FromSiteName; //ini ganti  ke DC CIPEUCANG
                    }
                }
                else
                {
                    alertMessage = "Lokasi Inbound Berbeda.";
                }

                dataDetail.userEmail = loginService.activeUser.userName;

                var result = await CrossDockServices.UpdateCrossDockHeaderTransit(loginService.activeUser.token, dataDetail);

                if (result.isSuccess)
                {
                    navigate.NavigateTo("/SummaryCrossDockTransit");
                }
                else
                {
                    alertMessage = result.ErrorMessage ?? "An error occurred during the update.";
                }
            }
            catch (Exception ex)
            {
                alertMessage = $"Unexpected error: {ex.Message}";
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

        private void UpdateStatusAsync(int Id, int Type)
        {
            var data = FileResultOutbond.Where(x => x.CrossDockInbondDetailId == Id && x.IdStatus == 11).FirstOrDefault();
            if (data != null)
            {
                RejectCheck.Id = data.Id;
                RejectCheck.FromSiteId = CrossDockHeader.FromSiteId;
                RejectCheck.FromSiteName = CrossDockHeader.FromSiteName;
                RejectCheck.IdStatus = Type;
            }

            isConfirmButtonClickedStatus = true;
            isModalVisibleStatus = true;

            StateHasChanged();
        }

    }
}
