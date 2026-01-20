using Microsoft.Data.SqlClient;
using System.Data;
using SCDA.Models.DbModel;
using SCDA.Models.Stream;
using SCDA.Models.AutoWave;
using System.Reflection;


namespace SCDA.Services
{
    public class AutoWaveService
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

        internal DataTable GetAutoWaveHeaderPage(AutoWaveData AutoWaveData, string _conString, int RowsOfPage)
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
                    command.CommandText = "[AutoWave].[GetAutoWaveHeaderPage]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@LocationCode", AutoWaveData.AutoWaveHeader.LocationCode);
                    command.Parameters.AddWithValue("@PageNumber", AutoWaveData.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", AutoWaveData.Condition);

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

        internal DataTable GetAutoWaveHeaderPageTotal(AutoWaveData AutoWaveData, string _conString, int RowsOfPage)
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
                    command.CommandText = "[AutoWave].[GetAutoWaveHeaderPageTotal]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@LocationCode", AutoWaveData.AutoWaveHeader.LocationCode);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", AutoWaveData.Condition);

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

        internal DataTable GetAutoWaveHeaderById(AutoWaveHeader AutoWaveHeader, string _conString)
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
                    command.CommandText = "[AutoWave].[GetAutoWaveHeaderById]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@LocationCode", AutoWaveHeader.LocationCode);
                    command.Parameters.AddWithValue("@AutoWaveHeaderId", AutoWaveHeader.AutoWaveHeaderId);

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

        internal DataTable GetAutoWaveDetailByHeaderId(AutoWaveHeader AutoWaveHeader, string _conString)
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
                    command.CommandText = "[AutoWave].[GetAutoWaveDetailByHeaderId]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@LocationCode", AutoWaveHeader.LocationCode);
                    command.Parameters.AddWithValue("@AutoWaveHeaderId", AutoWaveHeader.AutoWaveHeaderId);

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

        internal DataTable GetAutoWaveHeaderFilterByHeaderId(AutoWaveHeader AutoWaveHeader, string _conString)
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
                    command.CommandText = "[AutoWave].[GetAutoWaveHeaderFilterByHeaderId]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@LocationCode", AutoWaveHeader.LocationCode);
                    command.Parameters.AddWithValue("@AutoWaveHeaderId", AutoWaveHeader.AutoWaveHeaderId);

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

        internal DataTable GetAutoWaveDetailSplitByDetailId(AutoWaveHeader AutoWaveHeader, string _conString)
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
                    command.CommandText = "[AutoWave].[GetAutoWaveDetailSplitByDetailId]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@LocationCode", AutoWaveHeader.LocationCode);
                    command.Parameters.AddWithValue("@AutoWaveHeaderId", AutoWaveHeader.AutoWaveHeaderId);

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

        internal DataTable GetAutoWaveDetailSplitTrackingById(AutoWaveHeader AutoWaveHeader, string _conString)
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
                    command.CommandText = "[AutoWave].[GetAutoWaveDetailSplitTrackingById]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@LocationCode", AutoWaveHeader.LocationCode);
                    command.Parameters.AddWithValue("@AutoWaveHeaderId", AutoWaveHeader.AutoWaveHeaderId);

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

        internal DataTable GetAutoWaveHeaderTrackingById(AutoWaveHeader AutoWaveHeader, string _conString)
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
                    command.CommandText = "[AutoWave].[GetAutoWaveHeaderTrackingById]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@LocationCode", AutoWaveHeader.LocationCode);
                    command.Parameters.AddWithValue("@AutoWaveHeaderId", AutoWaveHeader.AutoWaveHeaderId);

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

        internal DataTable GetAutoWaveStatus( string _conString)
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
                    command.CommandText = "[AutoWave].[GetAutoWaveStatus]";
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

        internal DataTable GetAutoWaveDownload(AutoWaveHeader AutoWaveHeader, string _conString)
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
                    command.CommandText = "[AutoWave].[GetAutoWaveDownload]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@LocationCode", AutoWaveHeader.LocationCode);
                    command.Parameters.AddWithValue("@Year", AutoWaveHeader.AuditDateTime.Year);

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

        internal bool InsertAutoWaveData(AutoWaveHeader AutoWaveHeader, DataTable ListDataFilter, DataTable ListDataDetails, DataTable ListDataSplits, string _conString)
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
                        command.CommandText = "[AutoWave].[InsertAutoWaveData]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@AutoWaveHeaderId", AutoWaveHeader.AutoWaveHeaderId);
                        command.Parameters.AddWithValue("@LocationCode", AutoWaveHeader.LocationCode);
                        command.Parameters.AddWithValue("@LocationName", AutoWaveHeader.LocationName);
                        command.Parameters.AddWithValue("@AuditUserName", AutoWaveHeader.AuditUserName);
                        command.Parameters.AddWithValue("@Type", AutoWaveHeader.Type);
                        command.Parameters.AddWithValue("@WaveType", AutoWaveHeader.WaveType);
                        command.Parameters.AddWithValue("@Filters", ListDataFilter);
                        command.Parameters.AddWithValue("@Details", ListDataDetails);
                        command.Parameters.AddWithValue("@Splits", ListDataSplits);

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

        internal bool UpdateAutoWaveHeaderById(AutoWaveHeader AutoWaveHeader, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();

                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        using (SqlCommand command = new SqlCommand("[AutoWave].[UpdateAutoWaveHeaderById]", con, transaction))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandTimeout = 1000;
                            command.Parameters.Clear();

                            command.Parameters.AddWithValue("@AutoWaveHeaderId", AutoWaveHeader.AutoWaveHeaderId);
                            command.Parameters.AddWithValue("@InternalLaunchNum", AutoWaveHeader.InternalLaunchNum);
                            command.Parameters.AddWithValue("@LocationCode", AutoWaveHeader.LocationCode);
                            command.Parameters.AddWithValue("@IdStatus", AutoWaveHeader.IdStatus);
                            command.Parameters.AddWithValue("@AuditUserName", AutoWaveHeader.AuditUserName);

                            int ret = command.ExecuteNonQuery();

                            if (ret >= 0)
                                conBool = true;
                        }

                        if (AutoWaveHeader.IdStatus == 6)
                        {
                            using (SqlCommand command = new SqlCommand("[AutoWave].[UpdateAutoWaveDetailSplitById]", con, transaction))
                            {
                                command.CommandType = CommandType.StoredProcedure;
                                command.CommandTimeout = 1000;
                                command.Parameters.Clear();

                                command.Parameters.AddWithValue("@AutoWaveHeaderId", AutoWaveHeader.AutoWaveHeaderId);
                                command.Parameters.AddWithValue("@InternalShipNumNew", "0");
                                command.Parameters.AddWithValue("@LocationCode", AutoWaveHeader.LocationCode);
                                command.Parameters.AddWithValue("@IdStatus", AutoWaveHeader.IdStatus);
                                command.Parameters.AddWithValue("@AuditUserName", AutoWaveHeader.AuditUserName);

                                int ret = command.ExecuteNonQuery();

                                if (ret >= 0)
                                    conBool = true;
                            }
                        }

            


                        transaction.Commit();
                    }
                    catch (SqlException ex)
                    {
                        transaction.Rollback();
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

        internal void UpdateAutoWaveData(AutoWaveHeader AutoWaveHeader, DataTable ListDataHeaderTracking, DataTable ListDataDetailSplit, DataTable ListDataDetailSplitTracking, string _conString)
        {
            lock (_lockObject)
            {
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();

                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        using (SqlCommand command = new SqlCommand("[AutoWave].[UpdateAutoWaveHeaderById]", con, transaction))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandTimeout = 1000;
                            command.Parameters.Clear();

                            command.Parameters.AddWithValue("@AutoWaveHeaderId", AutoWaveHeader.AutoWaveHeaderId);
                            command.Parameters.AddWithValue("@InternalLaunchNum", AutoWaveHeader.InternalLaunchNum);
                            command.Parameters.AddWithValue("@LocationCode", AutoWaveHeader.LocationCode);
                            command.Parameters.AddWithValue("@IdStatus", AutoWaveHeader.IdStatus);
                            command.Parameters.AddWithValue("@AuditUserName", AutoWaveHeader.AuditUserName);

                            int ret = command.ExecuteNonQuery();


                        }


                        using (SqlCommand command = new SqlCommand("[AutoWave].[UpdateAutoWaveDetailSplitBulk]", con, transaction))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandTimeout = 1000;
                            command.Parameters.Clear();

                            command.Parameters.AddWithValue("@LocationCode", AutoWaveHeader.LocationCode);
                            command.Parameters.AddWithValue("@Data", ListDataDetailSplit);

                            int ret = command.ExecuteNonQuery();

      
                        }

                        using (SqlCommand command = new SqlCommand("[AutoWave].[InsertAutoWaveHeaderTracking]", con, transaction))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandTimeout = 1000;
                            command.Parameters.Clear();

                            command.Parameters.AddWithValue("@Warehouse", AutoWaveHeader.LocationCode);
                            command.Parameters.AddWithValue("@TrackingData", ListDataHeaderTracking);

                            int ret = command.ExecuteNonQuery();

      
                        }

                        using (SqlCommand command = new SqlCommand("[AutoWave].[InsertAutoWaveDetailSplitTracking]", con, transaction))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandTimeout = 1000;
                            command.Parameters.Clear();

                            command.Parameters.AddWithValue("@Warehouse", AutoWaveHeader.LocationCode);
                            command.Parameters.AddWithValue("@TrackingData", ListDataDetailSplitTracking);

                            int ret = command.ExecuteNonQuery();

       
                        }



                        transaction.Commit();
                    }
                    catch (SqlException ex)
                    {
                        transaction.Rollback();
                        throw ex;
                    }
                    finally
                    {
                        con.Close();
                    }

                }
            }
        }

        internal bool UpdateAutoWaveDetailStatus(AutoWaveData AutoWaveData, DataTable ListDataDetail, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();

                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        using (SqlCommand command = new SqlCommand("[AutoWave].[UpdateAutoWaveDetailStatus]", con, transaction))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandTimeout = 1000;
                            command.Parameters.Clear();

                            command.Parameters.AddWithValue("@Warehouse", AutoWaveData.AutoWaveHeader.LocationCode);
                            command.Parameters.AddWithValue("@AutoWaveDetailType", ListDataDetail);


                            int ret = command.ExecuteNonQuery();

                            if (ret >= 0)
                                conBool = true;
                        }

                        transaction.Commit();
                    }
                    catch (SqlException ex)
                    {
                        transaction.Rollback();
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

        internal bool UpdateAutoWaveDetailSplitQty(AutoWaveDetailSplit AutoWaveDetailSplit, string Warehouse, string _conString)
        {
            lock (_lockObject)
            {
                bool conBool = false;
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();

                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        using (SqlCommand command = new SqlCommand("[AutoWave].[UpdateAutoWaveDetailSplitQty]", con, transaction))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandTimeout = 1000;
                            command.Parameters.Clear();

                            command.Parameters.AddWithValue("@Warehouse", Warehouse);
                            command.Parameters.AddWithValue("@QtyBase", AutoWaveDetailSplit.QtyBase);
                            command.Parameters.AddWithValue("@AutoWaveDetailId", AutoWaveDetailSplit.AutoWaveDetailId);
                            command.Parameters.AddWithValue("@AuditUserName", AutoWaveDetailSplit.AuditUserName);

                            int ret = command.ExecuteNonQuery();

                            if (ret >= 0)
                                conBool = true;
                        }


                        transaction.Commit();
                    }
                    catch (SqlException ex)
                    {
                        transaction.Rollback();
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
