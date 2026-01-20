
using ClosedXML.Excel;
using SCBR.Models.AutoWave;

namespace SCBR.Services
{
    public class AutoWaveService
    {

        public async Task<byte[]> GetAutoWaveDownloadExcel(List<AutoWaveDownload> Data)
        {
            byte[]? result = null;
            int row = 2;

            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("AutoWaveDetail");

                    worksheet.Cell(1, 1).Value = "AutoWaveHeaderId";
                    worksheet.Cell(1, 2).Value = "IdCode";
                    worksheet.Cell(1, 3).Value = "InternalLaunchNum";
                    worksheet.Cell(1, 4).Value = "LocationCode";
                    worksheet.Cell(1, 5).Value = "LocationName";
                    worksheet.Cell(1, 6).Value = "Type";
                    worksheet.Cell(1, 7).Value = "StatusName";
                    worksheet.Cell(1, 8).Value = "Remark";
                    worksheet.Cell(1, 9).Value = "FromSiteId";
                    worksheet.Cell(1, 10).Value = "FromSiteName";
                    worksheet.Cell(1, 11).Value = "ToSiteId";
                    worksheet.Cell(1, 12).Value = "ToSiteName";
                    worksheet.Cell(1, 13).Value = "TransferRequestNo";
                    worksheet.Cell(1, 14).Value = "InternalShipNum";
                    worksheet.Cell(1, 15).Value = "InternalShipNumNew";
                    worksheet.Cell(1, 16).Value = "InternalShipmentLineNumber";
                    worksheet.Cell(1, 17).Value = "TypeTR";
                    worksheet.Cell(1, 18).Value = "ItemNo";
                    worksheet.Cell(1, 19).Value = "ItemName";
                    worksheet.Cell(1, 20).Value = "QtyBaseOriginal";
                    worksheet.Cell(1, 21).Value = "QtyBaseSplit";
                    worksheet.Cell(1, 22).Value = "Active";
                    worksheet.Cell(1, 23).Value = "Wave Type";

                    foreach (var dataRow in Data)
                    {
                        worksheet.Cell(row, 1).Value = dataRow.AutoWaveHeaderId;
                        worksheet.Cell(row, 2).Value = dataRow.IdCode;
                        worksheet.Cell(row, 3).Value = dataRow.InternalLaunchNum;
                        worksheet.Cell(row, 4).Value = dataRow.LocationCode;
                        worksheet.Cell(row, 5).Value = dataRow.LocationName;
                        worksheet.Cell(row, 6).Value = dataRow.Type;
                        worksheet.Cell(row, 7).Value = dataRow.StatusName;
                        worksheet.Cell(row, 8).Value = dataRow.Remark;
                        worksheet.Cell(row, 9).Value = dataRow.FromSiteId;
                        worksheet.Cell(row, 10).Value = dataRow.FromSiteName;
                        worksheet.Cell(row, 11).Value = dataRow.ToSiteId;
                        worksheet.Cell(row, 12).Value = dataRow.ToSiteName;
                        worksheet.Cell(row, 13).Value = dataRow.TransferRequestNo;
                        worksheet.Cell(row, 14).Value = dataRow.InternalShipNum;
                        worksheet.Cell(row, 15).Value = dataRow.InternalShipNumNew;
                        worksheet.Cell(row, 16).Value = dataRow.InternalShipmentLineNumber;
                        worksheet.Cell(row, 17).Value = dataRow.TypeTR;
                        worksheet.Cell(row, 18).Value = dataRow.ItemNo;
                        worksheet.Cell(row, 19).Value = dataRow.ItemName;
                        worksheet.Cell(row, 20).Value = dataRow.QtyBaseOriginal;
                        worksheet.Cell(row, 21).Value = dataRow.QtyBaseSplit;
                        worksheet.Cell(row, 22).Value = dataRow.Active ? "Yes" : "No";
                        worksheet.Cell(row, 23).Value = dataRow.WaveType;

                        row++;
                    }

                    worksheet.Columns().AdjustToContents();
                    worksheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;
                        result = stream.ToArray();
                    }
                }
            }
            catch
            {
                throw;
            }

            return result;
        }

    }
}
