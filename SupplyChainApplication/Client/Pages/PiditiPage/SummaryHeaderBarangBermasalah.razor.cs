using Microsoft.AspNetCore.Components;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Generic;
using System.Threading.Tasks;
using SupplyChainApplication.Client.Services.PiditiServices;
using Microsoft.JSInterop;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;

namespace SupplyChainApplication.Client.Pages.PiditiPage
{
    public partial class SummaryHeaderBarangBermasalah : ComponentBase
    {
        [Inject]
        public IPiditiService PiditiService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        public List<GetHeaderBarangBermasalah> FileResult { get; set; } = new List<GetHeaderBarangBermasalah>();
        private bool isAdvancedFilterActive { get; set; } = false;

        private bool showMessageModal = false;




        private bool isLoading = true;




        private string message = "";

        private string iDStatus = "0";


        public string token;


        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;

        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;
        private List<fundReturnFilterValue> advanceFilter = new();
        IJSObjectReference _jsModule;


        public bool ShowPopUpGenerateReport { get; set; }

        private DateTime? tanggalAwal;
        private DateTime? tanggalAkhir;
        private DateTime? tanggalAkhirLimit;

        private bool isCheckboxChecked = false;

        public string NomorBa { get; set; }
        public string IdStatusnya = "2";

        private List<ADetailRejectBarangRusak> historyReject;
        private bool isHistoryRejectPopupVisible = false;

        private List<LocationResp> filteredLocations = new();
        private class fundReturnFilterValue
        {
            public string type { get; set; } = string.Empty;
            public string value { get; set; } = string.Empty; // LocationId atau lainnya
            public string displayValue { get; set; } = string.Empty; // Nama lokasi untuk ditampilkan
        }

        protected override async Task OnInitializedAsync()
        {
            token = sessionStorage.GetItem<string>("token");
            isLoading = true;
            string tempurl = Base64Encode(iDStatus);
            fuelStockPageActive = 1;
            await LoadData(fuelStockPageActive, "");
            await GetCrossDockHeaderTotalRow("");

            isLoading = false;

        }

        private async Task LoadData(int PageNumber, string filter)
        {
            FileResult.Clear();


            QueryModel<SummaryHeaderBarangBermasalahData> updateModel = new QueryModel<SummaryHeaderBarangBermasalahData>();
            updateModel.Data = new SummaryHeaderBarangBermasalahData();
            updateModel.Data.GetHeaderBarangBermasalahDC.DepartureSite = loginService.activeUser.location;
            updateModel.Data.GetHeaderBarangBermasalahDC.IdStatus = "0";
            updateModel.Data.PageNumber = PageNumber;
            updateModel.Data.Condition = filter;

            var data = await PiditiService.GetHeaderBarangBermasalah(loginService.activeUser.token, updateModel);
            if (data.Data != null)
            {
                FileResult = data.Data;
            }
            StateHasChanged();
        }


        private void SearchLocations(string searchTerm)
        {
            // Cari lokasi berdasarkan nama (case-insensitive)
            filteredLocations = loginService.locationsList
                .Where(loc => loc.locationName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        private void SelectLocation(fundReturnFilterValue advFilter, LocationResp location)
        {
            advFilter.value = location.locationId; // Simpan LocationId untuk query
            advFilter.displayValue = location.locationName; // Simpan nama lokasi untuk ditampilkan
            filteredLocations.Clear(); // Hapus daftar suggestion
        }


        private string ResolveLocationName(string siteId)
        {

            var matchedLocation = loginService.locationsList
                .FirstOrDefault(loc => loc.locationId == siteId);

            // Jika ketemu, tampilkan locationName
            if (matchedLocation != null)
            {
                return matchedLocation.locationName;
            }

            // Kalau tidak ketemu, fallback ke nilai siteId
            return siteId;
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


        private async Task GetCrossDockHeaderTotalRow(string filter)
        {
            try
            {
                QueryModel<SummaryHeaderBarangBermasalahData> updateModel = new QueryModel<SummaryHeaderBarangBermasalahData>();
                updateModel.Data = new SummaryHeaderBarangBermasalahData();
                updateModel.Data.GetHeaderBarangBermasalahDC.DepartureSite = loginService.activeUser.location;
                updateModel.Data.GetHeaderBarangBermasalahDC.IdStatus = "0";
                updateModel.Data.Condition = filter;

                var restRow = await PiditiService.GetTotalPagesForHeaderSuggestBarsakToko(token, updateModel);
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
                    if (fil.type.Equals("Initial"))
                    {
                        compileCond += $"hp.Initial LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("NomorBA"))
                    {
                        compileCond += $"hp.NomorBA LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("LocationId"))
                    {
                        compileCond += $"hp.DepartureSite LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("IdStatus"))
                    {
                        compileCond += $"hp.IdStatus = {fil.value} {advanceFilterOperandi} "; // Gunakan nilai langsung (2 atau 4)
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
                        if (fil.type.Equals("Initial"))
                        {
                            compileCond += $"hp.Initial LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("NomorBA"))
                        {
                            compileCond += $"hp.NomorBA LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("LocationId"))
                        {
                            compileCond += $"hp.DepartureSite LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("IdStatus"))
                        {
                            compileCond += $"hp.IdStatus = {fil.value} {advanceFilterOperandi} "; // Gunakan nilai langsung (2 atau 4)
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

        private async Task ViewHistoryEditBarangRusak()
        {
            isLoading = true;
            var suggestDetailmodel = new DataSuggestBA
            {

                NomorBA = FileResult.FirstOrDefault()?.NomorBA
            };


            QueryModel<DataSuggestBA> acong = new QueryModel<DataSuggestBA>();
            acong = new QueryModel<DataSuggestBA>();
            acong.Data = new DataSuggestBA();
            acong.Data = suggestDetailmodel;
            acong.locationid = Convert.ToInt32(loginService.activeUser.location);


            var result = await PiditiService.GetDetailHistoryRejectBarangRusak(acong, token);

            if (result.isSuccess && result.Data != null)
            {
                historyReject = result.Data;
                isHistoryRejectPopupVisible = true;
                isLoading = false;
            }
            else
            {
                isLoading = false;
            }

        }





        public void NavigateToDetailBarsak(string initial, string nomorBA, string departuresite)
        {


            string tempurl = Base64Encode($"{loginService.activeUser.location};{initial};{nomorBA};{departuresite}");
            NavigationManager.NavigateTo($"/DetailSuggestBA/{tempurl}");
        }
        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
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

        public async Task ProcessData()
        {
            try
            {
                // Tampilkan Loading
                isLoading = true;
                StateHasChanged();

                // ---- Validasi (opsional, sesuai kebutuhan Anda) ----
                // Jika checkbox tidak dicentang, kita butuh tanggal
                // atau jika dicentang, kita butuh nomor BA, dsb.
                // Contoh:
                if (!isCheckboxChecked)
                {
                    if (tanggalAwal == null || tanggalAkhir == null)
                    {
                        // matikan loading kalau gagal validasi
                        isLoading = false;
                        StateHasChanged();
                        await JSRuntime.InvokeVoidAsync("alert", "Silakan isi Tanggal Awal dan Tanggal Akhir!");
                        return;
                    }
                }
                else
                {
                    // Jika dicentang, pastikan NomorBa terisi
                    if (string.IsNullOrWhiteSpace(NomorBa))
                    {
                        isLoading = false;
                        StateHasChanged();
                        await JSRuntime.InvokeVoidAsync("alert", "Silakan isi Nomor Berita Acara!");
                        return;
                    }
                }
                // ---- end Validasi ----

                var updateModel = new BAReportParam
                {
                    ToSiteId = loginService.activeUser?.location ?? string.Empty,
                    IdStatus = IdStatusnya,
                    // Jika checkbox di centang, maka gunakan Nomor BA
                    // kalau tidak, maka gunakan tanggal
                    Initial = isCheckboxChecked ? NomorBa : string.Empty,
                    StartDate = isCheckboxChecked ? "" : tanggalAwal.Value.ToString("yyyy-MM-dd"),
                    EndDate = isCheckboxChecked ? "" : tanggalAkhir.Value.ToString("yyyy-MM-dd")
                };
                isLoading = true;
                var acong = new QueryModel<BAReportParam>
                {
                    Data = updateModel,
                    userEmail = loginService.activeUser.userName.ToString(),
                    locationid = Convert.ToInt32(loginService.activeUser.location)
                };

                var result = await PiditiService.GetHeaderSuggestBarsakTokoReport(token, acong);

                if (result.isSuccess && result.Data != null)
                {
                    using (var stream = new MemoryStream(result.Data))
                    {
                        // Setelah data diterima, matikan loading
                        isLoading = false;
                        StateHasChanged();

                        // Download file
                        await JSRuntime.InvokeVoidAsync("BlazorDownloadFile",
                            "Barang Bermasalah " + "(" + (tanggalAwal?.ToString("yyyy-MM-dd") ?? "") + " - " + (tanggalAkhir?.ToString("yyyy-MM-dd") ?? "") + ")" + ".xlsx",
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            stream.ToArray());

                        ShowPopUpGenerateReport = false;
                        tanggalAwal = null;
                        tanggalAkhir = null;
                    }
                }
                else
                {
                    Console.WriteLine("Error: " + result.ErrorMessage);
                    isLoading = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                isLoading = false;
            }
            finally
            {
                // Pastikan loading dimatikan dan UI di-update 
                isLoading = false;
                StateHasChanged();
            }
        }



        public async Task OpenPopUpReport()
        {
            ShowPopUpGenerateReport = true;
        }

        public async Task ClosePopUP()
        {
            ShowPopUpGenerateReport = false;
            tanggalAwal = null;
            tanggalAkhir = null;
        }



    }
}
