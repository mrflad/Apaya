using DocumentFormat.OpenXml.Bibliography;
using Irony;
using Irony.Parsing;
using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Client.Services.CrossDock;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.CrossDock;
using SupplyChainApplication.Shared.MainModel.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;

namespace SupplyChainApplication.Client.Pages.CrossDock
{
    public partial class Pricing : ComponentBase
    {
        // ----- Data & UI state -----
        public string alertMessage = "";

        private List<CrossDockVendor> CrossDockVendor = new()
            ;


        private CrossDockPrice selectedPrice = new(); // model for editing

        private List<string> userPriv = new();
        List<CrossDockVendor> CrossDockTokoSelectIdVendor = new List<CrossDockVendor>();
        private List<fundReturnFilterValue> advanceFilter = new();
        public List<CrossDockPrice> FileResult = new List<CrossDockPrice>();
        List<CrossDockVendor> CrossDockVendorSelect = new List<CrossDockVendor>();

        //private int? fundReturnPageActive = 0;
        //private int? fuelStockPageActive = 0;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;
        private int MaxId = 0;

        private bool isAdvancedFilterActive { get; set; } = false;
        private bool isEditModalVisible = false;
        private bool isConfirmModalVisible = false;
        private bool isCreateModalVisible = false;

        private bool isLoading = false;

        private string IdSelected = string.Empty;

        private string VendorNameAsal = string.Empty;
        private string VendorCodeAsal = string.Empty;

        private string VendorNameTujuan = string.Empty;
        private string VendorCodeTujuan = string.Empty;

        string IdVendor = "";
        string OriginalIdVendor = "";
        string VendorName = "";
        decimal? Discount;
        int Choice = 0;
        public string token;
        private string advanceFilterOperandi = "AND";

        private UserPrivileges privilegeDataParam = new();
        private CrossDockPrice? pendingDeleteItem;
        // ----- Injected services -----

        private IJSObjectReference _jsModule;

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            token = sessionStorage.GetItem<string>("token");
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>(
                "import", "./Pages/CrossDock/VendorEdit.razor.js");

            await GetPriv();
            await LoadMaster();
            fuelStockPageActive = 1;
            await GetCrossDockPriceData(fuelStockPageActive, "");
            await GetCrossDockPriceTotalRow("");

            isLoading = false;
            StateHasChanged();
        }
        //private async Task LoadData(int PageNumber, string filter)
        //{
        //    FileResult.Clear();

        //    QueryModel<CrossDockHeaderData> CrossDockHeaderData = new QueryModel<CrossDockHeaderData>();
        //    CrossDockHeaderData.Data = new CrossDockHeaderData();
        //    CrossDockHeaderData.Data.CrossDockHeader.FromSiteId = loginService.activeUser.location;
        //    CrossDockHeaderData.Data.CrossDockHeader.IdStatus = 0;
        //    CrossDockHeaderData.Data.PageNumber = PageNumber;
        //    CrossDockHeaderData.Data.Condition = filter;



        //    //var data = await CrossDockServices.GetCrossDockSummary(loginService.activeUser.token, CrossDockHeaderData);
        //    //if (data.Data != null)
        //    //{
        //    //    FileResult = data.Data;
        //    //}
        //    StateHasChanged();
        //}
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/vendoredit")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/vendoredit")).moduleId);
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
                alertMessage = ex.Message.ToString();
            }
            StateHasChanged();
        }
        private async Task LoadMaster()
        {
            CrossDockVendor.Clear();

            var VendorData = await CrossDockServices.GetCrossDockVendor(loginService.activeUser.token);
            if (VendorData.Data != null)
            {
                CrossDockVendor = VendorData.Data;
            }

            //CrossDockTokoSelect = CrossDockVendor.Where(x => x.Type == 1).ToList();
            CrossDockVendorSelect = CrossDockVendor;

            StateHasChanged();
        }

        // Tampilkan modal konfirmasi
        private void ShowModal() => isEditModalVisible = true;

        private void CloseEditModal()
        {
            selectedPrice = new CrossDockPrice();
            isEditModalVisible = false;
            isCreateModalVisible = false;
        }

        // Handle pilihan user di modal
        private async Task HandleUserChoiceAsync(bool isConfirmed)
        {
            isEditModalVisible = false;
            isConfirmModalVisible = false;

            if (isConfirmed)
            {
                if (Choice == 2 && pendingDeleteItem != null)
                {
                    await UpdateCrossDockPrice(pendingDeleteItem, 2);
                    pendingDeleteItem = null;
                }
                else
                {
                    await ProcessPriceAsync(Choice.ToString());
                }
            }
        }
        // Proses logika setelah konfirmasi
        private async Task ProcessPriceAsync(string choice)
        {
            if (choice == "1")
            {
                await UpdateCrossDockPrice(selectedPrice, 1);
            }
            else if (choice == "3")
            {
                await UpdateCrossDockPrice(selectedPrice, 3);
                MaxId = GetNextPriceId();
            }

            StateHasChanged();
        }
        private void ConfirmDelete(CrossDockPrice item)
        {
            Choice = 2; // Delete
            pendingDeleteItem = item;
            isConfirmModalVisible = true;
        }

        private void OpenEditModal(CrossDockPrice price)
        {
            selectedPrice = new CrossDockPrice
            {
                Id = price.Id,
                FromSiteId = price.FromSiteId,
                FromSiteName = price.FromSiteName,  
                ToSiteId = price.ToSiteId,
                ToSiteName = price.ToSiteName,
                PriceKg = price.PriceKg,
                PriceM3 = price.PriceM3
            };
            isEditModalVisible = true;
        }

        private void ConfirmData()
        {
            Choice = 1; // Update
            isConfirmModalVisible = true;
        }

        private void ConfirmDelete()
        {
            Choice = 2; // Delete
            isConfirmModalVisible = true;
        }

        private void ConfirmCreate()
        {
            Choice = 3;
            isConfirmModalVisible = true;
        }

        private void OpenCreateVendor()
        {
            isCreateModalVisible = true;
        }
        // Displayed value formatted as "xx.xx"

        private async Task UpdateCrossDockPrice(CrossDockPrice price, int Choice)
        {
            isLoading = true;
            try
            {
                int maxId = FileResult.Max(p => p.Id);
                MaxId = maxId + 1;
                // Determine ID: only use MaxId for create
                //int id = Choice == 3 ? MaxId : price.Id;

                // Build request
                QueryModel<CrossDockPrice> dataDetail = new QueryModel<CrossDockPrice>
                {
                    Data = new CrossDockPrice
                    {
                        Id = Choice == 3 ? MaxId : price.Id,
                        FromSiteId = Choice == 3 ? VendorCodeAsal : price.FromSiteId,
                        FromSiteName = Choice == 3 ? VendorNameAsal : price.FromSiteName,
                        ToSiteId = Choice == 3 ? VendorCodeTujuan : price.ToSiteId,
                        ToSiteName = Choice == 3 ? VendorNameTujuan : price.ToSiteName,
                        PriceKg = price.PriceKg,
                        PriceM3 = price.PriceM3,
                        Action = Choice
                    },
                    userEmail = loginService.activeUser.userName
                };

                var result = await CrossDockServices.UpdateCrossDockPrice(loginService.activeUser.token, dataDetail);

                if (result.isSuccess)
                {
                    CloseEditModal();
                    await _jsModule.InvokeVoidAsync("showAlert", "Berhasil..!");
                }
                else
                {
                    await _jsModule.InvokeVoidAsync("showAlert", result.ErrorMessage);
                }
                await OnInitializedAsync();
            }
            catch (Exception ex)
            {
                await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", $"Error: {ex.Message}");
            }
            finally
            {
                StateHasChanged();
                isLoading = false;
            }
        }

        private async Task GetPage(int page)
        {
            fuelStockPageActive = page;
            isLoading = true;

            if (isAdvancedFilterActive)
            {
                string compileCond = "WHERE ";

                Console.WriteLine("Advance Filter Count: " + advanceFilter.Count);

                foreach (var fil in advanceFilter)
                {
                    Console.WriteLine($"Type={fil.type}, Value={fil.value}");

                    if (fil.type.Equals("FromSiteName", StringComparison.OrdinalIgnoreCase))
                    {
                        compileCond += $"FromSiteName LIKE '%{fil.value}%' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("ToSiteName", StringComparison.OrdinalIgnoreCase))
                    {
                        compileCond += $"ToSiteName LIKE '%{fil.value}%' {advanceFilterOperandi} ";
                    }
                }

                // remove trailing AND/OR
                if (compileCond.EndsWith($" {advanceFilterOperandi} "))
                {
                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                }

                // kalau masih "WHERE" doang → kosongkan
                if (compileCond.Trim().Equals("WHERE", StringComparison.OrdinalIgnoreCase))
                {
                    compileCond = "";
                }

                Console.WriteLine("Final Condition: " + compileCond);

                await GetCrossDockPriceData(fuelStockPageActive, compileCond);
            }
            else
            {
                await GetCrossDockPriceData(fuelStockPageActive, "");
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
        private void OnVendorAsalNameChanged(ChangeEventArgs e)
        {
            VendorNameAsal = e.Value?.ToString();

            var match = CrossDockVendor.FirstOrDefault(x => x.VendorName == VendorNameAsal);
            if (match != null)
            {
                VendorCodeAsal = match.IdVendor;
            }
        }
        private void OnVendorTujuanNameChanged(ChangeEventArgs e)
        {
            VendorNameTujuan = e.Value?.ToString();

            var match = CrossDockVendor.FirstOrDefault(x => x.VendorName == VendorNameTujuan);
            if (match != null)
            {
                VendorCodeTujuan = match.IdVendor;
            }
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
                    isLoading = true;
                    fuelStockPageActive = 1;

                    string compileCond = "WHERE ";

                    foreach (var fil in advanceFilter)
                    {
                        if (fil.type.Equals("FromSiteName", StringComparison.OrdinalIgnoreCase))
                        {
                            compileCond += $"FromSiteName LIKE '%{fil.value}%' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("ToSiteName", StringComparison.OrdinalIgnoreCase))
                        {
                            compileCond += $"ToSiteName LIKE '%{fil.value}%' {advanceFilterOperandi} ";
                        }
                    }

                    // safely trim the last operator
                    if (compileCond.EndsWith($" {advanceFilterOperandi} "))
                    {
                        compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    }

                    await GetCrossDockPriceData(fuelStockPageActive, compileCond);
                    await GetCrossDockPriceTotalRow(compileCond);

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


        private async Task resetFundReturnFilter()
        {
            try
            {
                isLoading = true;
                //fundReturnFilterActive = false;
                isAdvancedFilterActive = false;
                fuelStockPageActive = 1;
                QueryModel<string> param = new();

                //await GetCrossDockHeaderTotalRow("");
                await GetCrossDockPriceData(1, "");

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

        private async Task GetCrossDockPriceData(int PageNumber, string filter)
        {
            FileResult.Clear();

            QueryModel<CrossDockPriceData> updateModel = new QueryModel<CrossDockPriceData>();
            updateModel.Data = new CrossDockPriceData();

            updateModel.Data.PageNumber = PageNumber;
            updateModel.Data.Condition = filter;

            var data = await CrossDockServices.GetCrossDockPriceData(loginService.activeUser.token, updateModel);
            if (data.Data != null)
            {
                FileResult = data.Data;
            }

            StateHasChanged();
        }

        private async Task GetCrossDockPriceTotalRow(string filter)
        {
            try
            {
                QueryModel<CrossDockPriceData> updateModel = new QueryModel<CrossDockPriceData>();
                updateModel.Data = new CrossDockPriceData();

                updateModel.Data.Condition = filter;

                var restRow = await CrossDockServices.GetCrossDockPriceTotalRow(token, updateModel);
                fuelStockNumberofPages = restRow.Data;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }
        private int GetNextPriceId()
        {
            if (FileResult == null || !FileResult.Any())
                return 1; // start from 1 if list is empty

            int maxId = FileResult.Max(p => p.Id);
            return maxId + 1;
        }

        private async Task DeleteItemAsync(CrossDockPrice item)
        {
            try
            {
                isLoading = true;
                var dataDetail = new QueryModel<CrossDockPrice>
                {
                    Data = new CrossDockPrice
                    {
                        Id = item.Id,
                        FromSiteId = item.FromSiteId,
                        FromSiteName = item.FromSiteName,
                        ToSiteId = item.ToSiteId,
                        ToSiteName = item.ToSiteName,
                        PriceKg = item.PriceKg,
                        PriceM3 = item.PriceM3,
                        Action = 2
                    },
                    userEmail = loginService.activeUser.userName
                };

                var result = await CrossDockServices.UpdateCrossDockPrice(loginService.activeUser.token, dataDetail);

                if (result.isSuccess)
                {
                    await OnInitializedAsync();
                    StateHasChanged();
                    await iJSRuntime.InvokeVoidAsync("showAlert", "Data berhasil dihapus!");
                }
                else
                {
                    await iJSRuntime.InvokeVoidAsync("showAlert", result.ErrorMessage);
                }
                isLoading = false;
            }
            catch (Exception ex)
            {
                await iJSRuntime.InvokeVoidAsync("showAlert", $"Error: {ex.Message}");
            }
        }


    }
}