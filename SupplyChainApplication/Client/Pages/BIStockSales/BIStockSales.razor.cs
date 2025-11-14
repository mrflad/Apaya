using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.BIStockSales;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.BIStockSales;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.Planogram;

namespace SupplyChainApplication.Client.Pages.BIStockSales
{
    public partial class BIStockSales : ComponentBase
        {
            // ----- Data & UI state -----
            public string alertMessage = "";


        private List<string> userPriv = new();

        // Filter lists per tab (pisah!)
        private int fundReturnPageActive = 0;
        private List<fundReturnFilterValue> advanceFilter = new();
        private List<fundReturnFilterValue> advanceFilterRepsys = new();    // Tab2

        public List<BIStockSalesModel> FileResult = new();           // Tab1 data
        public List<BIStockSalesCategory> FileResultCategory = new();
        public List<PlanogramModel> FileResultRepsys = new();     // Tab2 data
        public List<PlanogramFailed> FileResultFailedFiles = new();


        IJSObjectReference _jsModule;

        [Inject] private IJSRuntime JSRuntime { get; set; }
        [Inject] public IBIStockSalesServices BIStockSalesServices { get; set; }

        public class Category
        {
            public string CategoryId { get; set; }
            public string CategoryName { get; set; }
            public bool IsActive { get; set; } // based on GetCategoryMD
        }
        private int periodStartYear { get; set; } = DateTime.Now.Year;
        private int periodStartMonth { get; set; } = DateTime.Now.Month - 1;
        private int periodEndYear { get; set; } = DateTime.Now.Year;
        private int periodEndMonth { get; set; } = DateTime.Now.Month;

        // Sumber opsi dropdown
        // Static reference list of all categories
        private bool IsDownloadPlanogramModalOpen;
        private bool DownloadPerCategoryPlanogram { get; set; } = false;
        private string pilihKategori = string.Empty;
        private string CategoryCsv { get; set; } = string.Empty;

        private void OpenDownloadPlanogramModal() => IsDownloadPlanogramModalOpen = true;
        private void CloseDownloadPlanogramModal() => IsDownloadPlanogramModalOpen = false;

        // Static reference list of all categories
        private int fuelStockPageActive = 1;
        private int? fuelStockNumberofPages = 0;           // Tab1 pages
        private int? fuelStockNumberofPagesRepsys = 0;     // Tab2 pages

        private bool isAdvancedFilterActive { get; set; } = false;
        private bool isLoading = false;

        private string advanceFilterOperandi = "AND";
        public string token;

        //COUNT
        public List<PlanogramDataCount> CountPlanogram = new();
        public List<PlanogramRepsysDataCount> CountRepsys = new();
        public List<Category> UserCategories { get; set; } = new();
        // ----- Injected services -----

        [Inject] public ILoginServices loginService { get; set; }
        [Inject] public Blazored.SessionStorage.ISyncSessionStorageService sessionStorage { get; set; }

        // ----- Privilege payload -----
        private UserPrivileges privilegeDataParam = new();

        // ----- Tabs -----

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;

            token = sessionStorage.GetItem<string>("token") ?? loginService?.activeUser?.token;

            // Minimal 1 baris filter biar user langsung bisa isi
            //if (advanceFilter.Count == 0)
            //    advanceFilter.Add(new fundReturnFilterValue());

            //fuelStockPageActive = 1;
            await BIStockSalesGetCategory();
            //await LoadData(fuelStockPageActive, "");
            //await GetCrossDockHeaderTotalRow("");

            isLoading = false;
            StateHasChanged();
        }

        // === Model filter sederhana ===
        public class fundReturnFilterValue
        {
            public string type { get; set; } = string.Empty;
            public string value { get; set; } = string.Empty;
        }

        //private async Task GetPriv()
        //{
        //    try
        //    {
        //        if (loginService.activeUser.userPrivileges != null && loginService.activeUser.userPrivileges.Any())
        //            loginService.activeUser.userPrivileges.Clear();

        //        if (sessionStorage.ContainKey("PagePrivileges"))
        //            sessionStorage.RemoveItem("PagePrivileges");

        //        string tkn = sessionStorage.GetItem<string>("token");

        //        if (sessionStorage.ContainKey("userName"))
        //        {
        //            int moduleid = 0;
        //            if (loginService.moduleList.Count != 0)
        //            {
        //                moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/PlanogramDetail")).moduleId);
        //            }
        //            else
        //            {
        //                var json = sessionStorage.GetItem<string>("module");
        //                if (json != null)
        //                {
        //                    List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
        //                    if (tmpData != null && tmpData.Count != 0)
        //                        moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/PlanogramDetail")).moduleId);
        //                }
        //            }

        //            privilegeDataParam.moduleId = moduleid;
        //            privilegeDataParam.UserName = sessionStorage.GetItem<string>("userName");
        //            privilegeDataParam.userLocationParam = new()
        //            {
        //                SessionId = sessionStorage.GetItem<string>("SessionId"),
        //                MacAddress = "",
        //                IpClient = "",
        //                ApplicationId = Convert.ToInt32(sessionStorage.GetItem<string>("AppV")),
        //                LocationId = sessionStorage.GetItem<string>("CompLoc").Split("_")[1],
        //                Name = sessionStorage.GetItem<string>("userName"),
        //                CompanyId = Convert.ToInt32(sessionStorage.GetItem<string>("CompLoc").Split("_")[0]),
        //                PageIndex = 1,
        //                PageSize = 100
        //            };
        //            privilegeDataParam.privileges = new();
        //        }

        //        var res = await loginService.frameworkApiFacadePrivilege(privilegeDataParam, tkn);
        //        userPriv.Clear();

        //        if (res.isSuccess && res.Data != null && res.Data.privileges != null && res.Data.privileges.Any())
        //        {
        //            foreach (var priv in res.Data.privileges)
        //                userPriv.Add(priv.privilegeId);

        //            sessionStorage.SetItem("PagePrivileges", userPriv);
        //            loginService.activeUser.userPrivileges = userPriv;
        //            sessionStorage.RemoveItem("ModuleId");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        alertMessage = ex.Message;
        //    }
        //    StateHasChanged();
        //}
        // ---------- Helpers ----------
        private static bool HasContent(fundReturnFilterValue f) =>
            !string.IsNullOrWhiteSpace(f.type) && !string.IsNullOrWhiteSpace(f.value);

        private static string SqlLikeEscape(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            // Escape single quote for SQL
            return input.Replace("'", "''");
        }
        private string BuildWhereClause(List<fundReturnFilterValue> filters, bool isRepsysTab)
        {
            var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "CategoryDescription", "LocationCode", "ItemMasterBrand", "ItemCode", "ItemName"
            };

            var parts = new List<string>();

            foreach (var f in filters.Where(HasContent))
            {
                if (allowed.Contains(f.type))
                {
                    parts.Add($"{f.type} LIKE '%{SqlLikeEscape(f.value)}%'");
                }
            }

            if (parts.Count == 0) return string.Empty;

            var joiner = $" {advanceFilterOperandi} ";
            return "WHERE " + string.Join(joiner, parts);
        }

        private async Task AlertAsync(string message)
        {
            await JSRuntime.InvokeVoidAsync("alert", message);
        }

        // ---------- Pagination ----------
        private async Task GetPage(int page)
        {
            fuelStockPageActive = page;
            isLoading = true;

            string where = isAdvancedFilterActive
                ? BuildWhereClause(advanceFilter, isRepsysTab: false)
                : string.Empty;

            await LoadData(fuelStockPageActive, where);
            await GetCrossDockHeaderTotalRow(where);

            isLoading = false;
            StateHasChanged();
        }

        //private async Task fundReturnAdvanceFilter()
        //{
        //    try
        //    {
        //        // Validasi minimal ada 1 filter terisi
        //        var valid = advanceFilter.Any(HasContent);
        //        if (!valid)
        //        {
        //            await AlertAsync("Please fill at least one filter.");
        //            return;
        //        }

        //        isAdvancedFilterActive = true;
        //        isLoading = true;
        //        fuelStockPageActive = 1;

        //        string where = BuildWhereClause(advanceFilter, isRepsysTab: false);

        //        await PlanogramGetData(fuelStockPageActive, where);
        //        await PlanogramGetDataTotalRow(where);

        //        isLoading = false;
        //        StateHasChanged();
        //    }
        //    catch (Exception ex)
        //    {
        //        isLoading = false;
        //        StateHasChanged();
        //        await AlertAsync($"Error : {ex.Message}");
        //    }
        //}

        //private async Task resetFundReturnFilter()
        //{
        //    try
        //    {
        //        isLoading = true;
        //        isAdvancedFilterActive = false;
        //        fuelStockPageActive = 1;

        //        await PlanogramGetData(1, "");
        //        await PlanogramGetDataTotalRow("");

        //        isLoading = false;
        //        advanceFilter.Clear();
        //        advanceFilter.Add(new());
        //        StateHasChanged();
        //    }
        //    catch (Exception ex)
        //    {
        //        isLoading = false;
        //        StateHasChanged();
        //        await AlertAsync($"Error : {ex.Message}");
        //    }
        //}
        // ---------- Data calls ----------
        //private async Task PlanogramGetData(int PageNumber, string filter)
        //{
        //    FileResult.Clear();

        //    var updateModel = new QueryModel<BIStockSalesData>
        //    {
        //        Data = new BIStockSalesData
        //        {
        //            PageNumber = PageNumber,
        //            Condition = filter
        //        }
        //    };

        //    var data = await BIStockSalesServices.GetBIStockSalesData(loginService.activeUser.token, updateModel);
        //    if (data.Data != null)
        //        FileResult = data.Data;

        //    StateHasChanged();
        //}
        //private async Task PlanogramGetDataTotalRow(string filter)
        //{
        //    try
        //    {
        //        var updateModel = new QueryModel<BIStockSalesData>
        //        {
        //            Data = new BIStockSalesData
        //            {
        //                Condition = filter
        //            }
        //        };

        //        var restRow = await BIStockSalesServices.GetBIStockSalesDataTotalRow(token, updateModel);
        //        fuelStockNumberofPages = restRow.Data;
        //    }
        //    catch { /* log if needed */ }
        //    StateHasChanged();
        //}


        private async Task LoadData(int PageNumber, string filter)
        {
            FileResult.Clear();
            QueryModel<BIStockSalesData> updateModel = new QueryModel<BIStockSalesData>();
            updateModel.Data = new BIStockSalesData();

            // Format YYYY-MM
            var start = $"{periodStartYear}-{periodStartMonth:D2}";
            var end = $"{periodEndYear}-{periodEndMonth:D2}";

            updateModel.Data.PageNumber = PageNumber;
            updateModel.Data.Condition = filter;
            updateModel.Data.PeriodStart = start;
            updateModel.Data.PeriodEnd = end;

            var data = await BIStockSalesServices.GetBIStockSalesData(loginService.activeUser.token, updateModel);
            if (data.Data != null)
            {
                FileResult = data.Data;
            }
            StateHasChanged();
        }
        private async Task BIStockSalesGetCategory()
        {
            var categoryModel = new QueryModel<BIStockSalesCategory>();
            var data = await BIStockSalesServices.BIStockSalesGetCategory(loginService.activeUser.token, categoryModel);
            if (data.Data != null)
            {
                FileResultCategory = data.Data;
            }
            StateHasChanged();
        }

        //private async Task PlanogramGetFailedFiles()
        //{
        //    var updateModel = new QueryModel<PlanogramFailed>();
        //    var data = await PlanogramServices.PlanogramGetFailedFiles(loginService.activeUser.token, updateModel);
        //    if (data.Data != null)
        //    {
        //        FileResultFailedFiles = data.Data;
        //    }

        //    StateHasChanged();
        //}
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
                var start = $"{periodStartYear}-{periodStartMonth:D2}";
                var end = $"{periodEndYear}-{periodEndMonth:D2}";

                var updateModel = new QueryModel<BIStockSalesData>
                {
                    Data = new BIStockSalesData        // <— WAJIB ada
                    {
                        Condition = filter,
                        PeriodStart = start,
                        PeriodEnd = end,
                    }
                };

                var restRow = await BIStockSalesServices.GetBIStockSalesDataTotalRow(token, updateModel);
                fuelStockNumberofPages = restRow.Data;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            StateHasChanged();
        }

        private async Task fundReturnAdvanceFilter()
        {
            try
            {
                // Validasi minimal ada 1 filter terisi
                var valid = advanceFilter.Any(HasContent);
                if (!valid)
                {
                    await AlertAsync("Please fill at least one filter.");
                    return;
                }

                isAdvancedFilterActive = true;
                isLoading = true;
                fuelStockPageActive = 1;

                string where = BuildWhereClause(advanceFilter, isRepsysTab: false);

                await LoadData(fuelStockPageActive, where);
                await GetCrossDockHeaderTotalRow(where);

                isLoading = false;
                StateHasChanged();
            }
            catch (Exception ex)
            {
                isLoading = false;
                StateHasChanged();
                await AlertAsync($"Error : {ex.Message}");
            }
        }

        private async Task DownloadPlanogram()
        {
            CloseDownloadPlanogramModal();
            isLoading = true;
            alertMessage = null;

            try
            {
                int locationId = 0;
                _ = int.TryParse(loginService?.activeUser?.location, out locationId);

                // PlanogramGetDownload expects CategoryId CSV
                var allCategoryIdCsv = string.Join(",",
                    FileResultCategory.Select(c => c.Category));

                var start = $"{periodStartYear}-{periodStartMonth:D2}";
                var end = $"{periodEndYear}-{periodEndMonth:D2}";

                var payload = new QueryModel<BIStockSalesDownload>
                {
                    Data = new BIStockSalesDownload
                    {
                        BIStockSalesDownloadData = new BIStockSalesParam
                        {
                            ItemCategory = allCategoryIdCsv,   // <-- ALL category IDs
                            PeriodStart = start,
                            PeriodEnd = end
                        }
                    },
                    locationid = locationId
                };

                var resp = await BIStockSalesServices
                    .BIStockSalesGetDownload(payload, loginService.activeUser.token); // <-- your service call

                using var stream = new MemoryStream(resp.Data);
                isLoading = false; StateHasChanged();

                await JSRuntime.InvokeVoidAsync(
                    "BlazorDownloadFile",
                    $"BIStockSalesReport ({DateTime.Now:yyyyMMdd_HHmmss}).xlsx",
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    stream.ToArray());
            }
            catch (Exception ex)
            {
                alertMessage = $"Terjadi kesalahan: {ex.Message}";
            }
            finally
            {
                isLoading = false;
            }
        }


        private async Task DownloadBIStockSalesCategory()
        {
            CloseDownloadPlanogramModal();
            isLoading = true;
            alertMessage = null;

            try
            {
                if (string.IsNullOrWhiteSpace(pilihKategori))
                {
                    await AlertAsync("Pilih satu kategori terlebih dahulu.");
                    return;
                }

                int locationId = 0;
                _ = int.TryParse(loginService?.activeUser?.location, out locationId);

                var start = $"{periodStartYear}-{periodStartMonth:D2}";
                var end = $"{periodEndYear}-{periodEndMonth:D2}";
                var payload = new QueryModel<BIStockSalesDownload>
                {
                    Data = new BIStockSalesDownload
                    {
                        BIStockSalesDownloadData = new BIStockSalesParam
                        {
                            // BIStockSalesGetDownload expects CategoryDescription CSV
                            ItemCategory = pilihKategori,
                            PeriodStart = start,
                            PeriodEnd = end
                        }
                    },
                    locationid = locationId
                };

                var resp = await BIStockSalesServices
                    .BIStockSalesGetDownload(payload, loginService.activeUser.token);

                using var stream = new MemoryStream(resp.Data);
                isLoading = false; StateHasChanged();

                await JSRuntime.InvokeVoidAsync(
                    "BlazorDownloadFile",
                    $"BIStockSalesReport_{pilihKategori}_({DateTime.Now:yyyyMMdd_HHmmss}).xlsx",
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    stream.ToArray());
            }
            catch (Exception ex)
            {
                alertMessage = $"Terjadi kesalahan: {ex.Message}";
            }
            finally
            {
                isLoading = false;
            }
        }


        private void OnCategoryChanged()
        {
            CategoryCsv = pilihKategori; // for BIStockSales (uses CategoryDescription)
        }

    }
}
