using Blazored.SessionStorage;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.TransportTrackingV2;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.TransportTrackingV2;
using System.Text.RegularExpressions;

namespace SupplyChainApplication.Client.Pages.TransportTrackingV2
{
    
        public partial class SelesaiBongkar : ComponentBase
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
        List<TransportTrackingTypeFileDC> TransportTrackingTypeFile = new List<TransportTrackingTypeFileDC>();
        private Guid inputFileId = Guid.NewGuid();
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
                    await InvokeAsync(StateHasChanged);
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
                    locationid = Convert.ToInt32(loginService?.activeUser?.location ?? "0"),
                    userEmail = loginService?.activeUser?.userName?.ToString()
                };

                var result = await TransportTrackingV2.GetDataStore(token, acong);

                // Pastikan result.Data tidak null sebelum membaca message / fields lain
                if (result?.Data == null)
                {
                    isDataSesuai = false;
                    message = "Response kosong dari server.";
                    showMessageModal = true;
                    await InvokeAsync(StateHasChanged);
                    return;
                }

                var msg = result.Data.message?.ToString() ?? string.Empty;

                // ambil item pertama jika Data adalah koleksi, atau cast langsung jika single object
                ReturnMessageAntrian? row = null;
                if (result.Data is System.Collections.IEnumerable enumerable)
                {
                    foreach (var item in enumerable)
                    {
                        if (item is ReturnMessageAntrian r)
                        {
                            row = r;
                            break;
                        }
                    }
                }
                if (row == null)
                {
                    if (result.Data is ReturnMessageAntrian single)
                    {
                        row = single;
                    }
                }

                if (row == null)
                {
                    
                    try
                    {
                        // Coba reflectively (safe fallback) — jika tidak cocok, akan ditangkap oleh catch di bawah
                        dynamic d = result.Data;
                        row = new ReturnMessageAntrian
                        {
                            OutbondId = d.OutbondId,
                            Type = d.Type,
                            Nopol = d.Nopol,
                            DriverName = d.DriverName,
                            Expedisi = d.Expedisi,
                            IdStatus = d.IdStatus,
                            ToSiteName = d.ToSiteName,
                            ToSiteId = d.ToSiteId,
                            message = d.message
                        };
                    }
                    catch
                    {
                        isDataSesuai = false;
                        message = "Tipe data dari service tidak dikenali atau kosong.";
                        showMessageModal = true;
                        await InvokeAsync(StateHasChanged);
                        return;
                    }
                }

                if (msg.Trim().Equals("DataDitemukan", StringComparison.OrdinalIgnoreCase))
                {
                    var toSiteId = (row.ToSiteId ?? string.Empty).Trim();
                    var userLocation = (loginService?.activeUser?.location ?? string.Empty).ToString().Trim();

                    // Ambil IdStatus dari row (item pertama)
                    var idStatusRaw = row.IdStatus ?? string.Empty;
                    var idStatus = idStatusRaw.Trim();

                    // Hanya treat "7" sebagai sudah diproses oleh toko
                    if (!string.Equals(idStatus, "6", StringComparison.Ordinal))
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
                        // Sudah diproses (IdStatus == "7") -> lanjut
                        message = string.Empty;
                        showMessageModal = false;
                    }

                    if (!string.IsNullOrEmpty(toSiteId) &&
                        string.Equals(toSiteId, userLocation, StringComparison.OrdinalIgnoreCase))
                    {
                        // lokasi sama -> tampilkan data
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

                        isDataSesuai = true; // aktifkan tombol submit
                        message = "Data Sesuai";
                        showMessageModal = true;
                        await InvokeAsync(StateHasChanged);
                    }
                    else
                    {
                        // lokasi tidak sama atau ToSiteId kosong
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
                message = "Unexpected error: " + ex.Message;
                showMessageModal = true;
                await InvokeAsync(StateHasChanged);
            }
        }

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
        private List<string> PhotoTitles = new List<string>
        {
            "Photo Nomor Polisi",
            "Photo Tampak Samping Kiri",
            "Photo Tampak Samping Kanan",
            "Photo Tampak Belakang"
        };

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
        private void deleteTask(TransportTrackingTypeFileDC data)
        {
            TransportTrackingTypeFile.Remove(data);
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
                var acong = new QueryModel<TransportTrackingSaveSelesaiBongkarTokoParam>
                {
                    Data = new TransportTrackingSaveSelesaiBongkarTokoParam
                    {
                        SaveMasukTokoParameter = sentMasukStore,
                        TransportTrackingLoadingManifestV2 = transportTrackingLoadingManifestList,
                        TransportTrackingTypeFiles = TransportTrackingTypeFile
                    },
                    locationid = Convert.ToInt32(loginService.activeUser.location),
                    userEmail = loginService.activeUser.userName?.ToString()
                };

                var result = await TransportTrackingV2.SentInsertSelesaiBongkarToko(acong, token);

                var msg = result?.Data?.message?.ToString() ?? string.Empty;

                if (msg.Trim().Equals("BERHASIL", StringComparison.OrdinalIgnoreCase))
                {
                    message = "Data Berhasil Disimpan";
                    showMessageModal = true;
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

            TransportTrackingTypeFile.Clear();
            _ = InvokeAsync(StateHasChanged);
        }
    }
}
