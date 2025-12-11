using Blazored.SessionStorage;
using ClosedXML.Excel;
using Irony.Parsing;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.TransportTrackingV2;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.TransportTrackingV2;
using System.Text.RegularExpressions; // <-- ditambahkan
using System; // untuk StringComparison

namespace SupplyChainApplication.Client.Pages.TransportTrackingV2
{
    public partial class SampaiToko : ComponentBase
    {
        [Inject] public ITransportTrackingV2Service TransportTrackingV2 { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public IJSRuntime JSRuntime { get; set; }
        [Inject] public ISyncSessionStorageService SessionStorage { get; set; }
        [Inject] public ILoginServices loginService { get; set; }
        List<LoadingManifestEntry> loadingManifestEntries = new List<LoadingManifestEntry>();
        private bool showMessageModal = false;
        private string message = "";
        private string token;
        private bool isDataSesuai = false;
        private readonly List<ReturnMessageAntrian> _antrianData = new();
        public IReadOnlyList<ReturnMessageAntrian> AntrianData => _antrianData;
        private ReturnMessageAntrian? _pendingInsertForUpdate;
        public class LoadingManifestEntry
        {
            public string NolM { get; set; } = string.Empty;
        }

        protected override async Task OnInitializedAsync()
        {
            if (loadingManifestEntries.Count == 0)
                loadingManifestEntries.Add(new LoadingManifestEntry());

            token = SessionStorage.GetItem<string>("token");
        }

        private void RemoveLoadingManifestEntry(int index)
        {
            if (index >= 0 && index < loadingManifestEntries.Count)
            {
                loadingManifestEntries.RemoveAt(index);
                StateHasChanged();
            }
        }

        private void AddNewLoadingManifestEntry()
        {
            loadingManifestEntries.Add(new LoadingManifestEntry());
            StateHasChanged();
        }

        private async Task CekDataLMToko()
        {
            try
            {
                // Buat list LM yang valid (non-empty)
                var transportTrackingLoadingManifestList = loadingManifestEntries
                    .Where(x => !string.IsNullOrWhiteSpace(x.NolM))
                    .Select(container => new SentLoadingManifestV2
                    {
                        LoadingManifestV2 = container.NolM.Trim()
                    }).ToList();

                if (transportTrackingLoadingManifestList == null || transportTrackingLoadingManifestList.Count == 0)
                {
                    message = "Masukkan minimal 1 No Loading Manifest terlebih dahulu.";
                    showMessageModal = true;
                    return;
                }

                var firstLmRaw = loadingManifestEntries
                    .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.NolM))?
                    .NolM?.Trim() ?? string.Empty;

                var digitMatch = Regex.Match(firstLmRaw, @"\d+");
                string extractedDigits = digitMatch.Success ? digitMatch.Value : string.Empty;

                string sitePengirimValue = string.Empty;
                if (!string.IsNullOrEmpty(extractedDigits))
                {
                    sitePengirimValue = extractedDigits.Length >= 5 ? extractedDigits.Substring(0, 5) : extractedDigits;
                }
                else
                {
                    message = "Format No Loading Manifest tidak mengandung digit yang valid.";
                    showMessageModal = true;
                    return;
                }

                var sentSelesaiMuat = new SentDataToko
                {
                    SitePengirim = sitePengirimValue
                };

                var acong = new QueryModel<TransportTrackingSentDataTokoParam>
                {
                    Data = new TransportTrackingSentDataTokoParam
                    {
                        SendDataTokoParameter = sentSelesaiMuat,
                        TransportTrackingLoadingManifestV2 = transportTrackingLoadingManifestList
                    },
                    locationid = Convert.ToInt32(loginService.activeUser.location),
                    userEmail = loginService.activeUser.userName?.ToString()
                };

                var result = await TransportTrackingV2.GetDataStore(token, acong);

                // Pastikan result.Data tidak null sebelum membaca message / fields lain
                if (result?.Data == null)
                {
                    isDataSesuai = false;
                    message = "Response kosong dari server.";
                    showMessageModal = true;
                    return;
                }

                var msg = result.Data.message?.ToString() ?? string.Empty;

                if (msg.Trim().Equals("DataDitemukan", StringComparison.OrdinalIgnoreCase))
                {
                    // Ambil ToSiteId dari result dan lokasi user, bandingkan
                    var toSiteId = (result.Data.ToSiteId ?? string.Empty).Trim();
                    var userLocation = (loginService.activeUser.location ?? string.Empty).ToString().Trim();

                    if (!string.IsNullOrEmpty(toSiteId) &&
                        string.Equals(toSiteId, userLocation, StringComparison.OrdinalIgnoreCase))
                    {
                        // lokasi sama -> tampilkan data
                        _antrianData.Clear();
                        _antrianData.Add(new ReturnMessageAntrian
                        {
                            OutbondId = result.Data.OutbondId,
                            Type = result.Data.Type,
                            Nopol = result.Data.Nopol,
                            DriverName = result.Data.DriverName,
                            Expedisi = result.Data.Expedisi,
                            IdStatus = result.Data.IdStatus,
                            ToSiteName = result.Data.ToSiteName,
                            ToSiteId = result.Data.ToSiteId
                        });

                        isDataSesuai = true; // aktifkan tombol submit
                        message = "Data Sesuai";
                        showMessageModal = true;
                    }
                    else
                    {
                        // lokasi tidak sama atau ToSiteId kosong
                        isDataSesuai = false;
                        message = $"Location tidak sesuai. (ToSiteId: '{toSiteId}', UserLocation: '{userLocation}').";
                        showMessageModal = true;
                    }
                }
                else
                {
                    isDataSesuai = false;
                    message = "Data tidak ditemukan atau tidak sesuai.";
                    showMessageModal = true;
                }
            }
            catch (Exception ex)
            {
                message = "Unexpected error: " + ex.Message;
                showMessageModal = true;
            }
        }


        private async Task SaveInsertMasukStore()
        {
            try
            {

                var transportTrackingLoadingManifestList = loadingManifestEntries
                   .Where(x => !string.IsNullOrWhiteSpace(x.NolM))
                   .Select(container => new SentLoadingManifestV2
                   {
                       LoadingManifestV2 = container.NolM.Trim()
                   }).ToList();

                var primaryOutboundId = _pendingInsertForUpdate?.OutbondId
                                        ?? _antrianData.FirstOrDefault()?.OutbondId;

                if (string.IsNullOrWhiteSpace(primaryOutboundId))
                {
                    message = "OutboundId tidak tersedia.";
                    showMessageModal = true;
                    await InvokeAsync(StateHasChanged);
                    return;
                }




                var firstLmRaw = loadingManifestEntries
                   .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.NolM))?
                   .NolM?.Trim() ?? string.Empty;

                var digitMatch = Regex.Match(firstLmRaw, @"\d+");
                string extractedDigits = digitMatch.Success ? digitMatch.Value : string.Empty;

                string sitePengirimValue = string.Empty;
                if (!string.IsNullOrEmpty(extractedDigits))
                {
                    sitePengirimValue = extractedDigits.Length >= 5 ? extractedDigits.Substring(0, 5) : extractedDigits;
                }
                else
                {
                    message = "Format No Loading Manifest tidak mengandung digit yang valid.";
                    showMessageModal = true;
                    return;
                }

                var sentMasukStore = new SaveMasukTokoParam
                {
                    OutbondId = primaryOutboundId.Trim(),

                    locationID = sitePengirimValue
                };
                var acong = new QueryModel<TransportTrackingSaveMasukTokoParam>
                {
                    Data = new TransportTrackingSaveMasukTokoParam
                    {
                        SaveMasukTokoParameter = sentMasukStore,
                        TransportTrackingLoadingManifestV2 = transportTrackingLoadingManifestList
                    },
                    locationid = Convert.ToInt32(loginService.activeUser.location),
                    userEmail = loginService.activeUser.userName?.ToString()
                };

                var result = await TransportTrackingV2.SentInsertMasukToko(acong, token);
               
                var msg = result?.Data?.message?.ToString() ?? string.Empty;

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


        private void ResetKeberangkatanForm()
        {
            // Reset LM -> 1 entry kosong
            loadingManifestEntries.Clear();
            loadingManifestEntries.Add(new LoadingManifestEntry());

            isDataSesuai = false;
            _antrianData.Clear();
            _pendingInsertForUpdate = null;


            _ = InvokeAsync(StateHasChanged);
        }

    }
}
