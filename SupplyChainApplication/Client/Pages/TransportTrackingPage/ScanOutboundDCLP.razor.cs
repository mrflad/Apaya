using Blazored.SessionStorage;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.TransportTrackingServices;
using Location = SupplyChainApplication.Shared.MainModel.Location;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.TransportTracking;
using SupplyChainApplication.Shared.DbModel;
using OneOf.Types;
using Microsoft.AspNetCore.Components.Forms;
using AntDesign;
using SupplyChainApplication.Client.Pages.PiditiPage;
using static SupplyChainApplication.Client.Pages.TransportTrackingPage.FindAnExpedition;

namespace SupplyChainApplication.Client.Pages.TransportTrackingPage
{
    public partial class ScanOutboundDCLP : ComponentBase
    {
        [Inject]
        public ITransportTrackingService TransportTrackingService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        [Inject]
        public ISyncSessionStorageService SessionStorage { get; set; }

        private string message = "";
        private string errorMessage = "";
        private string token;
        private bool isLoading = true;

        private Location location = new();
        private LoginUser user { get; set; } = new LoginUser();
        private string _nopolisi;
        private string _nolm;
        List<TransportTrackingTypeFile> TransportTrackingTypeFile = new List<TransportTrackingTypeFile>();
        private Guid inputFileId = Guid.NewGuid();

        private bool isValid;
        private string ErrorMessage;  // Ini adalah variabel untuk menyimpan pesan error

        List<DailyDelivery> TR = new List<DailyDelivery>();

        public string? alertMessage = "";

        private List<NoPolisiData> getDataByNoPolisiData = new List<NoPolisiData>();
        private List<NoPolisiData> getLocationData = new List<NoPolisiData>();
        private bool showErrorMessage = false;
        List<string> DataItemErr = new List<string>();
        public string SelectedExpedition { get; set; }
        public string SelectedBrand { get; set; }
        // Tambahkan properti ini di kelas ScanOutboundDCLP
        private string tositeId { get; set; }
        private string tositeName { get; set; } // Add this to hold the location name

        private string StatusNamenya { get; set; }

        private string IdStatus { get; set; }

        private bool isValidnya;
        private bool isVisible = false;

        private bool tatusname;
        private string eMessage = "";
        private bool isEditPopupVisible = false;
        private bool isConfirmSave = false;
        private bool isConfirmSaveSelesaiMuat = false;

        private bool showOtherReasonInput = false; // Controls visibility of text input
        private string reasonnya;

        public List<SearchExpeditionModel> SearchExpedition { get; set; } = new List<SearchExpeditionModel>();
        List<LoadingManifestEntry> loadingManifestEntries = new List<LoadingManifestEntry>();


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


        public class LoadingManifestEntry
        {
            public string NolM { get; set; } = string.Empty;
        }



        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            isLoading = false;
            loadingManifestEntries.Add(new LoadingManifestEntry());
            getLocationsByCompany();
            await base.OnInitializedAsync();

        }

        private string selectedReason
        {
            get => reasonnya;
            set
            {
                reasonnya = value;
                showOtherReasonInput = value == "OTHER";

                // Only set reasonnya for OTHER, else use selected option value
                if (!showOtherReasonInput)
                {
                    reasonnya = value;
                }

                StateHasChanged(); // Update the UI
            }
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

        //private async Task HandleInputNoKoli(ChangeEventArgs e)
        //{
        //    NoPolisi = e.Value.ToString();
        //    await LoadData();
        //    StateHasChanged(); // Ensure the UI updates after changing `isVisible`
        //}


        //private async Task LoadData()
        //{
        //    try
        //    {


        //        var CekTypeMobil = new NoPolisiDataModel
        //        {
        //            NoPolisi = NoPolisi,
        //            Brand = "",
        //            Type = "",
        //            FromSite = ""
        //        };

        //        QueryModel<NoPolisiDataModel> acongtypemobil = new QueryModel<NoPolisiDataModel>
        //        {
        //            Data = CekTypeMobil,
        //            userEmail = loginService.activeUser.userName.ToString(),
        //            locationid = Convert.ToInt32(loginService.activeUser.location)
        //        };

        //        var resulttypemobil = await TransportTrackingService.FindExpeditionData(acongtypemobil, token);
        //        if (resulttypemobil.isSuccess)
        //        {
        //            SearchExpedition = resulttypemobil.Data;
        //            var CekNopol = new NoPolisiDataModel
        //            {
        //                NoPolisi = NoPolisi,
        //                Brand = "",
        //                Type = "",
        //                FromSite = loginService.activeUser.location
        //            };

        //            QueryModel<NoPolisiDataModel> acongceknopol = new QueryModel<NoPolisiDataModel>
        //            {
        //                Data = CekNopol,
        //                userEmail = loginService.activeUser.userName.ToString(),
        //                locationid = Convert.ToInt32(loginService.activeUser.location)
        //            };

        //            var resultceknopol = await TransportTrackingService.CekNopolOutbound(acongceknopol, token);
        //            if (resultceknopol.isSuccess && resultceknopol.Data != null)
        //            {
        //                var groupedData = resultceknopol.Data
        //               .GroupBy(x => new { x.Plat_Nomor })
        //               .Select(g => new NoPolisiData
        //               {
        //                   IdStatus = g.First().IdStatus,
        //                   TositeId = g.First().TositeId,
        //                   StatusName = g.First().StatusName
        //               }).FirstOrDefault();

        //                if (groupedData != null)
        //                {
        //                    isLoading = false;
        //                    tositeId = groupedData.TositeId;
        //                    var locationDetail = loginService.locationsList.FirstOrDefault(l => l.locationId == tositeId);
        //                    if (locationDetail != null)
        //                    {
        //                        tositeName = locationDetail.locationName;
        //                        IdStatus = groupedData.IdStatus; // Ensure IdStatus is assigned
        //                        isVisible = IdStatus == "11";
        //                        StatusNamenya = groupedData.StatusName;
        //                    }
        //                }
        //                getLocationData.Add(groupedData);
        //                isValidnya = IsValidStatus();
        //                tatusname = true;
        //            }
        //        }

               

                   
        //    }
        //    catch (Exception ex)
        //    {
        //        alertMessage = $"An error occurred: {ex.Message}";
        //        isLoading = false;
        //    }
        //}





        private List<string> GetDistinctExpeditionTypes()
        {
            return SearchExpedition
                .Select(expedition => expedition.Type)
                .Distinct()
                .ToList();
        }

        private List<string> GetDistinctExpeditionBrands()
        {
            return SearchExpedition
                .Select(expedition => expedition.Brand)
                .Distinct()
                .ToList();
        }


        private async Task OnExpeditionChanged(ChangeEventArgs e)
        {
            SelectedExpedition = e.Value.ToString();
            

        }

        private async Task OnBrandChanged(ChangeEventArgs e)
        {
            SelectedBrand = e.Value.ToString();
        }






        public bool ShouldShowSaveProsesMuat => IdStatus == "11";

        public bool ShouldShowSendDataSelesaiMuat => IdStatus == "2";


       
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


        private async Task ResetData()
        {
            // Menghapus nilai input
            NoPolisi = string.Empty;
            NolM = string.Empty;
            tositeId = string.Empty;
            tositeName = string.Empty;

            // Mengosongkan daftar data
            getDataByNoPolisiData.Clear();

            // Mengatur ulang status ke false
            isVisible = false;
            isValidnya = false;

            StateHasChanged();
        }



        private List<string> PhotoTitles = new List<string>
        {
            "Photo Nomor Polisi",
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

            TransportTrackingTypeFile.Add(newData);
        }

        private void deleteTask(TransportTrackingTypeFile data)
        {
            TransportTrackingTypeFile.Remove(data);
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
                ex.ToString();
            }
            StateHasChanged();
        }

        private async Task CekLM()
        {
            try
            {
                isLoading = true;
                showErrorMessage = false;
                StateHasChanged();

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

                var resultCekLMAwal = await TransportTrackingService.CekLMDulu(token, acongCekLMAwal);

                if (resultCekLMAwal.Data != null)
                {
                    var groupedData = resultCekLMAwal.Data
                            .GroupBy(x => new { x.Plat_Nomor })
                            .Select(g => new NoPolisiData
                            {
                                IdHeaderLPDC = g.First().IdHeaderLPDC,
                                TransporterName = g.First().TransporterName,
                                Plat_Nomor = g.Key.Plat_Nomor,
                                Jenis_Kendaraan = g.First().Jenis_Kendaraan,
                                Type = g.First().Type,
                                AdaMuatan = "False",
                                NamaSupplier = string.Empty,
                                IdStatus = g.First().IdStatus,
                                TositeId = g.First().TositeId,
                                StatusName = g.First().StatusName,
                            }).FirstOrDefault();
                            if (groupedData != null)
                            {
                                getDataByNoPolisiData.Clear();
                                getDataByNoPolisiData.Add(groupedData);
                            }

                            alertMessage = string.Empty;
                           
                }
                else
                {
                    var SentCekLM = new DailyDeliveryModelQuery
                    {
                        ToSiteId = user.locationId,
                        StatusCode = "ALL",
                        LMStatus = "N",
                        NoPolisi = "",
                        NoLM = loadingManifestEntries.Select(entry => entry.NolM).ToList()
                    };

                    QueryModel<DailyDeliveryModelQuery> acong = new QueryModel<DailyDeliveryModelQuery>
                    {
                        Data = SentCekLM,
                        userEmail = loginService.activeUser.userName.ToString(),
                        locationid = Convert.ToInt32(loginService.activeUser.location)
                    };

                    var resultData = await TransportTrackingService.DailyDeliveryCekLM(acong, token);

                    if (resultData != null && resultData.Count != 0)
                    {
                        var nolmList = loadingManifestEntries.Select(entry => entry.NolM).ToList();
                        var firstValidEntry = resultData.FirstOrDefault(valuedata => nolmList.Contains(valuedata.LoadManifestNo));

                        if (firstValidEntry != null)
                        {
                            TR.Add(firstValidEntry);  // Hanya menambahkan satu nilai pertama yang valid

                            var CekNopol = new NoPolisiDataModel
                            {
                                NoPolisi = firstValidEntry.Vehicle_No, // Pastikan hanya satu nilai yang dipilih
                                Brand = "",
                                Type = "",
                                FromSite = loginService.activeUser.location
                            };

                            QueryModel<NoPolisiDataModel> acongceknopol = new QueryModel<NoPolisiDataModel>
                            {
                                Data = CekNopol,
                                userEmail = loginService.activeUser.userName.ToString(),
                                locationid = Convert.ToInt32(loginService.activeUser.location)
                            };

                            var resultceknopol = await TransportTrackingService.CekNopolOutbound(acongceknopol, token);

                            var groupedData = resultceknopol.Data
                            .GroupBy(x => new { x.Plat_Nomor })
                            .Select(g => new NoPolisiData
                            {
                                IdHeaderLPDC = g.First().IdHeaderLPDC,
                                TransporterName = g.First().TransporterName,
                                Plat_Nomor = g.Key.Plat_Nomor,
                                Jenis_Kendaraan = g.First().Jenis_Kendaraan,
                                Type = g.First().Type,
                                AdaMuatan = "False",
                                NamaSupplier = string.Empty,
                                IdStatus = g.First().IdStatus,
                                TositeId = g.First().TositeId,
                                StatusName = g.First().StatusName,
                            }).FirstOrDefault();

                            StatusNamenya = string.Empty;

                            if (groupedData != null)
                            {
                                getDataByNoPolisiData.Clear();
                                getDataByNoPolisiData.Add(groupedData);
                            }

                            alertMessage = string.Empty;
                            isValid = IsAnyItemValid();
                        }
                        else
                        {
                            alertMessage = "Tidak ada data yang valid untuk diproses.";
                        }
                    }
                    else
                    {
                        alertMessage = "Data tidak ditemukan atau terjadi kesalahan.";
                    }
                }
                    

            }
            catch (Exception ex)
            {
                alertMessage = $"An error occurred: {ex.Message}";
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }







        public bool IsAnyItemValid()
        {
            return getDataByNoPolisiData.Any(item => item.IdStatus == "2");
        }


        public bool IsValidStatus()
        {
            return getLocationData != null && getLocationData.Any(item => item.IdStatus != "11");
        }


        private async Task SaveOutboundData(string idheaderlpdc)
        {
            var itemsToRemove = new List<NoPolisiData>(); // Daftar sementara untuk menyimpan item yang berhasil diproses
            string msg = string.Empty; // Deklarasi variabel msg di luar loop

            // Membuat list dari loadingManifestEntries yang akan digunakan
            var transportTrackingInitialList = loadingManifestEntries
                .Select(container => new SentLoadingManifest
                {
                    LoadingManifest = container.NolM
                }).ToList();

            foreach (var item in getDataByNoPolisiData.ToList())
            {
                try
                {
                    var sentOutboundProcess = new SentScanLPDC
                    {
                        IdHeaderLPDC = idheaderlpdc,
                        NoLM = ""
                    };

                    var acong = new QueryModel<TransportTrackingDetailDataOutbound>
                    {
                        Data = new TransportTrackingDetailDataOutbound
                        {
                            SentScanLPDC = sentOutboundProcess,
                            TransportTrackingTypeFiles = TransportTrackingTypeFile,

                           
                            TransportTrackingLoadingManifest = transportTrackingInitialList
                        },
                        locationid = Convert.ToInt32(loginService.activeUser.location),
                        userEmail = loginService.activeUser.userName.ToString()
                    };

                    var result = await TransportTrackingService.SentOutboundData(token, acong);
                    msg = result.Data.message.ToString();

                    if (result.isSuccess)
                    {
                        itemsToRemove.Add(item);
                        user.locationId = "99999";
                        NoPolisi = string.Empty;
                        NolM = string.Empty;
                        TransportTrackingTypeFile.Clear();
                        isConfirmSave = false;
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
                    getDataByNoPolisiData.Remove(item);
                }
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", "Data Gagal Dikirimkan");
            }
        }


        private async Task SaveCancel()
        {
            isEditPopupVisible = true;
           



        }

        private async Task SentCancel(string idheaderlpdc)
        {
            var itemsToRemove = new List<NoPolisiData>();
            string msg = string.Empty;
            foreach (var item in getDataByNoPolisiData.ToList())
            {
                try
                {

                    var updateModelsss = new SentScanLPDCCancel
                    {


                        IdHeaderLPDC = idheaderlpdc,
                        Reason = reasonnya

                    };


                    QueryModel<SentScanLPDCCancel> acong = new QueryModel<SentScanLPDCCancel>();
                    acong = new QueryModel<SentScanLPDCCancel>();

                    acong.Data = updateModelsss;
                    acong.locationid = Convert.ToInt32(loginService.activeUser.location);
                    acong.userEmail = loginService.activeUser.userName;


                    var canceldata = await TransportTrackingService.CancelData(token, acong);
                    msg = canceldata.Data.message.ToString();

                    if (canceldata.isSuccess)
                    {
                        itemsToRemove.Add(item);
                        user.locationId = "99999";
                        NoPolisi = string.Empty;
                        NolM = string.Empty;
                        TransportTrackingTypeFile.Clear();
                        isEditPopupVisible = false;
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

                }
            }
            if (DataItemErr.Count() == 0)
            {
                await JSRuntime.InvokeVoidAsync("alert", msg);


                foreach (var item in itemsToRemove)
                {
                    getDataByNoPolisiData.Remove(item);
                }
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", "Data Gagal Dikirimkan");
            }
        }

        private async Task SaveSelesaiMuatData(string idheaderlpdc)
        {

            var itemsToRemove = new List<NoPolisiData>(); // Daftar sementara untuk menyimpan item yang berhasil diproses
            string msg = string.Empty; // Deklarasi variabel msg di luar loop



            foreach (var item in getDataByNoPolisiData.ToList())
            {
                try
                {
                    var sentOutboundProcess = new SentScanLPDC
                    {
                        IdHeaderLPDC = idheaderlpdc,
                        NoLM = ""

                    };

                    var acong = new QueryModel<TransportTrackingDetailDataOutboundSelesaiMuat>
                    {
                        Data = new TransportTrackingDetailDataOutboundSelesaiMuat
                        {
                            SentScanLPDC = sentOutboundProcess,
                            TransportTrackingTypeFiles = TransportTrackingTypeFile
                            
                        },
                        locationid = Convert.ToInt32(loginService.activeUser.location),
                        userEmail = loginService.activeUser.userName.ToString()
                    };

                    var result = await TransportTrackingService.SentOutboundDataSelesaiMuat(token, acong);
                    msg = result.Data.message.ToString();

                    if (result.isSuccess)
                    {
                        itemsToRemove.Add(item);
                        user.locationId = "99999";
                        NoPolisi = string.Empty;
                        NolM = string.Empty;
                        TransportTrackingTypeFile.Clear();
                        isVisible = false;
                        isValidnya = false;
                        isConfirmSaveSelesaiMuat = false;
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
                    getDataByNoPolisiData.Remove(item);
                }
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", "Data Gagal Dikirimkan");
            }
        }

        private async Task OpenPopupSaveProsesMuat()
        {
            isConfirmSave = true;

        }

        private async Task OpenPopupSaveSelesaiMuat()
        {
            isConfirmSaveSelesaiMuat = true;

        }

    }
 }
