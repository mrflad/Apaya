using Blazored.SessionStorage;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml.Spreadsheet;
using Irony.Parsing;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.TransportTrackingServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.TransportTracking;

namespace SupplyChainApplication.Client.Pages.TransportTrackingPage
{

        public partial class ScanLPInbound : ComponentBase
        {
        [Inject]
        public ITransportTrackingService TransportTrackingService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        [Inject]
        public ISyncSessionStorageService SessionStorage { get; set; }

        private string _nopolisi;
        private string token;
        private bool isLoading = true;
        private List<NoPolisiData> getLocationData = new List<NoPolisiData>();
        private List<NoPolisiData> getDataByNoPolisiData = new List<NoPolisiData>();
        private string StatusNamenya { get; set; }

        private string IdStatus { get; set; }


        public string? alertMessage = "";

        private string message = "";
        private string errorMessage = "";
        List<string> DataItemErr = new List<string>();


        List<TransportTrackingTypeFile> TransportTrackingTypeFile = new List<TransportTrackingTypeFile>();
        private Guid inputFileId = Guid.NewGuid();

        private bool isValid;
        private bool isValidselesai;


        public string NoPolisi
        {
            get => _nopolisi;
            set => _nopolisi = value;
        }

        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            isLoading = false;


        }
        private async Task HandleInputNoKoli(ChangeEventArgs e)
        {
            NoPolisi = e.Value.ToString();
            await LoadData();
            StateHasChanged(); // Ensure the UI updates after changing `isVisible`
        }
        private async Task LoadData()
        {
            try
            {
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

                var resultceknopol = await TransportTrackingService.CekNopolOutbound(acongceknopol, token);
                if (resultceknopol.isSuccess && resultceknopol.Data != null)
                {
                    var groupedData = resultceknopol.Data
                   .GroupBy(x => new { x.Plat_Nomor })
                   .Select(g => new NoPolisiData
                   {
                       IdHeaderLPDC = g.First().IdHeaderLPDC,
                       IdStatus = g.First().IdStatus,
                       TositeId = g.First().TositeId,
                       StatusName = g.First().StatusName,
                       TransporterName = g.First().TransporterName,
                       Plat_Nomor = g.Key.Plat_Nomor,
                       Jenis_Kendaraan = g.First().Jenis_Kendaraan,
                       Type = g.First().Type
                   }).FirstOrDefault();

                    if (groupedData != null)
                    {
                        isLoading = false;
                        
                            IdStatus = groupedData.IdStatus; 
                            StatusNamenya = groupedData.StatusName;
                        
                    }
                    getDataByNoPolisiData.Add(groupedData);
                    isValid = IsAnyItemValid();
                    isValidselesai = IsValidStatus();
                }


            }
            catch (Exception ex)
            {
                alertMessage = $"An error occurred: {ex.Message}";
                isLoading = false;
            }
        }


        public bool IsAnyItemValid()
        {
            return getDataByNoPolisiData != null && getDataByNoPolisiData.Any(item => item.IdStatus == "8");
        }


        public bool IsValidStatus()
        {
            return getDataByNoPolisiData != null && getDataByNoPolisiData.Any(item => item.IdStatus == "9");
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

            TransportTrackingTypeFile.Add(newData);
        }

        private void deleteTask(TransportTrackingTypeFile data)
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
        private async Task SaveOutboundData(string idheaderlpdc)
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

                    var acong = new QueryModel<TransportTrackingDetailDataOutbound>
                    {
                        Data = new TransportTrackingDetailDataOutbound
                        {
                            SentScanLPDC = sentOutboundProcess,
                            TransportTrackingTypeFiles = TransportTrackingTypeFile
                        },
                        locationid = Convert.ToInt32(loginService.activeUser.location),
                        userEmail = loginService.activeUser.userName.ToString()
                    };

                    var result = await TransportTrackingService.SentInboundData(token, acong);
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
                    getDataByNoPolisiData.Remove(item);
                }
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", "Data Gagal Dikirimkan");
            }
        }




        private async Task SaveOutboundDataSelesaiBongkar(string idheaderlpdc)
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

                    var acong = new QueryModel<TransportTrackingDetailDataOutbound>
                    {
                        Data = new TransportTrackingDetailDataOutbound
                        {
                            SentScanLPDC = sentOutboundProcess,
                            TransportTrackingTypeFiles = TransportTrackingTypeFile
                        },
                        locationid = Convert.ToInt32(loginService.activeUser.location),
                        userEmail = loginService.activeUser.userName.ToString()
                    };

                    var result = await TransportTrackingService.SentInboundDataSelesaiBongkar(token, acong);
                    msg = result.Data.message.ToString();

                    if (result.isSuccess)
                    {
                        itemsToRemove.Add(item);

                        NoPolisi = string.Empty;

                        TransportTrackingTypeFile.Clear();

                        try
                        {


                            var sentOutboundProcessmenunggumuatan = new SentScanLPDC
                            {
                                IdHeaderLPDC = idheaderlpdc,
                                NoLM = ""

                            };

                            var acongmenunggumuatan = new QueryModel<SentScanLPDC>
                            {
                                Data = sentOutboundProcessmenunggumuatan,
                                locationid = Convert.ToInt32(loginService.activeUser.location),
                                userEmail = loginService.activeUser.userName.ToString()
                            };

                            var resultmenunggumuatan = await TransportTrackingService.SentMenungguMuatan(token, acongmenunggumuatan);
                            msg = resultmenunggumuatan.Data.message.ToString();


                        }
                        catch (Exception ex)
                        {
                            message = "Exception occurred: " + ex.Message;
                            break;
                        }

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

    }
}
