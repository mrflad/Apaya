using Blazored.SessionStorage;
using Irony.Parsing;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.TransportTrackingV2;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.TransportTrackingV2;

namespace SupplyChainApplication.Client.Pages.TransportTrackingV2
{

    public partial class ListMobilDC : ComponentBase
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
        private System.Timers.Timer refreshTimer;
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

        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            fuelStockPageActive = 1;
            await LoadData(fuelStockPageActive, "");
            await GetTotalRow("");


            refreshTimer = new System.Timers.Timer(10000);
            refreshTimer.Elapsed += async (sender, e) => await RefreshData();
            refreshTimer.AutoReset = true;
            refreshTimer.Enabled = true;

            isLoading = false;
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                _jsModule = await JSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/TransportTrackingV2/ListMobilDC.razor.js");
            }
        }

        public void Dispose()
        {
            _jsModule?.DisposeAsync();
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

            if (data?.Data != null)
            {
                // HANYA AMBIL DATA YANG IdStatus != 7
                FileResult = data.Data
                    .Where(x => x.ID != "7")
                    .ToList();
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


        private async Task RefreshData()
        {
            await InvokeAsync(async () =>
            {
                await LoadData(fuelStockPageActive, "");
                await GetTotalRow("");
                StateHasChanged();
            });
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

                    //FundReturnService.fundReturns = new();
                    //FundReturnService.fundReturns.Clear();
                    fundReturnPageActive = 1;

                    string compileCond = "WHERE ";

                    foreach (var fil in advanceFilter)
                    {
                        if (fil.type.Equals("Plat_Nomor"))
                        {
                            compileCond += $"D.Plat_Nomor LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }


                    }


                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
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

       
    }
}
