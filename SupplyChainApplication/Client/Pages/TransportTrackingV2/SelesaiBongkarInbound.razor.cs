using Blazored.SessionStorage;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.TransportTrackingV2;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.TransportTrackingV2;

namespace SupplyChainApplication.Client.Pages.TransportTrackingV2
{
    
        public partial class SelesaiBongkarInbound : ComponentBase
        {
        [Inject] public ITransportTrackingV2Service TransportTrackingV2 { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public IJSRuntime JSRuntime { get; set; }
        [Inject] public ISyncSessionStorageService SessionStorage { get; set; }
        [Inject] public ILoginServices loginService { get; set; }
        private bool showMessageModal = false;
        private string message = "";
        private string token;
        private bool isDataSesuai = false;
        private string _nopol = string.Empty;
        private string _rtg = string.Empty;
        private string _checker = string.Empty;
        private string _operator = string.Empty;
        private string _note = string.Empty;
        private readonly List<ReturnMessageAntrian> _antrianData = new();
        public IReadOnlyList<ReturnMessageAntrian> AntrianData => _antrianData;
        private ReturnMessageAntrian? _pendingInsertForUpdate;
        List<TransportTrackingTypeFileDC> TransportTrackingTypeFileSelesaiBongkar = new List<TransportTrackingTypeFileDC>();
        private Guid inputFileId = Guid.NewGuid();
        protected override async Task OnInitializedAsync()
        {
           
            token = SessionStorage.GetItem<string>("token");
        }
        public string Nopol
        {
            get => _nopol;
            set
            {
                var upper = (value ?? string.Empty).ToUpperInvariant();
                if (_nopol == upper) return;
                _nopol = upper;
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

        private void addLine()
        {
            TransportTrackingTypeFileDC newData = new TransportTrackingTypeFileDC();
            var lastId = TransportTrackingTypeFileSelesaiBongkar.OrderByDescending(x => x.Id).FirstOrDefault();
            if (lastId == null)
            {
                newData.Id = 1;
            }
            else
            {
                newData.Id = lastId.Id + 1;
            }

            TransportTrackingTypeFileSelesaiBongkar.Add(newData);
            StateHasChanged();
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
                    var newData = TransportTrackingTypeFileSelesaiBongkar.Where(x => x.Id == Id).FirstOrDefault();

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


        private void deleteTask(TransportTrackingTypeFileDC data)
        {
            TransportTrackingTypeFileSelesaiBongkar.Remove(data);
            StateHasChanged();
        }
        private async Task CekDataNopolInbound()
        {
            try
            {
                var sentProsesBongkarInbound = new SentDataProsesBongkarInbound
                {
                    Nopol = Nopol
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

                    // Hanya treat "7" sebagai sudah diproses oleh toko
                    if (!string.Equals(idStatus, "8", StringComparison.Ordinal))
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


        private async Task SaveInsertSelesaiBongkar()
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


                // --- Validasi RTG: harus integer dan tidak kosong ---
                if (string.IsNullOrWhiteSpace(RTGSelesaiMuat) || !int.TryParse(RTGSelesaiMuat, out int rtgValue))
                {
                    message = "RTG harus diisi dengan angka (tipe integer).";
                    showMessageModal = true;
                    await InvokeAsync(StateHasChanged);
                    return;
                }

                // --- Validasi file: minimal 1 file, dan minimal 1 file mempunyai content ---
                if (TransportTrackingTypeFileSelesaiBongkar == null || TransportTrackingTypeFileSelesaiBongkar.Count == 0)
                {
                    message = "Harap upload minimal 1 file.";
                    showMessageModal = true;
                    await InvokeAsync(StateHasChanged);
                    return;
                }

                var anyWithContent = TransportTrackingTypeFileSelesaiBongkar.Any(x => x.fileContent != null && x.fileContent.Length > 0);
                if (!anyWithContent)
                {
                    message = "Setidaknya satu file harus selesai diupload (fileContent tidak boleh kosong).";
                    showMessageModal = true;
                    await InvokeAsync(StateHasChanged);
                    return;
                }

                var sentSelesaiBongkar = new SaveSelesaiBongkarParam
                {
                    InboundId = primaryOutboundId.Trim(),

                    locationID = loginService.activeUser.location,
                    // Asumsikan properti RTG pada SaveSelesaiBongkarParam bertipe int sesuai permintaan Anda
                    RTG = rtgValue,
                    Checker = Checker,
                    Operator = Operator,
                    Note = Note
                };

                var acong = new QueryModel<TransportTrackingSaveSelesaiBongkarParam>
                {
                    Data = new TransportTrackingSaveSelesaiBongkarParam
                    {
                        SaveProsesBongkarParameter = sentSelesaiBongkar,

                        TransportTrackingTypeFiles = TransportTrackingTypeFileSelesaiBongkar
                    },
                    locationid = Convert.ToInt32(loginService.activeUser.location),
                    userEmail = loginService.activeUser.userName?.ToString()
                };

                var result = await TransportTrackingV2.SentInsertSelesaiBongkarInbound(acong, token);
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

                // --- Tampilkan hasil response ---
                if (result == null)
                {
                    message = "Response service kosong.";
                    showMessageModal = true;
                    await InvokeAsync(StateHasChanged);
                    return;
                }

                if (result.isSuccess)
                {
                    // Jika service mengembalikan pesan spesifik di result.Data, Anda bisa menyesuaikannya di sini.
                    message = "Sukses mengirim data.";
                    // Anda bisa menambahkan reset form/clear list jika diinginkan (tidak diminta, jadi saya biarkan)
                    isDataSesuai = false;
                    _antrianData.Clear();
                    TransportTrackingTypeFileSelesaiBongkar.Clear();
                }
                else
                {
                    message = $"Service error: {result.ErrorMessage ?? "Tidak ada detail error"}";
                }
                showMessageModal = true;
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
            Nopol = string.Empty;
            Note = string.Empty;
            Checker = string.Empty;
            RTGSelesaiMuat = string.Empty;
            Operator = string.Empty;
           

            isDataSesuai = false;
            _antrianData.Clear();
            _pendingInsertForUpdate = null;

            TransportTrackingTypeFileSelesaiBongkar.Clear();
            _ = InvokeAsync(StateHasChanged);
        }
    }
}
