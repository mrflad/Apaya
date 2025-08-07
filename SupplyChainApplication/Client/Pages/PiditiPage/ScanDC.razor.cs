using DocumentFormat.OpenXml.EMMA;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.PiditiServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class ScanDC : ComponentBase
    {
        private string barcodes;
        private string barcodeAddKoli;
        private string _initial;
        private string _initialtambahkoli;
        private List<ItemDetails> itemDetails = new List<ItemDetails>();
        private List<string> lotts = new List<string>();
        private string errorMessage;
        private Dictionary<string, int> itemQty = new Dictionary<string, int>();
        private Dictionary<string, string> itemLottable2 = new Dictionary<string, string>();

        List<string> DataItemErr = new List<string>();
        private string noKolis;
        private string noKoliAddKoli;
        private List<TempLotable> DataLottable = new List<TempLotable>();
        private bool isAlertShown = false;
        private List<AItemDetailsAddNoKoli> originalFileResult { get; set; } = new List<AItemDetailsAddNoKoli>();
        public List<AItemDetailsAddNoKoli> FileResult { get; set; } = new List<AItemDetailsAddNoKoli>();

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        [Inject]
        private IPiditiService PiditiService { get; set; }

        private string message = "";
        private string messageClass = "";
        public string token;

        private bool isNoKoliInitial = false;
        private bool selectAll;
        private string selectedNoKoliForModal = string.Empty;
        private Dictionary<string, bool> selectedNoKoli = new Dictionary<string, bool>();
        public string Barcode
        {
            get => barcodes;
            set => barcodes = value;
        }

        public string BarcodeAddKoli
        {
            get => barcodeAddKoli;
            set => barcodeAddKoli = value;
        }
        public string Initial
        {
            get => _initial;
            set => _initial = value;
        }

        public string InitialTambahKoli
        {
            get => _initialtambahkoli;
            set => _initialtambahkoli = value;
        }
        private bool IsInitialTambahKoliFilled => !string.IsNullOrWhiteSpace(_initialtambahkoli);

        private async Task HandleInput(ChangeEventArgs e)
        {
            Barcode = e.Value.ToString();
            await RefreshItemDetails();
            StateHasChanged();
        }

        private async Task HandleInputInitialAddKoli(ChangeEventArgs e)
        {
            InitialTambahKoli = e.Value?.ToString() ?? string.Empty;

            // Jika Initial dikosongkan ➜ bersihkan semuanya
            if (string.IsNullOrWhiteSpace(InitialTambahKoli))
            {
                noKoliAddKoli = string.Empty;
                selectedNoKoli.Clear();
                FileResult.Clear();
                originalFileResult.Clear();
                isNoKoliInitial = false;          // tutup modal jika sedang terbuka
                errorMessage = string.Empty;   // hapus pesan
                StateHasChanged();
                return;
            }

            // Initial terisi → cari data
            await RefreshItemDetailAddNoKoli();
            StateHasChanged();
        }


        public class TempLotable
        {
            public string itemNo { get; set; } = string.Empty;
            public string Lottable { get; set; } = string.Empty;

        }

        private void ClearBarcode()
        {
            Barcode = string.Empty;
        }
        private bool isCheckboxChecked;

        // Checkbox baru: SCAN ITEM
        private bool isScanItemChecked = true;

        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");


            var nokolinya = new NokoliModel
            {
                IdSite = Convert.ToInt32(loginService.activeUser.location),


            };

            QueryModel<NokoliModel> acong = new QueryModel<NokoliModel>();
            acong = new QueryModel<NokoliModel>();
            acong.Data = new NokoliModel();
            acong.Data = nokolinya;



            var result = await PiditiService.GetItemDetailsByBarcodess(acong, token);
            foreach (var item in result.Data)
            {
                noKolis = item.NoKoli.ToString();
            }
        }

        private HashSet<string> processedItemNos = new HashSet<string>();

        private bool IsCheckboxChecked
        {
            get => isCheckboxChecked;
            set
            {
                isCheckboxChecked = value;
                HandleCheckboxChanged();
            }
        }

        private void HandleCheckboxChanged()
        {
            // toggle mode Add Koli
            isCheckboxChecked = !isCheckboxChecked;

            if (isCheckboxChecked)                           // ➜ masuk ke Add Koli
            {
                Initial = string.Empty;
                Barcode = string.Empty;
                itemDetails.Clear();
                noKoliAddKoli = string.Empty;

                // mulai dari kosong, karena nanti diisi lagi dari modal

                selectedNoKoli.Clear();
            }
            else                                             // ➜ kembali ke scan biasa
            {
                // JANGAN hapus noKolis — tetap tampil di field disabled
                InitialTambahKoli = string.Empty;
                BarcodeAddKoli = string.Empty;
                noKoliAddKoli = string.Empty;
                itemDetails.Clear();
            }
        }

        private async Task RefreshItemDetails()
        {
            processedItemNos.Clear();

            if (!string.IsNullOrWhiteSpace(Barcode) && !string.IsNullOrWhiteSpace(Initial))
            {
                if (long.TryParse(Barcode, out long barcodeValue))
                {
                    var barcodescan = new ItemDetailsModel
                    {
                        Barcodes = Barcode,
                        Initial = Initial,

                    };

                    QueryModel<ItemDetailsModel> acong = new QueryModel<ItemDetailsModel>();
                    acong = new QueryModel<ItemDetailsModel>();
                    acong.Data = new ItemDetailsModel();
                    acong.Data = barcodescan;
                    acong.locationid = Convert.ToInt32(loginService.activeUser.location);


                    var result = await PiditiService.GetItemDetailsByBarcode(acong, token);


                    if (result.isSuccess && result.Data != null && result.Data.Any())
                    {
                        Barcode = string.Empty;

                        foreach (var item in result.Data)
                        {

                            TempLotable dataLot = new TempLotable
                            {
                                itemNo = item.ItemNo,
                                Lottable = item.Lottable2
                            };


                            if (!DataLottable.Any(dl => dl.itemNo == dataLot.itemNo && dl.Lottable == dataLot.Lottable))
                            {
                                DataLottable.Add(dataLot);
                            }




                            // Kemudian lakukan pengecekan seperti biasa
                            if (!processedItemNos.Contains(item.ItemNo))
                            {
                                if (DataLottable.Any(x => x.itemNo.Equals(item.ItemNo)))
                                {
                                    if (HasLottable(item.ItemNo))
                                    {
                                        itemDetails.Insert(0, new ItemDetails()
                                        {
                                            ItemNo = item.ItemNo,
                                            ItemName = item.ItemName,
                                            Qty = item.Qty,
                                            NoKoli = item.NoKoli,
                                            Lottable2 = "lottablesss" // atau "" tergantung kondisi
                                        });
                                    }
                                    else
                                    {
                                        itemDetails.Insert(0, new ItemDetails()
                                        {
                                            ItemNo = item.ItemNo,
                                            ItemName = item.ItemName,
                                            Qty = item.Qty,
                                            NoKoli = item.NoKoli,
                                            Lottable2 = "" // atau "" tergantung kondisi
                                        });
                                    }


                                }
                                //if (HasLottable(item.ItemNo))
                                //{

                                //    item.Lottable2 = "lottablesss";
                                //}

                                //itemDetails.Add(item);
                                processedItemNos.Add(item.ItemNo);
                            }
                        }
                    }
                    else
                    {
                        errorMessage = "Data tidak ditemukan: " + result.ErrorMessage;
                    }
                }
                else
                {
                    errorMessage = "Barcode tidak valid.";
                }
            }
            else
            {
                errorMessage = "Barcode atau Initial tidak valid.";
            }
            StateHasChanged();
        }


        private async Task HandleInputAddTambahKoli(ChangeEventArgs e)
        {
            BarcodeAddKoli = e.Value.ToString();
            await RefreshItemDetailsAddKoli();
            StateHasChanged();
        }



        private async Task RefreshItemDetailAddNoKoli()
        {
            if (!string.IsNullOrWhiteSpace(InitialTambahKoli))
            {
                if (long.TryParse(InitialTambahKoli, out long barcodeValue))
                {
                    var barcodescan = new ItemDetailsModel
                    {
                        Barcodes = "",
                        Initial = InitialTambahKoli,
                    };

                    QueryModel<ItemDetailsModel> acong = new QueryModel<ItemDetailsModel>();
                    acong = new QueryModel<ItemDetailsModel>();
                    acong.Data = new ItemDetailsModel();
                    acong.Data = barcodescan;
                    acong.locationid = Convert.ToInt32(loginService.activeUser.location);

                    var result = await PiditiService.GetItemDetailsByInitialAddItem(acong, token);

                    if (result.isSuccess && result.Data != null && result.Data.Any())
                    {
                        FileResult = result.Data;
                        originalFileResult = FileResult.ToList();
                        isNoKoliInitial = true;

                        // autofocus ke barcode ketika initial valid
                        await JSRuntime.InvokeVoidAsync("eval", "document.getElementById('barcode')?.focus();");
                        errorMessage = string.Empty;
                    }
                    else
                    {
                        errorMessage = "Data tidak ditemukan: " + result.ErrorMessage;
                    }
                }
                else
                {
                    errorMessage = "Initial tidak valid.";
                }
            }
            else
            {
                errorMessage = "Initial kosong.";
            }
            StateHasChanged();
        }

        private void OnSelectAllChanged(ChangeEventArgs e)
        {
            selectAll = (bool)e.Value;
            if (FileResult != null && FileResult.Any())
            {
                var groupedData = FileResult.GroupBy(x => x.NoKoli).ToList();
                foreach (var group in groupedData)
                {
                    selectedNoKoli[group.Key] = selectAll;
                }
            }
        }
        private void OnSelectItemChanged(ChangeEventArgs e, string noKoliKey)
        {
            bool isChecked = (bool)e.Value;

            // Pastikan key tersedia di dictionary
            if (!selectedNoKoli.ContainsKey(noKoliKey))
                selectedNoKoli[noKoliKey] = false;

            if (isChecked)
            {
                // ① Uncheck semua pilihan lain
                foreach (var key in selectedNoKoli.Keys.ToList())
                    selectedNoKoli[key] = false;

                // ② Tandai hanya yang sekarang dipilih
                selectedNoKoli[noKoliKey] = true;
                selectedNoKoliForModal = noKoliKey;   // untuk highlight baris
            }
            else
            {
                // Jika user meng‑uncheck opsi yang sedang aktif
                selectedNoKoli[noKoliKey] = false;
                selectedNoKoliForModal = string.Empty;
            }

            // Tak ada lagi konsep “selectAll” karena pilihan eksklusif
            selectAll = false;

            StateHasChanged();
        }


        private bool IsNoKoliChecked(string noKoliKey)
        {
            if (!selectedNoKoli.ContainsKey(noKoliKey))
            {
                selectedNoKoli[noKoliKey] = false;
            }
            return selectedNoKoli[noKoliKey];
        }
        private IEnumerable<string> GetUniqueLottables(string itemNo)
        {
            var lottables = itemDetails.Where(item => item.ItemNo == itemNo).Select(item => item.Lottable2 ?? "").ToList();
            if (!lottables.Contains("")) // Gunakan string kosong sebagai representasi untuk 'pilih lottable'
            {
                lottables.Insert(0, ""); // Menambahkan nilai string kosong pada awal daftar
            }
            return lottables.Distinct(); // Pastikan daftar adalah unik
        }

        private List<string> GetdataLotable(string itemNo)
        {
            List<string> val = new List<string>();
            try
            {
                var data = DataLottable.Where(result => result.itemNo == itemNo).ToList();

                if (data != null)
                {
                    foreach (var item in data)
                    {
                        val.Add(item.Lottable);
                    }
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return val;
        }


        private bool HasLottable(string itemNo)
        {

            DataLottable.Any(dl => dl.itemNo == itemNo && !string.IsNullOrWhiteSpace(dl.Lottable));
            return DataLottable.Any(dl => dl.itemNo == itemNo && dl.Lottable != null && dl.Lottable != "");
        }


        private void SelectData(ChangeEventArgs e, ItemDetails item)
        {
            try
            {
                item.Lottable2 = e.Value.ToString();

                //var value = itemDetails.Where(val => val.ItemNo == item.ItemNo && val.Qty == item.Qty /*&& val.Lottable2 == item.Lottable2*/).FirstOrDefault();
                //if (value != null)
                //{
                //    value.Lottable2 = e.Value.ToString();
                //}
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();
        }

        private void DeleteItem(ItemDetails item)
        {
            if (item != null)
            {
                itemDetails.Remove(item);
            }
        }

        private async Task PrepareAndSubmitData()
        {
            DataItemErr.Clear();

            foreach (var item in itemDetails)
            {

                if (HasLottable(item.ItemNo) && item.Lottable2 == "lottablesss")
                {
                    // Jika ada item yang belum memilih lottable yang valid, tampilkan alert dan hentikan proses.
                    await JSRuntime.InvokeVoidAsync("alert", "HARAP ISI LOTTABLE");
                    return;
                }
            }



            var headerCekData = new CekDataDCChecker
            {
                Initial = Initial
            };

            List<DetailDataDC> detailscheck = new List<DetailDataDC>();

            foreach (var dataval in itemDetails)
            {
                DetailDataDC valitem = new DetailDataDC
                {
                    ItemNo = dataval.ItemNo,
                    Description = dataval.ItemName,
                    Lottable2 = dataval.Lottable2,
                    TotalQty = Convert.ToDecimal(dataval.Qty)
                };

                detailscheck.Add(valitem);
            }

            var datacheck = new CheckHeaderDetailDataDCModel
            {
                HeaderCheck = headerCekData,
                DetailsCheck = detailscheck
            };


            QueryModel<CheckHeaderDetailDataDCModel> acongcheck = new QueryModel<CheckHeaderDetailDataDCModel>();
            acongcheck = new QueryModel<CheckHeaderDetailDataDCModel>();
            acongcheck.Data = new CheckHeaderDetailDataDCModel();
            acongcheck.Data = datacheck;

            acongcheck.locationid = Convert.ToInt32(loginService.activeUser.location);




            var queryModelcheck = acongcheck;
            var result = await PiditiService.CheckItemPicklist(token, queryModelcheck);

            string msg = result.Data.message.ToString();
            string[] valuedata = msg.Split(";");

            foreach (var value in valuedata)
            {
                if (value.Length >= 9)
                {
                    string itemNo = value.Replace(" ", "");
                    itemNo = itemNo.Substring(0, 10);



                    if (itemDetails.Where(data => data.ItemNo == itemNo).Any() == true)
                    {
                        if (DataItemErr.Where(val => val == itemNo).Any() == false)
                        {
                            DataItemErr.Add(itemNo);
                        }

                    }

                }
            }

            if (msg == "TRUE")
            {

                var header = new HeaderDataDC
                {
                    Initial = Initial,
                    NoKoli = noKolis,
                };

                List<DetailDataDC> details = new List<DetailDataDC>();

                foreach (var dataval in itemDetails)
                {
                    DetailDataDC valitem = new DetailDataDC
                    {
                        ItemNo = dataval.ItemNo,
                        Description = dataval.ItemName,
                        Lottable2 = dataval.Lottable2,
                        TotalQty = Convert.ToDecimal(dataval.Qty)
                    };

                    details.Add(valitem);
                }

                var data = new HeaderDetailDataDCModel
                {
                    Header = header,
                    Details = details
                };

                // Kirim data
                await SubmitData(data);
                StateHasChanged();
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", " Gagal, Tedapat Item Yang Tidak Ada di picklist " + msg);
            }

        }




        private async Task SubmitData(HeaderDetailDataDCModel data)
        {
            // Mengirim data
            DataItemErr.Clear();

            QueryModel<HeaderDetailDataDCModel> acong = new QueryModel<HeaderDetailDataDCModel>();
            acong = new QueryModel<HeaderDetailDataDCModel>();
            acong.Data = new HeaderDetailDataDCModel();
            acong.Data = data;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);




            var queryModel = acong;
            var result = await PiditiService.InsertHeaderAndDetailDataDC(token, queryModel);



            string msg = result.Data.message.ToString();


            string[] valuedata = msg.Split(";");

            foreach (var value in valuedata)
            {
                if (value.Length >= 9)
                {
                    string itemNo = value.Replace(" ", "");
                    itemNo = itemNo.Substring(0, 10);



                    if (itemDetails.Where(data => data.ItemNo == itemNo).Any() == true)
                    {
                        if (DataItemErr.Where(val => val == itemNo).Any() == false)
                        {
                            DataItemErr.Add(itemNo);
                        }

                    }

                }
            }

            if (DataItemErr.Count() == 0)
            {
                await JSRuntime.InvokeVoidAsync("alert", "Berhasil");
                itemDetails.Clear();
                itemQty.Clear();
                itemLottable2.Clear();
                Initial = string.Empty;
                Barcode = string.Empty;




                var nokolinya = new NokoliModel
                {
                    IdSite = Convert.ToInt32(loginService.activeUser.location),


                };

                QueryModel<NokoliModel> kolis = new QueryModel<NokoliModel>();
                kolis = new QueryModel<NokoliModel>();
                kolis.Data = new NokoliModel();
                kolis.Data = nokolinya;



                var noKoliss = await PiditiService.GetItemDetailsByBarcodess(kolis, token);
                foreach (var item in noKoliss.Data)
                {
                    noKolis = item.NoKoli.ToString();
                }


            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", msg + " Melebihi QTY Atau Lottable Tidak Sesuai ");
            }





            // Menampilkan pesan
            //await JSRuntime.InvokeVoidAsync("alert", msg);

            //if (msg.Contains("BERHASIL"))
            //{
            //    // Jika sukses, bersihkan data dan reset variabel
            //    itemDetails.Clear();
            //    itemQty.Clear();
            //    itemLottable2.Clear();
            //    Initial = string.Empty;
            //    Barcode = string.Empty;
            //}


            StateHasChanged();
        }



        private async Task ProcessSelectedKoli()
        {
            // kumpulkan No Koli yang dicentang
            var terpilih = selectedNoKoli
                           .Where(kv => kv.Value)
                           .Select(kv => kv.Key)
                           .ToList();

            // masukkan ke field (dipisah koma)
            noKoliAddKoli = string.Join(", ", terpilih);

            // tutup modal
            isNoKoliInitial = false;

            // kembalikan fokus ke barcode (opsional)
            await JSRuntime.InvokeVoidAsync("eval",
                "document.getElementById('barcode')?.focus();");

            StateHasChanged();
        }
        private void ClearInitialTambahKoli()
        {
            InitialTambahKoli = string.Empty;
            noKoliAddKoli = string.Empty;
            selectedNoKoli.Clear();
            FileResult.Clear();
            originalFileResult.Clear();
            isNoKoliInitial = false;
        }


        private async Task RefreshItemDetailsAddKoli()
        {
            processedItemNos.Clear();

            /* 1️⃣  GUNAKAN InitialTambahKoli, BUKAN Initial */
            if (!string.IsNullOrWhiteSpace(BarcodeAddKoli) &&
                !string.IsNullOrWhiteSpace(InitialTambahKoli))
            {
                /* 2️⃣  Tak perlu long.TryParse kalau barcode bisa huruf/angka.
                       Kalau memang wajib numerik, biarkan – di sini saya biarkan. */
                if (long.TryParse(BarcodeAddKoli, out _))
                {
                    var barcodescan = new ItemDetailsModel
                    {
                        Barcodes = BarcodeAddKoli,
                        Initial = InitialTambahKoli      // ← FIX
                    };

                    var acong = new QueryModel<ItemDetailsModel>
                    {
                        Data = barcodescan,
                        locationid = Convert.ToInt32(loginService.activeUser.location)
                    };

                    var result = await PiditiService.GetItemDetailsByBarcode(acong, token);

                    if (result.isSuccess && result.Data?.Any() == true)
                    {
                        BarcodeAddKoli = string.Empty;

                        foreach (var item in result.Data)
                        {
                            var dataLot = new TempLotable
                            {
                                itemNo = item.ItemNo,
                                Lottable = item.Lottable2
                            };

                            if (!DataLottable.Any(dl =>
                                  dl.itemNo == dataLot.itemNo && dl.Lottable == dataLot.Lottable))
                            {
                                DataLottable.Add(dataLot);
                            }

                            if (!processedItemNos.Contains(item.ItemNo))
                            {
                                if (DataLottable.Any(x => x.itemNo == item.ItemNo))
                                {
                                    itemDetails.Insert(0, new ItemDetails
                                    {
                                        ItemNo = item.ItemNo,
                                        ItemName = item.ItemName,
                                        Qty = item.Qty,
                                        NoKoli = item.NoKoli,
                                        Lottable2 = HasLottable(item.ItemNo) ? "lottablesss" : ""
                                    });
                                }

                                processedItemNos.Add(item.ItemNo);
                            }
                        }
                    }
                    else
                    {
                        errorMessage = "Data tidak ditemukan: " + result.ErrorMessage;
                    }
                }
                else
                {
                    errorMessage = "Barcode tidak valid.";
                }
            }
            else
            {
                errorMessage = "Barcode atau Initial tidak valid.";
            }

            StateHasChanged();
        }
        private async Task PrepareAndSubmitDataAddNokoli()
        {
            DataItemErr.Clear();

            foreach (var item in itemDetails)
            {

                if (HasLottable(item.ItemNo) && item.Lottable2 == "lottablesss")
                {
                    // Jika ada item yang belum memilih lottable yang valid, tampilkan alert dan hentikan proses.
                    await JSRuntime.InvokeVoidAsync("alert", "HARAP ISI LOTTABLE");
                    return;
                }
            }



            var headerCekData = new CekDataDCChecker
            {
                Initial = InitialTambahKoli
            };

            List<DetailDataDC> detailscheck = new List<DetailDataDC>();

            foreach (var dataval in itemDetails)
            {
                DetailDataDC valitem = new DetailDataDC
                {
                    ItemNo = dataval.ItemNo,
                    Description = dataval.ItemName,
                    Lottable2 = dataval.Lottable2,
                    TotalQty = Convert.ToDecimal(dataval.Qty)
                };

                detailscheck.Add(valitem);
            }

            var datacheck = new CheckHeaderDetailDataDCModel
            {
                HeaderCheck = headerCekData,
                DetailsCheck = detailscheck
            };


            QueryModel<CheckHeaderDetailDataDCModel> acongcheck = new QueryModel<CheckHeaderDetailDataDCModel>();
            acongcheck = new QueryModel<CheckHeaderDetailDataDCModel>();
            acongcheck.Data = new CheckHeaderDetailDataDCModel();
            acongcheck.Data = datacheck;

            acongcheck.locationid = Convert.ToInt32(loginService.activeUser.location);




            var queryModelcheck = acongcheck;
            var result = await PiditiService.CheckItemPicklist(token, queryModelcheck);

            string msg = result.Data.message.ToString();
            string[] valuedata = msg.Split(";");

            foreach (var value in valuedata)
            {
                if (value.Length >= 9)
                {
                    string itemNo = value.Replace(" ", "");
                    itemNo = itemNo.Substring(0, 10);



                    if (itemDetails.Where(data => data.ItemNo == itemNo).Any() == true)
                    {
                        if (DataItemErr.Where(val => val == itemNo).Any() == false)
                        {
                            DataItemErr.Add(itemNo);
                        }

                    }

                }
            }

            if (msg == "TRUE")
            {

                var header = new HeaderDataDC
                {
                    Initial = InitialTambahKoli,
                    NoKoli = noKoliAddKoli,
                };

                List<DetailDataDC> details = new List<DetailDataDC>();

                foreach (var dataval in itemDetails)
                {
                    DetailDataDC valitem = new DetailDataDC
                    {
                        ItemNo = dataval.ItemNo,
                        Description = dataval.ItemName,
                        Lottable2 = dataval.Lottable2,
                        TotalQty = Convert.ToDecimal(dataval.Qty)
                    };

                    details.Add(valitem);
                }

                var data = new HeaderDetailDataDCModel
                {
                    Header = header,
                    Details = details
                };

                // Kirim data
                await SubmitDataAddKoli(data);
                StateHasChanged();
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", " Gagal, Tedapat Item Yang Tidak Ada di picklist " + msg);
            }

        }


        private async Task SubmitDataAddKoli(HeaderDetailDataDCModel data)
        {
            // ────────────────────────────────
            // 1. Persiapan & kirim ke service
            // ────────────────────────────────
            DataItemErr.Clear();

            var acong = new QueryModel<HeaderDetailDataDCModel>
            {
                Data = data,
                userEmail = loginService.activeUser.userName,
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var result = await PiditiService.InsertHeaderAndDetailDataDC(token, acong);
            string msg = result.Data?.message ?? string.Empty;

            // ────────────────────────────────
            // 2. Cek item error (jika ada)
            // ────────────────────────────────
            foreach (var value in msg.Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                if (value.Length >= 9)
                {
                    var itemNo = value.Replace(" ", "").Substring(0, 10);

                    if (itemDetails.Any(d => d.ItemNo == itemNo) &&
                        !DataItemErr.Contains(itemNo))
                    {
                        DataItemErr.Add(itemNo);
                    }
                }
            }

            // ────────────────────────────────
            // 3. Sukses  ✅   → reset semua state
            // ────────────────────────────────
            if (DataItemErr.Count == 0)
            {
                await JSRuntime.InvokeVoidAsync("alert", "Berhasil");

                itemDetails.Clear();
                itemQty.Clear();
                itemLottable2.Clear();

                InitialTambahKoli = string.Empty;
                BarcodeAddKoli = string.Empty;
                noKoliAddKoli = string.Empty;   // ← NEW: sembunyikan blok No Koli
                selectedNoKoli.Clear();             // ← NEW: kosongkan checklist
                selectAll = false;          // ← NEW
                isNoKoliInitial = false;          // ← NEW: tutup modal bila masih terbuka

                // Refresh nomor koli default
                var kolisModel = new QueryModel<NokoliModel>
                {
                    Data = new NokoliModel
                    {
                        IdSite = Convert.ToInt32(loginService.activeUser.location)
                    }
                };

                var noKoliss = await PiditiService.GetItemDetailsByBarcodess(kolisModel, token);
                noKolis = noKoliss.Data.FirstOrDefault()?.NoKoli ?? string.Empty;
            }
            else
            {
                await JSRuntime.InvokeVoidAsync(
                    "alert", $"{msg} Melebihi QTY atau Lottable tidak sesuai");
            }

            StateHasChanged();
        }

        private void ClearBarcodeAddKoli()
        {
            BarcodeAddKoli = string.Empty;
            errorMessage = string.Empty;
        }
        private void ShowChangeKoliModal()
        {
            isNoKoliInitial = true;   // munculkan modal pilih koli
        }

    }
}
