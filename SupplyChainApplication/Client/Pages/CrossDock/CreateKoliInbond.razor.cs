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

namespace SupplyChainApplication.Client.Pages.CrossDock
{
    public partial class CreateKoliInbond : ComponentBase
    {
        public string? alertMessage = "";
        List<CrossDockTypeFile> CrossDockTypeFile = new List<CrossDockTypeFile>();
        private CrossDockHeader CrossDockHeader = new CrossDockHeader();
        private CrossDockPrice CrossDockPrice = new CrossDockPrice();
        List<CrossDockVendor> CrossDockVendor = new List<CrossDockVendor>();
        private Guid inputFileId = Guid.NewGuid();
        private bool isModalVisible = false;
        private bool userChoice;
        private bool isConfirmButtonClicked = false;
        private bool isLoading = false;
        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();
        int IdSiteData = 0;
        string SiteNameData = "";
        string IdCode = "";
        bool CheckSiteSelected = true;

        int Type = 1;
        decimal? Discount = 0;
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
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/CrossDock/CreateKoliOutbond.razor.js");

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
            idsystem = e.Value.ToString();
            await GetCrossDockHeader(idsystem);
          
            StateHasChanged();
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

        private async Task GetCrossDockHeader(string IdCode)
        {
            try
            {
                CrossDockHeader = new CrossDockHeader();
                QueryModel<CrossDockHeaderData> dataDetail = new QueryModel<CrossDockHeaderData>();
                dataDetail.Data = new CrossDockHeaderData();

                dataDetail.Data.CrossDockHeader.FromSiteId = IdSiteData.ToString();
                dataDetail.Data.CrossDockHeader.IdCode = IdCode;

                var result = await CrossDockServices.GetCrossDockHeaderIdCode(loginService.activeUser.token, dataDetail);
                if (result.Data != null)
                {
                    CrossDockHeader = result.Data;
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
                        typeSiteVendor = false;
                        Berat = 0;
                        Panjang = 0;
                        Lebar = 0;
                        Tinggi = 0;
                        Kubikasi = 0;
                        Total = 0;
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
            try
            {
                userChoice = choice;

                if (choice == true && isConfirmButtonClicked == true)
                {
                    if (CrossDockHeader.IdCode != string.Empty)
                    {
                        await CreteKoliInbond();
                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data Tidak ditemukan..!");
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isModalVisible = false;
            StateHasChanged();

        }
        //penyakitnya ada disini
        private async Task SaveAsync()
        {
            try
            {
                var data = CrossDockTypeFile.Where(type => type.FileName == string.Empty).ToList();

                if (
                    (typeSiteVendor == false && data.Count == 0 && CrossDockTypeFile.Count != 0 && Total != 0) ||
                    (typeSiteVendor == true && data.Count == 0 && CrossDockTypeFile.Count != 0 && Total == 0)
                )
                {
                    isConfirmButtonClicked = true;
                    isModalVisible = true;
                }
                else
                {
                    await _jsModule.InvokeVoidAsync("showAlert", "File kosong..!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message); // optional log
            }

            StateHasChanged();


        }

        private async Task CreteKoliInbond()
        {
            isLoading = true;
            try
            {
                QueryModel<CrossDockInbondDetailData> dataDetail = new QueryModel<CrossDockInbondDetailData>();
                dataDetail.Data = new CrossDockInbondDetailData();

                dataDetail.Data.CrossDockInbondDetail.FromSiteId = IdSiteData.ToString();
                dataDetail.Data.CrossDockInbondDetail.FromSiteName = SiteNameData;
                dataDetail.Data.CrossDockInbondDetail.CrossDockHeaderId = CrossDockHeader.Id;
                dataDetail.Data.CrossDockInbondDetail.NoKoli = "KL" + IdSiteData.ToString() + DateTime.Now.ToString("yyyyMMddHHmmss");
                dataDetail.Data.CrossDockInbondDetail.Type = Convert.ToInt16(Type);
                dataDetail.Data.CrossDockInbondDetail.Berat = berat;
                dataDetail.Data.CrossDockInbondDetail.Panjang = panjang;
                dataDetail.Data.CrossDockInbondDetail.Lebar = lebar;
                dataDetail.Data.CrossDockInbondDetail.Tinggi = tinggi;
                dataDetail.Data.CrossDockInbondDetail.Kubikasi = Kubikasi;
                dataDetail.Data.CrossDockInbondDetail.Total = Convert.ToInt32(Total);
                dataDetail.Data.CrossDockTypeFile = CrossDockTypeFile;

                dataDetail.userEmail = loginService.activeUser.userName;

                var result = await CrossDockServices.InsertCrossDockInbondDetail(loginService.activeUser.token, dataDetail);
                if (result.isSuccess == true)
                {
                    typeSiteVendor = true;
                    Berat = 0;
                    Panjang = 0;
                    Lebar = 0;
                    Tinggi = 0;
                    Kubikasi = 0;
                    Total = 0;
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


        public async Task OnInputFileChange(InputFileChangeEventArgs e, int Id)
        {
            try
            {
                if (e.File.Size <= 5242880) // 5 MB limit
                {
                    var newData = CrossDockTypeFile.FirstOrDefault(x => x.Id == Id);
                    if (newData == null) return;

                    using var datafile = e.File.OpenReadStream(5242880); // open stream with max size
                    var fileBytes = new byte[e.File.Size];
                    await datafile.ReadAsync(fileBytes, 0, (int)e.File.Size);

                    newData.Id = Id;
                    newData.fileContent = fileBytes;
                    newData.FileName = e.File.Name;
                    newData.Size = (int)e.File.Size;
                }
                else
                {
                    //alertMessageUpload = "The data file must not exceed 5 MB.";
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message; // better error handling
            }
            StateHasChanged();
        }
        private void HandleTypeChange(ChangeEventArgs args)
        {
            Type = Convert.ToInt32( args.Value?.ToString());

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
                    else {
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

    }

}
