using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Generic;
using System.Threading.Tasks;
using SupplyChainApplication.Client.Services.PiditiServices;
using System.Linq;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.DbModel;
using Microsoft.IdentityModel.Tokens;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class ReconsileToko : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }


        [Parameter]
        public string ToSiteId { get; set; }

        [Parameter]
        public string WaveNumbers { get; set; }

        [Parameter]
        public string Initial { get; set; }

        [Parameter]
        public string NoKoli { get; set; }


        private string IdStatus;

        private string reason; // Untuk menyimpan edited QTY

        private bool isLoading = true;
        private bool isEditStatusPopupVisible = false;
        private List<HistoryRejectPicklistModel> historyReject;
        public List<ReconciledTokoHeader> ReconciledTokoHeaders { get; set; }
        private string SearchTerms { get; set; } = "";
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalItems => FilteredData.Count();
        private int totalPages => (int)Math.Ceiling((decimal)totalItems / pageSize);
        public bool IsDetailPopupVisible { get; set; } = false;
        private int selectedIdDetailPicklist;
        private List<DataByInitialAndItemNo> DetailData { get; set; } = new List<DataByInitialAndItemNo>();

        public List<DetailData> DetailDataDC { get; set; } = new List<DetailData>();
        private List<ReconciledTokoHeader> selectedItems = new List<ReconciledTokoHeader>();
        private ReconciledTokoHeader currentItemForEdit;
        private bool showMessageModal = false;
        private bool isHistoryRejectPopupVisible = false;

        private string message = "";
        private bool isDataNotFoundVisible = false;

        private bool IsDetailPopupVisibleDC = false;
        private string SelectedNoKoli { get; set; }
        public List<DataNoKoli> DataNoKoliItems { get; set; } = new List<DataNoKoli>();

        public string token;

        private bool isRejectApprove = false;
        private bool isModalVisible = false;
        private List<SugestBarangRusakToko> DetailDataSugestBarangRusakToko;
        public List<SugestBarangRusakToko> TempData { get; set; }  // Perubahan dari List<dynamic>
        public bool ShowPopup { get; set; }
        List<string> DataItemErr = new List<string>();
        public bool IsDetailSugestBarangRusakToko { get; set; } = false;
        private bool IsDetailSugestBarangRusakTokoPerItem = false;
        public Dictionary<string, bool> EditStatus { get; set; } = new Dictionary<string, bool>();
        public Dictionary<int, string> ItemEditValues { get; set; } = new Dictionary<int, string>();

        private string tempSortField { get; set; }
        private string tempSortOrder { get; set; }

        private string selectedSortField { get; set; }
        private string selectedSortOrder { get; set; }
        private string idstatusheader;






        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            isLoading = true;

            GetDataDO(Base64Decode(ToSiteId));
            GetDataDO(Base64Decode(idstatusheader));

            var updateModelGetHeaderPicklistToko = new ReconciledTokoGet
            {
                Initial = Initial
            };


            QueryModel<ReconciledTokoGet> acong = new QueryModel<ReconciledTokoGet>();
            acong = new QueryModel<ReconciledTokoGet>();
            acong.Data = new ReconciledTokoGet();
            acong.Data = updateModelGetHeaderPicklistToko;
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);

            var result = await PiditiService.GetReconciledTokoHeader(acong, token);
            if (result.isSuccess)
            {
                ReconciledTokoHeaders = result.Data;
                IdStatus = ReconciledTokoHeaders.First().IdStatus;

            }

            var GetNoKoliModel = new DataNoKoliModel
            {
                Initial = Initial
            };

            QueryModel<DataNoKoliModel> acongs = new QueryModel<DataNoKoliModel>();
            acongs = new QueryModel<DataNoKoliModel>();
            acongs.Data = new DataNoKoliModel();
            acongs.Data = GetNoKoliModel;
            acongs.locationid = Convert.ToInt32(loginService.activeUser.location);
            var noKoliResult = await PiditiService.GetDataIdApproved(acongs, token);



            if (noKoliResult.isSuccess)
            {
                DataNoKoliItems = noKoliResult.Data;

                if (ReconciledTokoHeaders.Any())
                {
                    IdStatus = ReconciledTokoHeaders.First().IdStatus;



                }

            }


            isLoading = false;


        }





        private bool CanApproveButton()
        {
            if (ReconciledTokoHeaders == null || !ReconciledTokoHeaders.Any())
            {
                return false;
            }

            var statuses = ReconciledTokoHeaders.Select(item => item.IdStatus).Distinct();

            // Jika ada ID Status 4, enable tombol (termasuk jika ada 3 sekalipun)
            if (statuses.Contains("4"))
            {
                return true;
            }

            // Jika tidak ada ID Status 4 tetapi ada 3 saja, disable tombol
            if (statuses.Contains("3") && !statuses.Contains("4"))
            {
                return false;
            }

            // Default: disable tombol jika tidak ada 4 atau 3
            return false;
        }


        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        public async Task NavigateToDetailBarsak()
        {
            string tempurl = Base64Encode($"{loginService.activeUser.location};{Initial};{Initial};{idstatusheader}");

            NavigationManager.NavigateTo($"/ReconsileToko/{tempurl}");
            await OnInitializedAsync();
        }



        //public bool IsAnyItemValid()
        //{
        //    return ReconciledTokoHeaders != null && ReconciledTokoHeaders.Any(item => item.IdStatusApproved == 3 || item.IdStatusApproved == 1);
        //}




        //public bool IsAnyItemValidApprovedSuggest()
        //{
        //    return ReconciledTokoHeaders != null && ReconciledTokoHeaders.Any(item => item.IdStatusApproved == 1);
        //}

        private void NextPage() => currentPage = currentPage < totalPages ? currentPage + 1 : currentPage;
        private void PrevPage() => currentPage = currentPage > 1 ? currentPage - 1 : currentPage;
        private bool CanNext => currentPage < totalPages;
        private bool CanPrev => currentPage > 1;

        private string GetRowStyle(ReconciledTokoHeader item)
        {
            if (item.Diferent < 0) return "background-color: #ffeb3b;";
            if (item.StatusName == "Cancel Toko" || item.StatusName == "Cancel DC")
            {
                return "background-color: #964B00; color: white;";
            }
            else if (item.AdjustedQtyPicklist == 0 || item.Diferent < 0)
            {
                return "background-color: #ff0000; color: white;";
            }
            else if (item.StatusName == "Open")
            {
                return "background-color: #00ffff; color: black;";
            }
            else if (item.AdjustedQtyPicklist < item.OriginalTotalQtyPicklist && item.Diferent == 0)
            {
                return "background-color: #ff0000; color: white;";
            }
            else if (item.Diferent > 0)
            {
                return "background-color: #00ff00; color: black;";
            }

            if (item.Diferent == 0) return "background-color: transparent; color: black;";
            return "background-color: transparent;";
        }

        private void HandleCheckboxChange(ReconciledTokoHeader item)
        {
            selectedItems.Clear(); // Kosongkan list
            selectedItems.Add(item); // Tambahkan item baru ke list
        }



        private async Task ShowBarangRusak()
        {
            isLoading = true; // Menambahkan ini untuk menampilkan progress bar


            var suggestmodel = new DataByBarangRusakTokoSuggest
            {

                Initial = Initial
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

                        Decision = (x.KeteranganBarang == "BARANG NORMAL" && x.BARANGBERMASALAH < 0) ? "Tolak" : "Terima"
                    }).ToList();

                IsDetailSugestBarangRusakToko = true;
            }

            isLoading = false; // Menambahkan ini untuk menonaktifkan progress bar
        }



        //private Dictionary<string, object> GetAttributes(SugestBarangRusakToko item)
        //{
        //    var attributes = new Dictionary<string, object>();
        //    if (item.KeteranganBarang == "BARANG NORMAL" && item.BARANGBERMASALAH < 0 || item.KeteranganBarang == "BARANG CACAT")
        //    {
        //        attributes.Add("disabled", "disabled");

        //    }
        //    return attributes;
        //}


        private Dictionary<string, object> GetAttributes(SugestBarangRusakToko item)
        {
            var attributes = new Dictionary<string, object>();

            // Ambil semua item dengan ItemNo dan Lottable2 yang sama
            var itemsWithSameItemNo = DetailDataSugestBarangRusakToko
                .Where(x => x.ItemNo == item.ItemNo && x.Lottable2 == item.Lottable2)
                .ToList();

            var countCacat = itemsWithSameItemNo.Count(x => x.KeteranganBarang == "BARANG CACAT");

            // **Tambahan**: Jika barang cacat, selalu di-enable (tidak di-disable).
            // Supaya konsisten, kita skip semua logic disable kalau KeteranganBarang == "BARANG CACAT".
            if (item.KeteranganBarang == "BARANG CACAT")
            {
                // Tidak melakukan apa-apa (tidak ada "disabled"),
                // langsung return attributes (yang kosong).
                return attributes;
            }

            // EXISTING CODE YANG SUDAH ADA SEBELUMNYA:
            if (countCacat > 1 && item.KeteranganBarang == "BARANG CACAT")
            {
                // Dulu men-disable bila banyak cacat, sekarang sudah ter-bypass di atas
                // (tetap dibiarkan, tapi tidak akan terpanggil karena kita sudah return lebih dulu).
                attributes.Add("disabled", "disabled");
            }

            if (itemsWithSameItemNo.Count > 1)
            {
                if (itemsWithSameItemNo.Any(x => x.KeteranganBarang == "BARANG NORMAL" && x.BARANGBERMASALAH > 0) &&
                    (itemsWithSameItemNo.Any(x => x.KeteranganBarang == "BARANG NORMAL, BEDA SERI") ||
                     itemsWithSameItemNo.Any(x => x.KeteranganBarang == "BARANG CACAT, BEDA SERI") ||
                     itemsWithSameItemNo.Any(x => x.KeteranganBarang == "BARANG RUSAK, BEDA SERI") ||
                     itemsWithSameItemNo.Any(x => x.KeteranganBarang == "BARANG CACAT") ||
                     itemsWithSameItemNo.Any(x => x.KeteranganBarang == "BARANG RUSAK")))
                {
                    //if (item.KeteranganBarang == "BARANG NORMAL" && item.BARANGBERMASALAH > 0)
                    //{
                    //    attributes.Add("disabled", "disabled");
                    //}
                }

                // Additional check to disable if item.BARANGBERMASALAH < 0
                if (itemsWithSameItemNo.Any(x => x.KeteranganBarang == "BARANG NORMAL, BEDA SERI") ||
                    itemsWithSameItemNo.Any(x => x.KeteranganBarang == "BARANG CACAT, BEDA SERI") ||
                    itemsWithSameItemNo.Any(x => x.KeteranganBarang == "BARANG RUSAK, BEDA SERI") ||
                    itemsWithSameItemNo.Any(x => x.KeteranganBarang == "BARANG CACAT") ||
                    itemsWithSameItemNo.Any(x => x.KeteranganBarang == "BARANG RUSAK"))
                {
                    if (item.BARANGBERMASALAH < 0)
                    {
                        attributes.Add("disabled", "disabled");
                    }
                }
            }
            else
            {
                // Semula: jika (BARANG NORMAL KURANG) ATAU (BARANG CACAT) => disable
                // Karena sekarang "BARANG CACAT" harus selalu enable, kita hanya disable jika BARANG NORMAL KURANG.
                if (item.KeteranganBarang == "BARANG NORMAL" && item.BARANGBERMASALAH < 0)
                {
                    attributes.Add("disabled", "disabled");
                }
            }

            return attributes;
        }







        void HandleInputChange(int idItem, string newValue)
        {
            if (ItemEditValues.ContainsKey(idItem))
            {
                ItemEditValues[idItem] = newValue;
            }
            else
            {
                ItemEditValues.Add(idItem, newValue);
            }
        }


        async void SaveEdit(string idItem)
        {


            if (!int.TryParse(idItem, out int itemId))
            {
                // Handle konversi idItem gagal
                return;
            }

            if (!ItemEditValues.TryGetValue(itemId, out var newItemName))
            {
                // Handle tidak ada nilai baru
                return;
            }

            var editItemData = new EditItemName
            {
                IdItem = itemId,
                NewItemName = newItemName,
                AuditUsername = loginService.activeUser.userName.ToString()

            };




            QueryModel<EditItemName> queryData = new QueryModel<EditItemName>();
            queryData = new QueryModel<EditItemName>();
            queryData.Data = new EditItemName();
            queryData.Data = editItemData;
            queryData.locationid = Convert.ToInt32(loginService.activeUser.location);

            // Dapatkan token dari sesi atau storage


            var result = await PiditiService.UpdateShipmentIDToko(token, queryData);

            if (result.isSuccess)
            {
                // Proses berhasil, update UI atau tampilkan pesan sukses
                EditStatus[idItem] = false;
                ItemEditValues.Clear();
                await OnInitializedAsync();
            }
            else
            {

            }

            //await OnInitializedAsync();
        }

        void CancelEdit(string idItem)
        {
            if (EditStatus.ContainsKey(idItem))
            {
                EditStatus[idItem] = false;
            }
            StateHasChanged(); // Untuk memicu UI update
        }
        void EnableEdit(string IdDetailPicklist)
        {
            if (EditStatus.ContainsKey(IdDetailPicklist))
            {
                EditStatus[IdDetailPicklist] = true;
            }
            else
            {
                EditStatus.Add(IdDetailPicklist, true);
            }
            StateHasChanged(); // Untuk memicu UI update
        }

        private void SelectData(ChangeEventArgs e, SugestBarangRusakToko item)
        {
            try
            {
                item.Decision = e.Value.ToString();


            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();
        }

        public async Task<bool> ViewDetailBarangBermasalahPerItem(string itemno, string lottable2)
        {


            var updateModel = new DataByBarangRusakTokoPeritem
            {

                ItemNo = itemno,
                Initial = Initial,
                Lottable2 = lottable2

            };


            QueryModel<DataByBarangRusakTokoPeritem> acong = new QueryModel<DataByBarangRusakTokoPeritem>();
            acong = new QueryModel<DataByBarangRusakTokoPeritem>();
            acong.Data = new DataByBarangRusakTokoPeritem();
            acong.Data = updateModel;
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            isLoading = true;
            var result = await PiditiService.SugestBarangRusakTokoPerItem(acong, token);


            if (result.isSuccess)
            {
                DetailDataSugestBarangRusakToko = result.Data.Select(x => new SugestBarangRusakToko()
                {

                    Initial = x.Initial,
                    WaveNumber = x.WaveNumber,
                    ShipmentId = x.ShipmentId,
                    ItemNo = x.ItemNo,
                    Description = x.Description,
                    Lottable2 = x.Lottable2,
                    BARANGBERMASALAH = x.BARANGBERMASALAH,
                    UOM = x.UOM,
                    KeteranganBarang = x.KeteranganBarang

                }).ToList();

                IsDetailSugestBarangRusakTokoPerItem = true;

                isLoading = false;


            }
            return false;

        }



        internal string Base64Decode(string base64EncodedData)
        {
            if (string.IsNullOrEmpty(base64EncodedData))
            {
                Console.WriteLine("Base64 string is null or empty.");
                return string.Empty; // atau handle sesuai kebutuhan
            }

            // Bersihkan string dari karakter yang mungkin menyebabkan masalah saat dekode
            string cleanBase64String = base64EncodedData.Trim() // Menghapus spasi di awal dan akhir
                                             .Replace(" ", "+"); // Ganti spasi dengan +, karena spasi bisa jadi hasil dari encoding URL

            // Coba dekode, dan tangani kesalahan yang mungkin terjadi
            try
            {
                var base64EncodedBytes = Convert.FromBase64String(cleanBase64String);
                return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Error decoding Base64 string: {ex.Message}");
                return null; // Atau kembalikan nilai default yang sesuai
            }
        }
        private bool CheckAllItemsBalanced()
        {
            if (ReconciledTokoHeaders == null) return false;
            return ReconciledTokoHeaders.All(item => item.IsBalanced);
        }

        private bool AnyItemApproved()
        {
            return ReconciledTokoHeaders != null && ReconciledTokoHeaders.Any(item => item.StatusName == "Approved Toko");
        }


        private void ConfirmSelected()
        {
            isRejectApprove = true;
            isModalVisible = true;

            StateHasChanged();
        }


        //Baru Ditambahkan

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
                            {
                                if (qty > 0)
                                    suggestResult.BARANGBERMASALAH += qty;
                            }
                            else if (decision == "Tolak")
                            {
                                if (qty < 0)
                                    suggestResult.BARANGBERMASALAH += qty;
                            }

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


                                if (qty > 0)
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



        //public bool IsAnyItemValid()
        //{
        //    //return BarangRusak != null && BarangRusak.Any(item => item.IdStatus == 4);
        //}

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

            await SubmitData(data);


            //var headerInsertBarangRusakToko = new InsertHeaderSuggestBarangRusak
            //{
            //    ToSiteId = Convert.ToInt32(loginService.activeUser.location),
            //    Initial = DetailDataSugestBarangRusakToko.FirstOrDefault()?.Initial
            //};

            //List<InsertDetailBarangRusakToko> detailInsertBarangRusakToko = new List<InsertDetailBarangRusakToko>();

            //foreach (var item in TempData)
            //{
            //    InsertDetailBarangRusakToko detailBarangRusakToko = new InsertDetailBarangRusakToko
            //    {
            //        WaveNumber = item.WaveNumber,
            //        ShipmentId = item.ShipmentId,
            //        ItemNo = item.ItemNo,
            //        Description = item.Description,
            //        Lottable2 = item.Lottable2,
            //        TotalQty = Convert.ToDecimal(item.BARANGBERMASALAH)
            //    };

            //    detailInsertBarangRusakToko.Add(detailBarangRusakToko);
            //}

            //var datadetailBarangRusakToko = new HeaderDetailBarangRusakTokoInsert
            //{
            //    HeaderSuggestBarangRusakToko = headerInsertBarangRusakToko,
            //    DetailSuggestBarangRusakToko = detailInsertBarangRusakToko
            //};

            //await SubmitDatadetailBarangRusakToko(datadetailBarangRusakToko);
            StateHasChanged();
        }

        private async Task SubmitData(HeaderDetailSuggestBarangRusakInsert data)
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

        //private async Task SubmitDatadetailBarangRusakToko(HeaderDetailBarangRusakTokoInsert datadetailBarangRusakToko)
        //{

        //    QueryModel<HeaderDetailBarangRusakTokoInsert> acongBarangRusakToko = new QueryModel<HeaderDetailBarangRusakTokoInsert>
        //    {
        //        Data = datadetailBarangRusakToko,
        //        userEmail = loginService.activeUser.userName.ToString(),
        //        locationid = Convert.ToInt32(loginService.activeUser.location)
        //    };

        //    var result = await PiditiService.InsertBarangRusakToko(token, acongBarangRusakToko);
        //    string msg = result.Data.message.ToString();


        //}








        public async Task SaveEditApproved()
        {

            var updateModel = new AllApprovedModelcs
            {



                Initial = Initial
            };



            QueryModel<AllApprovedModelcs> acong = new QueryModel<AllApprovedModelcs>();
            acong = new QueryModel<AllApprovedModelcs>();
            acong.Data = new AllApprovedModelcs();
            acong.Data = updateModel;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            var queryModel = acong;
            var result = await PiditiService.UpdateApprovedStatusToko(token, queryModel);

            if (result.isSuccess)
            {
                isModalVisible = false;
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

        private void GetDataDO(string dataURL)
        {
            try
            {
                string[] tmpVal = dataURL.Split(";");

                ToSiteId = tmpVal[0].ToString();
                Initial = tmpVal[1].ToString();

                idstatusheader = tmpVal[2].ToString();

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }


        private IEnumerable<ReconciledTokoHeader> FilteredData => ReconciledTokoHeaders?
   .Where(item =>
       item.WaveNumber?.Contains(SearchTerms, StringComparison.OrdinalIgnoreCase) == true
       || item.ItemNo?.Contains(SearchTerms, StringComparison.OrdinalIgnoreCase) == true
       || item.Description?.Contains(SearchTerms, StringComparison.OrdinalIgnoreCase) == true
       || item.InternalShipmentNumber?.Contains(SearchTerms, StringComparison.OrdinalIgnoreCase) == true
       || item.Lottable2?.Contains(SearchTerms, StringComparison.OrdinalIgnoreCase) == true
       || item.UOM?.Contains(SearchTerms, StringComparison.OrdinalIgnoreCase) == true);

        private IEnumerable<ReconciledTokoHeader> PagedFilteredData => FilteredData
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize);




        public bool AllItemsAdjustedQtyPicklistZero()
        {
            if (ReconciledTokoHeaders == null) return false;
            return ReconciledTokoHeaders.All(item => item.AdjustedQtyPicklist == 0) && !ReconciledTokoHeaders.Any(item => item.AdjustedQtyPicklist < 0);
        }

        public async Task UpdateSingleDetailData(DataByInitialAndItemNo detailData)
        {
            var updateModel = new UpdateRejectDetailDataTokoStatus
            {
                IdDetailDataToko = (int)detailData.IdDetailDataToko,
                Initial = detailData.Initial.ToString(),
                ItemNo = detailData.ItemNo.ToString(),
            };

            QueryModel<UpdateRejectDetailDataTokoStatus> acong = new QueryModel<UpdateRejectDetailDataTokoStatus>();
            acong = new QueryModel<UpdateRejectDetailDataTokoStatus>();
            acong.Data = new UpdateRejectDetailDataTokoStatus();
            acong.Data = updateModel;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            var result = await PiditiService.UpdateRejectDetailDataTokoStatus(token, acong);

            if (result.isSuccess)
            {
                IsDetailPopupVisible = false;
                message = "Data successfully updated.";
                showMessageModal = true;
                await OnInitializedAsync();

            }
            else
            {
                IsDetailPopupVisible = false;
                message = "Error occurred: " + result.ErrorMessage;
                showMessageModal = true;
            }
        }
        public async Task ViewSelectedDetails()
        {
            isLoading = true;
            DetailData.Clear();
            bool isDataFound = false;


            foreach (var item in selectedItems)
            {
                string waveNumberDecimal = item.Initial.ToString();

                DataByInitialAndItemNo detailData = new DataByInitialAndItemNo();
                detailData.ItemNo = item.ItemNo.ToString();
                detailData.Initial = item.Initial.ToString();
                detailData.Lottable2 = item.Lottable2.ToString();


                var dataFound = await ViewDetail(detailData);
                if (dataFound)
                {
                    isDataFound = true;
                }
            }

            if (isDataFound)
            {
                IsDetailPopupVisible = true;
            }
            else
            {
                isDataNotFoundVisible = true;
            }
            isLoading = false;
        }



        public async Task<bool> ViewDetail(DataByInitialAndItemNo detailData)
        {


            var updateModel = new DataByInitialAndItemNoModel
            {

                ItemNo = detailData.ItemNo.ToString(),
                Initial = detailData.Initial.ToString(),
                Lottable2 = detailData.Lottable2.ToString(),
            };


            QueryModel<DataByInitialAndItemNoModel> acong = new QueryModel<DataByInitialAndItemNoModel>();
            acong = new QueryModel<DataByInitialAndItemNoModel>();
            acong.Data = new DataByInitialAndItemNoModel();
            acong.Data = updateModel;
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            var result = await PiditiService.GetDataByInitialAndItemNo(acong, token);


            if (result.isSuccess && result.Data != null && result.Data.Any())
            {
                DetailData.AddRange(result.Data);
                return true;
            }
            return false;

        }

        public async Task ViewSelectedDetailsDC()
        {
            isLoading = true;
            DetailDataDC.Clear();
            bool isDataFound = false;


            foreach (var item in selectedItems)
            {
                string waveNumberDecimal = item.Initial.ToString();

                DetailData detailData = new DetailData();
                detailData.ItemNo = item.ItemNo.ToString();
                detailData.Initial = item.Initial.ToString();
                detailData.Lottable2 = item.Lottable2.ToString();


                var dataFound = await ViewDetailDC(detailData);
                if (dataFound)
                {
                    isDataFound = true;
                }
            }

            if (isDataFound)
            {
                IsDetailPopupVisibleDC = true;
            }
            else
            {
                isDataNotFoundVisible = true;
            }
            isLoading = false;
        }



        public async Task<bool> ViewDetailDC(DetailData detailData)
        {


            var updateModel = new DetailDataDataDC
            {

                ItemNo = detailData.ItemNo.ToString(),
                Initial = detailData.Initial.ToString(),
                Lottable2 = detailData.Lottable2.ToString(),
            };


            QueryModel<DetailDataDataDC> acong = new QueryModel<DetailDataDataDC>();
            acong = new QueryModel<DetailDataDataDC>();
            acong.Data = new DetailDataDataDC();
            acong.Data = updateModel;
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            var result = await PiditiService.GetDetailDataByItemNoAndWaveNumberDC(acong, token);


            if (result.isSuccess && result.Data != null && result.Data.Any())
            {
                DetailDataDC.AddRange(result.Data);
                return true;
            }
            return false;

        }



        //private async Task GetDataByWaveNumber()
        //{
        //    var result = await PiditiService.GetDataByWaveNumber(token,Initial);
        //    if (result.isSuccess && result.Data != null)
        //    {
        //        using (var stream = new MemoryStream(result.Data))
        //        {
        //            await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "ReconciledDC.pdf", "application/pdf", stream.ToArray());
        //        }
        //    }
        //    else Console.WriteLine("Error: " + result.ErrorMessage);
        //}

        private bool showModal = false;

        private void ToggleModal()
        {
            showModal = !showModal;
        }

        //private void OnChangeNoKoli(ChangeEventArgs e)
        //{
        //    SelectedNoKoli = e.Value.ToString();
        //}

        private void Sitenya(ChangeEventArgs e)
        {
            SelectedNoKoli = e.Value.ToString();
            StateHasChanged();
        }

        private async Task ConfirmSelection(string kolinya)
        {
            isLoading = true;

            try
            {
                var cetakulangkoli = new KoliDataTokoModel
                {


                    Initial = Initial,
                    Nokolisnya = kolinya

                };


                QueryModel<KoliDataTokoModel> printkoli = new QueryModel<KoliDataTokoModel>();
                printkoli = new QueryModel<KoliDataTokoModel>();
                printkoli.Data = new KoliDataTokoModel();
                printkoli.Data = cetakulangkoli;
                printkoli.locationid = Convert.ToInt32(loginService.activeUser.location);


                var result = await PiditiService.GetDataByWaveNumbertoko(printkoli, token);



                if (result.isSuccess && result.Data != null)
                {
                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "DataByWaveNumbertoko.pdf", "application/pdf", result.Data);
                }
                else
                {
                    Console.WriteLine("Error: " + result.ErrorMessage); // Idealnya ganti dengan cara yang lebih user-friendly untuk menampilkan error
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.Message); // Idealnya ganti dengan cara yang lebih user-friendly untuk menampilkan exception
            }
            finally
            {
                isLoading = false;
                IsDetailPopupVisibleDC = false; // Tutup modal setelah selesai
            }
        }


        private void OpenEditPopupStatus(ReconciledTokoHeader item)
        {
            currentItemForEdit = item;
            isEditStatusPopupVisible = true;
        }

        private async Task ShowHistoryrEJECTPicklist(int idDetailPicklist)
        {
            var updateModel = new ReconciledDCModel
            {
                IdDetailPicklist = idDetailPicklist

            };

            QueryModel<ReconciledDCModel> acong = new QueryModel<ReconciledDCModel>();
            acong = new QueryModel<ReconciledDCModel>();
            acong.Data = new ReconciledDCModel();
            acong.Data = updateModel;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            var result = await PiditiService.GetHistoryRejectPicklistByDetailId(acong, token);

            if (result.isSuccess && result.Data != null)
            {
                historyReject = result.Data;
                isHistoryRejectPopupVisible = true;
            }
            else
            {
                // Handle error atau tampilkan pesan tidak ada data
            }

        }
        public async Task UpdateSingleDetailDataPicklist()
        {
            if (string.IsNullOrWhiteSpace(reason))
            {
                // Tampilkan alert jika 'reasonnya' kosong
                await JSRuntime.InvokeVoidAsync("alert", "Alasan harus diisi.");
                return;
            }
            var updateModel = new PicklistUpdateModel
            {
                IdDetailPicklists = currentItemForEdit.IdDetailPicklist,
                Initial = currentItemForEdit.Initial,
                ItemNo = currentItemForEdit.ItemNo,
                Reasonnya = reason,
                AuditUsername = loginService.activeUser.userName.ToString(),
                AuditActivity = 'U'
            };

            QueryModel<PicklistUpdateModel> acong = new QueryModel<PicklistUpdateModel>();
            acong = new QueryModel<PicklistUpdateModel>();
            acong.Data = new PicklistUpdateModel();
            acong.Data = updateModel;
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);



            var result = await PiditiService.UpdateDetailDataPicklistStatusToko(token, acong);

            if (result.isSuccess)
            {
                IsDetailPopupVisible = false;
                message = "Data successfully updated.";
                showMessageModal = true;
                await OnInitializedAsync();
                isEditStatusPopupVisible = false;

            }
            else
            {
                IsDetailPopupVisible = false;
                message = "Error occurred: " + result.ErrorMessage;
                showMessageModal = true;
            }
        }

        private IEnumerable<ReconciledTokoHeader> SortedPagedFilteredData
        {
            get
            {
                return ApplySorting(FilteredData); // Mengganti PagedFilteredData dengan FilteredData
            }
        }

        private IEnumerable<ReconciledTokoHeader> ApplySorting(IEnumerable<ReconciledTokoHeader> data)
        {
            if (string.IsNullOrEmpty(selectedSortField) || string.IsNullOrEmpty(selectedSortOrder))
            {
                return data; // Tidak ada pengurutan jika field atau order tidak dipilih
            }

            return selectedSortField switch
            {
                "ItemNo" => selectedSortOrder == "asc" ? data.OrderBy(item => item.ItemNo) : data.OrderByDescending(item => item.ItemNo),
                "Different" => selectedSortOrder == "asc" ? data.OrderBy(item => item.Diferent) : data.OrderByDescending(item => item.Diferent),
                _ => data
            };
        }


        private void SortData()
        {
            // Update pilihan yang telah dipilih oleh user
            selectedSortField = tempSortField;
            selectedSortOrder = tempSortOrder;

            // Memicu pembaruan UI dengan data yang diurutkan
            StateHasChanged();
        }


    }
}
