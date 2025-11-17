using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Client.Services.ImportTrackingV2;
using SupplyChainApplication.Client.Services.Planogram;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.ImportTracking;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.Planogram;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SupplyChainApplication.Client.Pages.Planogram
{
    public partial class Planogram : ComponentBase
    {
        // ----- Data & UI state -----
        public string alertMessage = "";

        private List<PlanogramModel> PlanogramModel = new();
        private PlanogramModel selectedPlanogram = new(); // model for editing

        private List<string> userPriv = new();

        // Filter lists per tab (pisah!)
        private List<fundReturnFilterValue> advanceFilter = new();          // Tab1
        private List<fundReturnFilterValue> advanceFilterRepsys = new();    // Tab2

        public List<PlanogramModel> FileResult = new();           // Tab1 data
        public List<PlanogramModel> FileResultRepsys = new();     // Tab2 data
        public List<PlanogramFailed> FileResultFailedFiles = new();
        private string? selectedDownloadCategory;
        private bool FailedFilesModalVisible = false;



        IJSObjectReference _jsModule;

        [Inject] private IJSRuntime JSRuntime { get; set; }


        // Sumber opsi dropdown
        // Static reference list of all categories


        // Static reference list of all categories
        private readonly List<Category> AllCategories = new()
        {
            new Category { CategoryId = "01", CategoryName = "FLOORING AND WALL" },
            new Category { CategoryId = "02", CategoryName = "BATHROOM" },
            new Category { CategoryId = "03", CategoryName = "PLUMBING" },
            new Category { CategoryId = "04", CategoryName = "PAINT AND SUNDRIES" },
            new Category { CategoryId = "05", CategoryName = "BUILDING MATERIAL" },
            new Category { CategoryId = "06", CategoryName = "DOORS AND WINDOWS" },
            new Category { CategoryId = "07", CategoryName = "ELECTRICAL AND LIGHTING" },
            new Category { CategoryId = "08", CategoryName = "HARDWARE" },
            new Category { CategoryId = "09", CategoryName = "TOOLS" },
            new Category { CategoryId = "10", CategoryName = "HOUSEWARE AND HOBBIES" },
            new Category { CategoryId = "11", CategoryName = "APPLIANCES" },
            new Category { CategoryId = "13", CategoryName = "KITCHEN" },
        };

        public List<Category> UserCategories { get; set; } = new();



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
        private CategoryResponse CategoryData { get; set; } = new CategoryResponse();
        private string CategoryCsv { get; set; } = string.Empty;

        private int TotalPlanogram = 0;

        private string PlanogramTrue = "";
        private int PlanogramTrueCount = 0;

        private string PlanogramFalse = "";
        private int PlanogramFalseCount = 0;

        private int TotalRepsys = 0;

        private string RepsysTrue = "";
        private int RepsysTrueCount = 0;

        private string RepsysFalse = "";
        private int RepsysFalseCount = 0;

        // ----- Injected services -----
        [Inject] public IPlanogramServices PlanogramServices { get; set; }

        [Inject] public ILoginServices loginService { get; set; }
        [Inject] public Blazored.SessionStorage.ISyncSessionStorageService sessionStorage { get; set; }

        // ----- Privilege payload -----
        private UserPrivileges privilegeDataParam = new();

        // ----- Tabs -----
        enum Tab { Tab1, Tab2, Tab3}
        Tab activeTab = Tab.Tab1;

        private bool IsDownloadPlanogramModalOpen;
        private bool IsDownloadRepsysModalOpen;

        private void OpenDownloadPlanogramModal() => IsDownloadPlanogramModalOpen = true;
        private void CloseDownloadPlanogramModal() => IsDownloadPlanogramModalOpen = false;

        private void OpenDownloadRepsysModal() => IsDownloadRepsysModalOpen = true;
        private void CloseDownloadRepsysModal() => IsDownloadRepsysModalOpen = false;


        private bool DownloadPerCategoryPlanogram { get; set; } = false;
        private bool DownloadPerCategoryRepsys { get; set; } = false;

        private string? selectedDownloadCategoryPlanogram { get; set; }
        private string pilihKategori = string.Empty;
        private string? selectedDownloadCategoryRepsys { get; set; }


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            token = sessionStorage.GetItem<string>("token");
            await GetPriv();
            await GetCategoryMD();

            // Init minimal 1 baris filter per tab biar UX enak
            if (advanceFilter.Count == 0) advanceFilter.Add(new());
            if (advanceFilterRepsys.Count == 0) advanceFilterRepsys.Add(new());

            //// Load awal Tab1 & info total halaman
            //fuelStockPageActive = 1;
            //await PlanogramGetData(fuelStockPageActive, "");
            //await PlanogramGetDataTotalRow("");

            //// (Opsional) preload Tab2 total halaman biar pagination siap
            //await PlanogramRepsysGetData(fuelStockPageActive, "");
            //await PlanogramRepsysGetDataTotalRow("");

            await PlanogramCount();
            await PlanogramRepsysCount();

            await PlanogramGetFailedFiles();
            PlanogramTrueCount = int.Parse(PlanogramTrue);
            PlanogramFalseCount = int.Parse(PlanogramFalse);
            RepsysTrueCount = int.Parse(RepsysTrue);
            RepsysFalseCount = int.Parse(RepsysFalse);

            TotalPlanogram = PlanogramTrueCount + PlanogramFalseCount;
            TotalRepsys = RepsysTrueCount + RepsysFalseCount;

            isLoading = false;
            StateHasChanged();
        }
        private void CloseFailedFilesModal()
        {
            FailedFilesModalVisible = false;
        }
        private void OpenFailedFilesModal()
        {
            FailedFilesModalVisible = true;
        }

        private async Task DownloadAllPlanogram()
        {
            CloseDownloadPlanogramModal();
            //await DownloadAsync();   // panggil method kamu yang sudah ada
        }

        private async Task DownloadDetailPlanogram(string cat)
        {
            CloseDownloadPlanogramModal();
            /*await klikDownload();    // panggil method kamu yang sudah ada*/
        }
        private async Task DownloadAllRepsys()
        {
            CloseDownloadPlanogramModal();
            //await DownloadAsync();   // panggil method kamu yang sudah ada
        }

        private async Task DownloadDetailRepsys(string cat)
        {
            CloseDownloadPlanogramModal();
            /*await klikDownload();    // panggil method kamu yang sudah ada*/
        }
        async Task SwitchTabAsync(Tab t)
        {
            activeTab = t;
            isLoading = true;

            if (activeTab == Tab.Tab1)
            {
                isAdvancedFilterActive = false;
                advanceFilter.Clear();
                FileResult.Clear();
                fuelStockPageActive = 1;
                await PlanogramGetData(fuelStockPageActive, "");
                await PlanogramGetDataTotalRow("");
            }
            else if (activeTab == Tab.Tab2)// Tab2
            {
                isAdvancedFilterActive = false;
                advanceFilterRepsys.Clear();
                FileResultRepsys.Clear();
                fuelStockPageActive = 1;
                await PlanogramRepsysGetData(fuelStockPageActive, "");
                await PlanogramRepsysGetDataTotalRow("");
            }
            else
            {
                isAdvancedFilterActive = false;
            }

            isLoading = false;
            StateHasChanged();
        }

        // === Model filter sederhana ===
        public class fundReturnFilterValue
        {
            public string type { get; set; } = string.Empty;
            public string value { get; set; } = string.Empty;
        }

        private async Task GetPriv()
        {
            try
            {
                if (loginService.activeUser.userPrivileges != null && loginService.activeUser.userPrivileges.Any())
                    loginService.activeUser.userPrivileges.Clear();

                if (sessionStorage.ContainKey("PagePrivileges"))
                    sessionStorage.RemoveItem("PagePrivileges");

                string tkn = sessionStorage.GetItem<string>("token");

                if (sessionStorage.ContainKey("userName"))
                {
                    int moduleid = 0;
                    if (loginService.moduleList.Count != 0)
                    {
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/PlanogramDetail")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData != null && tmpData.Count != 0)
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/PlanogramDetail")).moduleId);
                        }
                    }

                    privilegeDataParam.moduleId = moduleid;
                    privilegeDataParam.UserName = sessionStorage.GetItem<string>("userName");
                    privilegeDataParam.userLocationParam = new()
                    {
                        SessionId = sessionStorage.GetItem<string>("SessionId"),
                        MacAddress = "",
                        IpClient = "",
                        ApplicationId = Convert.ToInt32(sessionStorage.GetItem<string>("AppV")),
                        LocationId = sessionStorage.GetItem<string>("CompLoc").Split("_")[1],
                        Name = sessionStorage.GetItem<string>("userName"),
                        CompanyId = Convert.ToInt32(sessionStorage.GetItem<string>("CompLoc").Split("_")[0]),
                        PageIndex = 1,
                        PageSize = 100
                    };
                    privilegeDataParam.privileges = new();
                }

                var res = await loginService.frameworkApiFacadePrivilege(privilegeDataParam, tkn);
                userPriv.Clear();

                if (res.isSuccess && res.Data != null && res.Data.privileges != null && res.Data.privileges.Any())
                {
                    foreach (var priv in res.Data.privileges)
                        userPriv.Add(priv.privilegeId);

                    sessionStorage.SetItem("PagePrivileges", userPriv);
                    loginService.activeUser.userPrivileges = userPriv;
                    sessionStorage.RemoveItem("ModuleId");
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            StateHasChanged();
        }
        private async Task GetCategoryMD()
        {
            CategoryCsv = string.Empty;

            var resp = await loginService.GetUserCategoryMD(loginService.activeUser.token);
            var items = resp?.Data?.Data;

            if (items != null && items.Count > 0)
            {
                var allowedIds = items
                    .Select(x => (x.CategoryId ?? string.Empty).Trim())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .ToHashSet();

                CategoryCsv = string.Join(",", allowedIds);

                // Map to full category list with IsActive flag
                UserCategories = AllCategories
                    .Select(c => new Category
                    {
                        CategoryId = c.CategoryId,
                        CategoryName = c.CategoryName,
                        IsActive = allowedIds.Contains(c.CategoryId)
                    })
                    .ToList();
            }

            StateHasChanged();
        }


        public class Category
        {
            public string CategoryId { get; set; }
            public string CategoryName { get; set; }
            public bool IsActive { get; set; } // based on GetCategoryMD
        }


        // ---------- Helpers ----------
        private static bool HasContent(fundReturnFilterValue f) =>
            !string.IsNullOrWhiteSpace(f.type) && !string.IsNullOrWhiteSpace(f.value);

        private static string SqlLikeEscape(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            // Escape single quote for SQL
            return input.Replace("'", "''");
        }

        /// <summary>
        /// Bangun klausa WHERE berdasarkan daftar filter.
        /// Hanya kolom yang diijinkan. Skip entri kosong.
        /// </summary>
        private string BuildWhereClause(List<fundReturnFilterValue> filters, bool isRepsysTab)
        {
            var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "StoreName", "CategoryName", "ItemNo", "Description"
            };
            string extraField = isRepsysTab ? "Planogram" : "RepsysItem";
            // Pemetaan nama UI -> kolom DB
            string ExtraTargetColumn = isRepsysTab ? "PlanogramItem" : "RepsysItem";

            var parts = new List<string>();

            foreach (var f in filters.Where(HasContent))
            {
                if (allowed.Contains(f.type))
                {
                    parts.Add($"{f.type} LIKE '%{SqlLikeEscape(f.value)}%'");
                }
                else if (f.type.Equals(extraField, StringComparison.OrdinalIgnoreCase))
                {
                    parts.Add($"{ExtraTargetColumn} LIKE '%{SqlLikeEscape(f.value)}%'");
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

            await PlanogramGetData(fuelStockPageActive, where);
            isLoading = false;
            StateHasChanged();
        }

        private async Task GetPageRepsys(int page)
        {
            fuelStockPageActive = page;
            isLoading = true;

            string where = isAdvancedFilterActive
                ? BuildWhereClause(advanceFilterRepsys, isRepsysTab: true)
                : string.Empty;

            await PlanogramRepsysGetData(fuelStockPageActive, where);
            isLoading = false;
            StateHasChanged();
        }

        // ---------- Filter actions Tab1 ----------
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

                await PlanogramGetData(fuelStockPageActive, where);
                await PlanogramGetDataTotalRow(where);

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

        private async Task resetFundReturnFilter()
        {
            try
            {
                isLoading = true;
                isAdvancedFilterActive = false;
                fuelStockPageActive = 1;

                await PlanogramGetData(1, "");
                await PlanogramGetDataTotalRow("");

                isLoading = false;
                advanceFilter.Clear();
                advanceFilter.Add(new());
                StateHasChanged();
            }
            catch (Exception ex)
            {
                isLoading = false;
                StateHasChanged();
                await AlertAsync($"Error : {ex.Message}");
            }
        }

        // ---------- Filter actions Tab2 ----------
        private async Task fundReturnAdvanceFilterRepsys()
        {
            try
            {
                var valid = advanceFilterRepsys.Any(HasContent);
                if (!valid)
                {
                    await AlertAsync("Please fill at least one filter.");
                    return;
                }

                isAdvancedFilterActive = true;
                isLoading = true;
                fuelStockPageActive = 1;

                string where = BuildWhereClause(advanceFilterRepsys, isRepsysTab: true);

                await PlanogramRepsysGetData(fuelStockPageActive, where);
                await PlanogramRepsysGetDataTotalRow(where);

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

        private async Task resetFundReturnFilterRepsys()
        {
            try
            {
                isLoading = true;
                isAdvancedFilterActive = false;
                fuelStockPageActive = 1;

                await PlanogramRepsysGetData(1, "");
                await PlanogramRepsysGetDataTotalRow("");

                isLoading = false;
                advanceFilterRepsys.Clear();
                advanceFilterRepsys.Add(new());
                StateHasChanged();
            }
            catch (Exception ex)
            {
                isLoading = false;
                StateHasChanged();
                await AlertAsync($"Error : {ex.Message}");
            }
        }

        // ---------- Data calls ----------
        private async Task PlanogramGetData(int PageNumber, string filter)
        {
            FileResult.Clear();

            var updateModel = new QueryModel<PlanogramData>
            {
                Data = new PlanogramData
                {
                    PageNumber = PageNumber,
                    Condition = filter,
                    CategoryId = CategoryCsv
                }
            };

            var data = await PlanogramServices.PlanogramGetData(loginService.activeUser.token, updateModel);
            if (data.Data != null)
                FileResult = data.Data;

            StateHasChanged();
        }

        private async Task PlanogramRepsysGetData(int PageNumber, string filter)
        {
            FileResultRepsys.Clear();

            var updateModel = new QueryModel<PlanogramData>
            {
                Data = new PlanogramData
                {
                    PageNumber = PageNumber,
                    Condition = filter,
                    CategoryId = CategoryCsv
                }
            };

            var data = await PlanogramServices.PlanogramRepsysGetData(loginService.activeUser.token, updateModel);
            if (data.Data != null)
                FileResultRepsys = data.Data;

            StateHasChanged();
        }

        private async Task PlanogramGetDataTotalRow(string filter)
        {
            try
            {
                var updateModel = new QueryModel<PlanogramData>
                {
                    Data = new PlanogramData
                    {
                        Condition = filter,
                        CategoryId = CategoryCsv

                    }
                };

                var restRow = await PlanogramServices.PlanogramGetDataTotalRow(token, updateModel);
                fuelStockNumberofPages = restRow.Data;
            }
            catch { /* log if needed */ }
            StateHasChanged();
        }

        private async Task PlanogramRepsysGetDataTotalRow(string filter)
        {
            try
            {
                var updateModel = new QueryModel<PlanogramData>
                {
                    Data = new PlanogramData
                    {
                        Condition = filter,
                        CategoryId = CategoryCsv
                    }
                };

                var restRow = await PlanogramServices.PlanogramRepsysGetDataTotalRow(token, updateModel);
                fuelStockNumberofPagesRepsys = restRow.Data;
            }
            catch { /* log if needed */ }
            StateHasChanged();
        }
        private async Task PlanogramCount()
        {
            var data = await PlanogramServices.PlanogramCount(loginService.activeUser.token);
            if (data.Data != null)
            {
                CountPlanogram = data.Data;

                // contoh mapping ke variabel string
                PlanogramTrue = CountPlanogram.FirstOrDefault()?.PlanogramTrueTotal.ToString() ?? "0";
                PlanogramFalse = CountPlanogram.FirstOrDefault()?.PlanogramFalseTotal.ToString() ?? "0";
            }

            StateHasChanged();
        }
        private async Task PlanogramRepsysCount()
        {
            var data = await PlanogramServices.PlanogramRepsysCount(loginService.activeUser.token);
            if (data.Data != null)
            {
                CountRepsys = data.Data;
                RepsysTrue = CountRepsys.FirstOrDefault()?.PlanogramRepsysTrueTotal.ToString() ?? "0";
                RepsysFalse = CountRepsys.FirstOrDefault()?.PlanogramRepsysFalseTotal.ToString() ?? "0";
            }

            StateHasChanged();
        }


        private async Task DownloadPlanogram()
        {
            CloseDownloadPlanogramModal();
            isLoading = true;
            await GetCategoryMD();
            alertMessage = null;

            try
            {
                int locationId = 0;
                _ = int.TryParse(loginService?.activeUser?.location, out locationId);


                var payload = new QueryModel<PlanogramDownload>
                {
                    Data = new PlanogramDownload
                    {
                        PlanogramDownloadData = new PlanogramParam
                        {
                            
                            ItemCategory = CategoryCsv
                        }
                    },
                    locationid = locationId
                };


                var resp = await PlanogramServices
                    .PlanogramDownload(payload, loginService.activeUser.token);


                using (var stream = new MemoryStream(resp.Data))
                {
                    // Setelah data diterima, matikan loading
                    isLoading = false;
                    StateHasChanged();

                    // Download file
                    await JSRuntime.InvokeVoidAsync(
                        "BlazorDownloadFile",
                        $"PlanogramReport ({DateTime.Now:yyyyMMdd_HHmmss}).xlsx",
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        stream.ToArray());
                }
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

        private async Task DownloadPlanogramRepsys()
        {
            CloseDownloadRepsysModal();
            isLoading = true;
            await GetCategoryMD();
            alertMessage = null;

            try
            {
                int locationId = 0;
                _ = int.TryParse(loginService?.activeUser?.location, out locationId);


                var payload = new QueryModel<PlanogramDownload>
                {
                    Data = new PlanogramDownload
                    {
                        PlanogramDownloadData = new PlanogramParam
                        {
                            ItemCategory = CategoryCsv
                        }
                    },
                    locationid = locationId
                };


                var resp = await PlanogramServices
                    .PlanogramRepsysDownload(payload, loginService.activeUser.token);


                using (var stream = new MemoryStream(resp.Data))
                {
                    // Setelah data diterima, matikan loading
                    isLoading = false;
                    StateHasChanged();

                    // Download file
                    await JSRuntime.InvokeVoidAsync(
                        "BlazorDownloadFile",
                        $"PlanogramRepsysReport ({DateTime.Now:yyyyMMdd_HHmmss}).xlsx",
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        stream.ToArray());
                }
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
        private async Task DownloadPlanogramCategory()
        {
            CloseDownloadPlanogramModal();
            isLoading = true;
            alertMessage = null;

            try
            {
                int locationId = 0;
                _ = int.TryParse(loginService?.activeUser?.location, out locationId);


                var payload = new QueryModel<PlanogramDownload>
                {
                    Data = new PlanogramDownload
                    {
                        PlanogramDownloadData = new PlanogramParam
                        {

                            ItemCategory = pilihKategori
                        }
                    },
                    locationid = locationId
                };

                var resp = await PlanogramServices
                    .PlanogramDownload(payload, loginService.activeUser.token);

                using (var stream = new MemoryStream(resp.Data))
                {
                    // Setelah data diterima, matikan loading
                    isLoading = false;
                    StateHasChanged();

                    // Download file
                    await JSRuntime.InvokeVoidAsync(
                        "BlazorDownloadFile",
                        $"PlanogramReport ({DateTime.Now:yyyyMMdd_HHmmss}).xlsx",
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        stream.ToArray());
                }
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

        private async Task DownloadPlanogramRepsysCategory()
        {
            CloseDownloadRepsysModal();
            isLoading = true;
            alertMessage = null;

            try
            {
                int locationId = 0;
                _ = int.TryParse(loginService?.activeUser?.location, out locationId);


                var payload = new QueryModel<PlanogramDownload>
                {
                    Data = new PlanogramDownload
                    {
                        PlanogramDownloadData = new PlanogramParam
                        {
                            ItemCategory = pilihKategori
                        }
                    },
                    locationid = locationId
                };


                var resp = await PlanogramServices
                    .PlanogramRepsysDownload(payload, loginService.activeUser.token);


                using (var stream = new MemoryStream(resp.Data))
                {
                    // Setelah data diterima, matikan loading
                    isLoading = false;
                    StateHasChanged();

                    // Download file
                    await JSRuntime.InvokeVoidAsync(
                        "BlazorDownloadFile",
                        $"PlanogramRepsysReport ({DateTime.Now:yyyyMMdd_HHmmss}).xlsx",
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        stream.ToArray());
                }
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
        private async Task PlanogramGetFailedFiles()
        {
            var updateModel = new QueryModel<PlanogramFailed>();
            var data = await PlanogramServices.PlanogramGetFailedFiles(loginService.activeUser.token,updateModel);
            if (data.Data != null)
            {
                FileResultFailedFiles = data.Data;
            }

            StateHasChanged();
        }

        private void OnCategoryChanged()
        {
            CategoryCsv = pilihKategori;
        }
    }
}
