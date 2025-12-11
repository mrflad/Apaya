using Blazored.SessionStorage;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml.Spreadsheet;
using Irony.Parsing;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Newtonsoft.Json.Linq;
using SupplyChainApplication.Client.Services.TransportTrackingServices;
using SupplyChainApplication.Client.Services.TransportTrackingV2;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.TransportTrackingV2;

namespace SupplyChainApplication.Client.Pages.TransportTrackingV2
{
    public partial class ScanProsesMuatDC : ComponentBase
    {
        [Inject] public ITransportTrackingV2Service TransportTrackingV2 { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        [Inject]
        public ISyncSessionStorageService SessionStorage { get; set; }

        private string errorMessage;

        private bool isLoading = true;
        private LoginUser user { get; set; } = new LoginUser();
        List<LoadingManifestEntry> loadingManifestEntries = new List<LoadingManifestEntry>();
        private bool showErrorMessage = false;
        public string? alertMessage = "";
        private string token;
        private string message = "";
        private Guid inputFileId = Guid.NewGuid();
        public List<DailyDelivery> FileResult { get; set; } = new List<DailyDelivery>();

        public List<NoPolisiCekList> GetCekNoPolisi { get; set; } = new();

        List<TransportTrackingTypeFileDC> TransportTrackingTypeFile = new List<TransportTrackingTypeFileDC>();

        private readonly List<ReturnMessageAntrian> _antrianData = new();
        public IReadOnlyList<ReturnMessageAntrian> AntrianData => _antrianData;
        private string _nopolisi = string.Empty;

        private bool showMessageModal = false;

        private bool showConfirmDialog = false;
        private string confirmDialogMessage = "";
        private string reasonInput = "";
        private bool showReasonInput = false;
        private ReturnMessageAntrian? SelectValueAntrian { get; set; }
        // atau koleksi data:
        private List<ReturnMessageAntrian>? _antri;
        private ReturnMessageAntrian? _pendingAntrianForUpdate;
        private const string CapacityDeniedPrefix = "TIDAK DIIZINKAN - Kapasitas Loading Muat Penuh";


        // ✅ TAMBAHKAN CLASS BARU UNTUK MULTI DROP
        public class MultiDropEntry
        {
            public int Id { get; set; }
            public string NolM { get; set; } = string.Empty;
            public string LocationId { get; set; } = string.Empty;
        }

        // ✅ DALAM CLASS ScanProsesMuatDC, TAMBAHKAN VARIABLE INI:
        private bool isMultiDrop = false;
        private List<MultiDropEntry> multiDropEntries = new List<MultiDropEntry>();
        private int multiDropIdCounter = 1;



        public class LoadingManifestEntry
        {
            public string NolM { get; set; } = string.Empty;

        }


        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            isLoading = false;
            loadingManifestEntries.Add(new LoadingManifestEntry());

            // ✅ PERBARUI INI
            multiDropEntries.Add(new MultiDropEntry { Id = 1 });

            await base.OnInitializedAsync();
        }

        //public string NoPolisi
        //{
        //    get => _nopolisi;
        //    set
        //    {
        //        var upper = (value ?? string.Empty).ToUpperInvariant();
        //        if (_nopolisi == upper) return;
        //        _nopolisi = upper;
        //        _ = InvokeAsync(StateHasChanged);
        //    }
        //}


        public string NoPolisi
        {
            get => _nopolisi;
            set
            {
                var incoming = value ?? string.Empty;
                var cleaned = new string(incoming.Where(c => !char.IsWhiteSpace(c)).ToArray());

                if (string.Equals(_nopolisi, cleaned, StringComparison.Ordinal))
                    return;

                _nopolisi = cleaned;

                // Trigger pencarian otomatis ketika panjang 7/8
                if (_nopolisi.Length == 7 || _nopolisi.Length == 8)
                {
                    _ = InvokeAsync(LoadData);
                }
                else
                {
                    errorMessage = string.Empty;
                    GetCekNoPolisi.Clear();
                }

                _ = InvokeAsync(StateHasChanged);
            }
        }

        private void AddNewMultiDropEntry()
        {
            // Cari ID maksimal yang ada, terus tambah 1
            var maxId = multiDropEntries.Count > 0 ? multiDropEntries.Max(x => x.Id) : 0;

            var newEntry = new MultiDropEntry
            {
                Id = maxId + 1,
                NolM = string.Empty,
                LocationId = string.Empty
            };
            multiDropEntries.Add(newEntry);
            StateHasChanged();
        }
        private void RemoveMultiDropEntry(int id)
        {
            var entryToRemove = multiDropEntries.FirstOrDefault(x => x.Id == id);
            if (entryToRemove != null)
            {
                multiDropEntries.Remove(entryToRemove);
                StateHasChanged();
            }
        }

        private async Task LoadData()
        {
            try
            {
                var cekTypeMobil = new NoPolisiCekModel { Nopol = NoPolisi };

                var request = new QueryModel<NoPolisiCekModel>
                {
                    Data = cekTypeMobil,
                    userEmail = loginService?.activeUser?.userName?.ToString(),
                    locationid = Convert.ToInt32(loginService?.activeUser?.location ?? "0")
                };

                var result = await TransportTrackingV2.GetCekNoPolisiDC(request, token);

                if (result.isSuccess && result.Data != null && result.Data.Any())
                {
                    GetCekNoPolisi = result.Data;
                    errorMessage = string.Empty;

                }
                else
                {
                    // Tidak ada data: jangan paksa alert error
                    GetCekNoPolisi.Clear();
                    errorMessage = string.Empty;

                }
            }
            catch (Exception ex)
            {
                alertMessage = $"An error occurred: {ex.Message}";

            }
            finally
            {
                await InvokeAsync(StateHasChanged);
            }
        }


        private void AddNewLoadingManifestEntry()
        {
            loadingManifestEntries.Add(new LoadingManifestEntry());
            isDataSesuai = false;
            StateHasChanged();
        }

        private void RemoveLoadingManifestEntry(int index)
        {
            if (index >= 0 && index < loadingManifestEntries.Count)
            {
                loadingManifestEntries.RemoveAt(index);
                isDataSesuai = false;
                StateHasChanged();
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
            var lastId = TransportTrackingTypeFile.OrderByDescending(x => x.Id).FirstOrDefault();
            if (lastId == null)
            {
                newData.Id = 1;
            }
            else
            {
                newData.Id = lastId.Id + 1;
            }

            TransportTrackingTypeFile.Add(newData);
        }

        private static bool RequiresReason(string? msg)
        {
            if (string.IsNullOrWhiteSpace(msg)) return false;
            // Gunakan StartsWith agar tetap jalan meski angka Max/Urutan berubah-ubah
            return msg.Trim().StartsWith(CapacityDeniedPrefix, StringComparison.OrdinalIgnoreCase);
        }
        private void deleteTask(TransportTrackingTypeFileDC data)
        {
            TransportTrackingTypeFile.Remove(data);
        }
        private async Task OnInputFileChange(InputFileChangeEventArgs e, int Id)
        {
            try
            {
                if (e.File.Size <= 5242880)
                {
                    var newData = TransportTrackingTypeFile.Where(x => x.Id == Id).FirstOrDefault();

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
                    // Handle file size error
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString()); // Log error
            }
            StateHasChanged();
        }


        private bool isDataSesuai = false;
        private bool isIdStatusValid = true;

        private void ResetValidationState()
        {
            isDataSesuai = false;
            isIdStatusValid = true; // ✅ TAMBAHKAN INI
            _antrianData.Clear();
            showErrorMessage = false;
            StateHasChanged();
        }


        private async Task CekLM()
        {
            try
            {
                isLoading = true;
                showErrorMessage = false;
                isDataSesuai = false;
                isIdStatusValid = true;
                _pendingAntrianForUpdate = null;   // reset kandidat
                                                   //_antrianData.Clear();            // opsional: uncomment kalau ingin reset total
                StateHasChanged();

                var lmList = loadingManifestEntries
                    .Select(x => x?.NolM?.Trim())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (lmList.Count == 0)
                {
                    message = "Masukkan minimal 1 nomor Loading Manifest.";
                    showMessageModal = true;
                    return;
                }

                if (string.IsNullOrWhiteSpace(NoPolisi))
                {
                    message = "No Polisi harus diisi.";
                    showMessageModal = true;
                    return;
                }

                var tipeKendaraan = GetCekNoPolisi?.FirstOrDefault()?.Type ?? string.Empty;

                var sentCekLM = new DailyDeliveryModelQuery
                {
                    ToSiteId = user.locationId,
                    StatusCode = "ALL",
                    LMStatus = "N",
                    NoPolisi = string.Empty,
                    NoLM = lmList,
                    Type = tipeKendaraan
                };

                var reqCekLM = new QueryModel<DailyDeliveryModelQuery>
                {
                    Data = sentCekLM,
                    userEmail = loginService?.activeUser?.userName?.ToString(),
                    locationid = Convert.ToInt32(loginService?.activeUser?.location ?? "0")
                };

                var resultData = await TransportTrackingV2.DailyDeliveryCekLMV2(reqCekLM, token);
                FileResult = resultData ?? new List<DailyDelivery>();

                // <-- PENAMBAHAN: jika ada item dengan Status == "GAGAL", tampilkan pesannya dan stop
                if (resultData != null && resultData.Count > 0)
                {
                    var gagalItems = resultData
                        .Where(r => string.Equals(r?.Status, "GAGAL", StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    if (gagalItems.Count > 0)
                    {
                        // gabungkan pesan unik dari item-item gagal (jika ada lebih dari satu)
                        var messages = gagalItems
                            .Select(g => (g?.Message ?? string.Empty).Trim())
                            .Where(m => !string.IsNullOrWhiteSpace(m))
                            .Distinct()
                            .ToList();

                        message = messages.Count > 0 ? string.Join("; ", messages) : "Terjadi kesalahan (GAGAL).";
                        showMessageModal = true;
                        return;
                    }
                }
                // <-- end penambahan

                if (resultData == null || resultData.Count == 0)
                {
                    message = "Tidak ada data LM yang perlu dicek.";
                    showMessageModal = true;
                    return;
                }
                else if (FileResult.FirstOrDefault()?.Message == "DO NUMBER BERBEDA")
                {
                    message = FileResult.FirstOrDefault()?.Message ?? "DO NUMBER BERBEDA";
                    showMessageModal = true;
                    return;
                }

                var plates = resultData
                    .Select(r => r?.No_Vehicle?.Trim())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (plates.Count == 0)
                {
                    alertMessage = "Data ditemukan tapi No_Vehicle kosong.";
                    showErrorMessage = true;
                    return;
                }

                bool nopolDitemukan = plates.Any(plate =>
                    plate.Equals(NoPolisi, StringComparison.OrdinalIgnoreCase));

                if (!nopolDitemukan)
                {
                    message = "No Polisi di LM berbeda dengan input.";
                    showMessageModal = true;
                    return;
                }

                bool allSesuai = true;

                foreach (var plate in plates)
                {
                    var dailyDeliveryData = resultData
                        .FirstOrDefault(r => string.Equals(r?.No_Vehicle?.Trim(), plate, StringComparison.OrdinalIgnoreCase));

                    string jumlahLM = dailyDeliveryData?.JumlahLM ?? "0";

                    var sentCekNoUrut = new CekNopolAntrian
                    {
                        NoPolisi = plate,
                        JumlahLM = jumlahLM,
                        NoLM = lmList
                    };

                    var reqCekNoUrut = new QueryModel<CekNopolAntrian>
                    {
                        Data = sentCekNoUrut,
                        userEmail = loginService?.activeUser?.userName?.ToString(),
                        locationid = Convert.ToInt32(loginService?.activeUser?.location ?? "0")
                    };

                    var resultCekNopol = await TransportTrackingV2.CekNopolOutboundV2(token, reqCekNoUrut);
                    var msg = resultCekNopol?.Data?.message?.ToString() ?? string.Empty;

                    if (msg.Trim().Equals("DATA SESUAI", StringComparison.OrdinalIgnoreCase)
                        && resultCekNopol?.Data != null)
                    {
                        if (int.TryParse(resultCekNopol.Data.IdStatus, out var statusId) && statusId != 1)
                        {
                            isIdStatusValid = false;
                            message = "No Polisi sudah diproses.";
                            showMessageModal = true;
                            return;
                        }

                        _antrianData.Add(new ReturnMessageAntrian
                        {
                            OutbondId = resultCekNopol.Data.OutbondId,
                            NoAntrian = resultCekNopol.Data.NoAntrian,
                            Type = resultCekNopol.Data.Type,
                            Nopol = string.IsNullOrWhiteSpace(resultCekNopol.Data.Nopol) ? plate : resultCekNopol.Data.Nopol,
                            DriverName = resultCekNopol.Data.DriverName,
                            Expedisi = resultCekNopol.Data.Expedisi,
                            IdStatus = resultCekNopol.Data.IdStatus
                        });
                    }
                    else
                    {
                        allSesuai = false;

                        if (!string.IsNullOrWhiteSpace(msg))
                        {
                            // Simpan kandidat antrian untuk keperluan SaveUpdateAntrian (override dengan alasan)
                            _pendingAntrianForUpdate = new ReturnMessageAntrian
                            {
                                OutbondId = resultCekNopol?.Data?.OutbondId,
                                NoAntrian = resultCekNopol?.Data?.NoAntrian,
                                Type = resultCekNopol?.Data?.Type,
                                Nopol = string.IsNullOrWhiteSpace(resultCekNopol?.Data?.Nopol) ? plate : resultCekNopol?.Data?.Nopol,
                                DriverName = resultCekNopol?.Data?.DriverName,
                                Expedisi = resultCekNopol?.Data?.Expedisi,
                                IdStatus = resultCekNopol?.Data?.IdStatus
                            };

                            // Tampilkan dialog konfirmasi + minta alasan
                            confirmDialogMessage = $"Nopol {plate}: {msg}";
                            showConfirmDialog = true;

                            // HANYA tampilkan textarea reason untuk pesan "Kapasitas Loading Muat Penuh..."
                            showReasonInput = RequiresReason(msg);

                            // reset reason setiap kali dialog muncul
                            reasonInput = string.Empty;

                            return; // Stop proses, tunggu aksi user (Submit/Cancel)
                        }
                        else
                        {
                            message = $"Nopol {plate}: Terjadi kesalahan saat memeriksa.";
                            showMessageModal = true;
                            return;
                        }
                    }
                }

                if (allSesuai)
                {
                    isDataSesuai = true;
                    message = "Data Sesuai";
                    showMessageModal = true;

                    if (!TransportTrackingTypeFile.Any() && isIdStatusValid)
                        addLine();
                }
            }
            catch (Exception ex)
            {
                message = $"An error occurred: {ex.Message}";
                showMessageModal = true;
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }




        private async Task CekLMMultiDrop()
        {
            try
            {
                isLoading = true;
                showErrorMessage = false;
                isDataSesuai = false;
                isIdStatusValid = true;
                _pendingAntrianForUpdate = null;
                StateHasChanged();

                // ✅ EKSTRAK DATA DARI MULTI DROP ENTRIES
                var multiDropData = multiDropEntries
                    .Where(x => !string.IsNullOrWhiteSpace(x?.NolM?.Trim()) && !string.IsNullOrWhiteSpace(x?.LocationId?.Trim()))
                    .ToList();

                if (multiDropData.Count == 0)
                {
                    message = "Masukkan minimal 1 nomor Loading Manifest dan Lokasi.";
                    showMessageModal = true;
                    return;
                }

                // ✅ BUAT LIST UNTUK LM DAN LOKASI (DENGAN URUTAN YANG SAMA)
                var lmList = multiDropData
                    .Select(x => x.NolM.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                var locationIdList = multiDropData
                    .Select(x => x.LocationId.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (string.IsNullOrWhiteSpace(NoPolisi))
                {
                    message = "No Polisi harus diisi.";
                    showMessageModal = true;
                    return;
                }

                var tipeKendaraan = GetCekNoPolisi?.FirstOrDefault()?.Type ?? string.Empty;

                // ✅ GUNAKAN MODEL MULTI DROP
                var sentCekLM = new DailyDeliveryMultiDropModelQuery
                {
                    ToSiteId = locationIdList,  // ✅ LIST OF LOCATIONS
                    StatusCode = "ALL",
                    LMStatus = "N",
                    NoPolisi = string.Empty,
                    NoLM = lmList,  // ✅ LIST OF LM
                    Type = tipeKendaraan
                };

                var reqCekLM = new QueryModel<DailyDeliveryMultiDropModelQuery>
                {
                    Data = sentCekLM,
                    userEmail = loginService?.activeUser?.userName?.ToString(),
                    locationid = Convert.ToInt32(loginService?.activeUser?.location ?? "0")
                };

                // ✅ KIRIM KE SERVICE DENGAN MODEL MULTI DROP
                var resultData = await TransportTrackingV2.DailyDeliveryCekLMMultiDropV2(reqCekLM, token);
                FileResult = resultData ?? new List<DailyDelivery>();

                // <-- PENAMBAHAN: jika ada item dengan Status == "GAGAL", tampilkan pesannya dan stop
                if (resultData != null && resultData.Count > 0)
                {
                    var gagalItems = resultData
                        .Where(r => string.Equals(r?.Status, "GAGAL", StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    if (gagalItems.Count > 0)
                    {
                        var messages = gagalItems
                            .Select(g => (g?.Message ?? string.Empty).Trim())
                            .Where(m => !string.IsNullOrWhiteSpace(m))
                            .Distinct()
                            .ToList();

                        message = messages.Count > 0 ? string.Join("; ", messages) : "Terjadi kesalahan (GAGAL).";
                        showMessageModal = true;
                        return;
                    }
                }
                // <-- end penambahan

                if (resultData == null || resultData.Count == 0)
                {
                    message = "Tidak ada data LM yang perlu dicek.";
                    showMessageModal = true;
                    return;
                }
                else if (FileResult.FirstOrDefault()?.Message == "DO NUMBER BERBEDA")
                {
                    message = FileResult.FirstOrDefault()?.Message ?? "DO NUMBER BERBEDA";
                    showMessageModal = true;
                    return;
                }

                var plates = resultData
                    .Select(r => r?.No_Vehicle?.Trim())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (plates.Count == 0)
                {
                    alertMessage = "Data ditemukan tapi No_Vehicle kosong.";
                    showErrorMessage = true;
                    return;
                }

                bool nopolDitemukan = plates.Any(plate =>
                    plate.Equals(NoPolisi, StringComparison.OrdinalIgnoreCase));

                if (!nopolDitemukan)
                {
                    message = "No Polisi di LM berbeda dengan input.";
                    showMessageModal = true;
                    return;
                }

                bool allSesuai = true;

                foreach (var plate in plates)
                {
                    var dailyDeliveryData = resultData
                        .FirstOrDefault(r => string.Equals(r?.No_Vehicle?.Trim(), plate, StringComparison.OrdinalIgnoreCase));

                    string jumlahLM = dailyDeliveryData?.JumlahLM ?? "0";

                    var sentCekNoUrut = new CekNopolAntrian
                    {
                        NoPolisi = plate,
                        JumlahLM = jumlahLM,
                        NoLM = lmList
                    };

                    var reqCekNoUrut = new QueryModel<CekNopolAntrian>
                    {
                        Data = sentCekNoUrut,
                        userEmail = loginService?.activeUser?.userName?.ToString(),
                        locationid = Convert.ToInt32(loginService?.activeUser?.location ?? "0")
                    };

                    var resultCekNopol = await TransportTrackingV2.CekNopolOutboundV2(token, reqCekNoUrut);
                    var msg = resultCekNopol?.Data?.message?.ToString() ?? string.Empty;

                    if (msg.Trim().Equals("DATA SESUAI", StringComparison.OrdinalIgnoreCase)
                        && resultCekNopol?.Data != null)
                    {
                        if (int.TryParse(resultCekNopol.Data.IdStatus, out var statusId) && statusId != 1)
                        {
                            isIdStatusValid = false;
                            message = "No Polisi sudah diproses.";
                            showMessageModal = true;
                            return;
                        }

                        _antrianData.Add(new ReturnMessageAntrian
                        {
                            OutbondId = resultCekNopol.Data.OutbondId,
                            NoAntrian = resultCekNopol.Data.NoAntrian,
                            Type = resultCekNopol.Data.Type,
                            Nopol = string.IsNullOrWhiteSpace(resultCekNopol.Data.Nopol) ? plate : resultCekNopol.Data.Nopol,
                            DriverName = resultCekNopol.Data.DriverName,
                            Expedisi = resultCekNopol.Data.Expedisi,
                            IdStatus = resultCekNopol.Data.IdStatus
                        });
                    }
                    else
                    {
                        allSesuai = false;

                        if (!string.IsNullOrWhiteSpace(msg))
                        {
                            _pendingAntrianForUpdate = new ReturnMessageAntrian
                            {
                                OutbondId = resultCekNopol?.Data?.OutbondId,
                                NoAntrian = resultCekNopol?.Data?.NoAntrian,
                                Type = resultCekNopol?.Data?.Type,
                                Nopol = string.IsNullOrWhiteSpace(resultCekNopol?.Data?.Nopol) ? plate : resultCekNopol?.Data?.Nopol,
                                DriverName = resultCekNopol?.Data?.DriverName,
                                Expedisi = resultCekNopol?.Data?.Expedisi,
                                IdStatus = resultCekNopol?.Data?.IdStatus
                            };

                            confirmDialogMessage = $"Nopol {plate}: {msg}";
                            showConfirmDialog = true;
                            showReasonInput = RequiresReason(msg);
                            reasonInput = string.Empty;

                            return;
                        }
                        else
                        {
                            message = $"Nopol {plate}: Terjadi kesalahan saat memeriksa.";
                            showMessageModal = true;
                            return;
                        }
                    }
                }

                if (allSesuai)
                {
                    isDataSesuai = true;
                    message = "Data Sesuai";
                    showMessageModal = true;

                    if (!TransportTrackingTypeFile.Any() && isIdStatusValid)
                        addLine();
                }
            }
            catch (Exception ex)
            {
                message = $"An error occurred: {ex.Message}";
                showMessageModal = true;
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }



        private void OnConfirmCancel()
        {
            _pendingAntrianForUpdate = null;

            showConfirmDialog = false;
            showReasonInput = false;
            reasonInput = "";
            isDataSesuai = false;
            StateHasChanged();
        }


        private (string ToSiteId, string ToSiteName) GetSelectedSite()
        {
            var locIdStr = Convert.ToString(user?.locationId)?.Trim();


            if (string.IsNullOrEmpty(locIdStr))
                return ("", "HO - HEAD OFFICE");

            var loc = loginService.locationsList?
                .FirstOrDefault(l => Convert.ToString(l.locationId) == locIdStr);

            var name = loc?.locationName ?? string.Empty;


            return (locIdStr, name);
        }

        private async Task SaveUpdateAntrian()
        {
            try
            {
                // Ambil OutbondId prioritas dari kandidat yang sedang dikonfirmasi
                var primaryOutboundId = _pendingAntrianForUpdate?.OutbondId
                                        ?? _antrianData.FirstOrDefault()?.OutbondId;

                if (string.IsNullOrWhiteSpace(primaryOutboundId))
                {
                    message = "OutbondId tidak ditemukan dari data antrian.";
                    showMessageModal = true;
                    return;
                }

                // (opsional) alasan wajib saat override
                if (showReasonInput && string.IsNullOrWhiteSpace(reasonInput))
                {
                    message = "Harap isi alasan pada kolom keterangan.";
                    showMessageModal = true;
                    return;
                }

                var sentUpdateAntrian = new SaveUpdateAntrianDCParam
                {
                    OutbondId = primaryOutboundId.Trim(),
                    Comment = reasonInput?.Trim() ?? "",
                    locationID = loginService.activeUser.location
                };

                var reqsentUpdateAntrian = new QueryModel<SaveUpdateAntrianDCParam>
                {
                    Data = sentUpdateAntrian,
                    userEmail = loginService?.activeUser?.userName?.ToString(),
                    locationid = Convert.ToInt32(loginService?.activeUser?.location ?? "0")
                };

                var resultData = await TransportTrackingV2.SentUpdateDataAntrian(reqsentUpdateAntrian, token);
                var msg = resultData?.Data?.message?.ToString() ?? string.Empty;
                if (msg.Trim().Equals("BERHASIL", StringComparison.OrdinalIgnoreCase))
                {
                    message = "Data Berhasil Di simpan";
                    showMessageModal = true;
                    ResetForm();
                }
                else
                {
                    message = "Data Gagal Di simpan";
                    showMessageModal = true;
                }
                // reset state dialog
                showConfirmDialog = false;
                showReasonInput = false;
                reasonInput = "";
                _pendingAntrianForUpdate = null;
            }
            catch (Exception ex)
            {
                message = "Exception occurred: " + ex.Message;
                showMessageModal = true;
            }
        }


        private async Task SaveProsesMuatData()
        {
            try
            {
                // Validasi data antrian
                if (!_antrianData.Any())
                {
                    message = "Belum ada data antrian yang valid. Silakan klik '✅ Validasi Data' dulu.";
                    showMessageModal = true;
                    return;
                }


                var transportTrackingInitialList = loadingManifestEntries
                .Select(container => new SentLoadingManifestV2
                {
                    LoadingManifestV2 = container.NolM
                }).ToList();



                // Ambil OutbondId utama dari data antrian pertama
                var primaryOutboundId = _antrianData.FirstOrDefault()?.OutbondId;
                if (string.IsNullOrWhiteSpace(primaryOutboundId))
                {
                    message = "OutbondId tidak ditemukan dari data antrian.";
                    showMessageModal = true;
                    return;
                }


                if (TransportTrackingTypeFile == null || TransportTrackingTypeFile.Count == 0)
                {
                    message = "Harap upload minimal 1 file.";
                    showMessageModal = true;
                    await InvokeAsync(StateHasChanged);
                    return;
                }

                var anyWithContent = TransportTrackingTypeFile.Any(x => x.fileContent != null && x.fileContent.Length > 0);
                if (!anyWithContent)
                {
                    message = "Setidaknya satu file harus selesai diupload (fileContent tidak boleh kosong).";
                    showMessageModal = true;
                    await InvokeAsync(StateHasChanged);
                    return;
                }
                // Ambil site info
                var (toSiteId, toSiteName) = GetSelectedSite();

                // Generate GUID untuk LMId
                var lmId = Guid.NewGuid().ToString(); // atau bisa juga: Guid.NewGuid().ToString("N") untuk format tanpa dash

                // Buat object parameter untuk dikirim

                string jumlahTRValue = FileResult
                .FirstOrDefault(d => !string.IsNullOrWhiteSpace(d.JumlahTR))
                ?.JumlahTR ?? "0";

                var sentOutboundProcess = new ScanProsesMuatParam
                {
                    OutbondId = primaryOutboundId,
                    ToSiteId = toSiteId,
                    ToSiteName = toSiteName,
                    NoLM = loadingManifestEntries
                                    .Select(e => e.NolM)
                                    .Where(s => !string.IsNullOrWhiteSpace(s))
                                    .Distinct(StringComparer.OrdinalIgnoreCase)
                                    .ToList(),
                    LMId = lmId,
                    JumlahTRExcel = jumlahTRValue

                };

                var acong = new QueryModel<TransportTrackingDetailParam>
                {
                    Data = new TransportTrackingDetailParam
                    {
                        ScanProsesMuatDC = sentOutboundProcess,
                        TransportTrackingTypeFiles = TransportTrackingTypeFile,
                        TransportTrackingLoadingManifestV2 = transportTrackingInitialList
                    },
                    locationid = Convert.ToInt32(loginService.activeUser.location),
                    userEmail = loginService.activeUser.userName?.ToString()
                };

                // Panggil service
                var result = await TransportTrackingV2.SentOutboundDataProsesMuatV2(token, acong);

                if (result?.isSuccess == true)
                {
                    message = "Submit berhasil. Data selesai muat telah dikirim.";
                    showMessageModal = true;

                    // Reset form setelah berhasil
                    ResetForm();
                }
                else
                {
                    message = string.IsNullOrWhiteSpace(result?.ErrorMessage)
                        ? "Submit gagal. Silakan coba lagi."
                        : result.ErrorMessage;
                    showMessageModal = true;
                }
            }
            catch (Exception ex)
            {
                message = "Exception occurred: " + ex.Message;
                showMessageModal = true;
            }
            finally
            {
                StateHasChanged();
            }
        }


        private async Task SaveProsesMuatMultiDrop()
        {
            try
            {
                // 1) Validasi data antrian
                var primaryOutboundIdMultiDrop = _antrianData.FirstOrDefault()?.OutbondId;
                if (string.IsNullOrWhiteSpace(primaryOutboundIdMultiDrop))
                {
                    message = "OutbondId tidak ditemukan dari data antrian.";
                    showMessageModal = true;
                    return;
                }

                if (string.IsNullOrWhiteSpace(NoPolisi))
                {
                    message = "No Polisi harus diisi.";
                    showMessageModal = true;
                    return;
                }

                // 2) Ambil semua baris DailyDelivery yang relevan untuk NoPolisi ini
                var fileForNopol = FileResult
                    .Where(d => !string.IsNullOrWhiteSpace(d?.No_Vehicle)
                             && d.No_Vehicle.Trim().Equals(NoPolisi.Trim(), StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (fileForNopol.Count == 0)
                {
                    message = "Tidak ada data DailyDelivery untuk No Polisi tersebut.";
                    showMessageModal = true;
                    return;
                }

                // Ambil destinasi unik untuk pengecekan jumlah (fallback)
                var uniqueDestinations = fileForNopol
                    .Select(d => new
                    {
                        SiteId = (d?.Destination_Site ?? string.Empty).Trim(),
                        SiteName = (d?.Destination_Site_Name ?? string.Empty).Trim()
                    })
                    .Where(x => !string.IsNullOrWhiteSpace(x.SiteId) || !string.IsNullOrWhiteSpace(x.SiteName))
                    .Distinct()
                    .ToList();

                if (uniqueDestinations.Count == 0)
                {
                    message = "Tidak ada destinasi pada data DailyDelivery untuk No Polisi tersebut.";
                    showMessageModal = true;
                    return;
                }

                // 3) Jika user mengisi multiDropEntries -> gunakan itu sebagai sumber kebenaran urutan LM dan lokasi
                var entriesWithLmAndLoc = multiDropEntries
                    .Where(e => !string.IsNullOrWhiteSpace(e?.NolM?.Trim()) && !string.IsNullOrWhiteSpace(e?.LocationId?.Trim()))
                    .ToList();

                List<string> lmList;
                List<string> toSiteIds;
                List<string> toSiteNames;

                if (entriesWithLmAndLoc.Any())
                {
                    // gunakan urutan dan lokasi yang dipilih user
                    lmList = entriesWithLmAndLoc.Select(e => e.NolM.Trim()).ToList();
                    toSiteIds = entriesWithLmAndLoc.Select(e => e.LocationId.Trim()).ToList();

                    // cari ToSiteName dari loginService.locationsList jika ada, else kosong
                    toSiteNames = entriesWithLmAndLoc.Select(e =>
                    {
                        var loc = loginService?.locationsList?
                            .FirstOrDefault(l => Convert.ToString(l.locationId) == (e.LocationId ?? "").Trim());
                        return (loc?.locationName ?? string.Empty).Trim();
                    }).ToList();
                }
                else
                {
                    // fallback: gunakan loadingManifestEntries (single LM list) dan mapping dari FileResult
                    lmList = loadingManifestEntries
                        .Select(x => x?.NolM?.Trim())
                        .Where(s => !string.IsNullOrWhiteSpace(s))
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();

                    // mapping LM -> ToSite berdasarkan FileResult (cari baris yang mengandung LM)
                    toSiteIds = new List<string>();
                    toSiteNames = new List<string>();

                    foreach (var lm in lmList)
                    {
                        var matched = fileForNopol
                            .FirstOrDefault(d =>
                            {
                                var lmVal = GetLmValueFromDailyDelivery(d);
                                return !string.IsNullOrWhiteSpace(lmVal) &&
                                       string.Equals(lmVal.Trim(), lm.Trim(), StringComparison.OrdinalIgnoreCase);
                            });

                        if (matched != null)
                        {
                            toSiteIds.Add((matched?.Destination_Site ?? string.Empty).Trim());
                            toSiteNames.Add((matched?.Destination_Site_Name ?? string.Empty).Trim());
                        }
                        else
                        {
                            // fallback deterministik: ambil destinasi unik di posisi yg sama
                            var idx = lmList.IndexOf(lm);
                            var fallback = uniqueDestinations.ElementAtOrDefault(idx);
                            toSiteIds.Add(fallback?.SiteId ?? string.Empty);
                            toSiteNames.Add(fallback?.SiteName ?? string.Empty);
                        }
                    }
                }

                // 4) Validasi jumlah LM harus sama dengan jumlah destinasi DailyDelivery
                if (lmList.Count != uniqueDestinations.Count)
                {
                    message = $"Jumlah LM ({lmList.Count}) tidak sama dengan jumlah destinasi DailyDelivery ({uniqueDestinations.Count}). Samakan jumlahnya dulu (setiap drop butuh 1 LM).";
                    showMessageModal = true;
                    return;
                }

                // 5) Pastikan semua toSiteIds terisi (jika tidak, tangani error)
                if (toSiteIds.Any(s => string.IsNullOrWhiteSpace(s)))
                {
                    message = "Gagal menentukan ToSiteId untuk semua LM. Periksa kembali pemilihan lokasi pada tiap Drop atau data DailyDelivery.";
                    showMessageModal = true;
                    return;
                }

                // 6) Ambil JumlahTRExcel dari FileResult
                string jumlahTRValueMultiDrop = FileResult
                    .FirstOrDefault(d => !string.IsNullOrWhiteSpace(d?.JumlahTR))?.JumlahTR ?? "0";

                // 7) Susun payload dan kirim
                var lmId = Guid.NewGuid().ToString();

                var sentMultiDrop = new ScanProsesMuatMultiDropParam
                {
                    OutbondId = primaryOutboundIdMultiDrop,
                    NoLM = lmList,
                    ToSiteId = toSiteIds,
                    ToSiteName = toSiteNames,
                    LMId = lmId,
                    JumlahTRExcel = jumlahTRValueMultiDrop
                };

                var transportTrackingInitialList = lmList
                    .Select(l => new SentLoadingManifestV2 { LoadingManifestV2 = l })
                    .ToList();

                var transportTrackingToSiteIds = toSiteIds
                    .Select(t => new SentToSiteIdV2 { ToSiteId = t })
                    .ToList();

                var transportTrackingToSiteNames = toSiteNames
                    .Select(t => new SentToSiteNameV2 { ToSiteName = t })
                    .ToList();

                var reqPayload = new QueryModel<TransportTrackingMultiDropParam>
                {
                    Data = new TransportTrackingMultiDropParam
                    {
                        ScanProsesMuatMultDropDC = sentMultiDrop,
                        TransportTrackingTypeFiles = TransportTrackingTypeFile,
                        TransportTrackingLoadingManifestV2 = transportTrackingInitialList,
                        TransportTrackingSentToSiteIdV2 = transportTrackingToSiteIds,
                        TransportTrackingSentToSiteNameV2 = transportTrackingToSiteNames,
                    },
                    locationid = Convert.ToInt32(loginService.activeUser.location),
                    userEmail = loginService.activeUser.userName?.ToString()
                };

                var result = await TransportTrackingV2.SentOutboundDataProsesMuatMultiDropV2(token, reqPayload);
                if (result?.isSuccess == true)
                {
                    message = "Submit MultiDrop berhasil. Data selesai muat telah dikirim.";
                    showMessageModal = true;
                    ResetForm();
                }
                else
                {
                    message = string.IsNullOrWhiteSpace(result?.ErrorMessage)
                        ? "Submit MultiDrop gagal. Silakan coba lagi."
                        : result.ErrorMessage;
                    showMessageModal = true;
                }
            }
            catch (Exception ex)
            {
                message = "Exception occurred: " + ex.Message;
                showMessageModal = true;
            }
        }


        // helper untuk mengambil nilai LM dari objek DailyDelivery (coba beberapa nama properti umum)
        private string GetLmValueFromDailyDelivery(DailyDelivery d)
        {
            if (d == null) return string.Empty;

            // coba berbagai nama property yang mungkin dipakai di model DailyDelivery
            var candidateNames = new[]
            {
        "NoLM", "NolM", "No_LM", "LoadingManifest", "LoadingManifestNo", "NolLM", "NoLMV2"
    };

            var type = d.GetType();
            foreach (var name in candidateNames)
            {
                var p = type.GetProperty(name, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.IgnoreCase);
                if (p != null)
                {
                    var val = p.GetValue(d);
                    if (val != null)
                        return val.ToString() ?? string.Empty;
                }
            }

            // fallback: coba properti yang berisi "LM" di namanya
            var fuzzy = type.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
                .FirstOrDefault(pp => pp.Name.IndexOf("LM", StringComparison.OrdinalIgnoreCase) >= 0
                                      || pp.Name.IndexOf("Loading", StringComparison.OrdinalIgnoreCase) >= 0);
            if (fuzzy != null)
            {
                var v = fuzzy.GetValue(d);
                return v?.ToString() ?? string.Empty;
            }

            return string.Empty;
        }


        private void ResetForm()
        {
            loadingManifestEntries.Clear();
            loadingManifestEntries.Add(new LoadingManifestEntry());
            TransportTrackingTypeFile.Clear();
            _antrianData.Clear();
            multiDropEntries.Clear();
            isDataSesuai = false;
            isIdStatusValid = true;
            isMultiDrop = false;
            showErrorMessage = false;
            NoPolisi = string.Empty;
            StateHasChanged();
        }
    }
}