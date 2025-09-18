using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using SupplyChainApplication.Shared.MainModel.ReceiveWMS;
using SupplyChainApplication.Shared.DbModel;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;
using SupplyChainApplication.Shared.MainModel.Stream;
using SupplyChainApplication.Shared.MainModel;
using ClosedXML.Excel;
using System.Xml.Linq;
using ClosedXML.Graphics;
using System.IO;
using ClosedXML.Excel.Drawings;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using SupplyChainApplication.Shared.MainModel.Login;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Linq;
using System.ComponentModel;
using AntDesign;
using SupplyChainApplication.Client.Services.ImportTrackingV2;
using OneOf.Types;
using Microsoft.JSInterop;

namespace SupplyChainApplication.Client.Pages.ReceiveWMS
{
    public partial class ReceiveWMSUploadTrailer : ComponentBase
    {
        private Guid inputFileId = Guid.NewGuid();
        IBrowserFile FileImport;
        private bool isLoading = false;
        private string alertMessage = "";
        public List<ReceiveWMSTrailer> ReceiveWMSTrailer = new List<ReceiveWMSTrailer>();
        private bool isModalVisible = false;
        private bool isConfirmButtonClicked = false;
        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();
        private IJSObjectReference _jsModule;

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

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
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ImportTrackingV2/DetailProformaInvoice.razor.js");
            isLoading = false;
        }

        private async void Clear()
        {
            isLoading = true;
         
            ReceiveWMSTrailer.Clear();
            alertMessage = string.Empty;
            inputFileId = Guid.NewGuid();
    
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/UploadTrailer")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/UploadTrailer")).moduleId);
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

        private async Task NoticeWithIcon(NotificationType type, string Desc)
        {
            await _notice.Open(new NotificationConfig()
            {
                Message = "Notification",
                Description = Desc,
                Duration = 3,
                NotificationType = type
            });
        }


        public async Task OnInputFileChange(InputFileChangeEventArgs e)
        {
            isLoading = true;
            alertMessage = string.Empty;
            ReceiveWMSTrailer.Clear();
            try
            {
                if (e.File != null && e.File.Size > 5242880)
                {
                    Clear();
                    await NoticeWithIcon(NotificationType.Error, "Maximum File Size 5Mb !");
                }
                else
                {
                    Regex regex = new Regex(".+\\.xlsx", RegexOptions.Compiled);
                    if (!regex.IsMatch(e.File.Name))
                    {
                        Clear();
                        await NoticeWithIcon(NotificationType.Error, "Only Excel File !");
                    }
                    else
                    {
                        await SplitExcel(e.File);
                    }


                    var distinctTrailerIds = ReceiveWMSTrailer
                                                .Select(x => x.TrailerId)
                                                .Distinct()
                                                .ToList();

                    if (distinctTrailerIds.Count > 50)
                    {
                        Clear();
                        await NoticeWithIcon(NotificationType.Error, "Over Rows..! Maks TrailerId is 50..!");
                        StateHasChanged();
                    }
                    else
                    {
                        FileImport = e.File;
                    }
                }

            }
            catch (Exception ex)
            {
                Clear();
                await NoticeWithIcon(NotificationType.Error, ex.Message.ToString());
            }
            isLoading = false;
        }

        private async Task SplitExcel(IBrowserFile file)
        {
            ReceiveWMSTrailer Detail = new ReceiveWMSTrailer();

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

                            Detail = new ReceiveWMSTrailer();


                            if (worksheet.Cell("A" + tmpVal).Value.ToString() != "")
                            {
                                Detail.ReceiveTrailerId = Guid.NewGuid().ToString();
                                Detail.Warehouse = loginService.activeUser.location;
                                Detail.TONo = worksheet.Cell("A" + tmpVal).Value.ToString();
                                Detail.LMNo = worksheet.Cell("B" + tmpVal).Value.ToString();
                                Detail.TRNo = worksheet.Cell("C" + tmpVal).Value.ToString();
                                Detail.GINo = worksheet.Cell("D" + tmpVal).Value.ToString();
                                string GetIrn = worksheet.Cell("E" + tmpVal).Value.ToString();
                                GetIrn = new string(GetIrn.Where(char.IsDigit).ToArray());
                                Detail.InternalReceiptNo = int.TryParse(GetIrn, out var val) ? val : 0;
                                //Detail.InternalReceiptNo = int.TryParse(worksheet.Cell("E" + tmpVal)?.Value.ToString(), out var val) ? val : 0;
                                Detail.TrailerId = worksheet.Cell("F" + tmpVal).Value.ToString();
                                Detail.Status = 10;
                                Detail.AuditUserName = loginService.activeUser.userName;

                                ReceiveWMSTrailer.Add(Detail);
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

        private void ApproveHeaderAsync()
        {
            isConfirmButtonClicked = true;
            isModalVisible = true;
            StateHasChanged();
        }

        private async Task HandleUserChoiceAsync(bool choice)
        {


            if (choice == true && isConfirmButtonClicked == true)
            {
                await UploadFile();
            }

            isModalVisible = false;
            StateHasChanged();

        }

        private async Task UploadFile()
        {
            isLoading = true;
            bool valCheck = false;
            try
            {
                var groupedData = ReceiveWMSTrailer.GroupBy(x => x.TrailerId).Select(g => new
                {
                    TrailerId = g.Key,
                    Items = g.ToList()
                }).ToList();

                foreach (var group in groupedData)
                {
                    QueryModel<ReceiveWMSHeader> TmpTrailer = new QueryModel<ReceiveWMSHeader>();
                    TmpTrailer.Data = new();
                    TmpTrailer.Data.TrailerId = group.TrailerId;
                    TmpTrailer.Data.Warehouse = loginService.activeUser.location;

                    var ValResult = await ReceiveWMSServices.GetReceiveWMSCheckTrailerId(loginService.activeUser.token, TmpTrailer);
                    if (ValResult.isSuccess == true)
                    {
                        if (ValResult.Data == true)
                        {
                            await NoticeWithIcon(NotificationType.Error, "Trailer Id " + group.TrailerId + " already exist..!"  );
                            valCheck = true;
                            break;
                        }
                    }
                    else
                    {
                        await NoticeWithIcon(NotificationType.Error, ValResult.ErrorMessage);

                    }
                }

                if (valCheck == false)
                {
                    QueryModel<ReceiveWMSTrailerData> Tmp = new QueryModel<ReceiveWMSTrailerData>();
                    Tmp.Data = new ReceiveWMSTrailerData();

                    if (ReceiveWMSTrailer.Count != 0)
                    {
                        Tmp.Data.ReceiveWMSTrailer = ReceiveWMSTrailer;

                        var result = await ReceiveWMSServices.AssignedToTrailerId(loginService.activeUser.token, Tmp);
                        if (result.isSuccess == true)
                        {
                            navigate.NavigateTo("/ReceiveWMSTrailerPage");
                            StateHasChanged();
                        }
                        else
                        {
                            await NoticeWithIcon(NotificationType.Error, result.ErrorMessage);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            Clear();
            isLoading = false;
            StateHasChanged();
        }

        private async Task TemplateUpload()
        {
            isLoading = true;
            alertMessage = null;

            QueryModel<string> stringTmp = new QueryModel<string>();
            stringTmp.Data = string.Empty;

            var data = await ReceiveWMSServices.GetReceiveWMSTemplateUploadTrailer(loginService.activeUser.token, stringTmp);
            if (data.Data != null)
            {
                var contentType = new MemoryStream(data.Data);
                using var streamRef = new DotNetStreamReference(stream: contentType);
                string filename = DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
            }
            else
            {
                alertMessage = data.ErrorMessage.ToString();
            }


            isLoading = false;
        }
    }
}
