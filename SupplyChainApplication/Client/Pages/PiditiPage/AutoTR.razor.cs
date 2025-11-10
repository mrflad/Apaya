using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.PiditiServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Blazored.SessionStorage;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.MainModel;
using System.Globalization;
using SupplyChainApplication.Shared.MainModel.Login;
using Location = SupplyChainApplication.Shared.MainModel.Location;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class AutoTR : ComponentBase
    {
        [Inject] private IJSRuntime JSRuntime { get; set; }
        [Inject] private IPiditiService PiditiService { get; set; }

        /* ---------- BA & detail ---------- */
        private List<ANoBA> PiditiVendorAddItem = new();
        private List<InputContainerNoBA> inputNoBA = new();
        private string selectedInitial = string.Empty;

        public class InputContainerNoBA
        {
            public string SupplierTokoSelectedNoBA { get; set; } = string.Empty;
        }

        private List<ADetailNoBA> originalFileResult = new();
        public List<ADetailNoBA> FileResult { get; set; } = new();

        /* ---------- modal & selection ---------- */
        private bool isNoKoliInitial = false;
        private bool selectAll;
        private Dictionary<string, bool> selectedNoKoli = new();

        /* ---------- result display ---------- */
        private bool showDetailInputs = false;
        private List<ADetailNoBA> SelectedDisplayItems = new();

        /* ---------- qty validation (existing, per ItemNo – tetap) ---------- */
        private Dictionary<string, string> MaxQtyByItem = new();
        private Dictionary<string, string> UserQtyByItem = new();
        private string GetUserQty(string itemNo) => UserQtyByItem.TryGetValue(itemNo, out var v) ? v : "";

        /* ---------- qty per-baris (untuk base & split) ---------- */
        private readonly Dictionary<string, string> MaxQtyByRowKey = new();
        private readonly Dictionary<string, string> UserQtyByRowKey = new();
        private readonly Dictionary<ADetailNoBA, string> RowKeyMap = new();
        private string GetOrCreateRowKey(ADetailNoBA r)
        {
            if (!RowKeyMap.TryGetValue(r, out var k))
            {
                k = Guid.NewGuid().ToString("N");
                RowKeyMap[r] = k;
            }
            return k;
        }
        private string GetUserQtyByRow(ADetailNoBA r)
            => UserQtyByRowKey.TryGetValue(GetOrCreateRowKey(r), out var v) ? v : "";

        private string message = "";
        private bool isLoading = true;
        public string token;

        private bool showMessageModal = false;
        List<string> DataItemErr = new List<string>();
        private LoginUser user { get; set; } = new LoginUser();
        private Location location = new();

        /* ---------- Tambahan: modal konfirmasi Ganti Seri ---------- */
        private bool showSerialPromptModal = false;
        private Action onSerialPromptYes;
        private Action onSerialPromptNo;

        private void AskChangeSerial(Action yesAction, Action noAction = null)
        {
            onSerialPromptYes = yesAction;
            onSerialPromptNo = noAction ?? (() => { });
            showSerialPromptModal = true;
            StateHasChanged();
        }
        private void SerialPromptYes()
        {
            showSerialPromptModal = false;
            onSerialPromptYes?.Invoke();
        }
        private void SerialPromptNo()
        {
            showSerialPromptModal = false;
            onSerialPromptNo?.Invoke();
        }

        // Group yang centang di modal dan minta ganti seri (key: ItemNo||ShipmentId)
        private readonly HashSet<string> UseCustomSerialGroupKeys = new(StringComparer.OrdinalIgnoreCase);

        // Per-baris (RowKey) apakah gunakan input "Seri Baru" dan nilai serinya
        private readonly Dictionary<string, bool> UseCustomSerialByRowKey = new();
        private readonly Dictionary<string, string> SerialOverrideByRowKey = new();

        private bool ShouldShowSerialInput(ADetailNoBA r)
        {
            var rk = GetOrCreateRowKey(r);
            return UseCustomSerialByRowKey.TryGetValue(rk, out var b) && b;
        }
        private string GetSerialForRow(ADetailNoBA r)
        {
            var rk = GetOrCreateRowKey(r);
            return SerialOverrideByRowKey.TryGetValue(rk, out var v) ? v : "";
        }
        private void OnSerialInputChanged(ChangeEventArgs e, ADetailNoBA r)
        {
            var rk = GetOrCreateRowKey(r);
            SerialOverrideByRowKey[rk] = e?.Value?.ToString()?.Trim() ?? "";
        }

        private static bool IsItemNoPrefix01(string itemNo)
            => !string.IsNullOrWhiteSpace(itemNo) && itemNo.Trim().Length >= 2 && itemNo.Trim().StartsWith("01");

        private static string SelectGroupKey(ADetailNoBA r)
            => $"{(r.ItemNo ?? "").Trim()}||{(r.ShipmentId ?? "").Trim()}";

        private bool GroupHasPrefix01(string groupKey)
        {
            var parts = groupKey.Split(new[] { "||" }, StringSplitOptions.None);
            var itemNo = parts.Length > 0 ? parts[0] : "";
            return IsItemNoPrefix01(itemNo);
        }

        /* ---------- lifecycle ---------- */
        protected override void OnInitialized()
        {
            isLoading = true;
            if (inputNoBA.Count == 0) inputNoBA.Add(new InputContainerNoBA());
            _ = LoadNomorBAAsync(); // background load
            token = sessionStorage.GetItem<string>("token");
            isLoading = false;
        }

        private async Task LoadNomorBAAsync()
        {
            try
            {
                var p = new ANoBAParam { Toside = loginService.activeUser.location };
                var res = await PiditiService.GetNoBA(
                    new QueryModel<ANoBAParam> { Data = p },
                    sessionStorage.GetItem<string>("token"));

                if (res?.isSuccess == true && res.Data?.Any() == true)
                {
                    PiditiVendorAddItem = res.Data
                        .Select(d => new ANoBA { NomorBA = d.NomorBA })
                        .Distinct()
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                await JSRuntime.InvokeVoidAsync("alert", ex.Message);
            }

            await InvokeAsync(StateHasChanged);
        }

        /* ---------- BA change -> load detail + auto popup ---------- */
        private async Task OnSupplierTokoChanged(ChangeEventArgs e, int idx)
        {
            selectedInitial = e.Value?.ToString()?.Trim() ?? "";
            if (idx < inputNoBA.Count)
                inputNoBA[idx].SupplierTokoSelectedNoBA = selectedInitial;

            if (!string.IsNullOrEmpty(selectedInitial))
                await RefreshDetail(selectedInitial);
        }

        private async Task RefreshDetail(string noBA)
        {
            isLoading = true;
            var q = new QueryModel<ADetailNoBAParam>
            {
                Data = new ADetailNoBAParam
                {
                    TosideId = loginService.activeUser.location,
                    NoBA = noBA
                },
                locationid = Convert.ToInt32(loginService.activeUser.location)
            };

            var res = await PiditiService.GetDataDetailNoBA(q, sessionStorage.GetItem<string>("token"));

            originalFileResult.Clear();
            if (res.isSuccess && res.Data?.Any() == true)
            {
                isLoading = false;
                originalFileResult = res.Data.ToList();
                FileResult = res.Data;

                // Cek: jika semua SISA_QTY == "0"
                if (originalFileResult.All(x => x.SISA_QTY == "0"))
                {
                    await JSRuntime.InvokeVoidAsync("alert", "Tidak ada sisa qty (semua SISA_QTY = 0)");
                    isNoKoliInitial = false;  // jangan buka modal
                }
                else
                {
                    isNoKoliInitial = true;   // buka modal seperti biasa
                }
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", "Data tidak ditemukan");
                isNoKoliInitial = false;
                isLoading = false;
            }

            StateHasChanged();
        }

        /* ---------- popup tombol ---------- */
        private async Task ShowItemModal()
        {
            if (originalFileResult.Count == 0)
            {
                await JSRuntime.InvokeVoidAsync("alert", "Data ItemNo belum tersedia");
                return;
            }
            isNoKoliInitial = true;
        }

        private async Task PrepareAndSubmitData()
        {
            // Ambil NoBA lama dari input datalist yang dipilih user
            var noBALama = inputNoBA
                ?.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.SupplierTokoSelectedNoBA))
                ?.SupplierTokoSelectedNoBA
                ?? string.Empty;

            var header = new InsertHeaderSuggestBarangRusakAutoTR
            {
                ToSiteId = Convert.ToInt32(loginService.activeUser.location),
                Initial = SelectedDisplayItems.FirstOrDefault()?.Initial,
                NoBALama = noBALama
            };

            // Panggil InsertSugest terlebih dulu (kode asli)
            var dataTemp = new HeaderDetailSuggestBarangRusakInsertAutoTR
            {
                HeaderSuggestBarangRusak = header,
                DetailSuggestBarangRusak = new List<InsertDetailSuggestBarangRusak>() // akan diisi dari prepared lines
            };

            await SubmitData(dataTemp);
            StateHasChanged();
        }

        /* ---------- checkbox helpers ---------- */
        private void OnSelectAllChanged(ChangeEventArgs e)
        {
            if (e.Value is bool b) selectAll = b;
            else bool.TryParse(e.Value?.ToString(), out selectAll);

            // PAKAI KEY gabungan ItemNo||ShipmentId
            var allKeys = originalFileResult
                .Select(r => SelectGroupKey(r))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var key in allKeys)
                selectedNoKoli[key] = selectAll;

            if (selectAll)
            {
                var targetKeys = allKeys.Where(GroupHasPrefix01).ToList();
                if (targetKeys.Count > 0)
                {
                    AskChangeSerial(
                        yesAction: () =>
                        {
                            foreach (var k in targetKeys) UseCustomSerialGroupKeys.Add(k);
                            StateHasChanged();
                        },
                        noAction: () =>
                        {
                            foreach (var k in targetKeys) UseCustomSerialGroupKeys.Remove(k);
                            StateHasChanged();
                        }
                    );
                }
            }
        }
        private bool IsChecked(string key) => selectedNoKoli.TryGetValue(key, out var v) && v;

        private void OnSelectItem(ChangeEventArgs e, string key)
        {
            bool val = false;
            if (e.Value is bool b) val = b;
            else bool.TryParse(e.Value?.ToString(), out val);

            selectedNoKoli[key] = val;

            // Jika dicentang dan prefix "01" -> tanya ganti seri
            if (val && GroupHasPrefix01(key))
            {
                AskChangeSerial(
                    yesAction: () =>
                    {
                        UseCustomSerialGroupKeys.Add(key);
                        StateHasChanged();
                    },
                    noAction: () =>
                    {
                        UseCustomSerialGroupKeys.Remove(key);
                        StateHasChanged();
                    }
                );
            }
            else if (!val)
            {
                // Uncheck -> hilangkan penanda
                UseCustomSerialGroupKeys.Remove(key);
            }
        }

        /* ---------- Proses ---------- */
        private void OnProsesClicked()
        {
            SelectedDisplayItems = originalFileResult
                .Where(r => selectedNoKoli.TryGetValue(SelectGroupKey(r), out var v) && v)
                .ToList();

            if (!SelectedDisplayItems.Any())
            {
                JSRuntime.InvokeVoidAsync("alert", "Pilih minimal satu koli");
                return;
            }

            // (existing per-ItemNo – tetap)
            MaxQtyByItem = SelectedDisplayItems.ToDictionary(k => k.ItemNo, v => v.TotalQty ?? "0");
            UserQtyByItem = SelectedDisplayItems.ToDictionary(k => k.ItemNo, _ => "");

            // --- INIT qty per-baris & tujuan per-baris ---
            MaxQtyByRowKey.Clear();
            UserQtyByRowKey.Clear();
            RowKeyMap.Clear();
            DestinationByRowKey.Clear();
            ExtraAllocsByRowKey.Clear();

            foreach (var r in SelectedDisplayItems)
            {
                var key = GetOrCreateRowKey(r);
                var max = string.IsNullOrWhiteSpace(r.SISA_QTY) ? "0" : r.SISA_QTY.Trim();
                MaxQtyByRowKey[key] = max;
                UserQtyByRowKey[key] = ""; // user isi sendiri

                // Aktifkan input "Seri Baru" bila groupnya ditandai
                var selectGroup = SelectGroupKey(r);
                if (UseCustomSerialGroupKeys.Contains(selectGroup))
                    UseCustomSerialByRowKey[key] = true;
            }

            showDetailInputs = true;
            isNoKoliInitial = false;
        }

        /* ---------- qty validation (existing by ItemNo) ---------- */
        private async Task OnQtyChanged(ChangeEventArgs e, string itemNo)
        {
            var v = e.Value?.ToString()?.Trim() ?? "";
            UserQtyByItem[itemNo] = v;

            if (!decimal.TryParse(v, out var user)) return;
            decimal.TryParse(MaxQtyByItem[itemNo], out var max);
            if (user > max)
            {
                await JSRuntime.InvokeVoidAsync("alert", "TIDAK BOLEH LEBIH BESAR");
                UserQtyByItem[itemNo] = "";
                StateHasChanged();
            }
        }

        /* ---------- qty validation per-baris (BASE) ---------- */
        private async Task OnQtyChangedByRow(ChangeEventArgs e, ADetailNoBA r)
        {
            var rk = GetOrCreateRowKey(r);
            var v = e.Value?.ToString()?.Trim() ?? "";
            UserQtyByRowKey[rk] = v;

            if (!decimal.TryParse(v, NumberStyles.Any, CultureInfo.InvariantCulture, out var user)) return;

            var max = MaxForRow(r);
            var sumOthers = SumAllocations(r, excludeBase: true); // hanya alokasi tambahan
            var allowed = Math.Max(0, max - sumOthers);

            if (user > allowed)
            {
                await JSRuntime.InvokeVoidAsync("alert", $"Total qty split tidak boleh melebihi SISA_QTY ({max}). Sisa yang boleh dialokasikan: {allowed}.");
                UserQtyByRowKey[rk] = allowed.ToString(CultureInfo.InvariantCulture);
                StateHasChanged();
            }
        }

        private string ResolveLocationNameToko(string siteId)
        {
            var matchedLocation = loginService.locationsList
                .FirstOrDefault(loc => loc.locationId == siteId);

            return matchedLocation?.locationName ?? siteId;
        }

        private string GetKeteranganTampil(ADetailNoBA row)
        {
            if (row == null) return string.Empty;

            var ketOri = (row.KeteranganBarang ?? string.Empty).Trim();
            var ketUpper = ketOri.ToUpperInvariant();

            decimal sisa = 0m;
            var sisaStr = row.SISA_QTY?.Trim() ?? "0";
            if (!decimal.TryParse(sisaStr, NumberStyles.Any, CultureInfo.InvariantCulture, out sisa))
                decimal.TryParse(sisaStr, NumberStyles.Any, CultureInfo.CurrentCulture, out sisa);

            if (sisa < 0)
                return "BARANG KURANG";

            if (sisa > 0)
            {
                if (ketUpper == "BARANG RUSAK" || ketUpper == "BARANG CACAT")
                    return ketOri;

                if (ketUpper == "BARANG NORMAL")
                    return "BARANG LEBIH";

                return ketOri;
            }

            return ketOri;
        }

        private async void getLocationsByCompany()
        {
            try
            {
                user.companyId = 1;

                location.Condition = $"a.CompanyId=1";
                location.PageIndex = 1;
                location.PageSize = 100;
                location.FieldOrder = "a.CompanyId";
                location.MethodOrder = "ASC";

                var res = await loginService.getCompanyLocation(location);

                if (res.isSuccess)
                {
                    user.locationId = "99999";
                    loginService.locationsList = res.Data;
                }
                else
                {
                    user.locationId = "99999";
                }
            }
            catch (Exception ex)
            {
                _ = ex.ToString();
            }
            StateHasChanged();
        }

        // --- Tujuan per baris (base) ---
        private readonly Dictionary<string, string> DestinationByRowKey = new(); // RowKey (GUID) -> locationId

        // key unik per baris (supaya tidak saling terkait)
        private static string LineKey(ADetailNoBA r)
            => $"{r.ItemNo}||{r.Lottable2}||{r.ShipmentId}";

        // ambil tujuan yang dipilih user untuk baris tsb. fallback: pakai user.locationId (atau "" jika belum ada)
        private string GetDestination(ADetailNoBA r)
        {
            var rowKey = GetOrCreateRowKey(r);
            if (DestinationByRowKey.TryGetValue(rowKey, out var v) && !string.IsNullOrWhiteSpace(v))
                return v;

            return string.IsNullOrWhiteSpace(user.locationId) ? "" : user.locationId;
        }

        // set tujuan ketika user ganti dropdown
        private void OnDestinationChanged(ChangeEventArgs e, ADetailNoBA r)
        {
            var rowKey = GetOrCreateRowKey(r);
            DestinationByRowKey[rowKey] = e?.Value?.ToString() ?? "";
        }

        /* ---------- Split allocations (tanpa duplikasi baris) ---------- */
        private sealed class SplitAlloc
        {
            public string Id { get; } = Guid.NewGuid().ToString("N");
            public string Destination { get; set; } = "";
            public string Qty { get; set; } = "";

            // tambahan untuk seri split
            public bool UseCustomSerial { get; set; } = false;
            public string Serial { get; set; } = "";
        }

        private readonly Dictionary<string, List<SplitAlloc>> ExtraAllocsByRowKey = new(); // RowKey -> list alokasi

        private List<SplitAlloc> GetExtraAllocs(ADetailNoBA r)
        {
            var rk = GetOrCreateRowKey(r);
            if (!ExtraAllocsByRowKey.TryGetValue(rk, out var list))
            {
                list = new List<SplitAlloc>();
                ExtraAllocsByRowKey[rk] = list;
            }
            return list;
        }

        private static decimal ParseDec(string s)
        {
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var d)) return d;
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out d)) return d;
            return 0m;
        }

        private decimal MaxForRow(ADetailNoBA r)
        {
            var key = GetOrCreateRowKey(r);
            return MaxQtyByRowKey.TryGetValue(key, out var s) ? ParseDec(s) : 0m;
        }

        private decimal SumAllocations(ADetailNoBA r, string exceptAllocId = null, bool excludeBase = false)
        {
            var rk = GetOrCreateRowKey(r);
            decimal total = 0m;

            if (!excludeBase)
            {
                var baseQty = UserQtyByRowKey.TryGetValue(rk, out var q) ? ParseDec(q) : 0m;
                total += baseQty;
            }

            foreach (var a in GetExtraAllocs(r))
            {
                if (!string.IsNullOrEmpty(exceptAllocId) && a.Id == exceptAllocId) continue;
                total += ParseDec(a.Qty);
            }
            return total;
        }

        private void OnSplitSisa(ADetailNoBA r)
        {
            if (!int.TryParse(r.SISA_QTY?.Trim(), out var sisa) || sisa <= 1)
                return;

            // Tambahkan satu alokasi baru (tidak menggandakan baris)
            var alloc = new SplitAlloc
            {
                Destination = GetDestination(r), // default sama dengan base
                Qty = "" // user isi sendiri
            };
            GetExtraAllocs(r).Add(alloc);

            // Jika item prefix "01" -> tanya ganti seri untuk split
            if (IsItemNoPrefix01(r.ItemNo))
            {
                AskChangeSerial(
                    yesAction: () =>
                    {
                        alloc.UseCustomSerial = true;
                        StateHasChanged();
                    },
                    noAction: () =>
                    {
                        alloc.UseCustomSerial = false;
                        StateHasChanged();
                    }
                );
            }

            StateHasChanged();
        }

        private void RemoveExtraAlloc(ADetailNoBA r, string allocId)
        {
            var list = GetExtraAllocs(r);
            var idx = list.FindIndex(a => a.Id == allocId);
            if (idx >= 0) list.RemoveAt(idx);
            StateHasChanged();
        }

        private void OnDestinationChangedExtra(ChangeEventArgs e, ADetailNoBA r, string allocId)
        {
            var list = GetExtraAllocs(r);
            var a = list.FirstOrDefault(x => x.Id == allocId);
            if (a != null) a.Destination = e?.Value?.ToString() ?? "";
        }

        private void OnSerialInputChangedExtra(ChangeEventArgs e, ADetailNoBA r, string allocId)
        {
            var list = GetExtraAllocs(r);
            var a = list.FirstOrDefault(x => x.Id == allocId);
            if (a != null) a.Serial = e?.Value?.ToString()?.Trim() ?? "";
        }

        private async Task OnQtyChangedByRowExtra(ChangeEventArgs e, ADetailNoBA r, string allocId)
        {
            var list = GetExtraAllocs(r);
            var a = list.FirstOrDefault(x => x.Id == allocId);
            if (a == null) return;

            var v = e.Value?.ToString()?.Trim() ?? "";
            a.Qty = v;

            if (!decimal.TryParse(v, NumberStyles.Any, CultureInfo.InvariantCulture, out var user)) return;

            var max = MaxForRow(r);
            var sumOthers = SumAllocations(r, exceptAllocId: allocId, excludeBase: false);
            var allowed = Math.Max(0, max - sumOthers);

            if (user > allowed)
            {
                await JSRuntime.InvokeVoidAsync("alert", $"Total qty split tidak boleh melebihi SISA_QTY ({max}). Sisa yang boleh dialokasikan: {allowed}.");
                a.Qty = allowed.ToString(CultureInfo.InvariantCulture);
                StateHasChanged();
            }
        }

        private void OnRemoveRow(ADetailNoBA r)
        {
            // group key = saudara (ItemNo + Lottable2 + ShipmentId)
            var groupKey = LineKey(r);

            // qty baris yang dihapus
            int removedQty = 0;
            int.TryParse(r.SISA_QTY?.Trim(), out removedQty);

            // saudara lain (kecuali r)
            var siblings = SelectedDisplayItems
                .Where(x => !object.ReferenceEquals(x, r) && LineKey(x) == groupKey)
                .ToList();

            // bersihkan mapping per-baris (qty, tujuan & alokasi) untuk 'r'
            if (RowKeyMap.TryGetValue(r, out var rowKey))
            {
                MaxQtyByRowKey.Remove(rowKey);
                UserQtyByRowKey.Remove(rowKey);
                DestinationByRowKey.Remove(rowKey);
                ExtraAllocsByRowKey.Remove(rowKey);
                RowKeyMap.Remove(r);

                // state seri juga dibersihkan
                UseCustomSerialByRowKey.Remove(rowKey);
                SerialOverrideByRowKey.Remove(rowKey);
            }

            // hapus baris
            var removed = SelectedDisplayItems.Remove(r);

            // jika ada saudara dan qty di-merge ke saudara pertama (opsional, tetap seperti logic lama)
            if (removed && removedQty > 0 && siblings.Count > 0)
            {
                var target = siblings
                    .OrderBy(x => SelectedDisplayItems.IndexOf(x)) // paling awal muncul
                    .First();

                int targetQty = 0;
                int.TryParse(target.SISA_QTY?.Trim(), out targetQty);

                var newQty = targetQty + removedQty;
                target.SISA_QTY = newQty.ToString();

                // update batas maksimum qty untuk baris target
                var targetKey = GetOrCreateRowKey(target);
                MaxQtyByRowKey[targetKey] = target.SISA_QTY ?? "0";
                // tujuan & alokasi baris target tidak diubah
            }

            StateHasChanged();
        }

        /* ---------- Accordion state ---------- */
        private readonly HashSet<string> openGroups = new(StringComparer.OrdinalIgnoreCase);
        private bool IsGroupOpen(string key) => openGroups.Contains(key);
        private void ToggleGroup(string key)
        {
            // single-open
            openGroups.Clear();
            openGroups.Add(key);
        }

        private static string SlugifyId(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "x";
            var cleaned = new string(raw.Where(ch => char.IsLetterOrDigit(ch) || ch == '-' || ch == '_').ToArray());
            if (string.IsNullOrEmpty(cleaned)) cleaned = "x";
            if (char.IsDigit(cleaned[0])) cleaned = "c-" + cleaned;
            return cleaned;
        }

        /* ---------- Lottable (Seri) efektif ---------- */
        private string EffectiveLottableBase(ADetailNoBA r)
        {
            var rk = GetOrCreateRowKey(r);
            if (UseCustomSerialByRowKey.TryGetValue(rk, out var use) && use)
            {
                if (SerialOverrideByRowKey.TryGetValue(rk, out var ser) && !string.IsNullOrWhiteSpace(ser))
                    return ser.Trim();
            }
            return (r.Lottable2 ?? "").Trim();
        }
        private string EffectiveLottableSplit(ADetailNoBA r, SplitAlloc a)
        {
            if (a?.UseCustomSerial == true && !string.IsNullOrWhiteSpace(a.Serial))
                return a.Serial.Trim();
            return (r.Lottable2 ?? "").Trim();
        }

        /* ---------- SUBMIT ---------- */
        private async Task SubmitData(HeaderDetailSuggestBarangRusakInsertAutoTR data)
        {
            isLoading = true;

            string alertMsg = null; // akan diisi dan selalu ditampilkan
            ResultModel<Root> combinedDocumentResult = null;

            try
            {
                // =========================================================
                // 1) AGREGASI TOTAL PER (TRIPLE KEY + DESTINATION) untuk InsertSuggest
                //    Triple: ItemNo + Lottable(efektif) + ShipmentId
                // =========================================================
                var filteredItems = SelectedDisplayItems
                    .Where(item => item.SISA_QTY != "0")
                    .ToList();

                var totalByTriplePerDest = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
                var sampleByTriple = new Dictionary<string, (ADetailNoBA sample, string lot)>(StringComparer.OrdinalIgnoreCase);

                const string SEP = "§§";
                string Triple(string itemNo, string lot, string ship)
                    => $"{(itemNo ?? "").Trim()}||{(lot ?? "").Trim()}||{(ship ?? "").Trim()}";

                foreach (var item in filteredItems)
                {
                    decimal sisa = ParseDec(item.SISA_QTY);
                    decimal baseQty = ParseDec(GetUserQtyByRow(item));
                    decimal splitSum = GetExtraAllocs(item).Sum(a => ParseDec(a.Qty));
                    decimal totalUser = Math.Abs(baseQty) + Math.Abs(splitSum);

                    // ----------------- VALIDATION (per baris) -----------------
                    if (sisa < 0m)
                    {
                        if (totalUser > 0m)
                        {
                            alertMsg = $"Item {item.ItemNo}: Sisa Total Qty = {sisa}. Tidak boleh mengirim qty positif.";
                            return; // akan tetap clear di finally
                        }
                    }
                    else
                    {
                        if (totalUser > sisa)
                        {
                            alertMsg = $"Item {item.ItemNo}: Total Qty ({totalUser}) melebihi Sisa Total Qty ({sisa}).";
                            return;
                        }
                    }
                    // ----------------------------------------------------------

                    var destBase = GetDestination(item) ?? string.Empty;

                    // --- BASE alokasi (pakai lottable efektif base) ---
                    if (baseQty > 0)
                    {
                        var lotBase = EffectiveLottableBase(item);
                        var triple = Triple(item.ItemNo, lotBase, item.ShipmentId);
                        var keyTD = triple + SEP + destBase;

                        if (!totalByTriplePerDest.ContainsKey(keyTD)) totalByTriplePerDest[keyTD] = 0m;
                        totalByTriplePerDest[keyTD] += Math.Abs(baseQty);

                        if (!sampleByTriple.ContainsKey(triple))
                            sampleByTriple[triple] = (item, lotBase);
                    }

                    // --- SPLIT alokasi (tiap split bisa beda seri efektif) ---
                    foreach (var alloc in GetExtraAllocs(item))
                    {
                        var q = ParseDec(alloc.Qty);
                        if (q <= 0) continue;

                        var lotSplit = EffectiveLottableSplit(item, alloc);
                        var triple = Triple(item.ItemNo, lotSplit, item.ShipmentId);
                        var keyTD = triple + SEP + (alloc.Destination ?? string.Empty);

                        if (!totalByTriplePerDest.ContainsKey(keyTD)) totalByTriplePerDest[keyTD] = 0m;
                        totalByTriplePerDest[keyTD] += Math.Abs(q);

                        if (!sampleByTriple.ContainsKey(triple))
                            sampleByTriple[triple] = (item, lotSplit);
                    }
                }

                // Bangun detail utk InsertSuggest (gunakan lot efektif per triple)
                var suggestDetails = new List<InsertDetailSuggestBarangRusak>();
                foreach (var kv in totalByTriplePerDest)
                {
                    var idxSep = kv.Key.LastIndexOf(SEP, StringComparison.Ordinal);
                    var triple = idxSep >= 0 ? kv.Key.Substring(0, idxSep) : kv.Key;

                    var sample = sampleByTriple[triple];
                    suggestDetails.Add(new InsertDetailSuggestBarangRusak
                    {
                        WaveNumber = 0,
                        ShipmentId = sample.sample.ShipmentId,
                        ItemNo = sample.sample.ItemNo,
                        Description = sample.sample.Description,
                        Lottable2 = sample.lot,                 // <-- seri efektif
                        TotalQty = kv.Value,
                        UOM = sample.sample.UOM,
                        KeteranganBarang = sample.sample.KeteranganBarang,
                        Decision = sample.sample.StatusBarang
                    });
                }

                // inject ke data yg akan dikirim
                data.DetailSuggestBarangRusak = suggestDetails;

                // =========================================================
                // 2) CALL InsertSuggestBarangRusakTokoAutoTR
                // =========================================================
                var acong = new QueryModel<HeaderDetailSuggestBarangRusakInsertAutoTR>
                {
                    Data = data,
                    userEmail = loginService.activeUser.userName.ToString(),
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                var result = await PiditiService.InsertSugestBarangRusakTokoAutoTR(acong, token);
                var firstRow = result?.Data?.FirstOrDefault();
                var msg = firstRow?.SentStatus?.ToString() ?? "GAGAL";

                if (!string.Equals(firstRow?.SentStatus, "BERHASIL", StringComparison.OrdinalIgnoreCase))
                {
                    alertMsg = $"{msg}. Melebihi QTY atau Lottable tidak sesuai.";
                    return;
                }

                // =========================================================
                // 3) Siapkan pengiriman AutoTR berdasarkan TUJUAN (Store)
                //    - Group per lokasi yg sama
                // =========================================================
                var insertReturns = result.Data ?? new List<DetailDataInsertReturn>();

                string Key3(string itemNo, string lottable, string shipmentId)
                    => $"{(itemNo ?? "").Trim()}||{(lottable ?? "").Trim()}||{(shipmentId ?? "").Trim()}";

                var mapByTriple = new Dictionary<string, DetailDataInsertReturn>(StringComparer.OrdinalIgnoreCase);
                foreach (var r in insertReturns)
                {
                    var k = Key3(r.ItemNo, r.Lottable, r.ShipmentId);
                    if (!mapByTriple.ContainsKey(k)) mapByTriple[k] = r;
                }

                var mapByItem = insertReturns
                    .GroupBy(r => (r.ItemNo ?? "").Trim(), StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

                var autoTRByItem = insertReturns
                    .Where(r => !string.IsNullOrWhiteSpace(r.AutoTRBARunningNumber))
                    .GroupBy(r => (r.ItemNo ?? "").Trim(), StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(
                        g => g.Key,
                        g => g.First().AutoTRBARunningNumber.Trim(),
                        StringComparer.OrdinalIgnoreCase
                    );

                var autoTRByCategory = insertReturns
                    .Where(r => !string.IsNullOrWhiteSpace(r.ItemNo))
                    .GroupBy(r =>
                    {
                        var ino = r.ItemNo.Trim();
                        return ino.Length >= 2 ? ino.Substring(0, 2) : ino;
                    }, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => (x.AutoTRBARunningNumber ?? "").Trim())
                              .FirstOrDefault(s => !string.IsNullOrWhiteSpace(s)) ?? string.Empty,
                        StringComparer.OrdinalIgnoreCase
                    );

                var preparedLines = new List<(string Store, string SourceOfSupplied, string CategoryCode, string AutoTR, SourceLine Line)>();

                foreach (var item in filteredItems)
                {
                    var itemNoSafe = item.ItemNo ?? string.Empty;
                    var shipmentSafe = item.ShipmentId ?? string.Empty;

                    var categoryCodeFromItemNo = itemNoSafe.Length >= 2
                        ? itemNoSafe.Substring(0, 2)
                        : itemNoSafe;

                    // === BASE alokasi ===
                    var baseQty = ParseDec(GetUserQtyByRow(item));
                    var baseDest = GetDestination(item);
                    var lotBase = EffectiveLottableBase(item);

                    DetailDataInsertReturn ret = null;
                    mapByTriple.TryGetValue(Key3(itemNoSafe, lotBase, shipmentSafe), out ret);
                    if (ret == null) mapByItem.TryGetValue(itemNoSafe.Trim(), out ret);

                    var baNewFromReturn = (ret?.BANew ?? ret?.MESSAGE ?? "").Trim();
                    var baNewReturn = (ret?.MESSAGE ?? "").Trim();

                    string autoTR = string.Empty;
                    if (!string.IsNullOrWhiteSpace(ret?.AutoTRBARunningNumber))
                        autoTR = ret.AutoTRBARunningNumber.Trim();
                    else if (autoTRByItem.TryGetValue(itemNoSafe.Trim(), out var byItemAutoTr))
                        autoTR = byItemAutoTr;

                    if (baseQty > 0)
                    {
                        preparedLines.Add((
                            Store: baseDest,
                            SourceOfSupplied: loginService.activeUser?.location ?? string.Empty,
                            CategoryCode: categoryCodeFromItemNo,
                            AutoTR: autoTR,
                            Line: new SourceLine
                            {
                                LineType = 2,
                                ItemNo = itemNoSafe,
                                Quantity = baseQty < 0 ? (int)(-baseQty) : (int)baseQty,
                                UnitofMeasureCode = item.UOM ?? string.Empty,
                                ItemBonus = false,
                                LotNo = lotBase,                     // <-- seri efektif
                                ShipmentId = shipmentSafe,
                                username = loginService.activeUser?.userName,
                                BaSistem = baNewReturn,
                                storenya = baseDest,
                                Asalnya = loginService.activeUser?.location ?? string.Empty,
                                UOM = item.UOM,
                                TotalQty = item.TotalQty,
                                OriginalTRNo = "",
                                BANew = baNewFromReturn,
                                Initial = item.Initial,
                                ItemName = item.Description
                            }
                        ));
                    }

                    // === SPLIT alokasi ===
                    foreach (var alloc in GetExtraAllocs(item))
                    {
                        var q = ParseDec(alloc.Qty);
                        if (q <= 0) continue;

                        var dest = alloc.Destination ?? string.Empty;
                        var lotSplit = EffectiveLottableSplit(item, alloc);

                        ret = null;
                        mapByTriple.TryGetValue(Key3(itemNoSafe, lotSplit, shipmentSafe), out ret);
                        if (ret == null) mapByItem.TryGetValue(itemNoSafe.Trim(), out ret);

                        baNewFromReturn = (ret?.BANew ?? ret?.MESSAGE ?? "").Trim();
                        baNewReturn = (ret?.MESSAGE ?? "").Trim();

                        autoTR = string.Empty;
                        if (!string.IsNullOrWhiteSpace(ret?.AutoTRBARunningNumber))
                            autoTR = ret.AutoTRBARunningNumber.Trim();
                        else if (autoTRByItem.TryGetValue(itemNoSafe.Trim(), out var byItemAutoTr2))
                            autoTR = byItemAutoTr2;

                        preparedLines.Add((
                            Store: dest,
                            SourceOfSupplied: loginService.activeUser?.location ?? string.Empty,
                            CategoryCode: categoryCodeFromItemNo,
                            AutoTR: autoTR,
                            Line: new SourceLine
                            {
                                LineType = 2,
                                ItemNo = itemNoSafe,
                                Quantity = q < 0 ? (int)(-q) : (int)q,
                                UnitofMeasureCode = item.UOM ?? string.Empty,
                                ItemBonus = false,
                                LotNo = lotSplit,                     // <-- seri efektif
                                ShipmentId = shipmentSafe,
                                username = loginService.activeUser?.userName,
                                BaSistem = baNewReturn,
                                storenya = dest,
                                Asalnya = loginService.activeUser?.location ?? string.Empty,
                                UOM = item.UOM,
                                TotalQty = item.TotalQty,
                                OriginalTRNo = "",
                                BANew = baNewFromReturn,
                                Initial = item.Initial,
                                ItemName = item.Description
                            }
                        ));
                    }
                }

                // ===== Group per LOKASI (Store) =====
                var groupedByStore = preparedLines
                    .GroupBy(x => x.Store ?? string.Empty, StringComparer.OrdinalIgnoreCase);

                var combinedDocumentList = new List<Document>();

                foreach (var group in groupedByStore)
                {
                    var sourceLines = group.Select(g => g.Line).ToList();

                    // AutoTR (opsional): ambil pertama yang tidak kosong
                    var externalDocNo = group
                        .Select(g => g.AutoTR)
                        .FirstOrDefault(s => !string.IsNullOrWhiteSpace(s)) ?? string.Empty;

                    // CategoryCode untuk dokumen: ambil yang pertama saja
                    var catKey = group.Select(g => g.CategoryCode).FirstOrDefault() ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(externalDocNo))
                    {
                        if (autoTRByCategory.TryGetValue(catKey, out string catAutoTr)
                            && !string.IsNullOrWhiteSpace(catAutoTr))
                        {
                            externalDocNo = catAutoTr;
                        }
                    }

                    // BANew dari salah satu line (konsisten pola lama)
                    var baNewFromReturn2 = sourceLines
                        .Select(sl => (sl.BANew ?? string.Empty).Trim())
                        .FirstOrDefault(s => !string.IsNullOrWhiteSpace(s)) ?? string.Empty;

                    var storeVal = group.Key;
                    var sosVal = group.Select(g => g.SourceOfSupplied).FirstOrDefault()
                                   ?? (loginService.activeUser?.location ?? string.Empty);

                    var doc = new Document
                    {
                        Id = Guid.NewGuid(),
                        DocumentNo = string.Empty,
                        Store = storeVal,
                        SourceId = 8,
                        SourceofSupplied = sosVal,
                        CategoryCode = catKey,
                        ExternalDocumentNo = baNewFromReturn2,
                        IsXDock = false,
                        SourceofSuppliedType = 0,
                        SourceLines = sourceLines
                    };
                    combinedDocumentList.Add(doc);
                }

                // =========================================================
                // 4) SEND AutoTR (group per lokasi sesuai pilihan user)
                // =========================================================
                if (combinedDocumentList.Any())
                {
                    combinedDocumentResult = await PiditiService.SendAutoTR(token, combinedDocumentList);

                    if (!combinedDocumentResult.isSuccess)
                    {
                        var detail = combinedDocumentResult.Data?.Data != null
                            ? JsonConvert.SerializeObject(combinedDocumentResult.Data.Data)
                            : JsonConvert.SerializeObject(combinedDocumentResult.Data?.ErrorResult);

                        alertMsg = "AutoTR gagal dikirim. Detail: " + detail;
                        return;
                    }
                }

                // Sukses semua
                alertMsg = "Data berhasil dikirimkan.";
                return;
            }
            catch (Exception ex)
            {
                alertMsg = "Terjadi kesalahan: " + ex.Message;
                return;
            }
            finally
            {
                // --- SELALU CLEAR STATE APA PUN HASILNYA ---
                SelectedDisplayItems.Clear();
                showDetailInputs = false;
                originalFileResult.Clear();
                selectedNoKoli.Clear();
                MaxQtyByItem.Clear();
                UserQtyByItem.Clear();
                selectAll = false;
                isNoKoliInitial = false;

                MaxQtyByRowKey.Clear();
                UserQtyByRowKey.Clear();
                RowKeyMap.Clear();
                DestinationByRowKey.Clear();
                ExtraAllocsByRowKey.Clear();
                UseCustomSerialGroupKeys.Clear();
                UseCustomSerialByRowKey.Clear();
                SerialOverrideByRowKey.Clear();

                selectedInitial = string.Empty;
                if (inputNoBA.Count > 0) inputNoBA[0].SupplierTokoSelectedNoBA = string.Empty;

                message = alertMsg;           // kalau Anda tetap pakai modal, ini bisa dipakai
                showMessageModal = false;     // fokus pakai alert sesuai permintaan

                isLoading = false;

                // tampilkan ALERT (wajib)
                await JSRuntime.InvokeVoidAsync("alert", string.IsNullOrWhiteSpace(alertMsg) ? "Proses selesai." : alertMsg);

                // refresh nomor BA sesudah bersih
                await LoadNomorBAAsync();

                StateHasChanged();
            }
        }


        /* ---------- DELETE ---------- */
        private void OnDelete(int idx)
        {
            // Clear semua yang terkait dengan pilihan sebelumnya
            SelectedDisplayItems.Clear();
            showDetailInputs = false;

            originalFileResult.Clear();
            selectedNoKoli.Clear();
            MaxQtyByItem.Clear();
            UserQtyByItem.Clear();

            // bersihkan qty per-baris juga
            MaxQtyByRowKey.Clear();
            UserQtyByRowKey.Clear();
            RowKeyMap.Clear();
            DestinationByRowKey.Clear();
            ExtraAllocsByRowKey.Clear();

            // bersihkan state seri
            UseCustomSerialGroupKeys.Clear();
            UseCustomSerialByRowKey.Clear();
            SerialOverrideByRowKey.Clear();

            selectAll = false;
            isNoKoliInitial = false;

            // Hapus nilai input NoBA yang sedang aktif
            if (idx < inputNoBA.Count)
                inputNoBA[idx].SupplierTokoSelectedNoBA = string.Empty;

            StateHasChanged();
        }
    }
}
