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
    public partial class ReceiveWMSUpdateItemUOM : ComponentBase
    {
        private Guid inputFileId = Guid.NewGuid();
        IBrowserFile FileImport;
        private bool isLoading = false;
        private string alertMessage = "";
        public List<ReceiveWMSItemUOM> ReceiveWMSItemUOM = new List<ReceiveWMSItemUOM>();

        public ReceiveWMSItemUOM DetailItemVal = new ReceiveWMSItemUOM();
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

            ReceiveWMSItemUOM.Clear();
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
            ReceiveWMSItemUOM.Clear();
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


                    var distinctTrailerIds = ReceiveWMSItemUOM
                                                .Select(x => x.ItemNo)
                                                .Distinct()
                                                .ToList();

                    if (distinctTrailerIds.Count > 200)
                    {
                        Clear();
                        await NoticeWithIcon(NotificationType.Error, "Over Rows..! Maks TrailerId is 200..!");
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
            ReceiveWMSItemUOM Detail = new ReceiveWMSItemUOM();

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

                            if (worksheet.Cell("A" + tmpVal).Value.ToString() != "")
                            {
                                var detail = new ReceiveWMSItemUOM
                                {
                                    ReceiveItemUOMNewId = Guid.NewGuid().ToString(),
                                    SiteId = worksheet.Cell("A" + tmpVal).GetString(),
                                    SiteName = worksheet.Cell("B" + tmpVal).GetString(),
                                    CategoryName = worksheet.Cell("C" + tmpVal).GetString(),
                                    ItemNo = worksheet.Cell("D" + tmpVal).GetString(),
                                    Description = worksheet.Cell("E" + tmpVal).GetString(),
                                    ItemId = int.TryParse(worksheet.Cell("F" + tmpVal).GetString(), out var itemId) ? itemId : 0,
                                    QtyUm = worksheet.Cell("G" + tmpVal).GetString(),
                                    ConvertionQty = int.TryParse(worksheet.Cell("H" + tmpVal).GetString(), out var conv) ? conv : 0,
                                    Length = int.TryParse(worksheet.Cell("I" + tmpVal).GetString(), out var length) ? length : 0,
                                    Width = int.TryParse(worksheet.Cell("J" + tmpVal).GetString(), out var width) ? width : 0,
                                    Height = int.TryParse(worksheet.Cell("K" + tmpVal).GetString(), out var height) ? height : 0,
                                    Weight = int.TryParse(worksheet.Cell("L" + tmpVal).GetString(), out var weight) ? weight : 0,
                                    MovementClass = worksheet.Cell("N" + tmpVal).GetString(),
                                    Sequence = int.TryParse(worksheet.Cell("O" + tmpVal).GetString(), out var seq) ? seq : 0,
                                    TreatPercent = ParsePercent(worksheet.Cell("P" + tmpVal).GetString()),
                                    TreatLoose = IsTrue(worksheet.Cell("Q" + tmpVal).GetString()),
                                    DimensionUm = worksheet.Cell("R" + tmpVal).GetString(),
                                    WeightUm = worksheet.Cell("S" + tmpVal).GetString(),
                                    Status = 10,
                                    AuditUserName = loginService.activeUser.userName,
                                    AuditDateTime = DateTime.Now,
                                    AuditActivity = "Import Excel"
                                };

                                ReceiveWMSItemUOM.Add(detail);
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

        private int ParsePercent(string val)
        {
            if (string.IsNullOrWhiteSpace(val)) return 0;
            val = val.Replace("%", "").Trim();
            return int.TryParse(val, out var result) ? result : 0;
        }

        private bool IsTrue(string val)
        {
            bool result = false;
            if (val == "Yes")
            {
                result = true;
            }
            return result;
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
            try
            {
                QueryModel<ReceiveWMSItemUOMData> Tmp = new QueryModel<ReceiveWMSItemUOMData>();
                Tmp.Data = new ReceiveWMSItemUOMData();

                if (ReceiveWMSItemUOM.Count != 0)
                {
                    Tmp.Data.ReceiveWMSItemUOM = ReceiveWMSItemUOM;

                    var result = await ReceiveWMSServices.itemUnitOfMeasuresApiUpdate(loginService.activeUser.token, Tmp);
                    if (result.isSuccess == true)
                    {
                        navigate.NavigateTo("/ReceiveWMSUpdateItemUOMPage");
                        StateHasChanged();
                    }
                    else
                    {
                        await NoticeWithIcon(NotificationType.Error, result.ErrorMessage);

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

            var data = await ReceiveWMSServices.GetReceiveWMSTemplateUOM(loginService.activeUser.token, stringTmp);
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

        private void DetailItem(ReceiveWMSItemUOM data)
        {
            DetailItemVal = ReceiveWMSItemUOM.Where(x => x.ReceiveItemUOMNewId == data.ReceiveItemUOMNewId).FirstOrDefault();
        }
    }
}
