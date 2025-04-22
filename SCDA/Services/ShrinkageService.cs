using Microsoft.Data.SqlClient;
using System.Data;
using SCDA.Models.DbModel;
using SCDA.Models.Stream;
using SCDA.Models.Shrinkage;
using System.Reflection;


namespace SCDA.Services
{
    public class ShrinkageService
    {
        private static object _lockObject = new object();

        public DataTable ListToDataTable<T>(List<T> list, string auditUser, string auditAction, DateTime auditDate, string _tableName)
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

        #region Get

        internal DataTable ShrinkageGetDCLog(string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ShrinkageGetDCLog]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable ShrinkageGetTarget(string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ShrinkageGetTarget]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable ShrinkageGetDCLog_BySiteCodeMY(ShrinkageDCLog ShrinkageDCLog, string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ShrinkageGetDCLog_BySiteCodeMY]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Month", ShrinkageDCLog.Month);
                    command.Parameters.AddWithValue("@Year", ShrinkageDCLog.Year);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable ShrinkageGetDCLog_UI(ShrinkageDCLog ShrinkageDCLog, string _conString, int RowsOfPage)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ShrinkageGetDCLog_UI]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@PageNumber", ShrinkageDCLog.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", ShrinkageDCLog.Condition);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable ShrinkageGetDCLog_UITotalRow(ShrinkageDCLog ShrinkageDCLog, string _conString, int RowsOfPage)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ShrinkageGetDCLog_UITotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", ShrinkageDCLog.Condition);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable ShrinkageGetTarget_BySiteCodeMY(ShrinkageTarget ShrinkageTarget, string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ShrinkageGetTarget_BySiteCodeMY]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Month", ShrinkageTarget.Month);
                    command.Parameters.AddWithValue("@Year", ShrinkageTarget.Year);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable ShrinkageGetTarget_UI(ShrinkageTarget ShrinkageTarget, string _conString, int RowsOfPage)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ShrinkageGetTarget_UI]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@PageNumber", ShrinkageTarget.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", ShrinkageTarget.Condition);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable ShrinkageGetTarget_UITotalRow(ShrinkageTarget ShrinkageTarget, string _conString, int RowsOfPage)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ShrinkageGetTarget_UITotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", ShrinkageTarget.Condition);

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable ShrinkageGetMasterDalkot(ShrinkageMasterDalkot ShrinkageMasterDalkot, string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ShrinkageGetMasterDalkot]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable ShrinkageGetMasterDCLog(ShrinkageMasterDCLog ShrinkageMasterDCLog, string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ShrinkageGetMasterDCLog]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable ShrinkageGetMasterKorwil(ShrinkageMasterKorwil ShrinkageMasterKorwil, string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ShrinkageGetMasterKorwil]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable ShrinkageGetMasterMonth(ShrinkageMasterMonth ShrinkageMasterMonth, string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ShrinkageGetMasterMonth]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable ShrinkageGetMasterRM(ShrinkageMasterRM ShrinkageMasterRM, string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ShrinkageGetMasterRM]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable ShrinkageGetMasterSite(ShrinkageMasterSite ShrinkageMasterSite, string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ShrinkageGetMasterSite]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        internal DataTable ShrinkageGetMasterYear(ShrinkageMasterYear ShrinkageMasterYear, string _conString)
        {
            DataTable Data = new DataTable(); ;
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[ShrinkageGetMasterYear]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(Data);
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                finally
                {
                    con.Close();
                }
            }
            return Data;
        }

        #endregion

        #region Insert

        internal bool ShrinkageInsertDCLog(DataTable ListData, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[dbo].[ShrinkageInsertDCLog]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@ShrinkageDCLogType", ListData);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }
        }

        internal bool ShrinkageInsertTarget(DataTable ListData, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[dbo].[ShrinkageInsertTarget]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@ShrinkageTargetType", ListData);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }
        }

        internal bool ShrinkageInsertMasterSite(DataTable ListData, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[dbo].[ShrinkageInsertMasterSite]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@ShrinkageMasterSiteType", ListData);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }
        }

        internal bool ShrinkageInsertMasterDalkot(ShrinkageMasterDalkot data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[dbo].[ShrinkageInsertMasterDalkot]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@DalkotCode", data.DalkotCode);
                        command.Parameters.AddWithValue("@DalkotName", data.DalkotName);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }
        }

        internal bool ShrinkageInsertMasterDCLog(ShrinkageMasterDCLog data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[dbo].[ShrinkageInsertMasterDCLog]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@DCLogName", data.DCLogName);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }
        }

        internal bool ShrinkageInsertMasterKorwil(ShrinkageMasterKorwil data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[dbo].[ShrinkageInsertMasterKorwil]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@KorwilName", data.KorwilName);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }
        }

        internal bool ShrinkageInsertMasterRM(ShrinkageMasterRM data, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[dbo].[ShrinkageInsertMasterRM]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@RMName", data.RMName);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }
        }

        #endregion

        #region Update

        internal bool ShrinkageUpdateTarget(ShrinkageTarget ShrinkageTarget, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[dbo].[ShrinkageUpdateTarget]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@SiteCode", ShrinkageTarget.SiteCode);
                        command.Parameters.AddWithValue("@Month", ShrinkageTarget.Month);
                        command.Parameters.AddWithValue("@Year", ShrinkageTarget.Year);
                        command.Parameters.AddWithValue("@TargetKnownLossValue", ShrinkageTarget.TargetKnownLossValue);
                        command.Parameters.AddWithValue("@TargetUnknownLossValue", ShrinkageTarget.TargetUnknownLossValue);
                        command.Parameters.AddWithValue("@DalkotCode", ShrinkageTarget.DalkotCode);
                        command.Parameters.AddWithValue("@DalkotName", ShrinkageTarget.DalkotName);
                        command.Parameters.AddWithValue("@RMName", ShrinkageTarget.RMName);
                        command.Parameters.AddWithValue("@KorwilName", ShrinkageTarget.KorwilName);
                        command.Parameters.AddWithValue("@DCLogName", ShrinkageTarget.DCLogName);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }
        }

        #endregion

        #region Delete

        internal bool ShrinkageDeleteTarget(ShrinkageTarget ShrinkageTarget, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[dbo].[ShrinkageDeleteTarget]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@SiteCode", ShrinkageTarget.SiteCode);
                        command.Parameters.AddWithValue("@Month", ShrinkageTarget.Month);
                        command.Parameters.AddWithValue("@Year", ShrinkageTarget.Year);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }
        }

        internal bool ShrinkageDeleteDCLog_Site(ShrinkageDCLog ShrinkageDCLog, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[dbo].[ShrinkageDeleteDCLog_Site]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@DCCode", ShrinkageDCLog.DCCode);
                        command.Parameters.AddWithValue("@SiteCode", ShrinkageDCLog.SiteCode);
                        command.Parameters.AddWithValue("@Month", ShrinkageDCLog.Month);
                        command.Parameters.AddWithValue("@Year", ShrinkageDCLog.Year);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }
        }

        internal bool ShrinkageDeleteDCLog_ALL(ShrinkageDCLog ShrinkageDCLog, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[dbo].[ShrinkageDeleteDCLog_ALL]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@DCCode", ShrinkageDCLog.DCCode);
                        command.Parameters.AddWithValue("@Month", ShrinkageDCLog.Month);
                        command.Parameters.AddWithValue("@Year", ShrinkageDCLog.Year);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                            conBool = true;
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return conBool;
            }
        }

        #endregion


    }
}
