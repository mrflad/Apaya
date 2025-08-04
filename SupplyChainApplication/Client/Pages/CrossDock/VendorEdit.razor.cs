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
    public partial class VendorEdit : ComponentBase
    {
        // ----- Data & UI state -----
        public string alertMessage = "";

        private List<CrossDockVendor> CrossDockVendor = new()
            ;
      

        private CrossDockVendor selectedVendor = new(); // model for editing

        private List<string> userPriv = new();
        List<CrossDockVendor> CrossDockTokoSelectIdVendor = new List<CrossDockVendor>();
        private List<fundReturnFilterValue> advanceFilter = new();
        public List<CrossDockVendor> FileResult = new List<CrossDockVendor>();

        //private int? fundReturnPageActive = 0;
        //private int? fuelStockPageActive = 0;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;

        private bool isAdvancedFilterActive { get; set; } = false;
        private bool isEditModalVisible = false;
        private bool isConfirmModalVisible = false;
        private bool isCreateModalVisible = false;

        private bool isLoading = false;

        private string IdSelected = string.Empty;
        string IdVendor = "";
        string OriginalIdVendor = "";
        string VendorName = "";
        decimal? Discount;
        int Choice = 0;
        public string token;
        private string advanceFilterOperandi = "AND";

        private UserPrivileges privilegeDataParam = new();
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
            await GetCrossDockVendorData(fuelStockPageActive, "");


            await GetCrossDockVendorTotalRow("");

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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/CreateKoliInbond")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/CreateKoliInbond")).moduleId);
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

        private Task LoadMaster()
        {
            // TODO: Ambil data master lain jika diperlukan
            return Task.CompletedTask;
        }

        // Tampilkan modal konfirmasi
        private void ShowModal() => isEditModalVisible = true;

        private void CloseEditModal()
        {
            selectedVendor = new CrossDockVendor();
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
                await ProcessVendorsAsync(Choice.ToString());
            }
        }


        // Proses logika setelah konfirmasi
        private async Task ProcessVendorsAsync(string choice)
        {
            if (choice == "1")
            {
                await UpdateCrossDockVendor(selectedVendor, 1);
            }
            else if (choice == "2")
            {
                await UpdateCrossDockVendor(selectedVendor, 2);
            }
            else if (choice == "3")
            {
                await UpdateCrossDockVendor(selectedVendor, 3);
            }

                StateHasChanged();
        }


        private void OpenEditModal(CrossDockVendor vendor)
        {
            selectedVendor = new CrossDockVendor
            {
                IdVendor = vendor.IdVendor,
                VendorName = vendor.VendorName,
                Discount = vendor.Discount
            };
            isEditModalVisible = true;
        }

        private void ConfirmData()
        {
            Choice = 1; // Save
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
        private string DisplayDiscount => $"{selectedVendor.Discount ?? 0:0.00}%";

        private void HandleDiscountInput(ChangeEventArgs e)
        {
            var input = e.Value?.ToString() ?? "";

            // Remove non-digit characters
            var digitsOnly = new string(input.Where(char.IsDigit).ToArray());

            if (string.IsNullOrEmpty(digitsOnly))
            {
                selectedVendor.Discount = 0.00m;
                return;
            }

            decimal parsedValue;

            if (digitsOnly.Length > 2)
            {
                // If more than 2 digits, treat as cents: "1255" → "12.55"
                var formatted = digitsOnly.Insert(digitsOnly.Length - 2, ".");
                if (!decimal.TryParse(formatted, out parsedValue))
                    return;
            }
            else
            {
                // If 1–2 digits, treat as whole number: "1" → 1.00, "15" → 15.00
                if (!decimal.TryParse(digitsOnly, out parsedValue))
                    return;
            }

            // Enforce maximum cap
            if (parsedValue > 100.00m)
                parsedValue = 100.00m;

            selectedVendor.Discount = parsedValue;
        }

        private async Task GetCrossDockVendorData()
        {
            try
            {
                var VendorData = await CrossDockServices.GetCrossDockVendor(loginService.activeUser.token);
                if (VendorData.Data != null)
                {
                    CrossDockVendor = VendorData.Data;
                    CrossDockTokoSelectIdVendor = CrossDockVendor;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private async Task UpdateCrossDockVendor(CrossDockVendor vendor, int Choice)
        {
            isLoading = true;
            int NewType = vendor.IdVendor.StartsWith("SP") ? 2 : 1;
            if (string.IsNullOrWhiteSpace(vendor.IdVendor) ||
                string.IsNullOrWhiteSpace(vendor.VendorName) ||
                vendor.Discount == null)
            {
                await _jsModule.InvokeVoidAsync("showAlert", "Field ID Vendor, Nama Vendor, dan Discount wajib diisi.");
                isLoading = false;
                return;
            }
            else
            {
                if (vendor.Discount < 0 || vendor.Discount > 100)
                {
                    await _jsModule.InvokeVoidAsync("showAlert", "Discount harus antara 0 - 100%");
                    isLoading = false;
                    return;
                }
                else
                {
                    try
                    {
                        QueryModel<CrossDockVendor> dataDetail = new QueryModel<CrossDockVendor>();
                        dataDetail = new QueryModel<CrossDockVendor>
                        {
                            Data = new CrossDockVendor
                            {
                                IdVendor = vendor.IdVendor,
                                VendorName = vendor.VendorName,
                                Discount = vendor.Discount,
                                Type = NewType,
                                OriginalIdVendor = Choice.ToString()
                            }
                        };
                        dataDetail.userEmail = loginService.activeUser.userName;
                        var result = await CrossDockServices.UpdateCrossDockVendor(loginService.activeUser.token, dataDetail);
                        if (result.isSuccess == true)
                        {
                            await OnInitializedAsync();
                            CloseEditModal();
                            await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Berhasil..!");
                        }
                        else
                        {
                            await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
                        }
                    }
                    catch (Exception ex)
                    {
                        ex.ToString();
                    }
                }
            } 
            StateHasChanged();
            isLoading = false;
        }

        private async Task GetPage(int page)
        {
            fuelStockPageActive = page;
            isLoading = true;
            string getFundReturnDocumentParam = string.Empty;

            if (isAdvancedFilterActive)
            {
                string compileCond = "WHERE ";

                foreach (var fil in advanceFilter)
                {
                    if (fil.type.Equals("IdSystem"))
                    {
                        compileCond += $"chd.IdCode LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Tanggal Pembuatan"))
                    {
                        compileCond += $"chd.CreateDate LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Penerima"))
                    {
                        compileCond += $"chd.FromSiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Pengirim"))
                    {
                        compileCond += $"chd.VendorName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Tujuan"))
                    {
                        compileCond += $"chd.ToSiteName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("Status"))
                    {
                        compileCond += $"cds.StatusName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("SuratJalan"))
                    {
                        compileCond += $"chd.NoLMVendor LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("NoTR"))
                    {
                        compileCond += $"tr.NoTR LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                }

                compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                //compileCond = $"{activeUser.location}!_!" + compileCond;
                fuelStockPageActive = page;
                await GetCrossDockVendorData(fuelStockPageActive, compileCond);

            }
            else
            {
                fuelStockPageActive = page;
                await GetCrossDockVendorData(fuelStockPageActive, "");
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
                    fuelStockPageActive = 1;

                    string compileCond = "WHERE ";

                    foreach (var fil in advanceFilter)
                    {
                        if (fil.type.Equals("IdVendor"))
                        {
                            compileCond += $"cdh.IdVendor LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("VendorName"))
                        {
                            compileCond += $"cdh.VendorName LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await GetCrossDockVendorData(fuelStockPageActive, compileCond);

                    await GetCrossDockVendorTotalRow(compileCond);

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
                await GetCrossDockVendorData(1, "");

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

        private async Task GetCrossDockVendorData(int PageNumber, string filter)
        {
            FileResult.Clear();

            QueryModel<CrossDockVendorData> updateModel = new QueryModel<CrossDockVendorData>();
            updateModel.Data = new CrossDockVendorData();

            updateModel.Data.PageNumber = PageNumber;
            updateModel.Data.Condition = filter;

            var data = await CrossDockServices.GetCrossDockVendorData(loginService.activeUser.token, updateModel);
            if (data.Data != null)
            {
              
                FileResult = data.Data
                    .GroupBy(x => x.IdVendor)
                    .Select(g => g.First())
                    .ToList();
            }

            StateHasChanged();
        }

        private async Task GetCrossDockVendorTotalRow(string filter)
        {
            try
            {
                QueryModel<CrossDockVendorData> updateModel = new QueryModel<CrossDockVendorData>();
                updateModel.Data = new CrossDockVendorData();
              
                updateModel.Data.Condition = filter;

                var restRow = await CrossDockServices.GetCrossDockVendorTotalRow(token, updateModel);
                fuelStockNumberofPages = restRow.Data;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

    }
}