using ClosedXML.Excel;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Client.Pages.Shrinkage;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.StockBalancing;
using System.Text.RegularExpressions;
using static SupplyChainApplication.Client.Pages.ProjectPlanning.ProjectTaskPages;
using static SupplyChainApplication.Client.Pages.PurchaseImportPages.Merchandise.UploadPI;

namespace SupplyChainApplication.Client.Pages.StockBalancing
{
    public partial class StockBalancingUploadStock : ComponentBase
    {

        private bool isLoading = false;
        private bool hasDuplicate = false;
        private decimal txtPercentage = 0;
        List<StockBalancingV2HeaderStore> Site = new();
        List<StockBalancingV2Param> OrderDay = new();
        StockBalancingV2Header RepsysDate = new();
        QueryModel<StockBalancingHeader> TotalRowDate = new()
        {
            Data = new StockBalancingHeader()
        };

        List<StockBalancingV2HeaderStore> ListSiteExcludeOver = new();
        List<StockBalancingV2HeaderStore> ListSiteExcludeMinus = new();
        List<StockBalancingV2Param> ListOrderDay = new();
        List<StockBalancingV2Item> ListItem = new();
        //List<StockBalancingData> GetDataList = new();
        string Filter { get; set; } = string.Empty;


        private Guid inputFileId = Guid.NewGuid();

        int Type = 1;

        string selectedSiteExcludeOver = string.Empty;
        string selectedSiteExcludeMinus = string.Empty;
        string selectedOrderDay = string.Empty;

        int TotalRowRepsys = 0;
        DateTime RecentDate;
        DateTime RecentDateNow = DateTime.Now;

        List<int> MasterType = new List<int> { 1, 2 };

        IJSObjectReference _jsModule;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ImportTrackingV2/DetailProformaInvoice.razor.js");
            await LoadData();

            var resp = await StockBalancing.StockBalancingGetRepsysTotalRowDate(loginService.activeUser.token, TotalRowDate);
            if (resp.isSuccess && resp.Data != null)
            {
                TotalRowRepsys = resp.Data.StockBalancingHeaderId;
                RecentDate = resp.Data.RepsysDate;
            }


            isLoading = false;
        }
            
        private async Task GetPriv()
        {
            try
            {
                if (!loginService.activeUser.userPrivileges.IsNullOrEmpty())
                {
                    loginService.activeUser.userPrivileges.Clear();
                }


                if (sessionStorage.ContainKey("PagePrivileges"))
                    sessionStorage.RemoveItem("PagePrivileges");

                string tkn = sessionStorage.GetItem<string>("token");

                if (sessionStorage.ContainKey("userName"))
                {
                    int moduleid = 0;
                    if (loginService.moduleList.Count != 0)
                    {
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/StockBalancingUploadStock")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/StockBalancingUploadStock")).moduleId);
                            }

                        }
                    }

                    privilegeDataParam.moduleId = moduleid;
                    privilegeDataParam.UserName = sessionStorage.GetItem<string>("userName");
                    privilegeDataParam.userLocationParam = new();
                    privilegeDataParam.userLocationParam.SessionId = sessionStorage.GetItem<string>("SessionId");
                    privilegeDataParam.userLocationParam.MacAddress = "";
                    privilegeDataParam.userLocationParam.IpClient = "";
                    privilegeDataParam.userLocationParam.ApplicationId = Convert.ToInt32(sessionStorage.GetItem<string>("AppV"));
                    privilegeDataParam.userLocationParam.LocationId = sessionStorage.GetItem<string>("CompLoc").Split("_")[1];
                    privilegeDataParam.userLocationParam.Name = sessionStorage.GetItem<string>("userName");
                    privilegeDataParam.userLocationParam.CompanyId = Convert.ToInt32(sessionStorage.GetItem<string>("CompLoc").Split("_")[0]);
                    privilegeDataParam.userLocationParam.PageIndex = 1;
                    privilegeDataParam.userLocationParam.PageSize = 100;
                    privilegeDataParam.privileges = new();
                }

                var res = await loginService.frameworkApiFacadePrivilege(privilegeDataParam, tkn);

                userPriv.Clear();

                if (res.isSuccess)
                {
                    if (res.Data.privileges.Any())
                    {
                        foreach (var priv in res.Data.privileges)
                        {
                            userPriv.Add(priv.privilegeId);
                        }
                    }

                    sessionStorage.SetItem("PagePrivileges", userPriv);

                    loginService.activeUser.userPrivileges = userPriv;
                    sessionStorage.RemoveItem("ModuleId");

                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();
        }

        private async Task LoadData()
        {
            Site.Clear();
            OrderDay.Clear();
            RepsysDate = new();

            ClearAll();

            QueryModel<string> tmpSite = new();
            tmpSite.Data = string.Empty;

            var data = await StockBalancing.StockBalancingGetUISiteRepsys(loginService.activeUser.token, tmpSite);
            if (data.Data != null)
            {
                Site = data.Data;
            }

            QueryModel<string> tmpOrdDay = new();
            tmpOrdDay.Data = string.Empty;

            var dataOrd = await StockBalancing.StockBalancingGetUIOrderDayRepsys(loginService.activeUser.token, tmpOrdDay);
            if (dataOrd.Data != null)
            {
                OrderDay = dataOrd.Data;
            }

            QueryModel<string> tmpDateRepsys = new();
            tmpDateRepsys.Data = string.Empty;

            var DateRepsys = await StockBalancing.StockBalancingGetUIDateRepsys(loginService.activeUser.token, tmpDateRepsys);
            if (DateRepsys.Data != null)
            {
                RepsysDate = DateRepsys.Data;
            }

            StateHasChanged();
        }

        private void ClearDataExcludeOver()
        {
            //SupplierName = string.Empty;
            //SupplierId = string.Empty;
            //ItemNo = string.Empty;
            //ItemName = string.Empty;
            //Site = string.Empty;
            //UOM = string.Empty;
            selectedSiteExcludeOver = "";
            ListSiteExcludeOver.Clear();


            //inputFileId = Guid.NewGuid();
            Type = 1;
            StateHasChanged();
        }

        private void addSiteExludeOver()
        {
            var selectedOption = Site.FirstOrDefault(proc => proc.FromSiteId == selectedSiteExcludeOver);
            if (selectedOption != null)
            {
                StockBalancingV2HeaderStore newData = new StockBalancingV2HeaderStore();
                newData.FromSiteId = selectedOption.FromSiteId;
                newData.FromSiteName = selectedOption.FromSiteName;

                ListSiteExcludeOver.Add(

                    newData

                );

                ListSiteExcludeOver.AddRange(new[]
                {
                    new StockBalancingV2HeaderStore { FromSiteId = "13002", FromSiteName = "MITRA10 PAL88 BANJARMASIN" },
                    new StockBalancingV2HeaderStore { FromSiteId = "50000", FromSiteName = "MITRA10 GATOT SUBROTO" },
                    new StockBalancingV2HeaderStore { FromSiteId = "13004", FromSiteName = "MITRA10 SAMARINDA" },
                    new StockBalancingV2HeaderStore { FromSiteId = "30000", FromSiteName = "MITRA10 MEDAN" },
                    new StockBalancingV2HeaderStore { FromSiteId = "30005", FromSiteName = "MITRA10 PEKAN BARU" },
                    new StockBalancingV2HeaderStore { FromSiteId = "20000", FromSiteName = "MITRA10 BATAM" },
                    new StockBalancingV2HeaderStore { FromSiteId = "11002", FromSiteName = "MITRA10 KENDARI" },
                    new StockBalancingV2HeaderStore { FromSiteId = "60005", FromSiteName = "MITRA10 JBC JAMBI" },
                    new StockBalancingV2HeaderStore { FromSiteId = "11000", FromSiteName = "MITRA10 TALLASA CITY MAKASSAR" },
                    new StockBalancingV2HeaderStore { FromSiteId = "12000", FromSiteName = "MITRA10 MATARAM" },
                    new StockBalancingV2HeaderStore { FromSiteId = "13000", FromSiteName = "MITRA10 BALIKPAPAN BARU" },
                    new StockBalancingV2HeaderStore { FromSiteId = "50001", FromSiteName = "MITRA10 BYPASS NGURAH RAI" }
                });

                ListSiteExcludeOver = ListSiteExcludeOver
                        .DistinctBy(x => x.FromSiteId)
                        .ToList();
            }
        }

        private void deleteSiteExludeOver(StockBalancingV2HeaderStore data)
        {
            ListSiteExcludeOver.Remove(data);
        }

        public async Task OnInputFileChangeExludeOver(InputFileChangeEventArgs e)
        {
            isLoading = true;

            ListSiteExcludeOver.Clear();
            try
            {
                if (e.File != null && e.File.Size > 5242880)
                {
                    ListSiteExcludeOver.Clear();
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Maximum File Size 5Mb !");
                }
                else
                {
                    Regex regex = new Regex(".+\\.xlsx", RegexOptions.Compiled);
                    if (!regex.IsMatch(e.File.Name))
                    {
                        ListSiteExcludeOver.Clear();
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Only Excel File !");
                    }
                    else
                    {
                        await SplitExcelExludeOver(e.File);

                    }

                }

            }
            catch (Exception ex)
            {
                ListSiteExcludeOver.Clear();
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task SplitExcelExludeOver(IBrowserFile file)
        {
            int tmpVal = 1;
            try
            {
                var buffer = new byte[file.Size];
                await file.OpenReadStream().ReadAsync(buffer);

                using (var ms = new MemoryStream(buffer))
                {
                    var loadOptions = new ClosedXML.Excel.LoadOptions
                    {
                        GraphicEngine = NoGraphicsEngine.Instance
                    };

                    using (var workbook = new XLWorkbook(ms, loadOptions))
                    {
                        var worksheet = workbook.Worksheet(1);
                        while (true)
                        {
                            tmpVal++;

                            //StockBalancingV2HeaderStore tmp = new();

                            if (worksheet.Cell("A" + tmpVal).Value.ToString() != "")
                            {
                                var dataTemp = Site.FirstOrDefault(proc => proc.FromSiteId == worksheet.Cell("A" + tmpVal).Value.ToString());

                                if (dataTemp != null)
                                {
                                    StockBalancingV2HeaderStore newData = new StockBalancingV2HeaderStore();
                                    newData.FromSiteId = dataTemp.FromSiteId;
                                    newData.FromSiteName = dataTemp.FromSiteName;

                                    ListSiteExcludeOver.Add(

                                        newData

                                    );

                                    ListSiteExcludeOver.AddRange(new[]
                                    {
                                        new StockBalancingV2HeaderStore { FromSiteId = "13002", FromSiteName = "MITRA10 PAL88 BANJARMASIN" },
                                        new StockBalancingV2HeaderStore { FromSiteId = "50000", FromSiteName = "MITRA10 GATOT SUBROTO" },
                                        new StockBalancingV2HeaderStore { FromSiteId = "13004", FromSiteName = "MITRA10 SAMARINDA" },
                                        new StockBalancingV2HeaderStore { FromSiteId = "30000", FromSiteName = "MITRA10 MEDAN" },
                                        new StockBalancingV2HeaderStore { FromSiteId = "30005", FromSiteName = "MITRA10 PEKAN BARU" },
                                        new StockBalancingV2HeaderStore { FromSiteId = "20000", FromSiteName = "MITRA10 BATAM" },
                                        new StockBalancingV2HeaderStore { FromSiteId = "11002", FromSiteName = "MITRA10 KENDARI" },
                                        new StockBalancingV2HeaderStore { FromSiteId = "60005", FromSiteName = "MITRA10 JBC JAMBI" },
                                        new StockBalancingV2HeaderStore { FromSiteId = "11000", FromSiteName = "MITRA10 TALLASA CITY MAKASSAR" },
                                        new StockBalancingV2HeaderStore { FromSiteId = "12000", FromSiteName = "MITRA10 MATARAM" },
                                        new StockBalancingV2HeaderStore { FromSiteId = "13000", FromSiteName = "MITRA10 BALIKPAPAN BARU" },
                                        new StockBalancingV2HeaderStore { FromSiteId = "50001", FromSiteName = "MITRA10 BYPASS NGURAH RAI" }
                                    });

                                }
                            }
                            else
                            {
                                break;
                            }
                        }
                    }


                    ListSiteExcludeOver = ListSiteExcludeOver
                            .DistinctBy(x => x.FromSiteId)
                            .ToList();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                throw;
            }
        }

        private void ClearDataExcludeMinus()
        {
            //SupplierName = string.Empty;
            //SupplierId = string.Empty;
            //ItemNo = string.Empty;
            //ItemName = string.Empty;
            //Site = string.Empty;
            //UOM = string.Empty;
            selectedSiteExcludeMinus = "";
            ListSiteExcludeMinus.Clear();
            //inputFileId = Guid.NewGuid();
            Type = 1;
            StateHasChanged();
        }

        private void addSiteExludeMinus()
        {
            var selectedOption = Site.FirstOrDefault(proc => proc.FromSiteId == selectedSiteExcludeMinus);
            if (selectedOption != null)
            {
                StockBalancingV2HeaderStore newData = new StockBalancingV2HeaderStore();
                newData.FromSiteId = selectedOption.FromSiteId;
                newData.FromSiteName = selectedOption.FromSiteName;

                ListSiteExcludeMinus.Add(

                    newData

                );
            }
        }

        private void deleteSiteExludeMinus(StockBalancingV2HeaderStore data)
        {
            ListSiteExcludeMinus.Remove(data);
        }

        public async Task OnInputFileChangeExludeMinus(InputFileChangeEventArgs e)
        {
            isLoading = true;

            ListSiteExcludeMinus.Clear();
            try
            {
                if (e.File != null && e.File.Size > 5242880)
                {
                    ListSiteExcludeMinus.Clear();
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Maximum File Size 5Mb !");
                }
                else
                {
                    Regex regex = new Regex(".+\\.xlsx", RegexOptions.Compiled);
                    if (!regex.IsMatch(e.File.Name))
                    {
                        ListSiteExcludeMinus.Clear();
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Only Excel File !");
                    }
                    else
                    {
                        await SplitExcelExludeMinus(e.File);

                    }

                }

            }
            catch (Exception ex)
            {
                ListSiteExcludeOver.Clear();
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task SplitExcelExludeMinus(IBrowserFile file)
        {
            int tmpVal = 1;
            try
            {
                var buffer = new byte[file.Size];
                await file.OpenReadStream().ReadAsync(buffer);

                using (var ms = new MemoryStream(buffer))
                {
                    var loadOptions = new ClosedXML.Excel.LoadOptions
                    {
                        GraphicEngine = NoGraphicsEngine.Instance
                    };

                    using (var workbook = new XLWorkbook(ms, loadOptions))
                    {
                        var worksheet = workbook.Worksheet(1);
                        while (true)
                        {
                            tmpVal++;

                           // StockBalancingData tmp = new();

                            if (worksheet.Cell("A" + tmpVal).Value.ToString() != "")
                            {
                                var dataTemp = Site.FirstOrDefault(proc => proc.FromSiteId == worksheet.Cell("A" + tmpVal).Value.ToString());

                                if (dataTemp != null)
                                {
                                    StockBalancingV2HeaderStore newData = new StockBalancingV2HeaderStore();
                                    newData.FromSiteId = dataTemp.FromSiteId;
                                    newData.FromSiteName = dataTemp.FromSiteName;

                                    ListSiteExcludeMinus.Add(

                                        newData

                                    );
                                }
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                throw;
            }
        }


        private void ClearDataOrderDay()
        {
            //SupplierName = string.Empty;
            //SupplierId = string.Empty;
            //ItemNo = string.Empty;
            //ItemName = string.Empty;
            //Site = string.Empty;
            //UOM = string.Empty;
            selectedOrderDay = "";
            ListOrderDay.Clear();
            //inputFileId = Guid.NewGuid();

            StateHasChanged();
        }

        private void addOrderDay()
        {
            var selectedOption = OrderDay.FirstOrDefault(proc => proc.OrderDay == selectedOrderDay);
            if (selectedOption != null)
            {
                StockBalancingV2Param newData = new StockBalancingV2Param();
                newData.OrderDay = selectedOption.OrderDay;

                ListOrderDay.Add(

                    newData

                );
            }
        }

        private void deleteOrderDay(StockBalancingV2Param data)
        {
            ListOrderDay.Remove(data);
        }

        private void ClearDataItem()
        {
            //SupplierName = string.Empty;
            //SupplierId = string.Empty;
            //ItemNo = string.Empty;
            //ItemName = string.Empty;
            //Site = string.Empty;
            //UOM = string.Empty;

            ListItem.Clear();
            //inputFileId = Guid.NewGuid();
            StateHasChanged();
        }

        private void deleteItem(StockBalancingV2Item data)
        {
            ListItem.Remove(data);
        }

        public async Task OnInputFileChangeItem(InputFileChangeEventArgs e)
        {
            isLoading = true;

            ListItem.Clear();
            try
            {
                if (e.File != null && e.File.Size > 5242880)
                {
                    ListItem.Clear();
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Maximum File Size 5Mb !");
                }
                else
                {
                    Regex regex = new Regex(".+\\.xlsx", RegexOptions.Compiled);
                    if (!regex.IsMatch(e.File.Name))
                    {
                        ListItem.Clear();
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Only Excel File !");
                    }
                    else
                    {
                        await SplitExcelItem(e.File);

                    }

                }

            }
            catch (Exception ex)
            {
                ListItem.Clear();
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task SplitExcelItem(IBrowserFile file)
        {
            int row = 1;
            hasDuplicate = false;
            ListItem.Clear();

            var itemNoCounter = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            try
            {
                await using var stream = file.OpenReadStream(maxAllowedSize: 5 * 1024 * 1024); // 5MB
                using var ms = new MemoryStream();
                await stream.CopyToAsync(ms);
                ms.Position = 0;

                var loadOptions = new ClosedXML.Excel.LoadOptions
                {
                    GraphicEngine = NoGraphicsEngine.Instance
                };

                using var workbook = new XLWorkbook(ms, loadOptions);
                var worksheet = workbook.Worksheet(1);

                while (true)
                {
                    row++;

                    var itemNo = worksheet.Cell($"A{row}").GetString().Trim();
                    if (string.IsNullOrEmpty(itemNo))
                        break;

                    if (itemNoCounter.ContainsKey(itemNo))
                    {
                        itemNoCounter[itemNo]++;
                        hasDuplicate = true;
                    }
                    else
                    {
                        itemNoCounter[itemNo] = 1;
                    }

                    ListItem.Add(new StockBalancingV2Item
                    {
                        ItemNo = itemNo,
                        ItemName = worksheet.Cell($"B{row}").GetString(),
                        UOM = worksheet.Cell($"C{row}").GetString()
                    });
                }

                if (hasDuplicate)
                {
                    var dupList = itemNoCounter.Where(x => x.Value > 1).Select(x => x.Key).Take(10);
                    await _jsModule.InvokeVoidAsync(
                        "showAlert",
                        $"Terdapat Item Duplikat: {string.Join(", ", dupList)}"
                    );
                }
            }
            catch (Exception ex)
            {
                await _jsModule.InvokeVoidAsync("showAlert", $"Gagal baca file: {ex.Message}");
            }
        }
        //private async Task SplitExcelItem(IBrowserFile file)
        //{
        //    int row = 1;
        //    bool hasDuplicate = false;

        //    try
        //    {
        //        ListItem.Clear();

        //        var buffer = new byte[file.Size];
        //        await file.OpenReadStream().ReadAsync(buffer);

        //        using var ms = new MemoryStream(buffer);

        //        var loadOptions = new ClosedXML.Excel.LoadOptions
        //        {
        //            GraphicEngine = NoGraphicsEngine.Instance
        //        };

        //        using var workbook = new XLWorkbook(ms, loadOptions);
        //        var worksheet = workbook.Worksheet(1);

        //        while (true)
        //        {
        //            row++;

        //            var itemNo = worksheet.Cell($"A{row}").GetString().Trim();
        //            if (string.IsNullOrEmpty(itemNo))
        //                break;

        //            if (ListItem.Any(x =>
        //                string.Equals(x.ItemNo?.Trim(), itemNo, StringComparison.OrdinalIgnoreCase)))
        //            {
        //                hasDuplicate = true;
        //            }

        //            ListItem.Add(new StockBalancingV2Item
        //            {
        //                ItemNo = itemNo,
        //                ItemName = worksheet.Cell($"B{row}").GetString(),
        //                UOM = worksheet.Cell($"C{row}").GetString()
        //            });
        //        }

        //        if (hasDuplicate)
        //        {
        //            await _jsModule.InvokeAsync<IJSObjectReference>(
        //                "showAlert",
        //                "Terdapat Item Duplikat"
        //            );
        //        }
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}

        bool IsDuplicateItem(string itemNo)
        {
            return ListItem.Count(x =>
                string.Equals(x.ItemNo?.Trim(), itemNo?.Trim(), StringComparison.OrdinalIgnoreCase)
            ) > 1;
        }

        private async Task GetData()
        {
            try
            {
                isLoading = true;
                if (RecentDate.ToString("dd-MM-yyyy") == RecentDateNow.ToString("dd-MM-yyyy") && TotalRowRepsys >= 400000)
                {
                        //GetDataList.Clear();

                        var siteExcludeOver = string.Join(",", ListSiteExcludeOver.Select(x => x.FromSiteId).Distinct().Where(x => !string.IsNullOrWhiteSpace(x)));
                        var siteExcludeMinus = string.Join(",", ListSiteExcludeMinus.Select(x => x.FromSiteId).Distinct().Where(x => !string.IsNullOrWhiteSpace(x)));
                        var OrderDayData = string.Join(",", ListOrderDay.Select(x => x.OrderDay).Distinct().Where(x => !string.IsNullOrWhiteSpace(x)));

                        QueryModel<StockBalancingV2Param> tmpSite = new();
                        tmpSite.Data = new StockBalancingV2Param();
                        tmpSite.Data.Percentage = ConvertPercentToDecimal(txtPercentage);
                        tmpSite.Data.SiteExcOver = siteExcludeOver;
                        tmpSite.Data.SiteExcMinus = siteExcludeMinus;
                        tmpSite.Data.OrderDay = OrderDayData;
                        tmpSite.Data.StockBalancingV2Item = ListItem;
                        tmpSite.userEmail = loginService.activeUser.userName;


                        var data = await StockBalancing.StockBalancingV2InsertData(loginService.activeUser.token, tmpSite);
                        if (data.isSuccess == true)
                        {
                            navigate.NavigateTo($"/StockBalancingData");
                        }
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Total Row Repsys harus lebih besar dari 400.000 dan Recent Date harus sama dengan tanggal hari ini");
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private void ClearAll()
        {
            txtPercentage = 0;
            ClearDataItem();
            ClearDataOrderDay();
            ClearDataExcludeMinus();
            ClearDataExcludeOver();

            ListSiteExcludeOver.AddRange(new[]
           {
                new StockBalancingV2HeaderStore { FromSiteId = "13002", FromSiteName = "MITRA10 PAL88 BANJARMASIN" },
                new StockBalancingV2HeaderStore { FromSiteId = "50000", FromSiteName = "MITRA10 GATOT SUBROTO" },
                new StockBalancingV2HeaderStore { FromSiteId = "13004", FromSiteName = "MITRA10 SAMARINDA" },
                new StockBalancingV2HeaderStore { FromSiteId = "30000", FromSiteName = "MITRA10 MEDAN" },
                new StockBalancingV2HeaderStore { FromSiteId = "30005", FromSiteName = "MITRA10 PEKAN BARU" },
                new StockBalancingV2HeaderStore { FromSiteId = "20000", FromSiteName = "MITRA10 BATAM" },
                new StockBalancingV2HeaderStore { FromSiteId = "11002", FromSiteName = "MITRA10 KENDARI" },
                new StockBalancingV2HeaderStore { FromSiteId = "60005", FromSiteName = "MITRA10 JBC JAMBI" },
                new StockBalancingV2HeaderStore { FromSiteId = "11000", FromSiteName = "MITRA10 TALLASA CITY MAKASSAR" },
                new StockBalancingV2HeaderStore { FromSiteId = "12000", FromSiteName = "MITRA10 MATARAM" },
                new StockBalancingV2HeaderStore { FromSiteId = "13000", FromSiteName = "MITRA10 BALIKPAPAN BARU" },
                new StockBalancingV2HeaderStore { FromSiteId = "50001", FromSiteName = "MITRA10 BYPASS NGURAH RAI" }
            });

            //GetDataList.Clear();
        }

        public bool IsVisible(StockBalancingV2HeaderStore item)
        {
            //if (string.IsNullOrEmpty(Filter))
            //    return true;

            //if (item.ItemNo.ToString().Contains(Filter, StringComparison.OrdinalIgnoreCase))
            //    return true;

            //if (item.ItemNo.ToString().StartsWith(Filter) || item.ItemNo.ToString().StartsWith(Filter))
            //    return true;

            //if (item.ItemName.ToString().Contains(Filter, StringComparison.OrdinalIgnoreCase))
            //    return true;

            //if (item.ItemName.ToString().StartsWith(Filter) || item.ItemName.ToString().StartsWith(Filter))
            //    return true;

            //if (item.FromSiteName.ToString().Contains(Filter, StringComparison.OrdinalIgnoreCase))
            //    return true;

            //if (item.FromSiteName.ToString().StartsWith(Filter) || item.FromSiteName.ToString().StartsWith(Filter))
            //    return true;

            //if (item.ToSiteName.ToString().Contains(Filter, StringComparison.OrdinalIgnoreCase))
            //    return true;

            //if (item.ToSiteName.ToString().StartsWith(Filter) || item.ToSiteName.ToString().StartsWith(Filter))
            //    return true;



            return false;
        }

        private async Task DownloadTemplateItemAsync()
        {
            isLoading = true;
            try
            {
                QueryModel<string> tmp = new QueryModel<string>();
                tmp.Data = string.Empty;

                var data = await StockBalancing.StockBalancingTemplateItem(loginService.activeUser.token, tmp);
                if (data.Data != null)
                {
                    var contentType = new MemoryStream(data.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);
                    string filename = "TemplateItem" + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                    await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
                }
                else
                {
                    data.ErrorMessage.ToString();
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task DownloadTemplateSiteAsync()
        {
            isLoading = true;
            try
            {
                QueryModel<string> tmp = new QueryModel<string>();
                tmp.Data = string.Empty;

                var data = await StockBalancing.StockBalancingTemplateSite(loginService.activeUser.token, tmp);
                if (data.Data != null)
                {
                    var contentType = new MemoryStream(data.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);
                    string filename = "TemplateSite" + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                    await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
                }
                else
                {
                    data.ErrorMessage.ToString();
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private decimal ConvertPercentToDecimal(decimal percent)
        {
            return percent / 100m;
        }

    }
}
