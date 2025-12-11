using Blazored.SessionStorage;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.TransportTrackingV2;
using SupplyChainApplication.Shared.MainModel.TransportTrackingV2;
using SupplyChainApplication.Shared.DbModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SupplyChainApplication.Client.Pages.TransportTrackingV2
{
    public partial class ScanKedatanganDC : ComponentBase
    {
        [Inject] public ITransportTrackingV2Service TransportTrackingV2 { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public IJSRuntime JSRuntime { get; set; }
        [Inject] public ISyncSessionStorageService SessionStorage { get; set; }
        [Inject] public ILoginServices loginService { get; set; }

        private string errorMessage;
        private string activeTab = "list-kedatangan";

        private string _nopolisi = string.Empty;
        private string _driverName = string.Empty;
        private string _expedisi = string.Empty;
        private string _jenisMobil = string.Empty;
        private string _nopolInbound = string.Empty;

        protected int _inOutFlag = 1; // 1=OUTBOUND, 2=INBOUND
        private bool _adaMuatan;
        private bool _keluarInbound;
        private string token;
        public string? alertMessage = "";
        public List<AGetTypeTruckModel> GetTypeTruck { get; set; } = new();
        public string SelectedExpedition { get; set; } = string.Empty;
        List<LoadingManifestEntry> loadingManifestEntries = new List<LoadingManifestEntry>();
        public List<NoPolisiCekList> GetCekNoPolisi { get; set; } = new();
        private bool showFoundPrompt = false;
        private string message = "";
        private bool showMessageModal = false;
        private readonly List<ReturnMessageAntrian> _antrianData = new();
        public IReadOnlyList<ReturnMessageAntrian> AntrianData => _antrianData;
        private ReturnMessageAntrian? _pendingInsertForUpdate;
        private bool isDataSesuai = false;
        bool allSesuai = true;
        public bool AdaMuatan
        {
            get => _adaMuatan;
            set
            {
                if (_adaMuatan == value) return;
                _adaMuatan = value;
                _inOutFlag = _adaMuatan ? 2 : 1;
                StateHasChanged();
            }
        }

        public bool KeluarInbound
        {
            get => _keluarInbound;
            set
            {
                if (_keluarInbound == value) return;
                _keluarInbound = value;
                StateHasChanged();
            }
        }

        public class LoadingManifestEntry
        {
            public string NolM { get; set; } = string.Empty;

        }


        private void AddNewLoadingManifestEntry()
        {
            loadingManifestEntries.Add(new LoadingManifestEntry());

            StateHasChanged();
        }

        private void RemoveLoadingManifestEntry(int index)
        {
            if (index >= 0 && index < loadingManifestEntries.Count)
            {
                loadingManifestEntries.RemoveAt(index);

                StateHasChanged();
            }
        }

        public string InOutText => _inOutFlag == 1 ? "OUTBOUND" : "INBOUND";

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
                    showFoundPrompt = false;
                    GetCekNoPolisi.Clear();
                }

                _ = InvokeAsync(StateHasChanged);
            }
        }

        public string DriverName
        {
            get => _driverName;
            set
            {
                var upper = (value ?? string.Empty).ToUpperInvariant();
                if (_driverName == upper) return;
                _driverName = upper;
                _ = InvokeAsync(StateHasChanged);
            }
        }

        public string Expedisi
        {
            get => _expedisi;
            set
            {
                var upper = (value ?? string.Empty).ToUpperInvariant();
                if (_expedisi == upper) return;
                _expedisi = upper;
                _ = InvokeAsync(StateHasChanged);
            }
        }

        public string JenisMobil
        {
            get => _jenisMobil;
            set
            {
                var v = value ?? string.Empty;
                if (_jenisMobil == v) return;
                _jenisMobil = v;
                _ = InvokeAsync(StateHasChanged);
            }
        }

        public string NopolInbound
        {
            get => _nopolInbound;
            set
            {
                var incoming = value ?? string.Empty;
                var cleaned = new string(incoming.Where(c => !char.IsWhiteSpace(c)).ToArray());

                if (string.Equals(_nopolInbound, cleaned, StringComparison.Ordinal))
                    return;

                _nopolInbound = cleaned;
                _ = InvokeAsync(StateHasChanged);
            }
        }

        private void SwitchTab(string tabName)
        {

            if (!string.Equals(activeTab, tabName, StringComparison.OrdinalIgnoreCase))
            {
                if (activeTab == "list-kedatangan")
                {

                    ResetArrivalForm();
                }
                else if (activeTab == "scan-keberangkatan")
                {

                    ResetKeberangkatanForm();
                }
            }

            activeTab = tabName;
            StateHasChanged();
        }


        protected override async Task OnInitializedAsync()
        {
            _inOutFlag = 1;
            _adaMuatan = false;
            _keluarInbound = false;

            if (loadingManifestEntries.Count == 0)
                loadingManifestEntries.Add(new LoadingManifestEntry());

            token = SessionStorage.GetItem<string>("token");
            await GetTypeTruckParameter();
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
                    // Ambil record pertama
                    var first = result.Data.First();

                    // Normalisasi IdStatus (hilangkan spasi)
                    var idStatusRaw = first.IdStatus ?? string.Empty;
                    var idStatus = idStatusRaw.Trim();

                    // Hanya treat "7" sebagai sudah diproses oleh toko
                    if (!string.Equals(idStatus, "7", StringComparison.Ordinal))
                    {
                        // Jika bukan 7 -> TAMPILKAN MESSAGE MODAL & JANGAN TAMPILKAN DATA
                        message = "Data Belum Di Proses Oleh Toko, Mohon Hubungi toko untuk menyelesaikan Proses Terlebih dahulu.";
                        showMessageModal = true;

                        // Jangan tampilkan data hasil pencarian
                        GetCekNoPolisi.Clear();
                        showFoundPrompt = false;
                    }
                    else
                    {
                        // Sudah diproses (IdStatus == "7") -> tampilkan hasil seperti sebelumnya
                        GetCekNoPolisi = result.Data;
                        errorMessage = string.Empty;
                        showFoundPrompt = true;  // tampilkan popup konfirmasi
                        message = string.Empty;
                        showMessageModal = false;
                    }
                }
                else
                {
                    // Tidak ada data
                    GetCekNoPolisi.Clear();
                    errorMessage = string.Empty;
                    showFoundPrompt = false;
                }
            }
            catch (Exception ex)
            {
                message = "An error occurred: " + ex.Message;
                showMessageModal = true;
                showFoundPrompt = false;
            }
            finally
            {
                await InvokeAsync(StateHasChanged);
            }
        }



        // === Klik "IYA": isi field dari hasil pencarian ===
        private void UseFoundData()
        {
            var first = GetCekNoPolisi?.FirstOrDefault();
            if (first is null)
            {
                showFoundPrompt = false;
                StateHasChanged();
                return;
            }

            // NoPolisi setter bisa memicu LoadData lagi — tidak masalah.
            NoPolisi = first.Nopol ?? string.Empty;
            DriverName = (first.DriverName ?? string.Empty).ToUpperInvariant();
            Expedisi = (first.Expedisi ?? string.Empty).ToUpperInvariant();

            // Cocokkan Type ke dropdown "Tipe Mobil"
            if (!string.IsNullOrWhiteSpace(first.Type))
            {
                var match = GetTypeTruck?.FirstOrDefault(t =>
                    string.Equals(t.TypeName, first.Type, StringComparison.OrdinalIgnoreCase));
                SelectedExpedition = match?.TypeName ?? string.Empty;
            }
            else
            {
                SelectedExpedition = string.Empty;
            }

            showFoundPrompt = false; // tutup popup
            StateHasChanged();
        }

        // === Klik "TIDAK": tutup popup tanpa mengubah field ===
        private void DismissFoundPrompt()
        {
            showFoundPrompt = false;
            StateHasChanged();
        }

        private async Task GetTypeTruckParameter()
        {
            var getTypeTruck = new GetParameterFromSite
            {
                FromSite = Convert.ToInt32(loginService.activeUser.location)
            };

            var request = new QueryModel<GetParameterFromSite> { Data = getTypeTruck };

            var result = await TransportTrackingV2.GetTypeKendaraan(request, token);

            if (result.isSuccess && result.Data != null)
            {
                GetTypeTruck = result.Data;
            }
            else
            {
                errorMessage = "Failed to load expeditions.";
            }
        }

        private string ResolveLocationName()
        {
            var matched = loginService?.locationsList?.FirstOrDefault(
                loc => loc.locationId == loginService.activeUser.location);
            return matched?.locationName ?? loginService?.activeUser?.location ?? string.Empty;
        }

        private async Task SaveSentListArrivalDC()
        {
            try
            {
                var payload = new ASentDataMasukDCParameter
                {
                    OutbondId = Guid.NewGuid().ToString(),
                    SiteId = loginService.activeUser.location,
                    SiteName = ResolveLocationName(),
                    Type = SelectedExpedition ?? string.Empty,
                    Jenis = JenisMobil ?? string.Empty,
                    Nopol = NoPolisi ?? string.Empty,
                    DriverName = DriverName ?? string.Empty,
                    Expedisi = Expedisi ?? string.Empty,
                    Muatan = AdaMuatan ? "1" : "0"

                };

                var req = new QueryModel<ASentDataMasukDCParameter>
                {
                    Data = payload,
                    userEmail = loginService.activeUser.userName?.ToString(),
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                var result = await TransportTrackingV2.SaveSentListArrivalDC(token, req);

                if (result.isSuccess)
                {
                    message = "Data berhasil dikirimkan.";
                    showMessageModal = true;

                    // Boleh reset form di sini karena message tidak lagi dibersihkan
                    ResetForm();
                }

                else
                {
                    message = "Error occurred: " + (result.ErrorMessage ?? "Unknown error");
                }
            }
            catch (Exception ex)
            {
                message = "Unexpected error: " + ex.Message;
            }

            await InvokeAsync(StateHasChanged);
        }

        private void ResetForm()
        {
            // kosongkan field teks
            NoPolisi = string.Empty;
            DriverName = string.Empty;
            Expedisi = string.Empty;

            // kosongkan dropdown
            SelectedExpedition = string.Empty;
            JenisMobil = string.Empty;

            // kosongkan hasil pencarian & popup
            GetCekNoPolisi.Clear();
            showFoundPrompt = false;

            // reset checkbox & status
            AdaMuatan = false;

            // bersihkan error lokal
            // message = string.Empty;   // <-- HAPUS baris ini
            errorMessage = string.Empty;

            // ===== PERBAIKAN: RESET LOADING MANIFEST ENTRIES =====
            // Reset ke 1 entry kosong
            loadingManifestEntries.Clear();
            loadingManifestEntries.Add(new LoadingManifestEntry());
            // ===== AKHIR PERBAIKAN =====

            StateHasChanged();
        }

        private async Task GetDataNopolLM()
        {
            try
            {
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

                var result = await TransportTrackingV2.GetDataKeluarDC(token, request);
                var msg = result?.Data?.message?.ToString() ?? string.Empty;

                if (msg.Trim().Equals("DataDitemukan", StringComparison.OrdinalIgnoreCase)
                        && result?.Data != null)
                {
                    _antrianData.Clear();
                    _antrianData.Add(new ReturnMessageAntrian
                    {
                        OutbondId = result.Data.OutbondId,
                        Type = result.Data.Type,
                        Nopol = result.Data.Nopol,
                        DriverName = result.Data.DriverName,
                        Expedisi = result.Data.Expedisi,
                        IdStatus = result.Data.IdStatus,
                        ToSiteName = result.Data.ToSiteName
                    });

                    isDataSesuai = true; // <--- aktifkan tombol submit
                    message = "Data Sesuai";
                    showMessageModal = true;
                }
                else
                {
                    isDataSesuai = false;
                    message = "Data tidak ditemukan atau tidak sesuai.";
                }
            }
            catch (Exception ex)
            {
                message = "Unexpected error: " + ex.Message;
            }
            finally
            {
                await InvokeAsync(StateHasChanged); // pastikan UI update
            }
        }
        private async Task SaveInsertKeluarDC()
        {
            try
            {
                var primaryOutboundId = _pendingInsertForUpdate?.OutbondId
                                        ?? _antrianData.FirstOrDefault()?.OutbondId;

                if (string.IsNullOrWhiteSpace(primaryOutboundId))
                {
                    message = "OutboundId tidak tersedia.";
                    showMessageModal = true;
                    await InvokeAsync(StateHasChanged);
                    return;
                }

                var transportTrackingLoadingManifestList = loadingManifestEntries
                   .Where(x => !string.IsNullOrWhiteSpace(x.NolM))
                   .Select(container => new SentLoadingManifestV2
                   {
                       LoadingManifestV2 = container.NolM.Trim()
                   }).ToList();


                var sentUpdateAntrian = new SaveUpdateAntrianDCParam
                {
                    OutbondId = primaryOutboundId.Trim(),
                    Comment = "",
                    TransportTrackingLoadingManifestV2 = transportTrackingLoadingManifestList,
                    locationID = loginService.activeUser.location
                };

                var reqsentUpdateAntrian = new QueryModel<SaveUpdateAntrianDCParam>
                {
                    Data = sentUpdateAntrian,
                    userEmail = loginService?.activeUser?.userName?.ToString(),
                    locationid = Convert.ToInt32(loginService?.activeUser?.location ?? "0")
                };

                var resultData = await TransportTrackingV2.SentInsertKeluarDC(reqsentUpdateAntrian, token);
                var msg = resultData?.Data?.message?.ToString() ?? string.Empty;

                if (msg.Trim().Equals("BERHASIL", StringComparison.OrdinalIgnoreCase))
                {
                    message = "Data Berhasil Disimpan";
                    showMessageModal = true;

                    // ✅ Reset khusus TAB Keberangkatan (LM + Ringkasan)
                    ResetKeberangkatanForm();
                }
                else if (msg.Trim().Equals("GAGALINSERT", StringComparison.OrdinalIgnoreCase))
                {
                    message = "Jumlah LM tidak sesuai dengan yang di masukan";
                    showMessageModal = true;
                    ResetGagalInsert();


                }
                else
                {
                    message = "Data Gagal Disimpan";
                    showMessageModal = true;
                }
            }
            catch (Exception ex)
            {
                message = "Unexpected error: " + ex.Message;
                showMessageModal = true;
            }
            finally
            {
                await InvokeAsync(StateHasChanged);
            }
        }


        private void ResetArrivalForm()
        {
            // kosongkan field teks
            NoPolisi = string.Empty;
            DriverName = string.Empty;
            Expedisi = string.Empty;

            // kosongkan dropdown
            SelectedExpedition = string.Empty;
            JenisMobil = string.Empty;

            // kosongkan hasil pencarian & popup
            GetCekNoPolisi.Clear();
            showFoundPrompt = false;

            // reset checkbox & status
            AdaMuatan = false;          // ini juga otomatis set _inOutFlag = 1

            // bersihkan error lokal
            errorMessage = string.Empty;

            // Arrival tidak menyentuh LM
            _ = InvokeAsync(StateHasChanged);
        }
        private void ResetKeberangkatanForm()
        {
            // Reset LM -> 1 entry kosong
            loadingManifestEntries.Clear();
            loadingManifestEntries.Add(new LoadingManifestEntry());

            isDataSesuai = false;
            _antrianData.Clear();
            _pendingInsertForUpdate = null;
            _keluarInbound = false;
            _nopolInbound = string.Empty;


            _ = InvokeAsync(StateHasChanged);
        }


        private void ResetGagalInsert()
        {
            // Reset LM -> 1 entry kosong


            isDataSesuai = false;
            _antrianData.Clear();
            _pendingInsertForUpdate = null;


            _ = InvokeAsync(StateHasChanged);
        }
        private async Task CekDataNopolInbound()
        {
            try
            {
                var sentProsesBongkarInbound = new SentDataProsesBongkarInbound
                {
                    Nopol = NopolInbound
                };

                var request = new QueryModel<SentDataProsesBongkarInbound>
                {
                    Data = sentProsesBongkarInbound,
                    userEmail = loginService?.activeUser?.userName?.ToString(),
                    locationid = Convert.ToInt32(loginService?.activeUser?.location ?? "0")
                };

                var result = await TransportTrackingV2.GetNopolInbound(request, token);

                if (result == null)
                {
                    isDataSesuai = false;
                    message = "Response service kosong.";
                    showMessageModal = true;
                    await InvokeAsync(StateHasChanged);
                    return;
                }

                if (!result.isSuccess)
                {
                    isDataSesuai = false;
                    message = $"Service error: {result.ErrorMessage}";
                    showMessageModal = true;
                    await InvokeAsync(StateHasChanged);
                    return;
                }

                // result.Data bisa berupa: List<ReturnMessageAntrian> atau ReturnMessageAntrian (single)
                ReturnMessageAntrian? row = null;

                if (result.Data == null)
                {
                    isDataSesuai = false;
                    message = "Data tidak ditemukan (null).";
                    showMessageModal = true;
                    await InvokeAsync(StateHasChanged);
                    return;
                }

                // 1) jika Data mengimplement IEnumerable<ReturnMessageAntrian>, ambil item pertama
                if (result.Data is System.Collections.IEnumerable enumerable)
                {
                    foreach (var item in enumerable)
                    {
                        if (item is ReturnMessageAntrian r)
                        {
                            row = r;
                            break; // ambil yang pertama
                        }
                    }
                }

                // 2) jika belum dapat, coba cast langsung (single object)
                if (row == null)
                {
                    if (result.Data is ReturnMessageAntrian single)
                    {
                        row = single;
                    }
                }

                if (row == null)
                {
                    isDataSesuai = false;
                    message = "Tipe data dari service tidak dikenali atau kosong.";
                    showMessageModal = true;
                    await InvokeAsync(StateHasChanged);
                    return;
                }

                var msg = (row.message ?? string.Empty).Trim();
                if (msg.Equals("DataDitemukan", StringComparison.OrdinalIgnoreCase))
                {
                    var toSiteId = (row.ToSiteId ?? string.Empty).Trim();
                    var userLocation = (loginService?.activeUser?.location ?? string.Empty).Trim();

                    // Gunakan row (item pertama) untuk cek IdStatus
                    var idStatusRaw = row.IdStatus ?? string.Empty;
                    var idStatus = idStatusRaw.Trim();

                    // >>> PERUBAHAN DI SINI <<<
                    // Jika IdStatus = "8" -> tampilkan popup & jangan keluarkan data
                    if (string.Equals(idStatus, "8", StringComparison.Ordinal))
                    {
                        isDataSesuai = false;
                        message = "Mobil Belum di lakukan proses bongkar.";
                        showMessageModal = true;
                        await InvokeAsync(StateHasChanged);
                        return;
                    }
                    // >>> AKHIR PERUBAHAN <<<

                    // Hanya treat "7" sebagai sudah diproses oleh toko
                    if (!string.Equals(idStatus, "9", StringComparison.Ordinal))
                    {
                        // Jika bukan 7 -> TAMPILKAN MESSAGE MODAL & JANGAN TAMPILKAN DATA
                        isDataSesuai = false;
                        message = "Data Sudah Di Proses";
                        showMessageModal = true;
                        await InvokeAsync(StateHasChanged);
                        return;
                    }
                    else
                    {
                        // status 7 -> lanjutkan normal (boleh tampil)
                        // kosongkan message modal jika diinginkan
                        message = string.Empty;
                        showMessageModal = false;
                    }

                    if (!string.IsNullOrEmpty(toSiteId) &&
                        string.Equals(toSiteId, userLocation, StringComparison.OrdinalIgnoreCase))
                    {
                        _antrianData.Clear();
                        _antrianData.Add(new ReturnMessageAntrian
                        {
                            OutbondId = row.OutbondId,
                            Type = row.Type,
                            Nopol = row.Nopol,
                            DriverName = row.DriverName,
                            Expedisi = row.Expedisi,
                            IdStatus = row.IdStatus,
                            ToSiteName = row.ToSiteName,
                            ToSiteId = row.ToSiteId,
                            message = row.message
                        });

                        isDataSesuai = true;
                        message = "Data Sesuai";
                        showMessageModal = true;
                        await InvokeAsync(StateHasChanged);
                    }
                    else
                    {
                        isDataSesuai = false;
                        message = $"Location tidak sesuai. (ToSiteId: '{toSiteId}', UserLocation: '{userLocation}').";
                        showMessageModal = true;
                        await InvokeAsync(StateHasChanged);
                    }
                }
                else
                {
                    isDataSesuai = false;
                    message = "Data tidak ditemukan atau tidak sesuai.";
                    showMessageModal = true;
                    await InvokeAsync(StateHasChanged);
                }
            }
            catch (Exception ex)
            {
                isDataSesuai = false;
                message = "Unexpected error: " + ex.Message;
                showMessageModal = true;
                await InvokeAsync(StateHasChanged);
            }
        }
        private async Task SaveInsertKeluarDCInbound()
        {
            try
            {
                var primaryOutboundId = _pendingInsertForUpdate?.OutbondId
                                        ?? _antrianData.FirstOrDefault()?.OutbondId;

                if (string.IsNullOrWhiteSpace(primaryOutboundId))
                {
                    message = "InboundId tidak tersedia.";
                    showMessageModal = true;
                    await InvokeAsync(StateHasChanged);
                    return;
                }

                var sentKeluarDCInbound = new SaveInsertKeluarDCInboundParam
                {
                    InboundId = primaryOutboundId.Trim(),
                    
          
                    locationID = loginService.activeUser.location
                };

                var reqsentKeluarDCInbound = new QueryModel<SaveInsertKeluarDCInboundParam>
                {
                    Data = sentKeluarDCInbound,
                    userEmail = loginService?.activeUser?.userName?.ToString(),
                    locationid = Convert.ToInt32(loginService?.activeUser?.location ?? "0")
                };

                var resultData = await TransportTrackingV2.SentInsertKeluarDCInbound(reqsentKeluarDCInbound, token);
                var msg = resultData?.Data?.message?.ToString() ?? string.Empty;
                if (msg.Trim().Equals("BERHASIL", StringComparison.OrdinalIgnoreCase))
                {
                    message = "Data Berhasil Disimpan";
                    showMessageModal = true;

                    // ✅ Reset khusus TAB Keberangkatan (LM + Ringkasan)
                    ResetKeberangkatanForm();
                }
                else
                {
                    message = "Data Gagal Disimpan";
                    showMessageModal = true;
                }
            }
            catch (Exception ex)
            {
                message = "Unexpected error: " + ex.Message;
                showMessageModal = true;
            }
            finally
            {
                await InvokeAsync(StateHasChanged);
            }
        }
    }
}