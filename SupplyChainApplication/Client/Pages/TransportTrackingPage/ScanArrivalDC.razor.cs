using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.PiditiServices;
using SupplyChainApplication.Client.Services.TransportTrackingServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.TransportTracking;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using DocumentFormat.OpenXml.Spreadsheet;
using static SupplyChainApplication.Client.Pages.TransportTrackingPage.ScanOutboundDCLP;


namespace SupplyChainApplication.Client.Pages.TransportTrackingPage
{
    public partial class ScanArrivalDC : ComponentBase
    {
        [Inject]
        public ITransportTrackingService TransportTrackingService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        private string _nopolisi;
        private string message = "";
        private string errorMessage;
        public string token;
        private bool isLoading = true;


        private List<NoPolisiData> getDataByNoPolisiData = new List<NoPolisiData>();
        List<string> DataItemErr = new List<string>();

        List<TransportTrackingTypeFile> TransportTrackingTypeFile = new List<TransportTrackingTypeFile>();
        private Guid inputFileId = Guid.NewGuid();
        public List<SearchExpeditionModel> SearchExpedition { get; set; } = new List<SearchExpeditionModel>();

        public string SelectedExpedition { get; set; }
        public string SelectedBrand { get; set; }

        private string tositeId { get; set; }
        private string tositeName { get; set; } // Add this to hold the location name

        private string StatusNamenya { get; set; }
        private string StatusNamenya2 { get; set; }
        private string IdHeaderLPDC { get; set; }

        private string IdStatus { get; set; }
        private bool isValid;

      



        private bool isValidnya;
        private bool isValidnyas;


        private bool isValidnyaDetail;
        private bool isVisible = false;

        private bool tatusname;
        private string eMessage = "";

        private List<NoPolisiDataSelesaiMuat> getLocationData = new List<NoPolisiDataSelesaiMuat>();

        public string? alertMessage = "";
        private string activeTab = "list-kedatangan";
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



        private void SwitchTab(string tabName)
        {
            activeTab = tabName;

            // Clear getDataByNoPolisiData and reset dropdown selections to the default placeholder
            if (activeTab == "scan-keberangkatan")
            {
                getDataByNoPolisiData.Clear();
                SelectedBrand = "-- Select an Expedition --";       // Resets to the "-- Select an Expedition --" option
                SelectedExpedition = "-- Select an Expedition --";   // Resets to the "-- Select an Expedition --" option
            }

            StateHasChanged(); // Ensure UI updates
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
                    isValid = IsAnyItemValid();
                }
               
            }
            catch (Exception ex)
            {
                alertMessage = $"An error occurred: {ex.Message}";
            }
        }

        public bool IsAnyItemValid()
        {
            return getDataByNoPolisiData.Any(item => item.IdStatus == "3");
        }

        private async Task ResetData()
                {
           
                    NoPolisi = string.Empty;
                    tositeName = string.Empty;
                    tositeId = string.Empty;
                    SelectedExpedition = string.Empty;
                    SelectedBrand = string.Empty;
                    getDataByNoPolisiData.Clear();
                    TransportTrackingTypeFile.Clear();
                    isVisible = false;
                    isValidnya = false;

                    StateHasChanged();
                }
        private async Task HandleInputPolisi(ChangeEventArgs e)
        {
            NoPolisi = e.Value.ToString();

            int charCount = NoPolisi.Length;

            if (charCount == 7 || charCount == 8)
            {
                await LoadData();
            }
            else
            {
                errorMessage = string.Empty;
            }
        }

        private async Task LoadData()
        {
            try
            {

                var CekTypeMobil = new NoPolisiDataModel
                {
                    NoPolisi = NoPolisi,
                    Brand = "",
                    Type = "",
                    FromSite = ""
                };

                QueryModel<NoPolisiDataModel> acongtypemobil = new QueryModel<NoPolisiDataModel>
                {
                    Data = CekTypeMobil,
                    userEmail = loginService.activeUser.userName.ToString(),
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                var resulttypemobil = await TransportTrackingService.FindExpeditionData(acongtypemobil, token);
                if (resulttypemobil.isSuccess)
                {
                    // Menugaskan result.Data langsung ke SearchExpedition
                    SearchExpedition = resulttypemobil.Data;

                    isLoading = false;


                    var CekNopol = new NoPolisiDataModel
                    {
                        NoPolisi = NoPolisi,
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

                    var resultceknopol = await TransportTrackingService.CekNopolSelesaiMuat(acongceknopol, token);
                    if (resultceknopol.isSuccess)
                    {
                        isLoading = false;
                        var groupedData = resultceknopol.Data
                            .Select(g => new NoPolisiDataSelesaiMuat
                            {
                                IdStatus = g.IdStatus,
                                TositeId = g.TositeId,
                                StatusName = g.StatusName,
                                IdHeaderLPDC = g.IdHeaderLPDC
                            }).FirstOrDefault();

                        if (groupedData != null)
                        {
                            getLocationData.Add(groupedData);
                            tositeId = groupedData.TositeId;

                            // Menambahkan pengecekan tambahan
                            var locationDetail = loginService.locationsList.FirstOrDefault(l => l.locationId == tositeId);
                            tositeName = locationDetail?.locationName;

                            IdStatus = groupedData.IdStatus;


                            StatusNamenya = groupedData.StatusName ?? "Data StatusName is Null";
                            StatusNamenya2 = groupedData.StatusName ?? "Data StatusName is Null";
                            IdHeaderLPDC = groupedData.IdHeaderLPDC ?? "Data IsNull";

                            tatusname = true;




                        }
                        else
                        {
                            alertMessage = "Data tidak ditemukan.";
                        }


                    }
                }
                else
                {
                    errorMessage = "Failed to load expeditions.";
                    isLoading = false;
                }



                
            }
            catch (Exception ex)
            {
                alertMessage = $"An error occurred: {ex.Message}";
                isLoading = false;
            }
        }



       

        public bool ShouldShowSendDataArrivalButton => string.IsNullOrEmpty(IdStatus) && getLocationData.Count == 0 || IdStatus == "13" || IdStatus == "7";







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
            await RefreshNoPolisi();

        }

        private async Task OnBrandChanged(ChangeEventArgs e)
        {
            SelectedBrand = e.Value.ToString();
        }

      

        private void HandleCheckboxChanged(NoPolisiData item)
        {
            item.AdaMuatan = item.AdaMuatan == "True" ? "False" : "True";
        }

        private async Task RefreshNoPolisi()
        {
            if (!string.IsNullOrWhiteSpace(NoPolisi))
            {
                var barcodescankoli = new NoPolisiDataModel
                {
                    NoPolisi = NoPolisi,
                    Brand = SelectedBrand,
                    Type = SelectedExpedition,
                    FromSite = loginService.activeUser.location


                };

                var acong = new QueryModel<NoPolisiDataModel>
                {
                    Data = barcodescankoli,
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                var result = await TransportTrackingService.GetNopolDriver(acong, token);
                if (result.isSuccess && result.Data != null)
                {

                    StatusNamenya = string.Empty;
                    var groupedData = result.Data
                        .GroupBy(x => new { x.Plat_Nomor })
                        .Select(g => new NoPolisiData
                        {
                          
                            TransporterName = g.First().TransporterName,
                            Plat_Nomor = g.Key.Plat_Nomor,
                            Jenis_Kendaraan = g.First().Jenis_Kendaraan,
                            Type = g.First().Type,
                            AdaMuatan = "false",
                            NamaSupplier = string.Empty
                        }).FirstOrDefault(); // Ambil hanya satu item

                    if (groupedData != null)
                    {
                        getDataByNoPolisiData.Clear(); // Hapus semua data lama sebelum menambah yang baru
                        getDataByNoPolisiData.Add(groupedData);
                    }

                    errorMessage = string.Empty;
                }
                else
                {
                    errorMessage = "Data tidak ditemukan";
                }
            }
            else
            {
                errorMessage = "Silakan masukkan No Polisi.";
            }

            StateHasChanged();
        }

        private void DeleteItem(NoPolisiData item)
        {
            if (item != null)
            {
                getDataByNoPolisiData.Remove(item);
            }
        }



        private async Task SendDataArrival()
        {
            token = sessionStorage.GetItem<string>("token");
            var itemsToRemove = new List<NoPolisiData>();
            string msg = string.Empty;

            foreach (var item in getDataByNoPolisiData.ToList())
            {
                try
                {
                    var sentAvailableDC = new SentAvailableLPDC
                    {
                        TransporterName = item.TransporterName,
                        Plat_Nomor = item.Plat_Nomor,
                        Type = item.Jenis_Kendaraan,
                        Jenis_Kendaraan = item.Type,
                        Brand = SelectedBrand,
                        Initial = "",
                        ToSideId = "",
                        Nomor_LD = "",
                        WaktuKedatangan = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        WaktuKeberangkatan = "",
                        Muatan = item.AdaMuatan
                    };

                    var acong = new QueryModel<TransportTrackingDetailData>
                    {
                        Data = new TransportTrackingDetailData
                        {
                            SentAvailableLPDC = sentAvailableDC,
                            TransportTrackingTypeFiles = TransportTrackingTypeFile
                        },
                        locationid = Convert.ToInt32(loginService.activeUser.location),
                        userEmail = loginService.activeUser.userName.ToString()
                    };

                    var result = await TransportTrackingService.SentAvailable(token, acong);
                    msg = result.Data.message.ToString();

                    if (result.isSuccess)
                    {
                        itemsToRemove.Add(item);

                        // Reset the dropdown selections
                       
                        SearchExpedition.Clear();

                        // Clear the form and data
                        TransportTrackingTypeFile.Clear();
                        NoPolisi = string.Empty;

                        StateHasChanged();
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

            // If no errors, display success message
            if (DataItemErr.Count == 0)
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

            // Reinitialize the component if needed
            await OnInitializedAsync();
        }





        private async Task SaveMeninggalkanDC()
        {

            var itemsToRemove = new List<NoPolisiData>(); // Daftar sementara untuk menyimpan item yang berhasil diproses
            string msg = string.Empty; // Deklarasi variabel msg di luar loop



            foreach (var item in getDataByNoPolisiData.ToList())
            {
                try
                {
                    var transportTrackingInitialList = loadingManifestEntries
                    .Select(container => new SentLoadingManifest
                    {
                        LoadingManifest = container.NolM
                    }).ToList();

                    var sentOutboundProcess = new SentScanLPDCPintuKeluar
                    {
                        IdHeaderLPDC = item.IdHeaderLPDC,
                        NoLM = "",
                        ToSideId = item.TositeId,
                        NoPolisi = item.Plat_Nomor


                    };

                    var acong = new QueryModel<TransportTrackingDetailDataPintuKeluar>
                    {
                        Data = new TransportTrackingDetailDataPintuKeluar
                        {
                            SentScanLPDCPintuKeluar = sentOutboundProcess,
                            TransportTrackingTypeFiles = TransportTrackingTypeFile,
                            TransportTrackingLoadingManifest = transportTrackingInitialList
                        },
                        locationid = Convert.ToInt32(loginService.activeUser.location),
                        userEmail = loginService.activeUser.userName.ToString()
                    };

                    var result = await TransportTrackingService.SentMeninggalkanDC(token, acong);
                    msg = result.Data.message.ToString();

                    if (result.isSuccess)
                    {
                        itemsToRemove.Add(item);
                        NoPolisi = string.Empty;
                        tositeName = string.Empty;
                        SelectedExpedition = string.Empty;
                        SelectedBrand = string.Empty;
                        TransportTrackingTypeFile.Clear();
                        isVisible = false;
                        isValidnya = false;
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

    }
}
