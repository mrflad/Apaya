using AntDesign;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Client.Services.ProjectPlanningServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.CrossDock;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.Monitoring;
using System.ComponentModel;

namespace SupplyChainApplication.Client.Pages.CrossDock
{
    public partial class VendorCorrection : ComponentBase
    {
        public string? alertMessage = "";
        List<CrossDockTypeFile> CrossDockTypeFile = new List<CrossDockTypeFile>();
        private CrossDockHeader CrossDockHeader = new CrossDockHeader();
        private CrossDockPrice CrossDockPrice = new CrossDockPrice();
        private CrossDockInbondDetail koliSelected = new();

        List<CrossDockVendor> CrossDockVendor = new List<CrossDockVendor>();
        List<CrossDockInbondDetail> Cdid = new List<CrossDockInbondDetail>();
        List<CrossDockVendor> CrossDockVendorSelect = new List<CrossDockVendor>();
        List<CrossDockVendor> CrossDockVendorCodeSelect = new List<CrossDockVendor>();

        private Guid inputFileId = Guid.NewGuid();
        private bool isModalVisible = false;
        private bool userChoice;
        private bool isConfirmButtonClicked = false;
        private bool isLoading = false;
        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();
        private List<string> noKoliList = new();
        private string SupplierTokoSelected = string.Empty;
        private string SupplierCodeSelected = string.Empty;

        int IdSiteData = 0;
        string SiteNameData = "";
        string IdCode = "";
        int IdHeader;
        string FromSiteID = "";
        string nokoli = "";
        bool CheckSiteSelected = true;
        string _idSite = "";

        int Type = 1;
        decimal Berat = 0;
        decimal Panjang = 0;
        decimal Lebar = 0;
        decimal Tinggi = 0;
        decimal Kubikasi = 0;
        decimal Total = 0;

        bool typeSiteVendor = true; //kalau true, gabisa input berat panjang lebar tinggi
        private IJSObjectReference _jsModule;

        private ElementReference fileInput;
        private string imageDataUrl;
        public decimal tinggi
        {
            get => Tinggi;
            set => Tinggi = value;
        }

        public decimal lebar
        {
            get => Lebar;
            set => Lebar = value;
        }

        public decimal panjang
        {
            get => Panjang;
            set => Panjang = value;
        }

        public decimal berat
        {
            get => Berat;
            set => Berat = value;
        }

        public string idsystem
        {
            get => IdCode;
            set => IdCode = value;
        }

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/CrossDock/KoliEdit.razor.js");

            await GetPriv();
            await LoadMaster();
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

        private async Task LoadMaster()
        {
            CrossDockVendor.Clear();

            if (loginService.activeUser.location != string.Empty)
            {
                IdSiteData = Convert.ToInt32(loginService.activeUser.location);
                SiteNameData = loginService.locationName;
            }

            var VendorData = await CrossDockServices.GetCrossDockVendor(loginService.activeUser.token);
            if (VendorData.Data != null)
            {
                CrossDockVendor = VendorData.Data;
            }

            //CrossDockTokoSelect = CrossDockVendor.Where(x => x.Type == 1).ToList();
            CrossDockVendorSelect = CrossDockVendor;

            StateHasChanged();
        }

        private async Task HandleInputBerat(ChangeEventArgs e)
        {
            decimal result;
            if (decimal.TryParse(e.Value.ToString(), out result))
            {
                berat = Convert.ToDecimal(e.Value.ToString());
                await Calculate();
            }
            else
            {
                berat = 0;
                await Calculate();
            }
            StateHasChanged();
        }

        private async Task HandleInputIdSystem(ChangeEventArgs e)
        {
            try
            {
                idsystem = e.Value.ToString();
                _idSite = idsystem.Substring(4, 5); 
                if (idsystem.Length <= 5)
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "ID System Tak Terbaca");
                }
                else
                {
                    await GetCrossDockHeader(idsystem, _idSite);
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();
        }
        private async Task HandleSelectNomorKoli(ChangeEventArgs e)
        {
            nokoli = e.Value.ToString();
            await GetKoli(nokoli);
        }

        private async Task HandleInputPanjang(ChangeEventArgs e)
        {
            decimal result;
            if (decimal.TryParse(e.Value.ToString(), out result))
            {
                panjang = Convert.ToDecimal(e.Value.ToString());
                await Calculate();
            }
            else
            {
                berat = 0;
                await Calculate();
            }
            StateHasChanged();
        }

        private async Task HandleInputLebar(ChangeEventArgs e)
        {
            decimal result;
            if (decimal.TryParse(e.Value.ToString(), out result))
            {
                Lebar = Convert.ToDecimal(e.Value.ToString());
                await Calculate();
            }
            else
            {
                berat = 0;
                await Calculate();
            }
            StateHasChanged();
        }

        private async Task HandleInputTinggi(ChangeEventArgs e)
        {
            decimal result;
            if (decimal.TryParse(e.Value.ToString(), out result))
            {
                tinggi = Convert.ToDecimal(e.Value.ToString());
                await Calculate();
            }
            else
            {
                berat = 0;
                await Calculate();
            }
            StateHasChanged();
        }

        private void OnVendorNameChanged(ChangeEventArgs e)
        {
            SupplierTokoSelected = e.Value?.ToString();

            var match = CrossDockVendor.FirstOrDefault(x => x.VendorName == SupplierTokoSelected);
            if (match != null)
            {
                SupplierCodeSelected = match.IdVendor;
            }
        }


        private void OnVendorCodeChanged(ChangeEventArgs e)
        {
            SupplierCodeSelected = e.Value?.ToString();

            var match = CrossDockVendor.FirstOrDefault(x => x.IdVendor == SupplierCodeSelected);
            if (match != null)
            {
                SupplierTokoSelected = match.VendorName;
            }
        }


        private async Task GetCrossDockHeader(string IdCode, string IdSite)
        {
            try
            {
                noKoliList.Clear();
                CrossDockHeader = new CrossDockHeader();
                QueryModel<CrossDockHeaderData> dataDetail = new QueryModel<CrossDockHeaderData>();
                dataDetail.Data = new CrossDockHeaderData();

                dataDetail.Data.CrossDockHeader.FromSiteId = IdSite;
                dataDetail.Data.CrossDockHeader.IdCode = IdCode;

                var result = await CrossDockServices.GetCrossDockHeaderIdCode(loginService.activeUser.token, dataDetail);
                if (result.Data != null)
                {
                    CrossDockHeader = result.Data;
                    IdHeader = CrossDockHeader.Id;
                    FromSiteID = CrossDockHeader.FromSiteId;
                    SupplierTokoSelected = CrossDockHeader.VendorName;
                    SupplierCodeSelected = CrossDockHeader.VendorCode;
                    await GetCrossDockInbondDetail(IdHeader);

                    CrossDockPrice = new CrossDockPrice();
                    QueryModel<CrossDockHeaderData> GetPrice = new QueryModel<CrossDockHeaderData>();
                    GetPrice.Data = new CrossDockHeaderData();

                    GetPrice.Data.CrossDockHeader.FromSiteId = IdSiteData.ToString();
                    GetPrice.Data.CrossDockHeader.ToSiteId = CrossDockHeader.ToSiteId;

                    var resultPrice = await CrossDockServices.GetCrossDockPrice(loginService.activeUser.token, GetPrice);
                    if (resultPrice.Data != null)
                    {
                        CrossDockPrice = resultPrice.Data;
                    }
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data Tidak Ditemukan");
                }
                var VendorData = await CrossDockServices.GetCrossDockVendor(loginService.activeUser.token);
                if (VendorData.Data != null)
                {
                    CrossDockVendor = VendorData.Data;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private async Task Calculate()
        {
            try
            {
                Kubikasi = (Panjang * Lebar * Tinggi) / 1000000;
                decimal checkKoliBeratRingan = Berat / Kubikasi;
                if (checkKoliBeratRingan >= 800)
                {
                    Total = Berat * CrossDockPrice.PriceKg;
                }
                else
                {
                    Total = Kubikasi * CrossDockPrice.PriceM3;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private void addLine()
        {
            CrossDockTypeFile newData = new CrossDockTypeFile();
            var lastId = CrossDockTypeFile.OrderByDescending(x => x.Id).FirstOrDefault();
            if (lastId == null)
            {
                newData.Id = 1;
            }
            else
            {
                newData.Id = lastId.Id + 1;
            }


            CrossDockTypeFile.Add(
                newData
            );
        }

        private void deleteTask(CrossDockTypeFile data)
        {
            CrossDockTypeFile.Remove(data);
        }

        private void Clearsync()
        {
            try
            {
                typeSiteVendor = true;
                Berat = 0;
                Panjang = 0;
                Lebar = 0;
                Tinggi = 0;
                Kubikasi = 0;
                Total = 0;
                idsystem = string.Empty;
                CrossDockTypeFile.Clear();
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            StateHasChanged();
        }

        private async Task HandleUserChoiceAsync(bool choice)
        {
            if (choice)
            {
                try
                {
                    await UpdateCrossDockKoliInbond();
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                }
            }
            else
            {
                isModalVisible = false;
            }
                
            isModalVisible = false;
            StateHasChanged();

        }
        private async Task SaveAsync()
        {
            try
            {
                if (CrossDockVendorSelect.Any(x => x.VendorName == SupplierTokoSelected))
                {
                    isConfirmButtonClicked = true;
                    isModalVisible = true;
                } else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Nama Vendor tidak ditemukan di daftar vendor!");
                }
                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message); // optional log
            }
            StateHasChanged();
        }

        public async Task OnInputFileChange(InputFileChangeEventArgs e, int Id)
        {
            try
            {
                if (e.File.Size <= 5242880)
                {
                    var newData = CrossDockTypeFile.Where(x => x.Id == Id).FirstOrDefault();

                    var datafile = e.File.OpenReadStream(5242880);
                    var fileBytes = new byte[datafile.Length];
                    await datafile.ReadAsync(fileBytes, 0, (int)fileBytes.Length);

                    newData.Id = Id;
                    newData.fileContent = fileBytes;
                    newData.FileName = e.File.Name;
                    newData.Size = Convert.ToInt32(e.File.Size);

                }
                else
                {
                    //alertMessageUpload = "The data file must not exceed 5 MB.";
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }


        private void HandleTypeChange(ChangeEventArgs args)
        {
            Type = Convert.ToInt32(args.Value?.ToString());

            if (CrossDockHeader.VendorCode != string.Empty)
            {
                var temp = CrossDockVendor.Where(x => x.IdVendor == CrossDockHeader.VendorCode).FirstOrDefault().Type;

                if (temp == 1)
                {
                    typeSiteVendor = true;
                    Berat = 0;
                    Panjang = 0;
                    Lebar = 0;
                    Tinggi = 0;
                    Kubikasi = 0;
                    Total = 0;
                }
                else
                {
                    if (Type == 2)
                    {
                        typeSiteVendor = true;
                        Berat = 0;
                        Panjang = 0;
                        Lebar = 0;
                        Tinggi = 0;
                        Kubikasi = 0;
                        Total = 0;
                    }
                    else
                    {
                        typeSiteVendor = false;
                        Berat = 0;
                        Panjang = 0;
                        Lebar = 0;
                        Tinggi = 0;
                        Kubikasi = 0;
                        Total = 0;
                    }
                }
            }
            else
            {
                typeSiteVendor = true;
                Berat = 0;
                Panjang = 0;
                Lebar = 0;
                Tinggi = 0;
                Kubikasi = 0;
                Total = 0;
            }


            StateHasChanged();
        }

        private async Task GetCrossDockInbondDetail(int idih)
        {
            try
            {
                QueryModel<CrossDockInbondDetail> CrossDockInbondDetail = new QueryModel<CrossDockInbondDetail>();
                CrossDockInbondDetail.Data = new CrossDockInbondDetail();
                CrossDockInbondDetail.Data.CrossDockHeaderId = idih;
                CrossDockInbondDetail.Data.FromSiteId = FromSiteID;

                var data = await CrossDockServices.GetCrossDockInbondDetail(loginService.activeUser.token, CrossDockInbondDetail);
                if (data.Data != null)
                {
                    Cdid = data.Data;
                    noKoliList = Cdid.Select(x => x.NoKoli).ToList();
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }
        private async Task GetKoli(string koli)
        {
            try
            {
                koliSelected = Cdid.FirstOrDefault(x => x.NoKoli == koli);

                if (koliSelected != null)
                {
                    Berat = koliSelected.Berat;
                    Panjang = koliSelected.Panjang;
                    Lebar = koliSelected.Lebar;
                    Tinggi = koliSelected.Tinggi;
                    Kubikasi = koliSelected.Kubikasi;
                    Total = koliSelected.Total;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private async Task UpdateCrossDockKoliInbond()
        {
            isLoading = true;
            try
            {
                QueryModel<CrossDockHeaderData> dataDetail = new QueryModel<CrossDockHeaderData>();
                dataDetail.Data = new CrossDockHeaderData();
                dataDetail.Data.CrossDockHeader.IdCode = idsystem;
                dataDetail.Data.CrossDockHeader.FromSiteId = _idSite;
                dataDetail.Data.CrossDockHeader.VendorCode = SupplierCodeSelected;
                dataDetail.Data.CrossDockHeader.VendorName = SupplierTokoSelected;

                dataDetail.userEmail = loginService.activeUser.userName;

                try
                {
                    var matchedVendor = CrossDockVendor.FirstOrDefault(x => x.IdVendor == SupplierCodeSelected && x.VendorName == SupplierTokoSelected);

                    if (matchedVendor != null)
                    {
                        var result = await CrossDockServices.UpdateVendorCrossDockHeader(
                            loginService.activeUser.token, dataDetail);
                        if (result.isSuccess == true)
                        {
                            typeSiteVendor = true;
                            Berat = 0;
                            Panjang = 0;
                            Lebar = 0;
                            Tinggi = 0;
                            Kubikasi = 0;
                            Total = 0;
                            noKoliList.Clear();
                            CrossDockTypeFile.Clear();
                            idsystem = string.Empty;
                            SupplierTokoSelected = string.Empty;
                            SupplierCodeSelected = string.Empty;
                            await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Berhasil..!");
                        }
                        else
                        {
                            await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
                        }
                    }
                    else
                    {
                        // Optional: handle the mismatch (e.g. show error/toast)
                        Console.WriteLine("Vendor code and name do not match.");
                    }
                }
                catch
                {

                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            isLoading = false;
            StateHasChanged();
        }
    }
}
