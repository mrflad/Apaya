using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Bibliography;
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
using System.Globalization;

namespace SupplyChainApplication.Client.Pages.CrossDock
{
    public partial class KoliEdit : ComponentBase
    {
        public string? alertMessage = "";
        List<CrossDockTypeFile> CrossDockTypeFile = new List<CrossDockTypeFile>();
        private CrossDockHeader CrossDockHeader = new CrossDockHeader();
        private CrossDockPrice CrossDockPrice = new CrossDockPrice();
        private CrossDockInbondDetail koliSelected = new();
        List<CrossDockVendor> CrossDockVendor = new List<CrossDockVendor>();
        List<CrossDockInbondDetail> Cdid = new List<CrossDockInbondDetail>();
        private Guid inputFileId = Guid.NewGuid();
        private bool isModalVisible = false;
        private bool userChoice;
        private bool isConfirmButtonClicked = false;
        private bool isLoading = false;
        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();
        private List<string> noKoliList = new();
        int IdSiteData = 0;
        string SiteNameData = "";
        string IdCode = "";
        int IdHeader;
        string FromSiteID = "";
        string nokoli = "";
        bool CheckSiteSelected = true;
        private string VendorCode = string.Empty;
        public string Tujuan = "";
        public string Pengirim = "";

        int Type = 1;
        decimal? Discount = 0;
        decimal Berat = 0;
        decimal Panjang = 0;
        decimal Lebar = 0;
        decimal Tinggi = 0;
        decimal Kubikasi = 0;
        decimal Total = 0;

        private bool isManualTotal = false;
        public string TotalInput
        {
            get => Total.ToString("N2", CultureInfo.InvariantCulture);
            set
            {
                if (decimal.TryParse(value, out var result))
                {
                    Total = result;
                    isManualTotal = true; // aktifin manual mode
                }
            }
        }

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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/koliedit")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/koliedit")).moduleId);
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

            StateHasChanged();
        }

        private async Task HandleInputBerat(ChangeEventArgs e)
        {
            if (decimal.TryParse(e.Value?.ToString(), out var result))
            {
                berat = result;
            }
            else
            {
                berat = 0;
            }
            isManualTotal = false;
            await Calculate();
            StateHasChanged();
        }

        private async Task HandleInputIdSystem(ChangeEventArgs e)
        {
            isLoading = true;
            idsystem = e.Value.ToString();
            await GetCrossDockHeader(idsystem);
            isLoading = false;
            StateHasChanged();
        }
        private async Task HandleSelectNomorKoli(ChangeEventArgs e)
        {
            nokoli = e.Value.ToString();
            await GetKoli(nokoli);
        }

        private async Task HandleInputPanjang(ChangeEventArgs e)
        {
            if (decimal.TryParse(e.Value?.ToString(), out var result))
            {
                Panjang = result;
            }
            else
            {
                Panjang = 0;
            }
            isManualTotal = false; // balik ke auto
            await Calculate();
            StateHasChanged();
        }

        private async Task HandleInputLebar(ChangeEventArgs e)
        {
            if (decimal.TryParse(e.Value?.ToString(), out var result))
            {
                Lebar = result;
            }
            else
            {
                Lebar = 0;
            }
            isManualTotal = false; // balik ke auto
            await Calculate();
            StateHasChanged();
        }

        private async Task HandleInputTinggi(ChangeEventArgs e)
        {
            if (decimal.TryParse(e.Value?.ToString(), out var result))
            {
                Tinggi = result;
            }
            else
            {
                Tinggi = 0;
            }
            isManualTotal = false; // balik ke auto
            await Calculate();
            StateHasChanged();
        }


        private async Task GetCrossDockHeader(string IdCode)
        {
            try
            {
                noKoliList.Clear();
                CrossDockHeader = new CrossDockHeader();
                QueryModel<CrossDockHeaderData> dataDetail = new QueryModel<CrossDockHeaderData>();
                dataDetail.Data = new CrossDockHeaderData();

                dataDetail.Data.CrossDockHeader.FromSiteId = IdSiteData.ToString();
                dataDetail.Data.CrossDockHeader.IdCode = IdCode;
                Pengirim = dataDetail.Data.CrossDockHeader.VendorName;
                Tujuan = dataDetail.Data.CrossDockHeader.ToSiteName;

                var result = await CrossDockServices.GetCrossDockHeaderIdCode(loginService.activeUser.token, dataDetail);
                if (result.Data != null)
                {
                    CrossDockHeader = result.Data;
                    IdHeader = CrossDockHeader.Id;
                    FromSiteID = CrossDockHeader.FromSiteId;
                    VendorCode = CrossDockHeader.VendorCode;
                    Pengirim = CrossDockHeader.VendorName;
                    Tujuan = CrossDockHeader.ToSiteName;
                    await GetCrossDockInbondDetail(IdHeader);
                }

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

                var VendorData = await CrossDockServices.GetCrossDockVendor(loginService.activeUser.token);
                if (VendorData.Data != null)
                {
                    CrossDockVendor = VendorData.Data;
                    Discount = CrossDockVendor
                        .Where(x => x.IdVendor == CrossDockHeader.VendorCode)
                        .FirstOrDefault()?.Discount;

                }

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
                        //typeSiteVendor = false;
                        //Berat = 0;
                        //Panjang = 0;
                        //Lebar = 0;
                        //Tinggi = 0;
                        //Kubikasi = 0;
                        //Total = 0;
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
                if (!isManualTotal)
                {
                    Kubikasi = (Panjang * Lebar * Tinggi) / 1000000;
                    decimal checkKoliBeratRingan = Berat / Kubikasi;
                    if (checkKoliBeratRingan >= 800)
                    {
                        Total = (Berat * CrossDockPrice.PriceKg) * (1 - ((Discount ?? 0) / 100));
                    }
                    else
                    {
                        Total = (Kubikasi * CrossDockPrice.PriceM3) * (1 - ((Discount ?? 0) / 100));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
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
                noKoliList.Clear();
                idsystem = string.Empty;
                Pengirim = string.Empty;
                Tujuan = string.Empty;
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
                await UpdateCrossDockKoliInbond();
                isModalVisible = false;
            } else
            {
                isModalVisible = false;
            }
            
            StateHasChanged();

        }
        private async Task SaveAsync()
        {
            try
            {
                isConfirmButtonClicked = true;
                isModalVisible = true;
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
                    var noKoliFirst = noKoliList[0];
                    await GetKoli(noKoliFirst);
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
                QueryModel<CrossDockInbondDetailData> dataDetail = new QueryModel<CrossDockInbondDetailData>();
                dataDetail.Data = new CrossDockInbondDetailData();
                dataDetail.Data.CrossDockInbondDetail.FromSiteId = IdSiteData.ToString();
                dataDetail.Data.CrossDockInbondDetail.FromSiteName = SiteNameData;
                dataDetail.Data.CrossDockInbondDetail.Id = koliSelected.Id;
                dataDetail.Data.CrossDockInbondDetail.Berat = berat;
                dataDetail.Data.CrossDockInbondDetail.Panjang = panjang;
                dataDetail.Data.CrossDockInbondDetail.Lebar = lebar;
                dataDetail.Data.CrossDockInbondDetail.Tinggi = tinggi;
                dataDetail.Data.CrossDockInbondDetail.Kubikasi = Kubikasi;
                dataDetail.Data.CrossDockInbondDetail.Total = Convert.ToInt32(Total);

                dataDetail.userEmail = loginService.activeUser.userName;

                var result = await CrossDockServices.UpdateCrossDockKoliInbond(loginService.activeUser.token, dataDetail);
                if (result.isSuccess == true)
                {
                    typeSiteVendor = true;
                    Berat = 0;
                    Panjang = 0;
                    Lebar = 0;
                    Tinggi = 0;
                    Kubikasi = 0;
                    Total = 0;
                    Tujuan = "";
                    Pengirim = "";
                    noKoliList.Clear();
                    CrossDockTypeFile.Clear();
                    idsystem = string.Empty;

                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Berhasil..!");
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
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
