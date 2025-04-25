using ClosedXML.Excel;
using SCBR.Models.Shrinkage;
using SCBR.Models;
using System.Runtime.InteropServices;

namespace SCBR.Services
{
    public class ShrinkageService
    {
        public async Task<byte[]> TemplateTarget(List<ShrinkageMasterDalkot> ShrinkageMasterDalkot, List<ShrinkageMasterDCLog> ShrinkageMasterDCLog,
            List<ShrinkageMasterKorwil> ShrinkageMasterKorwil, List<ShrinkageMasterMonth> ShrinkageMasterMonth, List<ShrinkageMasterRM> ShrinkageMasterRM, 
            List<ShrinkageMasterSite> ShrinkageMasterSite, List<ShrinkageMasterYear> ShrinkageMasterYear)
        {
            byte[]? result = null;
            int inttmp = 1;
            int row = 2;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("TargetShrinkage");

                    worksheet.Cell(1, 1).Value = "SiteCode";
                    worksheet.Cell(1, 2).Value = "Month";
                    worksheet.Cell(1, 3).Value = "Year";
                    worksheet.Cell(1, 4).Value = "CategorySite";
                    worksheet.Cell(1, 5).Value = "RM";
                    worksheet.Cell(1, 6).Value = "Korwil";
                    worksheet.Cell(1, 7).Value = "DCLogName";
                    worksheet.Cell(1, 8).Value = "TargetKnownLossValue";
                    worksheet.Cell(1, 9).Value = "TargetUnknownLossValue";


                    IXLRange Site = await SetMasterSite(workbook, ShrinkageMasterSite);
                    for (int col = 2; col <= 5000; col++)
                    {
                        worksheet.Cell(col, 1).SetDataValidation().List(Site);
                    }

                    IXLRange Month = await SetMasterMonth(workbook, ShrinkageMasterMonth);
                    for (int col = 2; col <= 5000; col++)
                    {
                        worksheet.Cell(col, 2).SetDataValidation().List(Month);
                    }

                    IXLRange Year = await SetMasterYear(workbook, ShrinkageMasterYear);
                    for (int col = 2; col <= 5000; col++)
                    {
                        worksheet.Cell(col, 3).SetDataValidation().List(Year);
                    }

                    IXLRange Dalkot = await SetMasterDalkot(workbook, ShrinkageMasterDalkot);
                    for (int col = 2; col <= 5000; col++)
                    {
                        worksheet.Cell(col, 4).SetDataValidation().List(Dalkot);
                    }

                    IXLRange RM = await SetMasterRM(workbook, ShrinkageMasterRM);
                    for (int col = 2; col <= 5000; col++)
                    {
                        worksheet.Cell(col, 5).SetDataValidation().List(RM);
                    }

                    IXLRange Korwil = await SetMasterKorwil(workbook, ShrinkageMasterKorwil);
                    for (int col = 2; col <= 5000; col++)
                    {
                        worksheet.Cell(col, 6).SetDataValidation().List(Korwil);
                    }

                    IXLRange DCLog = await SetMasterDCLog(workbook, ShrinkageMasterDCLog);
                    for (int col = 2; col <= 5000; col++)
                    {
                        worksheet.Cell(col, 7).SetDataValidation().List(DCLog);
                    }

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;
                        result = stream.ToArray();
                    }


                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                throw;
            }
            return result;

        }


        public async Task<byte[]> TemplateDCLog(List<ShrinkageMasterDCLog> ShrinkageMasterDCLog,
            List<ShrinkageMasterMonth> ShrinkageMasterMonth, List<ShrinkageMasterSite> ShrinkageMasterSite, List<ShrinkageMasterYear> ShrinkageMasterYear)
        {
            byte[]? result = null;
            int inttmp = 1;
            int row = 2;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("SOS DCLOG");

                    worksheet.Cell(1, 1).Value = "DCLogName";
                    worksheet.Cell(1, 2).Value = "DCCode";
                    worksheet.Cell(1, 3).Value = "SiteCode";
                    worksheet.Cell(1, 4).Value = "Month";
                    worksheet.Cell(1, 5).Value = "Year";

                    IXLRange DCLog = await SetMasterDCLog(workbook, ShrinkageMasterDCLog);
                    for (int col = 2; col <= 5000; col++)
                    {
                        worksheet.Cell(col, 1).SetDataValidation().List(DCLog);
                    }

                    IXLRange Site1 = await SetMasterSite(workbook, ShrinkageMasterSite.Where(x => x.SiteName.Contains("DC")).ToList());
                    for (int col = 2; col <= 5000; col++)
                    {
                        worksheet.Cell(col, 2).SetDataValidation().List(Site1);
                    }

                    IXLRange Site2 = await SetMasterSite2(workbook, ShrinkageMasterSite.Where(x => !x.SiteName.Contains("DC")).ToList());
                    for (int col = 2; col <= 5000; col++)
                    {
                        worksheet.Cell(col, 3).SetDataValidation().List(Site2);
                    }

                    IXLRange Month = await SetMasterMonth(workbook, ShrinkageMasterMonth);
                    for (int col = 2; col <= 5000; col++)
                    {
                        worksheet.Cell(col, 4).SetDataValidation().List(Month);
                    }

                    IXLRange Year = await SetMasterYear(workbook, ShrinkageMasterYear);
                    for (int col = 2; col <= 5000; col++)
                    {
                        worksheet.Cell(col, 5).SetDataValidation().List(Year);
                    }

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;
                        result = stream.ToArray();
                    }

                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                throw;
            }
            return result;

        }


        public async Task<byte[]> ShrinkageGetTarget(List<ShrinkageTarget> ShrinkageTarget)
        {
            byte[]? result = null;
            int row = 2;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("ShrinkageTarget");

                    worksheet.Cell(1, 1).Value = "Site Code";
                    worksheet.Cell(1, 2).Value = "Site Name";
                    worksheet.Cell(1, 3).Value = "Month";
                    worksheet.Cell(1, 4).Value = "Year";
                    worksheet.Cell(1, 5).Value = "Dalkot Code";
                    worksheet.Cell(1, 6).Value = "Dalkot Name";
                    worksheet.Cell(1, 7).Value = "RM Name";
                    worksheet.Cell(1, 8).Value = "Korwil Name";
                    worksheet.Cell(1, 9).Value = "DCLog Name";
                    worksheet.Cell(1, 10).Value = "TargetKnown LossValue";
                    worksheet.Cell(1, 11).Value = "TargetUnknown LossValue";
                    worksheet.Cell(1, 12).Value = "TargetUnknown LossValue";

                    foreach (var dataRow in ShrinkageTarget)
                    {
                        worksheet.Cell(row, 1).Value = dataRow.SiteCode;
                        worksheet.Cell(row, 2).Value = dataRow.SiteName;
                        worksheet.Cell(row, 3).Value = dataRow.Month;
                        worksheet.Cell(row, 4).Value = dataRow.Year;
                        worksheet.Cell(row, 5).Value = dataRow.DalkotCode;
                        worksheet.Cell(row, 6).Value = dataRow.DalkotName;
                        worksheet.Cell(row, 7).Value = dataRow.RMName;
                        worksheet.Cell(row, 8).Value = dataRow.KorwilName;
                        worksheet.Cell(row, 9).Value = dataRow.DCLogName;
                        worksheet.Cell(row, 10).Value = dataRow.TargetKnownLossValue;
                        worksheet.Cell(row, 11).Value = dataRow.TargetUnknownLossValue;
                        worksheet.Cell(row, 12).Value = dataRow.TargetKnownLossValue + dataRow.TargetUnknownLossValue;

                        row++;
                    }

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;
                        result = stream.ToArray();
                    }

                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                throw;
            }
            return result;

        }

        public async Task<byte[]> ShrinkageGetDCLog(List<ShrinkageDCLog> ShrinkageTarget)
        {
            byte[]? result = null;
            int row = 2;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("ShrinkageTarget");

                    worksheet.Cell(1, 1).Value = "DCLog Name";
                    worksheet.Cell(1, 2).Value = "DC Code";
                    worksheet.Cell(1, 3).Value = "DC Name";
                    worksheet.Cell(1, 4).Value = "Site Code";
                    worksheet.Cell(1, 5).Value = "Site Name";
                    worksheet.Cell(1, 6).Value = "Month";
                    worksheet.Cell(1, 7).Value = "Year";               

                    foreach (var dataRow in ShrinkageTarget)
                    {
                        worksheet.Cell(row, 1).Value = dataRow.DCLogName;
                        worksheet.Cell(row, 2).Value = dataRow.DCCode;
                        worksheet.Cell(row, 3).Value = dataRow.DCName;
                        worksheet.Cell(row, 4).Value = dataRow.SiteCode;
                        worksheet.Cell(row, 5).Value = dataRow.SiteName;
                        worksheet.Cell(row, 6).Value = dataRow.Month;
                        worksheet.Cell(row, 7).Value = dataRow.Year;

                        row++;
                    }

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;
                        result = stream.ToArray();
                    }

                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                throw;
            }
            return result;

        }


        private async Task<IXLRange> SetMasterSite(XLWorkbook workbook, List<ShrinkageMasterSite> ShrinkageMasterSite)
        {
            IXLRange result = null;
            try
            {

                List<string> sites = new List<string>();
                foreach (var data in ShrinkageMasterSite)
                {
                    sites.Add(data.SiteCode + " - "+ data.SiteName);
                }

                var Master = workbook.Worksheets.Add("MasterSite");
                result = Master.Cell("A1").InsertData(sites);
                Master.Hide();
           
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }

        private async Task<IXLRange> SetMasterSite2(XLWorkbook workbook, List<ShrinkageMasterSite> ShrinkageMasterSite)
        {
            IXLRange result = null;
            try
            {

                List<string> sites = new List<string>();
                foreach (var data in ShrinkageMasterSite)
                {
                    sites.Add(data.SiteCode + " - " + data.SiteName);
                }

                var Master = workbook.Worksheets.Add("MasterSite2");
                result = Master.Cell("A1").InsertData(sites);
                Master.Hide();

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }

        private async Task<IXLRange> SetMasterMonth(XLWorkbook workbook, List<ShrinkageMasterMonth> ShrinkageMasterMonth)
        {
            IXLRange result = null;
            try
            {

                List<string> sites = new List<string>();
                foreach (var data in ShrinkageMasterMonth)
                {
                    sites.Add(data.Month.ToString());
                }

                var Master = workbook.Worksheets.Add("MasterMonth");
                result = Master.Cell("A1").InsertData(sites);
                Master.Hide();

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }

        private async Task<IXLRange> SetMasterYear(XLWorkbook workbook, List<ShrinkageMasterYear> ShrinkageMasterYear)
        {
            IXLRange result = null;
            try
            {

                List<string> sites = new List<string>();
                foreach (var data in ShrinkageMasterYear)
                {
                    sites.Add(data.Year.ToString());
                }

                var Master = workbook.Worksheets.Add("MasterYear");
                result = Master.Cell("A1").InsertData(sites);
                Master.Hide();

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }

        private async Task<IXLRange> SetMasterDalkot(XLWorkbook workbook, List<ShrinkageMasterDalkot> ShrinkageMasterDalkot)
        {
            IXLRange result = null;
            try
            {

                List<string> sites = new List<string>();
                foreach (var data in ShrinkageMasterDalkot)
                {
                    sites.Add(data.DalkotName.ToString());
                }

                var Master = workbook.Worksheets.Add("MasterDalkot");
                result = Master.Cell("A1").InsertData(sites);
                Master.Hide();

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }

        private async Task<IXLRange> SetMasterRM(XLWorkbook workbook, List<ShrinkageMasterRM> ShrinkageMasterRM)
        {
            IXLRange result = null;
            try
            {

                List<string> sites = new List<string>();
                foreach (var data in ShrinkageMasterRM)
                {
                    sites.Add(data.RMName.ToString());
                }

                var Master = workbook.Worksheets.Add("MasterRM");
                result = Master.Cell("A1").InsertData(sites);
                Master.Hide();

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }

        private async Task<IXLRange> SetMasterKorwil(XLWorkbook workbook, List<ShrinkageMasterKorwil> ShrinkageMasterKorwil)
        {
            IXLRange result = null;
            try
            {

                List<string> sites = new List<string>();
                foreach (var data in ShrinkageMasterKorwil)
                {
                    sites.Add(data.KorwilName.ToString());
                }

                var Master = workbook.Worksheets.Add("MasterKorwil");
                result = Master.Cell("A1").InsertData(sites);
                Master.Hide();

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }

        private async Task<IXLRange> SetMasterDCLog(XLWorkbook workbook, List<ShrinkageMasterDCLog> ShrinkageMasterDCLog)
        {
            IXLRange result = null;
            try
            {

                List<string> sites = new List<string>();
                foreach (var data in ShrinkageMasterDCLog)
                {
                    sites.Add(data.DCLogName.ToString());
                }

                var Master = workbook.Worksheets.Add("MasterDCLog");
                result = Master.Cell("A1").InsertData(sites);
                Master.Hide();

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }

    }
}
