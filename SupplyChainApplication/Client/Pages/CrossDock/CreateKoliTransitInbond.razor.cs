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
    public partial class CreateKoliTransitInbond : ComponentBase
    {
        public string? alertMessage = "";
        List<CrossDockTypeFile> CrossDockTypeFile = new List<CrossDockTypeFile>();
        private CrossDockHeader CrossDockHeader = new CrossDockHeader();
        private CrossDockInbondDetail CrossDockInbondDetailTmp = new CrossDockInbondDetail();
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

        int Type = 0;
        decimal Berat = 0;
        decimal Panjang = 0;
        decimal Lebar = 0;
        decimal Tinggi = 0;
        decimal Kubikasi = 0;
        decimal Total = 0;

        string NoKoli = "";
        string awawa = "";
        private IJSObjectReference _jsModule;

        public string nokoli
        {
            get => NoKoli;
            set => NoKoli = value;
        }

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/CrossDock/CreateKoliTransitInbond.razor.js");
            await GetPriv();
            //await LoadMaster();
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/CreateKoliTransitInbond")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/CreateKoliTransitInbond")).moduleId);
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

        private async Task SaveAsync()
        {
            try
            {
                isConfirmButtonClicked = true;
                isModalVisible = true;
                //var data = CrossDockTypeFile.Where(type => type.FileName == string.Empty).ToList();
                //if (data.Count() == 0 && CrossDockTypeFile.Count != 0)
                //{
                //    isConfirmButtonClicked = true;
                //    isModalVisible = true;
                //}
                //else
                //{
                //    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "File kosong..!");
                //}
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();
        }

        private void Clearsync()
        {
            try
            {
                CrossDockInbondDetailTmp = new CrossDockInbondDetail();
                CrossDockHeader = new CrossDockHeader();
                CrossDockTypeFile.Clear();
                nokoli = string.Empty;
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
                        await KoliInbondTransite();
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

        private async Task KoliInbondTransite()
        {
            isLoading = true;
            try
            {
                QueryModel<CrossDockHeaderTransitData> dataDetail = new QueryModel<CrossDockHeaderTransitData>();
                dataDetail.Data = new CrossDockHeaderTransitData();

                dataDetail.Data.CrossDockHeaderTransit.FromSiteId = CrossDockHeader.FromSiteId;
                dataDetail.Data.CrossDockHeaderTransit.FromSiteName = CrossDockHeader.FromSiteName;
                dataDetail.Data.CrossDockHeaderTransit.ToSiteId = loginService.activeUser.location;
                dataDetail.Data.CrossDockHeaderTransit.ToSiteName = loginService.locationName;
                dataDetail.Data.CrossDockHeaderTransit.CrossDockInbondDetailId = CrossDockInbondDetailTmp.Id;
                dataDetail.Data.CrossDockHeaderTransit.Id = CrossDockHeader.Id;
                dataDetail.Data.CrossDockTypeFile = CrossDockTypeFile;
                dataDetail.userEmail = loginService.activeUser.userName;

                var result = await CrossDockServices.InsertCrossDockTransitInbondDetail(loginService.activeUser.token, dataDetail);
                if (result.isSuccess == true)
                {
                    CrossDockInbondDetailTmp = new CrossDockInbondDetail();
                    CrossDockHeader = new CrossDockHeader();
                    CrossDockTypeFile.Clear();
                    nokoli = string.Empty;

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

        private async Task HandleInputIdSystem(ChangeEventArgs e)
        {
            nokoli = e.Value.ToString();
            await GetCrossDockHeader(nokoli);

            StateHasChanged();
        }

        private async Task GetCrossDockHeader(string NoKoli)
        {
            try
            {
                CrossDockInbondDetailTmp = new CrossDockInbondDetail();

                QueryModel<CrossDockInbondDetail> CrossDockInbondDetail = new QueryModel<CrossDockInbondDetail>();
                CrossDockInbondDetail.Data = new CrossDockInbondDetail();
                CrossDockInbondDetail.Data.NoKoli = NoKoli;
                CrossDockInbondDetail.Data.FromSiteId = NoKoli.Substring(2, 5);
                CrossDockInbondDetail.Data.IdStatus = 5;
                CrossDockInbondDetail.Data.SourceSiteId = loginService.activeUser.location;

                var data = await CrossDockServices.GetCrossDockInbondDetailNoKoli(loginService.activeUser.token, CrossDockInbondDetail);
                if (data.Data != null)
                {
                    CrossDockInbondDetailTmp = data.Data.FirstOrDefault();
                }


                CrossDockHeader = new CrossDockHeader();
                QueryModel<CrossDockHeaderData> dataDetail = new QueryModel<CrossDockHeaderData>();
                dataDetail.Data = new CrossDockHeaderData();

                dataDetail.Data.CrossDockHeader.FromSiteId = NoKoli.Substring(2, 5);
                dataDetail.Data.CrossDockHeader.Id = CrossDockInbondDetailTmp.CrossDockHeaderId;

                var result = await CrossDockServices.GetCrossDockHeaderId(loginService.activeUser.token, dataDetail);
                if (result.Data != null)
                {
                    CrossDockHeader = result.Data;
                }



            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
    }
}
