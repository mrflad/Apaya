using Microsoft.AspNetCore.Mvc;
using SCBR.Models.Monitoring;
using ClosedXML.Excel;
using ClosedXML;
using System.Data;
using System.Net.Mail;
using System.Net;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Bibliography;
using SCBR.Models.DbModel;
using SCBR.Models;
using static System.Net.WebRequestMethods;

namespace SCBR.Services
{
    public class MonitoringBRService
    {


        public static string SendMailV2(int reset, string emailUser, string emailSenderq, string link, string passemail, string email, string IdCode, string attachmentPath)
        {
            List<string> emailUsher = new List<string>();
            emailUsher.Clear();
            if (emailUser.Length > 0)
            {
                string[] splittedStrings = emailUser.Split(',');

                foreach (string str in splittedStrings)
                {
                    if (str != "" && str.Length > 0)
                    {
                        emailUsher.Add(str);
                    }
                }
                //emailUsher.Add(emailSenderq);
            }
            


            string respon;
            try
            {
                string fromMail = email;//"yekto.priyandhani@mitra10.com";
                string fromPass = passemail;//"ytrewq";
                NetworkCredential networkCredential = new(fromMail, fromPass);//new(email, passemail);

                using (SmtpClient smtp = new())
                {
                    MailMessage message = new MailMessage();
                    message.From = new MailAddress(fromMail);

                    //emailUser = "yekto.priyandhani@mitra10.com";
                    //message.To.Add(new MailAddress(emailUser));

                    foreach (string emailk in emailUsher)
                    {
                        message.To.Add(new MailAddress(emailk));
                    }

                    message.Subject = "Monitoring Notification " + IdCode + "";
                    //message.Body = "<!DOCTYPE html><html lang=en><head>    <meta charset=UTF-8>    <meta name=viewport content=width=device-width, initial-scale=1.0>    <title>Monitoring Notification " + IdCode + "</title>    <style>        body {            font-family: 'Arial', sans-serif;            background-color: #f4f4f4;            margin: 0;            padding: 0;            display: flex;            justify-content: center;            align-items: center;            height: 100vh;        }        .message-container {            background-color: #fff;            border-radius: 8px;            box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);            padding: 20px;            text-align: Left;        }        h1 {            color: #333;        }        p {            color: #555;        }        .btn {            display: inline-block;            padding: 10px 20px;            margin-top: 20px;            text-decoration: none;            background-color: #3498db;            color: #fff;            border-radius: 5px;            transition: background-color 0.3s;        }        .btn:hover {            background-color: #2980b9;        }    </style></head><body>    <div class=message-container>        <h1>Monitoring Notification " + IdCode + "</h1>        <p>You have a notification for Monitoring Module  "+link+", please check<p></p>        <a href='"+link+"' class=btn>Here</a>    </div></body></html>";
                    message.Body = "<!DOCTYPE html><html lang=en><head>    <meta charset=UTF-8>    <meta name=viewport content=width=device-width, initial-scale=1.0>    <title>Monitoring Notification " + IdCode + "</title>    <style>        body {            font-family: 'Arial', sans-serif;            background-color: #f4f4f4;            margin: 0;            padding: 0;            display: flex;            justify-content: center;            align-items: center;            height: 100vh;        }        .message-container {            background-color: #fff;            border-radius: 8px;            box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);            padding: 20px;            text-align: Left;        }        h1 {            color: #333;        }        p {            color: #555;        }        .btn {            display: inline-block;            padding: 10px 20px;            margin-top: 20px;            text-decoration: none;            background-color: #3498db;            color: #fff;            border-radius: 5px;            transition: background-color 0.3s;        }        .btn:hover {            background-color: #2980b9;        }    </style></head><body>    <div class=message-container>        <h1>Ticket ID Monitoring " + IdCode + "</h1>        <p>You have a notification for Monitoring Module. "+emailSenderq+" has uploaded the file , please check<p></p>        <a href='"+link+"' class=btn>Here</a>    </div></body></html>";
                    message.IsBodyHtml = true;

                    Attachment attachment = new Attachment(attachmentPath);
                    message.Attachments.Add(attachment);


                    smtp.Credentials = networkCredential;
                    smtp.Port = 587;
                    smtp.Host = "mail.mitra10.com";
                    smtp.EnableSsl = true;

                    smtp.Send(message);
                    respon = "Berhasil";
                }
            }
            catch (Exception ex)
            {
                respon = "Gagal";
            }
            return respon;
        }

        public DataTable ConvertToDataTable(List<DetailTemplate> data)
        {
            DataTable dataTable = new DataTable();
            // Menambahkan kolom ke DataTable berdasarkan model ReconciledDC
            //dataTable.Columns.Add("WaveNumber", typeof(string));
            dataTable.Columns.Add("IdCode", typeof(string));
            dataTable.Columns.Add("Id", typeof(string));
            dataTable.Columns.Add("SiteCode", typeof(int));
            dataTable.Columns.Add("SiteName", typeof(string));
            dataTable.Columns.Add("Category", typeof(string));
            dataTable.Columns.Add("MasterBrand", typeof(string));
            dataTable.Columns.Add("ItemCode", typeof(string));
            dataTable.Columns.Add("Description", typeof(string));
            dataTable.Columns.Add("Quantity", typeof(string));
            dataTable.Columns.Add("Value", typeof(string));
            dataTable.Columns.Add("Groups", typeof(string));
            dataTable.Columns.Add("RemarkFromIC", typeof(string));
            dataTable.Columns.Add("FeedBack", typeof(string));
            dataTable.Columns.Add("FeedBackIC", typeof(string));
            dataTable.Columns.Add("IdStatus", typeof(string));
            dataTable.Columns.Add("Reason");

            // Mengisi data ke DataTable
            foreach (var item in data)
            {
                dataTable.Rows.Add(
                    item.IdCode,
                    item.Id,
                    item.SiteCode,
                    item.SiteName,
                    item.Category,
                    item.MasterBrand,
                    item.ItemCode,
                    item.Description,
                    Convert.ToInt32(item.Quantity),
                    Convert.ToInt32(item.Value),
                    item.Groups,
                    item.RemarkFromIC,
                    item.Feedback,
                    item.FeedbackIC,
                    item.IdStatus,
                    item.Reason
                    );
            }

            return dataTable;
        }

        public DataTable ConvertToDataTableSummary(List<RespDS> data)
        {
            DataTable dataTable = new DataTable();
            // Menambahkan kolom ke DataTable berdasarkan model ReconciledDC
            //dataTable.Columns.Add("WaveNumber", typeof(string));
            dataTable.Columns.Add("IdCode", typeof(string));
            dataTable.Columns.Add("Id", typeof(string));
            dataTable.Columns.Add("IdHeader", typeof(string));
            dataTable.Columns.Add("SiteCode", typeof(int));
            dataTable.Columns.Add("SiteName", typeof(string));
            dataTable.Columns.Add("Category", typeof(string));
            dataTable.Columns.Add("MasterBrand", typeof(string));
            dataTable.Columns.Add("ItemCode", typeof(string));
            dataTable.Columns.Add("Description", typeof(string));
            dataTable.Columns.Add("Quantity", typeof(string));
            dataTable.Columns.Add("Value", typeof(string));
            dataTable.Columns.Add("Groups", typeof(string));
            dataTable.Columns.Add("RemarkFromIC", typeof(string));
            dataTable.Columns.Add("FeedBack", typeof(string));
            dataTable.Columns.Add("FeedBackIC", typeof(string));
            dataTable.Columns.Add("IdStatus", typeof(string));
            dataTable.Columns.Add("Reason",typeof(string));
            dataTable.Columns.Add("EditStatus", typeof(string));
            dataTable.Columns.Add("Remark", typeof(string));
            dataTable.Columns.Add("Editor", typeof(string));
            dataTable.Columns.Add("EditTime", typeof(string));

            // Mengisi data ke DataTable
            foreach (var item in data)
            {
                dataTable.Rows.Add(
                    item.IdCode,
                    item.Id,
                    item.IdHeader,
                    item.SiteCode,
                    item.SiteName,
                    item.Category,
                    item.MasterBrand,
                    item.ItemCode,
                    item.Description,
                    item.Quantity,
                    item.Value,
                    item.Groups,
                    item.RemarkFromIC,
                    item.Feedback,
                    item.FeedbackIC,
                    item.IdStatus,
                    item.Reason,
                    item.EditStatus,
                    item.Remark,
                    item.Editor,
                    item.EditTime
                    );
            }

            return dataTable;
        }

        public async Task<byte[]> ExportProgress(DataTable data, QueryModel<Header> head, HttpClient _http)
        {
            byte[]? result = null;
            int row = 1;
            string idcode;

            try
            {

                using (var wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("MonitoringSheet");

                    worksheet.Cell(row, 1).Value = "ID Pelaporan";
                    worksheet.Cell(row, 2).Value = head.Data.IdCode.ToString();
                    row++;
                    worksheet.Cell(row, 1).Value = "Nama";
                    worksheet.Cell(row, 2).Value = head.Data.Email.ToString();
                    row++;
                    worksheet.Cell(row, 1).Value = "MD/OPS/DC";
                    worksheet.Cell(row, 2).Value = head.Data.EmailTo.ToString();
                    row++;
                    worksheet.Cell(row, 1).Value = "Tanggal";
                    worksheet.Cell(row, 2).Value = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                    row++;
                    row++;
                    worksheet.Cell(row, 1).Value = "Ticket ID";
                    worksheet.Cell(row, 2).Value = "Id Detail";
                    worksheet.Cell(row, 3).Value = "Site Code";
                    worksheet.Cell(row, 4).Value = "Site Name";
                    worksheet.Cell(row, 5).Value = "Category";
                    worksheet.Cell(row, 6).Value = "Master Brand";
                    worksheet.Cell(row, 7).Value = "Item Code";
                    worksheet.Cell(row, 8).Value = "Description";
                    worksheet.Cell(row, 9).Value = "Quantity";
                    worksheet.Cell(row, 10).Value = "Value";
                    worksheet.Cell(row, 11).Value = "Groups";
                    worksheet.Cell(row, 12).Value = "Remarks From IC";
                    worksheet.Cell(row, 13).Value = "Feedback MD/OPS/DC";
                    worksheet.Cell(row, 14).Value = "Feedback IC";
                    worksheet.Cell(row, 15).Value = "Status";
                    worksheet.Cell(row, 16).Value = "Reason";

                    foreach (var cell in worksheet.Range(worksheet.Cell(row, 1), worksheet.Cell(row, 16)).Cells())
                    {
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                    }

                    //(dt["ReceiveDCDate"] != DBNull.Value) ? Convert.ToDateTime(dt["ReceiveDCDate"]) : DateTime.MinValue;

                    IXLRange fbrange = await setFbRange(_http, wb);

                    foreach (DataRow item in data.Rows)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item["IdCode"].ToString();
                        worksheet.Cell(row, 2).Value = item["Id"].ToString();//Convert.ToInt32(item["Id"]) ;
                        worksheet.Cell(row, 3).Value = item["SiteCode"].ToString();
                        worksheet.Cell(row, 4).Value = item["SiteName"].ToString();
                        worksheet.Cell(row, 5).Value = item["Category"].ToString();
                        worksheet.Cell(row, 6).Value = item["MasterBrand"].ToString();
                        worksheet.Cell(row, 7).Value = item["ItemCode"].ToString();
                        worksheet.Cell(row, 8).Value = item["Description"].ToString();
                        worksheet.Cell(row, 9).Value = item["Quantity"].ToString();//Convert.ToDecimal(item["Quantity"]) ;
                        worksheet.Cell(row, 10).Value = item["Value"].ToString();//Convert.ToDecimal(item["Value"]) ;
                        worksheet.Cell(row, 11).Value = item["Groups"].ToString();
                        worksheet.Cell(row, 12).Value = item["RemarkFromIC"].ToString();
                        worksheet.Cell(row, 13).Value = item["Feedback"].ToString();

                        
                        worksheet.Cell(row, 13).SetDataValidation().List(fbrange);
                        var rangeFeedback = worksheet.Range(row, 13, row, 13);
                        rangeFeedback.Merge();

                        //IXLRange fbrange = await setFbRange(_http, wb);
                        //worksheet.Cell(row, 13).SetDataValidation().List(fbrange);
                        //var rangeFeedback = worksheet.Range(row, 1, row, 2);
                        //rangeFeedback.Merge();

                        worksheet.Cell(row, 14).Value = item["FeedBackIC"].ToString();
                        if ((Convert.ToInt32(item["IdStatus"])) == 1)
                        {
                            worksheet.Cell(row, 15).Value = "IC Review";
                        }
                        else if ((Convert.ToInt32(item["IdStatus"])) == 2)
                        {
                            worksheet.Cell(row, 15).Value = "Feedback MD/OPS/DC";
                        }
                        else if ((Convert.ToInt32(item["IdStatus"])) == 3)
                        {
                            worksheet.Cell(row, 15).Value = "Done";
                        }
                        else if((Convert.ToInt32(item["IdStatus"])) == 4)
                        {
                            worksheet.Cell(row, 15).Value = "REJECTED by MD/OPS/DC";
                        }
                        else if ((Convert.ToInt32(item["IdStatus"])) == 5)
                        {
                            worksheet.Cell(row, 15).Value = "REJECTED by IC";
                        }
                        ////////////////////////////////////////////////////////////////

                        if((Convert.ToInt32(item["IdStatus"])) == 3)
                        {
                            worksheet.Cell(row, 16).Value = "";
                        }
                        else
                        {
                            worksheet.Cell(row, 16).Value = item["Reason"].ToString();
                        }
                        
                        for (int i = 1; i <= 2; i++)
                        {
                            var cell = worksheet.Cell(row, i);
                            cell.Value = item[i - 1].ToString();
                            // Memberi warna abu-abu pada kolom IdCode dan Id
                            if (i == 1 || i == 2)
                            {
                                cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                            }
                        }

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

        public async Task<byte[]> ExportProgressAttach(DataTable data, QueryModel<Header> head)
        {
            byte[]? result = null;
            int row = 1;
            string idcode;

            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("MonitoringSheet");

                    worksheet.Cell(row, 1).Value = "ID Pelaporan";
                    worksheet.Cell(row, 2).Value = head.Data.IdCode.ToString();
                    row++;
                    worksheet.Cell(row, 1).Value = "Nama";
                    worksheet.Cell(row, 2).Value = head.Data.Email.ToString();
                    row++;
                    worksheet.Cell(row, 1).Value = "MD/OPS/DC";
                    worksheet.Cell(row, 2).Value = head.Data.EmailTo.ToString();
                    row++;
                    worksheet.Cell(row, 1).Value = "Tanggal";
                    worksheet.Cell(row, 2).Value = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                    row++;
                    row++;
                    worksheet.Cell(row, 1).Value = "Ticket ID";
                    worksheet.Cell(row, 2).Value = "Id Detail";
                    worksheet.Cell(row, 3).Value = "Site Code";
                    worksheet.Cell(row, 4).Value = "Site Name";
                    worksheet.Cell(row, 5).Value = "Category";
                    worksheet.Cell(row, 6).Value = "Master Brand";
                    worksheet.Cell(row, 7).Value = "Item Code";
                    worksheet.Cell(row, 8).Value = "Description";
                    worksheet.Cell(row, 9).Value = "Quantity";
                    worksheet.Cell(row, 10).Value = "Value";
                    worksheet.Cell(row, 11).Value = "Groups";
                    worksheet.Cell(row, 12).Value = "Remarks From IC";
                    worksheet.Cell(row, 13).Value = "Feedback MD/OPS/DC";
                    worksheet.Cell(row, 14).Value = "Feedback IC";
                    worksheet.Cell(row, 15).Value = "Status";
                    worksheet.Cell(row, 16).Value = "Reason";

                    foreach (var cell in worksheet.Range(worksheet.Cell(row, 1), worksheet.Cell(row, 16)).Cells())
                    {
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                    }

                    //(dt["ReceiveDCDate"] != DBNull.Value) ? Convert.ToDateTime(dt["ReceiveDCDate"]) : DateTime.MinValue;
                    foreach (DataRow item in data.Rows)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item["IdCode"].ToString();
                        worksheet.Cell(row, 2).Value = item["Id"].ToString();//Convert.ToInt32(item["Id"]) ;
                        worksheet.Cell(row, 3).Value = item["SiteCode"].ToString();
                        worksheet.Cell(row, 4).Value = item["SiteName"].ToString();
                        worksheet.Cell(row, 5).Value = item["Category"].ToString();
                        worksheet.Cell(row, 6).Value = item["MasterBrand"].ToString();
                        worksheet.Cell(row, 7).Value = item["ItemCode"].ToString();
                        worksheet.Cell(row, 8).Value = item["Description"].ToString();
                        worksheet.Cell(row, 9).Value = item["Quantity"].ToString();//Convert.ToDecimal(item["Quantity"]) ;
                        worksheet.Cell(row, 10).Value = item["Value"].ToString();//Convert.ToDecimal(item["Value"]) ;
                        worksheet.Cell(row, 11).Value = item["Groups"].ToString();
                        worksheet.Cell(row, 12).Value = item["RemarkFromIC"].ToString();
                        worksheet.Cell(row, 13).Value = item["FeedBack"].ToString();
                        worksheet.Cell(row, 14).Value = item["FeedBackIC"].ToString();
                        //worksheet.Cell(row, 15).Value = item["IdStatus"].ToString();
                        if ((Convert.ToInt32(item["IdStatus"])) == 1)
                        {
                            worksheet.Cell(row, 15).Value = "IC Review";
                        }
                        else if ((Convert.ToInt32(item["IdStatus"])) == 2)
                        {
                            worksheet.Cell(row, 15).Value = "Feedback MD/OPS/DC";
                        }
                        else if ((Convert.ToInt32(item["IdStatus"])) == 3)
                        {
                            worksheet.Cell(row, 15).Value = "Done";
                        }
                        else if ((Convert.ToInt32(item["IdStatus"])) == 4)
                        {
                            worksheet.Cell(row, 15).Value = "REJECTED by MD/OPS/DC";
                        }
                        else if ((Convert.ToInt32(item["IdStatus"])) == 5)
                        {
                            worksheet.Cell(row, 15).Value = "REJECTED by IC";
                        }
                        ////////////////////////////////////////////////////////////////

                        worksheet.Cell(row, 16).Value = item["Reason"].ToString();


                        for (int i = 1; i <= 2; i++)
                        {
                            var cell = worksheet.Cell(row, i);
                            cell.Value = item[i - 1].ToString();
                            // Memberi warna abu-abu pada kolom IdCode dan Id
                            if (i == 1 || i == 2)
                            {
                                cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                            }
                        }

                    }

                    worksheet.Columns().AdjustToContents();

                    using (MemoryStream stream = new MemoryStream())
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

        public async Task<byte[]> ExportProgressSummary(DataTable data, ReqDS datex)
        {
            byte[]? result = null;
            int row = 1;

            try
            {

                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("MonitoringSheet");

                    worksheet.Cell(row, 1).Value = "Start Date";
                    worksheet.Cell(row, 2).Value = datex.StartDate.ToString();
                    row++;
                    worksheet.Cell(row, 1).Value = "End Date";
                    worksheet.Cell(row, 2).Value = datex.EndDate.ToString();
                    row++;
                    worksheet.Cell(row, 1).Value = "Date Download";
                    worksheet.Cell(row, 2).Value = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                    row++;
                    row++;
                    worksheet.Cell(row, 1).Value = "Ticket ID";
                    worksheet.Cell(row, 2).Value = "Id";
                    worksheet.Cell(row, 3).Value = "Id Header";
                    worksheet.Cell(row, 4).Value = "Site Code";
                    worksheet.Cell(row, 5).Value = "Site Name";
                    worksheet.Cell(row, 6).Value = "Category";
                    worksheet.Cell(row, 7).Value = "Master Brand";
                    worksheet.Cell(row, 8).Value = "Item Code";
                    worksheet.Cell(row, 9).Value = "Description";
                    worksheet.Cell(row, 10).Value = "Quantity";
                    worksheet.Cell(row, 11).Value = "Value";
                    worksheet.Cell(row, 12).Value = "Groups";
                    worksheet.Cell(row, 13).Value = "Remarks From IC";
                    worksheet.Cell(row, 14).Value = "Feedback MD/OPS/DC";
                    worksheet.Cell(row, 15).Value = "Feedback IC";
                    worksheet.Cell(row, 16).Value = "Status";
                    worksheet.Cell(row, 17).Value = "Reason";
                    worksheet.Cell(row, 18).Value = "Edit Status";
                    worksheet.Cell(row, 19).Value = "Remark";
                    worksheet.Cell(row, 20).Value = "Editor";
                    worksheet.Cell(row, 21).Value = "Edit Time";

                    foreach (var cell in worksheet.Range(worksheet.Cell(row, 1), worksheet.Cell(row, 21)).Cells())
                    {
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                    }

                    //(dt["ReceiveDCDate"] != DBNull.Value) ? Convert.ToDateTime(dt["ReceiveDCDate"]) : DateTime.MinValue;
                    foreach (DataRow item in data.Rows)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item["IdCode"].ToString();
                        worksheet.Cell(row, 2).Value = item["Id"].ToString();
                        worksheet.Cell(row, 3).Value = item["IdHeader"].ToString();
                        worksheet.Cell(row, 4).Value = item["SiteCode"].ToString();
                        worksheet.Cell(row, 5).Value = item["SiteName"].ToString();
                        worksheet.Cell(row, 6).Value = item["Category"].ToString();
                        worksheet.Cell(row, 7).Value = item["MasterBrand"].ToString();
                        worksheet.Cell(row, 8).Value = item["ItemCode"].ToString();
                        worksheet.Cell(row, 9).Value = item["Description"].ToString();
                        worksheet.Cell(row, 10).Value = item["Quantity"].ToString();//Convert.ToDecimal(item["Quantity"]) ;
                        worksheet.Cell(row, 11).Value = item["Value"].ToString();//Convert.ToDecimal(item["Value"]) ;
                        worksheet.Cell(row, 12).Value = item["Groups"].ToString();
                        worksheet.Cell(row, 13).Value = item["RemarkFromIC"].ToString();
                        worksheet.Cell(row, 14).Value = item["FeedBack"].ToString();
                        worksheet.Cell(row, 15).Value = item["FeedBackIC"].ToString();
                        if ((Convert.ToInt32(item["IdStatus"])) == 1)
                        {
                            worksheet.Cell(row, 16).Value = "IC Review";
                        }
                        else if ((Convert.ToInt32(item["IdStatus"])) == 2)
                        {
                            worksheet.Cell(row, 16).Value = "Feedback MD/OPS/DC";
                        }
                        else if ((Convert.ToInt32(item["IdStatus"])) == 3)
                        {
                            worksheet.Cell(row, 16).Value = "Done";
                        }
                        else if ((Convert.ToInt32(item["IdStatus"])) == 4)
                        {
                            worksheet.Cell(row, 16).Value = "REJECTED by MD/OPS/DC";
                        }
                        else if ((Convert.ToInt32(item["IdStatus"])) == 5)
                        {
                            worksheet.Cell(row, 16).Value = "REJECTED by IC";
                        }
                        ////////////////////////////////////////////////////////////////

                        if ((Convert.ToInt32(item["IdStatus"])) == 3)
                        {
                            worksheet.Cell(row, 17).Value = "";
                        }
                        else
                        {
                            worksheet.Cell(row, 17).Value = item["Reason"].ToString();
                        }

                        //////////////////////////////////////////////////////////////////
                        if ((Convert.ToInt32(item["EditStatus"])) == 1)
                        {
                            worksheet.Cell(row, 18).Value = "IC Review";
                        }
                        else if ((Convert.ToInt32(item["EditStatus"])) == 2)
                        {
                            worksheet.Cell(row, 18).Value = "Feedback MD/OPS/DC";
                        }
                        else if ((Convert.ToInt32(item["EditStatus"])) == 3)
                        {
                            worksheet.Cell(row, 18).Value = "Done";
                        }
                        else if ((Convert.ToInt32(item["EditStatus"])) == 4)
                        {
                            worksheet.Cell(row, 18).Value = "REJECTED by MD/OPS/DC";
                        }
                        else if ((Convert.ToInt32(item["EditStatus"])) == 5)
                        {
                            worksheet.Cell(row, 18).Value = "REJECTED by IC";
                        }
                        //////////////////////////////////////////////////////////////////

                        worksheet.Cell(row, 19).Value = item["Remark"].ToString();
                        worksheet.Cell(row, 20).Value = item["Editor"].ToString();
                        worksheet.Cell(row, 21).Value = item["EditTime"].ToString();

                        //for (int i = 1; i <= 2; i++)
                        //{
                        //    var cell = worksheet.Cell(row, i);
                        //    cell.Value = item[i - 1].ToString();
                        //    // Memberi warna abu-abu pada kolom IdCode dan Id
                        //    if (i == 1 || i == 2)
                        //    {
                        //        cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                        //    }
                        //}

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

        public async Task<byte[]> ExportProgressSummaryDetail(DataTable data, ReqDS datex)
        {
            byte[]? result = null;
            int row = 1;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("MonitoringSheet");

                    worksheet.Cell(row, 1).Value = "Start Date";
                    worksheet.Cell(row, 2).Value = datex.StartDate.ToString();
                    row++;
                    worksheet.Cell(row, 1).Value = "End Date";
                    worksheet.Cell(row, 2).Value = datex.EndDate.ToString();
                    row++;
                    worksheet.Cell(row, 1).Value = "Date Download";
                    worksheet.Cell(row, 2).Value = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                    row++;
                    row++;
                    worksheet.Cell(row, 1).Value = "Ticket ID";
                    worksheet.Cell(row, 2).Value = "Id";
                    worksheet.Cell(row, 3).Value = "Site Code";
                    worksheet.Cell(row, 4).Value = "Site Name";
                    worksheet.Cell(row, 5).Value = "Category";
                    worksheet.Cell(row, 6).Value = "Master Brand";
                    worksheet.Cell(row, 7).Value = "Item Code";
                    worksheet.Cell(row, 8).Value = "Description";
                    worksheet.Cell(row, 9).Value = "Quantity";
                    worksheet.Cell(row, 10).Value = "Value";
                    worksheet.Cell(row, 11).Value = "Groups";
                    worksheet.Cell(row, 12).Value = "Remarks From IC";
                    worksheet.Cell(row, 13).Value = "Feedback MD/OPS/DC";
                    worksheet.Cell(row, 14).Value = "Feedback IC";
                    worksheet.Cell(row, 15).Value = "Status";
                    worksheet.Cell(row, 16).Value = "Reason";
                    

                    foreach (var cell in worksheet.Range(worksheet.Cell(row, 1), worksheet.Cell(row, 17)).Cells())
                    {
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                    }

                    //(dt["ReceiveDCDate"] != DBNull.Value) ? Convert.ToDateTime(dt["ReceiveDCDate"]) : DateTime.MinValue;
                    foreach (DataRow item in data.Rows)
                    {
                        row++;
                        worksheet.Cell(row, 1).Value = item["IdCode"].ToString();
                        worksheet.Cell(row, 2).Value = item["Id"].ToString();
                        worksheet.Cell(row, 3).Value = item["SiteCode"].ToString();
                        worksheet.Cell(row, 4).Value = item["SiteName"].ToString();
                        worksheet.Cell(row, 5).Value = item["Category"].ToString();
                        worksheet.Cell(row, 6).Value = item["MasterBrand"].ToString();
                        worksheet.Cell(row, 7).Value = item["ItemCode"].ToString();
                        worksheet.Cell(row, 8).Value = item["Description"].ToString();
                        worksheet.Cell(row, 9).Value = item["Quantity"].ToString();//Convert.ToDecimal(item["Quantity"]) ;
                        worksheet.Cell(row, 10).Value = item["Value"].ToString();//Convert.ToDecimal(item["Value"]) ;
                        worksheet.Cell(row, 11).Value = item["Groups"].ToString();
                        worksheet.Cell(row, 12).Value = item["RemarkFromIC"].ToString();
                        worksheet.Cell(row, 13).Value = item["FeedBack"].ToString();
                        worksheet.Cell(row, 14).Value = item["FeedBackIC"].ToString();
                        if ((Convert.ToInt32(item["IdStatus"])) == 1)
                        {
                            worksheet.Cell(row, 15).Value = "IC Review";
                        }
                        else if ((Convert.ToInt32(item["IdStatus"])) == 2)
                        {
                            worksheet.Cell(row, 15).Value = "Feedback MD/OPS/DC";
                        }
                        else if ((Convert.ToInt32(item["IdStatus"])) == 3)
                        {
                            worksheet.Cell(row, 15).Value = "Done";
                        }
                        else if ((Convert.ToInt32(item["IdStatus"])) == 4)
                        {
                            worksheet.Cell(row, 15).Value = "REJECTED by MD/OPS/DC";
                        }
                        else if ((Convert.ToInt32(item["IdStatus"])) == 5)
                        {
                            worksheet.Cell(row, 15).Value = "REJECTED by IC";
                        }
                        ////////////////////////////////////////////////////////////////

                        if ((Convert.ToInt32(item["IdStatus"])) == 3)
                        {
                            worksheet.Cell(row, 16).Value = "";
                        }
                        else
                        {
                            worksheet.Cell(row, 16).Value = item["Reason"].ToString();
                        }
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
            catch(Exception ex)
            {
                ex.Message.ToString();
            }
            return result;
        }

        public async Task<byte[]> TempKosong(string sender, string recipient, string date)
        {
            byte[]? result = null;
            int row = 1;
            string idcode;
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add("MonitoringSheet");

                    worksheet.Cell(row, 1).Value = "ID Pelaporan:";
                    row++;
                    worksheet.Cell(row, 1).Value = "Nama:";
                    worksheet.Cell(row, 2).Value = sender;
                    row++;
                    worksheet.Cell(row, 1).Value = "MD/OPS/DC:";
                    worksheet.Cell(row, 2).Value = recipient;
                    row++;
                    worksheet.Cell(row, 1).Value = "Tanggal:";
                    worksheet.Cell(row, 2).Value = date;
                    row++;
                    row++;
                    worksheet.Cell(row, 1).Value = "Ticket ID";
                    worksheet.Cell(row, 2).Value = "Id Detail";
                    worksheet.Cell(row, 3).Value = "Site Code";
                    worksheet.Cell(row, 4).Value = "Site Name";
                    worksheet.Cell(row, 5).Value = "Category";
                    worksheet.Cell(row, 6).Value = "Master Brand";
                    worksheet.Cell(row, 7).Value = "Item Code";
                    worksheet.Cell(row, 8).Value = "Description";
                    worksheet.Cell(row, 9).Value = "Quantity";
                    worksheet.Cell(row, 10).Value = "Value";
                    worksheet.Cell(row, 11).Value = "Groups";
                    worksheet.Cell(row, 12).Value = "Remarks From IC";
                    worksheet.Cell(row, 13).Value = "Feedback MD/OPS/DC";
                    worksheet.Cell(row, 14).Value = "Feedback IC";
                    worksheet.Cell(row, 15).Value = "Status";
                    worksheet.Cell(row, 16).Value = "Reason";

                    foreach (var cell in worksheet.Range(worksheet.Cell(row, 1), worksheet.Cell(row, 16)).Cells())
                    {
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                    }
                    for (int a = 7; a<=12; a++)
                    {
                        for (int i = 1; i <= 2; i++)
                        {
                            var cell = worksheet.Cell(a, i);
                            // Memberi warna abu-abu pada kolom IdCode dan Id
                            if (i == 1 || i == 2)
                            {
                                cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                            }
                        }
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
            catch(Exception ex)
            {
                ex.Message.ToString();
                throw;
            }
            return result;
        }

        public static string Random(int size)
        {
            const string chars = "abcdefghijklmnopqrstuvwxzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            var a = new string(Enumerable.Repeat(chars, size).Select(s => s[random.Next(s.Length)]).ToArray());
            return a;
        }

        public Tuple<string, long> SaveFile(string path, byte[] content,string filename)
        {
            string datePath = DateTime.Now.ToString("yyyy/MM/dd");
            datePath = datePath.Replace("/", "\\");
            string fullFolderPath = Path.Combine(path, datePath);
            string filePath = Path.Combine(fullFolderPath, filename);

            if (!Directory.Exists(fullFolderPath))
            {
                Directory.CreateDirectory(fullFolderPath);
            }

            int fileCounter = 1;
            string originalFileName = Path.GetFileNameWithoutExtension(filename);
            string fileExtension = Path.GetExtension(filename);

            while (System.IO.File.Exists(filePath))
            {
                filename = $"{originalFileName} ({fileCounter}){fileExtension}";
                filePath = Path.Combine(fullFolderPath, filename);
                fileCounter++;
            }
            using (FileStream fs = System.IO.File.Create(filePath))
            {
                fs.Write(content, 0, content.Length);
            }
            return new Tuple<string, long>(filename, content.Length);
        }

        public static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        public async Task<IXLRange> setFbRange(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            QueryModel<Id> reqq = new QueryModel<Id>();
            List<string?>listfeed = new List<string?>();
            listfeed.Clear();
            reqq.Data = new Id();
            reqq.Data.Ids = 1;
            try
            {
                var getData = await _http.PostAsJsonAsync<QueryModel<Id>>($"api/MonitoringDA/GetMasterFeedback", reqq);
                var resData = await getData.Content.ReadFromJsonAsync<ResultModel<List<MasterFeedback>>>();
                var g = resData.Data.Select(x => x.Description);
                foreach (var item in g)
                {
                    listfeed.Add(item);
                }
                if (resData.isSuccess)
                {
                    var Master = workbook.Worksheets.Add("MasterFeedback");
                    result = Master.Cell("A1").InsertData(listfeed);
                    Master.Hide();
                }
            }
            catch(Exception ex)
            {
                ex.Message.ToString();
            }
            return result;
        }
    }
}
