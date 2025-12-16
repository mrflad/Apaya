using Blazored.SessionStorage;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.TransportTrackingV2;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.TransportTrackingV2;

namespace SupplyChainApplication.Client.Pages.TransportTrackingV2
{

        public partial class SummaryTrackingDC : ComponentBase
        {
        [Inject] public ITransportTrackingV2Service TransportTrackingV2 { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public IJSRuntime JSRuntime { get; set; }
        [Inject] public ISyncSessionStorageService SessionStorage { get; set; }
        [Inject] public ILoginServices loginService { get; set; }

        private bool isAdvancedFilterActive { get; set; } = false;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;

        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;
        private List<fundReturnFilterValue> advanceFilter = new();

        private class fundReturnFilterValue
        {
            public string type { get; set; } = string.Empty;
            public string value { get; set; } = string.Empty;
        }
        IJSObjectReference _jsModule;
        public string token;

        private bool isLoading = true;
        public string? alertMessage = "";
        public List<GetDataAntrianMobil> FileResult { get; set; } = new List<GetDataAntrianMobil>();
        private List<string> imageBase64List = new();


        private List<string> currentDataUris = new();
        private List<string> currentFileNames = new();
        private string currentMessage = "";
        private bool showShareModal = false;
        private DateTime? tanggalAwal;
        private DateTime? tanggalAkhir;
        private DateTime? tanggalAkhirLimit;
        public bool ShowPopup { get; set; }
        private bool ShowActionColumn =>
        FileResult.Any(x => x.ID != "1" && x.ID != "2");

        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            fuelStockPageActive = 1;
            await LoadData(fuelStockPageActive, "");
            await GetTotalRow("");


           
            isLoading = false;
        }

        private async Task LoadData(int PageNumber, string filter)
        {
            FileResult.Clear();

            QueryModel<AGetTrackingMobilModel> updateModel = new QueryModel<AGetTrackingMobilModel>();
            updateModel.Data = new AGetTrackingMobilModel();
            updateModel.Data.GetTrackingMobilModels.DepartureSite = loginService.activeUser.location;

            updateModel.Data.PageNumber = PageNumber;
            updateModel.Data.Condition = filter;

            var data = await TransportTrackingV2.GetAntrianMobil(loginService.activeUser.token, updateModel);

            if (data.Data != null)
            {

                FileResult = data.Data;



            }
            StateHasChanged();
        }

        private async Task GetTotalRow(string filter)
        {
            try
            {
                QueryModel<AGetTrackingMobilModel> updateModel = new QueryModel<AGetTrackingMobilModel>();
                updateModel.Data = new AGetTrackingMobilModel();
                updateModel.Data.GetTrackingMobilModels.DepartureSite = loginService.activeUser.location;

                updateModel.Data.Condition = filter;

                var restRow = await TransportTrackingV2.GetAntrianMobilTotalRow(token, updateModel);
                fuelStockNumberofPages = restRow.Data;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private bool validateInputFilter(string paramValue)
        {
           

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
                  
                    isAdvancedFilterActive = true;

                   
                    fundReturnPageActive = 1;

                    string compileCond = "WHERE ";

                    foreach (var fil in advanceFilter)
                    {
                        if (fil.type.Equals("Nopol"))
                        {
                            compileCond += $"D.Nopol LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }


                    }


                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                  
                    fuelStockPageActive = 1;
                    await LoadData(fuelStockPageActive, compileCond);

                    await GetTotalRow(compileCond);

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

                StateHasChanged();
                await _jsModule.InvokeVoidAsync("showAlert", $"Error : {ex.Message} from {ex.Source} {ex.InnerException} !");
            }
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

                await GetTotalRow("");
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

        public async Task OpenPopUpReport()
        {
            ShowPopup = true;
        }
        private async Task GetDetailDataOUT(string OutbondId)
        {
            try
            {
                isLoading = true;
                StateHasChanged();

                var cekNopol = new DetailTrackingMobilINModel
                {
                    InboundId = OutbondId,
                    fromSiteId = loginService.activeUser.location
                };

                var request = new QueryModel<DetailTrackingMobilINModel>
                {
                    Data = cekNopol,
                    userEmail = loginService.activeUser.userName.ToString(),
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                var resultceknopol = await TransportTrackingV2.GetDetailTrackingMobilDC(request, token);
                if (!resultceknopol.isSuccess || resultceknopol.Data == null || !resultceknopol.Data.Any())
                {
                    await JSRuntime.InvokeVoidAsync("alert", "Data detail mobil tidak ditemukan.");
                    isLoading = false;
                    StateHasChanged();
                    return;
                }





                var fotoResp = await TransportTrackingV2.GetDetailFotoTrackingMobilDCOUT(OutbondId, Convert.ToInt32(loginService.activeUser.location), loginService.activeUser.token);

                imageBase64List.Clear();
                currentDataUris.Clear();
                currentFileNames.Clear();

                if (fotoResp != null && fotoResp.Data != null && fotoResp.Data.Any())
                {
                    for (int i = 0; i < fotoResp.Data.Count; i++)
                    {
                        var file = fotoResp.Data[i];
                        var b64 = Convert.ToBase64String(file.fileContent);
                        var mime = "image/png";
                        var name = $"image_{i + 1}.png";
                        var dataUri = $"data:{mime};base64,{b64}";
                        imageBase64List.Add(b64);
                        currentDataUris.Add(dataUri);
                        currentFileNames.Add(name);
                    }
                }


                var detail = resultceknopol.Data
                    .Select(g => new DetailDataOUTModel
                    {
                        Nopol = g.Nopol,
                        Type = g.Type,
                        Jenis = g.Jenis,
                        DriverName = g.DriverName,
                        Expedisi = g.Expedisi,
                        StatusName = g.StatusName,
                        SafetyChecklist = g.SafetyChecklist,
                        RTG = g.RTG,
                        Checker = g.Checker,
                        Operator = g.Operator,
                        Note = g.Note,
                        JumlahTR = g.JumlahTR,
                        QtyLD = g.QtyLD,
                        JumlahPalet = g.JumlahPalet,
                        JumlahKoli = g.JumlahKoli,
                        JumlahBoxKoli = g.JumlahBoxKoli,
                        ToSiteName = g.ToSiteName
                    })
                    .First();

                currentMessage =
                   "Detail Mobil \n" +
                   "-----------------------\n" +
                   $"Nopol               : {detail.Nopol ?? "-"}\n" +
                   $"Type                : {detail.Type ?? "-"}\n" +
                   $"Jenis               : {detail.Jenis ?? "-"}\n" +
                   $"Driver              : {detail.DriverName ?? "-"}\n" +
                   $"Transporter         : {detail.Expedisi ?? "-"}\n" +
                   $"Status              : {detail.StatusName ?? "-"}\n" +
                   $"SafetyChecklist     : {detail.SafetyChecklist ?? "-"}\n" +
                   $"RTG                 : {detail.RTG ?? "-"}\n" +
                   $"Checker             : {detail.Checker ?? "-"}\n" +
                   $"Operator            : {detail.Operator ?? "-"}\n" +
                   $"JumlahTR            : {detail.JumlahTR?.ToString() ?? "0"}\n" +
                   $"QtyLD               : {detail.QtyLD?.ToString() ?? "0"}\n" +
                   $"JumlahPalet         : {detail.JumlahPalet?.ToString() ?? "0"}\n" +
                   $"JumlahKoli          : {detail.JumlahKoli?.ToString() ?? "0"}\n" +
                   $"JumlahBoxKoli       : {detail.JumlahBoxKoli?.ToString() ?? "0"}\n" +
                   $"ToSiteName          : {detail.ToSiteName ?? "-"}\n";

                showShareModal = true;
                isLoading = false;
                StateHasChanged();
            }
            catch (Exception ex)
            {
                alertMessage = $"An error occurred: {ex.Message}";
                await JSRuntime.InvokeVoidAsync("alert", alertMessage);
                isLoading = false;
                StateHasChanged();
            }
        }

        private async Task SharePhotos()
        {
            if (_jsModule != null && currentDataUris.Any())
            {
                await _jsModule.InvokeVoidAsync("sharePhotos", currentDataUris.ToArray(), currentFileNames.ToArray());
            }
        }

        private async Task ShareText()
        {
            if (_jsModule != null)
            {
                await _jsModule.InvokeVoidAsync("shareText", currentMessage);
                CloseShareModal();
            }
        }

        private void CloseShareModal()
        {
            showShareModal = false;
            currentDataUris.Clear();
            currentFileNames.Clear();
            currentMessage = "";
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
                    if (fil.type.Equals("Nopol"))
                    {
                        compileCond += $"D.Nopol LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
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

        private void HandleTanggalAwalChange(ChangeEventArgs e)
        {
            if (DateTime.TryParse(e.Value?.ToString(), out DateTime selectedTanggalAwal))
            {
                tanggalAwal = selectedTanggalAwal;


                tanggalAkhirLimit = selectedTanggalAwal.AddDays(FileResult.First()?.days ?? 1);


                if (tanggalAkhir.HasValue && (tanggalAkhir < tanggalAwal || tanggalAkhir > tanggalAkhirLimit))
                {
                    tanggalAkhir = null;
                }

                StateHasChanged();
            }
        }
        public async Task ClosePopUP()
        {
            ShowPopup = false;
            tanggalAwal = null;
            tanggalAkhir = null;
        }
        private async Task GetReportTracking()
        {
            if (!tanggalAwal.HasValue || !tanggalAkhir.HasValue)
            {
                await JSRuntime.InvokeVoidAsync("alert", "Tanggal awal dan akhir harus dipilih.");
                return;
            }

            isLoading = true;
            var getDataDownloadTrackingDC = new GetDataTrackingParam
            {
                TanggalAwal = tanggalAwal.Value.ToString("yyyy-MM-dd"),
                TanggalAkhir = tanggalAkhir.Value.ToString("yyyy-MM-dd")
            };

            var queryModel = new QueryModel<GetDataTrackingParam> { Data = getDataDownloadTrackingDC };
            queryModel.locationid = Convert.ToInt32(loginService.activeUser.location);

            var result = await TransportTrackingV2.GetDataReportMobilDC(queryModel, token);
            if (result.isSuccess && result.Data != null)
            {
                using (var stream = new MemoryStream(result.Data))
                {


                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "ReportCheckerDC" + " (" + tanggalAwal.Value.ToString("dd-MM-yyyy") + " - " + tanggalAkhir.Value.ToString("dd-MM-yyyy") + ")" + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", stream.ToArray());




                    ShowPopup = false;
                    tanggalAwal = null;
                    tanggalAkhir = null;
                }
            }
            else
            {
                Console.WriteLine("Error: " + result.ErrorMessage);
            }
            isLoading = false;
        }
    }
}
