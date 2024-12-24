using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.TransportTrackingServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.TransportTracking;

namespace SupplyChainApplication.Client.Pages.TransportTrackingPage
{
  
        public partial class ScanSupplierDC : ComponentBase
        {
        [Inject]
        public ITransportTrackingService TransportTrackingService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        private string _nopolisi;
        public string _namasupplier;
        private string message = "";
        private string errorMessage;
        public string token;
        private bool isLoading = true;

        List<TransportTrackingTypeFile> TransportTrackingTypeFile = new List<TransportTrackingTypeFile>();
        private Guid inputFileId = Guid.NewGuid();
        List<string> DataItemErr = new List<string>();

        private List<NoPolisiSupplierData> getDataByNoPolisiData = new List<NoPolisiSupplierData>();
        private bool isValid;
        private bool isValidselesai;
        private string StatusNamenya { get; set; }

        private string IdStatus { get; set; }
        public string? alertMessage = "";
        private string activeTab = "list-kedatangan";

        public string NoPolisi
        {
            get => _nopolisi;
            set => _nopolisi = value;
        }

        public string NamaSupplier
        {
            get => _namasupplier;
            set => _namasupplier = value;
        }


        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            
            isLoading = false;

        }
        private async Task HandleInputPolisi(ChangeEventArgs e)
        {
            NoPolisi = e.Value.ToString();
            await LoadData();
            StateHasChanged();
        }

        private async Task HandleInputNamSupplier(ChangeEventArgs e)
        {
            NamaSupplier = e.Value.ToString();

            
        }

        private async Task LoadData()
        {
            try
            {

                var CekNopol = new GetDataSupplierModel
                {
                    Plat_Nomor = NoPolisi

                };

                QueryModel<GetDataSupplierModel> acongceknopol = new QueryModel<GetDataSupplierModel>
                {
                    Data = CekNopol,
                    userEmail = loginService.activeUser.userName.ToString(),
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                var resultceknopol = await TransportTrackingService.GetDataNoPolisiSupplier(acongceknopol, token);

                if (resultceknopol.isSuccess && resultceknopol.Data != null)
                {
                    var groupedData = resultceknopol.Data
                   .GroupBy(x => new { x.Plat_Nomor })
                   .Select(g => new NoPolisiSupplierData
                   {
                       IdHeaderSupplier = g.First().IdHeaderSupplier,
                       Id_Status = g.First().Id_Status,
                       NamaSupplier = g.First().NamaSupplier,
                       Plat_Nomor = g.First().Plat_Nomor,
                       Nama_Status = g.First().Nama_Status

                   }).FirstOrDefault();

                    if (groupedData != null)
                    {
                        isLoading = false;

                        IdStatus = groupedData.Id_Status;
                        StatusNamenya = groupedData.Nama_Status;

                    }
                    getDataByNoPolisiData.Add(groupedData);
                    
                }
            }
            catch (Exception ex)
            {
                alertMessage = $"An error occurred: {ex.Message}";
                isLoading = false;
            }
        }

        public bool ShouldShowSendDataArrivalButton => string.IsNullOrEmpty(IdStatus) && getDataByNoPolisiData.Count == 0;
        public bool ShouldShowPergiDariDCButton => IdStatus == "10";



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


        private async Task SendPintMasukSuppier()
        {
           
            string msg = string.Empty; 

                try
                {
                    var sentOutboundProcess = new DataSupplier
                    {
                        NoPolisi = NoPolisi,
                        NamaSupplier = NamaSupplier
                    };

                    var acong = new QueryModel<TransportTrackingDataSupplier>
                    {
                        Data = new TransportTrackingDataSupplier
                        {
                            DataSupplier = sentOutboundProcess,
                            TransportTrackingTypeFiles = TransportTrackingTypeFile,


                            
                        },
                        locationid = Convert.ToInt32(loginService.activeUser.location),
                        userEmail = loginService.activeUser.userName.ToString()
                    };

                    var result = await TransportTrackingService.SentKedatanganSupplier(token, acong);
                    msg = result.Data.message.ToString();

                    if (result.isSuccess)
                    {
                       
                        NoPolisi = string.Empty;
                        NamaSupplier = string.Empty;
                        TransportTrackingTypeFile.Clear();
                    }
                    else
                    {
                        DataItemErr.Add(msg);
                       
                    }
                }
                catch (Exception ex)
                {
                    message = "Exception occurred: " + ex.Message;
                   
                }
            

            if (DataItemErr.Count() == 0)
            {
                await JSRuntime.InvokeVoidAsync("alert", msg);

               
            }
            else
            {
                await JSRuntime.InvokeVoidAsync("alert", "Data Gagal Dikirimkan");
            }
        }
        private void SwitchTab(string tabName)
        {
            activeTab = tabName;

            // Clear getDataByNoPolisiData and reset dropdown selections to the default placeholder
            if (activeTab == "scan-keberangkatan")
            {
                NoPolisi = string.Empty;
                getDataByNoPolisiData.Clear();
                TransportTrackingTypeFile.Clear();

            }
            else
            {
                NoPolisi = string.Empty;
                getDataByNoPolisiData.Clear();
                TransportTrackingTypeFile.Clear();
            }

            StateHasChanged(); // Ensure UI updates
        }



        private async Task SaveInboundDataSelesaiPergi(string idheaderlpdcIdHeaderSupplier)
        {

            var itemsToRemove = new List<NoPolisiSupplierData>(); // Daftar sementara untuk menyimpan item yang berhasil diproses
            string msg = string.Empty; // Deklarasi variabel msg di luar loop



            foreach (var item in getDataByNoPolisiData.ToList())
            {
                try
                {
                    var sentOutboundProcess = new SentScanLPDCSupplier
                    {
                        IdHeaderSupplier = idheaderlpdcIdHeaderSupplier


                    };

                    var acong = new QueryModel<TransportTrackingDetailDataInboundSupplier>
                    {
                        Data = new TransportTrackingDetailDataInboundSupplier
                        {
                            SentScanLPDCSupplier = sentOutboundProcess,
                            TransportTrackingTypeFiles = TransportTrackingTypeFile
                        },
                        locationid = Convert.ToInt32(loginService.activeUser.location),
                        userEmail = loginService.activeUser.userName.ToString()
                    };

                    var result = await TransportTrackingService.SentInboundDataSupplierMeninggalkanDC(token, acong);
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
    }
}
