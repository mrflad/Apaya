using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using SupplyChainApplication.Client.Services.PiditiServices;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.DbModel;
using DocumentFormat.OpenXml.VariantTypes;
using static SupplyChainApplication.Client.Pages.PiditiPage.DetailSuggestBarangRusak;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class DetailSuggestBarangRusak : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        private string errorMessage;

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        [Parameter]
        public string Initial { get; set; }
        [Parameter]
        public string DepartureSite { get; set; }


        [Parameter]
        public string Asal { get; set; }

        [Parameter]
        public string NomorBANYA { get; set; }

        [Parameter]
        public string SideidNya { get; set; }
        [Parameter]
        public string InitialNya { get; set; }


        private bool isLoading = true;
        public bool IsDetailSugestBarangRusakToko { get; set; } = false;

        public List<ADetailSuggestBarangRusak> BarangRusak { get; set; }
        private List<SugestBarangRusakToko> DetailDataSugestBarangRusakToko;
        public string SearchTerm { get; set; } = "";
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalItems => FilteredData.Count();
        private int totalPages => (int)Math.Ceiling((decimal)totalItems / pageSize);
        private bool showMessageModal = false;
        private string message = "";
        private bool isDataNotFoundVisible = false;
        public string token;
        private string _comment;
        private List<DetailHistoryEditBarangRusakModel> historyReject;

        public List<SugestBarangRusakToko> TempData { get; set; }  // Perubahan dari List<dynamic>
        public bool ShowPopup { get; set; }
        List<string> DataItemErr = new List<string>();

        public List<GetDetailTrackingUserModel> TrackingUser { get; set; }
        private bool SentTR = false;
        private bool isHistoryRejectPopupVisible = false;

        private bool isTambahItem = false;

        private bool isRejectPopupVisible = false;
        private bool isCancelBeritaAcaraPopupVisible = false;
        private ADetailSuggestBarangRusak currentItemForReject;


        private string reasonnyaReject;
        public List<string> FullLottableInfoList { get; set; } = new List<string>();

        public List<string> FullUOMInfoList { get; set; } = new List<string>();

        public List<string> FullWaveNumberInfoList { get; set; } = new List<string>();

        public List<string> FullShipmentIDInfoList { get; set; } = new List<string>();

        public List<string> FullIdHeaderSuggestBarangRusakInfoList { get; set; } = new List<string>();


        List<TransferRequestStatusDetailModel> TRNYA = new List<TransferRequestStatusDetailModel>();
        private bool isValid;
        List<PiditiAddItem> PiditiVendor = new List<PiditiAddItem>();

        private string ToSiteIdSelected { get; set; } = string.Empty; // Untuk menyimpan ToSiteId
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

        public class InputContainer
        {
            public string SupplierTokoSelected { get; set; } = string.Empty;
        }


        List<InputContainer> inputContainers = new List<InputContainer>();

        public string Comment
        {
            get => _comment;
            set => _comment = value;
        }


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            try
            {
                token = sessionStorage.GetItem<string>("token");

                GetDataDO(Base64Decode(DepartureSite));
                //GetDataDO(Base64Decode(NomorBANYA));
                //GetDataDO(Base64Decode(Asal));



                var suggestDetailmodel = new DataSuggestBA
                {

                    NomorBA = NomorBANYA
                };


                QueryModel<DataSuggestBA> acong = new QueryModel<DataSuggestBA>();
                acong = new QueryModel<DataSuggestBA>();
                acong.Data = new DataSuggestBA();
                acong.Data = suggestDetailmodel;
                acong.locationid = Convert.ToInt32(loginService.activeUser.location);


                isLoading = true;
                var result = await PiditiService.GetDetailSuggestBarangRusak(acong, token); ;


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
                        ItemNo = x.ItemNo,
                        Description = x.Description,
                        Lottable2 = x.Lottable2,
                        TotalQty = x.TotalQty,
                        UOM = x.UOM,
                        KeteranganBarang = x.KeteranganBarang,
                        Decision = x.Decision,
                        IdStatus = x.IdStatus
                    }).ToList();
                    if (BarangRusak.Any())
                    {
                        NomorBANYA = BarangRusak.First().NomorBA;

                        InitialNya = BarangRusak.First().Initial;

                    }
                }

                PiditiVendor.Clear();

                var updateModelGetHeaderPicklistToko = new GetItemoNoAddItem
                {
                    FromSite = Convert.ToInt32(loginService.activeUser.location),
                    Initial = InitialNya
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



            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", ex.Message);
            }


            isLoading = false;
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

                    // Ambil semua nilai Lottable yang terkait dengan ItemNo yang dipilih
                    FullLottableInfoList = selectedItems
                        .Select(x => x.Lottable)
                        .Where(l => !string.IsNullOrEmpty(l))
                        .Distinct()
                        .ToList();

                    // Jika hanya satu Lottable, simpan ke FullLottableInfo; jika lebih dari satu, biarkan FullLottableInfo kosong
                    FullLottableInfo = FullLottableInfoList.Count == 1 ? FullLottableInfoList.First() : string.Empty;

                    FullLocationInfo = ToSiteIdSelected;




                    FullUOMInfoList = selectedItems
                        .Select(x => x.UOM)
                        .Where(l => !string.IsNullOrEmpty(l))
                        .Distinct()
                        .ToList();

                    // Jika hanya satu Lottable, simpan ke FullLottableInfo; jika lebih dari satu, biarkan FullLottableInfo kosong
                    FullUOMInfo = FullUOMInfoList.Count == 1 ? FullUOMInfoList.First() : string.Empty;

                    FullUOMInfo = FullUOMInfo;



                    FullWaveNumberInfoList = selectedItems
                       .Select(x => x.WaveNumber)
                       .Where(l => !string.IsNullOrEmpty(l))
                       .Distinct()
                       .ToList();

                    // Jika hanya satu Lottable, simpan ke FullLottableInfo; jika lebih dari satu, biarkan FullLottableInfo kosong
                    FullWaveNumber = FullWaveNumberInfoList.Count == 1 ? FullWaveNumberInfoList.First() : string.Empty;

                    FullWaveNumber = FullWaveNumber;


                    FullShipmentIDInfoList = selectedItems
                      .Select(x => x.ShipmentID)
                      .Where(l => !string.IsNullOrEmpty(l))
                      .Distinct()
                      .ToList();

                    // Jika hanya satu Lottable, simpan ke FullLottableInfo; jika lebih dari satu, biarkan FullLottableInfo kosong
                    FullShipmentID = FullShipmentIDInfoList.Count == 1 ? FullShipmentIDInfoList.First() : string.Empty;

                    FullShipmentID = FullShipmentID;




                }
                else
                {
                    // Reset jika tidak ada item yang ditemukan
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
            }
            else
            {
                // Reset jika input kosong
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

            StateHasChanged(); // Perbarui UI
        }



        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        public async Task NavigateToDetailBarsak()
        {
            string tempurl = Base64Encode($"{loginService.activeUser.location};{InitialNya};{NomorBANYA};");

            NavigationManager.NavigateTo($"/DetailSuggestBA/{tempurl}");
            await OnInitializedAsync();
        }


        private async Task GetDetailSuggestBarangRusakDownload()
        {


            var downloadBarsakHistory = new DataSuggestBADownload
            {


                NomorBA = NomorBANYA



            };


            QueryModel<DataSuggestBADownload> printSuggestBarsak = new QueryModel<DataSuggestBADownload>();
            printSuggestBarsak = new QueryModel<DataSuggestBADownload>();
            printSuggestBarsak.Data = new DataSuggestBADownload();
            printSuggestBarsak.Data = downloadBarsakHistory;
            printSuggestBarsak.locationid = Convert.ToInt32(loginService.activeUser.location);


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






        private void GetDataDO(string dataURL)
        {
            try
            {
                string[] tmpVal = dataURL.Split(";");

                DepartureSite = tmpVal[0].ToString();
                Initial = tmpVal[1].ToString();
                NomorBANYA = tmpVal[2].ToString();
                Asal = tmpVal[3].ToString();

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
        public bool IsAnyItemEditing => PagedFilteredData.Any(item => item.IsEditing);




        public bool IsAnyItemValid()
        {
            return PagedFilteredData != null &&
                   PagedFilteredData.Any(item => item.IdStatus == 17 || item.IdStatus == 2 || item.IdStatus == 4);
        }


        public bool IsAnyItemValidApprovedSuggest()
        {
            return PagedFilteredData != null && PagedFilteredData.Any(item => item.IdStatus == 16);
        }




        public bool IsAnyItemValidResult()
        {
            return PagedFilteredData != null && PagedFilteredData.Any(item => item.IdStatus == 2);
        }

        public bool IsAnyItemApproved()
        {
            return PagedFilteredData != null && PagedFilteredData.Any(item => item.IdStatus == 17);
        }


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
                var result = await PiditiService.GetDetailTrackingUser(acong, token);
                if (result.isSuccess)
                {
                    TrackingUser = result.Data ?? new List<GetDetailTrackingUserModel>();
                    SentTR = true;

                    // Loop melalui TrackingUser dan ambil NoBA yang OriginalTRNo-nya kosong
                    foreach (var user in TrackingUser)
                    {
                        if (string.IsNullOrEmpty(user.OriginalTRNo))
                        {
                            noBAsToCheck.Add(user.NoBA);
                        }
                    }

                    // Hanya jika ada NoBA yang OriginalTRNo-nya kosong
                    if (noBAsToCheck.Any())
                    {
                        // Buat request dengan NoBA yang sudah dikumpulkan
                        var requestReportingService = new GetReportingService
                        {
                            FromSideId = Convert.ToInt32(loginService.activeUser.location),
                            ToSideID = TrackingUser.FirstOrDefault()?.store,
                            NoBA = string.Join(",", noBAsToCheck),
                            Category = "Category:isNull=True",
                            Date = TrackingUser.FirstOrDefault()?.AuditDateTime.ToString("yyyy-MM-dd")

                        };

                        var acongRequestReportingService = new QueryModel<GetReportingService>
                        {
                            Data = requestReportingService,
                            userEmail = loginService.activeUser.userName.ToString(),
                            locationid = Convert.ToInt32(loginService.activeUser.location)
                        };

                        // Jalankan RequestReportingServiceTransferRequest untuk NoBA yang belum ada OriginalTRNo
                        var resultRequestReportingService = await PiditiService.RequestReportingServiceTransferRequest(acongRequestReportingService, token);

                        if (resultRequestReportingService.isSuccess)
                        {
                            // Reload halaman dan update data TrackingUser
                            SentTR = false; // Hide the SentTR section
                            await Task.Delay(500); // Optional delay for better UX during reload
                            await OnInitializedAsync(); // Reload the data

                            // After reload, display SentTR section again
                            SentTR = true;

                            // Dapatkan kembali data TrackingUser setelah reload
                            var acongdatanya = new QueryModel<GetDetailTRDC>
                            {
                                Data = updateModelGetHeaderPicklistToko,
                                locationid = Convert.ToInt32(loginService.activeUser.location)
                            };

                            var datanya = await PiditiService.GetDetailTrackingUser(acongdatanya, token);
                            if (datanya.isSuccess)
                            {
                                TrackingUser = datanya.Data ?? new List<GetDetailTrackingUserModel>();

                                // Cek kembali apakah ada OriginalTRNo yang masih kosong setelah reload
                                noBAsToCheck.Clear(); // Reset daftar NoBA
                                foreach (var user in TrackingUser)
                                {
                                    if (string.IsNullOrEmpty(user.OriginalTRNo))
                                    {
                                        noBAsToCheck.Add(user.NoBA);
                                    }
                                }

                                // Jika masih ada yang kosong, lakukan pengecekan ulang
                                if (noBAsToCheck.Any())
                                {
                                    var resultRequestCheck = await PiditiService.RequestReportingServiceTransferRequest(acongRequestReportingService, token);
                                    if (resultRequestCheck.isSuccess)
                                    {
                                        // Reload ulang jika masih ada item yang belum terisi
                                        SentTR = false;
                                        await Task.Delay(500);
                                        await OnInitializedAsync();
                                        SentTR = true;
                                    }
                                }
                            }
                        }
                        else
                        {
                            SentTR = true; // Tampilkan lagi SentTR jika request gagal
                        }
                    }

                    if (result.Data == null)
                    {
                        isDataNotFoundVisible = true;
                    }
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



        private async Task openPopUpEdit()
        {

            isTambahItem = true;
        }


        private async Task openPopUpEditItem()
        {

            IsDetailPopupVisible = true;
        }

        private async Task ViewHistoryEditBarangRusak()
        {
            isLoading = true;
            var getDataDetailHistoryEdit = new GetDetailHistoryEdit
            {
                NoBA = NomorBANYA,
                Initial = InitialNya
            };

            QueryModel<GetDetailHistoryEdit> acong = new QueryModel<GetDetailHistoryEdit>();
            acong = new QueryModel<GetDetailHistoryEdit>();
            acong.Data = new GetDetailHistoryEdit();
            acong.Data = getDataDetailHistoryEdit;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            var result = await PiditiService.GetDetailHistoryEditBarangRusak(acong, token);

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

                QueryModel<GetDetailHistoryEdit> acong = new QueryModel<GetDetailHistoryEdit>();
                acong = new QueryModel<GetDetailHistoryEdit>();
                acong.Data = new GetDetailHistoryEdit();
                acong.Data = ParameterSentRevisiBarangRusak;
                acong.userEmail = loginService.activeUser.userName.ToString();
                acong.locationid = Convert.ToInt32(loginService.activeUser.location);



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
            // Cari item berdasarkan IdDetailSuggestBarangRusak untuk menampilkan detail di popup
            currentItemForReject = BarangRusak.FirstOrDefault(item => item.IdDetailSuggestBarangRusak == iddetailsuggest);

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

            QueryModel<GetDetailSuggestBarangBermasalahPerItem> acongCancelBarangRusaak = new QueryModel<GetDetailSuggestBarangBermasalahPerItem>();
            acongCancelBarangRusaak.Data = ParameterSentRevisiBarangRusak;
            acongCancelBarangRusaak.userEmail = loginService.activeUser.userName.ToString();
            acongCancelBarangRusaak.locationid = Convert.ToInt32(loginService.activeUser.location);

            var result = await PiditiService.CancelBarangRusakGetData(acongCancelBarangRusaak, token);

            if (result.isSuccess)
            {
                isRejectPopupVisible = true;
                await OnInitializedAsync();  // Refresh the data if necessary
            }
            else
            {
                isRejectPopupVisible = true;
                message = "Error occurred: " + result.ErrorMessage;
                showMessageModal = true;
            }

            StateHasChanged(); // Memastikan UI diperbarui setelah perubahan
        }

        private async Task ShowBarangRusak()
        {
            isLoading = true; // Menambahkan ini untuk menampilkan progress bar


            var suggestmodel = new DataByBarangRusakTokoSuggest
            {

                Initial = InitialNya
            };


            QueryModel<DataByBarangRusakTokoSuggest> acong = new QueryModel<DataByBarangRusakTokoSuggest>();
            acong = new QueryModel<DataByBarangRusakTokoSuggest>();
            acong.Data = new DataByBarangRusakTokoSuggest();
            acong.Data = suggestmodel;
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            isLoading = true;
            var result = await PiditiService.GetDataSugestBarangRusakToko(acong, token); ;

            if (result.isSuccess)
            {
                DetailDataSugestBarangRusakToko = result.Data
                    .OrderBy(x => x.Lottable2)  // Menambahkan pengurutan berdasarkan ItemNo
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

            isLoading = false; // Menambahkan ini untuk menonaktifkan progress bar
        }

        private void SelectData(ChangeEventArgs e, ADetailSuggestBarangRusak item)
        {
            try
            {
                item.Decisionbaru = e.Value.ToString();


            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();
        }




        private void SelectDataEditDecision(ChangeEventArgs e, ADetailSuggestBarangRusak item)
        {
            try
            {
                // Mengupdate nilai Decisionbaru berdasarkan pilihan pengguna
                item.Decisionbaru = e.Value.ToString();
            }
            catch (Exception ex)
            {
                // Log atau tangani exception jika diperlukan
                Console.WriteLine(ex.Message);
            }

            // Memperbarui UI setelah perubahan dilakukan
            StateHasChanged();
        }


        private void ToggleEditMode(ADetailSuggestBarangRusak item)
        {
            item.IsEditing = !item.IsEditing; // Toggle between editing mode on/off
            StateHasChanged(); // Refresh UI
        }

        private void CancelEdit(ADetailSuggestBarangRusak item)
        {
            item.IsEditing = false; // Exit editing mode
                                    // Optionally, reset any changes made during editing here
            StateHasChanged();
        }




        private void ConfirmEdit(ADetailSuggestBarangRusak item)
        {
            // Save the changes to the item here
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
                InsertDetailSuggestBarangRusak detailItem = new InsertDetailSuggestBarangRusak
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
                };

                details.Add(detailItem);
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

            QueryModel<HeaderDetailSuggestBarangRusakInsert> acong = new QueryModel<HeaderDetailSuggestBarangRusakInsert>
            {
                Data = data,
                userEmail = loginService.activeUser.userName.ToString(),
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var result = await PiditiService.InsertSugestBarangRusakToko(token, acong);
            string msg = result.Data.message.ToString();

            if (DataItemErr.Count() == 0)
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
                    var decision = item.Decision;  // Menggunakan nilai aktual dari input pengguna
                    var qty = item.BARANGBERMASALAH;

                    var description = item.KeteranganBarang;

                    switch (description)
                    {
                        case "BARANG CACAT":
                            if (decision == "Tolak")

                                if (qty < 0)
                                    suggestResult.BARANGBERMASALAH -= qty;
                                else if (qty > 0)
                                    suggestResult.BARANGBERMASALAH -= qty;


                            break;

                        case "BARANG RUSAK":
                            if (decision == "Tolak")

                                if (qty < 0)
                                    suggestResult.BARANGBERMASALAH -= qty;
                                else if (qty > 0)
                                    suggestResult.BARANGBERMASALAH -= qty;


                            break;





                        case "BARANG CACAT, BEDA SERI":
                            if (decision == "Tolak")

                                if (qty < 0)
                                    suggestResult.BARANGBERMASALAH -= qty;
                                else if (qty > 0)
                                    suggestResult.BARANGBERMASALAH -= qty;

                            //else if (qty > 0)  // Jika qty positif dan keputusan bukan "Terima", mengurangi jumlah
                            //    suggestResult.TotalQty -= qty;
                            break;



                        case "BARANG RUSAK, BEDA SERI":
                            if (decision == "Tolak")

                                if (qty < 0)
                                    suggestResult.BARANGBERMASALAH -= qty;
                                else if (qty > 0)
                                    suggestResult.BARANGBERMASALAH -= qty;

                            //else if (qty > 0)  // Jika qty positif dan keputusan bukan "Terima", mengurangi jumlah
                            //    suggestResult.TotalQty -= qty;
                            break;






                        case "BARANG NORMAL":
                            if (decision == "Terima")

                                if (qty < 0)
                                    suggestResult.BARANGBERMASALAH += qty;
                                else if (qty > 0)
                                    suggestResult.BARANGBERMASALAH += qty;

                            //else if (qty > 0)  // Jika qty positif dan keputusan bukan "Terima", mengurangi jumlah
                            //    suggestResult.TotalQty -= qty;
                            break;

                        case "BARANG NORMAL, BEDA SERI":
                            if (decision == "Tolak")

                                if (qty < 0)
                                    suggestResult.BARANGBERMASALAH -= qty;
                                else if (qty > 0)
                                    suggestResult.BARANGBERMASALAH -= qty;


                            break;

                        case "TIDAK ADA":
                            if (decision == "Terima")  // Memproses hanya jika keputusan adalah "Terima"

                                if (qty < 0)
                                    suggestResult.BARANGBERMASALAH += qty;  // Mengurangi jumlah karena qty negatif
                                else if (qty > 0)
                                    suggestResult.BARANGBERMASALAH += qty;  // Menambah jumlah jika qty positif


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



        public async Task SubmiteEditBarangRusak(string IdDetailSuggestBarangRusak, string itemno, int TotalQtySetelahEdit, int QuantityLama, string lottable, string decisionlama, string decisionbaru)
        {
            try
            {
                // Cek apakah Comment kosong atau null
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

                QueryModel<InsertHeaderEditBarangRusakModel> acongEditBarangRusak = new QueryModel<InsertHeaderEditBarangRusakModel>();
                acongEditBarangRusak = new QueryModel<InsertHeaderEditBarangRusakModel>();
                acongEditBarangRusak.Data = new InsertHeaderEditBarangRusakModel();
                acongEditBarangRusak.Data = updateModel;

                acongEditBarangRusak.userEmail = loginService.activeUser.userName.ToString();

                var result = await PiditiService.InsertHeaderDetailEditBarangRusak(token, acongEditBarangRusak);

                string msg = result.Data.message.ToString();
                string[] valuedata = msg.Split(";");

                if (!DataItemErr.Any())
                {
                    await JSRuntime.InvokeVoidAsync("alert", "Berhasil");
                    Comment = string.Empty;
                    await OnInitializedAsync();
                    IsDetailPopupVisible = false;

                    TotalQtySetelahEdit = QuantityLama;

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

                QueryModel<InsertHeaderEditBarangRusakModel> acongEditBarangRusak = new QueryModel<InsertHeaderEditBarangRusakModel>();
                acongEditBarangRusak = new QueryModel<InsertHeaderEditBarangRusakModel>();
                acongEditBarangRusak.Data = new InsertHeaderEditBarangRusakModel();
                acongEditBarangRusak.Data = updateModel;

                acongEditBarangRusak.userEmail = loginService.activeUser.userName.ToString();



                var result = await PiditiService.InsertEditBarangBermasalahReject(token, acongEditBarangRusak);

                string msg = result.Data.message.ToString();

                string[] valuedata = msg.Split(";");



                if (!DataItemErr.Any())
                {
                    await JSRuntime.InvokeVoidAsync("alert", "Behasil");
                    Comment = string.Empty;
                    await OnInitializedAsync();
                    isRejectPopupVisible = false;
                    TotalQtySetelahEdit = QuantityLama;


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

            // Reset semua input dalam inputContainers
            foreach (var container in inputContainers)
            {
                container.SupplierTokoSelected = string.Empty;
            }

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

                QueryModel<InsertAddItemBarangRusakToko> acongEditBarangRusak = new QueryModel<InsertAddItemBarangRusakToko>
                {
                    Data = updateModel,
                    userEmail = loginService.activeUser.userName.ToString(),
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                var result = await PiditiService.InsertAddItemBarangRusak(token, acongEditBarangRusak);
                string msg = result.Data.message.ToString();
                string[] valuedata = msg.Split(";");

                if (!DataItemErr.Any())
                {
                    await JSRuntime.InvokeVoidAsync("alert", "Behasil");
                    isTambahItem = false;

                    // Reset semua input dalam inputContainers
                    foreach (var container in inputContainers)
                    {
                        container.SupplierTokoSelected = string.Empty;
                    }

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
            selectedItems.Clear(); // Pastikan hanya satu item yang aktif
            selectedItems.Add(item); // Tambahkan item yang dipilih ke daftar
            StateHasChanged(); // Perbarui UI
        }

        private async Task OpenPopUpCancelBA()
        {
            isCancelBeritaAcaraPopupVisible = true;
        }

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

                QueryModel<CancelBeritaAcara> acong = new QueryModel<CancelBeritaAcara>();
                acong = new QueryModel<CancelBeritaAcara>();
                acong.Data = new CancelBeritaAcara();
                acong.Data = updateModel;
                acong.locationid = Convert.ToInt32(loginService.activeUser.location);
                acong.userEmail = loginService.activeUser.userName.ToString();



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

        }
}