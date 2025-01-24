using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using SupplyChainApplication.Client.Services.PiditiServices;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.DbModel;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text.Json;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.ComponentModel;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class DetailSuggestBarangRusakDC : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        private IJSRuntime JSRuntime { get; set; }




        [Parameter]
        public string Initial { get; set; }
        [Parameter]
        public string NomorBa { get; set; }
        [Parameter]
        public string NomorBANYA { get; set; }


        [Parameter]
        public string ToSiteId { get; set; }
        [Parameter]
        public string IdStatusHeader { get; set; }

        [Parameter]
        public string SideidNya { get; set; }


        [Parameter]
        public string DepartureSite { get; set; }

        [Parameter]
        public string Initialsss { get; set; }


        private bool isLoading = true;

        private GetHeaderBarangBermasalah currentItemForApproved;
        public List<ADetailSuggestBarangRusak> BarangRusak { get; set; }
        public string SearchTerm { get; set; } = "";
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalItems => FilteredData.Count();
        private int totalPages => (int)Math.Ceiling((decimal)totalItems / pageSize);
        private bool showMessageModal = false;
        private string message = "";
        private bool isDataNotFoundVisible = false;
        public string token;
        private bool isRejectPopupVisible = false;

        private bool isCommentPopupVisible = false;
        public List<ADetailSuggestBarangRusak> TempData { get; set; }  // Perubahan dari List<dynamic>
        public bool ShowPopup { get; set; }
        List<string> DataItemErr = new List<string>();
        private bool isRejectApprove = false;
        private bool isModalVisible = false;
        private string noBANyas;
        private string noBANyasPositif;
        private string sourceofSuppliednya;
        private string storenya;
        public string IdDetailTrackingUsers = "";
        private bool SentTR = false;
        private List<DetailHistoryEditBarangRusakModel> historyReject;
        private string _comment;


        public List<GetDetailTrackingUserModel> TrackingUser { get; set; }
        private bool isHistoryRejectPopupVisible = false;
        protected override async Task OnInitializedAsync()
        {
            isLoading = true; // Indikator loading dimulai
            try
            {
                token = sessionStorage.GetItem<string>("token");


                ToSiteId = Base64Decode(ToSiteId);

                IdStatusHeader = Base64Decode(IdStatusHeader);

                GetDataDO(Base64Decode(DepartureSite));
                GetDataDO(Base64Decode(NomorBa));


                var suggestDetailmodel = new DataSuggestBA
                {

                    NomorBA = NomorBa
                };


                QueryModel<DataSuggestBA> acong = new QueryModel<DataSuggestBA>();
                acong = new QueryModel<DataSuggestBA>();
                acong.Data = new DataSuggestBA();
                acong.Data = suggestDetailmodel;
                acong.locationid = Convert.ToInt32(loginService.activeUser.location);


                isLoading = true;
                var result = await PiditiService.GetDetailSuggestBarangRusakDC(acong, token); ;



                if (result.isSuccess)
                {
                    BarangRusak = result.Data.Select(x => new ADetailSuggestBarangRusak()
                    {
                        IdHeaderSuggestBarangRusak = x.IdHeaderSuggestBarangRusak,
                        IdDetailSuggestBarangRusak = x.IdDetailSuggestBarangRusak,
                        Initial = x.Initial,
                        WaveNumber = x.WaveNumber,
                        ShipmentId = x.ShipmentId,
                        NomorBA = x.NomorBA,
                        IdStatus = x.IdStatus,
                        ItemNo = x.ItemNo,
                        Description = x.Description,
                        Lottable2 = x.Lottable2,
                        TotalQty = x.TotalQty,
                        UOM = x.UOM,
                        store = x.store,
                        KeteranganBarang = x.KeteranganBarang,
                        Decision = x.Decision,
                        StatusName = x.StatusName,
                        BaSistem = x.BaSistem
                    }).ToList();

                    if (BarangRusak.Any())
                    {
                        NomorBANYA = BarangRusak.First().NomorBA;
                        SideidNya = BarangRusak.First().store;
                        Initialsss = BarangRusak.First().Initial;



                    }
                }
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", ex.Message);
            }
            finally
            {
                isLoading = false; // Indikator loading berakhir, baik sukses atau gagal

            }

        }


        private bool AnyItemNotApproved => BarangRusak != null && IdStatusHeader != "2";

        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        public async Task NavigateToDetailBarsak()
        {
            string tempurl = Base64Encode($"{loginService.activeUser.location};{Initial};{NomorBa};{ToSiteId};{IdStatusHeader}");

            NavigationManager.NavigateTo($"/DetailSuggestBADC/{tempurl}");
            await OnInitializedAsync();
        }


        private async Task ViewHistoryEditBarangRusak()
        {
            isLoading = true;
            var getDataDetailHistoryEdit = new GetDetailHistoryEdit
            {
                NoBA = NomorBANYA,
                Initial = Initial
            };

            QueryModel<GetDetailHistoryEdit> acong = new QueryModel<GetDetailHistoryEdit>();
            acong = new QueryModel<GetDetailHistoryEdit>();
            acong.Data = new GetDetailHistoryEdit();
            acong.Data = getDataDetailHistoryEdit;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            var result = await PiditiService.GetDetailHistoryEditBarangRusakDC(acong, token);

            if (result.isSuccess && result.Data != null)
            {
                historyReject = result.Data;
                isHistoryRejectPopupVisible = true;
                isLoading = false;
            }
            else
            {
                isLoading = false;
            }

        }


        private async Task ConfirmSuggest()
        {
            var results = new List<ADetailSuggestBarangRusak>();

            var groupedDatas = BarangRusak
             .Where(item => (item.IdStatus == 4 || item.IdStatus == 17)
                            && item.TotalQty != 0)
             .GroupBy(item => new
             {
                 item.ShipmentId,
                 item.ItemNo,
                 item.WaveNumber,
                 item.Description,
                 item.Lottable2,
                 item.UOM,
                 item.BaSistem,
                 item.store
             })
             .ToList();

            foreach (var group in groupedDatas)
            {
                var suggestResult = new ADetailSuggestBarangRusak
                {
                    WaveNumber = group.Key.WaveNumber,
                    ItemNo = group.Key.ItemNo,
                    Description = group.Key.Description,
                    ShipmentId = group.Key.ShipmentId,
                    Lottable2 = group.Key.Lottable2,
                    UOM = group.Key.UOM,
                    BaSistem = group.Key.BaSistem,
                    store = group.Key.store,
                    TotalQty = 0
                };

                foreach (var item in group)
                {
                    var decision = item.Decision;  // Menggunakan nilai aktual dari input pengguna
                    var qty = item.TotalQty;

                    var description = item.KeteranganBarang;

                    switch (description)
                    {
                        case "BARANG CACAT":
                            if (decision == "Tolak")

                                if (qty < 0)
                                    suggestResult.TotalQty -= qty;
                                else if (qty > 0)
                                    suggestResult.TotalQty -= qty;


                            break;

                        case "BARANG RUSAK":
                            if (decision == "Tolak")

                                if (qty < 0)
                                    suggestResult.TotalQty -= qty;
                                else if (qty > 0)
                                    suggestResult.TotalQty -= qty;


                            break;





                        case "BARANG CACAT, BEDA SERI":
                            if (decision == "Tolak")

                                if (qty < 0)
                                    suggestResult.TotalQty -= qty;
                                else if (qty > 0)
                                    suggestResult.TotalQty -= qty;

                            //else if (qty > 0)  // Jika qty positif dan keputusan bukan "Terima", mengurangi jumlah
                            //    suggestResult.TotalQty -= qty;
                            break;



                        case "BARANG RUSAK, BEDA SERI":
                            if (decision == "Tolak")

                                if (qty < 0)
                                    suggestResult.TotalQty -= qty;
                                else if (qty > 0)
                                    suggestResult.TotalQty -= qty;

                            //else if (qty > 0)  // Jika qty positif dan keputusan bukan "Terima", mengurangi jumlah
                            //    suggestResult.TotalQty -= qty;
                            break;





                        case "BARANG NORMAL":
                            if (decision == "Terima")
                            {
                                if (qty > 0)
                                    suggestResult.TotalQty += qty;
                            }
                            else if (decision == "Tolak")
                            {
                                if (qty < 0)
                                    suggestResult.TotalQty += qty;
                            }

                            break;

                        case "BARANG NORMAL, BEDA SERI":
                            if (decision == "Tolak")

                                if (qty < 0)
                                    suggestResult.TotalQty -= qty;
                                else if (qty > 0)
                                    suggestResult.TotalQty -= qty;


                            break;

                        case "TIDAK ADA":
                            if (decision == "Terima")  // Memproses hanya jika keputusan adalah "Terima"

                                if (qty < 0)
                                    suggestResult.TotalQty += qty;  // Mengurangi jumlah karena qty negatif
                                else if (qty > 0)
                                    suggestResult.TotalQty += qty;  // Menambah jumlah jika qty positif


                            break;

                        default:
                            break;
                    }
                }

                results.Add(suggestResult);
            }

            TempData = results; // Simpan hasilnya untuk ditampilkan
            ShowPopup = true;
            StateHasChanged(); // Pemicu pembaruan UI
        }



        private bool IsAnyItemStatus2()
        {
         
            var groupedDatas = BarangRusak?
                .Where(item => item.TotalQty != 0)
                .GroupBy(item => new
                {
                    item.ShipmentId,
                    item.ItemNo,
                    item.WaveNumber,
                    item.Description,
                    item.Lottable2,
                    item.UOM,
                    item.BaSistem,
                    item.store
                })
                .ToList();

            if (groupedDatas == null || !groupedDatas.Any())
            {
                return false;
            }

          
            foreach (var group in groupedDatas)
            {
                foreach (var detail in group)
                {
                    if (detail.IdStatus != 2 && detail.IdStatus != 16 && detail.IdStatus != 3)
                    {
                        return false; // Tombol enable
                    }
                }
            }

            return true;
        }


        private void ConfirmSelected()
        {
            isRejectApprove = true;
            isModalVisible = true;
            isCommentPopupVisible = false;
            StateHasChanged();
        }


        public async Task SaveEditApproved()
        {
            isLoading = true; // Menandakan bahwa proses sedang berjalan
            string errormessagenya = "";
            bool allProcessesSucceeded = true; // Flag to track overall success

            try
            {
                ConfirmSuggest();

                if (TempData != null)
                {
                    var combinedDocumentList = new List<Document>(); // List untuk menampung dokumen negatif dan positif
                    int nomorUrut = 1; // Inisialisasi nomor urut untuk 3 digit terakhir

                    var negativeQtyDocuments = TempData?
                        .Where(item => item.TotalQty < 0)
                        .Select(item => new SourceLine
                        {
                            LineType = 2,
                            ItemNo = item.ItemNo ?? string.Empty,
                            Quantity = Math.Abs(item.TotalQty),
                            UnitofMeasureCode = item.UOM ?? string.Empty,
                            ItemBonus = false,
                            LotNo = item.Lottable2 ?? string.Empty,
                            ShipmentId = item.ShipmentId ?? string.Empty,
                            username = loginService.activeUser?.userName,
                            
                            BaSistem = item.BaSistem,
                            storenya = item.store ?? string.Empty,
                            Asalnya = loginService.activeUser.location ?? string.Empty,
                            Commentnya = Comment
                        }).ToList();

                    if (negativeQtyDocuments != null && negativeQtyDocuments.Any())
                    {
                        foreach (var item in negativeQtyDocuments)
                        {
                            var correspondingItem = BarangRusak.FirstOrDefault(x => x.ItemNo == item.ItemNo && x.Lottable2 == item.LotNo);
                            string storenya = correspondingItem?.store ?? string.Empty;

                            
                            string noBANyas = "";
                            if (!string.IsNullOrEmpty(item.BaSistem))
                            {
                                noBANyas = item.BaSistem;
                            }
                            else
                            {
                                noBANyas = $"{NomorBANYA}{nomorUrut.ToString("D3")}";
                                nomorUrut++;
                            }
                           

                            combinedDocumentList.Add(new Document
                            {
                                Id = Guid.NewGuid(),
                                DocumentNo = string.Empty,
                                Store = loginService.activeUser?.location ?? string.Empty,
                                SourceId = 8,
                                SourceofSupplied = storenya ?? string.Empty,
                                CategoryCode = item.ItemNo.Substring(0, 2),
                                ExternalDocumentNo = noBANyas,
                                IsXDock = false,
                                SourceofSuppliedType = 0,
                                SourceLines = new List<SourceLine> { item }
                            });
                        }
                    }

                  
                    var positiveQtyDocuments = TempData?
                        .Where(item => item.TotalQty > 0)
                        .Select(item => new SourceLine
                        {
                            LineType = 2,
                            ItemNo = item.ItemNo ?? string.Empty,
                            Quantity = item.TotalQty,
                            UnitofMeasureCode = item.UOM ?? string.Empty,
                            ItemBonus = false,
                            LotNo = item.Lottable2 ?? string.Empty,
                            ShipmentId = item.ShipmentId ?? string.Empty,
                            username = loginService.activeUser?.userName,
                           
                            BaSistem = item.BaSistem,
                            storenya = item.store ?? string.Empty,
                            Asalnya = loginService.activeUser.location ?? string.Empty,
                            Commentnya = Comment


                        }).ToList();

                    if (positiveQtyDocuments != null && positiveQtyDocuments.Any())
                    {
                        foreach (var item in positiveQtyDocuments)
                        {
                            var correspondingItem = BarangRusak.FirstOrDefault(x => x.ItemNo == item.ItemNo && x.Lottable2 == item.LotNo);
                            string storenya = correspondingItem?.store ?? string.Empty;

                           
                            string noBANyas = "";
                            if (!string.IsNullOrEmpty(item.BaSistem))
                            {
                                noBANyas = item.BaSistem;
                            }
                            else
                            {
                                noBANyas = $"{NomorBANYA}{nomorUrut.ToString("D3")}";
                                nomorUrut++;
                            }
                          

                            combinedDocumentList.Add(new Document
                            {
                                Id = Guid.NewGuid(),
                                DocumentNo = string.Empty,
                                Store = storenya ?? string.Empty,
                                SourceId = 8,
                                SourceofSupplied = loginService.activeUser?.location ?? string.Empty,
                                CategoryCode = item.ItemNo.Substring(0, 2),
                                ExternalDocumentNo = noBANyas,
                                IsXDock = false,
                                SourceofSuppliedType = 0,
                                SourceLines = new List<SourceLine> { item }
                            });
                        }
                    }

                    // ---------------------------------------------------------
                    // KIRIM SEMUA DATA (NEGATIF & POSITIF) SEKALIGUS
                    // ---------------------------------------------------------
                    if (combinedDocumentList.Any())
                    {
                        var combinedDocumentResult = await PiditiService.SendDocumentData(token, combinedDocumentList, Initialsss);
                        if (!combinedDocumentResult.isSuccess)
                        {
                            allProcessesSucceeded = false;

                            message = "Error occurred while sending data: " +
                                      (combinedDocumentResult.Data?.Data != null
                                          ? JsonConvert.SerializeObject(combinedDocumentResult.Data.Data).ToString()
                                          : JsonConvert.SerializeObject(combinedDocumentResult.Data?.ErrorResult).ToString());

                            showMessageModal = true;
                            isModalVisible = false;
                        }
                    }


                    // ---------------------------------------------------------
                    // KALAU SEMUA PROSES BERHASIL
                    // ---------------------------------------------------------
                    if (allProcessesSucceeded)
                    {
                        
                        message = "Data berhasil dikirimkan.";

                        showMessageModal = true;
                        isModalVisible = false;
                        await OnInitializedAsync();

                    }
                }
            }
            catch (Exception ex)
            {
                message = $"Exception occurred: {ex.Message}";
                showMessageModal = true;
                ShowPopup = false;
            }
            finally
            {
                isLoading = false; // Menandakan bahwa proses telah selesai
            }
        }






        internal string Base64Decode(string base64EncodedData)
        {
            if (string.IsNullOrEmpty(base64EncodedData))
            {
                Console.WriteLine("Base64 string is null or empty.");
                return string.Empty; // atau handle sesuai kebutuhan
            }

            string cleanBase64String = base64EncodedData.Trim().Replace(" ", "+");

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
        private void GetDataDO(string dataURL)
        {
            try
            {
                string[] tmpVal = dataURL.Split(";");
                DepartureSite = tmpVal[0].ToString();
                Initial = tmpVal[1].ToString();
                NomorBa = tmpVal[2].ToString();
                ToSiteId = tmpVal[3].ToString();

                IdStatusHeader = tmpVal[4].ToString();
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }



        private IEnumerable<ADetailSuggestBarangRusak> FilteredData => BarangRusak?
            .Where(item =>
                item.Initial?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true
                || item.ItemNo?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true
                || item.Description?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true);

        private IEnumerable<ADetailSuggestBarangRusak> PagedFilteredData => FilteredData;





        public async Task ResultSentTR()
        {
            isLoading = true;
            List<string> noBAsToCheck = new List<string>();

            try
            {
                token = sessionStorage.GetItem<string>("token");

                // Inisialisasi model untuk mendapatkan data tracking user
                var updateModelGetHeaderPicklistToko = new GetDetailTRDC
                {
                    NoBA = NomorBANYA,
                    IdDetailTrackingUsers = ""
                };

                var acong = new QueryModel<GetDetailTRDC>
                {
                    Data = updateModelGetHeaderPicklistToko,
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                // Dapatkan data TrackingUser
                var result = await PiditiService.GetDetailTrackingUserDC(acong, token);
                if (result.isSuccess && result.Data != null && result.Data.Any())
                {
                    TrackingUser = result.Data;
                    SentTR = true;

                    // Ambil NoBA yang OriginalTRNo-nya kosong
                    noBAsToCheck = TrackingUser.Where(user => string.IsNullOrEmpty(user.OriginalTRNo))
                                               .Select(user => user.NoBA)
                                               .ToList();

                    if (noBAsToCheck.Any())
                    {
                        await ProcessReportingService(noBAsToCheck);
                    }
                    else
                    {
                        isLoading = false;
                    }
                }
                else
                {
                    isDataNotFoundVisible = true;
                    isLoading = false; // Stop loading jika data tidak ditemukan
                }
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", ex.Message);
                isLoading = false;
            }
        }

        private async Task ProcessReportingService(List<string> noBAsToCheck)
        {
            var requestReportingService = new GetReportingService
            {
                FromSideId = Convert.ToInt32(loginService.activeUser.location),
                ToSideID = TrackingUser.FirstOrDefault()?.sourceofSupplied,
                NoBA = string.Join(",", noBAsToCheck),
                Category = "Category:isNull=True",
                Date = TrackingUser.FirstOrDefault()?.AuditDateTime.ToString("yyyy-MM-dd")
            };

            var acongRequestReportingService = new QueryModel<GetReportingService>
            {
                Data = requestReportingService,
                userEmail = loginService.activeUser.userName,
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var resultRequestReportingService = await PiditiService.RequestReportingServiceTransferRequest(acongRequestReportingService, token);

            if (resultRequestReportingService.isSuccess)
            {
                SentTR = false;
                await Task.Delay(500);
                await OnInitializedAsync();
                SentTR = true;

                await ReloadAndRecheck();
            }
            else
            {
                SentTR = true;
            }
            isLoading = false;
        }

        private async Task ReloadAndRecheck()
        {
            var updateModelGetHeaderPicklistToko = new GetDetailTRDC
            {
                NoBA = NomorBANYA,
                IdDetailTrackingUsers = ""
            };

            var acongdatanya = new QueryModel<GetDetailTRDC>
            {
                Data = updateModelGetHeaderPicklistToko,
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var datanya = await PiditiService.GetDetailTrackingUserDC(acongdatanya, token);
            if (datanya.isSuccess && datanya.Data != null && datanya.Data.Any())
            {
                TrackingUser = datanya.Data;

                var noBAsToCheck = TrackingUser.Where(user => string.IsNullOrEmpty(user.OriginalTRNo))
                                               .Select(user => user.NoBA)
                                               .ToList();

                if (noBAsToCheck.Any())
                {
                    await ProcessReverseReportingService(noBAsToCheck);
                }
                else
                {
                    isLoading = false;
                }
            }
            else
            {
                isLoading = false;
            }
        }

        private async Task ProcessReverseReportingService(List<string> noBAsToCheck)
        {
            var requestReportingServiceDibalik = new GetReportingService
            {
                FromSideId = Convert.ToInt32(TrackingUser.FirstOrDefault()?.sourceofSupplied),
                ToSideID = loginService.activeUser.location,
                NoBA = string.Join(",", noBAsToCheck),
                Category = "Category:isNull=True",
                Date = TrackingUser.FirstOrDefault()?.AuditDateTime.ToString("yyyy-MM-dd")
            };

            var acongRequestReportingServiceDibalik = new QueryModel<GetReportingService>
            {
                Data = requestReportingServiceDibalik,
                userEmail = loginService.activeUser.userName,
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var resultRequestReportingServicedibalik = await PiditiService.RequestReportingServiceTransferRequest(acongRequestReportingServiceDibalik, token);

            if (resultRequestReportingServicedibalik.isSuccess)
            {
                SentTR = false;
                await Task.Delay(500);
                await OnInitializedAsync();
                SentTR = true;
            }
            isLoading = false;
        }



        public async Task RejectItem(string IdDetailTrackingUsernya)
        {
            isLoading = true;
            try
            {
                token = sessionStorage.GetItem<string>("token");

                var updateModel = new RejectItemSuggestBarangRusakDC
                {
                    IdDetailSuggestBarangRusak = IdDetailTrackingUsernya,
                    Initial = Initial

                };

                QueryModel<RejectItemSuggestBarangRusakDC> acong = new QueryModel<RejectItemSuggestBarangRusakDC>();
                acong = new QueryModel<RejectItemSuggestBarangRusakDC>();
                acong.Data = new RejectItemSuggestBarangRusakDC();
                acong.Data = updateModel;
                acong.locationid = Convert.ToInt32(loginService.activeUser.location);
                acong.userEmail = loginService.activeUser.userName.ToString();



                var result = await PiditiService.UpdateRejectItemBarangRusak(token, acong);

                if (result.isSuccess)
                {
                    message = "Data successfully updated.";
                    showMessageModal = true;
                    await OnInitializedAsync();
                }
                else
                {
                    message = "Error occurred: " + result.ErrorMessage;
                    showMessageModal = true;
                }

            }
            catch (Exception ex)
            {
                message = "Exception occurred: " + ex.Message;
                showMessageModal = true;
                ShowPopup = false;
            }

        }

        public async Task OpenPopUp()
        {
            isRejectPopupVisible = true;
        }

        public async Task CancelAllBADC()
        {
            if (string.IsNullOrWhiteSpace(Comment))
            {
                await JSRuntime.InvokeVoidAsync("alert", "HARAP LENGKAPI SEMUA FIELD");
                return;
            }


            try
            {
                token = sessionStorage.GetItem<string>("token");

                var updateModel = new RejectItemSuggestBarangRusakDC
                {
                    IdDetailSuggestBarangRusak = "",
                    Initial = Initial,
                    Tosite = ToSiteId,
                    NoBA = NomorBa,
                    comment = Comment

                };

                QueryModel<RejectItemSuggestBarangRusakDC> acong = new QueryModel<RejectItemSuggestBarangRusakDC>();
                acong = new QueryModel<RejectItemSuggestBarangRusakDC>();
                acong.Data = new RejectItemSuggestBarangRusakDC();
                acong.Data = updateModel;
                acong.locationid = Convert.ToInt32(loginService.activeUser.location);
                acong.userEmail = loginService.activeUser.userName.ToString();



                var result = await PiditiService.UpdateCancelAllBA(token, acong);

                if (result.isSuccess)
                {
                    message = "Data successfully updated.";
                    showMessageModal = true;
                    isRejectPopupVisible = false;
                    await OnInitializedAsync();
                }
                else
                {
                    message = "Error occurred: " + result.ErrorMessage;
                    showMessageModal = true;
                }

            }
            catch (Exception ex)
            {
                message = "Exception occurred: " + ex.Message;
                showMessageModal = true;
                ShowPopup = false;
            }

        }
        public string Comment
        {
            get => _comment;
            set => _comment = value;
        }
        public async Task CommentInputClose()
        {
            isRejectApprove = false;
            isModalVisible = false;
            isCommentPopupVisible = false;
            StateHasChanged();
        }
        private void CommentInsert()
        {
            isCommentPopupVisible = true;
        }

        private bool ShouldDisableButtons()
        {
            // Jika data kosong atau null, tombol tidak usah di-disable
            if (BarangRusak == null || !BarangRusak.Any())
                return false;

            // Jika SEMUA IdStatus == 2 atau 16, maka tombol di-disable (return true)
            // Jika ada satu saja yang bukan 2 / 16, maka return false (tombol enabled)
            return BarangRusak.All(x => x.IdStatus == 2 || x.IdStatus == 16);
        }



    }
}
