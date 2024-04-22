using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SCDA.Models.DbModel;
using SCDA.Models.Monitoring;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SCDA.Services
{
    public class MonitoringDAService
    {
        private static object _lockObject = new object();
        internal string Base64Decode(string base64EncodedData)
        {
            lock (_lockObject)
            {
                var base64EncodedBytes = Convert.FromBase64String(base64EncodedData);
                return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
            }
        }

        public static DataTable ListToDataTable<T>(List<T> list, string auditUser, string auditAction, DateTime auditDate, string _tableName)
        {
            DataTable dt = new DataTable(_tableName);

            foreach (PropertyInfo info in typeof(T).GetProperties())
            {
                dt.Columns.Add(new DataColumn(info.Name, Nullable.GetUnderlyingType(info.PropertyType) ?? info.PropertyType));
            }

            foreach (T t in list)
            {
                DataRow row = dt.NewRow();

                foreach (PropertyInfo info in typeof(T).GetProperties())
                {
                    row[info.Name] = info.GetValue(t, null) ?? DBNull.Value;
                }
                dt.Rows.Add(row);
            }
            return dt;
        }

        internal DataTable UploadIC(QueryModel<UploadICReq> Data, DataTable Detailx, DataTable Filex, string _conString)
        {
            lock ( _lockObject)
            {
                //bool conBool = false;
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[UploadIC]";
                        command.CommandTimeout = 1000;

                        command.Parameters.AddWithValue("@Email", Data.Data.Headers.Email);
                        command.Parameters.AddWithValue("@EmailTo", Data.Data.Headers.EmailTo);
                        command.Parameters.AddWithValue("@StatusRead", 1);
                        command.Parameters.AddWithValue("@Detail", Detailx);
                        command.Parameters.AddWithValue("@File", Filex);

                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = command;
                        da.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close();
                }
                return dt;
            }
            
        }
        internal DataTable TrigerRead(QueryModel<Header> req, string _conString)
        {
            lock (_lockObject)
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[InsertReader]";
                        command.CommandTimeout = 1000;

                        command.Parameters.AddWithValue("@Username", req.Data.Email);
                        command.Parameters.AddWithValue("@Idheader", req.Data.Id);

                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = command;
                        da.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close();
                }
                return dt;
            }
        }

        internal bool UpdateMD(QueryModel<UpdateMDReq> Data, DataTable Detailx, DataTable Filex, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[UpdateMD]";
                        command.CommandTimeout = 1000;

                        command.Parameters.AddWithValue("@Username", Data.Data.Headers.Email);
                        command.Parameters.AddWithValue("@Detail", Detailx);
                        command.Parameters.AddWithValue("@File", Filex);

                        //SqlDataAdapter da = new SqlDataAdapter();
                        //da.SelectCommand = command;
                        //da.Fill(dt);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close() ;
                }
                return conBool;
                    
            }
        }
        internal bool UpdateIC(QueryModel<UpdateMDReq> Data, DataTable Detailx, DataTable Filex, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[UpdateIC]";
                        command.CommandTimeout = 1000;

                        command.Parameters.AddWithValue("@Username", Data.Data.Headers.Email);
                        command.Parameters.AddWithValue("@Detail", Detailx);
                        command.Parameters.AddWithValue("@File", Filex);

                        //SqlDataAdapter da = new SqlDataAdapter();
                        //da.SelectCommand = command;
                        //da.Fill(dt);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close();
                }
                return conBool;

            }
        }
        internal bool RejectbyId(QueryModel<Detail>Data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[RejectbyId]";
                        command.CommandTimeout = 1000;

                        command.Parameters.AddWithValue("@iddetail", Data.Data.Id);
                        command.Parameters.AddWithValue("@Reason", Data.Data.Reason);
                        command.Parameters.AddWithValue("@IdStatus", Data.Data.IdStatus);
                        command.Parameters.AddWithValue("@AuditUsername", Data.Data.Description);


                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close();
                }
                return conBool;

            }
        }
        internal DataTable GetHeader(QueryModel<string> a, string _conString)
        {
            lock (_lockObject)
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[GetHeaderMonitoring]";
                        command.CommandTimeout = 1000;


                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = command;
                        da.Fill(dt);

                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close();
                }
                return dt;
            }
        }
        internal DataTable GetHeaderV1(QueryModel<string> a, string _conString)
        {
            lock (_lockObject)
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[GetHeaderMonitoringV1]";
                        command.CommandTimeout = 1000;


                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = command;
                        da.Fill(dt);

                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close();
                }
                return dt;
            }
        }
        /// <summary>
        /// /////////////////
        /// </summary>
        /// <param name="a"></param>
        /// <param name="_conString"></param>
        /// <returns></returns>
        internal DataTable GetDetail(QueryModel<Id> a, string _conString)
        {
            lock (_lockObject)
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[GetDetailMonitoring]";
                        command.CommandTimeout = 1000;

                        command.Parameters.AddWithValue("@IdHeader", a.Data.Ids);

                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = command;
                        da.Fill(dt);

                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close();
                }
                return dt;
            }
        }
        internal DataTable GetProcess(QueryModel<Id> a, string _conString)
        {
            lock (_lockObject)
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[GetProcessMonitoring]";
                        command.CommandTimeout = 1000;

                        command.Parameters.AddWithValue("@IdDetail", a.Data.Ids);

                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = command;
                        da.Fill(dt);

                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close();
                }
                return dt;
            }
        }
        internal DataTable GetMasterStatus(string _conString)
        {
            lock (_lockObject)
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[GetMasterStatus]";
                        command.CommandTimeout = 1000;

                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = command;
                        da.Fill(dt);

                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close();
                }
                return dt;
            }
        }
        internal DataTable GetMasterGroup(string _conString)
        {
            lock (_lockObject)
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[GetMasterGroups]";
                        command.CommandTimeout = 1000;

                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = command;
                        da.Fill(dt);

                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close();
                }
                return dt;
            }
        }
        internal DataTable GetMasterEmail(string _conString)
        {
            lock (_lockObject)
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[GetMasterEmail]";
                        command.CommandTimeout = 1000;

                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = command;
                        da.Fill(dt);

                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close();
                }
                return dt;
            }
        }
        internal DataTable DownloadUpdateTemplate(QueryModel<Id> a, string _conString)
        {
            lock (_lockObject)
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[GetDetailMonitoringDownload]";
                        command.CommandTimeout = 1000;

                        command.Parameters.AddWithValue("@IdHeader", a.Data.Ids);
                        command.Parameters.AddWithValue("@IdStat", a.Data.IdStatz);

                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = command;
                        da.Fill(dt);

                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close();
                }
                return dt;
            }
        }
        internal DataTable DownloadUpdateTemplateMD(QueryModel<Id> a, string _conString)
        {
            lock (_lockObject)
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[GetDetailMonitoringDownloadMD]";
                        command.CommandTimeout = 1000;

                        command.Parameters.AddWithValue("@IdHeader", a.Data.Ids);

                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = command;
                        da.Fill(dt);

                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close();
                }
                return dt;
            }
        }
        internal bool UpdateICbyId(QueryModel<Detail> Data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[UpdateIcbyId]";
                        command.CommandTimeout = 1000;

                        command.Parameters.AddWithValue("@iddetail", Data.Data.Id);
                        command.Parameters.AddWithValue("@FeedbackIc", Data.Data.FeedbackIC);
                        command.Parameters.AddWithValue("@AuditUsername", Data.Data.Description);

                        //SqlDataAdapter da = new SqlDataAdapter();
                        //da.SelectCommand = command;
                        //da.Fill(dt);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close();
                }
                return conBool;

            }
        }
        internal bool UpdateMDbyId(QueryModel<Detail> Data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[UpdateMdbyId]";
                        command.CommandTimeout = 1000;

                        command.Parameters.AddWithValue("@iddetail", Data.Data.Id);
                        command.Parameters.AddWithValue("@Feedback", Data.Data.Feedback);
                        command.Parameters.AddWithValue("@AuditUsername", Data.Data.Description);

                        //SqlDataAdapter da = new SqlDataAdapter();
                        //da.SelectCommand = command;
                        //da.Fill(dt);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close();
                }
                return conBool;

            }
        }
        internal DataTable GetReader( string _conString)
        {
            lock ( _lockObject)
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[GetReader]";
                        command.CommandTimeout = 1000;

                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = command;
                        da.Fill(dt);

                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close();
                }

                return dt;
            }
        }
        internal DataTable GetReaderByIdHead(QueryModel<Id> Data, string _conString)
        {
            lock (_lockObject)
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[GetReaderbyIdHeader]";
                        command.CommandTimeout = 1000;

                        command.Parameters.AddWithValue("@Idheader", Data.Data.Ids);

                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = command;
                        da.Fill(dt);

                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close();
                }

                return dt;
            }
        }
        internal DataTable GetDownloadSummary(QueryModel<ReqDS> Data, string _conString)
        {
            lock ( _lockObject)
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[GetDetailMonitoringDownloadALL]";
                        command.CommandTimeout = 1000;

                        command.Parameters.AddWithValue("@start", Data.Data.StartDate);
                        command.Parameters.AddWithValue("@end", Data.Data.EndDate);

                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = command;
                        da.Fill(dt);
                    }
                    catch(Exception ex)
                    {
                        throw ex;
                    }
                    con.Close() ;
                }
                return dt;
            }
        }
        internal DataTable GetMasterFeedback(QueryModel<Id> Data, string _conString)
        {
            lock (_lockObject)
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[GetMasterFeedback]";
                        command.CommandTimeout = 1000;

                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = command;
                        da.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close();
                }
                return dt;
            }
        }
        internal DataTable DownloadReportSummarybyDate(QueryModel<ReqDS> Data, string _conString)
        {
            lock ( _lockObject)
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[Mtr].[DownloadReportSummarybyDate]";
                        command.CommandTimeout = 1000;

                        command.Parameters.AddWithValue("@start", Data.Data.StartDate);
                        command.Parameters.AddWithValue("@end", Data.Data.EndDate);

                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = command;
                        da.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    con.Close();
                }
                return dt;
            }
        }
    }
}
