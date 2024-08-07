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
        public string DepartureSite { get; set; }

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

        public List<ADetailSuggestBarangRusak> TempData { get; set; }  // Perubahan dari List<dynamic>
        public bool ShowPopup { get; set; }
        List<string> DataItemErr = new List<string>();
        private bool isRejectApprove = false;
        private bool isModalVisible = false;
        private string noBANyas;
        private string sourceofSuppliednya;
        private string storenya;
        public string IdDetailTrackingUsers = "";
        private bool SentTR = false;
   
        public List<GetDetailTrackingUserModel> TrackingUser { get; set; }
        protected override async Task OnInitializedAsync()
        {
            isLoading = true; // Indikator loading dimulai
            try
            {
                token = sessionStorage.GetItem<string>("token");

                NomorBa = Base64Decode(NomorBa);
                ToSiteId = Base64Decode(ToSiteId);

                GetDataDO(Base64Decode(DepartureSite));
                var result = await PiditiService.GetDetailSuggestBarangRusakDC(token, DepartureSite, Initial);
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
                    }).ToList();

                    if (BarangRusak.Any())
                    {
                        NomorBANYA = BarangRusak.First().NomorBA;
                        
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


        private bool AnyItemNotApproved => BarangRusak != null && BarangRusak.Any(item => item.IdStatus != 2);


        private async Task ConfirmSuggest()
        {
            var results = new List<ADetailSuggestBarangRusak>();

            var groupedDatas = BarangRusak
                .GroupBy(item => new { item.ShipmentId, item.ItemNo, item.WaveNumber, item.Description, item.Lottable2, item.UOM })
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

                                if (qty < 0)
                                    suggestResult.TotalQty += qty;
                                else if (qty > 0)
                                    suggestResult.TotalQty += qty;

                            //else if (qty > 0)  // Jika qty positif dan keputusan bukan "Terima", mengurangi jumlah
                            //    suggestResult.TotalQty -= qty;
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


        private void ConfirmSelected()
        {
            isRejectApprove = true;
            isModalVisible = true;

            StateHasChanged();
        }

        //public async Task SaveEditApproved()
        //{
        //    isLoading = true; // Menandakan bahwa proses sedang berjalan

        //    try
        //    {
        //        // Membuat model update dengan data yang diperlukan
        //        var updateModel = new AllApprovedModelcs
        //        {
        //            Initial = Initial
        //        };

        //        var acong = new QueryModel<AllApprovedModelcs>
        //        {
        //            Data = updateModel,
        //            userEmail = loginService.activeUser?.userName?.ToString(),
        //            locationid = Convert.ToInt32(loginService.activeUser?.location)
        //        };

        //        // Memanggil service untuk memperbarui barang rusak
        //        var result = await PiditiService.UpdateApprovedBarangRusakDC(token, acong);

        //        if (result.isSuccess)
        //        {
        //            int runningNumber = 1;
        //            ConfirmSuggest();

        //            // Mengecek dokumen dengan Quantity < 0 terlebih dahulu
        //            var negativeQtyDocuments = TempData?
        //                .Where(item => item.TotalQty < 0)
        //                .Select(item => new SourceLine
        //                {
        //                    LineType = 2,
        //                    ItemNo = item.ItemNo ?? string.Empty,
        //                    Quantity = item.TotalQty < 0 ? (item.TotalQty * -1) : item.TotalQty,
        //                    UnitofMeasureCode = item.UOM ?? string.Empty,
        //                    ItemBonus = false,
        //                    LotNo = item.Lottable2 ?? string.Empty
        //                }).ToList();

        //            if (negativeQtyDocuments != null && negativeQtyDocuments.Any())
        //            {
        //                foreach (var item in negativeQtyDocuments)
        //                {
        //                    var noBANya = new NoBaModel
        //                    {
        //                        IdSite = ToSiteId ?? string.Empty,
        //                        RunningNumber = runningNumber.ToString("")
        //                    };

        //                    QueryModel<NoBaModel> acongNoBA = new QueryModel<NoBaModel>
        //                    {
        //                        Data = noBANya
        //                    };

        //                    var resultNoBA = await PiditiService.GetItemDetailsByNoBANya(acongNoBA, token);
        //                    foreach (var itemBA in resultNoBA.Data)
        //                    {
        //                        noBANyas = itemBA.NoBA.ToString();
        //                    }

        //                    var negativeQtyDocument = new Document
        //                    {
        //                        Id = Guid.NewGuid(),
        //                        DocumentNo = string.Empty,
        //                        Store = ToSiteId ?? string.Empty,
        //                        SourceId = 6,
        //                        SourceofSupplied = loginService.activeUser?.location ?? string.Empty,
        //                        CategoryCode = item.ItemNo.Substring(0, 2),
        //                        ReplenishmentNo = string.Empty,
        //                        ReceiptNo = string.Empty,
        //                        NotaPenjualanNo = string.Empty,
        //                        RfqNo = string.Empty,
        //                        AssortmentNo = string.Empty,
        //                        ExternalDocumentNo = noBANyas,
        //                        IsXDock = false,
        //                        SourceofSuppliedType = 0,
        //                        SourceLines = new List<SourceLine> { item },
        //                        VendorShipmentNo = string.Empty,
        //                        VendorInvoiceNo = string.Empty
        //                    };

        //                    var negativeQtyDocumentList = new List<Document> { negativeQtyDocument };

        //                    // Mengubah JsonIsiData menjadi format string
        //                    var jsonIsiData = JsonConvert.SerializeObject(negativeQtyDocumentList).ToString();

        //                    // Memanggil service untuk mengirim data dokumen dengan Quantity < 0
        //                    var negativeQtyDocumentResult = await PiditiService.SendDocumentData(token, negativeQtyDocumentList);

        //                    if (negativeQtyDocumentResult.isSuccess)
        //                    {
        //                        string API = JsonConvert.SerializeObject(negativeQtyDocumentResult.Data.Data.TR).ToString();

        //                        var header = new AHeaderTrackingSendTRStatusTypeModel
        //                        {
        //                            ToSiteId = ToSiteId,
        //                            Initial = Initial
        //                        };

        //                        List<ADetailTrackingSendTRStatusTypeModelInsert> details = new List<ADetailTrackingSendTRStatusTypeModelInsert>();

        //                        ADetailTrackingSendTRStatusTypeModelInsert detail = new ADetailTrackingSendTRStatusTypeModelInsert
        //                        {
        //                            JsonIsiData = jsonIsiData,
        //                            StatusSend = API
        //                        };

        //                        details.Add(detail);

        //                        var data = new AllHeaderDetailTrackingSendTR
        //                        {
        //                            HeaderTrackingSend = header,
        //                            DetailTrackingSend = details
        //                        };

        //                        await SubmitDataTrackingSendTR(data);

        //                        var headerInsertTrackingUser = new AInsertHeaderTrackingUser
        //                        {
        //                            ToSiteId = ToSiteId,
        //                            Initial = Initial,
        //                            externalDocumentNo = NomorBa,
        //                            store = ToSiteId ?? string.Empty
        //                        };

        //                        var detailsInsertTrackingUser = new List<AInsertDetailTrackingUser>
        //                {
        //                    new AInsertDetailTrackingUser
        //                    {
        //                        ItemNo = item.ItemNo,
        //                        TotalQty = item.Quantity,
        //                        Lottable2 = item.LotNo,
        //                        sourceofSupplied = loginService.activeUser?.location ?? string.Empty,
        //                        store = ToSiteId ?? string.Empty,
        //                        NoBA = noBANyas,
        //                        StatusSend = negativeQtyDocumentResult.isSuccess.ToString()
        //                    }
        //                };

        //                        var dataInsertTrackingUser = new HeaderDetaiTrackingUserInsert
        //                        {
        //                            HeaderTrackingUserInsert = headerInsertTrackingUser,
        //                            DetailTrackingUserInsert = detailsInsertTrackingUser
        //                        };

        //                        await SubmitDataInsertTrackingUser(dataInsertTrackingUser);
        //                    }
        //                    else
        //                    {
        //                        message = "Error occurred while sending negative quantity data: " + negativeQtyDocumentResult.ErrorMessage;
        //                        showMessageModal = true;
        //                    }
        //                    runningNumber++;
        //                }
        //            }

        //            // Mengirim data Quantity > 0
        //            var positiveQtyDocuments = TempData?
        //                .Where(item => item.TotalQty > 0)  // Mengambil data yang TotalQty > 0
        //                .Select(item => new SourceLine
        //                {
        //                    LineType = 2,
        //                    ItemNo = item.ItemNo ?? string.Empty,
        //                    Quantity = item.TotalQty,
        //                    UnitofMeasureCode = item.UOM ?? string.Empty,
        //                    ItemBonus = false,
        //                    LotNo = item.Lottable2 ?? string.Empty
        //                }).ToList();

        //            if (positiveQtyDocuments != null && positiveQtyDocuments.Any())
        //            {
        //                foreach (var item in positiveQtyDocuments)
        //                {
        //                    var noBANya = new NoBaModel
        //                    {
        //                        IdSite = ToSiteId ?? string.Empty,
        //                        RunningNumber = runningNumber.ToString()

        //                    };

        //                    QueryModel<NoBaModel> acongNoBA = new QueryModel<NoBaModel>
        //                    {
        //                        Data = noBANya
        //                    };

        //                    var resultNoBA = await PiditiService.GetItemDetailsByNoBANya(acongNoBA, token);
        //                    foreach (var itemBA in resultNoBA.Data)
        //                    {
        //                        noBANyas = itemBA.NoBA.ToString();
        //                    }

        //                    var positiveQtyDocument = new Document
        //                    {
        //                        Id = Guid.NewGuid(),
        //                        DocumentNo = string.Empty,
        //                        Store = loginService.activeUser?.location ?? string.Empty,
        //                        SourceId = 6,
        //                        SourceofSupplied = ToSiteId ?? string.Empty,
        //                        CategoryCode = item.ItemNo.Substring(0, 2),
        //                        ReplenishmentNo = string.Empty,
        //                        ReceiptNo = string.Empty,
        //                        NotaPenjualanNo = string.Empty,
        //                        RfqNo = string.Empty,
        //                        AssortmentNo = string.Empty,
        //                        ExternalDocumentNo = noBANyas,
        //                        IsXDock = false,
        //                        SourceofSuppliedType = 0,
        //                        SourceLines = new List<SourceLine> { item },
        //                        VendorShipmentNo = string.Empty,
        //                        VendorInvoiceNo = string.Empty
        //                    };

        //                    var positiveQtyDocumentList = new List<Document> { positiveQtyDocument };

        //                    // Mengubah JsonIsiData menjadi format string
        //                    var jsonIsiDataPositif = JsonConvert.SerializeObject(positiveQtyDocumentList).ToString();

        //                    // Memanggil service untuk mengirim data dokumen dengan Quantity > 0
        //                    var positiveQtyDocumentResult = await PiditiService.SendDocumentData(token, positiveQtyDocumentList);

        //                    if (positiveQtyDocumentResult.isSuccess)
        //                    {
        //                        string APIPositif = JsonConvert.SerializeObject(positiveQtyDocumentResult.Data.Data.TR).ToString();
        //                        var header = new AHeaderTrackingSendTRStatusTypeModel
        //                        {
        //                            ToSiteId = ToSiteId,
        //                            Initial = Initial
        //                        };

        //                        List<ADetailTrackingSendTRStatusTypeModelInsert> details = new List<ADetailTrackingSendTRStatusTypeModelInsert>();

        //                        ADetailTrackingSendTRStatusTypeModelInsert detail = new ADetailTrackingSendTRStatusTypeModelInsert
        //                        {
        //                            JsonIsiData = jsonIsiDataPositif,
        //                            StatusSend = APIPositif
        //                        };

        //                        details.Add(detail);

        //                        var data = new AllHeaderDetailTrackingSendTR
        //                        {
        //                            HeaderTrackingSend = header,
        //                            DetailTrackingSend = details
        //                        };

        //                        await SubmitDataTrackingSendTR(data);

        //                        var headerInsertTrackingUser = new AInsertHeaderTrackingUser
        //                        {
        //                            ToSiteId = ToSiteId,
        //                            Initial = Initial,
        //                            externalDocumentNo = NomorBa,
        //                            store = ToSiteId ?? string.Empty
        //                        };

        //                        var detailsInsertTrackingUser = new List<AInsertDetailTrackingUser>
        //                {
        //                    new AInsertDetailTrackingUser
        //                    {
        //                        ItemNo = item.ItemNo,
        //                        TotalQty = item.Quantity,
        //                        Lottable2 = item.LotNo,
        //                        sourceofSupplied = ToSiteId ?? string.Empty,
        //                        store = loginService.activeUser?.location ?? string.Empty,
        //                        NoBA = noBANyas,
        //                        StatusSend = positiveQtyDocumentResult.isSuccess.ToString()
        //                    }
        //                };

        //                        var dataInsertTrackingUser = new HeaderDetaiTrackingUserInsert
        //                        {
        //                            HeaderTrackingUserInsert = headerInsertTrackingUser,
        //                            DetailTrackingUserInsert = detailsInsertTrackingUser
        //                        };

        //                        await SubmitDataInsertTrackingUser(dataInsertTrackingUser);
        //                    }
        //                    else
        //                    {
        //                        message = "Error occurred while sending positive quantity data: " + positiveQtyDocumentResult.ErrorMessage;
        //                        showMessageModal = true;
        //                    }
        //                    runningNumber++;
        //                }
        //            }

        //            // Jika semua pengiriman sukses
        //            isModalVisible = false;
        //            message = "Data successfully updated and sent.";
        //            showMessageModal = true;
        //            ShowPopup = false;
        //            OnInitializedAsync();
        //        }
        //        else
        //        {
        //            message = "Error occurred: " + result.ErrorMessage;
        //            showMessageModal = true;
        //            ShowPopup = false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        message = "Exception occurred: " + ex.Message;
        //        showMessageModal = true;
        //        ShowPopup = false;
        //    }
        //    finally
        //    {
        //        isLoading = false; // Menandakan bahwa proses telah selesai
        //    }
        //}


        ////SEMENTARA

        //pake yang ini

        //public async Task SaveEditApproved()
        //{
        //    isLoading = true; // Menandakan bahwa proses sedang berjalan

        //    try
        //    {
        //        // Membuat model update dengan data yang diperlukan



        //            int runningNumber = 1;
        //            ConfirmSuggest();

        //            // Mengecek dokumen dengan Quantity < 0 terlebih dahulu
        //            var negativeQtyDocuments = TempData?
        //                .Where(item => item.TotalQty < 0)
        //                .Select(item => new SourceLine
        //                {
        //                    LineType = 2,
        //                    ItemNo = item.ItemNo ?? string.Empty,
        //                    Quantity = item.TotalQty < 0 ? (item.TotalQty * -1) : item.TotalQty,
        //                    UnitofMeasureCode = item.UOM ?? string.Empty,
        //                    ItemBonus = false,
        //                    LotNo = item.Lottable2 ?? string.Empty
        //                }).ToList();

        //            if (negativeQtyDocuments != null && negativeQtyDocuments.Any())
        //            {
        //                foreach (var item in negativeQtyDocuments)
        //                {
        //                    var noBANya = new NoBaModel
        //                    {
        //                        IdSite = ToSiteId ?? string.Empty

        //                    };

        //                    QueryModel<NoBaModel> acongNoBA = new QueryModel<NoBaModel>
        //                    {
        //                        Data = noBANya
        //                    };

        //                    var resultNoBA = await PiditiService.GetItemDetailsByNoBANya(acongNoBA, token);
        //                    foreach (var itemBA in resultNoBA.Data)
        //                    {
        //                        noBANyas = itemBA.NoBA.ToString();
        //                    }

        //                    var negativeQtyDocument = new Document
        //                    {
        //                        Id = Guid.NewGuid(),
        //                        DocumentNo = string.Empty,
        //                        Store = ToSiteId ?? string.Empty,
        //                        SourceId = 6,
        //                        SourceofSupplied = loginService.activeUser?.location ?? string.Empty,
        //                        CategoryCode = item.ItemNo.Substring(0, 2),
        //                        ReplenishmentNo = string.Empty,
        //                        ReceiptNo = string.Empty,
        //                        NotaPenjualanNo = string.Empty,
        //                        RfqNo = string.Empty,
        //                        AssortmentNo = string.Empty,
        //                        //ExternalDocumentNo = noBANyas,
        //                        ExternalDocumentNo = noBANyas,
        //                        IsXDock = false,
        //                        SourceofSuppliedType = 0,
        //                        SourceLines = new List<SourceLine> { item },
        //                        VendorShipmentNo = string.Empty,
        //                        VendorInvoiceNo = string.Empty
        //                    };

        //                    var negativeQtyDocumentList = new List<Document> { negativeQtyDocument };

        //                    // Mengubah JsonIsiData menjadi format string
        //                    var jsonIsiData = JsonConvert.SerializeObject(negativeQtyDocumentList).ToString();

        //                    // Memanggil service untuk mengirim data dokumen dengan Quantity < 0
        //                    var negativeQtyDocumentResult = await PiditiService.SendDocumentData(token, negativeQtyDocumentList);

        //                    // Tetap mengirim data ke tracking meskipun gagal
        //                    string API = negativeQtyDocumentResult.isSuccess
        //                        ? JsonConvert.SerializeObject(negativeQtyDocumentResult.Data.Data.TR).ToString()
        //                        : JsonConvert.SerializeObject(negativeQtyDocumentResult.Data.ErrorResult).ToString();

        //                    var header = new AHeaderTrackingSendTRStatusTypeModel
        //                    {
        //                        ToSiteId = ToSiteId,
        //                        Initial = Initial
        //                    };

        //                    List<ADetailTrackingSendTRStatusTypeModelInsert> details = new List<ADetailTrackingSendTRStatusTypeModelInsert>();

        //                    ADetailTrackingSendTRStatusTypeModelInsert detail = new ADetailTrackingSendTRStatusTypeModelInsert
        //                    {
        //                        JsonIsiData = jsonIsiData,
        //                        StatusSend = API
        //                    };

        //                    details.Add(detail);

        //                    var data = new AllHeaderDetailTrackingSendTR
        //                    {
        //                        HeaderTrackingSend = header,
        //                        DetailTrackingSend = details
        //                    };

        //                    await SubmitDataTrackingSendTR(data);

        //                    var headerInsertTrackingUser = new AInsertHeaderTrackingUser
        //                    {
        //                        ToSiteId = ToSiteId,
        //                        Initial = Initial,
        //                        externalDocumentNo = NomorBa,
        //                        store = ToSiteId ?? string.Empty
        //                    };

        //                    var detailsInsertTrackingUser = new List<AInsertDetailTrackingUser>
        //            {
        //                new AInsertDetailTrackingUser
        //                {
        //                    ItemNo = item.ItemNo,
        //                    TotalQty = item.Quantity,
        //                    Lottable2 = item.LotNo,
        //                    sourceofSupplied = loginService.activeUser?.location ?? string.Empty,
        //                    store = ToSiteId ?? string.Empty,
        //                    NoBA = noBANyas,
        //                    StatusSend = negativeQtyDocumentResult.isSuccess.ToString()
        //                }
        //            };

        //                    var dataInsertTrackingUser = new HeaderDetaiTrackingUserInsert
        //                    {
        //                        HeaderTrackingUserInsert = headerInsertTrackingUser,
        //                        DetailTrackingUserInsert = detailsInsertTrackingUser
        //                    };

        //                    await SubmitDataInsertTrackingUser(dataInsertTrackingUser);

        //                    if (!negativeQtyDocumentResult.isSuccess)
        //                    {
        //                        message = "Data Gagal Dikirim: " + negativeQtyDocumentResult.Data.ErrorResult.ErrorMessage;
        //                        showMessageModal = true;
        //                        isModalVisible = false;
        //                }

        //                    runningNumber++;
        //                }
        //            }

        //            // Mengirim data Quantity > 0
        //            var positiveQtyDocuments = TempData?
        //                .Where(item => item.TotalQty > 0)
        //                .Select(item => new SourceLine
        //                {
        //                    LineType = 2,
        //                    ItemNo = item.ItemNo ?? string.Empty,
        //                    Quantity = item.TotalQty,
        //                    UnitofMeasureCode = item.UOM ?? string.Empty,
        //                    ItemBonus = false,
        //                    LotNo = item.Lottable2 ?? string.Empty
        //                }).ToList();

        //            if (positiveQtyDocuments != null && positiveQtyDocuments.Any())
        //            {
        //                foreach (var item in positiveQtyDocuments)
        //                {
        //                    var noBANya = new NoBaModel
        //                    {
        //                        IdSite = ToSiteId ?? string.Empty

        //                    };

        //                    QueryModel<NoBaModel> acongNoBA = new QueryModel<NoBaModel>
        //                    {
        //                        Data = noBANya
        //                    };

        //                    var resultNoBA = await PiditiService.GetItemDetailsByNoBANya(acongNoBA, token);
        //                    foreach (var itemBA in resultNoBA.Data)
        //                    {
        //                        noBANyas = itemBA.NoBA.ToString();
        //                    }

        //                    var positiveQtyDocument = new Document
        //                    {
        //                        Id = Guid.NewGuid(),
        //                        DocumentNo = string.Empty,
        //                        Store = loginService.activeUser?.location ?? string.Empty,
        //                        SourceId = 6,
        //                        SourceofSupplied = ToSiteId ?? string.Empty,
        //                        CategoryCode = item.ItemNo.Substring(0, 2),
        //                        ReplenishmentNo = string.Empty,
        //                        ReceiptNo = string.Empty,
        //                        NotaPenjualanNo = string.Empty,
        //                        RfqNo = string.Empty,
        //                        AssortmentNo = string.Empty,
        //                        ExternalDocumentNo = noBANyas,
        //                        IsXDock = false,
        //                        SourceofSuppliedType = 0,
        //                        SourceLines = new List<SourceLine> { item },
        //                        VendorShipmentNo = string.Empty,
        //                        VendorInvoiceNo = string.Empty
        //                    };

        //                    var positiveQtyDocumentList = new List<Document> { positiveQtyDocument };

        //                    // Mengubah JsonIsiData menjadi format string
        //                    var jsonIsiDataPositif = JsonConvert.SerializeObject(positiveQtyDocumentList).ToString();

        //                    // Memanggil service untuk mengirim data dokumen dengan Quantity > 0
        //                    var positiveQtyDocumentResult = await PiditiService.SendDocumentData(token, positiveQtyDocumentList);

        //                    // Tetap mengirim data ke tracking meskipun gagal
        //                    string APIPositif = positiveQtyDocumentResult.isSuccess
        //                        ? JsonConvert.SerializeObject(positiveQtyDocumentResult.Data.Data.TR).ToString()
        //                        : JsonConvert.SerializeObject(positiveQtyDocumentResult.Data.ErrorResult).ToString();

        //                    var header = new AHeaderTrackingSendTRStatusTypeModel
        //                    {
        //                        ToSiteId = ToSiteId,
        //                        Initial = Initial
        //                    };

        //                    List<ADetailTrackingSendTRStatusTypeModelInsert> details = new List<ADetailTrackingSendTRStatusTypeModelInsert>();

        //                    ADetailTrackingSendTRStatusTypeModelInsert detail = new ADetailTrackingSendTRStatusTypeModelInsert
        //                    {
        //                        JsonIsiData = jsonIsiDataPositif,
        //                        StatusSend = APIPositif
        //                    };

        //                    details.Add(detail);

        //                    var data = new AllHeaderDetailTrackingSendTR
        //                    {
        //                        HeaderTrackingSend = header,
        //                        DetailTrackingSend = details
        //                    };

        //                    await SubmitDataTrackingSendTR(data);

        //                    var headerInsertTrackingUser = new AInsertHeaderTrackingUser
        //                    {
        //                        ToSiteId = ToSiteId,
        //                        Initial = Initial,
        //                        externalDocumentNo = NomorBa,
        //                        store = ToSiteId ?? string.Empty
        //                    };

        //                    var detailsInsertTrackingUser = new List<AInsertDetailTrackingUser>
        //            {
        //                new AInsertDetailTrackingUser
        //                {
        //                    ItemNo = item.ItemNo,
        //                    TotalQty = item.Quantity,
        //                    Lottable2 = item.LotNo,
        //                    sourceofSupplied = ToSiteId ?? string.Empty,
        //                    store = loginService.activeUser?.location ?? string.Empty,
        //                    NoBA = noBANyas,
        //                    StatusSend = positiveQtyDocumentResult.isSuccess.ToString()
        //                }
        //            };

        //                    var dataInsertTrackingUser = new HeaderDetaiTrackingUserInsert
        //                    {
        //                        HeaderTrackingUserInsert = headerInsertTrackingUser,
        //                        DetailTrackingUserInsert = detailsInsertTrackingUser
        //                    };

        //                    await SubmitDataInsertTrackingUser(dataInsertTrackingUser);

        //                    if (!positiveQtyDocumentResult.isSuccess)
        //                    {
        //                        message = "Data Gagal Dikirim: " + positiveQtyDocumentResult.Data.ErrorResult.ErrorMessage;
        //                        showMessageModal = true;
        //                        isModalVisible = false;
        //                }

        //                    runningNumber++;
        //                }


        //            // Jika semua pengiriman sukses

        //            var updateModel = new AllApprovedModelcs
        //            {
        //                Initial = Initial
        //            };

        //            var acong = new QueryModel<AllApprovedModelcs>
        //            {
        //                Data = updateModel,
        //                userEmail = loginService.activeUser?.userName?.ToString(),
        //                locationid = Convert.ToInt32(loginService.activeUser?.location)
        //            };

        //            // Memanggil service untuk memperbarui barang rusak
        //            var result = await PiditiService.UpdateApprovedBarangRusakDC(token, acong);
        //            if (result.isSuccess)
        //            {
        //                isModalVisible = false;
        //                message = "Data successfully updated and sent.";
        //                showMessageModal = true;
        //                ShowPopup = false;
        //                OnInitializedAsync();
        //            }
        //            else
        //            {
        //                message = "Error occurred: " + result.ErrorMessage;
        //                showMessageModal = true;
        //                ShowPopup = false;
        //            }
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        message = "Exception occurred: " + ex.Message;
        //        showMessageModal = true;
        //        ShowPopup = false;
        //    }
        //    finally
        //    {
        //        isLoading = false; // Menandakan bahwa proses telah selesai
        //    }
        //}



        public async Task SaveEditApproved()
        {
            isLoading = true; // Menandakan bahwa proses sedang berjalan

            try
            {
                int runningNumber = 1;
                ConfirmSuggest();

                // Mengecek dokumen dengan Quantity < 0 terlebih dahulu
                var negativeQtyDocuments = TempData?
                    .Where(item => item.TotalQty < 0)
                    .Select(item => new SourceLine
                    {
                        LineType = 2,
                        ItemNo = item.ItemNo ?? string.Empty,
                        Quantity = item.TotalQty < 0 ? (item.TotalQty * -1) : item.TotalQty,
                        UnitofMeasureCode = item.UOM ?? string.Empty,
                        ItemBonus = false,
                        LotNo = item.Lottable2 ?? string.Empty
                    }).ToList();

                if (negativeQtyDocuments != null && negativeQtyDocuments.Any())
                {
                    foreach (var item in negativeQtyDocuments)
                    {
                        var noBANya = new NoBaModel
                        {
                            IdSite = ToSiteId ?? string.Empty
                        };

                        QueryModel<NoBaModel> acongNoBA = new QueryModel<NoBaModel>
                        {
                            Data = noBANya
                        };

                        var resultNoBA = await PiditiService.GetItemDetailsByNoBANya(acongNoBA, token);
                        foreach (var itemBA in resultNoBA.Data)
                        {
                            noBANyas = itemBA.NoBA.ToString();
                        }

                        var negativeQtyDocument = new Document
                        {
                            Id = Guid.NewGuid(),
                            DocumentNo = string.Empty,
                            Store = ToSiteId ?? string.Empty,
                            SourceId = 6,
                            SourceofSupplied = loginService.activeUser?.location ?? string.Empty,
                            CategoryCode = item.ItemNo.Substring(0, 2),
                            ReplenishmentNo = string.Empty,
                            ReceiptNo = string.Empty,
                            NotaPenjualanNo = string.Empty,
                            RfqNo = string.Empty,
                            AssortmentNo = string.Empty,
                            ExternalDocumentNo = noBANyas,
                            IsXDock = false,
                            SourceofSuppliedType = 0,
                            SourceLines = new List<SourceLine> { item },
                            VendorShipmentNo = string.Empty,
                            VendorInvoiceNo = string.Empty
                        };

                        var negativeQtyDocumentList = new List<Document> { negativeQtyDocument };

                        // Mengubah JsonIsiData menjadi format string
                        var jsonIsiData = JsonConvert.SerializeObject(negativeQtyDocumentList).ToString();

                        // Memanggil service untuk mengirim data dokumen dengan Quantity < 0
                        var negativeQtyDocumentResult = await PiditiService.SendDocumentData(token, negativeQtyDocumentList);

                        // Tetap mengirim data ke tracking meskipun gagal
                        string API = negativeQtyDocumentResult.isSuccess
                            ? JsonConvert.SerializeObject(negativeQtyDocumentResult.Data.Data.TR).ToString()
                            : JsonConvert.SerializeObject(negativeQtyDocumentResult.Data.ErrorResult).ToString();

                        var header = new AHeaderTrackingSendTRStatusTypeModel
                        {
                            ToSiteId = ToSiteId,
                            Initial = Initial
                        };

                        List<ADetailTrackingSendTRStatusTypeModelInsert> details = new List<ADetailTrackingSendTRStatusTypeModelInsert>();

                        ADetailTrackingSendTRStatusTypeModelInsert detail = new ADetailTrackingSendTRStatusTypeModelInsert
                        {
                            JsonIsiData = jsonIsiData,
                            StatusSend = API
                        };

                        details.Add(detail);

                        var data = new AllHeaderDetailTrackingSendTR
                        {
                            HeaderTrackingSend = header,
                            DetailTrackingSend = details
                        };

                        await SubmitDataTrackingSendTR(data);

                        var headerInsertTrackingUser = new AInsertHeaderTrackingUser
                        {
                            ToSiteId = ToSiteId,
                            DepartureSite = loginService.activeUser?.location ?? string.Empty,
                            Initial = Initial,
                            externalDocumentNo = NomorBa,
                            store = ToSiteId ?? string.Empty
                        };

                        var detailsInsertTrackingUser = new List<AInsertDetailTrackingUser>
                {
                    new AInsertDetailTrackingUser
                    {
                        ItemNo = item.ItemNo,
                        TotalQty = item.Quantity,
                        Lottable2 = item.LotNo,
                        sourceofSupplied = loginService.activeUser?.location ?? string.Empty,
                        store = ToSiteId ?? string.Empty,
                        uom = item.UnitofMeasureCode,
                        NoBA = noBANyas,
                        StatusSend = negativeQtyDocumentResult.isSuccess.ToString()
                    }
                };

                        var dataInsertTrackingUser = new HeaderDetaiTrackingUserInsert
                        {
                            HeaderTrackingUserInsert = headerInsertTrackingUser,
                            DetailTrackingUserInsert = detailsInsertTrackingUser
                        };

                        await SubmitDataInsertTrackingUser(dataInsertTrackingUser);

                        if (!negativeQtyDocumentResult.isSuccess)
                        {
                            message = "Error occurred while sending negative quantity data: " + negativeQtyDocumentResult.Data.ErrorResult.ErrorMessage;
                            showMessageModal = true;
                            isModalVisible = false;
                            ShowPopup = false;
                        }

                        runningNumber++;
                    }
                }

                // Mengirim data Quantity > 0
                var positiveQtyDocuments = TempData?
                    .Where(item => item.TotalQty > 0)
                    .Select(item => new SourceLine
                    {
                        LineType = 2,
                        ItemNo = item.ItemNo ?? string.Empty,
                        Quantity = item.TotalQty,
                        UnitofMeasureCode = item.UOM ?? string.Empty,
                        ItemBonus = false,
                        LotNo = item.Lottable2 ?? string.Empty
                    }).ToList();

                if (positiveQtyDocuments != null && positiveQtyDocuments.Any())
                {
                    foreach (var item in positiveQtyDocuments)
                    {
                        var noBANya = new NoBaModel
                        {
                            IdSite = ToSiteId ?? string.Empty
                        };

                        QueryModel<NoBaModel> acongNoBA = new QueryModel<NoBaModel>
                        {
                            Data = noBANya
                        };

                        var resultNoBA = await PiditiService.GetItemDetailsByNoBANya(acongNoBA, token);
                        foreach (var itemBA in resultNoBA.Data)
                        {
                            noBANyas = itemBA.NoBA.ToString();
                        }

                        var positiveQtyDocument = new Document
                        {
                            Id = Guid.NewGuid(),
                            DocumentNo = string.Empty,
                            Store = loginService.activeUser?.location ?? string.Empty,
                            SourceId = 6,
                            SourceofSupplied = ToSiteId ?? string.Empty,
                            CategoryCode = item.ItemNo.Substring(0, 2),
                            ReplenishmentNo = string.Empty,
                            ReceiptNo = string.Empty,
                            NotaPenjualanNo = string.Empty,
                            RfqNo = string.Empty,
                            AssortmentNo = string.Empty,
                            ExternalDocumentNo = noBANyas,
                            IsXDock = false,
                            SourceofSuppliedType = 0,
                            SourceLines = new List<SourceLine> { item },
                            VendorShipmentNo = string.Empty,
                            VendorInvoiceNo = string.Empty
                        };

                        var positiveQtyDocumentList = new List<Document> { positiveQtyDocument };

                        // Mengubah JsonIsiData menjadi format string
                        var jsonIsiDataPositif = JsonConvert.SerializeObject(positiveQtyDocumentList).ToString();

                        // Memanggil service untuk mengirim data dokumen dengan Quantity > 0
                        var positiveQtyDocumentResult = await PiditiService.SendDocumentData(token, positiveQtyDocumentList);

                        // Tetap mengirim data ke tracking meskipun gagal
                        string APIPositif = positiveQtyDocumentResult.isSuccess
                            ? JsonConvert.SerializeObject(positiveQtyDocumentResult.Data.Data.TR).ToString()
                            : JsonConvert.SerializeObject(positiveQtyDocumentResult.Data.ErrorResult).ToString();

                        var header = new AHeaderTrackingSendTRStatusTypeModel
                        {
                            ToSiteId = ToSiteId,
                            Initial = Initial
                        };

                        List<ADetailTrackingSendTRStatusTypeModelInsert> details = new List<ADetailTrackingSendTRStatusTypeModelInsert>();

                        ADetailTrackingSendTRStatusTypeModelInsert detail = new ADetailTrackingSendTRStatusTypeModelInsert
                        {
                            JsonIsiData = jsonIsiDataPositif,
                            StatusSend = APIPositif
                        };

                        details.Add(detail);

                        var data = new AllHeaderDetailTrackingSendTR
                        {
                            HeaderTrackingSend = header,
                            DetailTrackingSend = details
                        };

                        await SubmitDataTrackingSendTR(data);

                        var headerInsertTrackingUser = new AInsertHeaderTrackingUser
                        {
                            ToSiteId = ToSiteId,
                            DepartureSite = loginService.activeUser?.location ?? string.Empty,
                            Initial = Initial,
                            externalDocumentNo = NomorBa,
                            store = ToSiteId ?? string.Empty
                        };

                        var detailsInsertTrackingUser = new List<AInsertDetailTrackingUser>
                {
                    new AInsertDetailTrackingUser
                    {
                        ItemNo = item.ItemNo,
                        TotalQty = item.Quantity,
                        Lottable2 = item.LotNo,
                        sourceofSupplied = ToSiteId ?? string.Empty,
                        store = loginService.activeUser?.location ?? string.Empty,
                        uom = item.UnitofMeasureCode,
                        NoBA = noBANyas,
                        StatusSend = positiveQtyDocumentResult.isSuccess.ToString()
                    }
                };

                        var dataInsertTrackingUser = new HeaderDetaiTrackingUserInsert
                        {
                            HeaderTrackingUserInsert = headerInsertTrackingUser,
                            DetailTrackingUserInsert = detailsInsertTrackingUser
                        };

                        await SubmitDataInsertTrackingUser(dataInsertTrackingUser);

                        if (!positiveQtyDocumentResult.isSuccess)
                        {
                            message = "Error occurred while sending positive quantity data: " + positiveQtyDocumentResult.Data.ErrorResult.ErrorMessage;
                            showMessageModal = true;
                            isModalVisible = false;
                            ShowPopup = false;
                        }

                        runningNumber++;
                    }
                }

                // Menjalankan proses update barang rusak setelah proses di atas selesai
                var updateModel = new AllApprovedModelcs
                {
                    Initial = Initial
                };

                var acong = new QueryModel<AllApprovedModelcs>
                {
                    Data = updateModel,
                    userEmail = loginService.activeUser?.userName?.ToString(),
                    locationid = Convert.ToInt32(loginService.activeUser?.location)
                };

                // Memanggil service untuk memperbarui barang rusak
                var result = await PiditiService.UpdateApprovedBarangRusakDC(token, acong);

                if (result.isSuccess)
                {
                    // Jika semua pengiriman sukses
                    isModalVisible = false;
                    message = "Data successfully updated and sent.";
                    showMessageModal = true;
                    ShowPopup = false;
                    OnInitializedAsync();
                }
                else
                {
                    message = "Error occurred: " + result.ErrorMessage;
                    showMessageModal = true;
                    isModalVisible = false;
                    ShowPopup = false;
                }
            }
            catch (Exception ex)
            {
                message = "Exception occurred: " + ex.Message;
                showMessageModal = true;
                isModalVisible = false;
                ShowPopup = false;
            }
            finally
            {
                isLoading = false; // Menandakan bahwa proses telah selesai
            }
        }


        //janganyangini 

        //public async Task SaveEditApproved()
        //{
        //    isLoading = true; // Menandakan bahwa proses sedang berjalan

        //    try
        //    {
        //        // Membuat model update dengan data yang diperlukan
        //        var updateModel = new AllApprovedModelcs
        //        {
        //            Initial = Initial
        //        };

        //        var acong = new QueryModel<AllApprovedModelcs>
        //        {
        //            Data = updateModel,
        //            userEmail = loginService.activeUser?.userName?.ToString(),
        //            locationid = Convert.ToInt32(loginService.activeUser?.location)
        //        };

        //        // Memanggil service untuk memperbarui barang rusak
        //        var result = await PiditiService.UpdateApprovedBarangRusakDC(token, acong);

        //        if (result.isSuccess)
        //        {
        //            int runningNumber = 1;
        //            ConfirmSuggest();

        //            // Mengecek dokumen dengan Quantity < 0 terlebih dahulu
        //            var negativeQtyDocuments = TempData?
        //                .Where(item => item.TotalQty < 0)
        //                .Select(item => new SourceLine
        //                {
        //                    LineType = 2,
        //                    ItemNo = item.ItemNo ?? string.Empty,
        //                    Quantity = item.TotalQty < 0 ? (item.TotalQty * -1) : item.TotalQty,
        //                    UnitofMeasureCode = item.UOM ?? string.Empty,
        //                    ItemBonus = false,
        //                    LotNo = item.Lottable2 ?? string.Empty
        //                }).ToList();

        //            if (negativeQtyDocuments != null && negativeQtyDocuments.Any())
        //            {
        //                foreach (var item in negativeQtyDocuments)
        //                {
        //                    var noBANya = new NoBaModel
        //                    {
        //                        IdSite = ToSiteId ?? string.Empty,
        //                        RunningNumber = runningNumber.ToString()
        //                    };

        //                    QueryModel<NoBaModel> acongNoBA = new QueryModel<NoBaModel>
        //                    {
        //                        Data = noBANya
        //                    };

        //                    var resultNoBA = await PiditiService.GetItemDetailsByNoBANya(acongNoBA, token);
        //                    foreach (var itemBA in resultNoBA.Data)
        //                    {
        //                        noBANyas = itemBA.NoBA.ToString();
        //                    }

        //                    var negativeQtyDocument = new Document
        //                    {
        //                        Id = Guid.NewGuid(),
        //                        DocumentNo = string.Empty,
        //                        Store = ToSiteId ?? string.Empty,
        //                        SourceId = 6,
        //                        SourceofSupplied = loginService.activeUser?.location ?? string.Empty,
        //                        CategoryCode = item.ItemNo.Substring(0, 2),
        //                        ReplenishmentNo = string.Empty,
        //                        ReceiptNo = string.Empty,
        //                        NotaPenjualanNo = string.Empty,
        //                        RfqNo = string.Empty,
        //                        AssortmentNo = string.Empty,
        //                        ExternalDocumentNo = noBANyas,
        //                        IsXDock = false,
        //                        SourceofSuppliedType = 0,
        //                        SourceLines = new List<SourceLine> { item },
        //                        VendorShipmentNo = string.Empty,
        //                        VendorInvoiceNo = string.Empty
        //                    };

        //                    var negativeQtyDocumentList = new List<Document> { negativeQtyDocument };

        //                    // Mengubah JsonIsiData menjadi format string
        //                    var jsonIsiData = JsonConvert.SerializeObject(negativeQtyDocumentList).ToString();

        //                    // Memanggil service untuk mengirim data dokumen dengan Quantity < 0
        //                    var negativeQtyDocumentResult = await PiditiService.SendDocumentData(token, negativeQtyDocumentList);

        //                    if (negativeQtyDocumentResult.isSuccess)
        //                    {
        //                        string API = JsonConvert.SerializeObject(negativeQtyDocumentResult.Data.Data.TR).ToString();

        //                        var header = new AHeaderTrackingSendTRStatusTypeModel
        //                        {
        //                            ToSiteId = ToSiteId,
        //                            Initial = Initial
        //                        };

        //                        List<ADetailTrackingSendTRStatusTypeModelInsert> details = new List<ADetailTrackingSendTRStatusTypeModelInsert>();

        //                        ADetailTrackingSendTRStatusTypeModelInsert detail = new ADetailTrackingSendTRStatusTypeModelInsert
        //                        {
        //                            JsonIsiData = jsonIsiData,
        //                            StatusSend = API
        //                        };

        //                        details.Add(detail);

        //                        var data = new AllHeaderDetailTrackingSendTR
        //                        {
        //                            HeaderTrackingSend = header,
        //                            DetailTrackingSend = details
        //                        };

        //                        await SubmitDataTrackingSendTR(data);

        //                        var headerInsertTrackingUser = new AInsertHeaderTrackingUser
        //                        {
        //                            ToSiteId = ToSiteId,
        //                            Initial = Initial,
        //                            externalDocumentNo = NomorBa,
        //                            store = ToSiteId ?? string.Empty
        //                        };

        //                        var detailsInsertTrackingUser = new List<AInsertDetailTrackingUser>
        //                {
        //                    new AInsertDetailTrackingUser
        //                    {
        //                        ItemNo = item.ItemNo,
        //                        TotalQty = item.Quantity,
        //                        Lottable2 = item.LotNo,
        //                        sourceofSupplied = loginService.activeUser?.location ?? string.Empty,
        //                        store = ToSiteId ?? string.Empty,
        //                        NoBA = noBANyas,
        //                        StatusSend = negativeQtyDocumentResult.isSuccess.ToString()
        //                    }
        //                };

        //                        var dataInsertTrackingUser = new HeaderDetaiTrackingUserInsert
        //                        {
        //                            HeaderTrackingUserInsert = headerInsertTrackingUser,
        //                            DetailTrackingUserInsert = detailsInsertTrackingUser
        //                        };

        //                        await SubmitDataInsertTrackingUser(dataInsertTrackingUser);

        //                        runningNumber++;
        //                    }
        //                    else
        //                    {
        //                        message = "Error occurred while sending negative quantity data: " + negativeQtyDocumentResult.ErrorMessage;
        //                        showMessageModal = true;
        //                    }
        //                }
        //            }

        //            // Mengirim data Quantity > 0
        //            var positiveQtyDocuments = TempData?
        //                .Where(item => item.TotalQty > 0)
        //                .Select(item => new SourceLine
        //                {
        //                    LineType = 2,
        //                    ItemNo = item.ItemNo ?? string.Empty,
        //                    Quantity = item.TotalQty,
        //                    UnitofMeasureCode = item.UOM ?? string.Empty,
        //                    ItemBonus = false,
        //                    LotNo = item.Lottable2 ?? string.Empty
        //                }).ToList();

        //            if (positiveQtyDocuments != null && positiveQtyDocuments.Any())
        //            {
        //                foreach (var item in positiveQtyDocuments)
        //                {
        //                    var noBANya = new NoBaModel
        //                    {
        //                        IdSite = ToSiteId ?? string.Empty,
        //                        RunningNumber = runningNumber.ToString()
        //                    };

        //                    QueryModel<NoBaModel> acongNoBA = new QueryModel<NoBaModel>
        //                    {
        //                        Data = noBANya
        //                    };

        //                    var resultNoBA = await PiditiService.GetItemDetailsByNoBANya(acongNoBA, token);
        //                    foreach (var itemBA in resultNoBA.Data)
        //                    {
        //                        noBANyas = itemBA.NoBA.ToString();
        //                    }

        //                    var positiveQtyDocument = new Document
        //                    {
        //                        Id = Guid.NewGuid(),
        //                        DocumentNo = string.Empty,
        //                        Store = loginService.activeUser?.location ?? string.Empty,
        //                        SourceId = 6,
        //                        SourceofSupplied = ToSiteId ?? string.Empty,
        //                        CategoryCode = item.ItemNo.Substring(0, 2),
        //                        ReplenishmentNo = string.Empty,
        //                        ReceiptNo = string.Empty,
        //                        NotaPenjualanNo = string.Empty,
        //                        RfqNo = string.Empty,
        //                        AssortmentNo = string.Empty,
        //                        ExternalDocumentNo = noBANyas,
        //                        IsXDock = false,
        //                        SourceofSuppliedType = 0,
        //                        SourceLines = new List<SourceLine> { item },
        //                        VendorShipmentNo = string.Empty,
        //                        VendorInvoiceNo = string.Empty
        //                    };

        //                    var positiveQtyDocumentList = new List<Document> { positiveQtyDocument };

        //                    // Mengubah JsonIsiData menjadi format string
        //                    var jsonIsiDataPositif = JsonConvert.SerializeObject(positiveQtyDocumentList).ToString();

        //                    // Memanggil service untuk mengirim data dokumen dengan Quantity > 0
        //                    var positiveQtyDocumentResult = await PiditiService.SendDocumentData(token, positiveQtyDocumentList);

        //                    if (positiveQtyDocumentResult.isSuccess)
        //                    {
        //                        string APIPositif = JsonConvert.SerializeObject(positiveQtyDocumentResult.Data.Data.TR).ToString();
        //                        var header = new AHeaderTrackingSendTRStatusTypeModel
        //                        {
        //                            ToSiteId = ToSiteId,
        //                            Initial = Initial
        //                        };

        //                        List<ADetailTrackingSendTRStatusTypeModelInsert> details = new List<ADetailTrackingSendTRStatusTypeModelInsert>();

        //                        ADetailTrackingSendTRStatusTypeModelInsert detail = new ADetailTrackingSendTRStatusTypeModelInsert
        //                        {
        //                            JsonIsiData = jsonIsiDataPositif,
        //                            StatusSend = APIPositif
        //                        };

        //                        details.Add(detail);

        //                        var data = new AllHeaderDetailTrackingSendTR
        //                        {
        //                            HeaderTrackingSend = header,
        //                            DetailTrackingSend = details
        //                        };

        //                        await SubmitDataTrackingSendTR(data);

        //                        var headerInsertTrackingUser = new AInsertHeaderTrackingUser
        //                        {
        //                            ToSiteId = ToSiteId,
        //                            Initial = Initial,
        //                            externalDocumentNo = NomorBa,
        //                            store = ToSiteId ?? string.Empty
        //                        };

        //                        var detailsInsertTrackingUser = new List<AInsertDetailTrackingUser>
        //                {
        //                    new AInsertDetailTrackingUser
        //                    {
        //                        ItemNo = item.ItemNo,
        //                        TotalQty = item.Quantity,
        //                        Lottable2 = item.LotNo,
        //                        sourceofSupplied = ToSiteId ?? string.Empty,
        //                        store = loginService.activeUser?.location ?? string.Empty,
        //                        NoBA = noBANyas,
        //                        StatusSend = positiveQtyDocumentResult.isSuccess.ToString()
        //                    }
        //                };

        //                        var dataInsertTrackingUser = new HeaderDetaiTrackingUserInsert
        //                        {
        //                            HeaderTrackingUserInsert = headerInsertTrackingUser,
        //                            DetailTrackingUserInsert = detailsInsertTrackingUser
        //                        };

        //                        await SubmitDataInsertTrackingUser(dataInsertTrackingUser);

        //                        runningNumber++;
        //                    }
        //                    else
        //                    {
        //                        message = "Error occurred while sending positive quantity data: " + positiveQtyDocumentResult.ErrorMessage;
        //                        showMessageModal = true;
        //                    }
        //                }
        //            }

        //            // Jika semua pengiriman sukses
        //            isModalVisible = false;
        //            message = "Data successfully updated and sent.";
        //            showMessageModal = true;
        //            ShowPopup = false;
        //            OnInitializedAsync();
        //        }
        //        else
        //        {
        //            message = "Error occurred: " + result.ErrorMessage;
        //            showMessageModal = true;
        //            ShowPopup = false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        message = "Exception occurred: " + ex.Message;
        //        showMessageModal = true;
        //        ShowPopup = false;
        //    }
        //    finally
        //    {
        //        isLoading = false; // Menandakan bahwa proses telah selesai
        //    }
        //}



        public async Task SaveSendAgain(string IdDetailTrackingUsernya)
        {
            isLoading = true;
            SentTR = false;
            try
            {
                token = sessionStorage.GetItem<string>("token");
                var updateModelGetHeaderPicklistToko = new GetDetailTRDC
                {

                    NoBA = NomorBANYA,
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


                var sentulangDocuments = TrackingUser?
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

                if (sentulangDocuments != null && sentulangDocuments.Any())
                {
                    foreach (var item in sentulangDocuments)
                    {
                        // Mengambil nilai NoBA dari TempData
                        var correspondingItem = TrackingUser.FirstOrDefault(x => x.itemNo == item.ItemNo && x.lotNo == item.LotNo);
                        string noBAValue = correspondingItem?.NoBA ?? string.Empty;
                        string sourceofSuppliednya = correspondingItem?.sourceofSupplied ?? string.Empty;
                        string storenya = correspondingItem?.store ?? string.Empty;

                        var sentulangDocument = new Document
                        {
                            Id = Guid.NewGuid(),
                            DocumentNo = string.Empty,
                            Store = storenya,
                            SourceId = 6,
                            SourceofSupplied = sourceofSuppliednya,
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

                        var sentulangDocumentList = new List<Document> { sentulangDocument };

                        // Mengubah JsonIsiData menjadi format string
                        var jsonIsiData = JsonConvert.SerializeObject(sentulangDocumentList).ToString();

                        var sentulangDocumentResult = await PiditiService.SendDocumentData(token, sentulangDocumentList);


                        string API = sentulangDocumentResult.isSuccess
                           ? JsonConvert.SerializeObject(sentulangDocumentResult.Data.Data.TR).ToString()
                           : JsonConvert.SerializeObject(sentulangDocumentResult.Data.ErrorResult).ToString();

                        var header = new AHeaderTrackingSendTRStatusTypeModel
                        {
                            ToSiteId = ToSiteId,
                            Initial = Initial
                        };

                        List<ADetailTrackingSendTRStatusTypeModelInsert> details = new List<ADetailTrackingSendTRStatusTypeModelInsert>();

                        ADetailTrackingSendTRStatusTypeModelInsert detail = new ADetailTrackingSendTRStatusTypeModelInsert
                        {
                            JsonIsiData = jsonIsiData,
                            StatusSend = API
                        };

                        details.Add(detail);

                        var data = new AllHeaderDetailTrackingSendTR
                        {
                            HeaderTrackingSend = header,
                            DetailTrackingSend = details
                        };

                        await SubmitDataTrackingSendTR(data);

                        var updateModel = new UpdateTRTracking
                        {

                            StatusSent = sentulangDocumentResult.isSuccess.ToString(),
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






        //private async Task GetDetailSuggestBarangRusakDownload()
        //{
        //    var result = await PiditiService.GetDetailSuggestBarangRusakDownload(token, Convert.ToInt32(loginService.activeUser.location), Initial);
        //    if (result.isSuccess && result.Data != null)
        //    {
        //        using (var stream = new MemoryStream(result.Data))
        //        {
        //            await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "BeritaAcara" + Initial + ".pdf", "application/pdf", stream.ToArray());
        //        }
        //    }
        //    else Console.WriteLine("Error: " + result.ErrorMessage);
        //}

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
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private void NextPage() => currentPage = currentPage < totalPages ? currentPage + 1 : currentPage;
        private void PrevPage() => currentPage = currentPage > 1 ? currentPage - 1 : currentPage;
        private bool CanNext => currentPage < totalPages;
        private bool CanPrev => currentPage > 1;

        private IEnumerable<ADetailSuggestBarangRusak> FilteredData => BarangRusak?
            .Where(item =>
                item.Initial?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true
                || item.ItemNo?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true
                || item.Description?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) == true);

        private IEnumerable<ADetailSuggestBarangRusak> PagedFilteredData => FilteredData
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize);

        public async Task ResultSentTR()
        {
            isLoading = true;

            try
            {
                token = sessionStorage.GetItem<string>("token");

                var updateModelGetHeaderPicklistToko = new GetDetailTRDC
                {
                    NoBA = NomorBANYA,
                    IdDetailTrackingUsers = IdDetailTrackingUsers
                };

                var acong = new QueryModel<GetDetailTRDC>
                {
                    Data = updateModelGetHeaderPicklistToko,
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                var result = await PiditiService.GetDetailTrackingUserDC(acong, token);
                if (result.isSuccess)
                {
                    TrackingUser = result.Data ?? new List<GetDetailTrackingUserModel>(); 
                    SentTR = true;
                    StateHasChanged(); // Pastikan UI terupdate
                }
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", ex.Message);
            }
            finally
            {
                isLoading = false;
            }
        }



    }
}
