using Microsoft.AspNetCore.Mvc;
using SCDA.Models;
using SCDA.Models.DbModel;
using SCDA.Models.ELogBook;
using SCDA.Services;
using System.Data;
using static System.Net.WebRequestMethods;
using System.Collections.Generic;
using SCDA.Models.Stream;
using System.IO;


namespace SCDA.Controllers
{
    [Route("api/ELogBookDA")]
    [ApiController]
    public class ELogBookController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;
        private readonly string _conString;
        //private readonly string _conString2;
        private readonly string _RowsOfPageElogBook;
        ELogBookService ELogBookService = new ELogBookService();

        public ELogBookController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _conString = config.GetValue<string>("ConnectionStrings:SCDB");
            _RowsOfPageElogBook = config.GetValue<string>("Paging:RowsOfPageElogBook");
        }


        [HttpGet("GetCategoryDetail/{IdCategoryHeader}/{Area}")]
        public async Task<IActionResult> GetCategoryDetail(string IdCategoryHeader, string Area)
        {
            ResultModel<List<CategoryDetail>> res = new ResultModel<List<CategoryDetail>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CategoryDetail> Data = new List<CategoryDetail>();

            try
            {
                HeaderData = ELogBookService.GetCategoryDetail(_conString, IdCategoryHeader, Area);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CategoryDetail tmp = new CategoryDetail();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdCategoryHeader = Convert.ToInt32(dt["IdCategoryHeader"]);
                        tmp.CategoryDetailName = dt["CategoryDetailName"].ToString();
                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetCategoryHeader/{IdType}/{Area}")]
        public async Task<IActionResult> GetCategoryHeader(string IdType, string Area)
        {
            ResultModel<List<CategoryHeader>> res = new ResultModel<List<CategoryHeader>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CategoryHeader> Data = new List<CategoryHeader>();

            try
            {
                HeaderData = ELogBookService.GetCategoryHeader(_conString, IdType, Area);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CategoryHeader tmp = new CategoryHeader();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdType = Convert.ToInt32(dt["IdType"]);
                        tmp.CategoryName = dt["CategoryName"].ToString();
                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetLogBookSiteArea/{IdSite}")]
        public async Task<IActionResult> GetLogBookSiteArea(string IdSite)
        {
            ResultModel<SiteArea> res = new ResultModel<SiteArea>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            SiteArea Data = new SiteArea();
            try
            {
                HeaderData = ELogBookService.GetLogBookSiteArea(_conString, IdSite);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        SiteArea tmp = new SiteArea();
                        tmp.IdSite = Convert.ToInt32(dt["IdSite"]);
                        tmp.Area = Convert.ToInt32(dt["Area"]);
                        tmp.SiteName = dt["SiteName"].ToString();
                        Data = tmp;
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetLogBookSite")]
        public async Task<IActionResult> GetLogBookSite()
        {
            ResultModel<List<SiteArea>> res = new ResultModel<List<SiteArea>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<SiteArea> Data = new List<SiteArea>();
            try
            {
                HeaderData = ELogBookService.GetLogBookSite(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        SiteArea tmp = new SiteArea();
                        tmp.IdSite = Convert.ToInt32(dt["IdSite"]);
                        tmp.Area = Convert.ToInt32(dt["Area"]);
                        tmp.SiteName = dt["SiteName"].ToString();
                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetDivision/{IdEventOption}")]
        public async Task<IActionResult> GetDivision(string IdEventOption)
        {
            ResultModel<List<Division>> res = new ResultModel<List<Division>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<Division> Data = new List<Division>();

            try
            {
                HeaderData = ELogBookService.GetDivision(_conString, IdEventOption);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        Division tmp = new Division();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdEventOption = Convert.ToInt32(dt["IdEventOption"]);
                        tmp.DivisionName = dt["DivisionName"].ToString();
                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetInformationSource")]
        public async Task<IActionResult> GetInformationSource()
        {
            ResultModel<List<InformationSource>> res = new ResultModel<List<InformationSource>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<InformationSource> Data = new List<InformationSource>();

            try
            {
                HeaderData = ELogBookService.GetInformationSource(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        InformationSource tmp = new InformationSource();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.InformationName = dt["InformationName"].ToString();
                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetLocation/{Area}")]
        public async Task<IActionResult> GetLocation(string Area)
        {
            ResultModel<List<Location>> res = new ResultModel<List<Location>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<Location> Data = new List<Location>();

            try
            {
                HeaderData = ELogBookService.GetLocation(_conString, Area);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        Location tmp = new Location();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.LocationName = dt["LocationName"].ToString();
                        tmp.Area = Convert.ToInt32(dt["Area"]);
                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetPosition/{IdEventOption}")]
        public async Task<IActionResult> GetPosition(string IdEventOption)
        {
            ResultModel<List<Position>> res = new ResultModel<List<Position>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<Position> Data = new List<Position>();

            try
            {
                HeaderData = ELogBookService.GetPosition(_conString, IdEventOption);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        Position tmp = new Position();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdEventOption = Convert.ToInt32(dt["IdEventOption"]);
                        tmp.PostionName = dt["PositionName"].ToString();
                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetType")]
        public async Task<IActionResult> GetType()
        {
            ResultModel<List<TypeData>> res = new ResultModel<List<TypeData>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<TypeData> Data = new List<TypeData>();

            try
            {
                HeaderData = ELogBookService.GetType(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        TypeData tmp = new TypeData();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.TypeName = dt["TypeName"].ToString();
                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetLogBookStatus")]
        public async Task<IActionResult> GetLogBookStatus()
        {
            ResultModel<List<Status>> res = new ResultModel<List<Status>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<Status> Data = new List<Status>();

            try
            {
                HeaderData = ELogBookService.GetLogBookStatus(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        Status tmp = new Status();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.StatusName = dt["StatusName"].ToString();
                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetEventOption")]
        public async Task<IActionResult> GetEventOption()
        {
            ResultModel<List<EventOption>> res = new ResultModel<List<EventOption>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<EventOption> Data = new List<EventOption>();

            try
            {
                HeaderData = ELogBookService.GetEventOption(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        EventOption tmp = new EventOption();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.EventOptionName = dt["EventOptionName"].ToString();
                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetLogBookDetail/{IdSite}/{Id}")]
        public async Task<IActionResult> GetLogBookDetail(string IdSite, string Id)
        {
            ResultModel<LogBookData> res = new ResultModel<LogBookData>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            LogBookData Data = new LogBookData();

            try
            {
                HeaderData = ELogBookService.GetLogBookDetail(_conString, IdSite, Id);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        LogBook tmp = new LogBook();

                        var GetDataId = Data.LogBookFile.Where(id => id.Id == Convert.ToInt32(dt["Id"])).FirstOrDefault();

                        if (GetDataId == null)
                        {
                            tmp.Id = Convert.ToInt32(dt["Id"]);
                            tmp.IdCode = dt["IdCode"].ToString();
                            tmp.IdSite = Convert.ToInt32(dt["IdSite"]);
                            tmp.SiteName = dt["SiteName"].ToString();
                            tmp.IdStatus = Convert.ToInt32(dt["idStatus"]);
                            tmp.StatusName = dt["StatusName"].ToString();
                            tmp.EventDetail = dt["EventDetail"].ToString();
                            tmp.LocationName = (dt["LocationName"] != DBNull.Value) ? dt["LocationName"].ToString() : string.Empty;
                            tmp.TypeName = (dt["TypeName"] != DBNull.Value) ? dt["TypeName"].ToString() : string.Empty;
                            tmp.CategoryHeaderName = (dt["CategoryName"] != DBNull.Value) ? dt["CategoryName"].ToString() : string.Empty;
                            tmp.CategoryDetailName = (dt["CategoryDetailName"] != DBNull.Value) ? dt["CategoryDetailName"].ToString() : string.Empty;
                            tmp.PositionName = (dt["PositionName"] != DBNull.Value) ? dt["PositionName"].ToString() : string.Empty;
                            tmp.DivisionName = (dt["DivisionName"] != DBNull.Value) ? dt["DivisionName"].ToString() : string.Empty;
                            tmp.InformationName = (dt["InformationName"] != DBNull.Value) ? dt["InformationName"].ToString() : string.Empty;
                            tmp.EventDate =  (dt["EventDate"] != DBNull.Value) ? Convert.ToDateTime(dt["EventDate"]) : DateTime.MinValue;
                            tmp.EventTime = (dt["EventTime"] != DBNull.Value) ? Convert.ToDateTime(dt["EventTime"]) : DateTime.MinValue;
                            tmp.IdEventOption = (dt["IdEventOption"] != DBNull.Value) ? Convert.ToInt32(dt["IdEventOption"]) : 0;
                            tmp.EventOptionName = (dt["EventOptionName"] != DBNull.Value) ? dt["EventOptionName"].ToString() : string.Empty;

                            LogBookFile tmp2 = new LogBookFile();
                            tmp2.Id = (dt["IdFile"] != DBNull.Value) ? Convert.ToInt32(dt["IdFile"]) : 0;
                            tmp2.IdLogBook = (dt["IdLogBook"] != DBNull.Value) ? Convert.ToInt32(dt["IdLogBook"]) : 0;
                            tmp2.FileName = (dt["FileName"] != DBNull.Value) ? dt["FileName"].ToString() : string.Empty;
                            tmp2.FilePath = (dt["FilePath"] != DBNull.Value) ? dt["FilePath"].ToString() : string.Empty;

                            Data.LogBook = tmp;
                            Data.LogBookFile.Add(tmp2);

                        }
                        else
                        {
                            LogBookFile tmp2 = new LogBookFile();
                            tmp2.Id = (dt["IdFile"] != DBNull.Value) ? Convert.ToInt32(dt["IdFile"]) : 0;
                            tmp2.IdLogBook = (dt["IdLogBook"] != DBNull.Value) ? Convert.ToInt32(dt["IdLogBook"]) : 0;
                            tmp2.FileName = (dt["FileName"] != DBNull.Value) ? dt["FileName"].ToString() : string.Empty;
                            tmp2.FilePath = (dt["FilePath"] != DBNull.Value) ? dt["FilePath"].ToString() : string.Empty;

                            Data.LogBookFile.Add(tmp2);
                        }
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetLogBookTracking/{IdSite}/{Id}")]
        public async Task<IActionResult> GetLogBookTracking(string IdSite, string Id)
        {
            ResultModel<List<LogBookTracking>> res = new ResultModel<List<LogBookTracking>>();
            DataTable HeaderData = new DataTable();
            List<LogBookTracking> Data = new List<LogBookTracking>();
            IActionResult actionResult = null;


            try
            {
                HeaderData = ELogBookService.GetLogBookTracking(_conString, IdSite, Id);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        LogBookTracking Track = new LogBookTracking();

                        Track.Id = Convert.ToInt32(dt["Id"]);
                        Track.IdCode = dt["IdCode"].ToString();
                        Track.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        Track.StatusName = dt["StatusName"].ToString();
                        Track.ProcessDate = (DateTime)dt["AuditDateTime"];
                        Track.ProcessBy = dt["AuditUsername"].ToString();
                        Track.remark = dt["Remark"].ToString();
                        Data.Add(Track);

                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetLogBookYear/{IdSite}")]
        public async Task<IActionResult> GetLogBookYear(string IdSite)
        {
            ResultModel<List<int>> res = new ResultModel<List<int>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<int> Data = new List<int>();

            try
            {
                HeaderData = ELogBookService.GetLogBookYear(_conString, IdSite);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        if (dt["EventYear"] != DBNull.Value)
                        {
                            Data.Add(Convert.ToInt32(dt["EventYear"]));
                        }
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetLogBookFile/{IdSite}/{Id}")]
        public async Task<IActionResult> GetLogBookFile(string IdSite, string Id)
        {
            ResultModel<LogBookFile> res = new ResultModel<LogBookFile>();
            LogBookFile Data = new LogBookFile();
            DataTable HeaderData = new DataTable();
            IActionResult? actionResult = null;

            try
            {
                HeaderData = ELogBookService.GetLogBookFile(_conString, IdSite, Id);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        Data.Id = Convert.ToInt32(dt["Id"]);
                        Data.IdLogBook = Convert.ToInt32(dt["IdLogBook"]);
                        Data.FileName = dt["FileName"].ToString();
                        Data.FileType = dt["FileType"].ToString();
                        Data.FilePath = dt["FilePath"].ToString();
                        Data.Size = Convert.ToInt64(dt["Size"]);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetLogBook")]
        public async Task<IActionResult> GetLogBook(QueryModel<LogBookPagingFilter> data)
        {
            ResultModel<List<LogBook>> res = new ResultModel<List<LogBook>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<LogBook> Data = new List<LogBook>();

            try
            {
                HeaderData = ELogBookService.GetLogBook(_conString, data.Data.IdSite, data.Data.IdStatus, data.Data.PageNumber, _RowsOfPageElogBook, data.Data.Filter);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        LogBook tmp = new LogBook();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.IdSite = Convert.ToInt32(dt["IdSite"]);
                        tmp.SiteName = dt["SiteName"].ToString();
                        tmp.IdStatus = Convert.ToInt32(dt["idStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();
                        tmp.EventDetail = dt["EventDetail"].ToString();
                        tmp.CreatedBy = (dt["CreatedBy"] != DBNull.Value) ? dt["CreatedBy"].ToString() : string.Empty;
                        tmp.TypeName = (dt["TypeName"] != DBNull.Value) ? dt["TypeName"].ToString() : string.Empty;

                        Data.Add(tmp);

                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetLogBookDashboard")]
        public async Task<IActionResult> GetLogBookDashboard(QueryModel<LogBookPagingFilter> data)
        {
            ResultModel<List<LogBook>> res = new ResultModel<List<LogBook>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<LogBook> Data = new List<LogBook>();

            try
            {
                HeaderData = ELogBookService.GetLogBookDashboard(_conString, data.Data.IdSite, data.Data.Year);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        LogBook tmp = new LogBook();

                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.EventDate = (dt["EventDate"] != DBNull.Value) ? Convert.ToDateTime(dt["EventDate"]) : DateTime.MinValue;
                        tmp.EventTime = (dt["EventTime"] != DBNull.Value) ? Convert.ToDateTime(dt["EventTime"]) : DateTime.MinValue;
                        tmp.IdSite = Convert.ToInt32(dt["IdSite"]);
                        tmp.SiteName = dt["SiteName"].ToString();
                        tmp.IdLocation = (dt["IdLocation"] != DBNull.Value) ? Convert.ToInt32(dt["IdLocation"]) : 0;
                        tmp.LocationName = (dt["LocationName"] != DBNull.Value) ? dt["LocationName"].ToString() : string.Empty;
                        tmp.IdType = (dt["IdType"] != DBNull.Value) ? Convert.ToInt32(dt["IdType"]) : 0;
                        tmp.TypeName = (dt["TypeName"] != DBNull.Value) ? dt["TypeName"].ToString() : string.Empty;
                        tmp.IdCategoryHeader = (dt["IdCategoryHeader"] != DBNull.Value) ? Convert.ToInt32(dt["IdCategoryHeader"]) : 0;
                        tmp.CategoryHeaderName = (dt["CategoryName"] != DBNull.Value) ? dt["CategoryName"].ToString() : string.Empty;
                        tmp.IdCategoryDetail = (dt["IdCategoryDetail"] != DBNull.Value) ? Convert.ToInt32(dt["IdCategoryDetail"]) : 0;
                        tmp.CategoryDetailName = (dt["CategoryDetailName"] != DBNull.Value) ? dt["CategoryDetailName"].ToString() : string.Empty;
                        tmp.IdPosition = (dt["IdPosition"] != DBNull.Value) ? Convert.ToInt32(dt["IdPosition"]) : 0;
                        tmp.PositionName = (dt["PositionName"] != DBNull.Value) ? dt["PositionName"].ToString() : string.Empty;
                        tmp.IdDivision = (dt["IdDivision"] != DBNull.Value) ? Convert.ToInt32(dt["IdDivision"]) : 0;
                        tmp.DivisionName = (dt["DivisionName"] != DBNull.Value) ? dt["DivisionName"].ToString() : string.Empty;
                        tmp.IdInformationSource = (dt["IdInformationSource"] != DBNull.Value) ? Convert.ToInt32(dt["IdInformationSource"]) : 0;
                        tmp.InformationName = (dt["InformationName"] != DBNull.Value) ? dt["InformationName"].ToString() : string.Empty;
                        tmp.IdStatus = Convert.ToInt32(dt["idStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();

                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetLogBookTotalRow")]
        public async Task<IActionResult> GetLogBookTotalRow(QueryModel<LogBookPagingFilter> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ELogBookService.GetLogBookTotalRow(data.Data.IdSite, data.Data.IdStatus, _conString, _RowsOfPageElogBook, data.Data.Filter);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ListData = Convert.ToInt32(dt["NumberRows"]);
                    }

                    res.Data = ListData;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetLogBookALL")]
        public async Task<IActionResult> GetLogBookALL(QueryModel<LogBookPagingFilter> data)
        {
            ResultModel<List<LogBook>> res = new ResultModel<List<LogBook>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<LogBook> Data = new List<LogBook>();

            try
            {
                HeaderData = ELogBookService.GetLogBookALL(_conString, data.Data.PageNumber, _RowsOfPageElogBook, data.Data.Filter, data.Data.IdStatus);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        LogBook tmp = new LogBook();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.IdSite = Convert.ToInt32(dt["IdSite"]);
                        tmp.SiteName = dt["SiteName"].ToString();
                        tmp.IdStatus = Convert.ToInt32(dt["idStatus"]);
                        tmp.IdType = (dt["IdType"] != DBNull.Value) ? Convert.ToInt32(dt["IdType"]) : 0;
                        //tmp.StatusName = dt["StatusName"].ToString();
                        tmp.EventDetail = dt["EventDetail"].ToString();
                        tmp.CreatedBy = (dt["CreatedBy"] != DBNull.Value) ? dt["CreatedBy"].ToString() : string.Empty;
                       // tmp.TypeName = (dt["TypeName"] != DBNull.Value) ? dt["TypeName"].ToString() : string.Empty;

                        Data.Add(tmp);

                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetLogBookALLTotalRow")]
        public async Task<IActionResult> GetLogBookALLTotalRow(QueryModel<LogBookPagingFilter> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ELogBookService.GetLogBookALLTotalRow(_conString, _RowsOfPageElogBook, data.Data.Filter, data.Data.IdStatus);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ListData = Convert.ToInt32(dt["NumberRows"]);
                    }

                    res.Data = ListData;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("InsertLogBook")]
        public async Task<IActionResult> InsertLogBook(QueryModel<LogBookData> data)
        {
            ResultModel<QueryModel<LogBookData>> res = new ResultModel<QueryModel<LogBookData>>();
            IActionResult actionResult = null;

            try
            {
                DataTable GetData = ELogBookService.ListToDataTable<LogBookFile>(data.Data.LogBookFile, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = ELogBookService.InsertLogBook(data, GetData, _conString);
                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Insert Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateLogBookClosed")]
        public async Task<IActionResult> UpdateLogBookClosed(QueryModel<LogBook> data)
        {
            ResultModel<QueryModel<LogBook>> res = new ResultModel<QueryModel<LogBook>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ELogBookService.UpdateLogBookClosed(data, _conString);
                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }

            return actionResult;
        }

        [HttpPost("UpdateLogBookRejected")]
        public async Task<IActionResult> UpdateLogBookRejected(QueryModel<LogBook> data)
        {
            ResultModel<QueryModel<LogBook>> res = new ResultModel<QueryModel<LogBook>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ELogBookService.UpdateLogBookRejected(data, _conString);
                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }

            return actionResult;
        }

        [HttpPost("GetLogBookExport")]
        public async Task<IActionResult> GetLogBookExport(QueryModel<LogBook> data)
        {
            ResultModel<List<LogBook>> res = new ResultModel<List<LogBook>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<LogBook> Data = new List<LogBook>();

            try
            {
                HeaderData = ELogBookService.GetLogBookExport(_conString, data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        LogBook tmp = new LogBook();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.EventDate = (dt["EventDate"] != DBNull.Value) ? Convert.ToDateTime(dt["EventDate"]) : DateTime.MinValue;
                        tmp.EventTime = (dt["EventTime"] != DBNull.Value) ? Convert.ToDateTime(dt["EventTime"]) : DateTime.MinValue;
                        tmp.IdSite = Convert.ToInt32(dt["IdSite"].ToString());
                        tmp.SiteName = dt["SiteName"].ToString();
                        tmp.LocationName = dt["LocationName"] != DBNull.Value ? (dt["LocationName"]?.ToString() ?? string.Empty) : string.Empty;
                        tmp.TypeName =  dt["TypeName"] != DBNull.Value ? (dt["TypeName"]?.ToString() ?? string.Empty) : string.Empty;
                        tmp.CategoryHeaderName = dt["CategoryName"] != DBNull.Value ? (dt["CategoryName"]?.ToString() ?? string.Empty) : string.Empty;
                        tmp.CategoryDetailName = dt["CategoryDetailName"] != DBNull.Value ? (dt["CategoryDetailName"]?.ToString() ?? string.Empty) : string.Empty;
                        tmp.PositionName =  dt["PositionName"] != DBNull.Value ? (dt["PositionName"]?.ToString() ?? string.Empty) : string.Empty;
                        tmp.DivisionName = dt["DivisionName"] != DBNull.Value ? (dt["DivisionName"]?.ToString() ?? string.Empty) : string.Empty;
                        tmp.InformationName = dt["InformationName"] != DBNull.Value ? (dt["InformationName"]?.ToString() ?? string.Empty) : string.Empty;
                        tmp.StatusName = dt["StatusName"] != DBNull.Value ? (dt["StatusName"]?.ToString() ?? string.Empty) : string.Empty;
                        tmp.EventDetail = dt["EventDetail"] != DBNull.Value ? (dt["EventDetail"]?.ToString() ?? string.Empty) : string.Empty;
                        tmp.CreatedBy = dt["CreatedBy"] != DBNull.Value ? (dt["CreatedBy"]?.ToString() ?? string.Empty) : string.Empty;
                       
                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetLogBookExportALL")]
        public async Task<IActionResult> GetLogBookExportALL(QueryModel<LogBook> data)
        {
            ResultModel<List<LogBook>> res = new ResultModel<List<LogBook>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<LogBook> Data = new List<LogBook>();

            try
            {
                HeaderData = ELogBookService.GetLogBookExportALL(_conString, data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        LogBook tmp = new LogBook();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.EventDate = (dt["EventDate"] != DBNull.Value) ? Convert.ToDateTime(dt["EventDate"]) : DateTime.MinValue;
                        tmp.EventTime = (dt["EventTime"] != DBNull.Value) ? Convert.ToDateTime(dt["EventTime"]) : DateTime.MinValue;
                        tmp.IdSite = Convert.ToInt32(dt["IdSite"].ToString());
                        tmp.SiteName = dt["SiteName"].ToString();
                        tmp.LocationName = dt["LocationName"] != DBNull.Value ? (dt["LocationName"]?.ToString() ?? string.Empty) : string.Empty;
                        tmp.TypeName = dt["TypeName"] != DBNull.Value ? (dt["TypeName"]?.ToString() ?? string.Empty) : string.Empty;
                        tmp.CategoryHeaderName = dt["CategoryName"] != DBNull.Value ? (dt["CategoryName"]?.ToString() ?? string.Empty) : string.Empty;
                        tmp.CategoryDetailName = dt["CategoryDetailName"] != DBNull.Value ? (dt["CategoryDetailName"]?.ToString() ?? string.Empty) : string.Empty;
                        tmp.PositionName = dt["PositionName"] != DBNull.Value ? (dt["PositionName"]?.ToString() ?? string.Empty) : string.Empty;
                        tmp.DivisionName = dt["DivisionName"] != DBNull.Value ? (dt["DivisionName"]?.ToString() ?? string.Empty) : string.Empty;
                        tmp.InformationName = dt["InformationName"] != DBNull.Value ? (dt["InformationName"]?.ToString() ?? string.Empty) : string.Empty;
                        tmp.StatusName = dt["StatusName"] != DBNull.Value ? (dt["StatusName"]?.ToString() ?? string.Empty) : string.Empty;
                        tmp.EventDetail = dt["EventDetail"] != DBNull.Value ? (dt["EventDetail"]?.ToString() ?? string.Empty) : string.Empty;
                        tmp.CreatedBy = dt["CreatedBy"] != DBNull.Value ? (dt["CreatedBy"]?.ToString() ?? string.Empty) : string.Empty;

                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

    }
}
