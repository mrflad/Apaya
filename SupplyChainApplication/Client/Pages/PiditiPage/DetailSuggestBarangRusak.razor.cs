using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using SupplyChainApplication.Client.Services.PiditiServices;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.DbModel;
using DocumentFormat.OpenXml.VariantTypes;
using static SupplyChainApplication.Client.Pages.PiditiPage.DetailSuggestBarangRusak;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.MainModel;
using System.Text.Json;

// Tambahan usings
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class DetailSuggestBarangRusak : ComponentBase
    {
        [Inject] public IPiditiService PiditiService { get; set; }
        [Inject] private IJSRuntime JSRuntime { get; set; }
        // CATATAN: loginService & sessionStorage DIINJEKSI di file .razor (bukan di sini),
        // namun tetap bisa dipakai di partial class ini.

        private string errorMessage;

        [Parameter] public string Initial { get; set; }
        [Parameter] public string DepartureSite { get; set; }
        [Parameter] public string Asal { get; set; }

        [Parameter] public string NomorBANYA { get; set; }

        [Parameter] public string NomorBaAutoTR { get; set; }   // <-- PEMICU MODE

        [Parameter] public string SideidNya { get; set; }
        [Parameter] public string InitialNya { get; set; }

        private bool isLoading = true;
        public bool IsDetailSugestBarangRusakToko { get; set; } = false;

        // Data untuk MODE SUGGEST BA
        public List<ADetailSuggestBarangRusak> BarangRusak { get; set; }

        // Data untuk MODE AUTOTR
        public List<ADetailSuggestBarangRusakAutoTR> AutoTRDetail { get; set; }

        public List<AGetReportSentTRList> ReportSent { get; set; }
        private List<SugestBarangRusakToko> DetailDataSugestBarangRusakToko;
        public string SearchTerm { get; set; } = "";
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalItems => FilteredData?.Count() ?? 0;
        private int totalPages => (int)Math.Ceiling((decimal)totalItems / pageSize);
        private bool showMessageModal = false;
        private string message = "";
        private bool isDataNotFoundVisible = false;
        public string token;
        private string _comment;
        private List<DetailHistoryEditBarangRusakModel> historyReject;

        public List<SugestBarangRusakToko> TempData { get; set; }
        public bool ShowPopup { get; set; }
        List<string> DataItemErr = new List<string>();

        public List<GetDetailTrackingUserModel> TrackingUser { get; set; }
        private bool SentTR = false;
        private bool isHistoryRejectPopupVisible = false;

        private bool isTambahItem = false;

        private bool isRejectPopupVisible = false;
        private bool isCancelBeritaAcaraPopupVisible = false;
        private ADetailSuggestBarangRusak currentItemForReject;

        private bool isHistoryPopupVisible = false;
        private string reasonnyaReject;
        public List<string> FullLottableInfoList { get; set; } = new List<string>();
        public List<string> FullUOMInfoList { get; set; } = new List<string>();
        public List<string> FullWaveNumberInfoList { get; set; } = new List<string>();
        public List<string> FullShipmentIDInfoList { get; set; } = new List<string>();
        public List<string> FullIdHeaderSuggestBarangRusakInfoList { get; set; } = new List<string>();

        List<TransferRequestStatusDetailModel> TRNYA = new List<TransferRequestStatusDetailModel>();
        private bool isValid;
        List<PiditiAddItem> PiditiVendor = new List<PiditiAddItem>();

        private string ToSiteIdSelected { get; set; } = string.Empty;
        private string FullLocationInfo { get; set; } = string.Empty;
        private string FullLottableInfo { get; set; } = string.Empty;
        private string FullWaveNumber { get; set; } = string.Empty;
        private string FullShipmentID { get; set; } = string.Empty;

        private string FullKeteranganBarang { get; set; } = string.Empty;
        private string FullDecition { get; set; } = string.Empty;
        private string FullQTY { get; set; } = string.Empty;
        private string FullIdHeaderSuggestBarangRusak { get; set; } = string.Empty;
        private string FullUOMInfo { get; set; } = string.Empty;

        private List<ADetailSuggestBarangRusak> selectedItems = new List<ADetailSuggestBarangRusak>();

        public bool IsDetailPopupVisible { get; set; } = false;

        private bool ShowResendButton => !IsAutoTRView
            && AutoTRDetail != null
            && AutoTRDetail.Any(x => (x.StatusSend ?? "").Trim() == "0");

        [Parameter] public string NoBaAuto { get; set; }  // untuk tampilan reference
        private bool isReconcilePopupVisible = false;
        private AGetReportSentTRList? reconcilePick;
        private ADetailSuggestBarangRusak? reconcileRow;

        // Index hasil parsing ReportSent
        private List<(AGetReportSentTRList Parent, string ItemNo, string LotNo, int Qty)> reportIndex = new();

        public class InputContainer
        {
            public string SupplierTokoSelected { get; set; } = string.Empty;
        }
        List<InputContainer> inputContainers = new List<InputContainer>();
        private List<AGetReportSentTRList> reconcilePicks = new();
       

        private Dictionary<string, string> MaxQtyByItem = new();
        private Dictionary<string, string> UserQtyByItem = new();
        private string GetUserQty(string itemNo) => UserQtyByItem.TryGetValue(itemNo, out var v) ? v : "";

        public string Comment
        {
            get => _comment;
            set => _comment = value;
        }

        // ======== PATCH: Mode selector yang mengabaikan "null"/"(null)" ========
        private bool IsAutoTRView => !IsNullish(NomorBaAutoTR);
        private static bool IsNullish(string? s)
        {
            var v = s?.Trim();
            return string.IsNullOrEmpty(v)
                || v.Equals("null", StringComparison.OrdinalIgnoreCase)
                || v.Equals("(null)", StringComparison.OrdinalIgnoreCase);
        }

        // ======== PATCH: Guard agar LoadDataVendor() dipanggil tepat sekali ========
        private bool _vendorLoaded = false;

        private string TryGetTokenSafe()
        {
            try { return sessionStorage?.GetItem<string>("token") ?? token; }
            catch { return token; }
        }

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            try
            {
                token = TryGetTokenSafe();

                // Decode route payload (DepartureSite param berisi string Base64)
                GetDataDO(Base64Decode(DepartureSite));

                // fallback InitialNya jika kosong
                if (string.IsNullOrWhiteSpace(InitialNya))
                    InitialNya = Initial;

                // 1) Muat data utama (Suggest / AutoTR)
                await LoadDataAsync();

                // 2) Selalu coba muat vendor sekali apa pun modenya
                await TryLoadVendorOnceAsync();

                // Pastikan inputContainers punya 1 baris default (untuk modal New Item)
                if (inputContainers.Count == 0)
                    inputContainers.Add(new InputContainer { SupplierTokoSelected = string.Empty });
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("console.warn", "Init error: " + ex.Message);
            }
            finally
            {
                isLoading = false;
            }
        }

        // ======== PATCH: Fallback kalau sessionStorage/param baru siap setelah render pertama ========
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender && !_vendorLoaded)
            {
                await TryLoadVendorOnceAsync();
            }
        }

        private async Task TryLoadVendorOnceAsync()
        {
            if (_vendorLoaded) return;

            // Syarat minimal harus siap
            if (loginService?.activeUser?.location == null) return;
            if (string.IsNullOrWhiteSpace(InitialNya)) return;
            if (string.IsNullOrWhiteSpace(NomorBANYA)) return;
          
            

            
        }

        private async Task LoadDataAsync()
        {
            if (!IsAutoTRView)
            {
                // =============== MODE SUGGEST BA ===============
                var suggestDetailmodel = new DataSuggestBA { NomorBA = NomorBANYA };

                var acong = new QueryModel<DataSuggestBA>
                {
                    Data = suggestDetailmodel,
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                isLoading = true;
                var result = await PiditiService.GetDetailSuggestBarangRusak(acong, token);

                if (result.isSuccess)
                {
                    BarangRusak = result.Data.Select(x => new ADetailSuggestBarangRusak()
                    {
                        IdHeaderSuggestBarangRusak = x.IdHeaderSuggestBarangRusak,
                        IdDetailSuggestBarangRusak = x.IdDetailSuggestBarangRusak,
                        Initial = x.Initial,
                        StatusName = x.StatusName,
                        ShipmentId = x.ShipmentId,
                        NomorBA = x.NomorBA,
                        NoBAAutoTR = x.NoBAAutoTR,
                        ItemNo = x.ItemNo,
                        Description = x.Description,
                        Lottable2 = x.Lottable2,
                        TotalQty = x.TotalQty,
                        UOM = x.UOM,
                        KeteranganBarang = x.KeteranganBarang,
                        Decision = x.Decision,
                        IdStatus = x.IdStatus,
                        StatusSend = x.StatusSend,
                        DepartureSite = x.DepartureSite,
                        NoBAKirimBelakang = x.NoBAKirimBelakang,
                        AuditDateTime = x.AuditDateTime,
                        from = x.from
                    }).ToList();

                    if (BarangRusak.Any())
                    {
                        NomorBANYA = string.IsNullOrWhiteSpace(NomorBANYA) ? BarangRusak.First().NomorBA : NomorBANYA;
                        InitialNya = string.IsNullOrWhiteSpace(InitialNya) ? BarangRusak.First().Initial : InitialNya;
                        NoBaAuto = BarangRusak.First().NoBAAutoTR; // bisa kosong
                    }
                }

                PiditiVendor.Clear();

                var updateModelGetHeaderPicklistToko = new GetItemoNoAddItem
                {
                    FromSite = Convert.ToInt32(loginService.activeUser.location),
                    Initial = InitialNya,
                    NoBa = NomorBANYA
                };

                QueryModel<GetItemoNoAddItem> acongvendor = new QueryModel<GetItemoNoAddItem>
                {
                    Data = updateModelGetHeaderPicklistToko
                };

                var resultVendor = await PiditiService.GetDataTambahItemToko(acongvendor, token);

                if (result.isSuccess && resultVendor.Data.Any())
                {
                    var groupedData = resultVendor.Data.Select(g => new PiditiAddItem
                    {

                        ItemNo = g.ItemNo,
                        ItemName = g.ItemName,
                        Lottable = g.Lottable,
                        UOM = g.UOM,
                        WaveNumber = g.WaveNumber,
                        IdHeaderSuggestBarangRusak = g.IdHeaderSuggestBarangRusak,
                        ShipmentID = g.ShipmentID,
                        Keterangan = "barangnormal",


                    }).ToList();

                    PiditiVendor.AddRange(groupedData);
                }
                else
                {
                    errorMessage = "Data Vendor tidak ditemukan atau kosong.";
                }

                // Pastikan `inputContainers` memiliki setidaknya satu elemen
                if (inputContainers.Count == 0)
                {
                    inputContainers.Add(new InputContainer { SupplierTokoSelected = string.Empty });
                }

                await GetReportSentTR();

            }
            else
            {
                // =============== MODE AUTOTR ===============
                var suggestBAAutoTR = new DataSuggestBA { NomorBA = NomorBANYA };

                var AutoTR = new QueryModel<DataSuggestBA>
                {
                    Data = suggestBAAutoTR,
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                isLoading = true;
                var resultAutoTR = await PiditiService.GetDetailSuggestBarangRusakAutoTR(AutoTR, token);

                if (resultAutoTR.isSuccess)
                {
                    AutoTRDetail = resultAutoTR.Data.Select(x => new ADetailSuggestBarangRusakAutoTR()
                    {
                        IdHeaderSuggestBarangRusak = x.IdHeaderSuggestBarangRusak,
                        ItemNo = x.ItemNo,
                        Quantity = x.Quantity,
                        LotNo = x.LotNo,
                        sourceofSupplied = x.sourceofSupplied,
                        HeaderStore = x.HeaderStore,
                        DetailStore = x.NoBAAutoTR,
                        externalDocumentNo = x.ItemNo,
                        Uom = x.Uom,
                        NoBA = x.NoBA,
                        StatusSend = x.StatusSend,
                        NoBAAutoTR = x.NoBAAutoTR
                    }).ToList();

                    // Untuk header info di UI
                    if (AutoTRDetail.Any())
                    {
                        NoBaAuto = AutoTRDetail.First().NoBAAutoTR ?? NomorBaAutoTR;
                    }
                    else
                    {
                        NoBaAuto = NomorBaAutoTR; // fallback
                    }
                }
            }

            isLoading = false;
        }

        //private async Task LoadDataVendor()
        //{
        //    var updateModelGetHeaderPicklistToko = new GetItemoNoAddItem
        //    {
        //        FromSite = Convert.ToInt32(loginService.activeUser.location),
        //        Initial = InitialNya,
        //        NoBa = NomorBANYA
        //    };

        //    QueryModel<GetItemoNoAddItem> acongvendor = new QueryModel<GetItemoNoAddItem>
        //    {
        //        Data = updateModelGetHeaderPicklistToko
        //    };

        //    var resultVendor = await PiditiService.GetDataTambahItemToko(acongvendor, token);

        //    if (result.isSuccess && resultVendor.Data.Any())
        //    {
        //        var groupedData = resultVendor.Data.Select(g => new PiditiAddItem
        //        {

        //            ItemNo = g.ItemNo,
        //            ItemName = g.ItemName,
        //            Lottable = g.Lottable,
        //            UOM = g.UOM,
        //            WaveNumber = g.WaveNumber,
        //            IdHeaderSuggestBarangRusak = g.IdHeaderSuggestBarangRusak,
        //            ShipmentID = g.ShipmentID,
        //            Keterangan = "barangnormal",


        //        }).ToList();

        //        PiditiVendor.AddRange(groupedData);
        //    }
        //    else
        //    {
        //        errorMessage = "Data Vendor tidak ditemukan atau kosong.";
        //    }

        //    // Pastikan `inputContainers` memiliki setidaknya satu elemen
        //    if (inputContainers.Count == 0)
        //    {
        //        inputContainers.Add(new InputContainer { SupplierTokoSelected = string.Empty });
        //    }

        //}


        private void OnItemNoInput(ChangeEventArgs e, int index)
        {
            var val = e?.Value?.ToString()?.Trim() ?? string.Empty;
            inputContainers[index].SupplierTokoSelected = val;
            OnSupplierTokoChanged(e, index); // tetap pakai logika existing untuk isi Full* fields
        }


        private bool HasStatusKirim => !IsAutoTRView
            && BarangRusak != null
            && BarangRusak.Any(x =>
            {
                var v = (x.StatusSend ?? "").Trim();
                return v == "0" || v == "1";
            });

        private static string FormatStatusKirim(string statusSend)
        {
            var v = (statusSend ?? "").Trim();
            if (v == "1") return "Terkirim";
            if (v == "0") return "Gagal";
            return "";
        }

        private void OnSupplierTokoChanged(ChangeEventArgs e, int index)
        {
            var selectedInitial = e.Value?.ToString()?.Trim();

            if (!string.IsNullOrEmpty(selectedInitial))
            {
                var selectedItems = PiditiVendor.Where(x => x.ItemNo == selectedInitial).ToList();

                if (selectedItems.Any())
                {
                    inputContainers[index].SupplierTokoSelected = selectedItems.First().ItemNo;
                    ToSiteIdSelected = selectedItems.First().ItemName;
                    FullUOMInfo = selectedItems.First().UOM;
                    FullWaveNumber = selectedItems.First().WaveNumber;
                    FullShipmentID = selectedItems.First().ShipmentID;
                    FullIdHeaderSuggestBarangRusak = selectedItems.First().IdHeaderSuggestBarangRusak;
                    FullKeteranganBarang = selectedItems.First().Keterangan;
                    FullDecition = selectedItems.First().Decition;
                    FullQTY = selectedItems.First().QTY;

                    FullLottableInfoList = selectedItems
                        .Select(x => x.Lottable)
                        .Where(l => !string.IsNullOrEmpty(l))
                        .Distinct()
                        .ToList();
                    FullLottableInfo = FullLottableInfoList.Count == 1 ? FullLottableInfoList.First() : string.Empty;

                    FullLocationInfo = ToSiteIdSelected;

                    FullUOMInfoList = selectedItems
                        .Select(x => x.UOM)
                        .Where(l => !string.IsNullOrEmpty(l))
                        .Distinct()
                        .ToList();
                    FullUOMInfo = FullUOMInfoList.Count == 1 ? FullUOMInfoList.First() : string.Empty;

                    FullWaveNumberInfoList = selectedItems
                       .Select(x => x.WaveNumber)
                       .Where(l => !string.IsNullOrEmpty(l))
                       .Distinct()
                       .ToList();
                    FullWaveNumber = FullWaveNumberInfoList.Count == 1 ? FullWaveNumberInfoList.First() : string.Empty;

                    FullShipmentIDInfoList = selectedItems
                      .Select(x => x.ShipmentID)
                      .Where(l => !string.IsNullOrEmpty(l))
                      .Distinct()
                      .ToList();
                    FullShipmentID = FullShipmentIDInfoList.Count == 1 ? FullShipmentIDInfoList.First() : string.Empty;
                }
                else
                {
                    ResetTambahItemInputs(index);
                }
            }
            else
            {
                ResetTambahItemInputs(index);
            }

            StateHasChanged();
        }

        private void ResetTambahItemInputs(int index)
        {
            inputContainers[index].SupplierTokoSelected = "";
            ToSiteIdSelected = "";
            FullLocationInfo = "";
            FullLottableInfo = "";
            FullUOMInfo = "";
            FullWaveNumber = "";
            FullShipmentID = "";
            FullLottableInfoList.Clear();
            FullUOMInfoList.Clear();
            FullQTY = "";
            FullKeteranganBarang = "";
            FullWaveNumberInfoList.Clear();
            FullShipmentIDInfoList.Clear();
        }

        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        public async Task NavigateToDetailBarsak()
        {
            string tempurl = Base64Encode($"{loginService.activeUser.location};{InitialNya};{NomorBANYA};{NoBaAuto};{Asal};");
            NavigationManager.NavigateTo($"/DetailSuggestBA/{tempurl}");
            await OnInitializedAsync();
        }

        private async Task GetDetailSuggestBarangRusakDownload()
        {
            var downloadBarsakHistory = new DataSuggestBADownload { NomorBA = NomorBANYA };

            var printSuggestBarsak = new QueryModel<DataSuggestBADownload>
            {
                Data = downloadBarsakHistory,
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var result = await PiditiService.GetDetailSuggestBarangRusakDownload(printSuggestBarsak, token);
            if (result.isSuccess && result.Data != null)
            {
                using (var stream = new MemoryStream(result.Data))
                {
                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "BeritaAcara" + InitialNya + ".pdf", "application/pdf", stream.ToArray());
                }
            }
            else Console.WriteLine("Error: " + result.ErrorMessage);
        }

        internal string Base64Decode(string base64EncodedData)
        {
            if (string.IsNullOrEmpty(base64EncodedData)) return string.Empty;

            string cleanBase64String = base64EncodedData.Trim().Replace(" ", "+");

            try
            {
                var base64EncodedBytes = Convert.FromBase64String(cleanBase64String);
                return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Error decoding Base64 string: {ex.Message}");
                return string.Empty;
            }
        }

        private void GetDataDO(string dataURL)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dataURL)) return;

                string[] tmpVal = dataURL.Split(';');

                // Aman untuk jumlah token variatif
                if (tmpVal.Length > 0) DepartureSite = tmpVal[0];
                if (tmpVal.Length > 1) Initial = tmpVal[1];
                if (tmpVal.Length > 2) NomorBANYA = tmpVal[2];
                if (tmpVal.Length > 3) NomorBaAutoTR = tmpVal[3];
                if (tmpVal.Length > 4) Asal = tmpVal[4];
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        // ======= FILTERS =======

        private IEnumerable<ADetailSuggestBarangRusak> FilteredData =>
            BarangRusak?.Where(item =>
                (item.Initial?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (item.ItemNo?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (item.Description?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ?? false));

        private IEnumerable<ADetailSuggestBarangRusak> PagedFilteredData => FilteredData;

        private IEnumerable<ADetailSuggestBarangRusakAutoTR> FilteredAutoTR =>
            AutoTRDetail?.Where(item =>
                (item.ItemNo?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (item.LotNo?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (item.NoBAAutoTR?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (item.NoBA?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ?? false));

        public bool IsAnyItemEditing => (PagedFilteredData ?? Enumerable.Empty<ADetailSuggestBarangRusak>()).Any(item => item.IsEditing);

        public bool IsAnyItemValid()
        {
            var src = PagedFilteredData ?? Enumerable.Empty<ADetailSuggestBarangRusak>();
            return src.Any(item => item.IdStatus == 17 || item.IdStatus == 2 || item.IdStatus == 4);
        }

        public bool IsAnyItemValidApprovedSuggest()
        {
            var src = PagedFilteredData ?? Enumerable.Empty<ADetailSuggestBarangRusak>();
            return src.Any(item => item.IdStatus == 16);
        }

        public bool IsAnyItemValidResult()
        {
            var src = PagedFilteredData ?? Enumerable.Empty<ADetailSuggestBarangRusak>();
            return src.Any(item => item.IdStatus == 2);
        }

        public bool IsAnyItemApproved()
        {
            var src = PagedFilteredData ?? Enumerable.Empty<ADetailSuggestBarangRusak>();
            return src.Any(item => item.IdStatus == 17);
        }

        public async Task ResultSentTR()
        {
            if (IsAutoTRView) return; // hanya untuk Suggest BA

            isLoading = true;
            List<string> noBAsToCheck = new List<string>();

            try
            {
                token = sessionStorage.GetItem<string>("token");

                var updateModelGetHeaderPicklistToko = new GetDetailTRDC
                {
                    NoBA = NomorBANYA,
                    IdDetailTrackingUsers = ""
                };

                var queryModel = new QueryModel<GetDetailTRDC>
                {
                    Data = updateModelGetHeaderPicklistToko,
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                var result = await PiditiService.GetDetailTrackingUser(queryModel, token);
                if (result.isSuccess && result.Data != null)
                {
                    TrackingUser = result.Data;
                    SentTR = true;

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
                    isLoading = false;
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

        private async Task ProcessReportingService(List<string> noBAsToCheck)
        {
            var requestReportingService = new GetReportingService
            {
                FromSideId = Convert.ToInt32(loginService.activeUser.location),
                ToSideID = TrackingUser.FirstOrDefault()?.store,
                NoBA = string.Join(",", noBAsToCheck),
                Category = "Category:isNull=True",
                Date = TrackingUser.FirstOrDefault()?.AuditDateTime.ToString("yyyy-MM-dd")
            };

            var requestModel = new QueryModel<GetReportingService>
            {
                Data = requestReportingService,
                userEmail = loginService.activeUser.userName,
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var result = await PiditiService.RequestReportingServiceTransferRequest(requestModel, token);
            if (result.isSuccess)
            {
                await ReloadTrackingUser();
            }
            else
            {
                SentTR = true;
                isLoading = false;
            }
        }

        private async Task ReloadTrackingUser()
        {
            SentTR = false;
            await Task.Delay(500);
            await OnInitializedAsync();
            SentTR = true;

            var queryModel = new QueryModel<GetDetailTRDC>
            {
                Data = new GetDetailTRDC { NoBA = NomorBANYA, IdDetailTrackingUsers = "" },
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var result = await PiditiService.GetDetailTrackingUser(queryModel, token);
            if (result.isSuccess && result.Data != null)
            {
                TrackingUser = result.Data;

                var noBAsToCheck = TrackingUser.Where(user => string.IsNullOrEmpty(user.OriginalTRNo))
                                               .Select(user => user.NoBA)
                                               .ToList();

                if (noBAsToCheck.Any())
                {
                    await ProcessReversedReportingService(noBAsToCheck);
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

        private async Task ProcessReversedReportingService(List<string> noBAsToCheck)
        {
            var reversedRequest = new GetReportingService
            {
                FromSideId = Convert.ToInt32(TrackingUser.FirstOrDefault()?.store),
                ToSideID = loginService.activeUser.location.ToString(),
                NoBA = string.Join(",", noBAsToCheck),
                Category = "Category:isNull=True",
                Date = TrackingUser.FirstOrDefault()?.AuditDateTime.ToString("yyyy-MM-dd")
            };

            var requestModel = new QueryModel<GetReportingService>
            {
                Data = reversedRequest,
                userEmail = loginService.activeUser.userName,
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            await PiditiService.RequestReportingServiceTransferRequest(requestModel, token);
            isLoading = false;
        }

        private async Task openPopUpEdit() => isTambahItem = true;
        private async Task openPopUpEditItem() => IsDetailPopupVisible = true;

        private async Task ViewHistoryEditBarangRusak()
        {
            isLoading = true;
            var getDataDetailHistoryEdit = new GetDetailHistoryEdit
            {
                NoBA = NomorBANYA,
                Initial = InitialNya
            };

            var acong = new QueryModel<GetDetailHistoryEdit>
            {
                Data = getDataDetailHistoryEdit,
                userEmail = loginService.activeUser.userName.ToString(),
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var result = await PiditiService.GetDetailHistoryEditBarangRusak(acong, token);

            if (result.isSuccess && result.Data != null)
            {
                historyReject = result.Data;
                isHistoryRejectPopupVisible = true;
            }
            isLoading = false;
        }

        private async Task SentDataRevisiBarangRusak()
        {
            try
            {
                token = sessionStorage.GetItem<string>("token");
                isLoading = true;

                var ParameterSentRevisiBarangRusak = new GetDetailHistoryEdit
                {
                    NoBA = NomorBANYA,
                    Initial = InitialNya
                };

                var acong = new QueryModel<GetDetailHistoryEdit>
                {
                    Data = ParameterSentRevisiBarangRusak,
                    userEmail = loginService.activeUser.userName.ToString(),
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                var result = await PiditiService.SentDataRevisiBarangRusak(token, acong);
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

        private async Task CancelBarangRusaak(string iddetailsuggest)
        {
            currentItemForReject = BarangRusak?.FirstOrDefault(item => item.IdDetailSuggestBarangRusak == iddetailsuggest);

            if (currentItemForReject == null)
            {
                await JSRuntime.InvokeVoidAsync("alert", "Item tidak ditemukan.");
                return;
            }

            var ParameterSentRevisiBarangRusak = new GetDetailSuggestBarangBermasalahPerItem
            {
                NoBA = NomorBANYA,
                IdDetailSuggestBarangRusak = iddetailsuggest
            };

            var acongCancel = new QueryModel<GetDetailSuggestBarangBermasalahPerItem>
            {
                Data = ParameterSentRevisiBarangRusak,
                userEmail = loginService.activeUser.userName.ToString(),
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var result = await PiditiService.CancelBarangRusakGetData(acongCancel, token);

            if (result.isSuccess)
            {
                isRejectPopupVisible = true;
                await OnInitializedAsync();
            }
            else
            {
                isRejectPopupVisible = true;
                message = "Error occurred: " + result.ErrorMessage;
                showMessageModal = true;
            }

            StateHasChanged();
        }

        private async Task ShowBarangRusak()
        {
            isLoading = true;

            var suggestmodel = new DataByBarangRusakTokoSuggest { Initial = InitialNya };

            var acong = new QueryModel<DataByBarangRusakTokoSuggest>
            {
                Data = suggestmodel,
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var result = await PiditiService.GetDataSugestBarangRusakToko(acong, token);

            if (result.isSuccess)
            {
                DetailDataSugestBarangRusakToko = result.Data
                    .OrderBy(x => x.Lottable2)
                    .Select(x => new SugestBarangRusakToko()
                    {
                        Initial = x.Initial,
                        WaveNumber = x.WaveNumber,
                        ShipmentId = x.ShipmentId,
                        ItemNo = x.ItemNo,
                        Description = x.Description,
                        Lottable2 = x.Lottable2,
                        UOM = x.UOM,
                        BARANGBERMASALAH = x.BARANGBERMASALAH,
                        KeteranganBarang = x.KeteranganBarang,
                        Decision = "Terima"
                    }).ToList();

                IsDetailSugestBarangRusakToko = true;
            }

            isLoading = false;
        }

        private void SelectData(ChangeEventArgs e, ADetailSuggestBarangRusak item)
        {
            try { item.Decisionbaru = e.Value?.ToString(); }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            StateHasChanged();
        }

        private void SelectDataEditDecision(ChangeEventArgs e, ADetailSuggestBarangRusak item)
        {
            try { item.Decisionbaru = e.Value?.ToString(); }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            StateHasChanged();
        }

        private void ToggleEditMode(ADetailSuggestBarangRusak item)
        {
            item.IsEditing = !item.IsEditing;
            StateHasChanged();
        }

        private void CancelEdit(ADetailSuggestBarangRusak item)
        {
            item.IsEditing = false;
            StateHasChanged();
        }

        private void ConfirmEdit(ADetailSuggestBarangRusak item)
        {
            item.IsEditing = false;
            StateHasChanged();
        }

        private async Task PrepareAndSubmitData()
        {
            ConfirmSuggest();
            var header = new InsertHeaderSuggestBarangRusak
            {
                ToSiteId = Convert.ToInt32(loginService.activeUser.location),
                Initial = DetailDataSugestBarangRusakToko.FirstOrDefault()?.Initial
            };

            List<InsertDetailSuggestBarangRusak> details = new List<InsertDetailSuggestBarangRusak>();

            foreach (var item in DetailDataSugestBarangRusakToko)
            {
                details.Add(new InsertDetailSuggestBarangRusak
                {
                    WaveNumber = Convert.ToInt32(item.WaveNumber),
                    ShipmentId = item.ShipmentId,
                    ItemNo = item.ItemNo,
                    Description = item.Description,
                    Lottable2 = item.Lottable2,
                    TotalQty = Convert.ToDecimal(item.BARANGBERMASALAH),
                    UOM = item.UOM,
                    KeteranganBarang = item.KeteranganBarang,
                    Decision = item.Decision
                });
            }

            var data = new HeaderDetailSuggestBarangRusakInsert
            {
                HeaderSuggestBarangRusak = header,
                DetailSuggestBarangRusak = details
            };

            await SubmitDataResult(data);
            StateHasChanged();
        }

        private async Task SubmitDataResult(HeaderDetailSuggestBarangRusakInsert data)
        {
            var acong = new QueryModel<HeaderDetailSuggestBarangRusakInsert>
            {
                Data = data,
                userEmail = loginService.activeUser.userName.ToString(),
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var result = await PiditiService.InsertSugestBarangRusakToko(token, acong);
            string msg = result.Data.message.ToString();

            if (DataItemErr.Count == 0)
            {
                await JSRuntime.InvokeVoidAsync("alert", "Behasil");
                IsDetailSugestBarangRusakToko = false;
                ShowPopup = false;
                await OnInitializedAsync();
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", msg + " Melebihi QTY Atau Lottable Tidak Sesuai ");
            }
        }

        private async Task ConfirmSuggest()
        {
            var results = new List<SugestBarangRusakToko>();

            var groupedDatas = DetailDataSugestBarangRusakToko
                .GroupBy(item => new { item.ShipmentId, item.ItemNo, item.WaveNumber, item.Description, item.Lottable2 })
                .ToList();

            foreach (var group in groupedDatas)
            {
                var suggestResult = new SugestBarangRusakToko
                {
                    WaveNumber = group.Key.WaveNumber,
                    ItemNo = group.Key.ItemNo,
                    Description = group.Key.Description,
                    ShipmentId = group.Key.ShipmentId,
                    Lottable2 = group.Key.Lottable2,
                    BARANGBERMASALAH = 0
                };

                foreach (var item in group)
                {
                    var decision = item.Decision;
                    var qty = item.BARANGBERMASALAH;
                    var description = item.KeteranganBarang;

                    switch (description)
                    {
                        case "BARANG CACAT":
                        case "BARANG RUSAK":
                        case "BARANG CACAT, BEDA SERI":
                        case "BARANG RUSAK, BEDA SERI":
                        case "BARANG NORMAL, BEDA SERI":
                            if (decision == "Tolak")
                                suggestResult.BARANGBERMASALAH -= Math.Abs(qty);
                            break;

                        case "BARANG NORMAL":
                        case "TIDAK ADA":
                            if (decision == "Terima")
                                suggestResult.BARANGBERMASALAH += Math.Abs(qty);
                            break;
                        default:
                            break;
                    }
                }

                results.Add(suggestResult);
            }

            TempData = results;
            ShowPopup = true;
            StateHasChanged();
        }

        public async Task SubmiteEditBarangRusak(string IdDetailSuggestBarangRusak, string itemno, int TotalQtySetelahEdit, int QuantityLama, string lottable, string decisionlama, string decisionbaru)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Comment))
                {
                    await JSRuntime.InvokeVoidAsync("alert", "HARAP LENGKAPI SEMUA FIELD");
                    return;
                }

                token = sessionStorage.GetItem<string>("token");

                var updateModel = new InsertHeaderEditBarangRusakModel
                {
                    ToSiteId = Convert.ToInt32(loginService.activeUser.location),
                    DepartureSite = Asal,
                    Initial = Initial,
                    externalDocumentNo = NomorBANYA,
                    IdDetailSuggestBarangRusak = IdDetailSuggestBarangRusak,
                    itemNo = itemno,
                    Quantity = TotalQtySetelahEdit,
                    QuantityLama = QuantityLama,
                    lottable = lottable,
                    reason = Comment,
                    desicion = decisionbaru,
                    desicionlama = decisionlama
                };

                var acongEdit = new QueryModel<InsertHeaderEditBarangRusakModel>
                {
                    Data = updateModel,
                    userEmail = loginService.activeUser.userName.ToString()
                };

                var result = await PiditiService.InsertHeaderDetailEditBarangRusak(token, acongEdit);

                string msg = result.Data.message.ToString();

                if (!DataItemErr.Any())
                {
                    await JSRuntime.InvokeVoidAsync("alert", "Berhasil");
                    Comment = string.Empty;
                    await OnInitializedAsync();
                    IsDetailPopupVisible = false;
                }
                else
                {
                    await JSRuntime.InvokeVoidAsync("alert", msg + " Silahkan Diperiksa Kembali ");
                }

                StateHasChanged();
            }
            catch (Exception ex)
            {
                message = "Exception occurred: " + ex.Message;
                showMessageModal = true;
                ShowPopup = false;
            }
        }

        public async Task SubmiteEditBarangRusakReject(string IdDetailSuggestBarangRusak, string itemno, int TotalQtySetelahEdit, int QuantityLama, string lottable, string decisionlama, string decisionbaru)
        {
            try
            {
                token = sessionStorage.GetItem<string>("token");

                if (string.IsNullOrWhiteSpace(Comment))
                {
                    await JSRuntime.InvokeVoidAsync("alert", "HARAP LENGKAPI SEMUA FIELD");
                    return;
                }

                var updateModel = new InsertHeaderEditBarangRusakModel
                {
                    ToSiteId = Convert.ToInt32(loginService.activeUser.location),
                    DepartureSite = Asal,
                    Initial = Initial,
                    externalDocumentNo = NomorBANYA,
                    IdDetailSuggestBarangRusak = IdDetailSuggestBarangRusak,
                    itemNo = itemno,
                    Quantity = TotalQtySetelahEdit,
                    QuantityLama = QuantityLama,
                    lottable = lottable,
                    reason = Comment,
                    desicion = decisionbaru,
                    desicionlama = decisionlama
                };

                var acongEdit = new QueryModel<InsertHeaderEditBarangRusakModel>
                {
                    Data = updateModel,
                    userEmail = loginService.activeUser.userName.ToString()
                };

                var result = await PiditiService.InsertEditBarangBermasalahReject(token, acongEdit);

                string msg = result.Data.message.ToString();

                if (!DataItemErr.Any())
                {
                    await JSRuntime.InvokeVoidAsync("alert", "Behasil");
                    Comment = string.Empty;
                    await OnInitializedAsync();
                    isRejectPopupVisible = false;
                }
                else
                {
                    await JSRuntime.InvokeVoidAsync("alert", msg + " Silahkan Diperiksa Kembali ");
                }

                StateHasChanged();
            }
            catch (Exception ex)
            {
                message = "Exception occurred: " + ex.Message;
                showMessageModal = true;
                ShowPopup = false;
            }
        }

        public async Task ClosePopUP()
        {
            isTambahItem = false;

            foreach (var container in inputContainers)
                container.SupplierTokoSelected = string.Empty;

            ToSiteIdSelected = "";
            FullLocationInfo = "";
            FullLottableInfo = "";
            FullUOMInfo = "";
            FullShipmentID = "";
            FullWaveNumber = "";
            FullDecition = "";
            FullKeteranganBarang = "";
            FullQTY = "";
            FullLottableInfoList.Clear();
            FullUOMInfoList.Clear();
            FullShipmentIDInfoList.Clear();
            FullWaveNumberInfoList.Clear();
        }

        public async Task SubmiteTambahItem()
        {
            try
            {
                token = sessionStorage.GetItem<string>("token");
                if (string.IsNullOrWhiteSpace(FullQTY))
                {
                    await JSRuntime.InvokeVoidAsync("alert", "HARAP LENGKAPI SEMUA FIELD");
                    return;
                }

                var updateModel = new InsertAddItemBarangRusakToko
                {
                    Initial = Initial,
                    itemNo = inputContainers[0].SupplierTokoSelected,
                    Description = FullLocationInfo,
                    Quantity = FullQTY,
                    lottable = FullLottableInfo,
                    UOM = FullUOMInfo,
                    WaveNumber = FullWaveNumber,
                    IdHeaderSuggestBarangRusak = FullIdHeaderSuggestBarangRusak,
                    ShipmentID = FullShipmentID,
                    desicion = FullDecition,
                    KeteranganBarang = FullKeteranganBarang
                };

                var acongEdit = new QueryModel<InsertAddItemBarangRusakToko>
                {
                    Data = updateModel,
                    userEmail = loginService.activeUser.userName.ToString(),
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                var result = await PiditiService.InsertAddItemBarangRusak(token, acongEdit);
                string msg = result.Data.message.ToString();

                if (!DataItemErr.Any())
                {
                    await JSRuntime.InvokeVoidAsync("alert", "Behasil");
                    await ClosePopUP();
                    await OnInitializedAsync();
                }
                else
                {
                    await JSRuntime.InvokeVoidAsync("alert", msg + " Silahkan Diperiksa Kembali ");
                }

                StateHasChanged();
            }
            catch (Exception ex)
            {
                message = "Exception occurred: " + ex.Message;
                showMessageModal = true;
                ShowPopup = false;
            }
        }

        private void HandleCheckboxChange(ADetailSuggestBarangRusak item)
        {
            selectedItems.Clear();
            selectedItems.Add(item);
            StateHasChanged();
        }

        private async Task OpenPopUpCancelBA() => isCancelBeritaAcaraPopupVisible = true;

        private async Task ConfirmCancelBA()
        {
            try
            {
                token = sessionStorage.GetItem<string>("token");

                var updateModel = new CancelBeritaAcara
                {
                    Initial = Initial,
                    Tosite = loginService.activeUser.location.ToString(),
                    NoBA = NomorBANYA,
                    comment = Comment
                };

                var acong = new QueryModel<CancelBeritaAcara>
                {
                    Data = updateModel,
                    locationid = Convert.ToInt32(loginService.activeUser.location),
                    userEmail = loginService.activeUser.userName.ToString()
                };

                var result = await PiditiService.CancelAllBA(token, acong);

                if (result.isSuccess)
                {
                    message = "Data successfully updated.";
                    showMessageModal = true;
                    isCancelBeritaAcaraPopupVisible = false;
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

        private async Task KirimUlang()
        {
            if (IsAutoTRView) return; // khusus Suggest BA

            isLoading = true;
            message = string.Empty;
            bool allProcessesSucceeded = true;
            ResultModel<Root>? combinedDocumentResult = null;

            try
            {
                if (BarangRusak == null || BarangRusak.Count == 0)
                {
                    message = "Tidak ada data untuk dikirim.";
                    showMessageModal = true;
                    return;
                }

                var preparedLines = BarangRusak
                    .Where(d => (d.StatusSend ?? "").Trim() != "1")
                    .GroupBy(d => new { d.ItemNo, d.Lottable2, d.ShipmentId })
                    .Select(g =>
                    {
                        var item = g.First();
                        Int32 totalQtyInt = g.Sum(x => x.TotalQty);
                        var itemNo = item.ItemNo ?? string.Empty;
                        var catCode = itemNo.Length >= 2 ? itemNo[..2] : itemNo;
                        var basistem = item.NoBAKirimBelakang ?? string.Empty;

                        return new
                        {
                            Key = new
                            {
                                Store = item.DepartureSite,
                                SourceOfSupplied = loginService.activeUser?.location ?? string.Empty,
                                CategoryCode = catCode,
                                BA = basistem
                            },

                            Line = new SourceLine
                            {
                                LineType = 2,
                                ItemNo = itemNo,
                                Quantity = totalQtyInt,
                                UnitofMeasureCode = item.UOM ?? string.Empty,
                                ItemBonus = false,
                                LotNo = item.Lottable2 ?? string.Empty,
                                ShipmentId = item.ShipmentId ?? string.Empty,
                                username = loginService.activeUser?.userName,
                                BaSistem = item.NomorBA,
                                storenya = item.DepartureSite,
                                Asalnya = loginService.activeUser?.location ?? string.Empty,
                                UOM = item.UOM,
                                TotalQty = totalQtyInt.ToString(),
                                OriginalTRNo = "",
                                BANew = item.NoBAKirimBelakang,
                                Initial = item.Initial,
                                ItemName = item.Description
                            }
                        };
                    })
                    .ToList();

                var grouped = preparedLines.GroupBy(x => x.Key);
                var combinedDocumentList = new List<Document>();

                foreach (var group in grouped)
                {
                    var sourceLines = group.Select(g => g.Line).ToList();
                    var doc = new Document
                    {
                        Id = Guid.NewGuid(),
                        DocumentNo = string.Empty,
                        Store = group.Key.Store,
                        SourceId = 8,
                        SourceofSupplied = group.Key.SourceOfSupplied,
                        CategoryCode = group.Key.CategoryCode,
                        ExternalDocumentNo = group.Key.BA,
                        IsXDock = false,
                        SourceofSuppliedType = 0,
                        SourceLines = sourceLines
                    };
                    combinedDocumentList.Add(doc);
                }

                if (combinedDocumentList.Any())
                {
                    combinedDocumentResult = await PiditiService
                        .SendAutoTRAgain(token, combinedDocumentList)
                        .ConfigureAwait(false);

                    if (!combinedDocumentResult.isSuccess)
                    {
                        allProcessesSucceeded = false;
                        message = "Error occurred while sending data: " + SerializeError(combinedDocumentResult);
                        showMessageModal = true;
                    }
                }

                if (allProcessesSucceeded)
                {
                    message = "Data berhasil dikirimkan.";
                    showMessageModal = true;
                    await OnInitializedAsync().ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                message = "Error Catch: " + SerializeError(combinedDocumentResult, ex);
                showMessageModal = true;
            }
            finally
            {
                isLoading = false;
            }
        }

        private static string SerializeError(ResultModel<Root>? res, Exception? ex = null)
        {
            if (res?.Data?.Data != null)
                return JsonConvert.SerializeObject(res.Data.Data);

            if (res?.Data?.ErrorResult != null)
                return JsonConvert.SerializeObject(res.Data.ErrorResult);

            return ex?.Message ?? "Unknown error";
        }

        private async Task GetReportSentTR()
        {
            var suggestDetailmodel = new DataSuggestBA { NomorBA = NomorBANYA };

            var acong = new QueryModel<DataSuggestBA>
            {
                Data = suggestDetailmodel,
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var result = await PiditiService.GetReportSentTR(acong, token);

            if (result.isSuccess)
            {
                ReportSent = result.Data.Select(x => new AGetReportSentTRList()
                {
                    JsonIsiData = x.JsonIsiData,
                    StatusSend = x.StatusSend,
                    AuditDateTime = x.AuditDateTime
                }).ToList();
            }
        }

        private static string PrettyJson(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return string.Empty;

            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(raw);
                var opts = new System.Text.Json.JsonSerializerOptions { WriteIndented = true };
                return System.Text.Json.JsonSerializer.Serialize(doc.RootElement, opts);
            }
            catch
            {
                return raw;
            }
        }

        private async Task OnClickStatusKirim(ADetailSuggestBarangRusak row)
        {
            try
            {
                token = sessionStorage.GetItem<string>("token");
                reconcileRow = row; // simpan baris yang diklik

                if (ReportSent == null || ReportSent.Count == 0 || reportIndex.Count == 0)
                {
                    await LoadReportSentOnly();
                }

                if (reportIndex.Count == 0)
                {
                    message = "Data riwayat kiriman tidak ditemukan.";
                    showMessageModal = true;
                    return;
                }

                string item = (row.ItemNo ?? "").Trim();
                string rowLot = (row.Lottable2 ?? "").Trim();
                bool rowLotEmpty = string.IsNullOrEmpty(rowLot);
                int qty = row.TotalQty;

                var matches = reportIndex
                    .Where(x =>
                        string.Equals(x.ItemNo, item, StringComparison.OrdinalIgnoreCase) &&
                        x.Qty == qty &&
                        (rowLotEmpty
                            ? true
                            : (string.Equals(x.LotNo, rowLot, StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(x.LotNo))
                        )
                    )
                    .OrderByDescending(x => TryParseDateTimeSafe(x.Parent.AuditDateTime))
                    .ToList();

                if (matches.Count == 0)
                {
                    matches = reportIndex
                        .Where(x =>
                            string.Equals(x.ItemNo, item, StringComparison.OrdinalIgnoreCase) &&
                            x.Qty == qty
                        )
                        .OrderByDescending(x => TryParseDateTimeSafe(x.Parent.AuditDateTime))
                        .ToList();
                }

                if (matches.Count == 0)
                {
                    matches = reportIndex
                        .Where(x => string.Equals(x.ItemNo, item, StringComparison.OrdinalIgnoreCase))
                        .OrderByDescending(x => TryParseDateTimeSafe(x.Parent.AuditDateTime))
                        .ToList();
                }

                var parents = matches
                    .Select(x => x.Parent)
                    .Where(p => p != null)
                    .Distinct()
                    .ToList();

                if (parents.Count == 0)
                {
                    message = "Data riwayat kiriman tidak ditemukan.";
                    showMessageModal = true;
                    return;
                }

                reconcilePick = parents.FirstOrDefault();
                reconcilePicks = parents;

                isReconcilePopupVisible = true;
                StateHasChanged();
            }
            catch (Exception ex)
            {
                message = "Terjadi kesalahan: " + ex.Message;
                showMessageModal = true;
            }
        }

        private async Task LoadReportSentOnly()
        {
            var suggestDetailmodel = new DataSuggestBA { NomorBA = NomorBANYA };

            var acong = new QueryModel<DataSuggestBA>
            {
                Data = suggestDetailmodel,
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var result = await PiditiService.GetReportSentTR(acong, token);

            if (result.isSuccess && result.Data != null)
            {
                ReportSent = result.Data.Select(x => new AGetReportSentTRList
                {
                    ItemNo = x.ItemNo,
                    LotNo = x.LotNo,
                    Qty = x.Qty,
                    JsonIsiData = x.JsonIsiData,
                    StatusSend = x.StatusSend,
                    AuditDateTime = x.AuditDateTime
                }).ToList();

                reportIndex.Clear();

                foreach (var rec in ReportSent)
                {
                    var apiItem = (rec.ItemNo ?? "").Trim();
                    var apiLot = (rec.LotNo ?? "").Trim();
                    if (!string.IsNullOrEmpty(apiItem))
                    {
                        int apiQty = 0;
                        int.TryParse((rec.Qty ?? "").Trim(), out apiQty);
                        reportIndex.Add((rec, apiItem, apiLot, apiQty));
                    }

                    var parsed = ExtractItemsFromJson(rec.JsonIsiData);
                    foreach (var it in parsed)
                        reportIndex.Add((rec, it.ItemNo, it.LotNo, it.Qty));
                }

                reportIndex = reportIndex
                    .GroupBy(x => (x.Parent, x.ItemNo.ToUpperInvariant(), x.LotNo.ToUpperInvariant(), x.Qty))
                    .Select(g => g.First())
                    .ToList();
            }
        }

        private string ResolveLocationName(string siteId)
        {
            var matchedLocation = loginService.locationsList
                .FirstOrDefault(loc => loc.locationId == siteId);

            return matchedLocation?.locationName ?? siteId;
        }

        private static List<(string ItemNo, string LotNo, int Qty)> ExtractItemsFromJson(string? json)
        {
            var list = new List<(string ItemNo, string LotNo, int Qty)>();
            if (string.IsNullOrWhiteSpace(json))
                return list;

            try
            {
                using var doc = JsonDocument.Parse(json);

                if (doc.RootElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var el in doc.RootElement.EnumerateArray())
                        ReadLines(el, list);
                }
                else if (doc.RootElement.ValueKind == JsonValueKind.Object)
                {
                    ReadLines(doc.RootElement, list);
                }
            }
            catch { }

            return list;

            static void ReadLines(JsonElement docEl, List<(string ItemNo, string LotNo, int Qty)> target)
            {
                if (docEl.TryGetProperty("SourceLines", out var lines) && lines.ValueKind == JsonValueKind.Array)
                {
                    foreach (var line in lines.EnumerateArray())
                    {
                        var itemNo = GetString(line, "ItemNo").Trim();
                        var lotNo = GetString(line, "LotNo").Trim();
                        int qty = 0;

                        var qtyStr = GetString(line, "Quantity");
                        if (!int.TryParse(qtyStr, out qty))
                        {
                            qtyStr = GetString(line, "TotalQty");
                            int.TryParse(qtyStr, out qty);
                        }

                        if (!string.IsNullOrEmpty(itemNo))
                            target.Add((itemNo, lotNo, qty));
                    }
                }
            }

            static string GetString(JsonElement obj, string prop)
            {
                if (obj.TryGetProperty(prop, out var v))
                {
                    if (v.ValueKind == JsonValueKind.String) return v.GetString() ?? "";
                    if (v.ValueKind == JsonValueKind.Number) return v.ToString();
                    if (v.ValueKind == JsonValueKind.True || v.ValueKind == JsonValueKind.False) return v.GetBoolean().ToString();
                }
                return "";
            }
        }

        private static DateTime TryParseDateTimeSafe(string s)
        {
            return DateTime.TryParse(s, out var dt) ? dt : DateTime.MinValue;
        }

        // Sembunyikan tombol jika ada StatusSend == "0" pada AutoTRDetail
        private bool ShouldHideForAutoTRButtons =>
            AutoTRDetail != null
            && AutoTRDetail.Count > 0
            && AutoTRDetail.Any(x => ((x.StatusSend ?? "").Trim()) == "0");

      
        // Mode AutoTR: true kalau ADA data dan SEMUA StatusSend == "1"
        private bool AutoTR_AllSent =>
            IsAutoTRView
            && AutoTRDetail != null
            && AutoTRDetail.Count > 0
            && AutoTRDetail.All(x => ((x.StatusSend ?? "").Trim()) == "1");

    }
}
