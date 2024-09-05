using ClosedXML.Excel.Drawings;
using ClosedXML.Excel;
using ClosedXML.Graphics;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System.Data;
using SupplyChainApplication.Shared.MainModel.Monitoring;
using System.IO;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using SupplyChainApplication.Shared.DbModel;
using Newtonsoft.Json;
using Microsoft.JSInterop;
using DocumentFormat.OpenXml.Office2016.Drawing.Command;
using Microsoft.Extensions.Options;
using AntDesign;
using Header = SupplyChainApplication.Shared.MainModel.Monitoring.Header;
using static SupplyChainApplication.Client.Pages.ProjectPlanning.ProjectTaskPages;



namespace SupplyChainApplication.Client.Pages.Monitoring.IC
{
    public partial class UploadIC : ComponentBase
    {
        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        private IBrowserFile files;
        IBrowserFile FileImportans;
        private DataTable dataTable;
        private Detail detailss = new Detail();
        private string alertMessage = null;
        private string successMessage = null;
        private List<Detail> detailList = new List<Detail>();
        private List<FileMonitoring> filelist = new List<FileMonitoring>();
        private Header header = new Header();
        private byte[] dhata;
        private string _inputFileId = Guid.NewGuid().ToString();
        private bool isLoading = false;
        private List<GetMasterEmail> masterEmails = new List<GetMasterEmail>();
        private List<SelectEmail> selectEmails = new List<SelectEmail>();
        private List<GetMasterGroup> masterGroups = new List<GetMasterGroup>();
        private SelectEmail emailaja = new SelectEmail();
        private int selectedId = 1;
        private string pilihanemail = "";
        private string sender = "";
        private List<SelectEmail> recipient = new List<SelectEmail>();


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            recipient.Clear();
            sender = loginService.activeUser.userName;
            await SetEmailandGroup();
            isLoading = false;
            StateHasChanged();
        }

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

        private async Task UploadFile(List<Detail> detail, Header head, List<FileMonitoring> file)
        {
            isLoading = true;
            alertMessage = null;
            try
            {
                QueryModel<UploadICReq> querymodel = new QueryModel<UploadICReq>();
                querymodel.Data = new UploadICReq();
                querymodel.Data.to = head.EmailTo;
                querymodel.Data.Data = dhata;
                querymodel.Data.Headers = new Header();
                querymodel.Data.Headers = header;

                querymodel.Data.Details = new List<Detail>();
                foreach (var item in detailList) { 
                    Detail dt = new Detail();
                    dt.Id = item.Id;
                    dt.IdHeaderMonitoring = item.IdHeaderMonitoring;
                    dt.SiteCode = item.SiteCode;
                    dt.SiteName = item.SiteName;
                    dt.Category = item.Category;
                    dt.MasterBrand = item.MasterBrand;
                    dt.ItemCode = item.ItemCode;
                    dt.Description = item.Description;
                    dt.Quantity = item.Quantity;
                    dt.Value = item.Value;
                    dt.Groups = item.Groups;
                    dt.RemarkFromIC = item.RemarkFromIC;
                    dt.Feedback = item.Feedback;
                    dt.FeedbackIC = item.FeedbackIC;
                    dt.IdStatus = item.IdStatus;
                    querymodel.Data.Details.Add(dt);
                }

                querymodel.Data.FileMonitorings = new List<FileMonitoring>();
                foreach (var item in filelist)
                {
                    FileMonitoring ft = new FileMonitoring();
                    ft.IdHeaderMonitoring = item.IdHeaderMonitoring;
                    ft.FileName = item.FileName;
                    ft.FileType = item.FileType;
                    ft.FilePath = item.FilePath;
                    ft.Extention = item.Extention;
                    ft.Size = item.Size;
                    querymodel.Data.FileMonitorings.Add(ft);
                }

                
                string queryJson = JsonConvert.SerializeObject(querymodel);
                if (querymodel.Data.Details.Count() > 0 && querymodel.Data.FileMonitorings.Count() > 0)
                {
                    var resultt = await Imonitoringservices.UploadIC(querymodel, loginService.activeUser.token);
                    if (resultt != null)
                    {
                        successMessage = resultt.Data.Messages.ToString();
                    }
                    else
                    {
                        alertMessage = resultt.ErrorMessage.ToString();
                    }
                }
                else if (querymodel.Data.Details.Count() == 0 && querymodel.Data.FileMonitorings.Count() > 0)
                {
                    alertMessage = "Please re-check your File, count detail is 0";
                }
                else if (querymodel.Data.FileMonitorings.Count() == 0)
                {
                    alertMessage = "Please re-check your File, no file result";
                }
                else
                {
                    alertMessage = "Please re-check your File";
                }
            }
            catch(Exception ex)
            {
                alertMessage = ex.Message;
            }
            //ClearFile();
            header = new Header();
            filelist.Clear();
            FileImportans = null;
            detailList.Clear();
            filelist.Clear();
            _inputFileId = Guid.NewGuid().ToString();
            isLoading = false;
            StateHasChanged();
        }

        private async Task HandleFileSelected(InputFileChangeEventArgs e)
        {
            alertMessage = null;
            filelist.Clear();
            FileMonitoring fm1 = new FileMonitoring();
            var ds = e.File.OpenReadStream(5242880);
            var filebytes = new byte[ds.Length];
            await ds.ReadAsync(filebytes, 0, filebytes.Length);
            dhata = filebytes;
            fm1.IdHeaderMonitoring  = 0;
            fm1.FileName    =  e.File.Name.ToString();
            fm1.FileType    = "Excel";
            fm1.FilePath    =  "File Pathnya";
            fm1.Extention = Path.GetExtension(e.File.Name);
            fm1.Size = Convert.ToInt32(e.File.Size);
            filelist.Add(fm1);

            await SplitData(e.File, loginService.activeUser.userName);
        }

        private async Task SplitData(IBrowserFile file, string Pengirim)
        {
            detailList.Clear();
            Detail Detail = new Detail();
            alertMessage = null;
            int tmpVal = 6;
            int val = 1;

            if (file.Size <= 50000)
            {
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
                            var worksheet = workbook.Worksheet("MonitoringSheet");
                            
                            header.Id = 0;
                            header.IdCode = "asalan";
                            header.Email = Pengirim;
                            header.EmailTo = worksheet.Cell("B3").GetString();
                            header.StatusRead = 0;

                            while (true)
                            {
                                var f = worksheet.Cell("F" + tmpVal).Value.ToString() ?? "".ToString();
                                Detail = new Detail();
                                tmpVal++;
                                if ((worksheet.Cell("F" + tmpVal).Value.ToString() != ""))
                                {
                                    Detail.IdHeaderMonitoring = 0;
                                    Detail.Id = 0;
                                    Detail.SiteCode = Convert.ToInt32(worksheet.Cell("C" + tmpVal).Value.ToString());
                                    Detail.SiteName = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    Detail.Category = worksheet.Cell("E" + tmpVal).Value.ToString();
                                    Detail.MasterBrand = worksheet.Cell("F" + tmpVal).Value.ToString();
                                    Detail.ItemCode = worksheet.Cell("G" + tmpVal).Value.ToString();
                                    Detail.Description = worksheet.Cell("H" + tmpVal).Value.ToString();
                                    Detail.Quantity = Convert.ToDecimal(worksheet.Cell("I" + tmpVal).Value.ToString());
                                    Detail.Value = Convert.ToDecimal(worksheet.Cell("J" + tmpVal).Value.ToString());
                                    Detail.Groups = worksheet.Cell("K" + tmpVal).Value.ToString();
                                    Detail.RemarkFromIC = worksheet.Cell("L" + tmpVal).Value.ToString();
                                    Detail.Feedback = (worksheet.Cell("M" + tmpVal).Value.ToString() ?? "");
                                    Detail.FeedbackIC = (worksheet.Cell("N" + tmpVal).Value.ToString() ?? "");
                                    Detail.IdStatus = 1;
                                    if (Detail.SiteCode.ToString().Length == 0)
                                    {
                                        alertMessage = "Terdapat SITE CODE yang kosong";
                                    }
                                    else if (Detail.SiteName.Length == 0)
                                    {
                                        alertMessage = "Terdapat SITE NAME yang kosong";
                                    }
                                    else if (Detail.Category.Length == 0) 
                                    {
                                        alertMessage = "Terdapat SCATEGORY yang kosong";
                                    }
                                    else if (Detail.MasterBrand.Length == 0) 
                                    {
                                        alertMessage = "Terdapat SMASTER BRAND yang kosong";
                                    }
                                    else if (Detail.ItemCode.Length == 0) 
                                    {
                                        alertMessage = "Terdapat ITEM CODE yang kosong";
                                    }
                                    else if (Detail.Description.Length == 0) 
                                    {
                                        alertMessage = "Terdapat DESCRIPTION yang kosong";
                                    }
                                    else if (Detail.Quantity.ToString().Length == 0) 
                                    {
                                        alertMessage = "Terdapat QUANTITY yang kosong";
                                    }
                                    else if (Detail.Value.ToString().Length == 0) 
                                    {
                                        alertMessage = "Terdapat VALUE yang kosong";
                                    }
                                    else if (Detail.Feedback.Length > 0)
                                    {
                                        alertMessage = "Mohon kosongkan semua kolom Feedback MD";
                                    }
                                    else if (Detail.FeedbackIC.Length > 0)
                                    {
                                        alertMessage = "Mohon kosongkan semua kolom Feedback IC";
                                    }
                                    else
                                    {

                                    }
                                    detailList.Add(Detail);
                                }
                                else if (tmpVal == 1200)
                                {
                                    break;
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                    }
                    FileImportans = file;
                }
                catch (Exception ex)
                {
                    alertMessage = ex.Message.ToString();
                    throw;
                }
            }
            else if (!file.Name.Contains(".xlxs") || !file.Name.Contains(".xlx"))
            {
                alertMessage = "File type not allowed, please using Excel file";
            }
            else if (file.Size > 2097152)
            {
                alertMessage = "Maximal size 5mb";
            }
            else
            {
                alertMessage = "Another error, please check your file and detail";
            }

        }

        private async Task ClearFile()
        {
            _inputFileId = Guid.NewGuid().ToString();
            header = new Header();
            filelist.Clear();
            FileImportans = null;
            detailList.Clear();
            filelist.Clear();
            successMessage = null;
            alertMessage = null;
            StateHasChanged();
        }

        private async Task DownloadTempKosong()
        {
            QueryModel<string> req = new QueryModel<string>();
            req.userEmail = loginService.activeUser.userName;
            req.userActionDate = DateTime.Now;
            foreach (var h in recipient)
            {
                pilihanemail = string.Concat(pilihanemail + h.EmailName + ",");
            }

            req.Data = pilihanemail;
            var a = await Imonitoringservices.GetTempKosong(req, loginService.activeUser.token);
            string hournow = DateTime.Now.ToString("yyyyMMddHHmmss");
            if (a != null)
            {
                successMessage = "Download berhasil";
                using (var stream = new MemoryStream(a.Data))
                {
                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", "Monitoring_" + "CustUpload" + "_" + hournow + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", stream.ToArray());
                }
            }
            else
            {
                alertMessage = "Gagal donwload";
            }
        }

        private async Task SetEmailandGroup()
        {
            masterEmails.Clear();
            selectEmails.Clear();
            var emails = await Imonitoringservices.GetMasterEmail(loginService.activeUser.token);
            masterEmails = emails.Data;
            foreach (var f in masterEmails)
            {
                SelectEmail v = new SelectEmail();
                v.Id = f.Id;
                v.Name = f.Name;
                v.EmailName = f.EmailName;
                v.CategoryName = f.CategoryName;
                v.DivisionName = f.DivisionName;
                v.AuditUsername = f.AuditUsername;
                v.AuditDatetime = f.AuditDatetime;
                v.AuditActivity = f.AuditActivity;
                v.Selected = false;
                selectEmails.Add(v);
            }


            masterGroups.Clear();
            var groups = await Imonitoringservices.GetMasterGroup(loginService.activeUser.token);
            masterGroups = groups.Data;
            StateHasChanged();
        }

        private void addLine()
        {
            string email = "";
            var selectedOption = selectEmails.FirstOrDefault(x => x.Id == selectedId);
            emailaja = selectedOption;
            if (selectedOption != null)
            {
                email = selectedOption.EmailName;
                recipient.Add(selectedOption);
            }
            StateHasChanged();
        }

        private void deleteLine(SelectEmail data)
        {
            recipient.Remove(data);
            StateHasChanged();
        }
    }
}
