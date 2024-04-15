using Microsoft.AspNetCore.Components;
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
using DocumentFormat.OpenXml.Spreadsheet;
using Header = SupplyChainApplication.Shared.MainModel.Monitoring.Header;
using Microsoft.JSInterop;

namespace SupplyChainApplication.Client.Pages.Monitoring.MD
{
    public partial class UpdateByUpload : ComponentBase
    {
       
        [Parameter]
        public string idHead { get; set; } = string.Empty;

        private IBrowserFile files;
        IBrowserFile FileImportans;
        private DataTable dataTable;
        private Detail detailss = new Detail();
        private string alertMessage = null;
        private string successMessage = null;
        private List<Detail> detailList = new List<Detail>();
        private List<FileMonitoring> filelist = new List<FileMonitoring>();
        private List<FileMonitoringDetail> filedetaillist = new List<FileMonitoringDetail>();
        private Header header = new Header();
        private Header headers = new Header();
        private byte[] dhata;
        string a = "f";
        private List<Header> headerList = new List<Header>();  
        private string _inputFileId = Guid.NewGuid().ToString();
        private string codeheader;
        private List<Detail> detaiavailable = new List<Detail>();
        private bool isLoading = false;
        private bool ModalConfirmUpload = false;

        private async Task GotoDetail()
        {
            navigate.NavigateTo($"/outstandingMD/detail/{idHead}");
            StateHasChanged();
        }
        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await Imonitoringservices.GetMasterGroup(loginService.activeUser.token);
            await Imonitoringservices.GetMasterEmail(loginService.activeUser.token);
            await LoadData();
            
            StateHasChanged();
            //reconsiled();
            isLoading = false;
        }
        private async Task GetAvailableDetail()
        {
            int idhead = Convert.ToInt32(Base64Decode(idHead));
            QueryModel<Id> req = new QueryModel<Id>();
            req.Data = new Id();
            req.Data.Ids = idhead;
            var data = await Imonitoringservices.GetDetail(req, loginService.activeUser.token);
            var result = data.Data.Where(x=>x.FeedbackIC.ToString() == "" && x.Feedback == "" && x.RemarkFromIC != "" && x.IdStatus == 1).ToList();
            detaiavailable.Clear();
            detaiavailable = result.ToList();
            Console.WriteLine();
        }
        internal string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }
        private async Task GetHeaders(string idhead)
        {
            try
            {
                idhead = Base64Decode(idhead);
                int inId = Convert.ToInt32(idhead);
                headers = new Header();
                QueryModel<string> reqDo = new QueryModel<string>();
                reqDo.Data = a;
                var dataheader = await Imonitoringservices.GetHeader(reqDo, loginService.activeUser.token);
                var headerWithId2 = dataheader.Data.FirstOrDefault(h => h.Id == inId);
                headers = headerWithId2; //= headerWithId2;
                codeheader = headers.IdCode;
            }
            catch (Exception ex)
            {

            }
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
        private async Task LoadData()
        {
            await GetHeaders(idHead);
            await GetAvailableDetail();
            StateHasChanged();
        }
        private async Task UploadFile(List<Detail> detail, Header head, List<FileMonitoring> file)
        {
            successMessage = null;
            alertMessage = null;
            await GetAvailableDetail();
            try
            {
                QueryModel<UpdateMDReq> querymodel = new QueryModel<UpdateMDReq>();
                querymodel.Data = new UpdateMDReq();
                querymodel.Data.fileContent = new byte[0]; 
                querymodel.Data.fileContent = dhata;
                querymodel.Data.Headers = new Header();
                querymodel.Data.Headers = headers;

                querymodel.Data.Details = new List<Detail>();
                foreach (var item in detailList)
                {
                    var cek = detaiavailable.FirstOrDefault(x => x.Id == item.Id);
                    if (cek != null)
                    {
                        Detail dt = new Detail();
                        dt.Id = item.Id;
                        dt.IdHeaderMonitoring = headers.Id;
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
                        dt.Reason = item.Reason;
                        querymodel.Data.Details.Add(dt);
                    }
                }

                querymodel.Data.FileMonitoringDetails = new List<FileMonitoringDetail>();
                querymodel.Data.FileMonitoringDetails = filedetaillist;


                string queryJson = JsonConvert.SerializeObject(querymodel);
                var resultt = await Imonitoringservices.UpdateMD(querymodel, loginService.activeUser.token);

                if (resultt != null && querymodel.Data.FileMonitoringDetails.Count > 0)
                {
                    successMessage = resultt.Data.Messages.ToString();
                }
                else
                {
                    alertMessage = resultt.ErrorMessage.ToString();
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            //ClearFile();
            header = new Header();
            filelist.Clear();
            FileImportans = null;
            detailList.Clear();
            filelist.Clear();
            ModalConfirmUpload = false;
            _inputFileId = Guid.NewGuid().ToString();
            StateHasChanged();
        }
        private async Task HandleFileSelected(InputFileChangeEventArgs e)
        {
            isLoading = true;

            alertMessage = null;
            successMessage = null;
            filelist.Clear();
            await GetAvailableDetail();
            FileMonitoring fm1 = new FileMonitoring();
            var ds = e.File.OpenReadStream(5242880);
            var filebytes = new byte[ds.Length];
            await ds.ReadAsync(filebytes, 0, filebytes.Length);
            dhata = filebytes;
            fm1.IdHeaderMonitoring = headers.Id;
            fm1.FileName = e.File.Name.ToString();
            fm1.FileType = "Excel";
            fm1.FilePath = "File Pathnya";
            fm1.Extention = Path.GetExtension(e.File.Name);
            fm1.Size = Convert.ToInt32(e.File.Size);
            filelist.Add(fm1);

            await SplitData(e.File, loginService.activeUser.userName);
            
            
            foreach (var filedet in detailList)
            {
                filedetaillist.Clear();
                FileMonitoringDetail fm2 = new FileMonitoringDetail();
                fm2.IdDetailMonitoring = filedet.Id;
                fm2.FileName = e.File.Name.ToString();
                fm2.FileType = "Excel";
                fm2.FilePath = "File Path detail";
                fm2.Extention = Path.GetExtension(e.File.Name);
                fm2.Size = Convert.ToInt32(e.File.Size);
                filedetaillist.Add(fm2);
            }
            if (filedetaillist.Count() == 0)
            {
                alertMessage = "Please use the correct template";
            }

            isLoading = false;
        }
        private async Task SplitData(IBrowserFile file, string Pengirim)
        {
            detailList.Clear();
            Detail Detail = new Detail();
            alertMessage = null;
            int tmpVal = 6;
            int val = 1;
            string idc = Base64Decode(idHead);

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
                            header.EmailTo = worksheet.Cell("B3").Value.ToString();
                            header.StatusRead = 0;

                            while (true)
                            {
                                var f = worksheet.Cell("F" + tmpVal).Value.ToString() ?? "".ToString();
                                Detail = new Detail();
                                tmpVal++;
                                if ((worksheet.Cell("F" + tmpVal).Value.ToString() != ""))
                                {
                                    header.IdCode = worksheet.Cell("B" + tmpVal).Value.ToString();
                                    Detail.Id = Convert.ToInt32(worksheet.Cell("B" + tmpVal).Value.ToString());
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
                                    else if (Detail.Feedback.Length == 0)
                                    {
                                        alertMessage = "Mohon isi kolom Feedback";
                                    }
                                    else if (Detail.FeedbackIC.Length > 0)
                                    {
                                        alertMessage = "Mohon kosongkan semua kolom Feedback IC";
                                    }
                                    else
                                    {

                                    }


                                    var cek = detaiavailable.FirstOrDefault(x => x.Id == Detail.Id);
                                    if (cek != null)
                                    {
                                        detailList.Add(Detail);
                                    }
                                }
                                else if (tmpVal == 1000)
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
            else if (file.Size > 50000)
            {
                alertMessage = "Maximal size 5mb";
            }
            else
            {
                alertMessage = "Another error, please check your file and detail";
            }
            StateHasChanged();
        }
        private async Task ClearFile()
        {
            _inputFileId = Guid.NewGuid().ToString();
            header = new Header();
            filelist.Clear();
            FileImportans = null;
            detailList.Clear();
            filelist.Clear();
            //alertMessage = null;
            StateHasChanged();
        }
        private async Task ConfirmUpdateUpload(bool choice)
        {
            ModalConfirmUpload = choice;
            StateHasChanged();
        }
    }
}
