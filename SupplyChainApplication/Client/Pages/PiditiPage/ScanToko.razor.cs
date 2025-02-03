using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.PiditiServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class ScanToko : ComponentBase
    {
        private string _nokoli;
        private string barcodes;
        private string _initial;
        private string Lottables2;
        private DateTime? tanggalPilihan = null;

        // Add On
        private bool isCheckboxChecked;
        private bool isLoading = false;

        // Checkbox baru: SCAN ITEM
        private bool isScanItemChecked = true;

        // Hapus activeTab, karena kita tidak pakai tab lagi
        // private string activeTab = "list-koli";

        List<string> DataItemErr = new List<string>();
        public string token;
        private bool areItemsExpanded = true;
        private bool isAlertShowns = false;
        private List<TempLotables> DataLottables = new List<TempLotables>();
        private bool isCollapsed = false;

        public string Initial
        {
            get => _initial;
            set => _initial = value;
        }

        public string NoKoli
        {
            get => _nokoli;
            set => _nokoli = value;
        }

        public string Barcode
        {
            get => barcodes;
            set => barcodes = value;
        }

        public class TempLotables
        {
            public string itemNo { get; set; } = string.Empty;
            public string Lottable { get; set; } = string.Empty;
        }

        private string errorMessage;

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        [Inject]
        private IPiditiService PiditiService { get; set; }

        private string message = "";
        private string messageClass = "";

        private Dictionary<string, int> itemQty = new Dictionary<string, int>();

        private List<ItemDetailsToko> itemDetailssss = new List<ItemDetailsToko>();
        private List<NoKoliData> getDataByNoKoli = new List<NoKoliData>();
        private List<AddOn> getDataByBarcode = new List<AddOn>();

        private bool isBarcodeReadOnly = false;
        private bool showAddOnPopup = false;

        private List<Item> loadedData = new List<Item>();
        private bool searchResultsLoaded = false;
        public bool IsDetailPopupVisible { get; set; } = false;
        private bool IsCheckboxChecked
        {
            get => isCheckboxChecked;
            set
            {
                isCheckboxChecked = value;
                HandleCheckboxChanged();
            }
        }

        // -------------------------------------------
        //             LIFECYCLE
        // -------------------------------------------
        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
        }

        // -------------------------------------------
        //           HANDLER: OnChange dsb.
        // -------------------------------------------
        private void HandleChange(ChangeEventArgs e, ItemDetailsToko item)
        {
            item.Keterangan = e.Value.ToString();
            item.ShowInput = item.Keterangan == "barangcacat" || item.Keterangan == "barangKurang";
        }

        private void HandleChangeAddOn(ChangeEventArgs e, AddOn itembarcode)
        {
            itembarcode.Keterangan = e.Value.ToString();
            itembarcode.ShowInput = itembarcode.Keterangan == "barangcacat" || itembarcode.Keterangan == "barangKurang";
        }

        private void HandleChangeRemark(ChangeEventArgs e, ItemDetailsToko item)
        {
            item.Remark = e.Value.ToString();
            item.ShowInput = item.Remark == "bedalot";
        }

        // -------------------------------------------
        //           BARCODE / NO KOLI
        // -------------------------------------------
        private async Task HandleInput(ChangeEventArgs e)
        {
            Barcode = e.Value.ToString();

            if (!string.IsNullOrWhiteSpace(Barcode))
            {
                isBarcodeReadOnly = true;
            }

            if (Barcode.Length >= 11 && Barcode.Length <= 13)
            {
                await RefreshItemDetails();
            }
            else
            {
                errorMessage = "Jumlah Karakter Tidak Valid";
            }
        }

        private void ClearBarcode()
        {
            Barcode = string.Empty;
            errorMessage = string.Empty;
            isBarcodeReadOnly = false;
        }

        private async Task HandleInputBarcode(ChangeEventArgs e)
        {
            Barcode = e.Value.ToString();

            if (!string.IsNullOrWhiteSpace(Barcode))
            {
                isBarcodeReadOnly = true;
            }

            if (Barcode.Length >= 11 && Barcode.Length <= 13)
            {
                await RefreshBarcode();
            }
            else
            {
                errorMessage = "Jumlah Karakter Tidak Valid";
            }
        }

        private async Task HandleInputNoKoli(ChangeEventArgs e)
        {
            NoKoli = e.Value.ToString();
            if (NoKoli.Length >= 20 && NoKoli.Length <= 25)
            {
                await RefreshNoKoli();
            }
            else
            {
                errorMessage = "Jumlah Karakter Tidak Valid ";
            }
        }

        // -------------------------------------------
        //       DELETE ITEM
        // -------------------------------------------
        private void DeleteItem(ItemDetailsToko item)
        {
            if (item != null)
            {
                itemDetailssss.Remove(item);
            }
        }

        // -------------------------------------------
        //       LOTTABLE
        // -------------------------------------------
        private HashSet<string> processedItemNos = new HashSet<string>();
        private HashSet<string> processedItemNoBarcode = new HashSet<string>();

        private bool HasLottabless(string itemNo)
        {
            return DataLottables.Any(dl => dl.itemNo == itemNo && !string.IsNullOrWhiteSpace(dl.Lottable));
        }

        private List<string> GetdataLotabless(string itemNo)
        {
            List<string> val = new List<string>();
            try
            {
                var data = DataLottables.Where(result => result.itemNo == itemNo).ToList();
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

        private void SelectDatass(ChangeEventArgs e, ItemDetailsToko item)
        {
            item.Lottable2 = e.Value.ToString();
        }

        // -------------------------------------------
        //       REFRESH DATA
        // -------------------------------------------
        private async Task RefreshItemDetails()
        {
            processedItemNos.Clear();

            if (!string.IsNullOrWhiteSpace(Barcode) && !string.IsNullOrWhiteSpace(NoKoli))
            {
                if (long.TryParse(Barcode, out long barcodeValue))
                {
                    var barcodescan = new ItemDetailsTokoModel
                    {
                        Barcodes = Barcode,
                        NoKoli = NoKoli,
                    };

                    QueryModel<ItemDetailsTokoModel> acong = new QueryModel<ItemDetailsTokoModel>
                    {
                        Data = barcodescan,
                        locationid = Convert.ToInt32(loginService.activeUser.location)
                    };

                    var result = await PiditiService.GetItemDetailsToko(acong, token);

                    if (result.isSuccess && result.Data != null && result.Data.Any())
                    {
                        Barcode = string.Empty;
                        message = string.Empty;
                        foreach (var item in result.Data)
                        {
                            TempLotables dataLot = new TempLotables
                            {
                                itemNo = item.ItemNo,
                                Lottable = item.Lottable2
                            };

                            if (!DataLottables.Any(dl => dl.itemNo == dataLot.itemNo && dl.Lottable == dataLot.Lottable))
                            {
                                DataLottables.Add(dataLot);
                            }

                            if (!processedItemNos.Contains(item.ItemNo))
                            {
                                if (DataLottables.Any(x => x.itemNo.Equals(item.ItemNo)))
                                {
                                    var newItem = new ItemDetailsToko()
                                    {
                                        ItemNo = item.ItemNo,
                                        Description = item.Description,
                                        UOM = item.UOM,
                                        Qty = item.Qty,
                                        NoKoli = item.NoKoli,
                                        Initial = item.Initial,
                                        Lottable2 = HasLottabless(item.ItemNo) ? "lottablesss" : "",
                                        Keterangan = "barangnormal",
                                        Remark = "keteranganLottable"
                                    };

                                    itemDetailssss.Insert(0, newItem);
                                    processedItemNos.Add(item.ItemNo);
                                }
                            }
                        }
                    }
                    else
                    {
                        errorMessage = "Data tidak ditemukan. ";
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

        private async Task RefreshNoKoli()
        {
            if (!string.IsNullOrWhiteSpace(NoKoli))
            {
                var barcodescankoli = new NoKoliDataModel
                {
                    NoKoli = NoKoli
                };

                QueryModel<NoKoliDataModel> acong = new QueryModel<NoKoliDataModel>();
                acong.Data = barcodescankoli;
                acong.locationid = Convert.ToInt32(loginService.activeUser.location);

                var result = await PiditiService.GetDataByNoKoli(acong, token);
                if (result.isSuccess && result.Data != null)
                {
                    var groupedData = result.Data
                        .GroupBy(x => new { x.ItemNo, x.Lottable2 })
                        .Select(g => new NoKoliData
                        {
                            ItemNo = g.Key.ItemNo,
                            Lottable2 = g.Key.Lottable2,
                            Description = g.First().Description,
                            UOM = g.First().UOM,
                            Comment = string.Join(", ", g.Select(x => x.Comment).Distinct()),
                        })
                        .ToList();

                    getDataByNoKoli.AddRange(groupedData);
                    errorMessage = string.Empty;
                }
                else
                {
                    errorMessage = "Data tidak ditemukan ";
                    getDataByNoKoli.Clear();
                }
            }
            else
            {
                errorMessage = "No Koli tidak valid.";
                getDataByNoKoli.Clear();
            }
            StateHasChanged();
        }

        private async Task RefreshBarcode()
        {
            processedItemNos.Clear();
            if (!string.IsNullOrWhiteSpace(Barcode))
            {
                if (long.TryParse(Barcode, out long barcodeValue))
                {
                    var barcodescan = new AddOnModelInsert
                    {
                        Barcodes = Barcode
                    };

                    QueryModel<AddOnModelInsert> acong = new QueryModel<AddOnModelInsert>
                    {
                        Data = barcodescan,
                        locationid = Convert.ToInt32(loginService.activeUser.location)
                    };

                    var result = await PiditiService.GetDataByBarcode(acong, token);
                    if (result.isSuccess && result.Data != null && result.Data.Any())
                    {
                        Barcode = string.Empty;
                        message = string.Empty;

                        foreach (var item in result.Data)
                        {
                            if (!processedItemNoBarcode.Contains(item.ItemNo))
                            {
                                var newItem = new AddOn()
                                {
                                    ItemNo = item.ItemNo,
                                    Description = item.Description,
                                    Qty = item.Qty,
                                    Initial = item.Initial,
                                    Keterangan = "barangnormal",
                                    Remark = "keteranganLottable"
                                };

                                getDataByBarcode.Insert(0, newItem);
                                processedItemNoBarcode.Add(item.ItemNo);
                            }
                        }
                    }
                    else
                    {
                        errorMessage = "Data tidak ditemukan. ";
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

        // -------------------------------------------
        //       SUBMIT ITEMDETAILSSSS
        // -------------------------------------------
        private async Task PrepareAndSubmitData()
        {
            bool hasLottableIssue = itemDetailssss.Any(item => item.Lottable2 == "lottablesss");
            if (hasLottableIssue)
            {
                await JSRuntime.InvokeVoidAsync("alert", "HARAP MEMILIH SERI UNTUK MELANJUTKAN");
                return;
            }

            bool qtynya = itemDetailssss.Any(item => item.Qty == null);
            if (qtynya)
            {
                await JSRuntime.InvokeVoidAsync("alert", "LENGKAPI QTY SEBELUM MELANJUTKAN");
                return;
            }

            var header = new InsertHeaderDataToko
            {
                NoKoli = NoKoli,
                ToSiteId = Convert.ToInt32(loginService.activeUser.location),
                Initial = itemDetailssss.FirstOrDefault()?.Initial
            };
            List<InsertDetailDataTokoItem> details = new List<InsertDetailDataTokoItem>();

            foreach (var item in itemDetailssss)
            {
                InsertDetailDataTokoItem detailItem = new InsertDetailDataTokoItem
                {
                    ItemNo = item.ItemNo,
                    Description = item.Description,
                    Lottable2 = item.Lottable2,
                    TotalQty = Convert.ToDecimal(item.Qty),
                    UOM = item.UOM,
                    TanggalKadaluarsa = item.TanggalKadaluarsa,
                    Keterangan = item.Keterangan,
                    Remark = string.IsNullOrEmpty(item.Remark) ? "" : item.Remark,
                    Comment = "",
                    cek = "1"
                };
                details.Add(detailItem);
            }

            var data = new HeaderDetailDataTokoModelInsert
            {
                HeaderToko = header,
                DetailDataToko = details
            };

            await SubmitData(data);
            StateHasChanged();
        }

        private async Task SubmitData(HeaderDetailDataTokoModelInsert data)
        {
            DataItemErr.Clear();

            QueryModel<HeaderDetailDataTokoModelInsert> acong = new QueryModel<HeaderDetailDataTokoModelInsert>
            {
                Data = data,
                userEmail = loginService.activeUser.userName.ToString(),
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var result = await PiditiService.InsertHeaderAndDetailDataToko(token, acong);
            string msg = result.Data.message.ToString();

            string[] valuedata = msg.Split(";");
            foreach (var value in valuedata)
            {
                if (value.Length >= 9)
                {
                    string itemNo = value.Replace(" ", "");
                    itemNo = itemNo.Substring(0, 10);

                    if (itemDetailssss.Any(data => data.ItemNo == itemNo) && !DataItemErr.Contains(itemNo))
                    {
                        DataItemErr.Add(itemNo);
                    }
                }
            }

            if (!DataItemErr.Any())
            {
                await JSRuntime.InvokeVoidAsync("alert", "Behasil");
                itemDetailssss.Clear();
                getDataByNoKoli.Clear();
                itemQty.Clear();

                NoKoli = string.Empty;
                Barcode = string.Empty;
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", msg + " Melebihi QTY Atau Lottable Tidak Sesuai ");
            }

            StateHasChanged();
        }

        // -------------------------------------------
        //       SUBMIT getDataByBarcode
        // -------------------------------------------
        private async Task PrepareAndSubmitDataBarcode()
        {
            if (getDataByBarcode.Any(itemsbarcode => string.IsNullOrWhiteSpace(itemsbarcode.UOM)))
            {
                await JSRuntime.InvokeVoidAsync("alert", "DATA UOM TIDAK BOLEH KOSONG");
                return;
            }

            var header = new InsertHeaderDataToko
            {
                NoKoli = "",
                ToSiteId = Convert.ToInt32(loginService.activeUser.location),
                Initial = Initial
            };

            List<InsertDetailDataTokoItem> details = new List<InsertDetailDataTokoItem>();
            foreach (var itemsbarcode in getDataByBarcode)
            {
                InsertDetailDataTokoItem detailItem = new InsertDetailDataTokoItem
                {
                    ItemNo = itemsbarcode.ItemNo,
                    Description = itemsbarcode.Description ?? "",
                    Lottable2 = itemsbarcode.Lottable2 ?? "",
                    TotalQty = Convert.ToDecimal(itemsbarcode.Qty),
                    UOM = itemsbarcode.UOM ?? "",
                    TanggalKadaluarsa = itemsbarcode.TanggalKadaluarsa,
                    Keterangan = itemsbarcode.Keterangan ?? "barangnormal",
                    Remark = itemsbarcode.Remark ?? "",
                    Comment = "",
                    cek = "2"
                };
                details.Add(detailItem);
            }

            var data = new HeaderDetailDataTokoModelInsert
            {
                HeaderToko = header,
                DetailDataToko = details
            };

            var headerPicklistTambahanToko = new AInsertHeaderPicklistTokoTampungan
            {
                Initial = Initial,
                ToSiteId = Convert.ToInt32(loginService.activeUser.location)
            };

            List<AInsertDetailPicklistTokoTampungan> detailsTampungan = new List<AInsertDetailPicklistTokoTampungan>();
            foreach (var itemsbarcode in getDataByBarcode)
            {
                AInsertDetailPicklistTokoTampungan detailItemTampungannya = new AInsertDetailPicklistTokoTampungan
                {
                    ItemNo = itemsbarcode.ItemNo,
                    Description = itemsbarcode.Description ?? "",
                    Lottable2 = itemsbarcode.Lottable2 ?? "",
                    TotalQty = Convert.ToDecimal(itemsbarcode.Qty),
                    UOM = itemsbarcode.UOM ?? ""
                };
                detailsTampungan.Add(detailItemTampungannya);
            }

            var dataTampungnya = new AHeaderDetailDataTokoModelInsertPicklistTampungan
            {
                HeaderTokoPicklistTampungan = headerPicklistTambahanToko,
                DetailDataTokoPicklistTampungan = detailsTampungan
            };

            await SubmitDataBarcode(data, dataTampungnya);
            StateHasChanged();
        }

        private async Task SubmitDataBarcode(HeaderDetailDataTokoModelInsert data, AHeaderDetailDataTokoModelInsertPicklistTampungan dataTampungnya)
        {
            DataItemErr.Clear();

            QueryModel<HeaderDetailDataTokoModelInsert> acong = new QueryModel<HeaderDetailDataTokoModelInsert>
            {
                Data = data,
                userEmail = loginService.activeUser.userName.ToString(),
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var result = await PiditiService.InsertHeaderAndDetailDataToko(token, acong);
            string msg = result.Data.message.ToString();

            string[] valuedata = msg.Split(";");
            foreach (var value in valuedata)
            {
                if (value.Length >= 9)
                {
                    string itemNo = value.Replace(" ", "");
                    itemNo = itemNo.Substring(0, 10);

                    if (getDataByBarcode.Any(data => data.ItemNo == itemNo) && !DataItemErr.Contains(itemNo))
                    {
                        DataItemErr.Add(itemNo);
                    }
                }
            }

            QueryModel<AHeaderDetailDataTokoModelInsertPicklistTampungan> acongtampung = new QueryModel<AHeaderDetailDataTokoModelInsertPicklistTampungan>
            {
                Data = dataTampungnya,
                userEmail = loginService.activeUser.userName.ToString(),
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var resultTampungannya = await PiditiService.InsertHeaderAndDetailDataTokoPicklistTampungan(token, acongtampung);
            string msgtampungnya = resultTampungannya.Data.message.ToString();

            string[] valuedatatampung = msgtampungnya.Split(";");
            foreach (var valuetampung in valuedatatampung)
            {
                if (valuetampung.Length >= 9)
                {
                    string itemNo = valuetampung.Replace(" ", "");
                    itemNo = itemNo.Substring(0, 10);

                    if (getDataByBarcode.Any(data => data.ItemNo == itemNo) && !DataItemErr.Contains(itemNo))
                    {
                        DataItemErr.Add(itemNo);
                    }
                }
            }

            if (!DataItemErr.Any())
            {
                await JSRuntime.InvokeVoidAsync("alert", "Behasil");
                getDataByBarcode.Clear();
                itemQty.Clear();
                Initial = string.Empty;
                Barcode = string.Empty;
            }
            else
            {
                string combinedMsg = $"{msg} {msgtampungnya} Melebihi QTY Atau Lottable Tidak Sesuai";
                await JSRuntime.InvokeVoidAsync("alert", combinedMsg);
            }

            StateHasChanged();
        }

        // -------------------------------------------
        //   TIDAK ADA TAB LAGI, HANYA CHECKBOX
        // -------------------------------------------
        private void HandleCheckboxChanged()
        {
            // Logika lama: toggle Add On
            isCheckboxChecked = !isCheckboxChecked;

            if (IsCheckboxChecked)
            {
                showAddOnPopup = true; // Tampilkan pop-up
                NoKoli = string.Empty;
                itemDetailssss.Clear();
                getDataByNoKoli.Clear();
            }
            else
            {
                getDataByBarcode.Clear();
                Initial = string.Empty;
                Barcode = string.Empty;
            }
        }

        private void ToggleAllItems()
        {
            // Balik state
            isCollapsed = !isCollapsed;

            // Tidak lupa panggil StateHasChanged kalau dibutuhkan 
            // (di method Blazor, ini otomatis, tapi kita bisa panggil lagi jika mau)
            StateHasChanged();
        }

        private void CloseAddOnPopup()
        {
            showAddOnPopup = false;
            StateHasChanged();
        }

        private async Task SearchData(string itemno)
        {
            isLoading = true;
            StateHasChanged();

            var updateModelsss = new ItemModel
            {
                ItemNo = itemno
            };

            var acong = new QueryModel<ItemModel>
            {
                Data = updateModelsss,
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var searchResults = await PiditiService.GetItemByItemNoMasterItem(acong, token);

            isLoading = false;

            if (searchResults.isSuccess && searchResults.Data != null && searchResults.Data.Any())
            {

                loadedData = searchResults.Data.ToList();

                IsDetailPopupVisible = true;
            }
            else
            {
                loadedData = new List<Item>();

            }
            StateHasChanged();
        }


    }
}
