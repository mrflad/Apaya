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
    public partial class KoliDetailInbond : ComponentBase
    {
        [Parameter]
        public string Id { get; set; }

        [Parameter]
        public string Priv { get; set; }

        //public ImportData FileResult = new ImportData();

        List<CrossDockInbondDetail> FileResult = new List<CrossDockInbondDetail>();
        List<CrossDockTypeFile> FileImages = new List<CrossDockTypeFile>();
        CrossDockInbondDetail EditTmpData = new CrossDockInbondDetail();
        CrossDockHeader CrossDockHeader = new CrossDockHeader();
        List<CrossDockHeaderTR> TR = new List<CrossDockHeaderTR>();
        // List<ImportDetail> DataEdit = new List<ImportDetail>();
        List<CrossDockTrackingFile> CrossDockTrackingFile = new List<CrossDockTrackingFile>();
        List<CrossDockHeaderTracking> CrossDockHeaderTracking = new List<CrossDockHeaderTracking>();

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

        IJSObjectReference _jsModule;


        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/CrossDock/KoliDetailInbond.razor.js");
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
                CrossDockInbondDetail.Data.FromSiteId = loginService.activeUser.location;

                var data = await CrossDockServices.GetCrossDockInbondDetail(loginService.activeUser.token, CrossDockInbondDetail);
                if (data.Data != null)
                {
                    FileResult = data.Data;
                }

                QueryModel<CrossDockHeaderData> CrossDockHeaderData = new QueryModel<CrossDockHeaderData>();
                CrossDockHeaderData.Data = new CrossDockHeaderData();
                CrossDockHeaderData.Data.CrossDockHeader.FromSiteId = loginService.activeUser.location;
                CrossDockHeaderData.Data.CrossDockHeader.Id= Convert.ToInt32(Id);

                var dataHeader = await CrossDockServices.GetCrossDockHeaderId(loginService.activeUser.token, CrossDockHeaderData);
                if (dataHeader.Data != null)
                {
                    CrossDockHeader = dataHeader.Data;
                }

                CrossDockHeaderTracking.Clear();
                QueryModel<CrossDockHeaderData> CrossDockTracking = new QueryModel<CrossDockHeaderData>();
                CrossDockTracking.Data = new CrossDockHeaderData();
                CrossDockTracking.Data.CrossDockHeader.Id = CrossDockHeader.Id;
                CrossDockTracking.Data.CrossDockHeader.FromSiteId = CrossDockHeader.FromSiteId;

                var dataTracking = await CrossDockServices.GetCrossDockHeaderTracking(loginService.activeUser.token, CrossDockTracking);
                if (dataTracking.Data != null)
                {
                    CrossDockHeaderTracking = dataTracking.Data;
                }

                QueryModel<CrossDockHeaderData> dataDetail = new QueryModel<CrossDockHeaderData>();
                dataDetail.Data = new CrossDockHeaderData();
                dataDetail.Data.CrossDockHeader.Id = CrossDockHeader.Id;
                dataDetail.Data.CrossDockHeader.FromSiteId = CrossDockHeader.FromSiteId;

                var result = await CrossDockServices.GetCrossDockHeaderTR(loginService.activeUser.token, dataDetail);
                if (result.Data != null)
                {
                    TR = result.Data;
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

        private void UpdateStatusAsync(int Id, int Type)
        {
            var data = FileResult.Where(x => x.Id == Id).FirstOrDefault();
            if (data != null)
            {
                EditTmpData = data;
            }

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

                QueryModel<CrossDockInbondDetailData> data = new QueryModel<CrossDockInbondDetailData>();
                data.Data = new CrossDockInbondDetailData();
                data.Data.CrossDockInbondDetail.FromSiteId = loginService.activeUser.location;
                data.Data.CrossDockInbondDetail.FromSiteName = loginService.locationName;
                data.Data.CrossDockInbondDetail.Id = EditTmpData.Id;
                data.Data.CrossDockInbondDetail.IdStatus = TypeDataStatus;
                data.userEmail = loginService.activeUser.userName;

                await CrossDockServices.UpdateCrossDockInbondDetail(loginService.activeUser.token, data);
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

        private void ConfirmAsync()
        {
            isConfirmButtonClicked = true;
            isModalVisible = true;

            StateHasChanged();
        }

        private void CancelAsync()
        {
            isConfirmButtonClicked = false;
            isModalVisible = true;

            StateHasChanged();
        }

        private async Task HandleUserChoiceAsync(bool choice)
        {
            userChoice = choice;

            if (choice == true && isConfirmButtonClicked == true)
            {
                await Confirm(); //Confirm
            }

            if (choice == true && isConfirmButtonClicked == false)
            {
                await Cancel(); //Cancel
            }

            isModalVisible = false;

            StateHasChanged();

        }

        private async Task Confirm()
        {
            isLoading = true;
            try
            {
                QueryModel<CrossDockHeaderData> dataDetail = new QueryModel<CrossDockHeaderData>();
                dataDetail.Data = new CrossDockHeaderData();

                dataDetail.Data.CrossDockHeader.FromSiteId = loginService.activeUser.location;
                dataDetail.Data.CrossDockHeader.FromSiteName = loginService.locationName;
                dataDetail.Data.CrossDockHeader.Id = CrossDockHeader.Id;
                dataDetail.Data.CrossDockHeader.IdStatus = 3;

                dataDetail.userEmail = loginService.activeUser.userName;

                var result = await CrossDockServices.UpdateCrossDockHeader(loginService.activeUser.token, dataDetail);
                if (result.isSuccess == true)
                {
                    navigate.NavigateTo($"/SummaryCrossDock");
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

                dataDetail.Data.CrossDockHeader.FromSiteId = loginService.activeUser.location;
                dataDetail.Data.CrossDockHeader.FromSiteName = loginService.locationName;
                dataDetail.Data.CrossDockHeader.Id = CrossDockHeader.Id;
                dataDetail.Data.CrossDockHeader.IdStatus = 10;

                dataDetail.userEmail = loginService.activeUser.userName;

                var result = await CrossDockServices.UpdateCrossDockHeader(loginService.activeUser.token, dataDetail);
                if (result.isSuccess == true)
                {
                    navigate.NavigateTo($"/SummaryCrossDock");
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

        private async void TrackingImage(int Id)
        {
            CrossDockTrackingFile.Clear();
            QueryModel<CrossDockHeader> CrossDockTrackingFileData = new QueryModel<CrossDockHeader>();
            CrossDockTrackingFileData.Data = new CrossDockHeader();
            CrossDockTrackingFileData.Data.Id = Convert.ToInt32(Id);
            CrossDockTrackingFileData.Data.FromSiteId = loginService.activeUser.location;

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
