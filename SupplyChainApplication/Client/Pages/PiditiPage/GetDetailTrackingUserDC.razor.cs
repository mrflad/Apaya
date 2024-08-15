using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using SupplyChainApplication.Client.Services.PiditiServices;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.DbModel;
using Newtonsoft.Json;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class GetDetailTrackingUserDC : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        private IJSRuntime JSRuntime { get; set; }
        [Parameter]
        public string NoBA { get; set; }

        [Parameter]
        public string toSideId { get; set; }

        private bool isLoading = true;

        public List<GetDetailTrackingUserModel> TrackingUser { get; set; }
        public string SearchTerm { get; set; } = "";
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalItems => FilteredData.Count();
        private int totalPages => (int)Math.Ceiling((decimal)totalItems / pageSize);
        private bool showMessageModal = false;
        private string message = "";
        private bool isDataNotFoundVisible = false;
        public string token;
        public string IdDetailTrackingUsers = "";


        public bool ShowPopup { get; set; }
        List<string> DataItemErr = new List<string>();


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            try
            {
                token = sessionStorage.GetItem<string>("token");
                GetDataDO(Base64Decode(toSideId));

                var updateModelGetHeaderPicklistToko = new GetDetailTRDC
                {

                    NoBA = NoBA,
                    IdDetailTrackingUsers = IdDetailTrackingUsers


                };


                QueryModel<GetDetailTRDC> acong = new QueryModel<GetDetailTRDC>();
                acong = new QueryModel<GetDetailTRDC>();
                acong.Data = new GetDetailTRDC();
                acong.Data = updateModelGetHeaderPicklistToko;
                acong.locationid = Convert.ToInt32(loginService.activeUser.location);






                var result = await PiditiService.GetDetailTrackingUserDC(acong, token);
                if (result.isSuccess)
                {
                    TrackingUser = result.Data;
                }


               

            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", ex.Message);
            }
            isLoading = false;
        }


        public async Task SaveSendAgain(string IdDetailTrackingUsernya)
        {
            isLoading = true;

            try
            {
                token = sessionStorage.GetItem<string>("token");
                var updateModelGetHeaderPicklistToko = new GetDetailTRDC
                {

                    NoBA = NoBA,
                    IdDetailTrackingUsers = IdDetailTrackingUsernya


                };


                QueryModel<GetDetailTRDC> acong = new QueryModel<GetDetailTRDC>();
                acong = new QueryModel<GetDetailTRDC>();
                acong.Data = new GetDetailTRDC();
                acong.Data = updateModelGetHeaderPicklistToko;
                acong.locationid = Convert.ToInt32(loginService.activeUser.location);






                var result = await PiditiService.GetDetailTrackingUserDC(acong, token);
                if (result.isSuccess)
                {
                    TrackingUser = result.Data;
                }


                var negativeQtyDocuments = TrackingUser?
                       .Where(item => item.quantity > 0)
                       .Select(item => new SourceLine
                       {
                           LineType = 2,
                           ItemNo = item.itemNo ?? string.Empty,
                           Quantity = item.quantity < 0 ? (item.quantity * -1) : item.quantity,
                           UnitofMeasureCode = item.Uom ?? string.Empty,
                           ItemBonus = false,
                           LotNo = item.lotNo ?? string.Empty
                       }).ToList();

                if (negativeQtyDocuments != null && negativeQtyDocuments.Any())
                {
                    foreach (var item in negativeQtyDocuments)
                    {
                        // Mengambil nilai NoBA dari TempData
                        var correspondingItem = TrackingUser.FirstOrDefault(x => x.itemNo == item.ItemNo && x.lotNo == item.LotNo);
                        string noBAValue = correspondingItem?.NoBA ?? string.Empty;

                        var negativeQtyDocument = new Document
                        {
                            Id = Guid.NewGuid(),
                            DocumentNo = string.Empty,
                            Store = toSideId ?? string.Empty,
                            SourceId = 6,
                            SourceofSupplied = loginService.activeUser?.location ?? string.Empty,
                            CategoryCode = item.ItemNo.Substring(0, 2),
                            ReplenishmentNo = string.Empty,
                            ReceiptNo = string.Empty,
                            NotaPenjualanNo = string.Empty,
                            RfqNo = string.Empty,
                            AssortmentNo = string.Empty,
                            ExternalDocumentNo = noBAValue,  // Menggunakan nilai NoBA dari model
                            IsXDock = false,
                            SourceofSuppliedType = 0,
                            SourceLines = new List<SourceLine> { item },
                            VendorShipmentNo = string.Empty,
                            VendorInvoiceNo = string.Empty
                        };

                        var negativeQtyDocumentList = new List<Document> { negativeQtyDocument };

                        // Mengubah JsonIsiData menjadi format string
                        var jsonIsiData = JsonConvert.SerializeObject(negativeQtyDocumentList).ToString();

                        var negativeQtyDocumentResult = await PiditiService.SendDocumentData(token, negativeQtyDocumentList);
                        
                        var updateModel = new UpdateTRTracking
                        {

                            StatusSent = negativeQtyDocumentResult.isSuccess.ToString(),
                            IdDetailTrackingUser = IdDetailTrackingUsernya
                        };

                        QueryModel<UpdateTRTracking> sentTR = new QueryModel<UpdateTRTracking>();
                        sentTR = new QueryModel<UpdateTRTracking>();
                        sentTR.Data = new UpdateTRTracking();
                        sentTR.Data = updateModel;
                        sentTR.userEmail = loginService.activeUser.userName.ToString();
                        sentTR.locationid = Convert.ToInt32(loginService.activeUser.location);


                        var resultSentTR = await PiditiService.UpdateTRStatus(token, sentTR);
                        if (resultSentTR.isSuccess)
                        {
                            isLoading = false;
                            await OnInitializedAsync();

                        }
                        else
                        {
                            isLoading = false;
                            message = "Error occurred: " + result.ErrorMessage;
                            showMessageModal = true;
                        }


                    }
                }
            }
            catch (Exception ex)
            {
                message = "Exception occurred: " + ex.Message;
                showMessageModal = true;
                
                ShowPopup = false;
            }
            finally
            {
                isLoading = false; // Menandakan bahwa proses telah selesai
            }
        }

        private async Task SubmitDataTrackingSendTR(AllHeaderDetailTrackingSendTR data)
        {
            QueryModel<AllHeaderDetailTrackingSendTR> DatanyaIni = new QueryModel<AllHeaderDetailTrackingSendTR>
            {
                Data = data,
                userEmail = loginService.activeUser.userName.ToString(),
                locationid = Convert.ToInt16(loginService.activeUser.location)
            };

            var result = await PiditiService.SendDataTR(token, DatanyaIni);
            string msg = result.Data.message.ToString();


            StateHasChanged();
        }

        private async Task SubmitDataInsertTrackingUser(HeaderDetaiTrackingUserInsert dataInsertTrackingUser)
        {
            QueryModel<HeaderDetaiTrackingUserInsert> DatanyaIni = new QueryModel<HeaderDetaiTrackingUserInsert>
            {
                Data = dataInsertTrackingUser,
                userEmail = loginService.activeUser.userName.ToString(),
                locationid = Convert.ToInt16(loginService.activeUser.location)
            };

            var result = await PiditiService.InsertTrackingUser(token, DatanyaIni);
            string msg = result.Data.message.ToString();



            StateHasChanged();
        }

        private void GetDataDO(string dataURL)
        {
            try
            {
                string[] tmpVal = dataURL.Split(";");

                toSideId = tmpVal[0].ToString();
                NoBA = tmpVal[1].ToString();

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private string GetRowStyle(ADetailSuggestBarangRusak item)
        {
            if (item.WaveNumber == 0)
            {
                return "background-color: #3DDAD7;";
            }

            return "background-color: transparent;";
        }


        internal string Base64Decode(string base64EncodedData)
        {
            if (string.IsNullOrEmpty(base64EncodedData))
            {
                Console.WriteLine("Base64 string is null or empty.");
                return string.Empty; // atau handle sesuai kebutuhan
            }


            string cleanBase64String = base64EncodedData.Trim()
                                             .Replace(" ", "+");

            // Coba dekode, dan tangani kesalahan yang mungkin terjadi
            try
            {
                var base64EncodedBytes = Convert.FromBase64String(cleanBase64String);
                return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Error decoding Base64 string: {ex.Message}");
                return null;
            }
        }









        private void NextPage() => currentPage = currentPage < totalPages ? currentPage + 1 : currentPage;
        private void PrevPage() => currentPage = currentPage > 1 ? currentPage - 1 : currentPage;
        private bool CanNext => currentPage < totalPages;
        private bool CanPrev => currentPage > 1;

        private IEnumerable<GetDetailTrackingUserModel> FilteredData => TrackingUser?
        .Where(item =>
       item.itemNo?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true);

        private IEnumerable<GetDetailTrackingUserModel> PagedFilteredData => FilteredData
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize);






    }
}
