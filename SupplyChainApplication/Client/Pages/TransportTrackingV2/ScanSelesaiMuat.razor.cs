using Blazored.SessionStorage;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using Irony.Parsing;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.TransportTrackingV2;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.TransportTrackingV2;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;


namespace SupplyChainApplication.Client.Pages.TransportTrackingV2
{
    public partial class ScanSelesaiMuat : ComponentBase
    {
        [Inject] public ITransportTrackingV2Service TransportTrackingV2 { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        [Inject]
        public ISyncSessionStorageService SessionStorage { get; set; }

        private string errorMessage;

        private bool isLoading = false;
        private bool showMessageModal = false;
        private string message = "";

        // Navigation step
        private int currentStep = 1;

        List<LoadingManifestEntry> loadingManifestEntries = new List<LoadingManifestEntry>();
        List<InitialEntry> initialEntries = new List<InitialEntry>();
        private List<NokoliEntry> nokoliEntries = new List<NokoliEntry>(); // ✅ List kosong

        private string _nopolisiselesaimuat = string.Empty;
        private string _nosjKoli = string.Empty;


        private string _qtykoli = string.Empty;

        private string _rtg = string.Empty;

        private string _safetycheck = string.Empty;

        private string _checker = string.Empty;

        private string _operator = string.Empty;
        private string _note = string.Empty;

        private string _jumlahpalet = string.Empty;
        private string _jumlahboxkoli = string.Empty;
        List<TransportTrackingTypeFileDC> TransportTrackingTypeFileSelesaiMuat = new List<TransportTrackingTypeFileDC>();

        private Guid inputFileId = Guid.NewGuid();
        private string token;

        private ReturnMessageCekLM dataCekLM = null;
        private bool showDataInfo = false;

        private LoginUser user { get; set; } = new LoginUser();
        // TAMBAHKAN 3 VARIABEL INI:
        private string primaryOutboundId = string.Empty;

        private string primaryOtsid = string.Empty;
        private string toSiteId = string.Empty;
        private string toSiteName = string.Empty;
        private bool hasInitialFetch = false;

        // NEW: pending storage untuk menyimpan Outbound/ToSite sementara saat modal konfirmasi
        private string pendingOutboundId = string.Empty;
        private string pendingToSiteId = string.Empty;
        private string pendingToSiteName = string.Empty;

        private bool isValidated = false;
        private bool isValidating = false;
        private ReconcileOutboundResult? reconcileResult = null;
        // Item CLOB yang dipakai untuk menampilkan JumlahTR, JumlahNoki, dan ikon match
        private ReturnHasilClop? _selectedClop;

        private bool isDataTidakCLOPOpen = false;
        private string _qtyKoliSuggestion = string.Empty;
        public string QtyKoliSuggestion => _qtyKoliSuggestion;

        private bool isNoKoliAccordionOpen = false;

        private string _jumlahTR = string.Empty;
        private string _jumlahQTYTR = string.Empty;
        private string _jumlahQTYKoli = string.Empty;

        private bool showConfirmLMModal = false;
        private string confirmLMMessage = "Apakah ada Loading Manifest lain yang ingin ditambahkan?";
        private void ToggleAccordion()
        {
            isDataTidakCLOPOpen = !isDataTidakCLOPOpen;
        }
        private string _currentNoKoliInput = string.Empty;
        private bool isDetailKoliOpen = false;
        public class LoadingManifestEntry
        {
            public string NolM { get; set; } = string.Empty;
            private string _nolmCleaned = string.Empty;

            public string NolMCleaned
            {
                get => _nolmCleaned;
                set => _nolmCleaned = value;
            }
        }

        public class NokoliEntry
        {
            public string Nokoli { get; set; } = string.Empty;
        }

        public class InitialEntry
        {
            public string Initial { get; set; } = string.Empty;
        }


        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            isLoading = false;

            // Initialize semua list dengan 1 entry saja
            if (loadingManifestEntries.Count == 0)
            {
                loadingManifestEntries.Add(new LoadingManifestEntry());
            }
            if (initialEntries.Count == 0)
            {
                initialEntries.Add(new InitialEntry());
            }



            await base.OnInitializedAsync();
        }




        protected override void OnInitialized()
        {
            // Initialize dengan minimal 1 entry
            if (loadingManifestEntries.Count == 0)
            {
                loadingManifestEntries.Add(new LoadingManifestEntry());
            }
            if (initialEntries.Count == 0)
            {
                initialEntries.Add(new InitialEntry());
            }


        }
        private void ToggleDetailKoli()
        {
            isDetailKoliOpen = !isDetailKoliOpen;
            StateHasChanged();
        }


        private void ToggleNoKoliAccordion()
        {
            isNoKoliAccordionOpen = !isNoKoliAccordionOpen;
            StateHasChanged();
        }

        public string QtyKoliPlaceholder =>
    string.IsNullOrWhiteSpace(_qtyKoliSuggestion)
        ? "Masukkan Jumlah QTY Koli"
        : $"Masukkan Jumlah QTY Koli (saran: {_qtyKoliSuggestion})";

        private void AddNewLoadingManifestEntry()
        {
            loadingManifestEntries.Add(new LoadingManifestEntry());

            // Reset flag agar bisa fetch ulang
            hasInitialFetch = false;

            // Reset semua data hasil fetch sebelumnya
            NoPolisiSelesaiMuat = string.Empty;
            JumlahTR = string.Empty;
            showDataInfo = false;
            dataCekLM = null;
            primaryOutboundId = string.Empty;
            toSiteId = string.Empty;
            toSiteName = string.Empty;
            errorMessage = string.Empty;

            StateHasChanged();
        }

        public string CurrentNoKoliInput
        {
            get => _currentNoKoliInput;
            set
            {
                _currentNoKoliInput = value;

                // Auto-submit ketika ada value
                if (!string.IsNullOrWhiteSpace(_currentNoKoliInput))
                {
                    var trimmedValue = _currentNoKoliInput.Trim();

                    // Cek apakah sudah ada di list
                    bool isDuplicate = nokoliEntries.Any(x =>
                        string.Equals(x.Nokoli, trimmedValue, StringComparison.OrdinalIgnoreCase));

                    if (!isDuplicate)
                    {
                        // Tambahkan ke list
                        nokoliEntries.Add(new NokoliEntry { Nokoli = trimmedValue });

                        // Kosongkan input
                        _currentNoKoliInput = string.Empty;
                    }
                }
            }
        }


        private async Task RemoveLoadingManifestEntry(int index)
        {
            if (index >= 0 && index < loadingManifestEntries.Count)
            {
                loadingManifestEntries.RemoveAt(index);

                // Reset flag
                hasInitialFetch = false;

                // Cek apakah masih ada LM yang terisi
                var hasFilledEntries = loadingManifestEntries
                    .Any(x => !string.IsNullOrWhiteSpace(x.NolM) && x.NolM.Trim().Length >= 5);

                if (hasFilledEntries)
                {
                    // Jika masih ada LM yang terisi, fetch ulang data dengan LM yang tersisa
                    await InvokeAsync(GetDataNopolLM);
                }
                else
                {
                    // Jika tidak ada LM yang terisi, reset semua data
                    NoPolisiSelesaiMuat = string.Empty;
                    JumlahTR = string.Empty;
                    showDataInfo = false;
                    dataCekLM = null;
                    primaryOutboundId = string.Empty;
                    toSiteId = string.Empty;
                    toSiteName = string.Empty;
                    errorMessage = string.Empty;

                    await InvokeAsync(StateHasChanged);
                }
            }
        }

        private void AddNewInitialEntry()
        {
            initialEntries.Add(new InitialEntry());
            StateHasChanged();
        }

        private void RemoveInitialEntry(int index)
        {
            if (index >= 0 && index < initialEntries.Count)
            {
                initialEntries.RemoveAt(index);
                StateHasChanged();
            }
        }

        private void AddNewNoKoliEntry()
        {
            nokoliEntries.Add(new NokoliEntry());
            StateHasChanged();
        }

        private void RemoveNokoliEntry(int index)
        {
            if (index >= 0 && index < nokoliEntries.Count)
            {
                nokoliEntries.RemoveAt(index);
                StateHasChanged();
            }
        }

        private void GoToNextStep()
        {
            // Validasi sebelum pindah ke step berikutnya
            bool isValid = false;

            switch (currentStep)
            {
                case 1:
                    isValid = ValidateStep1();
                    break;
                case 2:
                    isValid = ValidateStep2();
                    break;
                case 3:
                    isValid = ValidateStep3();
                    break;

                default:
                    isValid = true;
                    break;
            }

            // PERBAIKAN: ubah dari < 4 menjadi < 5 karena ada 5 step
            if (isValid && currentStep < 5)
            {
                currentStep++;
                StateHasChanged();
            }
        }

        private void GoToPreviousStep()
        {
            if (currentStep > 1)
            {
                currentStep--;
                StateHasChanged();
            }
        }

        private bool ValidateStep1()
        {
            // Validasi Loading Manifest




            return true;
        }

        private bool ValidateStep2()
        {
            // Validasi Initial


            return true;
        }

        private bool ValidateStep3()
        {
            // Validasi No Koli


            return true;
        }


        private static bool IsMatchOne(string s)
        {
            var v = (s ?? "").Trim();
            return v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase);
        }
        private static bool IsMatchZero(string s)
        {
            var v = (s ?? "").Trim();
            return v == "0" || v.Equals("false", StringComparison.OrdinalIgnoreCase);
        }

        // --- Ikon ✅ / ❎ sinkron dengan match item pertama DataCLOP --->
        private string MatchIcon
        {
            get
            {
                var m = _selectedClop?.match ?? reconcileResult?.DataCLOP?.FirstOrDefault()?.match;
                if (IsMatchOne(m)) return "✅";
                if (IsMatchZero(m)) return "❎";
                return string.Empty;
            }
        }



        private bool IsNextDisabled
        {
            get
            {
                // Hanya berlaku di Step 1
                if (currentStep != 1) return false;

                // Saat belum/sedang validasi -> disable
                if (isValidating) return true;

                // Belum dilakukan validasi -> disable
                if (!isValidated) return true;

                // Tidak ada hasil CLOB -> disable
                if (reconcileResult?.DataCLOP == null || !reconcileResult.DataCLOP.Any()) return true;

                // Ada salah satu match = 0 -> disable
                if (reconcileResult.DataCLOP.Any(d => IsMatchZero(d.match))) return true;

                // Jika match pertama bukan "1", juga disable (selaras dengan ikon)
                var firstMatch = reconcileResult.DataCLOP.First().match;
                if (!IsMatchOne(firstMatch)) return true;

                // Lolos semua -> boleh Next
                return false;
            }
        }

        private async Task SubmitForm()
        {
            // Validasi final sebelum submit
            if (!ValidateStep3())
            {
                return;
            }

            try
            {
                isLoading = true;


                await Task.Delay(1000);

                message = "Data berhasil disimpan!";
                showMessageModal = true;

                isLoading = false;


            }
            catch (Exception ex)
            {
                isLoading = false;
                message = $"Error: {ex.Message}";
                showMessageModal = true;
            }
        }

        // Optional: Method untuk reset form setelah submit berhasil
        private void ResetForm()
        {
            currentStep = 1;
            loadingManifestEntries.Clear();
            loadingManifestEntries.Add(new LoadingManifestEntry());

            initialEntries.Clear();
            initialEntries.Add(new InitialEntry());

            nokoliEntries.Clear();
            nokoliEntries.Add(new NokoliEntry());

            NoPolisiSelesaiMuat = string.Empty;
            NoSJKoli = string.Empty;
            JumlahTR = string.Empty;
            QTYKoliSelesaiMuat = string.Empty;
            RTGSelesaiMuat = string.Empty;
            SafetyCheck = string.Empty;
            Checker = string.Empty;
            Operator = string.Empty;
            Note = string.Empty;
            JumlahPalet = string.Empty;
            JumlahBoxKoli = string.Empty;
            TransportTrackingTypeFileSelesaiMuat.Clear();

            primaryOutboundId = string.Empty;
            toSiteId = string.Empty;
            toSiteName = string.Empty;
            dataCekLM = null;
            showDataInfo = false;

            StateHasChanged();
        }
        public string NoPolisiSelesaiMuat
        {
            get => _nopolisiselesaimuat;
            set
            {
                var incoming = value ?? string.Empty;
                var cleaned = new string(incoming.Where(c => !char.IsWhiteSpace(c)).ToArray());

                if (string.Equals(_nopolisiselesaimuat, cleaned, StringComparison.Ordinal))
                    return;

                _nopolisiselesaimuat = cleaned;

                // Trigger pencarian otomatis ketika panjang 7/8
                if (_nopolisiselesaimuat.Length == 7 || _nopolisiselesaimuat.Length == 8)
                {
                    _ = InvokeAsync(CekDataNoLMNoPol);
                }
                else
                {
                    errorMessage = string.Empty;

                }

                _ = InvokeAsync(StateHasChanged);
            }

        }

        public string NoSJKoli
        {
            get => _nosjKoli;
            set
            {
                var upper = (value ?? string.Empty).ToUpperInvariant();
                if (_nosjKoli == upper) return;
                _nosjKoli = upper;
                _ = InvokeAsync(StateHasChanged);
            }
        }

        public string JumlahTR
        {
            get => _jumlahTR;
            private set => _jumlahTR = value; // ✅ Private setter, tidak bisa diubah dari luar
        }

        public string JumlahQTYTR
        {
            get => _jumlahQTYTR;
            private set => _jumlahQTYTR = value; // ✅ Private setter, tidak bisa diubah dari luar
        }


        public string JumlahQTYKoli
        {
            get => _jumlahQTYKoli;
            private set => _jumlahQTYKoli = value; // ✅ Private setter, tidak bisa diubah dari luar
        }

        public string QTYKoliSelesaiMuat
        {
            get => _qtykoli;
            set
            {
                var upper = (value ?? string.Empty).ToUpperInvariant();
                if (_qtykoli == upper) return;
                _qtykoli = upper;
                _ = InvokeAsync(StateHasChanged);
            }
        }

        public string RTGSelesaiMuat
        {
            get => _rtg;
            set
            {
                var upper = (value ?? string.Empty).ToUpperInvariant();
                if (_rtg == upper) return;
                _rtg = upper;
                _ = InvokeAsync(StateHasChanged);
            }
        }

        public string SafetyCheck
        {
            get => _safetycheck;
            set
            {
                var upper = (value ?? string.Empty).ToUpperInvariant();
                if (_safetycheck == upper) return;
                _safetycheck = upper;
                _ = InvokeAsync(StateHasChanged);
            }
        }

        public string Checker
        {
            get => _checker;
            set
            {
                var upper = (value ?? string.Empty).ToUpperInvariant();
                if (_checker == upper) return;
                _checker = upper;
                _ = InvokeAsync(StateHasChanged);
            }
        }

        public string Operator
        {
            get => _operator;
            set
            {
                var upper = (value ?? string.Empty).ToUpperInvariant();
                if (_operator == upper) return;
                _operator = upper;
                _ = InvokeAsync(StateHasChanged);
            }
        }

        public string Note
        {
            get => _note;
            set
            {
                var upper = (value ?? string.Empty).ToUpperInvariant();
                if (_note == upper) return;
                _note = upper;
                _ = InvokeAsync(StateHasChanged);
            }
        }

        public string JumlahPalet
        {
            get => _jumlahpalet;
            set
            {
                var upper = (value ?? string.Empty).ToUpperInvariant();
                if (_jumlahpalet == upper) return;
                _jumlahpalet = upper;
                _ = InvokeAsync(StateHasChanged);
            }
        }

        public string JumlahBoxKoli
        {
            get => _jumlahboxkoli;
            set
            {
                var upper = (value ?? string.Empty).ToUpperInvariant();
                if (_jumlahboxkoli == upper) return;
                _jumlahboxkoli = upper;
                _ = InvokeAsync(StateHasChanged);
            }
        }

        private List<string> PhotoTitles = new List<string>
        {
            "Photo Nomor Polisi",
            "Photo Tampak Samping Kiri",
            "Photo Tampak Samping Kanan",
            "Photo Tampak Belakang"
        };

        private void addLine()
        {
            TransportTrackingTypeFileDC newData = new TransportTrackingTypeFileDC();
            var lastId = TransportTrackingTypeFileSelesaiMuat.OrderByDescending(x => x.Id).FirstOrDefault();
            if (lastId == null)
            {
                newData.Id = 1;
            }
            else
            {
                newData.Id = lastId.Id + 1;
            }

            TransportTrackingTypeFileSelesaiMuat.Add(newData);
            StateHasChanged();
        }

        private void deleteTask(TransportTrackingTypeFileDC data)
        {
            TransportTrackingTypeFileSelesaiMuat.Remove(data);
            StateHasChanged();
        }

        private async Task OnInputFileChange(InputFileChangeEventArgs e, int Id)
        {
            try
            {
                if (e.File.Size <= 5242880)
                {
                    var newData = TransportTrackingTypeFileSelesaiMuat.Where(x => x.Id == Id).FirstOrDefault();

                    if (newData != null)
                    {
                        using var datafile = e.File.OpenReadStream(5242880);
                        var fileBytes = new byte[datafile.Length];
                        await datafile.ReadAsync(fileBytes, 0, (int)datafile.Length);

                        newData.fileContent = fileBytes;
                        newData.FileName = e.File.Name;
                        newData.Size = Convert.ToInt32(e.File.Size);
                    }
                }
                else
                {
                    message = "Ukuran file maksimal 5MB";
                    showMessageModal = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                message = $"Error upload file: {ex.Message}";
                showMessageModal = true;
            }
            StateHasChanged();
        }


        private async Task CekDataNoLMNoPol()
        {
            try
            {
                var transportTrackingInitialList = loadingManifestEntries
                    .Where(x => !string.IsNullOrWhiteSpace(x.NolM))
                    .Select(container => new SentLoadingManifestV2
                    {
                        LoadingManifestV2 = container.NolM.Trim()
                    }).ToList();

                var sentOutboundProcess = new CekDataLMNopol
                {
                    NoPolisi = NoPolisiSelesaiMuat
                };

                var acong = new QueryModel<TransportTrackingNoPolisiParam>
                {
                    Data = new TransportTrackingNoPolisiParam
                    {
                        CekNopolLM = sentOutboundProcess,
                        TransportTrackingLoadingManifestV2 = transportTrackingInitialList
                    },
                    locationid = Convert.ToInt32(loginService.activeUser.location),
                    userEmail = loginService.activeUser.userName?.ToString()
                };

                var result = await TransportTrackingV2.CekNopolLMV2(token, acong);

                dataCekLM = result?.Data;

                var msg = result?.Data?.MESSAGE?.ToString() ?? string.Empty;

                if (msg.Trim().Equals("DATA SESUAI", StringComparison.OrdinalIgnoreCase))
                {
                    showDataInfo = true;
                    message = "Data berhasil ditemukan dan sesuai!";

                    if (dataCekLM != null)
                    {
                        primaryOutboundId = dataCekLM.OutbondId ?? string.Empty;
                        toSiteId = dataCekLM.ToSiteId ?? string.Empty;
                        toSiteName = dataCekLM.ToSiteName ?? string.Empty;
                    }
                }
                else
                {
                    showDataInfo = false;
                    primaryOutboundId = string.Empty;
                    toSiteId = string.Empty;
                    toSiteName = string.Empty;

                    message = msg;
                    showMessageModal = true;
                }

                StateHasChanged();
            }
            catch (Exception ex)
            {
                showDataInfo = false;
                dataCekLM = null;

                primaryOutboundId = string.Empty;
                toSiteId = string.Empty;
                toSiteName = string.Empty;

                message = "Exception occurred: " + ex.Message;
                showMessageModal = true;
                StateHasChanged();
            }
        }

        // ✅ Method ResetForm() yang lengkap untuk membersihkan semua data
        private void ResetFormSuccess()
        {
            // ====================================
            // 1. Reset Field Text/String Values
            // ====================================
            _nopolisiselesaimuat = string.Empty;
            _nosjKoli = string.Empty;

            _qtykoli = string.Empty;
            _rtg = string.Empty;
            _safetycheck = string.Empty;
            _checker = string.Empty;
            _operator = string.Empty;
            _note = string.Empty;
            _jumlahpalet = string.Empty;
            _jumlahboxkoli = string.Empty;
            _jumlahTR = string.Empty;
            _qtyKoliSuggestion = string.Empty;
            _currentNoKoliInput = string.Empty;
            _jumlahQTYTR = string.Empty;
            _jumlahQTYKoli = string.Empty;
            // ====================================
            // 2. Reset Primary Data Variables
            // ====================================
            primaryOutboundId = string.Empty;
            primaryOtsid = string.Empty;
            toSiteId = string.Empty;
            toSiteName = string.Empty;
            errorMessage = string.Empty;


            loadingManifestEntries.Clear();
            loadingManifestEntries.Add(new LoadingManifestEntry());

            initialEntries.Clear();
            initialEntries.Add(new InitialEntry());

            nokoliEntries.Clear(); // List NoKoli dikosongkan sepenuhnya

            // Clear list file/photo yang sudah diupload
            TransportTrackingTypeFileSelesaiMuat.Clear();

            dataCekLM = null;
            reconcileResult = null;
            _selectedClop = null;

            showDataInfo = false;
            hasInitialFetch = false;
            isValidated = false;
            isValidating = false;
            isDataTidakCLOPOpen = false;
            isNoKoliAccordionOpen = false;
            currentStep = 1; // Kembali ke step awal


            inputFileId = Guid.NewGuid(); // Force input file untuk refresh


            StateHasChanged();
        }

        private async Task SaveSelesaiMuatData()
        {
            // NOTE: penjagaan Outbound/ToSite dihapus sesuai permintaan agar tidak selalu terblokir.
            // Jika Anda ingin fallback ke pending, uncomment bagian fallback di bawah.

            // fallback: jika primary kosong, coba pakai pending
            if (string.IsNullOrWhiteSpace(primaryOutboundId))
                primaryOutboundId = pendingOutboundId;
            if (string.IsNullOrWhiteSpace(toSiteId))
                toSiteId = pendingToSiteId;
            if (string.IsNullOrWhiteSpace(toSiteName))
                toSiteName = pendingToSiteName;

            // Jika tetap kosong setelah fallback, tampilkan pesan dan stop
            if (string.IsNullOrWhiteSpace(primaryOutboundId) ||
                string.IsNullOrWhiteSpace(toSiteId) ||
                string.IsNullOrWhiteSpace(toSiteName))
            {
                message = "Data tidak valid! Pastikan No Polisi sudah dicek dan data sesuai.";
                showMessageModal = true;
                return;
            }


            if (TransportTrackingTypeFileSelesaiMuat == null || TransportTrackingTypeFileSelesaiMuat.Count == 0)
            {
                message = "Harap upload minimal 1 file.";
                showMessageModal = true;
                await InvokeAsync(StateHasChanged);
                return;
            }

            var anyWithContent = TransportTrackingTypeFileSelesaiMuat.Any(x => x.fileContent != null && x.fileContent.Length > 0);
            if (!anyWithContent)
            {
                message = "Setidaknya satu file harus selesai diupload (fileContent tidak boleh kosong).";
                showMessageModal = true;
                await InvokeAsync(StateHasChanged);
                return;
            }

            var lmEntries = loadingManifestEntries ?? new List<LoadingManifestEntry>();
            var nkEntries = nokoliEntries ?? new List<NokoliEntry>();

            var transportTrackingLoadingManifestv2 = lmEntries
                .Where(x => !string.IsNullOrWhiteSpace(x?.NolM))
                .Select(x => new SentLoadingManifestV2 { LoadingManifestV2 = x.NolM.Trim() })
                .ToList();

            // ✅ BUILD transportTrackingNoKoli dengan QTYKoli dari detailRows
            var detailRows = GetAllDetailKoliRows();
            var qtyKoliLookup = detailRows
                .GroupBy(r => r.NoKoli, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(r => {
                        decimal.TryParse(r.QtyPerKoli, NumberStyles.Number, CultureInfo.InvariantCulture, out var qty);
                        return qty;
                    }).ToString(CultureInfo.InvariantCulture),
                    StringComparer.OrdinalIgnoreCase
                );

            var transportTrackingNoKoli = nkEntries
                .Where(x => !string.IsNullOrWhiteSpace(x?.Nokoli))
                .Select(x => {
                    var nokoli = x.Nokoli.Trim();
                    var qtyKoli = qtyKoliLookup.ContainsKey(nokoli) ? qtyKoliLookup[nokoli] : "0";

                    return new SentNoKoliSelesaiMuatV2
                    {
                        Nokoli = nokoli,
                        QTYNokoli = qtyKoli  // ✅ Set QTYKoli dari lookup
                    };
                }).ToList();

            var transportTrackingInitialList = new List<SentInitialV2>();
            if (reconcileResult?.DataCLOP != null && reconcileResult.DataCLOP.Any())
            {
                foreach (var token in reconcileResult.DataCLOP
                             .Select(x => x?.Initial ?? string.Empty)
                             .Where(s => !string.IsNullOrWhiteSpace(s))
                             .SelectMany(s => s.Split(new[] { ',', '\n', '\r', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries))
                             .Select(s => s.Trim())
                             .Where(s => s.Length > 0))
                {
                    transportTrackingInitialList.Add(new SentInitialV2 { Initial = token });
                }
            }

            var transportTrackingOutStandingList = new List<SentOutstandingV2>();
            if (reconcileResult?.DataTidakCLOP != null && reconcileResult.DataTidakCLOP.Any())
            {
                transportTrackingOutStandingList = reconcileResult.DataTidakCLOP.Select(item => new SentOutstandingV2
                {
                    ItemNo = item.ItemNo,
                    ShipmentID = item.ShipmentId,
                    Qty = item.TotalQty,
                    NoKoli = item.NoKoliTidakClop,
                    Initial = item.InitialTidakClop
                }).ToList();
            }

            static List<string> TokenizeUniquePreserve(IEnumerable<string> sources)
            {
                var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var list = new List<string>();
                if (sources == null) return list;
                foreach (var src in sources)
                {
                    if (string.IsNullOrWhiteSpace(src)) continue;
                    var parts = src.Split(new[] { ',', '\n', '\r', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                                   .Select(s => s.Trim())
                                   .Where(s => s.Length > 0);
                    foreach (var p in parts)
                    {
                        if (set.Add(p)) list.Add(p);
                    }
                }
                return list;
            }

            var allInitials = (reconcileResult?.DataCLOP != null && reconcileResult.DataCLOP.Any())
                ? TokenizeUniquePreserve(reconcileResult.DataCLOP.Select(r => r.Initial ?? string.Empty))
                : TokenizeUniquePreserve(initialEntries?.Select(i => i?.Initial ?? string.Empty) ?? Enumerable.Empty<string>());

            var allNoKolis = TokenizeUniquePreserve(nkEntries.Select(n => n?.Nokoli ?? string.Empty));

            var transportTrackingNoSJKoliV2 = new List<SentSJKoliV2>();
            if (reconcileResult?.DataCLOP != null && reconcileResult.DataCLOP.Any())
            {
                var seenPairs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var item in reconcileResult.DataCLOP)
                {
                    var initial = (item.Initial ?? string.Empty).Trim();
                    var nokoli = (item.NoKoli ?? string.Empty).Trim();

                    if (string.IsNullOrEmpty(initial) && string.IsNullOrEmpty(nokoli))
                        continue;

                    var key = $"{initial}|{nokoli}";

                    if (seenPairs.Contains(key))
                        continue;

                    var qty = !string.IsNullOrWhiteSpace(item.JumlahNoki) ? item.JumlahNoki.Trim()
                            : !string.IsNullOrWhiteSpace(item.Qty) ? item.Qty.Trim()
                            : "0";

                    transportTrackingNoSJKoliV2.Add(new SentSJKoliV2
                    {
                        Initial = initial,
                        NoKoli = nokoli,
                        qtykoli = qty
                    });

                    seenPairs.Add(key);
                }
            }

            try
            {
                isLoading = true;

                var sentSelesaiMuat = new SentDataSelesaiMuatParam
                {
                    OutbondId = primaryOutboundId,
                    ToSiteId = toSiteId,
                    ToSiteName = toSiteName,
                    RTG = RTGSelesaiMuat,
                    SafetyChecklist = SafetyCheck,
                    Checker = Checker,
                    Operator = Operator,
                    Note = Note,
                    JumlahPalet = JumlahPalet,
                    JumlahBoxKoli = JumlahBoxKoli,
                    JumlahTR = JumlahTR,
                    QtyLD = JumlahQTYTR,  // ✅ GANTI dari "0" menjadi menggunakan property QtyLD
                    NoSJKoli = NoSJKoli,
                    QtyKoli = QTYKoliSelesaiMuat,
                    Otsid = Guid.NewGuid().ToString()
                };

                var acong = new QueryModel<TransportTrackingSentSelesaiMuatParam>
                {
                    Data = new TransportTrackingSentSelesaiMuatParam
                    {
                        SentDataSelesaiMuat = sentSelesaiMuat,
                        TransportTrackingTypeFiles = TransportTrackingTypeFileSelesaiMuat,
                        TransportTrackingLoadingManifestV2 = transportTrackingLoadingManifestv2,
                        TransportTrackingNoSJKoliV2 = transportTrackingNoSJKoliV2,
                        TransportTrackingNoKoliV2 = transportTrackingNoKoli,  // ✅ Sekarang sudah include QTYKoli
                        TransportTrackingOutStandingV2 = transportTrackingOutStandingList
                    },
                    locationid = Convert.ToInt32(loginService.activeUser.location),
                    userEmail = loginService.activeUser.userName?.ToString()
                };

                var result = await TransportTrackingV2.SentOutboundDataSelesaiMuatV2(token, acong);

                if (result.isSuccess)
                {
                    message = "Data berhasil dikirimkan.";
                    showMessageModal = true;
                    isLoading = false;
                    ResetFormSuccess();
                }
                else
                {
                    message = "Error occurred: " + (result.ErrorMessage ?? "Unknown error");
                    isLoading = false;
                    showMessageModal = true;
                }
            }
            catch (Exception ex)
            {
                isLoading = false;
                message = "Exception occurred: " + ex.Message;
                showMessageModal = true;
            }
        }

        private async Task OnNoKoliChanged(string value, NokoliEntry entry)
        {
            entry.Nokoli = value;


            var hasFilledNokoli = nokoliEntries
                .Any(x => !string.IsNullOrWhiteSpace(x.Nokoli));





            StateHasChanged();
        }


        private async Task GetDataNopolLM()
        {
            try
            {
                // Reset data lama terlebih dahulu
                NoPolisiSelesaiMuat = string.Empty;
                JumlahTR = string.Empty;
                showDataInfo = false;
                dataCekLM = null;
                primaryOutboundId = string.Empty;
                toSiteId = string.Empty;
                toSiteName = string.Empty;


                var transportTrackingLoadingManifestList = loadingManifestEntries
                    .Where(x => !string.IsNullOrWhiteSpace(x.NolM))
                    .Select(container => new SentLoadingManifestV2
                    {
                        LoadingManifestV2 = container.NolM.Trim()
                    }).ToList();

                // Validasi jika tidak ada data
                if (!transportTrackingLoadingManifestList.Any())
                {
                    message = "Mohon isi minimal satu No Loading Manifest";
                    showMessageModal = true;
                    return;
                }

                var request = new QueryModel<ParameterNoLM>
                {
                    Data = new ParameterNoLM
                    {
                        TransportTrackingLoadingManifestV2 = transportTrackingLoadingManifestList
                    },
                    userEmail = loginService?.activeUser?.userName?.ToString(),
                    locationid = Convert.ToInt32(loginService?.activeUser?.location ?? "0")
                };

                var result = await TransportTrackingV2.GetNopolLM(request, token);

                if (result != null && result.isSuccess && result.Data != null && result.Data.Any())
                {
                    var dataFirst = result.Data.FirstOrDefault();

                    if (dataFirst != null)
                    {
                        NoPolisiSelesaiMuat = dataFirst.Nopol ?? string.Empty;
                        JumlahTR = dataFirst.JumlahTR ?? string.Empty;
                        showDataInfo = true;
                        errorMessage = string.Empty;
                        hasInitialFetch = true;

                        message = $"Data berhasil ditemukan! Total LM: {transportTrackingLoadingManifestList.Count}";

                        if (!string.IsNullOrWhiteSpace(NoPolisiSelesaiMuat))
                        {
                            await CekDataNoLMNoPol();
                        }
                    }
                }
                else
                {
                    showDataInfo = false;
                    NoPolisiSelesaiMuat = string.Empty;
                    JumlahTR = string.Empty;

                    var lmList = string.Join(", ", transportTrackingLoadingManifestList.Select(x => x.LoadingManifestV2));
                    message = $"Data tidak ditemukan untuk No LM: {lmList}";
                    showMessageModal = true;
                }
            }
            catch (Exception ex)
            {
                showDataInfo = false;
                dataCekLM = null;
                NoPolisiSelesaiMuat = string.Empty;
                JumlahTR = string.Empty;
                primaryOutboundId = string.Empty;
                toSiteId = string.Empty;
                toSiteName = string.Empty;
                message = "Exception occurred: " + ex.Message;
                showMessageModal = true;
            }
            finally
            {
                await InvokeAsync(StateHasChanged);
            }
        }

        private async Task ValidasiData()
        {
            try
            {
                isValidating = true;
                isValidated = false;
                errorMessage = string.Empty;
                StateHasChanged();

                // ✅ LANGKAH 1: JALANKAN ValidateAndReconcileData TERLEBIH DAHULU
                await ValidateAndReconcileData();

                // ✅ LANGKAH 2: SETELAH ITU BARU VALIDASI LOADING MANIFEST
                var validLoadingManifests = loadingManifestEntries
                    .Where(x => !string.IsNullOrWhiteSpace(x.NolM))
                    .ToList();

                if (!validLoadingManifests.Any())
                {
                    errorMessage = "Minimal 1 No Loading Manifest harus diisi!";
                    isValidating = false;
                    StateHasChanged();
                    return;
                }

                var transportTrackingLoadingManifestList = loadingManifestEntries
                   .Where(x => !string.IsNullOrWhiteSpace(x.NolM))
                   .Select(container => new SentLoadingManifestV2
                   {
                       LoadingManifestV2 = container.NolM.Trim()
                   }).ToList();


                var request = new QueryModel<ParameterNoLM>
                {
                    Data = new ParameterNoLM
                    {
                        TransportTrackingLoadingManifestV2 = transportTrackingLoadingManifestList
                    },
                    userEmail = loginService?.activeUser?.userName?.ToString(),
                    locationid = Convert.ToInt32(loginService?.activeUser?.location ?? "0")
                };

                var result = await ITransportTrackingServices.GetNopolLM(request, token);

                if (result != null && result.isSuccess && result.Data != null && result.Data.Any())
                {
                    var dataFirst = result.Data.FirstOrDefault();

                    if (dataFirst != null)
                    {
                        NoPolisiSelesaiMuat = dataFirst.Nopol ?? string.Empty;
                        showDataInfo = true;
                        errorMessage = string.Empty;
                        hasInitialFetch = true;
                        isValidated = true;

                        message = $"✅ Data berhasil divalidasi! Total LM: {transportTrackingLoadingManifestList.Count}";

                        if (!string.IsNullOrWhiteSpace(NoPolisiSelesaiMuat))
                        {
                            await CekDataNoLMNoPol();
                        }
                    }
                }
                else
                {
                    showDataInfo = false;
                    NoPolisiSelesaiMuat = string.Empty;
                    isValidated = false;

                    var lmList = string.Join(", ", transportTrackingLoadingManifestList.Select(x => x.LoadingManifestV2));
                    errorMessage = $"Data tidak ditemukan untuk No LM: {lmList}";
                }
            }
            catch (Exception ex)
            {
                showDataInfo = false;
                NoPolisiSelesaiMuat = string.Empty;
                isValidated = false;
                errorMessage = "Terjadi kesalahan: " + ex.Message;
            }
            finally
            {
                isValidating = false;
                await InvokeAsync(StateHasChanged);
            }
        }

        private async Task ValidateAndReconcileData()
        {
            var hasValidNokoli = nokoliEntries.Any(x => !string.IsNullOrWhiteSpace(x.Nokoli));

            if (!hasValidNokoli)
            {
                return;
            }

            isLoading = true;
            StateHasChanged();

            var transportTrackingNoKoli = nokoliEntries
                .Where(x => !string.IsNullOrWhiteSpace(x.Nokoli))
                .Select(container => new SentNoKoliV2
                {
                    Nokoli = container.Nokoli.Trim()
                }).ToList();

            try
            {
                var sentParameterSelesaiMuat = new DailyDeliveryModelQuerySelesaiMuat
                {
                    ToSiteId = user.locationId,
                    StatusCode = "ALL",
                    LMStatus = "N",
                    NoPolisi = string.Empty,
                    NoLM = loadingManifestEntries.Select(e => e.NolM).ToList()
                };

                var requestData = new QueryModel<ParameterSelesaiMuat>
                {
                    Data = new ParameterSelesaiMuat
                    {
                        SentDataSelesaiMuatReportService = sentParameterSelesaiMuat,
                        TransportTrackingNoKoliV2Parameter = transportTrackingNoKoli
                    },
                    locationid = Convert.ToInt32(loginService.activeUser.location),
                    userEmail = loginService.activeUser.userName?.ToString()
                };

                var result = await ITransportTrackingServices.ReconcileOutboundDataSelesaiMuatV2(token, requestData);

                isLoading = false;

                // --- NEW: jika server mengembalikan isSuccess == false tetapi ErrorMessage berisi JSON list DailyDelivery,
                //     coba parse dan tampilkan Message dari item yang Status == "GAGAL" --->
                if (result != null && !result.isSuccess && !string.IsNullOrWhiteSpace(result.ErrorMessage))
                {
                    try
                    {
                        // ErrorMessage sebelumnya diserialisasi JSON list DailyDelivery (server-side).
                        // Parse sebagai JsonDocument dan ambil Message dari yang Status == "GAGAL".
                        using var doc = JsonDocument.Parse(result.ErrorMessage);
                        if (doc.RootElement.ValueKind == JsonValueKind.Array)
                        {
                            var gagalMessages = new List<string>();
                            foreach (var el in doc.RootElement.EnumerateArray())
                            {
                                string status = string.Empty;
                                string msg = string.Empty;

                                if (el.TryGetProperty("status", out var statusProp))
                                    status = statusProp.GetString() ?? string.Empty;
                                else if (el.TryGetProperty("Status", out var statusProp2))
                                    status = statusProp2.GetString() ?? string.Empty;

                                if (el.TryGetProperty("message", out var msgProp))
                                    msg = msgProp.GetString() ?? string.Empty;
                                else if (el.TryGetProperty("Message", out var msgProp2))
                                    msg = msgProp2.GetString() ?? string.Empty;

                                if (!string.IsNullOrWhiteSpace(status) &&
                                    status.Equals("GAGAL", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (!string.IsNullOrWhiteSpace(msg))
                                        gagalMessages.Add(msg.Trim());
                                    else
                                        gagalMessages.Add("Terjadi kegagalan (GAGAL).");
                                }
                            }

                            if (gagalMessages.Any())
                            {
                                // Gabungkan pesan unik
                                var uniq = gagalMessages.Distinct().ToList();
                                message = string.Join("; ", uniq);
                                showMessageModal = true;
                                StateHasChanged();
                                return; // stop further processing
                            }
                        }
                    }
                    catch
                    {
                        // jika parsing gagal, lanjutkan ke fallback handling di bawah
                    }

                    // fallback: tampilkan ErrorMessage langsung jika tidak bisa parse JSON DailyDelivery
                    message = result.ErrorMessage;
                    showMessageModal = true;
                    StateHasChanged();
                    return;
                }
                // --- END NEW HANDLING --->

                if (result != null && result.isSuccess && result.Data != null)
                {
                    reconcileResult = result.Data;

                    _selectedClop = null;
                    if (reconcileResult?.DataCLOP != null && reconcileResult.DataCLOP.Any())
                    {
                        var firstLM = loadingManifestEntries.FirstOrDefault()?.NolM?.Trim();

                        _selectedClop = reconcileResult.DataCLOP
                        .FirstOrDefault(d => string.Equals(d.NoLM?.Trim(), firstLM, StringComparison.OrdinalIgnoreCase))
                        ?? reconcileResult.DataCLOP.FirstOrDefault();

                        // Ambil nilai-nilai dari _selectedClop (jika tersedia)
                        JumlahTR = (_selectedClop?.JumlahTR ?? string.Empty).Trim();
                        _qtyKoliSuggestion = (_selectedClop?.JumlahNoki ?? string.Empty).Trim();

                        // ======= Tambahan: ambil Jumlah QTY TR dan Jumlah QTY Koli dari model ReturnHasilClop =======>
                        JumlahQTYTR = (_selectedClop?.JumlahQTYExcel ?? string.Empty).Trim();   // dari property JumlahQTYExcel
                        JumlahQTYKoli = (_selectedClop?.JumlahQTYKoli ?? string.Empty).Trim();  // dari property JumlahQTYKoli
                                                                                                // ==========================================================================================>
                    }

                    // ✅ Ambil JumlahTR dari ReconcileOutboundResult
                    JumlahTR = (_selectedClop?.JumlahTR ?? string.Empty).Trim();
                    _qtyKoliSuggestion = (_selectedClop?.JumlahNoki ?? string.Empty).Trim();

                    StateHasChanged();

                    message = "Data berhasil divalidasi dan direkonsiliasi!";
                }
                else
                {
                    // Jika result null atau tidak success dan tidak JSON DailyDelivery, sampaikan pesan umum
                    message = result?.ErrorMessage ?? "Gagal melakukan rekonsiliasi.";
                }

                showMessageModal = true;
            }
            catch (Exception ex)
            {
                isLoading = false;
                message = $"Terjadi kesalahan: {ex.Message}";
                showMessageModal = true;
                errorMessage = ex.Message;
            }
            finally
            {
                StateHasChanged();
            }
        }


        // TAMBAHKAN METHOD DEBUG INI
        private void DebugDataCLOP()
        {
            if (reconcileResult?.DataCLOP == null) return;

            var problematicKolis = new[] { "KL020250618020554639", "KL020250619104008208", "KL020250619105357433" };

            var debugOutput = new System.Text.StringBuilder();
            debugOutput.AppendLine("\n========== DEBUG DATA CLOP ==========");

            foreach (var clop in reconcileResult.DataCLOP)
            {
                var noKoliRaw = clop?.NoKoli ?? string.Empty;
                var qtyRaw = clop?.QtyPerKoli ?? string.Empty;
                var noLM = clop?.NoLM ?? string.Empty;

                // Cek apakah mengandung NoKoli bermasalah
                bool hasProblematic = problematicKolis.Any(k => noKoliRaw.Contains(k));

                if (hasProblematic)
                {
                    debugOutput.AppendLine($"\nNoLM: [{noLM}]");
                    debugOutput.AppendLine($"NoKoli RAW: [{noKoliRaw}]");
                    debugOutput.AppendLine($"QtyPerKoli RAW: [{qtyRaw}]");

                    // Split untuk lihat jumlah
                    var noKoliSplit = noKoliRaw.Split(new[] { ',', ';', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    var qtySplit = qtyRaw.Split(new[] { ',', ';', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                    debugOutput.AppendLine($"NoKoli Count: {noKoliSplit.Length}");
                    debugOutput.AppendLine($"Qty Count: {qtySplit.Length}");

                    for (int i = 0; i < noKoliSplit.Length; i++)
                    {
                        var qty = i < qtySplit.Length ? qtySplit[i] : "MISSING";
                        debugOutput.AppendLine($"  [{i}] NoKoli: [{noKoliSplit[i].Trim()}] => Qty: [{qty}]");
                    }
                }
            }

            debugOutput.AppendLine("\n=====================================\n");

            // Tampilkan di console atau MessageBox
            Console.WriteLine(debugOutput.ToString());
            // ATAU jika mau tampil di MessageBox:
            // System.Windows.Forms.MessageBox.Show(debugOutput.ToString());
        }

        private List<(string NoKoli, string QtyPerKoli, string NoLM)> GetAllDetailKoliRows()
        {
            var rows = new List<(string NoKoli, string QtyPerKoli, string NoLM)>();

            if (reconcileResult?.DataCLOP == null || !reconcileResult.DataCLOP.Any())
                return rows;

            // 1) Build aggregator dari DataCLOP (per NoKoli|NoLM) — tetap lakukan parsing dan agregasi
            var seenRawTriples = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var seenItemQtyNoLm = new HashSet<string>(StringComparer.OrdinalIgnoreCase); // tetap simpan tapi tidak digunakan untuk skip
            var aggregator = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase); // key = NoKoli|NoLM
            var representative = new Dictionary<string, (string NoKoli, string NoLM)>(StringComparer.OrdinalIgnoreCase);

            int clopIndex = 0;
            foreach (var clop in reconcileResult.DataCLOP)
            {
                clopIndex++;
                var noLM = (clop?.NoLM ?? string.Empty).Trim();

                var noKoliRaw = (clop?.NoKoli ?? string.Empty);
                var qtyPerKoliRaw = (clop?.QtyPerKoli ?? string.Empty);
                var itemNoRaw = (clop?.ItemNo ?? string.Empty).Trim();

                var noKoliList = noKoliRaw
                    .Split(new[] { ',', ';', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => (s ?? string.Empty).Trim())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .ToArray();

                var qtyList = qtyPerKoliRaw
                    .Split(new[] { ',', ';', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => (s ?? string.Empty).Trim())
                    .ToArray();

                if (noKoliList.Length == 0) continue;

                bool singleQtyAppliesToAll = qtyList.Length == 1 && noKoliList.Length > 1;

                for (int i = 0; i < noKoliList.Length; i++)
                {
                    var nok = noKoliList[i].Trim();
                    if (string.IsNullOrWhiteSpace(nok)) continue;

                    string qtyTokenRaw;
                    if (singleQtyAppliesToAll)
                        qtyTokenRaw = (qtyList.Length > 0 ? qtyList[0] : string.Empty).Trim();
                    else
                        qtyTokenRaw = (i < qtyList.Length) ? (qtyList[i] ?? string.Empty).Trim() : string.Empty;

                    // dedupe literal (tetap)
                    var rawTripleKey = $"{nok}|{qtyTokenRaw}|{noLM}";
                    if (seenRawTriples.Contains(rawTripleKey))
                    {
                        // skip exact duplicate literal
                        continue;
                    }

                    // NOTE: item-level dedupe is intentionally NOT used to skip rows,
                    // because it previously caused undercounting for some cases.
                    if (!string.IsNullOrWhiteSpace(itemNoRaw))
                        seenItemQtyNoLm.Add($"{itemNoRaw}|{qtyTokenRaw}|{noLM}");

                    seenRawTriples.Add(rawTripleKey);

                    // sanitize qty token -> decimal
                    var cleaned = Regex.Replace(qtyTokenRaw ?? string.Empty, @"[^\d\.,\-]", string.Empty).Trim();
                    cleaned = cleaned.Replace(',', '.');

                    decimal qtyVal = 0m;
                    if (!string.IsNullOrWhiteSpace(cleaned))
                    {
                        if (!decimal.TryParse(cleaned, NumberStyles.Number | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out qtyVal))
                        {
                            var digitsOnly = Regex.Replace(cleaned, @"[^\d\-]", string.Empty);
                            if (!string.IsNullOrWhiteSpace(digitsOnly))
                            {
                                decimal.TryParse(digitsOnly, NumberStyles.Number | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out qtyVal);
                            }
                        }
                    }

                    var groupKey = $"{nok}|{noLM}";
                    if (!aggregator.ContainsKey(groupKey))
                    {
                        aggregator[groupKey] = qtyVal;
                        representative[groupKey] = (NoKoli: nok, NoLM: noLM);
                    }
                    else
                    {
                        aggregator[groupKey] += qtyVal;
                    }
                }
            }

            // 2) Jika reconcileResult memiliki GlobalQtyPerKoli -> gunakan sebagai sumber kebenaran
            try
            {
                var prop = reconcileResult.GetType().GetProperty("GlobalQtyPerKoli", BindingFlags.Public | BindingFlags.Instance);
                if (prop != null)
                {
                    var globalObj = prop.GetValue(reconcileResult);
                    if (globalObj is IEnumerable globalEnum)
                    {
                        var globalDict = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

                        foreach (var entry in globalEnum)
                        {
                            if (entry == null) continue;
                            // prefer Key/Value (for Dictionary entries)
                            var keyProp = entry.GetType().GetProperty("Key");
                            var valProp = entry.GetType().GetProperty("Value");
                            if (keyProp != null && valProp != null)
                            {
                                var k = keyProp.GetValue(entry)?.ToString() ?? string.Empty;
                                var vStr = valProp.GetValue(entry)?.ToString() ?? string.Empty;
                                var cleaned = Regex.Replace(vStr ?? string.Empty, @"[^\d\.,\-]", string.Empty).Replace(',', '.').Trim();
                                if (decimal.TryParse(cleaned, NumberStyles.Number | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var vDec))
                                    globalDict[k] = vDec;
                                else
                                {
                                    var digitsOnly = Regex.Replace(cleaned, @"[^\d\-]", string.Empty);
                                    if (decimal.TryParse(digitsOnly, NumberStyles.Number | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var v2))
                                        globalDict[k] = v2;
                                }
                            }
                            else
                            {
                                // fallback: objects with NoKoli/QtyPerKoli props
                                var noKoliProp = entry.GetType().GetProperty("NoKoli");
                                var qtyProp = entry.GetType().GetProperty("QtyPerKoli");
                                if (noKoliProp != null && qtyProp != null)
                                {
                                    var k = noKoliProp.GetValue(entry)?.ToString() ?? string.Empty;
                                    var vStr = qtyProp.GetValue(entry)?.ToString() ?? string.Empty;
                                    var cleaned = Regex.Replace(vStr ?? string.Empty, @"[^\d\.,\-]", string.Empty).Replace(',', '.').Trim();
                                    if (decimal.TryParse(cleaned, NumberStyles.Number | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var vDec))
                                        globalDict[k] = vDec;
                                }
                            }
                        }

                        if (globalDict.Any())
                        {
                            // Build rows from global (NoLM: attempt to pick representative NoLM if available)
                            foreach (var kv in globalDict.OrderBy(k => k.Key, StringComparer.OrdinalIgnoreCase))
                            {
                                string qtyStr;
                                var totalQty = kv.Value;
                                if (decimal.Truncate(totalQty) == totalQty)
                                    qtyStr = ((long)totalQty).ToString(CultureInfo.InvariantCulture);
                                else
                                    qtyStr = totalQty.ToString(CultureInfo.InvariantCulture);

                                // try pick a representative NoLM from earlier 'representative' dictionary if matching key present
                                string repNoLm = string.Empty;
                                var repEntry = representative.FirstOrDefault(p => string.Equals(p.Value.NoKoli, kv.Key, StringComparison.OrdinalIgnoreCase));
                                if (!repEntry.Equals(default(KeyValuePair<string, (string NoKoli, string NoLM)>)))
                                    repNoLm = repEntry.Value.NoLM;

                                rows.Add((kv.Key, qtyStr, repNoLm));
                            }

                            return rows.OrderBy(r => r.NoKoli).ToList();
                        }
                    }
                }
            }
            catch
            {
                // ignore reflection errors and fall back to aggregator below
            }

            // 3) fallback: return aggregator results (per NoKoli|NoLM)
            foreach (var kv in aggregator.OrderBy(k => k.Key, StringComparer.OrdinalIgnoreCase))
            {
                var rep = representative[kv.Key];
                var totalQty = kv.Value;
                string qtyStr;
                if (decimal.Truncate(totalQty) == totalQty)
                    qtyStr = ((long)totalQty).ToString(CultureInfo.InvariantCulture);
                else
                    qtyStr = totalQty.ToString(CultureInfo.InvariantCulture);

                rows.Add((rep.NoKoli, qtyStr, rep.NoLM));
            }

            return rows.OrderBy(r => r.NoLM).ThenBy(r => r.NoKoli).ToList();
        }

        private void DebugCheckClopTotals()
        {
            if (reconcileResult?.DataCLOP == null)
            {
                Console.WriteLine("DataCLOP null");
                return;
            }

            // 1) RAW occurrences sum (without dedupe/aggregate)
            decimal rawTotal = 0m;
            var rawPerNoKoli = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            int idx = 0;
            foreach (var clop in reconcileResult.DataCLOP)
            {
                idx++;
                var noLM = (clop?.NoLM ?? string.Empty).Trim();
                var noKoliRaw = (clop?.NoKoli ?? string.Empty);
                var qtyRaw = (clop?.QtyPerKoli ?? string.Empty);

                var noKoliList = noKoliRaw
                    .Split(new[] { ',', ';', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .ToArray();

                var qtyList = qtyRaw
                    .Split(new[] { ',', ';', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .ToArray();

                bool singleQtyAppliesToAll = qtyList.Length == 1 && noKoliList.Length > 1;

                for (int i = 0; i < noKoliList.Length; i++)
                {
                    var nok = noKoliList[i].Trim();
                    string qtyToken = singleQtyAppliesToAll ? qtyList[0].Trim() : (i < qtyList.Length ? qtyList[i].Trim() : string.Empty);

                    var cleaned = Regex.Replace(qtyToken ?? string.Empty, @"[^\d\.,\-]", string.Empty).Replace(',', '.').Trim();
                    decimal q = 0;
                    if (!string.IsNullOrWhiteSpace(cleaned))
                        decimal.TryParse(cleaned, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out q);

                    rawTotal += q;
                    if (!rawPerNoKoli.ContainsKey(nok)) rawPerNoKoli[nok] = 0m;
                    rawPerNoKoli[nok] += q;

                    Console.WriteLine($"RAW[{idx}] {nok} qtyToken=[{qtyToken}] parsed={q} (NoLM={noLM})");
                }
            }

            Console.WriteLine($"RAW TOTAL (sum of all token occurrences) = {rawTotal}");

            // 2) Aggregated from GetAllDetailKoliRows
            var rows = GetAllDetailKoliRows();
            decimal aggTotal = 0m;
            foreach (var r in rows)
            {
                decimal v = 0;
                decimal.TryParse(r.QtyPerKoli, System.Globalization.NumberStyles.Number, CultureInfo.InvariantCulture, out v);
                aggTotal += v;
            }

            Console.WriteLine($"AGGREGATED TOTAL (from GetAllDetailKoliRows) = {aggTotal}");
            Console.WriteLine("Aggregated rows:");
            foreach (var r in rows)
                Console.WriteLine($"  {r.NoKoli} => {r.QtyPerKoli} (NoLM={r.NoLM})");

            // 3) If GlobalQtyPerKoli exists, show it
            try
            {
                var prop = reconcileResult.GetType().GetProperty("GlobalQtyPerKoli", BindingFlags.Public | BindingFlags.Instance);
                if (prop != null)
                {
                    var globalObj = prop.GetValue(reconcileResult);
                    if (globalObj is IEnumerable globalEnum)
                    {
                        Console.WriteLine("GlobalQtyPerKoli (from reconcileResult):");
                        foreach (var entry in globalEnum)
                        {
                            if (entry == null) continue;
                            var keyProp = entry.GetType().GetProperty("Key");
                            var valProp = entry.GetType().GetProperty("Value");
                            if (keyProp != null && valProp != null)
                            {
                                var k = keyProp.GetValue(entry)?.ToString() ?? string.Empty;
                                var v = valProp.GetValue(entry)?.ToString() ?? string.Empty;
                                Console.WriteLine($"  {k} => {v}");
                            }
                            else
                            {
                                var noKoliProp = entry.GetType().GetProperty("NoKoli");
                                var qtyProp = entry.GetType().GetProperty("QtyPerKoli");
                                if (noKoliProp != null && qtyProp != null)
                                {
                                    Console.WriteLine($"  {noKoliProp.GetValue(entry)} => {qtyProp.GetValue(entry)}");
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                // ignore
            }

            // 4) Compare per NoKoli differences
            Console.WriteLine("Per-NoKoli comparison (raw vs aggregated):");
            foreach (var kv in rawPerNoKoli.OrderBy(k => k.Key))
            {
                var nok = kv.Key;
                var rawVal = kv.Value;
                var aggValStr = rows.FirstOrDefault(x => x.NoKoli.Equals(nok, StringComparison.OrdinalIgnoreCase)).QtyPerKoli;
                decimal aggVal = 0;
                decimal.TryParse(aggValStr, NumberStyles.Number, CultureInfo.InvariantCulture, out aggVal);

                if (rawVal != aggVal)
                    Console.WriteLine($"  DIFF {nok} raw={rawVal} aggregated={aggVal} (delta={rawVal - aggVal})");
                else
                    Console.WriteLine($"  OK   {nok} raw={rawVal} aggregated={aggVal}");
            }
        }

        private string GetTotalQtyPerKoli()
        {
            var rows = GetAllDetailKoliRows();
            decimal total = 0m;
            foreach (var r in rows)
            {
                if (decimal.TryParse(r.QtyPerKoli, NumberStyles.Number, CultureInfo.InvariantCulture, out var v))
                {
                    total += v;
                }
            }

            if (decimal.Truncate(total) == total)
                return ((long)total).ToString(CultureInfo.InvariantCulture);
            return total.ToString(CultureInfo.InvariantCulture);
        }
        private Dictionary<string, (string Qty, string NoLM, string Initial)> BuildNoKoliReconcileDict()
        {
            var qtyAggregator = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            var metaAggregator = new Dictionary<string, (string NoLM, string Initial)>(
                StringComparer.OrdinalIgnoreCase
            );

            if (reconcileResult?.DataCLOP == null || !reconcileResult.DataCLOP.Any())
                return new Dictionary<string, (string Qty, string NoLM, string Initial)>();

            foreach (var clop in reconcileResult.DataCLOP)
            {
                var noLM = clop.NoLM ?? "-";
                var initial = clop.Initial ?? "-";

                var noKoliList = (clop.NoKoli ?? string.Empty)
                    .Split(new[] { ',', ';', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .ToList();

                var qtyList = (clop.QtyPerKoli ?? string.Empty)
                    .Split(new[] { ',', ';', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .ToList();

                bool singleQtyForAll = qtyList.Count == 1 && noKoliList.Count > 1;

                for (int i = 0; i < noKoliList.Count; i++)
                {
                    var noKoli = noKoliList[i];

                    var qtyStr = singleQtyForAll
                        ? qtyList[0]
                        : (i < qtyList.Count ? qtyList[i] : "0");

                    if (!decimal.TryParse(
                        qtyStr,
                        System.Globalization.NumberStyles.Number,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out var qty))
                    {
                        qty = 0m;
                    }

                    // ✅ SUM PER NOKOLI
                    if (!qtyAggregator.ContainsKey(noKoli))
                    {
                        qtyAggregator[noKoli] = qty;
                        metaAggregator[noKoli] = (noLM, initial);
                    }
                    else
                    {
                        qtyAggregator[noKoli] += qty;
                    }
                }
            }

            // FINAL RESULT
            var result = new Dictionary<string, (string Qty, string NoLM, string Initial)>(
                StringComparer.OrdinalIgnoreCase
            );

            foreach (var kv in qtyAggregator)
            {
                var totalQty = kv.Value;

                var qtyStr = decimal.Truncate(totalQty) == totalQty
                    ? ((long)totalQty).ToString()
                    : totalQty.ToString(System.Globalization.CultureInfo.InvariantCulture);

                var meta = metaAggregator[kv.Key];

                result[kv.Key] = (qtyStr, meta.NoLM, meta.Initial);
            }

            return result;
        }



        private async Task SaveSelesaiMuatDataAwal()
        {
            // PENJAGAAN DIHAPUS (tidak lagi memblokir) — sesuai permintaan.
            // fallback: jika primary kosong, coba pakai pending
            if (string.IsNullOrWhiteSpace(primaryOutboundId))
                primaryOutboundId = pendingOutboundId;
            if (string.IsNullOrWhiteSpace(toSiteId))
                toSiteId = pendingToSiteId;
            if (string.IsNullOrWhiteSpace(toSiteName))
                toSiteName = pendingToSiteName;

            if (string.IsNullOrWhiteSpace(primaryOutboundId) ||
                string.IsNullOrWhiteSpace(toSiteId) ||
                string.IsNullOrWhiteSpace(toSiteName))
            {
                message = "Data tidak valid! Pastikan No Polisi sudah dicek dan data sesuai.";
                showMessageModal = true;
                return;
            }

            // ✅ VALIDASI BARU:
            //    Jumlah QTY Koli harus sama dengan Jumlah QTY TR
            var qtyTRStr = (JumlahQTYTR ?? string.Empty).Trim();
            var qtyKoliStr = (JumlahQTYKoli ?? string.Empty).Trim();

            decimal qtyTR = 0m;
            decimal qtyKoli = 0m;

            decimal.TryParse(qtyTRStr, NumberStyles.Number, CultureInfo.InvariantCulture, out qtyTR);
            decimal.TryParse(qtyKoliStr, NumberStyles.Number, CultureInfo.InvariantCulture, out qtyKoli);

            if (qtyTR != qtyKoli)
            {
                isLoading = false;
                message = "Jumlah Qty Koli Tidak Clop dengan Jumlah Qty LM, Mohon di lakukan pengecekan ulang.";
                showMessageModal = true;
                await InvokeAsync(StateHasChanged);
                return;
            }

            // ✅ VALIDASI KHUSUS: CEK ADA NOKOLI YANG TIDAK PUNYA DETAIL (QTY = "-")
            // Mapping-nya sama seperti di UI: jika NoKoli tidak ada di detailRows => di UI tampil "-"
            var detailRowsForValidation = GetAllDetailKoliRows();
            var detailSet = new HashSet<string>(
                detailRowsForValidation.Select(r => r.NoKoli),
                StringComparer.OrdinalIgnoreCase
            );

            var hasNokoliTanpaDetail = nokoliEntries
                .Where(x => !string.IsNullOrWhiteSpace(x?.Nokoli))
                .Any(x => !detailSet.Contains(x.Nokoli.Trim()));

            if (hasNokoliTanpaDetail)
            {
                isLoading = false;
                message = "ADA NOKOLI YANG TIDAK ADA DI LM TERSEBUT, MOHON DI DELETE DAN DI CEK KEMBALI.";
                showMessageModal = true;
                await InvokeAsync(StateHasChanged);
                return;
            }

            var lmEntries = loadingManifestEntries ?? new List<LoadingManifestEntry>();
            var nkEntries = nokoliEntries ?? new List<NokoliEntry>();

            var transportTrackingLoadingManifestv2 = lmEntries
                .Where(x => !string.IsNullOrWhiteSpace(x?.NolM))
                .Select(x => new SentLoadingManifestV2 { LoadingManifestV2 = x.NolM.Trim() })
                .ToList();

            // ✅ BUILD transportTrackingNoKoli dengan QTYKoli dari detailRows
            var detailRows = GetAllDetailKoliRows();
            var qtyKoliLookup = detailRows
                .GroupBy(r => r.NoKoli, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(r => {
                        decimal.TryParse(r.QtyPerKoli, NumberStyles.Number, CultureInfo.InvariantCulture, out var qty);
                        return qty;
                    }).ToString(CultureInfo.InvariantCulture),
                    StringComparer.OrdinalIgnoreCase
                );

            var transportTrackingNoKoli = nkEntries
                .Where(x => !string.IsNullOrWhiteSpace(x?.Nokoli))
                .Select(x => {
                    var nokoli = x.Nokoli.Trim();
                    var qtyKoli2 = qtyKoliLookup.ContainsKey(nokoli) ? qtyKoliLookup[nokoli] : "0";

                    return new SentNoKoliSelesaiMuatV2
                    {
                        Nokoli = nokoli,
                        QTYNokoli = qtyKoli2  // ✅ Set QTYKoli dari lookup
                    };
                }).ToList();

            var transportTrackingInitialList = new List<SentInitialV2>();
            if (reconcileResult?.DataCLOP != null && reconcileResult.DataCLOP.Any())
            {
                foreach (var token in reconcileResult.DataCLOP
                             .Select(x => x?.Initial ?? string.Empty)
                             .Where(s => !string.IsNullOrWhiteSpace(s))
                             .SelectMany(s => s.Split(new[] { ',', '\n', '\r', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries))
                             .Select(s => s.Trim())
                             .Where(s => s.Length > 0))
                {
                    transportTrackingInitialList.Add(new SentInitialV2 { Initial = token });
                }
            }

            var transportTrackingOutStandingList = new List<SentOutstandingV2>();
            if (reconcileResult?.DataTidakCLOP != null && reconcileResult.DataTidakCLOP.Any())
            {
                transportTrackingOutStandingList = reconcileResult.DataTidakCLOP.Select(item => new SentOutstandingV2
                {
                    ItemNo = item.ItemNo,
                    ShipmentID = item.ShipmentId,
                    Qty = item.TotalQty,
                    NoKoli = item.NoKoliTidakClop,
                    Initial = item.InitialTidakClop
                }).ToList();
            }

            static List<string> TokenizeUniquePreserve(IEnumerable<string> sources)
            {
                var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var list = new List<string>();
                if (sources == null) return list;
                foreach (var src in sources)
                {
                    if (string.IsNullOrWhiteSpace(src)) continue;
                    var parts = src.Split(new[] { ',', '\n', '\r', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                                   .Select(s => s.Trim())
                                   .Where(s => s.Length > 0);
                    foreach (var p in parts)
                    {
                        if (set.Add(p)) list.Add(p);
                    }
                }
                return list;
            }

            var allInitials = (reconcileResult?.DataCLOP != null && reconcileResult.DataCLOP.Any())
                ? TokenizeUniquePreserve(reconcileResult.DataCLOP.Select(r => r.Initial ?? string.Empty))
                : TokenizeUniquePreserve(initialEntries?.Select(i => i?.Initial ?? string.Empty) ?? Enumerable.Empty<string>());

            var allNoKolis = TokenizeUniquePreserve(nkEntries.Select(n => n?.Nokoli ?? string.Empty));

            var transportTrackingNoSJKoliV2 = new List<SentSJKoliV2>();
            if (reconcileResult?.DataCLOP != null && reconcileResult.DataCLOP.Any())
            {
                var seenPairs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var item in reconcileResult.DataCLOP)
                {
                    var initial = (item.Initial ?? string.Empty).Trim();
                    var nokoli = (item.NoKoli ?? string.Empty).Trim();

                    if (string.IsNullOrEmpty(initial) && string.IsNullOrEmpty(nokoli))
                        continue;

                    var key = $"{initial}|{nokoli}";

                    if (seenPairs.Contains(key))
                        continue;

                    var qty = !string.IsNullOrWhiteSpace(item.JumlahNoki) ? item.JumlahNoki.Trim()
                            : !string.IsNullOrWhiteSpace(item.Qty) ? item.Qty.Trim()
                            : "0";

                    transportTrackingNoSJKoliV2.Add(new SentSJKoliV2
                    {
                        Initial = initial,
                        NoKoli = nokoli,
                        qtykoli = qty
                    });

                    seenPairs.Add(key);
                }
            }

            try
            {
                isLoading = true;

                var sentSelesaiMuat = new SentDataSelesaiMuatParam
                {
                    OutbondId = primaryOutboundId,
                    ToSiteId = toSiteId,
                    ToSiteName = toSiteName,
                    RTG = RTGSelesaiMuat,
                    SafetyChecklist = SafetyCheck,
                    Checker = Checker,
                    Operator = Operator,
                    Note = Note,
                    JumlahPalet = JumlahPalet,
                    JumlahBoxKoli = JumlahBoxKoli,
                    JumlahTR = JumlahTR,
                    QtyLD = JumlahQTYTR,
                    NoSJKoli = NoSJKoli,
                    QtyKoli = QTYKoliSelesaiMuat,
                    Otsid = Guid.NewGuid().ToString()
                };

                var acong = new QueryModel<TransportTrackingSentSelesaiMuatParam>
                {
                    Data = new TransportTrackingSentSelesaiMuatParam
                    {
                        SentDataSelesaiMuat = sentSelesaiMuat,
                        TransportTrackingTypeFiles = TransportTrackingTypeFileSelesaiMuat,
                        TransportTrackingLoadingManifestV2 = transportTrackingLoadingManifestv2,
                        TransportTrackingNoSJKoliV2 = transportTrackingNoSJKoliV2,
                        TransportTrackingNoKoliV2 = transportTrackingNoKoli,
                        TransportTrackingOutStandingV2 = transportTrackingOutStandingList
                    },
                    locationid = Convert.ToInt32(loginService.activeUser.location),
                    userEmail = loginService.activeUser.userName?.ToString()
                };

                var result = await TransportTrackingV2.SentOutboundDataSelesaiMuatAwalV2(token, acong);

                if (result.isSuccess)
                {
                    // SIMPAN ke pending dulu sebelum reset UI agar tidak terblokir setelah ResetFormSuccess()
                    pendingOutboundId = sentSelesaiMuat.OutbondId ?? primaryOutboundId ?? string.Empty;
                    pendingToSiteId = sentSelesaiMuat.ToSiteId ?? toSiteId ?? string.Empty;
                    pendingToSiteName = sentSelesaiMuat.ToSiteName ?? toSiteName ?? string.Empty;

                    message = "Data berhasil dikirimkan.";
                    showMessageModal = true;
                    showConfirmLMModal = true;

                    isLoading = false;
                    ResetFormSuccess();
                }
                else
                {
                    message = "Error occurred: " + (result.ErrorMessage ?? "Unknown error");
                    isLoading = false;
                    showMessageModal = true;
                }
            }
            catch (Exception ex)
            {
                isLoading = false;
                message = "Exception occurred: " + ex.Message;
                showMessageModal = true;
            }
        }

        private void ConfirmLMYes()
        {
            // Tutup modal, tetap di currentStep == 1
            showConfirmLMModal = false;

            // Biarkan pending tetap ada agar tidak terblokir saat user melanjutkan nanti
            StateHasChanged();
        }

        private void ConfirmLMNo()
        {
            // Tutup modal dan pindah ke langkah 2
            // Restore Outbound/ToSite dari pending agar tidak 'terblokir'
            if (!string.IsNullOrWhiteSpace(pendingOutboundId))
            {
                primaryOutboundId = pendingOutboundId;
                toSiteId = pendingToSiteId;
                toSiteName = pendingToSiteName;
            }

            showConfirmLMModal = false;
            currentStep = 2;

            StateHasChanged();
        }


    }
}
