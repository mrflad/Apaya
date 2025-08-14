using DocumentFormat.OpenXml.EMMA;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.PiditiServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System;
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
        private bool isLoading = false;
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
        private bool IsBarcodeAddKoliReadOnly = true;

        private async Task HandleInput(ChangeEventArgs e)
        {
            Barcode = e.Value.ToString();
            await RefreshItemDetails();
            StateHasChanged();
        }

        private async Task HandleInputInitialAddKoli(ChangeEventArgs e)
        {
            InitialTambahKoli = e.Value?.ToString() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(InitialTambahKoli))
            {
                noKoliAddKoli = string.Empty;
                selectedNoKoli.Clear();
                FileResult.Clear();
                originalFileResult.Clear();
                isNoKoliInitial = false;
                errorMessage = string.Empty;

                IsBarcodeAddKoliReadOnly = true; // ★


                StateHasChanged();
                return;
            }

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
            isCheckboxChecked = !isCheckboxChecked;

            if (isCheckboxChecked)
            {
                Initial = string.Empty;
                Barcode = string.Empty;
                itemDetails.Clear();
                noKoliAddKoli = string.Empty;
                selectedNoKoli.Clear();
                errorMessage = string.Empty;
                IsBarcodeAddKoliReadOnly = true; // ★
            }
            else
            {
                InitialTambahKoli = string.Empty;
                BarcodeAddKoli = string.Empty;
                noKoliAddKoli = string.Empty;
                itemDetails.Clear();
                errorMessage = string.Empty;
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
                                            Lottable2 = "lottablesss"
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
                                            Lottable2 = ""
                                        });
                                    }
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

        private async Task HandleInputAddTambahKoli(ChangeEventArgs e)
        {
            BarcodeAddKoli = e.Value.ToString();
            await RefreshItemDetailsAddKoli();
            StateHasChanged();
        }

        private async Task RefreshItemDetailAddNoKoli()
        {
            isLoading = true;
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
                        isLoading = false;
                        FileResult = result.Data;
                        originalFileResult = FileResult.ToList();
                        isNoKoliInitial = true;

                        // fokus ke barcode Add Koli (perilaku tetap, hanya diarahkan ke field AddKoli)
                        await JSRuntime.InvokeVoidAsync("eval", "document.getElementById('barcodeAddKoli')?.focus();");
                        errorMessage = string.Empty;
                    }
                    else
                    {
                        isLoading = false;
                        errorMessage = "Data tidak ditemukan: " + result.ErrorMessage;
                    }
                }
                else
                {
                    isLoading = false;
                    errorMessage = "Initial tidak valid.";
                }
            }
            else
            {
                isLoading = false;
                errorMessage = "Initial kosong.";
            }
            StateHasChanged();
        }

        // 👉 Permintaanmu: larang Select All (tidak boleh memilih semuanya)
        private async void OnSelectAllChanged(ChangeEventArgs e)
        {
            // Abaikan aksi "pilih semua" dan beri peringatan
            selectAll = false; // reset tampilan checkbox Select All
            await JSRuntime.InvokeVoidAsync("alert", "Hanya boleh memilih satu No Koli.");
            StateHasChanged();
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
                // Jika user meng-uncheck opsi yang sedang aktif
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
            if (!lottables.Contains(""))
            {
                lottables.Insert(0, "");
            }
            return lottables.Distinct();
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
                _ = ex.Message.ToString();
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
            }
            catch (Exception ex)
            {
                _ = ex.Message.ToString();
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

            StateHasChanged();
        }


        private async Task ProcessSelectedKoli()
        {
            var terpilih = selectedNoKoli.Where(kv => kv.Value).Select(kv => kv.Key).ToList();

            if (terpilih == null || terpilih.Count == 0)
            {
                await JSRuntime.InvokeVoidAsync("alert", "Silakan pilih satu No Koli terlebih dahulu.");
                return;
            }

            noKoliAddKoli = string.Join(", ", terpilih);

            IsBarcodeAddKoliReadOnly = false;

            isNoKoliInitial = false;

            await JSRuntime.InvokeVoidAsync("eval", "document.getElementById('barcodeAddKoli')?.focus();");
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

            IsBarcodeAddKoliReadOnly = true;
        }

        private async Task RefreshItemDetailsAddKoli()
        {
            processedItemNos.Clear();

            /* 1️⃣  GUNAKAN InitialTambahKoli, BUKAN Initial */
            if (!string.IsNullOrWhiteSpace(BarcodeAddKoli) &&
                !string.IsNullOrWhiteSpace(InitialTambahKoli))
            {
                if (long.TryParse(BarcodeAddKoli, out _))
                {
                    var barcodescan = new ItemDetailsModel
                    {
                        Barcodes = BarcodeAddKoli,
                        Initial = InitialTambahKoli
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
            DataItemErr.Clear();

            var acong = new QueryModel<HeaderDetailDataDCModel>
            {
                Data = data,
                userEmail = loginService.activeUser.userName,
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var result = await PiditiService.InsertHeaderAndDetailDataDC(token, acong);
            string msg = result.Data?.message ?? string.Empty;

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

            if (DataItemErr.Count == 0)
            {
                await JSRuntime.InvokeVoidAsync("alert", "Berhasil");

                itemDetails.Clear();
                itemQty.Clear();
                itemLottable2.Clear();

                InitialTambahKoli = string.Empty;
                BarcodeAddKoli = string.Empty;
                noKoliAddKoli = string.Empty;
                selectedNoKoli.Clear();
                selectAll = false;
                isNoKoliInitial = false;

                var kolisModel = new QueryModel<NokoliModel>
                {
                    Data = new NokoliModel
                    {
                        IdSite = Convert.ToInt32(loginService.activeUser.location)
                    }
                };

                var noKoliss = await PiditiService.GetItemDetailsByBarcodess(kolisModel, token);
                noKolis = noKoliss.Data.FirstOrDefault()?.NoKoli ?? string.Empty;

                // >>> Tambahan sesuai permintaan <<<
                // 1) Uncheck checkbox "Add Koli Existing"
                ForceSetAddKoliMode(false); // pindah ke mode scan biasa
                await JSRuntime.InvokeVoidAsync(
                    "eval",
                    "document.getElementById('checkboxKoli').checked = false; document.getElementById('waveNumber')?.focus();"
                );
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

        private void CloseNoKoliModal()
        {
            isNoKoliInitial = false;
            IsBarcodeAddKoliReadOnly = true;
            StateHasChanged();
        }
        // Set mode Add Koli secara eksplisit tanpa toggle
        private void ForceSetAddKoliMode(bool enable)
        {
            // langsung set flag internal
            isCheckboxChecked = enable;

            if (enable)
            {
                // Masuk ke Add Koli (sama seperti cabang if di HandleCheckboxChanged)
                Initial = string.Empty;
                Barcode = string.Empty;
                itemDetails.Clear();
                noKoliAddKoli = string.Empty;
                selectedNoKoli.Clear();
                IsBarcodeAddKoliReadOnly = true; // tetap kunci barcode add koli
            }
            else
            {
                // Balik ke scan biasa (sama seperti cabang else di HandleCheckboxChanged)
                InitialTambahKoli = string.Empty;
                BarcodeAddKoli = string.Empty;
                noKoliAddKoli = string.Empty;
                itemDetails.Clear();
                IsBarcodeAddKoliReadOnly = true; // kunci lagi untuk jaga-jaga
            }

            StateHasChanged();
        }

    }
}
