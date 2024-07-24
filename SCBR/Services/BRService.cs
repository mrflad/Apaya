using System.Reflection.Metadata;
using System.Text;
using Microsoft.AspNetCore.Hosting.Server;
using SCBR.Models.PurchaseImport;
using ClosedXML.Excel;
using System.IO;
using System.Data;
using DocumentFormat.OpenXml.Spreadsheet;
using static System.Net.WebRequestMethods;
using DocumentFormat.OpenXml.Office2010.Excel;
using SCBR.Models;
using System.Runtime.InteropServices;
using DocumentFormat.OpenXml.Office2016.Excel;
using ClosedXML.Excel.Drawings;
using System.Reflection;

namespace SCBR.Services
{
    public class BRService
    {
        public List<ImportDetail> result = new List<ImportDetail>();

        public void SaveFile(string path, byte[] content, string filename)
        {
            try
            {
                string datePath = DateTime.Now.ToString("yyyy/MM/dd");
                string fullFolderPath = Path.Combine(path, datePath);
                string filePath = Path.Combine(fullFolderPath, filename);

                if (!Directory.Exists(fullFolderPath))
                {
                    Directory.CreateDirectory(fullFolderPath);
                }

                // Create a new file     
                using (FileStream fs = System.IO.File.Create(filePath))
                {
                    fs.Write(content, 0, content.Length);
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                throw;
            }
        }

        public void SaveFileSignatureVendor(string vendorid, string path, byte[] content, string filename)
        {
            try
            {
                string fullFolderPath = Path.Combine(path, vendorid);
                string filePath = Path.Combine(fullFolderPath, filename);

                if (!Directory.Exists(fullFolderPath))
                {
                    Directory.CreateDirectory(fullFolderPath);
                }

                // Create a new file     
                using (FileStream fs = System.IO.File.Create(filePath))
                {
                    fs.Write(content, 0, content.Length);
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                throw;
            }
        }

        public string getDateFolder()
        {
            string datePath = DateTime.Now.ToString(@"yyyy\\MM\\dd");

            return datePath;
        }

        //public async Task<byte[]> QuotationCeramic(ImportQuotation Data, HttpClient _http)
        //{
        //    byte[]? result = null;
        //    int inttmp = 1;
        //    int row = 14;
        //    try
        //    {
        //        using (var workbook = new XLWorkbook())
        //        {
        //            var worksheet = workbook.Worksheets.Add("Quotation");

        //            worksheet.Cell(2, 2).Value = Data.ImportHeaders.VendorName;
        //            worksheet.Cell(2, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(2, 2).Style.Font.FontSize = 16;
        //            var rangeVendor = worksheet.Range(2, 2, 2, 15);
        //            rangeVendor.Merge();
        //            var headerRow2 = worksheet.Row(2);
        //            headerRow2.Style.Font.Bold = true;

        //            worksheet.Cell(3, 2).Value = "Address : " + Data.Address;
        //            worksheet.Cell(3, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            var rangeAddress = worksheet.Range(3, 2, 3, 15);
        //            rangeAddress.Merge();

        //            worksheet.Cell(4, 2).Value = "Tel : " + Data.NoTelp;
        //            worksheet.Cell(4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            var rangeTel = worksheet.Range(4, 2, 4, 15);
        //            rangeTel.Merge();

        //            worksheet.Cell(5, 2).Value = "Proforma Invoice";
        //            worksheet.Cell(5, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(5, 2).Style.Font.FontSize = 14;
        //            var rangeProforma = worksheet.Range(5, 2, 5, 15);
        //            rangeProforma.Merge();


        //            worksheet.Cell(7, 2).Value = "To:";
        //            worksheet.Cell(7, 3).Value = "PT. CATUR MITRA SEJATI SENTOSA";
        //            var rangeTo = worksheet.Range(7, 3, 7, 4);
        //            rangeTo.Merge();

        //            worksheet.Cell(8, 2).Value = "Address:";
        //            worksheet.Cell(8, 3).Value = "Jl.Boulevard Gading Serpong Blok Mitra10";
        //            var rangeAddress1 = worksheet.Range(8, 3, 8, 4);
        //            rangeAddress1.Merge();

        //            worksheet.Cell(9, 3).Value = "Desa Curug Sangereng Kec.Kelapa Dua";
        //            var rangeAddress2 = worksheet.Range(9, 3, 9, 4);
        //            rangeAddress2.Merge();

        //            worksheet.Cell(10, 3).Value = "Kab Tangerang. Indonesia";
        //            var rangeAddress3 = worksheet.Range(10, 3, 10, 4);
        //            rangeAddress3.Merge();

        //            worksheet.Cell(11, 2).Value = "No Telp:";
        //            worksheet.Cell(11, 3).Value = "021-XXXXXX";
        //            var rangeTelp = worksheet.Range(11, 3, 11, 4);
        //            rangeTelp.Merge();

        //            worksheet.Cell(7, 13).Value = "PI No:";
        //            var rangePINo = worksheet.Range(7, 14, 7, 15);
        //            rangePINo.Merge();

        //            worksheet.Cell(8, 13).Value = "PI Date:";
        //            var rangePIDate = worksheet.Range(8, 14, 8, 15);
        //            rangePIDate.Merge();

        //            worksheet.Cell(9, 13).Value = "Telp:";
        //            var rangeSellerTelp = worksheet.Range(9, 14, 9, 15);
        //            rangeSellerTelp.Merge();

        //            worksheet.Cell(10, 13).Value = "Sales Person:";
        //            var rangeSales = worksheet.Range(10, 14, 10, 15);
        //            rangeSales.Merge();


        //            worksheet.Cell(13, 2).Value = "No";
        //            worksheet.Cell(13, 3).Value = "Id Item";
        //            worksheet.Cell(13, 4).Value = "Item Name";
        //            worksheet.Cell(13, 5).Value = "Size (mm)";                   
        //            worksheet.Cell(13, 6).Value = "Unit Price/Sqm";
        //            worksheet.Cell(13, 7).Value = "Pcs/Box";
        //            worksheet.Cell(13, 8).Value = "Sqm/Box";
        //            worksheet.Cell(13, 9).Value = "Boxes";
        //            worksheet.Cell(13, 10).Value = "Net Weight";
        //            worksheet.Cell(13, 11).Value = "Gross Weight";
        //            worksheet.Cell(13, 12).Value = "Total Pcs";
        //            worksheet.Cell(13, 13).Value = "Total Sqm";
        //            worksheet.Cell(13, 14).Value = "Total Amount";
        //            worksheet.Cell(13, 15).Value = "HS Code";
        //            var rangeCenter = worksheet.Range(13, 2, 13, 15);
        //            rangeCenter.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            var headerRow = worksheet.Row(13);
        //            headerRow.Style.Font.Bold = true;

        //            foreach (ImportDetail dataRow in Data.ImportDetail)
        //            {
        //                worksheet.Cell(row, 2).Value = inttmp;
        //                worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        //                worksheet.Cell(row, 3).Value = dataRow.IdItem.ToString();
        //                worksheet.Cell(row, 4).Value = dataRow.ItemName.ToString();
        //                worksheet.Cell(row, 9).Value = dataRow.QtyPO;

        //                //worksheet.Cell(row, 12).FormulaA1 = $"G{row} * I{row}";
        //                //worksheet.Cell(row, 13).FormulaA1 = $"H{row} * I{row}";
        //                //worksheet.Cell(row, 14).FormulaA1 = $"F{row} * M{row}";

        //                row++;
        //                inttmp++;
        //            }

        //            //worksheet.Cell(row, 9).FormulaA1   = $"SUM(I{14}:I{row-1})";

        //            worksheet.Cell(row, 2).Value = "Total";
        //            var rangeTotal = worksheet.Range(row, 2, row, 4);
        //            rangeTotal.Merge();
        //            rangeTotal.Style.Font.Bold = true;
        //            rangeTotal.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            var rangeTotal2 = worksheet.Range(row, 5, row, 8);
        //            rangeTotal2.Merge();
        //            int rowTotal = row;



        //            row++;
        //            worksheet.Cell(row, 2).Value = "Freight Cost";
        //            var rangeInsurance = worksheet.Range(row, 2, row, 4);
        //            rangeInsurance.Merge();
        //            rangeInsurance.Style.Font.Bold = true;
        //            rangeInsurance.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            var rangeInsurance2 = worksheet.Range(row, 5, row, 13);
        //            rangeInsurance2.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = "Insurance Cost";
        //            var rangeFreight = worksheet.Range(row, 2, row, 4);
        //            rangeFreight.Merge();
        //            rangeFreight.Style.Font.Bold = true;
        //            rangeFreight.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            var rangeFreight2 = worksheet.Range(row, 5, row, 13);
        //            rangeFreight2.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = "MD Row1";
        //            var rangeRow1 = worksheet.Range(row, 2, row, 4);
        //            rangeRow1.Merge();
        //            rangeRow1.Style.Font.Bold = true;
        //            rangeRow1.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            var rangeRow1Merge = worksheet.Range(row, 5, row, 13);
        //            rangeRow1Merge.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = "MD Row2";
        //            var rangeRow2 = worksheet.Range(row, 2, row, 4);
        //            rangeRow2.Merge();
        //            rangeRow2.Style.Font.Bold = true;
        //            rangeRow2.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            var rangeRow2Merge = worksheet.Range(row, 5, row, 13);
        //            rangeRow2Merge.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = "MD Row3";
        //            var rangeRow3 = worksheet.Range(row, 2, row, 4);
        //            rangeRow3.Merge();
        //            rangeRow3.Style.Font.Bold = true;
        //            rangeRow3.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            var rangeRow3Merge = worksheet.Range(row, 5, row, 13);
        //            rangeRow3Merge.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = "Grand Total";
        //            var rangeGrand = worksheet.Range(row, 2, row, 4);
        //            rangeGrand.Merge();
        //            rangeGrand.Style.Font.Bold = true;
        //            rangeGrand.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            var rangeGrand2 = worksheet.Range(row, 5, row, 13);
        //            rangeGrand2.Merge();

        //            var MergeHScode = worksheet.Range(rowTotal, 15, row, 15);
        //            MergeHScode.Merge();


        //            var range = worksheet.Range(13, 2, row, 15);
        //            range.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
        //            range.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);

        //            row++;
        //            row++;
        //            worksheet.Cell(row, 2).Value = "Remarks :";

        //            row++;
        //            worksheet.Cell(row, 2).Value = 1;
        //            worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(row, 3).Value = "Incoterm:";
        //            IXLRange data = await SetIncoterm(_http, workbook);
        //            worksheet.Cell(row, 4).SetDataValidation().List(data);
        //            var rangeIncoterm = worksheet.Range(row, 4, row, 5);
        //            rangeIncoterm.Merge();


        //            row++;
        //            worksheet.Cell(row, 2).Value = 2;
        //            worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(row, 3).Value = "Port Of Loading:";
        //            IXLRange dataLoading = await SetLoading(_http, workbook);
        //            worksheet.Cell(row, 4).SetDataValidation().List(dataLoading);
        //            var rangePort = worksheet.Range(row, 4, row, 5);
        //            rangePort.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = 3;
        //            worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(row, 3).Value = "Term Of Payment:";
        //            IXLRange dataTOP = await SetTOP(_http, workbook);
        //            worksheet.Cell(row, 4).SetDataValidation().List(dataTOP);
        //            var rangeTerm = worksheet.Range(row, 4, row, 5);
        //            rangeTerm.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = 4;
        //            worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(row, 3).Value = "Destination:";
        //            IXLRange dataDestination = await SetDestination(_http, workbook);
        //            worksheet.Cell(row, 4).SetDataValidation().List(dataDestination);
        //            var rangeDestination = worksheet.Range(row, 4, row, 5);
        //            rangeDestination.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = 5;
        //            worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(row, 3).Value = "Total Party:";
        //            var rangeParty = worksheet.Range(row, 4, row, 5);
        //            rangeParty.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = 6;
        //            worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(row, 3).Value = "Delivery Time:";
        //            var rangeDelivery = worksheet.Range(row, 4, row, 5);
        //            rangeDelivery.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = 7;
        //            worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(row, 3).Value = "Partial Shipment:";
        //            worksheet.Cell(row, 4).Value = "ALLOWED";
        //            var rangePartial = worksheet.Range(row, 4, row, 5);
        //            rangePartial.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = 8;
        //            worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(row, 3).Value = "Transhipment:";
        //            worksheet.Cell(row, 4).Value = "NOT ALLOWED";
        //            var rangeTranshipment = worksheet.Range(row, 4, row, 5);
        //            rangeTranshipment.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = 9;
        //            worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(row, 3).Value = "Brand Name:";
        //            var rangeBrand = worksheet.Range(row, 4, row, 5);
        //            rangeBrand.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = 10;
        //            worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(row, 3).Value = "EBS and CIC cost:";
        //            IXLRange dataEBSCIC = await SetEBSCIC(_http, workbook);
        //            worksheet.Cell(row, 4).SetDataValidation().List(dataEBSCIC);
        //            var rangeEBS = worksheet.Range(row, 4, row, 5);
        //            rangeEBS.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = 11;
        //            worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(row, 3).Value = "Consignee:";
        //            worksheet.Cell(row, 4).Value = "PT. CATUR MITRA SEJATI SENTOSA";
        //            var rangeConsignee1 = worksheet.Range(row, 4, row, 5);
        //            rangeConsignee1.Merge();
        //            row++;
        //            worksheet.Cell(row, 4).Value = "Jl.Boulevard Gading Serpong Blok Mitra10";
        //            var rangeConsignee2 = worksheet.Range(row, 4, row, 5);
        //            rangeConsignee2.Merge();
        //            row++;
        //            worksheet.Cell(row, 4).Value = "Desa Curug Sangereng Kec. Kelapa Dua";
        //            var rangeConsignee3 = worksheet.Range(row, 4, row, 5);
        //            rangeConsignee3.Merge();
        //            row++;
        //            worksheet.Cell(row, 4).Value = "Kab. Tangerang. INDONESIA";
        //            var rangeConsignee4 = worksheet.Range(row, 4, row, 5);
        //            rangeConsignee4.Merge();

        //            row++;
        //            row++;
        //            worksheet.Cell(row, 2).Value = "Seller's Bank Information :";
        //            var rangeSeller = worksheet.Range(row, 2, row, 3);
        //            rangeSeller.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = 1;
        //            worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(row, 3).Value = "Beneficiary:";
        //            var rangeBeneficiary = worksheet.Range(row, 4, row, 5);
        //            rangeBeneficiary.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = 2;
        //            worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(row, 3).Value = "Address:";
        //            var rangeBeneficiaryAddress = worksheet.Range(row, 4, row, 5);
        //            rangeBeneficiaryAddress.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = 3;
        //            worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(row, 3).Value = "Bank:";
        //            var rangeBeneficiaryBank = worksheet.Range(row, 4, row, 5);
        //            rangeBeneficiaryBank.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = 4;
        //            worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(row, 3).Value = "Bank Address:";
        //            var rangeBeneficiaryBankAddress = worksheet.Range(row, 4, row, 5);
        //            rangeBeneficiaryBankAddress.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = 5;
        //            worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(row, 3).Value = "Bill To:";
        //            var rangeBeneficiaryBILLTO = worksheet.Range(row, 4, row, 5);
        //            rangeBeneficiaryBILLTO.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = 6;
        //            worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(row, 3).Value = "Account No:";
        //            var rangeBeneficiaryAccount = worksheet.Range(row, 4, row, 5);
        //            rangeBeneficiaryAccount.Merge();

        //            row++;
        //            worksheet.Cell(row, 2).Value = 7;
        //            worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        //            worksheet.Cell(row, 3).Value = "Swift Code:";
        //            var rangeBeneficiarySwift = worksheet.Range(row, 4, row, 5);
        //            rangeBeneficiarySwift.Merge();


        //            worksheet.Columns().AdjustToContents();

        //            using (var stream = new MemoryStream())
        //            {
        //                workbook.SaveAs(stream);
        //                stream.Position = 0;
        //                result = stream.ToArray();
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.Message.ToString();
        //        throw;
        //    }
        //    return result;

        //}

        public async Task<byte[]> QuotationCeramic(ImportQuotation Data, HttpClient _http)
        {
            byte[]? result = null;
            int inttmp = 1;
            int row = 15;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Quotation");

                    worksheet.Cell(2, 2).Value = Data.ImportHeaders.VendorName;
                    worksheet.Cell(2, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(2, 2).Style.Font.FontSize = 16;
                    var rangeVendor = worksheet.Range(2, 2, 2, 15);
                    rangeVendor.Merge();
                    var headerRow2 = worksheet.Row(2);
                    headerRow2.Style.Font.Bold = true;

                    worksheet.Cell(3, 2).Value = "Address : " + Data.Address;
                    worksheet.Cell(3, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeAddress = worksheet.Range(3, 2, 3, 15);
                    rangeAddress.Merge();

                    worksheet.Cell(4, 2).Value = "Tel : " + Data.NoTelp;
                    worksheet.Cell(4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeTel = worksheet.Range(4, 2, 4, 15);
                    rangeTel.Merge();

                    worksheet.Cell(5, 2).Value = "Proforma Invoice";
                    worksheet.Cell(5, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(5, 2).Style.Font.FontSize = 14;
                    var rangeProforma = worksheet.Range(5, 2, 5, 15);
                    rangeProforma.Merge();


                    worksheet.Cell(7, 2).Value = "To:";
                    worksheet.Cell(7, 3).Value = "PT. CATUR MITRA SEJATI SENTOSA";
                    var rangeTo = worksheet.Range(7, 3, 7, 4);
                    rangeTo.Merge();

                    worksheet.Cell(8, 2).Value = "Address:";
                    worksheet.Cell(8, 3).Value = "Jl.Boulevard Gading Serpong Blok Mitra10";
                    var rangeAddress1 = worksheet.Range(8, 3, 8, 4);
                    rangeAddress1.Merge();

                    worksheet.Cell(9, 3).Value = "Desa Curug Sangereng Kec.Kelapa Dua";
                    var rangeAddress2 = worksheet.Range(9, 3, 9, 4);
                    rangeAddress2.Merge();

                    worksheet.Cell(10, 3).Value = "Kab Tangerang. Indonesia";
                    var rangeAddress3 = worksheet.Range(10, 3, 10, 4);
                    rangeAddress3.Merge();

                    worksheet.Cell(11, 2).Value = "No Telp:";
                    worksheet.Cell(11, 3).Value = "021-54204999";
                    var rangeTelp = worksheet.Range(11, 3, 11, 4);
                    rangeTelp.Merge();

                    worksheet.Cell(12, 2).Value = "Id System:";
                    worksheet.Cell(12, 3).Value = Data.ImportHeaders.IdCode;
                    var rangeIdCode = worksheet.Range(12, 3, 12, 4);
                    rangeIdCode.Merge();

                    worksheet.Cell(7, 13).Value = "PI No:";
                    var rangePINo = worksheet.Range(7, 14, 7, 15);
                    rangePINo.Merge();

                    worksheet.Cell(8, 13).Value = "PI Date:";
                    var rangePIDate = worksheet.Range(8, 14, 8, 15);
                    rangePIDate.Merge();

                    worksheet.Cell(9, 13).Value = "Telp:";
                    var rangeSellerTelp = worksheet.Range(9, 14, 9, 15);
                    rangeSellerTelp.Merge();

                    worksheet.Cell(10, 13).Value = "Sales Person:";
                    var rangeSales = worksheet.Range(10, 14, 10, 15);
                    rangeSales.Merge();


                    worksheet.Cell(14, 2).Value = "No";
                    worksheet.Cell(14, 3).Value = "Id Item";
                    worksheet.Cell(14, 4).Value = "Item Name";
                    worksheet.Cell(14, 5).Value = "Size (mm)";
                    worksheet.Cell(14, 6).Value = "Unit Price/Sqm";
                    worksheet.Cell(14, 7).Value = "Pcs/Box";
                    worksheet.Cell(14, 8).Value = "Sqm/Box";
                    worksheet.Cell(14, 9).Value = "Boxes";
                    worksheet.Cell(14, 10).Value = "Kg/Box";
                    worksheet.Cell(14, 11).Value = "Net Weight";
                    worksheet.Cell(14, 12).Value = "Total Pcs";
                    worksheet.Cell(14, 13).Value = "Total Sqm";
                    worksheet.Cell(14, 14).Value = "Total Amount";
                    worksheet.Cell(14, 15).Value = "HS Code";
                    var rangeCenter = worksheet.Range(14, 2, 14, 15);
                    rangeCenter.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var headerRow = worksheet.Row(14);
                    headerRow.Style.Font.Bold = true;

                    foreach (ImportDetail dataRow in Data.ImportDetail)
                    {
                        worksheet.Cell(row, 2).Value = inttmp;
                        worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        worksheet.Cell(row, 3).Value = dataRow.IdItem.ToString();
                        worksheet.Cell(row, 4).Value = dataRow.ItemName.ToString();
                        worksheet.Cell(row, 9).Value = dataRow.QtyPO;

                        //worksheet.Cell(row, 12).FormulaA1 = $"G{row} * I{row}";
                        //worksheet.Cell(row, 13).FormulaA1 = $"H{row} * I{row}";
                        //worksheet.Cell(row, 14).FormulaA1 = $"F{row} * M{row}";

                        row++;
                        inttmp++;
                    }

                    //worksheet.Cell(row, 9).FormulaA1   = $"SUM(I{14}:I{row-1})";

                    worksheet.Cell(row, 2).Value = "Total";
                    var rangeTotal = worksheet.Range(row, 2, row, 4);
                    rangeTotal.Merge();
                    rangeTotal.Style.Font.Bold = true;
                    rangeTotal.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeTotal2 = worksheet.Range(row, 5, row, 8);
                    rangeTotal2.Merge();
                    int rowTotal = row;



                    row++;
                    worksheet.Cell(row, 2).Value = "Freight Cost";
                    var rangeInsurance = worksheet.Range(row, 2, row, 4);
                    rangeInsurance.Merge();
                    rangeInsurance.Style.Font.Bold = true;
                    rangeInsurance.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeInsurance2 = worksheet.Range(row, 5, row, 13);
                    rangeInsurance2.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "Insurance Cost";
                    var rangeFreight = worksheet.Range(row, 2, row, 4);
                    rangeFreight.Merge();
                    rangeFreight.Style.Font.Bold = true;
                    rangeFreight.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeFreight2 = worksheet.Range(row, 5, row, 13);
                    rangeFreight2.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "";
                    var rangeRow1 = worksheet.Range(row, 2, row, 4);
                    rangeRow1.Merge();
                    rangeRow1.Style.Font.Bold = true;
                    rangeRow1.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeRow1Merge = worksheet.Range(row, 5, row, 13);
                    rangeRow1Merge.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "";
                    var rangeRow2 = worksheet.Range(row, 2, row, 4);
                    rangeRow2.Merge();
                    rangeRow2.Style.Font.Bold = true;
                    rangeRow2.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeRow2Merge = worksheet.Range(row, 5, row, 13);
                    rangeRow2Merge.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "";
                    var rangeRow3 = worksheet.Range(row, 2, row, 4);
                    rangeRow3.Merge();
                    rangeRow3.Style.Font.Bold = true;
                    rangeRow3.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeRow3Merge = worksheet.Range(row, 5, row, 13);
                    rangeRow3Merge.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "Grand Total";
                    var rangeGrand = worksheet.Range(row, 2, row, 4);
                    rangeGrand.Merge();
                    rangeGrand.Style.Font.Bold = true;
                    rangeGrand.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeGrand2 = worksheet.Range(row, 5, row, 13);
                    rangeGrand2.Merge();

                    var MergeHScode = worksheet.Range(rowTotal, 15, row, 15);
                    MergeHScode.Merge();


                    var range = worksheet.Range(14, 2, row, 15);
                    range.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    range.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);

                    row++;
                    row++;
                    worksheet.Cell(row, 2).Value = "Remarks :";

                    row++;
                    worksheet.Cell(row, 2).Value = 1;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Incoterm:";
                    IXLRange data = await SetIncoterm(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(data);
                    var rangeIncoterm = worksheet.Range(row, 4, row, 5);
                    rangeIncoterm.Merge();


                    row++;
                    worksheet.Cell(row, 2).Value = 2;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Port Of Loading:";
                    IXLRange dataLoading = await SetLoading(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(dataLoading);
                    var rangePort = worksheet.Range(row, 4, row, 5);
                    rangePort.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 3;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Term Of Payment:";
                    IXLRange dataTOP = await SetTOP(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(dataTOP);
                    var rangeTerm = worksheet.Range(row, 4, row, 5);
                    rangeTerm.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 4;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Destination:";
                    IXLRange dataDestination = await SetDestination(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(dataDestination);
                    var rangeDestination = worksheet.Range(row, 4, row, 5);
                    rangeDestination.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 5;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Total Party:";
                    var rangeParty = worksheet.Range(row, 4, row, 5);
                    rangeParty.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 6;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Delivery Time:";
                    var rangeDelivery = worksheet.Range(row, 4, row, 5);
                    rangeDelivery.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 7;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Partial Shipment:";
                    worksheet.Cell(row, 4).Value = "ALLOWED";
                    var rangePartial = worksheet.Range(row, 4, row, 5);
                    rangePartial.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 8;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Transhipment:";
                    worksheet.Cell(row, 4).Value = "ALLOWED";
                    var rangeTranshipment = worksheet.Range(row, 4, row, 5);
                    rangeTranshipment.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 9;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Brand Name:";
                    var rangeBrand = worksheet.Range(row, 4, row, 5);
                    rangeBrand.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 10;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "EBS and CIC cost:";
                    IXLRange dataEBSCIC = await SetEBSCIC(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(dataEBSCIC);
                    var rangeEBS = worksheet.Range(row, 4, row, 5);
                    rangeEBS.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 11;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Consignee:";
                    worksheet.Cell(row, 4).Value = "PT. CATUR MITRA SEJATI SENTOSA";
                    var rangeConsignee1 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee1.Merge();
                    row++;
                    worksheet.Cell(row, 4).Value = "Jl.Boulevard Gading Serpong Blok Mitra10";
                    var rangeConsignee2 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee2.Merge();
                    row++;
                    worksheet.Cell(row, 4).Value = "Desa Curug Sangereng Kec. Kelapa Dua";
                    var rangeConsignee3 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee3.Merge();
                    row++;
                    worksheet.Cell(row, 4).Value = "Kab. Tangerang. INDONESIA";
                    var rangeConsignee4 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee4.Merge();

                    row++;
                    row++;
                    worksheet.Cell(row, 2).Value = "Seller's Bank Information :";
                    var rangeSeller = worksheet.Range(row, 2, row, 3);
                    rangeSeller.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 1;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Beneficiary:";
                    var rangeBeneficiary = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiary.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 2;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Address:";
                    var rangeBeneficiaryAddress = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryAddress.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 3;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Bank:";
                    var rangeBeneficiaryBank = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryBank.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 4;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Bank Address:";
                    var rangeBeneficiaryBankAddress = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryBankAddress.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 5;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Bill To:";
                    var rangeBeneficiaryBILLTO = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryBILLTO.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 6;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Account No:";
                    var rangeBeneficiaryAccount = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryAccount.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 7;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Swift Code:";
                    var rangeBeneficiarySwift = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiarySwift.Merge();

                    worksheet.Columns().AdjustToContents();

                    //worksheet.PageSetup.FitToPages(1,1);
                    worksheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;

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
        public async Task<byte[]> QuotationNonCeramic(ImportQuotation Data , HttpClient _http)
        {
            byte[]? result = null;
            int inttmp = 1;
            int row = 15;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Quotation");

                    worksheet.Cell(2, 2).Value = Data.ImportHeaders.VendorName;
                    worksheet.Cell(2, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(2, 2).Style.Font.FontSize = 16;
                    var rangeVendor = worksheet.Range(2, 2, 2, 14);
                    rangeVendor.Merge();
                    var headerRow2 = worksheet.Row(2);
                    headerRow2.Style.Font.Bold = true;

                    worksheet.Cell(3, 2).Value = "Address : "+ Data.Address;
                    worksheet.Cell(3, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeAddress = worksheet.Range(3, 2, 3, 14);
                    rangeAddress.Merge();

                    worksheet.Cell(4, 2).Value = "Tel : " + Data.NoTelp;
                    worksheet.Cell(4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeTel = worksheet.Range(4, 2, 4, 14);
                    rangeTel.Merge();

                    worksheet.Cell(5, 2).Value = "Proforma Invoice";
                    worksheet.Cell(5, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(5, 2).Style.Font.FontSize = 14;
                    var rangeProforma = worksheet.Range(5, 2, 5, 14);
                    rangeProforma.Merge();


                    worksheet.Cell(7, 2).Value = "To:";
                    worksheet.Cell(7, 3).Value = "PT. CATUR MITRA SEJATI SENTOSA";
                    var rangeTo = worksheet.Range(7, 3, 7, 4);
                    rangeTo.Merge();

                    worksheet.Cell(8, 2).Value = "Address:";
                    worksheet.Cell(8, 3).Value = "Jl.Boulevard Gading Serpong Blok Mitra10";
                    var rangeAddress1 = worksheet.Range(8, 3, 8, 4);
                    rangeAddress1.Merge();

                    worksheet.Cell(9, 3).Value = "Desa Curug Sangereng Kec.Kelapa Dua";
                    var rangeAddress2 = worksheet.Range(9, 3, 9, 4);
                    rangeAddress2.Merge();

                    worksheet.Cell(10, 3).Value = "Kab Tangerang. Indonesia";
                    var rangeAddress3 = worksheet.Range(10, 3, 10, 4);
                    rangeAddress3.Merge();

                    worksheet.Cell(11, 2).Value = "No Telp:";
                    worksheet.Cell(11, 3).Value = "021-54204999";
                    var rangeTelp = worksheet.Range(11, 3, 11, 4);
                    rangeTelp.Merge();

                    worksheet.Cell(12, 2).Value = "Id System:";
                    worksheet.Cell(12, 3).Value = Data.ImportHeaders.IdCode;
                    var rangeIdCode = worksheet.Range(12, 3, 12, 4);
                    rangeIdCode.Merge();


                    worksheet.Cell(7, 12).Value = "PI No:";
                    var rangePINo = worksheet.Range(7, 13, 7, 14);
                    rangePINo.Merge();

                    worksheet.Cell(8, 12).Value = "PI Date:";
                    var rangePIDate = worksheet.Range(8, 13, 8, 14);
                    rangePIDate.Merge();

                    worksheet.Cell(9, 12).Value = "Telp:";
                    var rangeSellerTelp = worksheet.Range(9, 13, 9, 14);
                    rangeSellerTelp.Merge();

                    worksheet.Cell(10, 12).Value = "Sales Person:";
                    var rangeSales = worksheet.Range(10, 13, 10, 14);
                    rangeSales.Merge();


                    worksheet.Cell(14, 2).Value = "No";
                    worksheet.Cell(14, 3).Value = "Id Item";
                    worksheet.Cell(14, 4).Value = "Item Name";
                    worksheet.Cell(14, 5).Value = "Quantity";
                    worksheet.Cell(14, 6).Value = "Unit Price";
                    worksheet.Cell(14, 7).Value = "UOM";
                    worksheet.Cell(14, 8).Value = "Box";
                    worksheet.Cell(14, 9).Value = "Net Weight";
                    worksheet.Cell(14, 10).Value = "Gross Weight";
                    worksheet.Cell(14, 11).Value = "Total Net Weight";
                    worksheet.Cell(14, 12).Value = "Total Gross Weight";
                    worksheet.Cell(14, 13).Value = "Total Amount";
                    worksheet.Cell(14, 14).Value = "HS Code";
                    var rangeCenter = worksheet.Range(14, 2, 14, 14);
                    rangeCenter.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var headerRow = worksheet.Row(14);
                    headerRow.Style.Font.Bold = true;

                    foreach (ImportDetail dataRow in Data.ImportDetail)
                    {
                        worksheet.Cell(row, 2).Value = inttmp;
                        worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        worksheet.Cell(row, 3).Value = dataRow.IdItem.ToString();
                        worksheet.Cell(row, 4).Value = dataRow.ItemName.ToString();
                        worksheet.Cell(row, 5).Value = dataRow.QtyPO;
                        worksheet.Cell(row, 7).Value = dataRow.UOM;
                        
                        row++;
                        inttmp++;
                    }


                    worksheet.Cell(row, 2).Value = "Total";
                    var rangeTotal = worksheet.Range(row, 2, row, 4);
                    rangeTotal.Merge();
                    rangeTotal.Style.Font.Bold = true;
                    rangeTotal.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeTotal2 = worksheet.Range(row, 6, row, 8);
                    rangeTotal2.Merge();
                    int rowTotal = row;



                    row++;
                    worksheet.Cell(row, 2).Value = "Freight Cost";
                    var rangeInsurance = worksheet.Range(row, 2, row, 4);
                    rangeInsurance.Merge();
                    rangeInsurance.Style.Font.Bold = true;
                    rangeInsurance.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeInsurance2 = worksheet.Range(row, 5, row, 12);
                    rangeInsurance2.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "Insurance Cost";
                    var rangeFreight = worksheet.Range(row, 2, row, 4);
                    rangeFreight.Merge();
                    rangeFreight.Style.Font.Bold = true;
                    rangeFreight.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeFreight2 = worksheet.Range(row, 5, row, 12);
                    rangeFreight2.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "";
                    var rangeRow1 = worksheet.Range(row, 2, row, 4);
                    rangeRow1.Merge();
                    rangeRow1.Style.Font.Bold = true;
                    rangeRow1.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeRow1Merge = worksheet.Range(row, 5, row, 12);
                    rangeRow1Merge.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "";
                    var rangeRow2 = worksheet.Range(row, 2, row, 4);
                    rangeRow2.Merge();
                    rangeRow2.Style.Font.Bold = true;
                    rangeRow2.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeRow2Merge = worksheet.Range(row, 5, row, 12);
                    rangeRow2Merge.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "";
                    var rangeRow3 = worksheet.Range(row, 2, row, 4);
                    rangeRow3.Merge();
                    rangeRow3.Style.Font.Bold = true;
                    rangeRow3.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeRow3Merge = worksheet.Range(row, 5, row, 12);
                    rangeRow3Merge.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "Grand Total";
                    var rangeGrand = worksheet.Range(row, 2, row, 4);
                    rangeGrand.Merge();
                    rangeGrand.Style.Font.Bold = true;
                    rangeGrand.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeGrand2 = worksheet.Range(row, 5, row, 12);
                    rangeGrand2.Merge();

                    var MergeHScode = worksheet.Range(rowTotal, 14, row, 14);
                    MergeHScode.Merge();


                    var range = worksheet.Range(14, 2, row, 14);
                    range.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    range.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);

                    row++;
                    row++;
                    worksheet.Cell(row, 2).Value = "Remarks :";

                    row++;
                    worksheet.Cell(row, 2).Value = 1;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Incoterm:";
                    IXLRange data = await SetIncoterm(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(data);
                    var rangeIncoterm = worksheet.Range(row, 4, row, 5);
                    rangeIncoterm.Merge();


                    row++;
                    worksheet.Cell(row, 2).Value = 2;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Port Of Loading:";
                    IXLRange dataLoading = await SetLoading(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(dataLoading);
                    var rangePort = worksheet.Range(row, 4, row, 5);
                    rangePort.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 3;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Term Of Payment:";
                    IXLRange dataTOP = await SetTOP(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(dataTOP);
                    var rangeTerm = worksheet.Range(row, 4, row, 5);
                    rangeTerm.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 4;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Destination:";
                    IXLRange dataDestination = await SetDestination(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(dataDestination);
                    var rangeDestination = worksheet.Range(row, 4, row, 5);
                    rangeDestination.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 5;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Total Party:";
                    var rangeParty = worksheet.Range(row, 4, row, 5);
                    rangeParty.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 6;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Delivery Time:";
                    var rangeDelivery = worksheet.Range(row, 4, row, 5);
                    rangeDelivery.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 7;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Partial Shipment:";
                    //IXLRange dataShipment = await SetShipment(_http, workbook);
                    //worksheet.Cell(row, 4).SetDataValidation().List(dataShipment);
                    worksheet.Cell(row, 4).Value = "NOT ALLOWED";
                    var rangePartial = worksheet.Range(row, 4, row, 5);
                    rangePartial.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 8;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Transhipment:";
                    //worksheet.Cell(row, 4).SetDataValidation().List(dataShipment);
                    worksheet.Cell(row, 4).Value = "ALLOWED";
                    var rangeTranshipment = worksheet.Range(row, 4, row, 5);
                    rangeTranshipment.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 9;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Brand Marks:";
                    var rangeBrand = worksheet.Range(row, 4, row, 5);
                    rangeBrand.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 10;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "EBS and CIC cost:";
                    IXLRange dataEBSCIC = await SetEBSCIC(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(dataEBSCIC);
                    var rangeEBS = worksheet.Range(row, 4, row, 5);
                    rangeEBS.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 11;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Consignee:";
                    worksheet.Cell(row, 4).Value = "PT. CATUR MITRA SEJATI SENTOSA";
                    var rangeConsignee1 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee1.Merge();
                    row++;
                    worksheet.Cell(row, 4).Value = "Jl.Boulevard Gading Serpong Blok Mitra10";
                    var rangeConsignee2 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee2.Merge();
                    row++;
                    worksheet.Cell(row, 4).Value = "Desa Curug Sangereng Kec. Kelapa Dua";
                    var rangeConsignee3 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee3.Merge();
                    row++;
                    worksheet.Cell(row, 4).Value = "Kab. Tangerang. INDONESIA";
                    var rangeConsignee4 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee4.Merge();

                    row++;
                    row++;
                    worksheet.Cell(row, 2).Value = "Seller's Bank Information :";
                    var rangeSeller = worksheet.Range(row, 2, row, 3);
                    rangeSeller.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 1;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Beneficiary:";
                    var rangeBeneficiary = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiary.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 2;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Address:";
                    var rangeBeneficiaryAddress = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryAddress.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 3;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Bank:";
                    var rangeBeneficiaryBank = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryBank.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 4;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Bank Address:";
                    var rangeBeneficiaryBankAddress = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryBankAddress.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 5;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Bill To:";
                    var rangeBeneficiaryBILLTO = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryBILLTO.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 6;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Account No:";
                    var rangeBeneficiaryAccount = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryAccount.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 7;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Swift Code:";
                    var rangeBeneficiarySwift = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiarySwift.Merge();


                    worksheet.Columns().AdjustToContents();

                    //worksheet.PageSetup.FitToPages(1, 1);
                    worksheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;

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
        public byte[] DownloadFile(string path)
        {
            byte[]? fileBytes = null;
            try
            {
                fileBytes = System.IO.File.ReadAllBytes(path);
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return fileBytes;
        }
        public byte[] DownloadFilePI(string path, string pathttdSeller, string ttdImageSeller, string pathttdBuyer, string ttdBuyer, string pathttdManager, string ttdManager, string PIC, string Buyer, string Manager)
        {
            byte[] fileBytes = null;
            int targetRow = -1;
            try
            {
                using (var workbook = new XLWorkbook(path))
                {
                    var worksheet = workbook.Worksheet("Quotation");

                    byte[] imageData = new byte[0];
                    if (ttdImageSeller != "")
                    {
                        using (var stream = new FileStream(pathttdSeller + ttdImageSeller, FileMode.Open, FileAccess.Read))
                        {
                            imageData = new byte[stream.Length];
                            stream.Read(imageData, 0, (int)stream.Length);
                        }
                    }



                    byte[] imageDataBuyer = new byte[0]; ;
                    if (ttdBuyer != "")
                    {
                        using (var stream = new FileStream(pathttdBuyer + ttdBuyer, FileMode.Open, FileAccess.Read))
                        {
                            imageDataBuyer = new byte[stream.Length];
                            stream.Read(imageDataBuyer, 0, (int)stream.Length);
                        }
                    }


                    byte[] imageDataManager = new byte[0];
                    if (ttdManager != "")
                    {
                        using (var stream = new FileStream(pathttdManager + ttdManager, FileMode.Open, FileAccess.Read))
                        {
                            imageDataManager = new byte[stream.Length];
                            stream.Read(imageDataManager, 0, (int)stream.Length);
                        }

                    }


                    foreach (var row in worksheet.RowsUsed())
                    {
                        var cell = row.CellsUsed().FirstOrDefault(c => c.Value.ToString() == "Swift Code:");

                        if (cell != null)
                        {
                            targetRow = row.RowNumber();
                            break;
                        }
                    }


                    MemoryStream imageStream = new MemoryStream();
                    if (ttdImageSeller != "")
                    {
                        imageStream = new MemoryStream(imageData);
                    }
                         

                    MemoryStream imageStreamBuyer = new MemoryStream();
                    if (ttdBuyer != "")
                    {
                         imageStreamBuyer = new MemoryStream(imageDataBuyer);
                    }
                      

                    MemoryStream imageStreamManager = new MemoryStream();
                    if (ttdManager != "")
                    {
                         imageStreamManager = new MemoryStream(imageDataManager);
                    }
                        

                    targetRow++;
                    targetRow++;
                    targetRow++;

                    if (ttdImageSeller != "")
                    {
                        worksheet.AddPicture(imageStream)
                        .MoveTo(worksheet.Cell(targetRow, 2))
                        .WithSize(150, 65);
                    }


                    if (ttdBuyer != "")
                    {
                        worksheet.AddPicture(imageStreamBuyer)
                       .MoveTo(worksheet.Cell(targetRow, 5))
                       .WithSize(150, 65);
                    }
                       

                    if (ttdManager != "")
                    {
                        worksheet.AddPicture(imageStreamManager)
                        .MoveTo(worksheet.Cell(targetRow, 11))
                        .WithSize(150, 65);
                    }
 
                    targetRow++;
                    targetRow++;
                    targetRow++;
                    targetRow++;
                    worksheet.Cell(targetRow, 2).Value = "SELLER SIGNATURE:";
                    var rangeVendor = worksheet.Range(targetRow, 2, targetRow, 3);
                    rangeVendor.Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    rangeVendor.Merge();

                    worksheet.Cell(targetRow, 5).Value = "BUYER SIGNATURE:";
                    var rangeBuyer = worksheet.Range(targetRow, 5, targetRow, 6);
                    rangeBuyer.Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    rangeBuyer.Merge();

                    if (Manager != "")
                    {
                        worksheet.Cell(targetRow, 11).Value = "MANAGER SIGNATURE:";
                        var rangeManager = worksheet.Range(targetRow, 11, targetRow, 12);
                        rangeManager.Style.Border.TopBorder = XLBorderStyleValues.Thin;
                        rangeManager.Merge();
                    }

                    targetRow++;
                    worksheet.Cell(targetRow, 2).Value = PIC;
                    var rangePIC = worksheet.Range(targetRow, 2, targetRow, 3);
                    rangePIC.Merge();
                    rangePIC.Style.Font.Bold = true;

                    worksheet.Cell(targetRow, 5).Value = Buyer;
                    var rangePICBuyer = worksheet.Range(targetRow, 5, targetRow, 6);
                    rangePICBuyer.Merge();
                    rangePICBuyer.Style.Font.Bold = true;

                    if (Manager != "")
                    {
                        worksheet.Cell(targetRow, 11).Value = Manager;
                        var rangePICManager = worksheet.Range(targetRow, 11, targetRow, 12);
                        rangePICManager.Merge();
                        rangePICManager.Style.Font.Bold = true;
                    }



                    //using (var imageStream = new MemoryStream(imageData))
                    //{
                    //    targetRow++;
                    //    targetRow++;
                    //    targetRow++;
                    //    worksheet.AddPicture(imageStream)
                    //        .MoveTo(worksheet.Cell(targetRow,2))
                    //        .WithSize(150, 65);

                    //    targetRow++;
                    //    targetRow++;
                    //    targetRow++;
                    //    targetRow++;
                    //    worksheet.Cell(targetRow, 2).Value = "SELLER SIGNATURE:";
                    //    var rangeVendor = worksheet.Range(targetRow, 2, targetRow, 3);
                    //    rangeVendor.Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    //    rangeVendor.Merge();

                    //    targetRow++;
                    //    worksheet.Cell(targetRow, 2).Value = PIC;
                    //    var rangePIC = worksheet.Range(targetRow, 2, targetRow, 3);
                    //    rangePIC.Merge();
                    //    rangePIC.Style.Font.Bold = true;
                    //}

                    worksheet.Columns().AdjustToContents();

                    //worksheet.PageSetup.FitToPages(1, 1);
                    worksheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;

                    using (var memoryStream = new MemoryStream())
                    {
                        workbook.SaveAs(memoryStream);
                        fileBytes = memoryStream.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exception
                Console.WriteLine(ex.Message);
            }
            return fileBytes;
        }
        private async Task<IXLRange> SetIncoterm(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            try
            {
                var getData = await _http.GetFromJsonAsync<ResultModel<List<string>>>($"api/DA/GetImportMasterIncoTerm");
                if (getData.isSuccess == true)
                {
                    var Master = workbook.Worksheets.Add("MasterIncoTerm");
                    result = Master.Cell("A1").InsertData(getData.Data);
                    Master.Hide();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }
        private async Task<IXLRange> SetDestination(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            try
            {
                var getData = await _http.GetFromJsonAsync<ResultModel<List<string>>>($"api/DA/GetImportMasterDestination");
                if (getData.isSuccess == true)
                {
                    var Master = workbook.Worksheets.Add("MasterDestination");
                    result = Master.Cell("A1").InsertData(getData.Data);
                    Master.Hide();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }
        private async Task<IXLRange> SetEBSCIC(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            try
            {
                var getData = await _http.GetFromJsonAsync<ResultModel<List<string>>>($"api/DA/GetImportMasterEBSCIC");
                if (getData.isSuccess == true)
                {
                    var Master = workbook.Worksheets.Add("MasterEBSCIC");
                    result = Master.Cell("A1").InsertData(getData.Data);
                    Master.Hide();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }
        private async Task<IXLRange> SetLoading(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            try
            {
                var getData = await _http.GetFromJsonAsync<ResultModel<List<string>>>($"api/DA/GetImportMasterLoading");
                if (getData.isSuccess == true)
                {
                    var Master = workbook.Worksheets.Add("MasterLoading");
                    result = Master.Cell("A1").InsertData(getData.Data);
                    Master.Hide();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }
        private async Task<IXLRange> SetShipment(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            try
            {
                var getData = await _http.GetFromJsonAsync<ResultModel<List<string>>>($"api/DA/GetImportMasterShipment");
                if (getData.isSuccess == true)
                {
                    var Master = workbook.Worksheets.Add("MasterShipment");
                    result = Master.Cell("A1").InsertData(getData.Data);
                    Master.Hide();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }
        private async Task<IXLRange> SetTOP(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            try
            {
                var getData = await _http.GetFromJsonAsync<ResultModel<List<string>>>($"api/DA/GetImportMasterTOP");
                if (getData.isSuccess == true)
                {
                    var Master = workbook.Worksheets.Add("MasterTOP");
                    result = Master.Cell("A1").InsertData(getData.Data);
                    Master.Hide();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return result;
        }
        public async Task<byte[]> ExportPO(List<ImportUploadPO> data)
        {
            byte[]? result = null;
            int inttmp = 1000;
            int row = 1;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("PO Line");

                    foreach (var item in data)
                    {
                        worksheet.Cell(row, 1).Value = inttmp;
                        worksheet.Cell(row, 2).Value = "Item";
                        worksheet.Cell(row, 3).Value = item.IdItem.ToString();
                        worksheet.Cell(row, 4).Value = "";
                        worksheet.Cell(row, 5).Value = "NOWHT";
                        worksheet.Cell(row, 6).Value = "1";
                        worksheet.Cell(row, 7).Value = "";
                        worksheet.Cell(row, 8).Value = "0";
                        worksheet.Cell(row, 9).Value = "No";
                        worksheet.Cell(row, 10).Value = "";
                        worksheet.Cell(row, 11).Value = "";
                        worksheet.Cell(row, 12).Value = "";
                        worksheet.Cell(row, 13).Value = item.Qty.ToString();
                        worksheet.Cell(row, 14).Value = "0";
                        worksheet.Cell(row, 15).Value = "0";
                        worksheet.Cell(row, 16).Value = item.Qty.ToString();
                        worksheet.Cell(row, 17).Value = "0";
                        worksheet.Cell(row, 18).Value = "";
                        worksheet.Cell(row, 19).Value = "0";
                        worksheet.Cell(row, 20).Value = "";
                        worksheet.Cell(row, 21).Value = "0";
                        worksheet.Cell(row, 22).Value = "0";
                        worksheet.Cell(row, 23).Value = "0";
                        worksheet.Cell(row, 24).Value = "0";
                        worksheet.Cell(row, 25).Value = "No";
                        worksheet.Cell(row, 26).Value = "0";
                        worksheet.Cell(row, 27).Value = "";
                        worksheet.Cell(row, 28).Value = "0";
                        worksheet.Cell(row, 29).Value = "No";
                        worksheet.Cell(row, 30).Value = "0";
                        worksheet.Cell(row, 31).Value = "";
                        worksheet.Cell(row, 32).Value = "0";
                        worksheet.Cell(row, 33).Value = item.Price.ToString();
                        worksheet.Cell(row, 34).Value = "0";
                        worksheet.Cell(row, 35).Value = "0";
                        worksheet.Cell(row, 36).Value = "0";
                        worksheet.Cell(row, 37).Value = "0";
                        worksheet.Cell(row, 38).Value = "PPN11%";

                        row++;
                        inttmp = inttmp + 1000;
                    }



                    worksheet.Columns().AdjustToContents();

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
        public async Task<byte[]> ExportProgress(List<ImportDataProgress> data)
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("Import Progress");



                    worksheet.Cell(row, 1).Value = "Id System";
                    worksheet.Cell(row, 2).Value = "Site Name";
                    worksheet.Cell(row, 3).Value = "Category Name";
                    worksheet.Cell(row, 4).Value = "Vendor Name";
                   // worksheet.Cell(row, 5).Value = "Status Name";
                    worksheet.Cell(row, 5).Value = "PI Number";
                    worksheet.Cell(row, 6).Value = "PI Date";
                    worksheet.Cell(row, 7).Value = "PO Number";
                    worksheet.Cell(row, 8).Value = "PO Date";
                    worksheet.Cell(row, 9).Value = "Sumbit Finance Date";
                    worksheet.Cell(row, 10).Value = "Sumbit Finance Balance";
                    worksheet.Cell(row, 11).Value = "Incoterm";
                    worksheet.Cell(row, 12).Value = "Total Party";
                    worksheet.Cell(row, 13).Value = "Count Container";
                    worksheet.Cell(row, 14).Value = "Container";
                    // worksheet.Cell(row, 13).Value = "Delivery Time";
                    //worksheet.Cell(row, 14).Value = "EBS CIC";
                    worksheet.Cell(row, 15).Value = "TOP";
                    worksheet.Cell(row, 16).Value = "Port Of Loading";
                    worksheet.Cell(row, 17).Value = "Destination";
                    worksheet.Cell(row, 18).Value = "Plan ETA";
                    worksheet.Cell(row, 19).Value = "ETD";
                    worksheet.Cell(row, 20).Value = "ETA";
                    worksheet.Cell(row, 21).Value = "Receive DC Date";
                    worksheet.Cell(row, 22).Value = "Note";
                    worksheet.Cell(row, 23).Value = "Start Date";
                    worksheet.Cell(row, 24).Value = "Last Date";
                    worksheet.Cell(row, 25).Value = "Total Days";
                    worksheet.Cell(row, 26).Value = "Status Name";


                    //(dt["ReceiveDCDate"] != DBNull.Value) ? Convert.ToDateTime(dt["ReceiveDCDate"]) : DateTime.MinValue;
                    foreach (var item in data)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item.ImportHeaders.IdCode;
                        worksheet.Cell(row, 2).Value = item.ImportHeaders.SiteName;
                        worksheet.Cell(row, 3).Value = item.ImportHeaders.CategoryName;
                        worksheet.Cell(row, 4).Value = item.ImportHeaders.VendorName;
                       // worksheet.Cell(row, 5).Value = item.ImportHeaders.StatusName;
                        worksheet.Cell(row, 5).Value = item.ImportHeadersPI.InvoiceNumber;
                        worksheet.Cell(row, 6).Value = item.ImportHeadersPI.InvoiceDate;
                        worksheet.Cell(row, 7).Value = item.ImportHeadersPO.PONumber;
                        worksheet.Cell(row, 8).Value = (item.ImportHeadersPO.PODate != DateTime.MinValue) ? Convert.ToDateTime(item.ImportHeadersPO.PODate): "";
                        worksheet.Cell(row, 9).Value = (item.ImportHeaders.SumbitFinanceDate != DateTime.MinValue) ? Convert.ToDateTime(item.ImportHeaders.SumbitFinanceDate) : "";
                        worksheet.Cell(row, 10).Value = (item.ImportHeaders.Payment != DateTime.MinValue) ? Convert.ToDateTime(item.ImportHeaders.Payment) : "";
                        worksheet.Cell(row, 11).Value = item.ImportPIRemarks.Incoterm;
                        worksheet.Cell(row, 12).Value = item.ImportPIRemarks.TotalParty;

                        string CountContainer = "";
                        string Container = "";

                        if (item.ImportPIRemarks.TotalParty != "")
                        {
                            string getCount = item.ImportPIRemarks.TotalParty.Replace(" ", "").Substring(0, 2);
                            if (int.TryParse(getCount, out int value) == true)
                            {
                                CountContainer = getCount;
                            }
                            else
                            {
                                string tmpVal = getCount.Substring(0, 1);
                                if (int.TryParse(tmpVal, out int valuedata) == true)
                                {
                                    CountContainer = tmpVal;
                                }
                                else
                                {
                                    CountContainer = "";
                                }
                            }

                            if (item.ImportPIRemarks.TotalParty.Contains("20") && item.ImportPIRemarks.TotalParty.Contains("40"))
                            {
                                Container = "20/40";
                            }
                            else if (item.ImportPIRemarks.TotalParty.Contains("20"))
                            {
                                Container = "20";
                            }
                            else if (item.ImportPIRemarks.TotalParty.Contains("40"))
                            {
                                Container = "40";
                            }
                            else
                            {
                                Container = "";
                            }
                        }

                        worksheet.Cell(row, 13).Value = CountContainer;
                        worksheet.Cell(row, 14).Value = Container;

                        // worksheet.Cell(row, 13).Value = item.ImportPIRemarks.DeliveryTime;
                        // worksheet.Cell(row, 14).Value = item.ImportPIRemarks.EBSCIC;
                        worksheet.Cell(row, 15).Value = item.ImportPIRemarks.TOP;
                        worksheet.Cell(row, 16).Value = item.ImportPIRemarks.PortOfLoading;
                        worksheet.Cell(row, 17).Value = item.ImportPIRemarks.Destination;
                        worksheet.Cell(row, 18).Value = (item.ImportHeaders.PlanETA != string.Empty) ? item.ImportHeaders.PlanETA : "";
                        worksheet.Cell(row, 19).Value = (item.ImportHeaders.ETD != DateTime.MinValue) ? Convert.ToDateTime(item.ImportHeaders.ETD) : "";
                        worksheet.Cell(row, 20).Value = (item.ImportHeaders.ETD != DateTime.MinValue) ? Convert.ToDateTime(item.ImportHeaders.ETA) : "";
                        worksheet.Cell(row, 21).Value = (item.ReceiveDCDate != DateTime.MinValue) ? Convert.ToDateTime(item.ReceiveDCDate) : "";
                        worksheet.Cell(row, 22).Value = item.ImportHeaders.Note;
                        worksheet.Cell(row, 23).Value = (item.StartDate != DateTime.MinValue) ? Convert.ToDateTime(item.StartDate) : "";
                        worksheet.Cell(row, 24).Value = (item.LastDate != DateTime.MinValue) ? Convert.ToDateTime(item.LastDate) : "";
                        worksheet.Cell(row, 25).Value = item.TotalDays.ToString();
                        worksheet.Cell(row, 26).Value = item.ImportHeaders.StatusName;

                    }

                    worksheet.Columns().AdjustToContents();

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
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

        private DataTable ToConvertDataTable(List<ImportDataProgress> items)
        {
            DataTable dt = new DataTable();

            // Menambahkan kolom untuk properti-propertri di ImportDataProgress
            dt.Columns.Add("ImportHeaders");
            dt.Columns.Add("ImportHeadersPI");
            dt.Columns.Add("ImportPIRemarks");
            dt.Columns.Add("ImportHeadersPO");
            dt.Columns.Add("ReceiveDCDate", typeof(DateTime)); // Kolom tipe DateTime

            foreach (ImportDataProgress item in items)
            {
                // Mengisi data ke dalam row DataTable
                var row = dt.NewRow();
                row["ImportHeaders"] = item.ImportHeaders;
                row["ImportHeadersPI"] = item.ImportHeadersPI;
                row["ImportPIRemarks"] = item.ImportPIRemarks;
                row["ImportHeadersPO"] = item.ImportHeadersPO;
                row["ReceiveDCDate"] = item.ReceiveDCDate;

                dt.Rows.Add(row);
            }

            return dt;
        }



    }
}
