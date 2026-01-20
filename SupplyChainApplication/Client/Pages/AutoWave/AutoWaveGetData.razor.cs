using AntDesign;
using ClosedXML.Excel;
using ClosedXML.Excel.Drawings;
using ClosedXML.Graphics;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using OneOf.Types;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.AutoWave;
using SupplyChainApplication.Shared.MainModel.Login;

namespace SupplyChainApplication.Client.Pages.AutoWave
{
    public partial class AutoWaveGetData : ComponentBase
    {
        private bool isLoading = false;

        string selectedSite = "All";
        string selectedTypeTR = "All";
        string selectedCategory = "All";
        string selectedItemNo = string.Empty;
        private bool isModalVisible = false;
        private bool isConfirmButtonClicked = false;
        int TypeOpt = 1;
        List<int> MasterType = new List<int> { 1, 2 };
        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();
        string WaveTypeData = string.Empty;
        private List<AutoWaveMasterWave> AutoWaveMasterWave = new();
        private Guid inputFileId = Guid.NewGuid();

        int TypeSplit = 1;

        int statusProcess = 0;

        private AutoWaveData UploadAutowaveData = new();

        private class Site
        {
            public string SiteCode { get; set; } = string.Empty;
            public string SiteName { get; set; } = string.Empty;

        }
        private class TRType
        {
            public string TypeTR { get; set; } = string.Empty;

        }

        private class Category
        {
            public string CategoryType { get; set; } = string.Empty;

        }

        private class Item
        {
            public string ItemCode { get; set; } = string.Empty;
            public string ItemName { get; set; } = string.Empty;
        }

        List<Category> CategoryType = new List<Category>();
        List<TRType> trTypes = new List<TRType>();

        List<Category> ListCategory = new();
        List<Site> ListSite = new();
        List<TRType> ListTRType = new();
        List<Item> ListItem = new();
        IJSObjectReference _jsModule;

        internal class NoGraphicsEngine : IXLGraphicEngine
        {
            private NoGraphicsEngine() { }
            public static NoGraphicsEngine Instance { get; } = new();
            public double GetDescent(IXLFontBase font, double dpiY) => default;
            public GlyphBox GetGlyphBox(ReadOnlySpan<int> graphemeCluster, IXLFontBase font, Dpi dpi) => default;
            public double GetMaxDigitWidth(IXLFontBase font, double dpiX) => default;
            public XLPictureInfo GetPictureInfo(Stream imageStream, XLPictureFormat expectedFormat) => default;
            public double GetTextHeight(IXLFontBase font, double dpiY) => default;
            public double GetTextWidth(string text, IXLFontBase font, double dpiX) => default;

        }

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/CrossDock/KoliDetailInbond.razor.js");
            LoadTrType();
            LoadCategory();
            await LoadWaveMaster();
            isLoading = false;
            StateHasChanged();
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/AutoWaveGetData")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/AutoWaveGetData")).moduleId);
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
                //alertMessage = ex.Message.ToString();
            }
            StateHasChanged();
        }


        private void LoadCategory()
        {
            CategoryType.Clear();
            CategoryType.AddRange(new List<Category>
            {
                new Category { CategoryType = "APPLIANCES" },
                new Category { CategoryType = "BATHROOM" },
                new Category { CategoryType = "BUILDING MATERIAL" },
                new Category { CategoryType = "DOORS AND WINDOWS" },
                new Category { CategoryType = "ELECTRICAL AND LIGHTING" },
                new Category { CategoryType = "FLOORING AND WALL" },
                new Category { CategoryType = "HARDWARE" },
                new Category { CategoryType = "HOUSEWARE & HOBBIES" },
                new Category { CategoryType = "KITCHEN" },
                new Category { CategoryType = "PAINT AND SUNDRIES" },
                new Category { CategoryType = "PLUMBING" },
                new Category { CategoryType = "TOOLS" }
            });
        }

        private void LoadTrType()
        {
            trTypes.Clear();
            trTypes.AddRange(new List<TRType>
            {
                new TRType { TypeTR = "Kirim Langsung" },
                new TRType { TypeTR = "STOCK" },
                new TRType { TypeTR = "TERJUAL" },
                new TRType { TypeTR = "" }
            });
        }

        private void addSite()
        {
            if (selectedSite == "All")
            {
                ListSite.Clear();
            }
            else
            {
                var selectedOption = loginService.locationsList.FirstOrDefault(proc => proc.locationId == selectedSite);
                if (selectedOption != null)
                {
                    Site tmp = new();
                    tmp.SiteCode = selectedOption.locationId;
                    tmp.SiteName = selectedOption.locationName;

                    ListSite.Add(tmp);

                    ListSite = ListSite.DistinctBy(x => x.SiteCode).ToList();
                }
            }
        }

        private void deleteSite(Site data)
        {
            ListSite.Remove(data);
        }

        private void addTypeTR()
        {
            if (selectedTypeTR == "All")
            {
                ListTRType.Clear();
            }
            else
            {
                var selectedOption = trTypes.FirstOrDefault(proc => proc.TypeTR == selectedTypeTR);
                if (selectedOption != null)
                {
                    TRType tmp = new();
                    tmp.TypeTR = selectedOption.TypeTR;

                    ListTRType.Add(tmp);

                    ListTRType = ListTRType.DistinctBy(x => x.TypeTR).ToList();
                }
            }
        }

        private void deleteTypeTR(TRType data)
        {
            ListTRType.Remove(data);
        }


        private async Task LoadWaveMaster()
        {
            try
            {
                QueryModel<AutoWaveHeader> Tmp = new();
                Tmp.Data = new();
                Tmp.Data.LocationCode = loginService.activeUser?.location;

                var valData = await AutoWaveServices.waveMasters(loginService.activeUser.token, Tmp);

                if (valData.Data.Count() != 0)
                {
                    AutoWaveMasterWave = valData.Data;
                    WaveTypeData = valData.Data.OrderBy(x => x.WaveName).FirstOrDefault()?.WaveName ?? string.Empty;
                }

            }
            catch (Exception ex)
            {
                await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", ex.Message.ToString());
            }
        }

        private async Task addItem()
        {
            isLoading = true;

            try
            {      
                var item = new SupplyChainApplication.Shared.MainModel.Piditi.ItemModel
                {
                    ItemNo = selectedItemNo

                };

                QueryModel<SupplyChainApplication.Shared.MainModel.Piditi.ItemModel> TmpvalItem = new();
                TmpvalItem.Data = new();
                TmpvalItem.Data = item;
                TmpvalItem.locationid = Convert.ToInt32(loginService.activeUser?.location);

                var searchResults = await PiditiService.GetItemByItemNoMasterItem(TmpvalItem, loginService.activeUser.token);


                if (searchResults.isSuccess && searchResults.Data != null)
                {
                    Item tmp = new();
                    tmp.ItemCode = searchResults.Data.FirstOrDefault()?.ItemNo ?? string.Empty;
                    tmp.ItemName = searchResults.Data.FirstOrDefault()?.ItemName ?? string.Empty;

                    ListItem.Add(tmp);

                    ListItem = ListItem.DistinctBy(x => x.ItemCode).ToList();
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "No Data Item..!");
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            selectedItemNo = string.Empty;
            isLoading = false;
        }

        private void deleteItem(Item data)
        {
            ListItem.Remove(data);
        }

        private void addCategory()
        {
            if (selectedCategory == "All")
            {
                ListCategory.Clear();
            }
            else
            {
                var selectedOption = CategoryType.FirstOrDefault(proc => proc.CategoryType == selectedCategory);
                if (selectedOption != null)
                {
                    Category tmp = new();
                    tmp.CategoryType = selectedOption.CategoryType;

                    ListCategory.Add(tmp);

                    ListCategory = ListCategory.DistinctBy(x => x.CategoryType).ToList();
                }
            }
        }

        private void deleteCategory(Category data)
        {
            ListCategory.Remove(data);
        }

        private async Task HandleUserChoiceAsync(bool choice)
        {
            try
            {
                if (choice == true && isConfirmButtonClicked == true)
                {
                    if (statusProcess == 1)
                    {
                        await Confirm();
                    }

                    if (statusProcess == 2)
                    {
                        await ConfirmUpload();
                    }

                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            statusProcess = 0;
            isModalVisible = false;
            StateHasChanged();

        }

        private void ConfirmAsync(int status)
        {
            try
            {
                isConfirmButtonClicked = true;
                isModalVisible = true;
                statusProcess = status;
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();

        }

        private async Task Confirm()
        {
            isLoading = true;

            try
            {
                AutoWaveHeader Header = new();
                List<AutoWaveHeaderFilter> FilterData = new();
                List<AutoWaveHeaderFilter> SiteData = new();


                Header.LocationCode = loginService.activeUser?.location ?? string.Empty;
                Header.LocationName = loginService.locationsList.Where(x => x.locationId == loginService.activeUser?.location ).FirstOrDefault()?.locationName ?? string.Empty;

                if (ListTRType.Any())
                {
                    foreach (var data in ListTRType)
                    {
                        AutoWaveHeaderFilter tmp = new();
                        tmp.AutoWaveFilterId = Guid.NewGuid().ToString();
                        tmp.FilterType = "TR_TYPE";
                        tmp.FilterValue = data.TypeTR;

                        FilterData.Add(tmp);

                    }
                }

                if (ListSite.Any())
                {
                    foreach (var data in ListSite)
                    {
                        AutoWaveHeaderFilter tmp = new();
                        tmp.AutoWaveFilterId = Guid.NewGuid().ToString();
                        tmp.FilterType = "TO_SITE_ID";
                        tmp.FilterValue = data.SiteCode;

                        FilterData.Add(tmp);

                    }
                }

                if (ListCategory.Any())
                {
                    foreach (var data in ListCategory)
                    {
                        AutoWaveHeaderFilter tmp = new();
                        tmp.AutoWaveFilterId = Guid.NewGuid().ToString();
                        tmp.FilterType = "CATEGORY_NAME";
                        tmp.FilterValue = data.CategoryType;

                        FilterData.Add(tmp);
                    }
                }

                if (TypeSplit == 1 || TypeSplit == 3)
                {
                    if (ListItem.Any())
                    {
                        foreach (var data in ListItem)
                        {
                            AutoWaveHeaderFilter tmp = new();
                            tmp.AutoWaveFilterId = Guid.NewGuid().ToString();
                            tmp.FilterType = "ITEM_NO";
                            tmp.FilterValue = data.ItemCode;

                            FilterData.Add(tmp);
                        }
                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Item is null..!");
                        return;
                    }
                }


                if (FilterData.Count() != 0)
                {
                    QueryModel<AutoWaveData> AutoWaveData = new QueryModel<AutoWaveData>();
                    AutoWaveData.Data = new AutoWaveData();
                    AutoWaveData.Data.AutoWaveHeader = Header;
                    AutoWaveData.Data.AutoWaveHeaderFilter = FilterData;
                    AutoWaveData.Data.AutoWaveHeader.Type = TypeSplit;
                    AutoWaveData.Data.AutoWaveHeader.WaveType = WaveTypeData;
                    AutoWaveData.userEmail = loginService.activeUser.userName;


                    var result = await AutoWaveServices.GetAutoWaveTROts(loginService.activeUser.token, AutoWaveData);
                    if (result.isSuccess == true)
                    {
                        navigate.NavigateTo($"/AutoWaveOutstanding");
                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "No Data..!");
                    }
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "No Filter Data");
                }

       

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            isLoading = false;
            StateHasChanged();
        }

        private async Task ConfirmUpload()
        {
            if (UploadAutowaveData.AutoWaveHeader != null && UploadAutowaveData.AutoWaveDetail.Count() != 0)
            {
                QueryModel<AutoWaveData> AutoWaveData = new QueryModel<AutoWaveData>();
                AutoWaveData.Data = new AutoWaveData();
                AutoWaveData.Data.AutoWaveHeader = UploadAutowaveData.AutoWaveHeader;
                AutoWaveData.Data.AutoWaveDetail = UploadAutowaveData.AutoWaveDetail;
                AutoWaveData.Data.AutoWaveDetailSplit = UploadAutowaveData.AutoWaveDetailSplit;
                AutoWaveData.userEmail = loginService.activeUser.userName;


                var result = await AutoWaveServices.InsertAutoWaveData(loginService.activeUser.token, AutoWaveData);
                if (result.isSuccess == true)
                {
                    navigate.NavigateTo($"/AutoWaveOutstanding");
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
                }
            }
            else
            {
                await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data Null..!");
            }
        }

        private void ClearData()
        {
            ListSite.Clear();
            ListTRType.Clear();
            ListItem.Clear();
            ListCategory.Clear();

            selectedSite = "All";
            selectedTypeTR = "All";
            selectedCategory = "All";
            selectedItemNo = string.Empty;

            StateHasChanged();
        }

        private void ClearDataUpload()
        {
            UploadAutowaveData = new();
            inputFileId = Guid.NewGuid();

            StateHasChanged();
        }

        private void OnChooseChanged(ChangeEventArgs e)
        {
            TypeOpt = int.Parse(e.Value!.ToString()!);

            ClearData();
            ClearDataUpload();
            StateHasChanged();
        }


        private void OnProcessChanged(ChangeEventArgs e)
        {
            TypeSplit = int.Parse(e.Value!.ToString()!);

            ClearData();
            ClearDataUpload();
            StateHasChanged();
        }


        public async Task OnInputFileUpload(InputFileChangeEventArgs e)
        {
            isLoading = true;

            UploadAutowaveData = new();
            try
            {
                if (e.File != null && e.File.Size > 1048576)
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Maximum File Size 1Mb !");
                }
                else
                {
                    var name = e.File?.Name?.Trim() ?? string.Empty;
                    var lower = name.ToLowerInvariant();

                    if (!(lower.EndsWith(".xlsx") || lower.EndsWith(".csv")))
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Only Excel / CSV File !");
                        return;
                    }

                    if (lower.EndsWith(".xlsx"))
                    {
                        await SplitExcel(e.File);
                    }
                    else
                    { 
                        //csv
                    }
                    
                }
            }
            catch (Exception ex)
            {
                UploadAutowaveData = new();
                ex.Message.ToString();
            }

            isLoading = false;
            StateHasChanged();
        }

        private async Task SplitExcel(IBrowserFile file)
        {
            List<AutoWaveTransferRequestDto> dataVal = new List<AutoWaveTransferRequestDto>();

            int tmpVal = 1;
            try
            {
                var buffer = new byte[file.Size];

                using var stream = file.OpenReadStream(maxAllowedSize: 1 * 1024 * 1024); 
                await stream.ReadAsync(buffer);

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

                            AutoWaveTransferRequestDto dd = new AutoWaveTransferRequestDto();

                            if (!string.IsNullOrWhiteSpace(worksheet.Cell("B" + tmpVal).Value.ToString()))
                            {
                                dd.TransferRequestNo = worksheet.Cell("B" + tmpVal).Value.ToString();        // B
                                dd.InternalShipNum = worksheet.Cell("C" + tmpVal).Value.ToString();           // C

                                // Order Date
                                DateTime.TryParse(worksheet.Cell("D" + tmpVal).Value.ToString(), out DateTime orderDate);
                                dd.OrderDate = orderDate;                                                     // D

                                // Order Time
                                TimeSpan.TryParse(worksheet.Cell("E" + tmpVal).Value.ToString(), out TimeSpan orderTime);
                                dd.OrderTime = orderTime;                                                     // E

                                DateTime.TryParse(worksheet.Cell("F" + tmpVal).Value.ToString(), out DateTime expiredDate);
                                dd.ExpiredDate = expiredDate;                                                  // F

                                DateTime.TryParse(worksheet.Cell("G" + tmpVal).Value.ToString(), out DateTime requestedShipDate);
                                dd.RequestedShipDate = requestedShipDate;                                     // G

                                dd.TrType = worksheet.Cell("H" + tmpVal).Value.ToString();                    // H

                                dd.FromSiteId = worksheet.Cell("I" + tmpVal).Value.ToString();                // I
                                dd.FromSiteName = worksheet.Cell("J" + tmpVal).Value.ToString();              // J

                                dd.ToSiteId = worksheet.Cell("K" + tmpVal).Value.ToString();                  // K
                                dd.ShipToName = worksheet.Cell("L" + tmpVal).Value.ToString();                // L

                                dd.CategoryName = worksheet.Cell("M" + tmpVal).Value.ToString();              // M
                                dd.SubCategoryName = worksheet.Cell("N" + tmpVal).Value.ToString();           // N

                                dd.FunctionName = worksheet.Cell("O" + tmpVal).Value.ToString();              // O
                                dd.SubFunctionName = worksheet.Cell("P" + tmpVal).Value.ToString();           // P

                                dd.MasterBrandName = worksheet.Cell("Q" + tmpVal).Value.ToString();           // Q
                                dd.BrandName = worksheet.Cell("R" + tmpVal).Value.ToString();                 // R

                                dd.ItemNo = worksheet.Cell("S" + tmpVal).Value.ToString();                    // S
                                dd.Description = worksheet.Cell("T" + tmpVal).Value.ToString();               // T

                                dd.LotTable2 = worksheet.Cell("U" + tmpVal).Value.ToString();                 // U

                                dd.Status1 = worksheet.Cell("V" + tmpVal).Value.ToString();                   // V
                                dd.LeadingStatus = worksheet.Cell("W" + tmpVal).Value.ToString();             // W
                                dd.TrailingStatus = worksheet.Cell("X" + tmpVal).Value.ToString();            // X

                                dd.RejectionNote = worksheet.Cell("Y" + tmpVal).Value.ToString();             // Y

                                decimal.TryParse(worksheet.Cell("Z" + tmpVal).Value.ToString(), out decimal qtyBase);
                                dd.QuantityBase = qtyBase;                                                     // Z

                                decimal.TryParse(worksheet.Cell("AA" + tmpVal).Value.ToString(), out decimal outstandingQty);
                                dd.OutstandingQuantityBase = outstandingQty;                                  // AA

                                dd.Comment = worksheet.Cell("AB" + tmpVal).Value.ToString();                  // AB
                                dd.Uom = worksheet.Cell("AC" + tmpVal).Value.ToString();                      // AC

                                dd.Address = worksheet.Cell("AD" + tmpVal).Value.ToString();                  // AD
                                dd.PhoneNum = worksheet.Cell("AE" + tmpVal).Value.ToString();                 // AE

                                decimal.TryParse(worksheet.Cell("AF" + tmpVal).Value.ToString(), out decimal weight);
                                dd.Weight = weight;                                                           // AF

                                decimal.TryParse(worksheet.Cell("AG" + tmpVal).Value.ToString(), out decimal volume);
                                dd.Volume = volume;                                                           // AG

                                dd.CustomerPo = worksheet.Cell("AH" + tmpVal).Value.ToString();               // AH
                                dd.InternalShipmentLineNum = worksheet.Cell("AI" + tmpVal).Value.ToString();  // AI
                                dd.WaveNum = worksheet.Cell("AJ" + tmpVal).Value.ToString();                  // AJ

                                int.TryParse(worksheet.Cell("AK" + tmpVal).Value.ToString(), out int stockWms);
                                dd.StockWms = stockWms;                                                       // AK

                                dd.KategoriKota = worksheet.Cell("AL" + tmpVal).Value.ToString();             // AL
                                dd.NettGross = worksheet.Cell("AM" + tmpVal).Value.ToString();                // AM

                                dd.ItemClassByLocation = worksheet.Cell("AN" + tmpVal).Value.ToString();      // AN
                                dd.VendorName = worksheet.Cell("AO" + tmpVal).Value.ToString();               // AO

                                dataVal.Add(dd);


                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                }
                dataVal = dataVal.Where(x => x.Status1 == "In Pool" && x.OutstandingQuantityBase > 0 && x.StockWms > 0).ToList();

                if (dataVal.Any())
                {
                    // =====================================================
                    // 3. PREPARE RESULT
                    // =====================================================
                    AutoWaveHeader Header = new();
                    List<AutoWaveDetailSplit> splitList = new();
                    List<SupplyChainApplication.Shared.MainModel.AutoWave.AutoWaveDetail> detailList = new();

                    string autoWaveHeaderId = Guid.NewGuid().ToString();

                    // =====================================================
                    // 4. PROCESS DATA
                    // =====================================================
                    foreach (var item in dataVal)
                    {
                        string autoWaveDetailId = Guid.NewGuid().ToString();


                        if (TypeSplit == 1 || TypeSplit == 3)
                        {
                            Header = (new AutoWaveHeader
                            {
                                AutoWaveHeaderId = autoWaveHeaderId,
                                IdCode = string.Empty,
                                InternalLaunchNum = string.Empty,
                                LocationCode = item.FromSiteId,
                                LocationName = item.FromSiteName,
                                Type = TypeSplit,
                                WaveType = WaveTypeData,
                                IdStatus = 1,
                                AuditUserName = loginService.activeUser.userName
                            });

                            detailList.Add(new SupplyChainApplication.Shared.MainModel.AutoWave.AutoWaveDetail
                            {
                                AutoWaveDetailId = autoWaveDetailId,
                                AutoWaveHeaderId = autoWaveHeaderId,

                                FromSiteId = item.FromSiteId,
                                FromSiteName = item.FromSiteName,
                                ToSiteId = item.ToSiteId,
                                ToSiteName = item.ShipToName,

                                TransferRequestNo = item.TransferRequestNo,
                                InternalShipNum = item.InternalShipNum,
                                InternalShipmentLineNumber = item.InternalShipmentLineNum,
                                TypeTR = item.TrType,

                                ItemNo = item.ItemNo,
                                ItemName = item.Description,
                                QtyBase = item.OutstandingQuantityBase,
                                Active = true,

                                AuditUserName = loginService.activeUser.userName
                            });

                            splitList.Add(new AutoWaveDetailSplit
                            {
                                AutoWaveDetailSplitId = Guid.NewGuid().ToString(),
                                AutoWaveDetailId = autoWaveDetailId,

                                InternalShipNumOld = item.InternalShipNum,
                                InternalShipNumNew = "0",
                                InternalShipmentLineNumber = item.InternalShipmentLineNum,
                                ItemNo = item.ItemNo,
                                QtyBase = item.OutstandingQuantityBase,
                                IdStatus = 1,
                                AuditUserName = loginService.activeUser.userName
                            });

                            UploadAutowaveData.AutoWaveHeader = Header;
                            UploadAutowaveData.AutoWaveDetail = detailList;
                            UploadAutowaveData.AutoWaveDetailSplit = splitList;
                        }
                        else
                        {
                            Header = (new AutoWaveHeader
                            {
                                AutoWaveHeaderId = autoWaveHeaderId,
                                IdCode = string.Empty,
                                InternalLaunchNum = string.Empty,
                                LocationCode = item.FromSiteId,
                                LocationName = item.FromSiteName,
                                Type = TypeSplit,
                                WaveType = WaveTypeData,
                                IdStatus = 1,
                                AuditUserName = loginService.activeUser.userName
                            });

                            detailList.Add(new SupplyChainApplication.Shared.MainModel.AutoWave.AutoWaveDetail
                            {
                                AutoWaveDetailId = autoWaveDetailId,
                                AutoWaveHeaderId = autoWaveHeaderId,

                                FromSiteId = item.FromSiteId,
                                FromSiteName = item.FromSiteName,
                                ToSiteId = item.ToSiteId,
                                ToSiteName = item.ShipToName,

                                TransferRequestNo = item.TransferRequestNo,
                                InternalShipNum = item.InternalShipNum,
                                InternalShipmentLineNumber = item.InternalShipmentLineNum,
                                TypeTR = item.TrType,

                                ItemNo = item.ItemNo,
                                ItemName = item.Description,
                                QtyBase = item.OutstandingQuantityBase,
                                Active = true,

                                AuditUserName = loginService.activeUser.userName
                            });

                            UploadAutowaveData.AutoWaveHeader = Header;
                            UploadAutowaveData.AutoWaveDetail = detailList;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", ex.Message);
                throw;
            }
        }


    }
}
