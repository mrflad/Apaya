using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.TransportTrackingServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.TransportTracking;

namespace SupplyChainApplication.Client.Pages.TransportTrackingPage
{
    public partial class ScanLPToko : ComponentBase
    {
        [Inject]
        public ITransportTrackingService TransportTrackingService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        private string _nopolisi;
        private string _nolm;

        private string message = "";
        private string errorMessage;

        private string errorMessageError;
        public string token;
        private bool isLoading = true;

        public string? alertMessage = "";


        private string fromsite { get; set; }
        private string tositeName { get; set; } // Add this to hold the location name

        private string StatusNamenya { get; set; }
        private string StatusNamenya2 { get; set; }
        private string IdHeaderLPDC { get; set; }

        private string NoLMNya { get; set; }

        private string IdStatus { get; set; }
        private List<NoPolisiDataMasukToko> getLocationData = new List<NoPolisiDataMasukToko>();
        private bool isValid;

        private bool isValidnya;
        private bool isValidSelesaiBongkar;
        private bool isVisible = false;
        private bool tatusname;
        private string eMessage = "";

        List<TransportTrackingTypeFile> TransportTrackingTypeFile = new List<TransportTrackingTypeFile>();
        private Guid inputFileId = Guid.NewGuid();


        List<string> DataItemErr = new List<string>();

        List<CekLMModelnya> LM = new List<CekLMModelnya>();
        List<LoadingManifestEntry> loadingManifestEntries = new List<LoadingManifestEntry>();

        public class LoadingManifestEntry
        {
            public string NolM { get; set; } = string.Empty;
        }


        public string NoPolisi
        {
            get => _nopolisi;
            set => _nopolisi = value;
        }

        public string NolM
        {
            get => _nolm;
            set => _nolm = value;
        }

        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            loadingManifestEntries.Add(new LoadingManifestEntry());
            isLoading = false;
        }

        

        private void AddNewLoadingManifestEntry()
        {
            // Tambahkan entry baru ke list
            loadingManifestEntries.Add(new LoadingManifestEntry());
            StateHasChanged(); // Perbarui UI
        }

        private void RemoveLoadingManifestEntry(int index)
        {
            if (index >= 0 && index < loadingManifestEntries.Count)
            {
                loadingManifestEntries.RemoveAt(index);
                StateHasChanged(); // Perbarui UI
            }
        }


        private async Task CekLM()
        {
            try
            {

                var transportTrackingInitialList = loadingManifestEntries
             .Select(container => new SentLoadingManifest
             {
                 LoadingManifest = container.NolM
             }).ToList();

                var SentCekLMAwal = new CekLMDuluAh
                {
                    DepartureSite = loginService.activeUser.location

                };

                var acongCekLMAwal = new QueryModel<TransportTrackingDetailDataOutboundLM>
                {
                    Data = new TransportTrackingDetailDataOutboundLM
                    {
                        CekLMDuluAh = SentCekLMAwal,

                        TransportTrackingLoadingManifest = transportTrackingInitialList
                    },
                    locationid = Convert.ToInt32(loginService.activeUser.location),
                    userEmail = loginService.activeUser.userName.ToString()
                };

                var resultCekLMAwal = await TransportTrackingService.CekNopolMasukToko(token, acongCekLMAwal);
                if (resultCekLMAwal.Data != null)
                {
                    var groupedData = resultCekLMAwal.Data
                            .GroupBy(x => new { x.Plat_Nomor })
                            .Select(g => new NoPolisiDataMasukToko
                            {
                                IdReferent = g.First().IdReferent,
                                IdHeaderLPDC = g.First().IdHeaderLPDC,
                                Id_Status = g.First().Id_Status,
                                TransporterName = g.First().TransporterName,
                                Plat_Nomor = g.First().Plat_Nomor,
                                Jenis_Kendaraan = g.First().Jenis_Kendaraan,
                                Brand = g.First().Brand,
                                Nomor_LD = g.First().Nomor_LD,
                                FromSiteDC = g.First().FromSiteDC,
                                NamaStatus = g.First().NamaStatus
                            }).FirstOrDefault();
                    if (groupedData != null)
                    {
                        getLocationData.Clear();
                        getLocationData.Add(groupedData);

                        var locationDetail = loginService.locationsList.FirstOrDefault(l => l.locationId == fromsite);
                        if (locationDetail != null)
                        {
                            tositeName = locationDetail.locationName;
                        }

                        isValid = IsValidStatus();
                        isValidnya = IsValidStatusProsesBongkar();
                        isValidSelesaiBongkar = IsValidStatusSelesaiBongkar();
                        tatusname = true;

                    }

                    alertMessage = string.Empty;
                    //isValid = IsAnyItemValid();
                }

            }
        
            catch (Exception ex)
            {
                alertMessage = $"An error occurred: {ex.Message}";
            }
        }
                //private async Task LoadData()
                //{
                //    try
                //    {
                //        var CekNopol = new NoPolisiDataModel
                //        {
                //            NoPolisi = NoPolisi,
                //            Brand = "",
                //            Type = "",
                //            FromSite = loginService.activeUser.location
                //        };

                //        QueryModel<NoPolisiDataModel> acongceknopol = new QueryModel<NoPolisiDataModel>
                //        {
                //            Data = CekNopol,
                //            userEmail = loginService.activeUser.userName.ToString(),
                //            locationid = Convert.ToInt32(loginService.activeUser.location)
                //        };

                //        var resultceknopol = await TransportTrackingService.CekNopolMasukToko(acongceknopol, token);
                //        if (resultceknopol.isSuccess && resultceknopol.Data != null)
                //        {
                //            var groupedData = resultceknopol.Data
                //           .Select(g => new NoPolisiDataMasukToko
                //           {
                //               IdReferent = g.IdReferent,
                //               IdHeaderLPDC = g.IdHeaderLPDC,
                //               Id_Status = g.Id_Status,
                //               TransporterName = g.TransporterName,
                //               Plat_Nomor = g.Plat_Nomor,
                //               Jenis_Kendaraan = g.Jenis_Kendaraan,
                //               Brand = g.Brand,
                //               Nomor_LD = g.Nomor_LD,
                //               FromSiteDC = g.FromSiteDC,
                //               NamaStatus = g.NamaStatus
                //           }).FirstOrDefault();

                //            if (groupedData != null)
                //            {
                //                isLoading = false;
                //                fromsite = groupedData.FromSiteDC;
                //                IdStatus = groupedData.Id_Status;
                //                StatusNamenya = groupedData.NamaStatus;
                //                StatusNamenya2 = groupedData.NamaStatus;
                //                NoLMNya = groupedData.Nomor_LD;
                //                isVisible = IdStatus != "4";

                //                var locationDetail = loginService.locationsList.FirstOrDefault(l => l.locationId == fromsite);
                //                if (locationDetail != null)
                //                {
                //                    tositeName = locationDetail.locationName;
                //                }


                //            }
                //            getLocationData.Add(groupedData);

                //            isValid = IsValidStatus();
                //            isValidnya = IsValidStatusProsesBongkar();
                //            isValidSelesaiBongkar = IsValidStatusSelesaiBongkar();
                //            tatusname = true;
                //        }


                //    }
                //    catch (Exception ex)
                //    {
                //        alertMessage = $"An error occurred: {ex.Message}";
                //        isLoading = false;
                //    }
                //}


                //private async Task CekLM(string idheaderlpdc, string idReferent)
                //{


                //    try
                //    {
                //        errorMessageError = string.Empty;

                //        if (string.IsNullOrWhiteSpace(NolM))
                //        {
                //            await JSRuntime.InvokeVoidAsync("alert", "HARAP LENGKAPI No LM");
                //            return;
                //        }

                //        var CekNopol = new CekLMToko
                //        {
                //            NoLMLP = NolM,
                //            NoLMModelnya = NoLMNya
                //        };

                //        QueryModel<CekLMToko> acongceklm = new QueryModel<CekLMToko>
                //        {
                //            Data = CekNopol

                //        };

                //        var resultceknopol = await TransportTrackingService.CekLMnya(acongceklm, token);

                //        if (resultceknopol.isSuccess)
                //        {
                //            var itemsToRemove = new List<NoPolisiDataMasukToko>(); // Daftar sementara untuk menyimpan item yang berhasil diproses
                //            string msg = string.Empty; // Deklarasi variabel msg di luar loop



                //            foreach (var item in getLocationData.ToList())
                //            {
                //                try
                //                {
                //                    var sentOutboundProcess = new SentScanLPToko
                //                    {
                //                        IdHeaderLPDC = idheaderlpdc,
                //                        IdReferent = idReferent,
                //                        Plat_Nomor = NoPolisi

                //                    };

                //                    var acong = new QueryModel<TransportTrackingDetailDataToko>
                //                    {
                //                        Data = new TransportTrackingDetailDataToko
                //                        {
                //                            SentScanLPToko = sentOutboundProcess,
                //                            TransportTrackingTypeFiles = TransportTrackingTypeFile
                //                        },
                //                        locationid = Convert.ToInt32(loginService.activeUser.location),
                //                        userEmail = loginService.activeUser.userName.ToString()
                //                    };

                //                    var result = await TransportTrackingService.SentProsesBongkarToko(token, acong);
                //                    msg = result.Data.message.ToString();

                //                    if (result.isSuccess)
                //                    {
                //                        itemsToRemove.Add(item);
                //                        NoPolisi = string.Empty;
                //                        TransportTrackingTypeFile.Clear();
                //                        NolM = string.Empty;
                //                    }
                //                    else
                //                    {
                //                        DataItemErr.Add(msg);
                //                        break;
                //                    }
                //                }
                //                catch (Exception ex)
                //                {
                //                    message = "Exception occurred: " + ex.Message;
                //                    break;
                //                }
                //            }
                //            if (DataItemErr.Count() == 0)
                //            {
                //                await JSRuntime.InvokeVoidAsync("alert", msg);


                //                foreach (var item in itemsToRemove)
                //                {
                //                    getLocationData.Remove(item);
                //                }
                //            }
                //            else
                //            {
                //                await JSRuntime.InvokeVoidAsync("alert", "Data Gagal Dikirimkan");
                //            }
                //        }
                //        else
                //        {
                //            errorMessageError = "No LM Tidak Sesuai, Mohon Lakukan Pengecekan Terlebih Dahulu Ke Admin";
                //        }

                //    }
                //    catch (Exception ex)
                //    {
                //        message = "Exception occurred: " + ex.Message;

                //    }
                //}


                public bool IsValidStatus()
        {
            return getLocationData != null && getLocationData.Any(item => item.Id_Status == "4");
        }


        public bool IsValidStatusProsesBongkar()
        {
            return getLocationData != null && getLocationData.Any(item => item.Id_Status == "5");
        }
        public bool IsValidStatusSelesaiBongkar()
        {
            return getLocationData != null && getLocationData.Any(item => item.Id_Status == "12");
        }


        private void DeleteItem(NoPolisiDataMasukToko item)
        {
            if (item != null)
            {
                getLocationData.Remove(item);
            }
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


        private List<string> PhotoTitles = new List<string>
        {
            "Photo Tampak Depan",
            "Photo Tampak Samping Kiri",
            "Photo Tampak Samping Kanan",
            "Photo Tampak Belakang"
        };

        private int currentTitleIndex = 0;


        private void addLine()
        {
            TransportTrackingTypeFile newData = new TransportTrackingTypeFile();
            var lastId = TransportTrackingTypeFile.OrderByDescending(x => x.Id).FirstOrDefault();
            if (lastId == null)
            {
                newData.Id = 1;
            }
            else
            {
                newData.Id = lastId.Id + 1;
            }


            TransportTrackingTypeFile.Add(
                newData
            );
        }

        private void deleteTask(TransportTrackingTypeFile data)
        {
            TransportTrackingTypeFile.Remove(data);
        }

        private async Task SaveLpToko(string idheaderlpdc, string idReferent, string platnomor)
        {

            var itemsToRemove = new List<NoPolisiDataMasukToko>(); // Daftar sementara untuk menyimpan item yang berhasil diproses
            string msg = string.Empty; // Deklarasi variabel msg di luar loop



            foreach (var item in getLocationData.ToList())
            {
                try
                {
                    var sentOutboundProcess = new SentScanLPToko
                    {
                        IdHeaderLPDC = idheaderlpdc,
                        IdReferent = idReferent,
                        Plat_Nomor = platnomor

                    };

                    var acong = new QueryModel<TransportTrackingDetailDataToko>
                    {
                        Data = new TransportTrackingDetailDataToko
                        {
                            SentScanLPToko = sentOutboundProcess,
                            TransportTrackingTypeFiles = TransportTrackingTypeFile
                        },
                        locationid = Convert.ToInt32(loginService.activeUser.location),
                        userEmail = loginService.activeUser.userName.ToString()
                    };

                    var result = await TransportTrackingService.SentKedatanganToko(token, acong);
                    msg = result.Data.message.ToString();

                    if (result.isSuccess)
                    {
                        itemsToRemove.Add(item);
                        NoPolisi = string.Empty;
                        TransportTrackingTypeFile.Clear();
                    }
                    else
                    {
                        DataItemErr.Add(msg);
                        break;
                    }
                }
                catch (Exception ex)
                {
                    message = "Exception occurred: " + ex.Message;
                    break;
                }
            }
            if (DataItemErr.Count() == 0)
            {
                await JSRuntime.InvokeVoidAsync("alert", msg);


                foreach (var item in itemsToRemove)
                {
                    getLocationData.Remove(item);
                }
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", "Data Gagal Dikirimkan");
            }
        }








        private async Task SaveProsesBongkarToko(string idheaderlpdc, string idReferent, string platnomor)
        {

            var itemsToRemove = new List<NoPolisiDataMasukToko>(); // Daftar sementara untuk menyimpan item yang berhasil diproses
            string msg = string.Empty; // Deklarasi variabel msg di luar loop



            foreach (var item in getLocationData.ToList())
            {
                try
                {
                    var sentOutboundProcess = new SentScanLPToko
                    {
                        IdHeaderLPDC = idheaderlpdc,
                        IdReferent = idReferent,
                        Plat_Nomor = platnomor

                    };

                    var acong = new QueryModel<TransportTrackingDetailDataToko>
                    {
                        Data = new TransportTrackingDetailDataToko
                        {
                            SentScanLPToko = sentOutboundProcess,
                            TransportTrackingTypeFiles = TransportTrackingTypeFile
                        },
                        locationid = Convert.ToInt32(loginService.activeUser.location),
                        userEmail = loginService.activeUser.userName.ToString()
                    };

                    var result = await TransportTrackingService.SentProsesBongkarToko(token, acong);
                    msg = result.Data.message.ToString();

                    if (result.isSuccess)
                    {
                        itemsToRemove.Add(item);
                        NoPolisi = string.Empty;
                        TransportTrackingTypeFile.Clear();
                        NolM = string.Empty;
                    }
                    else
                    {
                        DataItemErr.Add(msg);
                        break;
                    }
                }
                catch (Exception ex)
                {
                    message = "Exception occurred: " + ex.Message;
                    break;
                }
            }
            if (DataItemErr.Count() == 0)
            {
                await JSRuntime.InvokeVoidAsync("alert", msg);


                foreach (var item in itemsToRemove)
                {
                    getLocationData.Remove(item);
                }
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", "Data Gagal Dikirimkan");
            }
        }


        private async Task SaveSelesaiBongkarToko(string idheaderlpdc, string idReferent, string platnomor)
        {

            var itemsToRemove = new List<NoPolisiDataMasukToko>(); // Daftar sementara untuk menyimpan item yang berhasil diproses
            string msg = string.Empty; // Deklarasi variabel msg di luar loop



            foreach (var item in getLocationData.ToList())
            {
                try
                {
                    var sentOutboundProcess = new SentScanLPToko
                    {
                        IdHeaderLPDC = idheaderlpdc,
                        IdReferent = idReferent,
                        Plat_Nomor = platnomor

                    };

                    var acong = new QueryModel<TransportTrackingDetailDataToko>
                    {
                        Data = new TransportTrackingDetailDataToko
                        {
                            SentScanLPToko = sentOutboundProcess,
                            TransportTrackingTypeFiles = TransportTrackingTypeFile
                        },
                        locationid = Convert.ToInt32(loginService.activeUser.location),
                        userEmail = loginService.activeUser.userName.ToString()
                    };

                    var result = await TransportTrackingService.SentSelesaiBongkarToko(token, acong);
                    msg = result.Data.message.ToString();

                    if (result.isSuccess)
                    {
                        itemsToRemove.Add(item);
                        NoPolisi = string.Empty;
                        TransportTrackingTypeFile.Clear();
                    }
                    else
                    {
                        DataItemErr.Add(msg);
                        break;
                    }
                }
                catch (Exception ex)
                {
                    message = "Exception occurred: " + ex.Message;
                    break;
                }
            }
            if (DataItemErr.Count() == 0)
            {
                await JSRuntime.InvokeVoidAsync("alert", msg);


                foreach (var item in itemsToRemove)
                {
                    getLocationData.Remove(item);
                }
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", "Data Gagal Dikirimkan");
            }
        }

    }
}
