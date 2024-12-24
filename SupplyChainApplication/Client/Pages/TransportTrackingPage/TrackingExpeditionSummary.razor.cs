using Blazored.SessionStorage;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.TransportTrackingServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.TransportTracking;

namespace SupplyChainApplication.Client.Pages.TransportTrackingPage
{
    public partial class TrackingExpeditionSummary : ComponentBase, IDisposable
    {
        [Inject]
        public ITransportTrackingService TransportTrackingService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        [Inject]
        public ISyncSessionStorageService SessionStorage { get; set; }

        private bool isAdvancedFilterActive { get; set; } = false;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;

        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;
        private List<fundReturnFilterValue> advanceFilter = new();
        IJSObjectReference _jsModule;

        public string token;

        private bool isLoading = true;
        public string? alertMessage = "";

        public List<GetSummaryMobil> FileResult { get; set; } = new List<GetSummaryMobil>();

        private string tositeName { get; set; }
        private string tositeId { get; set; }

        private List<int> statusOrder = new List<int>(); // Inisialisasi statusOrder sebagai List kosong
        private List<IGrouping<(string Initial, string InitialCancel, string Nomor_LD, string ToSideId), DetailTrackingMobil>> getLocationDataGrouped = new List<IGrouping<(string Initial, string InitialCancel, string Nomor_LD, string ToSideId), DetailTrackingMobil>>();
        private bool isHistoryRejectPopupVisible = false;

        private List<DetailTrackingMobil> getLocationData = new List<DetailTrackingMobil>();
        private System.Timers.Timer refreshTimer;

        private List<string> imageBase64List = new();
        private bool isImagePopupVisible = false;

        private string selectedImage;
        private bool isDetailPopupVisible = false;
        private bool isValid;

        public bool ShowPopUpGenerateReport { get; set; }
        private bool isCheckboxChecked = false;
        private DateTime? tanggalAwal;
        private DateTime? tanggalAkhir;
        private DateTime? tanggalAkhirLimit;
        public string NamaSupplier { get; set; }
        private class fundReturnFilterValue
        {
            public string type { get; set; } = string.Empty;
            public string value { get; set; } = string.Empty;
        }


        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            fuelStockPageActive = 1;
            await LoadData(fuelStockPageActive, "");
            await GetCrossDockHeaderTotalRow("");


            refreshTimer = new System.Timers.Timer(10000);
            refreshTimer.Elapsed += async (sender, e) => await RefreshData();
            refreshTimer.AutoReset = true;
            refreshTimer.Enabled = true;

            isLoading = false;
        }

        private async Task RefreshData()
        {
            await InvokeAsync(async () =>
            {
                await LoadData(fuelStockPageActive, "");
                await GetCrossDockHeaderTotalRow("");
                StateHasChanged();
            });
        }


        public void Dispose()
        {
            if (refreshTimer != null)
            {
                refreshTimer.Stop();
                refreshTimer.Dispose();
            }
        }


        private async Task LoadData(int PageNumber, string filter)
        {
            FileResult.Clear();

            QueryModel<AGetHeaderTrackingMobilModel> updateModel = new QueryModel<AGetHeaderTrackingMobilModel>();
            updateModel.Data = new AGetHeaderTrackingMobilModel();
            updateModel.Data.GetHeaderTrackingMobilModel.DepartureSite = loginService.activeUser.location;

            updateModel.Data.PageNumber = PageNumber;
            updateModel.Data.Condition = filter;

            var data = await TransportTrackingService.GetAllHeaderPicklistTokoSummary(loginService.activeUser.token, updateModel);

            if (data.Data != null)
            {

                FileResult = data.Data;



            }
            StateHasChanged();
        }
        private async Task resetFundReturnFilter()
        {
            try
            {
                isLoading = true;
                //fundReturnFilterActive = false;
                isAdvancedFilterActive = false;
                fundReturnPageActive = 1;
                QueryModel<string> param = new();

                await GetCrossDockHeaderTotalRow("");
                await LoadData(1, "");

                isLoading = false;
                advanceFilter.Clear();
                advanceFilter.Add(new());
                StateHasChanged();
            }
            catch (Exception ex)
            {
                isLoading = false;
                StateHasChanged();
                await _jsModule.InvokeVoidAsync("showAlert", $"Error : {ex.Message} from {ex.Source} {ex.InnerException} !");
            }
        }

        //private async Task ShowImage(string idStatus, string idheaderlpdc)
        //{
        //    try
        //    {

        //    }
        //    catch (Exception ex)
        //    {
        //        alertMessage = ex.Message;
        //    }
        //}


        private async Task ShowImage(string idStatus, string idheaderlpdc, string idtracking)
        {
            isLoading = true;
            alertMessage = null;

            try
            {
                var data = await TransportTrackingService.GetDetailFotoTrackingMobilDC(idStatus, idheaderlpdc, idtracking, Convert.ToInt32(loginService.activeUser.location), loginService.activeUser.token);
                if (data.Data != null)
                {
                    // Clear any previous images
                    imageBase64List.Clear();

                    // Iterate over each TransportTrackingFile and convert fileContent to Base64
                    foreach (var file in data.Data) // Assuming data.Data is List<TransportTrackingFile>
                    {
                        imageBase64List.Add(Convert.ToBase64String(file.fileContent));
                    }

                    isImagePopupVisible = true; // Show the popup with the images
                }
                else
                {
                    alertMessage = data.ErrorMessage.ToString();
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }

            isLoading = false;
            StateHasChanged();
        }
        private void ShowImageDetails(string imageBase64)
        {
            selectedImage = imageBase64;
            isDetailPopupVisible = true;
        }

        private string GetImageTitle(int index)
        {
            return index switch
            {
                0 => "Tampak Depan",
                1 => "Tampak Samping Kiri",
                2 => "Tampak Samping Kanan",
                3 => "Tampak Belakang",
                _ => "Photo"
            };
        }


        private async Task GetCrossDockHeaderTotalRow(string filter)
        {
            try
            {
                QueryModel<AGetHeaderTrackingMobilModel> updateModel = new QueryModel<AGetHeaderTrackingMobilModel>();
                updateModel.Data = new AGetHeaderTrackingMobilModel();
                updateModel.Data.GetHeaderTrackingMobilModel.DepartureSite = loginService.activeUser.location;

                updateModel.Data.Condition = filter;

                var restRow = await TransportTrackingService.GetAllHeaderPicklistTokoSummaryTotalRow(token, updateModel);
                fuelStockNumberofPages = restRow.Data;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }


        private async Task GetPage(int page)
        {

            fundReturnPageActive = page;

            isLoading = true;
            string getFundReturnDocumentParam = string.Empty;

            if (isAdvancedFilterActive)
            {
                string compileCond = "WHERE ";

                foreach (var fil in advanceFilter)
                {
                    if (fil.type.Equals("Plat_Nomor"))
                    {
                        compileCond += $"HP.Plat_Nomor LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }


                }

                compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                //compileCond = $"{activeUser.location}!_!" + compileCond;
                fuelStockPageActive = page;
                await LoadData(fuelStockPageActive, compileCond);

            }
            else
            {
                fuelStockPageActive = page;
                await LoadData(fuelStockPageActive, "");
            }

            isLoading = false;
            StateHasChanged();
        }


        private bool validateInputFilter(string paramValue)
        {
            //if (paramValue.Any(x => !char.IsLetterOrDigit(x)))
            //    return false;

            if (paramValue.Length < 1)
                return false;

            return true;
        }
        private async Task fundReturnAdvanceFilter()
        {
            try
            {
                if (!advanceFilter.Any(x => x.type.Length < 1))
                {
                    if (advanceFilter.Any(x => !validateInputFilter(x.value)))
                    {
                        await _jsModule.InvokeVoidAsync("showAlert", "Input Value is not Valid !");
                        return;
                    }

                    QueryModel<string> param = new();
                    //fundReturnFilterActive = true;
                    isAdvancedFilterActive = true;
                    isLoading = true;
                    //FundReturnService.fundReturns = new();
                    //FundReturnService.fundReturns.Clear();
                    fundReturnPageActive = 1;

                    string compileCond = "WHERE ";

                    foreach (var fil in advanceFilter)
                    {
                        if (fil.type.Equals("Plat_Nomor"))
                        {
                            compileCond += $"HP.Plat_Nomor LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }


                    }


                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await LoadData(fuelStockPageActive, compileCond);

                    await GetCrossDockHeaderTotalRow(compileCond);

                    isLoading = false;
                    StateHasChanged();
                }
                else
                {
                    await _jsModule.InvokeVoidAsync("showAlert", "Please Select Filter Type !");
                }
            }
            catch (Exception ex)
            {
                isLoading = false;
                StateHasChanged();
                await _jsModule.InvokeVoidAsync("showAlert", $"Error : {ex.Message} from {ex.Source} {ex.InnerException} !");
            }
        }

        private async Task SaveSelesaiBongkarToko(string idheaderlpdc)
        {
            try
            {
                var CekNopol = new DetailTrackingMobilModel
                {
                    IdHeaderLPDC = idheaderlpdc,
                    fromSiteId = ""
                };

                QueryModel<DetailTrackingMobilModel> acongceknopol = new QueryModel<DetailTrackingMobilModel>
                {
                    Data = CekNopol,
                    userEmail = loginService.activeUser.userName.ToString(),
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                var resultceknopol = await TransportTrackingService.GetDetailTrackingMobilDC(acongceknopol, token);
                if (resultceknopol.isSuccess)
                {
                    isLoading = false;

                    // Mengurutkan data berdasarkan AuditDateTime secara ascending (terlama ke terbaru)
                    var groupedData = resultceknopol.Data
                        .OrderBy(g => g.AuditDateTime) // Mengurutkan berdasarkan AuditDateTime
                        .Select(g => new DetailTrackingMobil
                        {
                            IdHeaderLPDC = g.IdHeaderLPDC,
                            TransporterName = g.TransporterName,
                            Plat_Nomor = g.Plat_Nomor,
                            Type = g.Type,
                            Initial = g.Initial ?? "N/A", // Ganti null dengan placeholder
                            InitialCancel = g.InitialCancel ?? "N/A",
                            Id_Tracking = g.Id_Tracking,
                            Nama_Status = g.Nama_Status,
                            ToSideId = g.ToSideId ?? "N/B", // Ganti null dengan placeholder
                            Nomor_LD = g.Nomor_LD ?? "N/C", // Ganti null dengan placeholder
                            AuditDateTime = g.AuditDateTime,
                            IdStatus = g.IdStatus
                        }).ToList();

                    // Hanya menggunakan IdStatus dari data yang telah diurutkan berdasarkan AuditDateTime
                    statusOrder = groupedData
                        .Select(g => int.Parse(g.IdStatus))
                        .Distinct() // Menghilangkan duplikasi
                        .ToList();

                    if (groupedData.Any())
                    {
                        tositeId = groupedData.FirstOrDefault().ToSideId;
                        var locationDetail = loginService.locationsList.FirstOrDefault(l => l.locationId == tositeId);
                        tositeName = locationDetail?.locationName;

                        isLoading = false;
                        getLocationData = groupedData;
                        getLocationDataGrouped = getLocationData
                            .GroupBy(x => (x.Initial, x.InitialCancel, x.Nomor_LD, x.ToSideId))
                            .ToList();
                        isHistoryRejectPopupVisible = true;
                        isValid = IsAnyItemValid();
                    }
                    else
                    {
                        alertMessage = "Data tidak ditemukan.";
                        isLoading = false;
                    }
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
            return getLocationData.Any(item => item.IdStatus != "11");
        }



        public async Task OpenPopUpReport()
        {
            ShowPopUpGenerateReport = true;
        }

        private void HandleTanggalAwalChange(ChangeEventArgs e)
        {
            if (DateTime.TryParse(e.Value?.ToString(), out DateTime selectedTanggalAwal))
            {
                tanggalAwal = selectedTanggalAwal;


                tanggalAkhirLimit = selectedTanggalAwal.AddDays(90);


                if (tanggalAkhir.HasValue && (tanggalAkhir < tanggalAwal || tanggalAkhir > tanggalAkhirLimit))
                {
                    tanggalAkhir = null;
                }

                StateHasChanged();
            }
        }

        public async Task ClosePopUP()
        {
            ShowPopUpGenerateReport = false;
            tanggalAwal = null;
            tanggalAkhir = null;
        }



        public async Task ProcessData()
        {
            var updateModel = new ReportParamExpeditionDC
            {
                FromSide = loginService.activeUser?.location ?? string.Empty,

                NameExpedition = NamaSupplier ?? string.Empty,
                StartDate = tanggalAwal.Value.ToString("yyyy-MM-dd"),
                EndDate = tanggalAkhir.Value.ToString("yyyy-MM-dd")
            };

            QueryModel<ReportParamExpeditionDC> acong = new QueryModel<ReportParamExpeditionDC>();
            acong = new QueryModel<ReportParamExpeditionDC>();
            acong.Data = new ReportParamExpeditionDC();
            acong.Data = updateModel;
            acong.userEmail = loginService.activeUser.userName.ToString();
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);

            var queryModel = acong;
            var result = await TransportTrackingService.GetReportExpeditionDC(token, queryModel);

            if (result.isSuccess && result.Data != null)
            {
                using (var stream = new MemoryStream(result.Data))
                {
                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "ReportExpedition " + "(" + tanggalAwal.Value.ToString("yyyy-MM-dd") + " - " + tanggalAkhir.Value.ToString("yyyy-MM-dd") + ")" + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", stream.ToArray());
                    ShowPopUpGenerateReport = false;
                    tanggalAwal = null;
                    tanggalAkhir = null;
                }
            }
            else Console.WriteLine("Error: " + result.ErrorMessage);
        }

    }





}


