using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using SupplyChainApplication.Client.Services.ElogBookServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.ELogBook;
using SupplyChainApplication.Shared.MainModel.Login;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using AntDesign.Charts;
using Irony;
using System.Globalization;

namespace SupplyChainApplication.Client.Pages.ELogBook
{
    public partial class DashboardLogBook : ComponentBase
    {
        List<SiteArea> SiteArea = new List<SiteArea>();
        List<LogBook> DataResult = new List<LogBook>();
        List<int> DataYear = new List<int>();
        string alertMessage = "";
        string SiteName = string.Empty;
        int IdSiteData = 0;
        int Year; 
        private bool isLoading = false;

        int DataIndex = -1;
        int DataIndePie = -1;

         //List<ChartSeries> Series = new List<ChartSeries>();
        string[] XAxisLabels;
        double[] DataPie;
        string[] LabelPie;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();
        List<object> ChartList = new List<object>();
        List<object> ChartList2 = new List<object>();
        object[] ChartDataMonth = new object[] { };
        object[] ChartDataYear = new object[] { };



        ColumnConfig ChartDataMonthConfig = new ColumnConfig()
        {
            IsGroup = true,
            XField = "month",
            YField = "valuedata",
            YAxis = new ValueAxis()
            {
                Min = 0,
            },
            Label = new ColumnViewConfigLabel()
            {
                Visible = true,
            },
            SeriesField = "type",
            ColorField = "type",
            Color = new string[] { "#1ca9e6", "#f88c24", "#24f859", "#2447f8" },
        };

        PieConfig ChartDataYearConfig = new PieConfig()
        {
            Radius = 0.8,
            AngleField = "value",
            ColorField = "type",
            Label = new PieLabelConfig()
            {
                Visible = true,
                Type = "inner",
            },
            Color = new string[] { "#9b59b6", "#16a085", "#c0392b", "#f1c40f" },
        };

        string activeKey { get; set; } = "1";

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            //_jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ELogBook/SummaryLogBookPages.razor.js");
            if (loginService.activeUser.location != string.Empty)
            {
                IdSiteData = Convert.ToInt32(loginService.activeUser.location);
                SiteName = loginService.locationName;
            }
            await LoadData();
          
           
            isLoading = false;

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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/DashboardLogBook")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/DashboardLogBook")).moduleId);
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

        private async Task LoadData()
        {
            try
            {
                DataResult.Clear();
                SiteArea.Clear();
                var resultdata = await LogBookServices.GetLogBookYear(IdSiteData.ToString(), loginService.activeUser.token);
                if (resultdata.Data != null)
                {
                    DataYear = resultdata.Data;
                }

                var resultdataSite = await LogBookServices.GetLogBookSite(loginService.activeUser.token);
                if (resultdataSite.Data != null)
                {
                    SiteArea = resultdataSite.Data;
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();
        }

        private async Task GetData()
        {
            try
            {
                DataResult.Clear();
                QueryModel<LogBookPagingFilter> data = new QueryModel<LogBookPagingFilter>();
                data.Data = new LogBookPagingFilter();
                data.Data.Year = Year;
                data.Data.IdSite = IdSiteData;

                var resultdata = await LogBookServices.GetLogBookDashboard(data, loginService.activeUser.token);
                if (resultdata.Data != null)
                {
                    DataResult = resultdata.Data;
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            StateHasChanged();
        }

        private async void ProcessDataMonth()
        {
            ChartDataMonth = new object[] { };
            StateHasChanged();
            await GetData();
            GetDataChartMonth();
            StateHasChanged();
        }

        private async void ProcessDataYear()
        {
            ChartDataYear = new object[] { };
            StateHasChanged();
            await GetData();
            GetDataChartYear();
            StateHasChanged();
        }

        private void getDataMonth()
        {

            //List<ChartSeries> seriesTMP = new List<ChartSeries>();
            //List<string> xasx = new List<string>();
            //List<double> DataPieTmp = new List<double>();
            //List<string> LabelPieTmp = new List<string>();

            //try
            //{
            //    var result = DataResult
            //     .Where(log => log.EventDate.Year == Year)
            //     .GroupBy(log => new { log.IdType, log.TypeName, log.EventDate.Month })
            //     .Select(group => new
            //     {
            //         IdType = group.Key.IdType,
            //         TypeName = group.Key.TypeName,
            //         Count = group.Count(),
            //         Month = group.Key.Month
            //     })
            //     .OrderBy(result => result.Month)
            //     .ThenBy(result => result.IdType)
            //     .ToList();

            //    result.DistinctBy(f => f.Month).ToList().ForEach(x =>
            //    {
            //        xasx.Add(new DateTime(Year, x.Month, 1).ToString("MMMM"));
            //    });

            //    result.DistinctBy(f => f.IdType).ToList().ForEach(x =>
            //    {
            //        List<double> valTMP = new();

            //        result.DistinctBy(fn => fn.Month).ToList().ForEach(xn =>
            //        {
            //            if (!result.Where(t => t.IdType == x.IdType && t.Month == xn.Month).Any())
            //            {
            //                valTMP.Add(0);
            //            }
            //            else
            //            {
            //                result.Where(t => t.IdType == x.IdType && t.Month == xn.Month).OrderBy(y => y.IdType).ToList().ForEach(z =>
            //                {
            //                    if (x.IdType == z.IdType)
            //                    {
            //                        valTMP.Add(z.Count);
            //                    }
            //                });
            //            }
            //        });

            //        seriesTMP.Add(new()
            //        {
            //            Name = x.TypeName.ToString(),
            //            Data = valTMP.ToArray()
            //        });
            //    });

            //    Series = seriesTMP;
            //    XAxisLabels = xasx.ToArray();


            //   //////////////////////--------Pie -------///////////////////////////////
            //    var groupedResult = result
            //                        .GroupBy(x => x.IdType)
            //                        .Select(group => new
            //                        {
            //                            IdType = group.Key,
            //                            TypeName = group.First().TypeName,
            //                            TotalCount = group.Sum(item => item.Count)
            //                        })
            //                        .ToList();

            //    groupedResult.ForEach(x =>
            //    {
            //        LabelPieTmp.Add(x.TypeName);
            //        DataPieTmp.Add(x.TotalCount);
            //    });

            //    List<string> EditLabelName = new List<string>();

            //    LabelPieTmp.ForEach(x =>
            //    {
            //        for(int i = 0; i < DataPieTmp.Count; i++)
            //        {
            //            double Total = DataPieTmp.Sum();
            //            double valPercentage = (DataPieTmp[i] / Total) * 100;
            //            EditLabelName.Add(LabelPieTmp[i] + " " + valPercentage.ToString("0.00") + "%");
            //        }
            //    });

            //    DataPie = DataPieTmp.ToArray();
            //    LabelPie = EditLabelName.ToArray();

            //    StateHasChanged();

            //}
            //catch (Exception ex)
            //{
            //    alertMessage =  ex.Message.ToString();
            //}
        }

        private async void GetSite(int idSite)
        {
            try
            {
                alertMessage = "";
                DataYear.Clear();
                DataPie = new double[0];
                ChartDataMonth = new object[] { };
                ChartDataYear = new object[] { };
                var data = SiteArea.Where(i => i.IdSite == idSite);
                if (data != null)
                {
                    foreach (var value in data)
                    {
                        IdSiteData = value.IdSite;
                        SiteName = value.SiteName;
                    }
                }
                var resultdata = await LogBookServices.GetLogBookYear(IdSiteData.ToString(), loginService.activeUser.token);
                if (resultdata.Data != null)
                {
                    DataYear = resultdata.Data;
                    Year = DataYear[0];
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }

            StateHasChanged();
        }

        private void GetDataChartMonth()
        {
            try
            {
                ChartList.Clear();

                var groupedData = DataResult
                                    .Where(log => log.EventDate.Year == Year)
                                    .GroupBy(log => new { Month = log.EventDate.Month, Year = log.EventDate.Year, TypeName = log.TypeName })
                                    .Select(group => new
                                    {
                                        Month = group.Key.Month,
                                        Year = group.Key.Year,
                                        TypeName = group.Key.TypeName,
                                        Count = group.Count(),
                                    }).OrderBy(result => (result.Month, result.TypeName));

                if (groupedData.Count() != 0)
                {
                    foreach (var group in groupedData)
                    {
                        var newData = new
                        {
                            type = group.TypeName,
                            month = GetMonthName(group.Month),
                            valuedata = Convert.ToDouble(group.Count),
                        };
                        ChartList.Add(newData);
                    }

                    ChartDataMonth = ChartList.ToArray();
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private void GetDataChartYear()
        {
            try
            {
                ChartList2.Clear();

                var groupedData = DataResult
                                    .Where(log => log.EventDate.Year == Year)
                                    .GroupBy(log => new { Year = log.EventDate.Year, TypeName = log.TypeName })
                                    .Select(group => new
                                    {
                                        Year = group.Key.Year,
                                        TypeName = group.Key.TypeName,
                                        Count = group.Count(),
                                    }).OrderBy(result => result.TypeName);

                if (groupedData.Count() != 0)
                {
                    foreach (var group in groupedData)
                    {
                        var newData = new
                        {
                            type = group.TypeName,
                            value = Convert.ToDouble(group.Count),
                        };
                        ChartList2.Add(newData);
                    }
                    ChartDataYear = ChartList2.ToArray();
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private string GetMonthName(int monthNumber)
        {
            if (monthNumber < 1 || monthNumber > 12)
            {
                throw new ArgumentOutOfRangeException(nameof(monthNumber), "Month number should be between 1 and 12.");
            }

            DateTimeFormatInfo dtfi = DateTimeFormatInfo.CurrentInfo;
            return dtfi.GetMonthName(monthNumber);
        }


        void OnTabChange(string key)
        {
            //Console.WriteLine($"tab change:{key}"); 
        }

        private void OnChangeType(ChangeEventArgs e)
        {
            Year = Convert.ToInt32(e.Value.ToString());
        }
    }
}
