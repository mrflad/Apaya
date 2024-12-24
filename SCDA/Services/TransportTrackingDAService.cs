using Microsoft.Data.SqlClient;
using SCDA.Models;
using SCDA.Models.DbModel;
using SCDA.Models.TransportTracking;
using System.Data;
using System.Reflection;

namespace SCDA.Services
{
    public class TransportTrackingDAService
    {
        private static object _lockObject = new object();

        internal DataTable GetNopolDriver(string _conString, string nopolisi, string typemobil, string brand, string fromsite)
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
                    command.CommandText = "[TransportTracking].[GetNopolDriver]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Plat_Nomor", nopolisi);
                    command.Parameters.AddWithValue("@Type", typemobil);
                    command.Parameters.AddWithValue("@Brand", brand);
                    command.Parameters.AddWithValue("@FromSite", fromsite);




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

        //internal DataTable SentAvailable(string _conString, Int32 locationid, string usermail, string Id_Driver, string ToSideId, string Nomor_LD, string Muatan)
        //{
        //    using (SqlConnection con = new SqlConnection(_conString))
        //    {
        //        con.Open();
        //        SqlCommand command = new SqlCommand("[TransportTracking].[InsertLPDC]", con)
        //        {
        //            CommandType = CommandType.StoredProcedure
        //        };

        //        // Menambahkan parameter yang diperlukan untuk stored procedure
        //        command.Parameters.AddWithValue("@FromSideId", locationid);
        //        command.Parameters.AddWithValue("@Id_Driver", Id_Driver);
        //        command.Parameters.AddWithValue("@ToSideId", ToSideId);
        //        command.Parameters.AddWithValue("@Nomor_LD", Nomor_LD);
        //        command.Parameters.AddWithValue("@Muatan", Muatan);
        //        command.Parameters.AddWithValue("@AuditUsername", usermail);

        //        SqlDataAdapter adapter = new SqlDataAdapter(command);
        //        DataTable dataTable = new DataTable();

        //        try
        //        {
        //            adapter.Fill(dataTable);
        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex; // Atau penanganan eksepsi yang lebih spesifik
        //        }
        //        finally
        //        {
        //            con.Close();
        //        }

        //        return dataTable;
        //    }
        //}


        internal ResultModel<ReturnMessageInsertDC> SentAvailable(QueryModel<TransportTrackingDetailData> data, DataTable ListData, string _conString)
        {
            lock (_lockObject)
            {
                var result = new ResultModel<ReturnMessageInsertDC>();
                var dataResult = new ReturnMessageInsertDC();

                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[TransportTracking].[InsertLPDC]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();

                        command.Parameters.AddWithValue("@FromSideId", data.locationid);
                        command.Parameters.AddWithValue("@TransporterName", data.Data.SentAvailableLPDC.TransporterName);
                        command.Parameters.AddWithValue("@Plat_Nomor", data.Data.SentAvailableLPDC.Plat_Nomor);
                        command.Parameters.AddWithValue("@Type", data.Data.SentAvailableLPDC.Type);
                        command.Parameters.AddWithValue("@Jenis_Kendaraan", data.Data.SentAvailableLPDC.Jenis_Kendaraan);
                        command.Parameters.AddWithValue("@Brand", data.Data.SentAvailableLPDC.Brand);
                      
                        command.Parameters.AddWithValue("@ToSideId", data.Data.SentAvailableLPDC.ToSideId);
                       
                        command.Parameters.AddWithValue("@Muatan", data.Data.SentAvailableLPDC.Muatan);
                    
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                        command.Parameters.AddWithValue("@DataTransportTracking", ListData);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                        {
                            result.isSuccess = true;
                            dataResult.message = "Operation succeeded";
                            result.Data = dataResult;
                            result.ErrorCode = "00";
                        }
                        else
                        {
                            result.isSuccess = false;
                            dataResult.message = "Operation failed";
                            result.Data = dataResult;
                            result.ErrorCode = "02";
                        }
                    }
                    catch (SqlException ex)
                    {
                        result.isSuccess = false;
                        dataResult.message = ex.Message;
                        result.Data = dataResult;
                        result.ErrorCode = "99";
                        result.ErrorMessage = ex.Message;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return result;
            }
        }



        internal ResultModel<ReturnMessageInsertDC> SentOutboundData(QueryModel<TransportTrackingDetailDataOutbound> data, DataTable ListData, DataTable ListDataLoadingManifest,  string _conString)
        {
            lock (_lockObject)
            {
                var result = new ResultModel<ReturnMessageInsertDC>();
                var dataResult = new ReturnMessageInsertDC();

                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[TransportTracking].[UpdateHeaderLPDCOutbound]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdHeaderLPDC", data.Data.SentScanLPDC.IdHeaderLPDC);
                        command.Parameters.AddWithValue("@FromSideId", data.locationid);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                       
                        command.Parameters.AddWithValue("@DataTransportTracking", ListData);
                        command.Parameters.AddWithValue("@DataTransportTrackingLoadingManifest", ListDataLoadingManifest);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                        {
                            result.isSuccess = true;
                            dataResult.message = "Operation succeeded";
                            result.Data = dataResult;
                            result.ErrorCode = "00";
                        }
                        else
                        {
                            result.isSuccess = false;
                            dataResult.message = "Operation failed";
                            result.Data = dataResult;
                            result.ErrorCode = "02";
                        }
                    }
                    catch (SqlException ex)
                    {
                        result.isSuccess = false;
                        dataResult.message = ex.Message;
                        result.Data = dataResult;
                        result.ErrorCode = "99";
                        result.ErrorMessage = ex.Message;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return result;
            }
        }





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

        
        internal DataTable SuggestExpedition(string _conString, string typekendaraan, Int32 location, string _Fitur, string _Lama)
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
                    command.CommandText = "[TransportTracking].[GetSuggestedMobilByType]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Type", typekendaraan);
                    command.Parameters.AddWithValue("@FromSideId", location);
                    command.Parameters.AddWithValue("@Suspend", _Fitur);
                    command.Parameters.AddWithValue("@Lama", _Lama);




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


        internal ResultModel<ReturnMessageInsertDC> SentSuggestExpeditionData(QueryModel<TransportTrackingInitialMoel> data, DataTable ListData, string _conString)
        {
            lock (_lockObject)
            {
                var result = new ResultModel<ReturnMessageInsertDC>();
                var dataResult = new ReturnMessageInsertDC();

                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[TransportTracking].[UpdateHeaderLPDC]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdHeaderLPDC", data.Data.SentScanLPDC.IdHeaderLPDC);
                        command.Parameters.AddWithValue("@FromSideId", data.locationid);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.Parameters.AddWithValue("@ToSideID", data.Data.SentScanLPDC.ToSideID);
                        





                        command.Parameters.AddWithValue("@DataTransportTrackingInitial", ListData);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                        {
                            result.isSuccess = true;
                            dataResult.message = "Operation succeeded";
                            result.Data = dataResult;
                            result.ErrorCode = "00";
                        }
                        else
                        {
                            result.isSuccess = false;
                            dataResult.message = "Operation failed";
                            result.Data = dataResult;
                            result.ErrorCode = "02";
                        }
                    }
                    catch (SqlException ex)
                    {
                        result.isSuccess = false;
                        dataResult.message = ex.Message;
                        result.Data = dataResult;
                        result.ErrorCode = "99";
                        result.ErrorMessage = ex.Message;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return result;
            }
        }






       

        internal DataTable CekNopolOutbound(string _conString, string nopolisi, Int32 departuresite)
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
                    command.CommandText = "[TransportTracking].[GetNopolDriverOutbound]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Plat_Nomor", nopolisi);
                    command.Parameters.AddWithValue("@DepartureSite", departuresite);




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


        internal DataTable GetInitialTransportTrackingService(string _conString, Int32 fromSite)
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
                    command.CommandText = "[TransportTracking].[GetInitialTransportTracking]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSite", fromSite);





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

        internal DataTable SearchExpedition(string _conString, Int32 fromSite)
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
                    command.CommandText = "[TransportTracking].[GetTypeMobilAdmin]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSideId", fromSite);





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
        internal ResultModel<ReturnMessageInsertDC> SentOutboundDataSelesaiMuat(QueryModel<TransportTrackingDetailDataOutboundSelesaiMuat> data, DataTable ListData, string _conString)
        {
            lock (_lockObject)
            {
                var result = new ResultModel<ReturnMessageInsertDC>();
                var dataResult = new ReturnMessageInsertDC();

                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[TransportTracking].[UpdateHeaderLPDCOutboundSelesaiMuat]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdHeaderLPDC", data.Data.SentScanLPDC.IdHeaderLPDC);
                        command.Parameters.AddWithValue("@FromSideId", data.locationid);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                      
                        command.Parameters.AddWithValue("@DataTransportTracking", ListData);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                        {
                            result.isSuccess = true;
                            dataResult.message = "Operation succeeded";
                            result.Data = dataResult;
                            result.ErrorCode = "00";
                        }
                        else
                        {
                            result.isSuccess = false;
                            dataResult.message = "Operation failed";
                            result.Data = dataResult;
                            result.ErrorCode = "02";
                        }
                    }
                    catch (SqlException ex)
                    {
                        result.isSuccess = false;
                        dataResult.message = ex.Message;
                        result.Data = dataResult;
                        result.ErrorCode = "99";
                        result.ErrorMessage = ex.Message;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return result;
            }
        }


        internal ResultModel<ReturnMessageInsertDC> SentMeninggalkanDC(QueryModel<TransportTrackingDetailDataPintuKeluar> data, DataTable ListData, DataTable ListDataLoadingManifest, string _conString)
        {


            lock (_lockObject)
            {
                var result = new ResultModel<ReturnMessageInsertDC>();
                var dataResult = new ReturnMessageInsertDC();

                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[TransportTracking].[UpdateMeninggalkanDC]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdHeaderLPDC", data.Data.SentScanLPDCPintuKeluar.IdHeaderLPDC);
                        command.Parameters.AddWithValue("@FromSideId", data.locationid);
                        command.Parameters.AddWithValue("@ToSideId", data.Data.SentScanLPDCPintuKeluar.ToSideId);
                        command.Parameters.AddWithValue("@NoPolisi", data.Data.SentScanLPDCPintuKeluar.NoPolisi);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.Parameters.AddWithValue("@DataTransportTracking", ListData);
                        command.Parameters.AddWithValue("@DataTransportTrackingLoadingManifest", ListDataLoadingManifest);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                        {
                            result.isSuccess = true;
                            dataResult.message = "Operation succeeded";
                            result.Data = dataResult;
                            result.ErrorCode = "00";
                        }
                        else
                        {
                            result.isSuccess = false;
                            dataResult.message = "Operation failed";
                            result.Data = dataResult;
                            result.ErrorCode = "02";
                        }
                    }
                    catch (SqlException ex)
                    {
                        result.isSuccess = false;
                        dataResult.message = ex.Message;
                        result.Data = dataResult;
                        result.ErrorCode = "99";
                        result.ErrorMessage = ex.Message;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return result;
            }
        }

        internal DataTable CekNopolSelesaiMuat(string _conString, string nopolisi, Int32 departuresite)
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
                    command.CommandText = "[TransportTracking].[GetNopolDriverOutbound]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Plat_Nomor", nopolisi);
                    command.Parameters.AddWithValue("@DepartureSite", departuresite);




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

        


            internal DataTable CekNopolMasukToko(string _conString, QueryModel<TransportTrackingDetailDataOutboundLM> data, DataTable ListData)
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
                    command.CommandText = "[TransportTracking].[GetNoPolToko]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@DataTransportTrackingLoadingManifest", ListData);
                    command.Parameters.AddWithValue("@FromSite", data.Data.CekLMDuluAh.DepartureSite);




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

        internal ResultModel<ReturnMessageInsertDC> SentKedatanganToko(QueryModel<TransportTrackingDetailDataToko> data, DataTable ListData, string _conString)
        {
            lock (_lockObject)
            {
                var result = new ResultModel<ReturnMessageInsertDC>();
                var dataResult = new ReturnMessageInsertDC();

                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[TransportTracking].[UpdateHeaderLPToko]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdReferent", data.Data.SentScanLPToko.IdReferent);
                        command.Parameters.AddWithValue("@IdHeaderLPDC", data.Data.SentScanLPToko.IdHeaderLPDC);
                        command.Parameters.AddWithValue("@DepartureSite", data.locationid);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                        command.Parameters.AddWithValue("@Plat_Nomor", data.Data.SentScanLPToko.Plat_Nomor);
                        command.Parameters.AddWithValue("@DataTransportTracking", ListData);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                        {
                            result.isSuccess = true;
                            dataResult.message = "Operation succeeded";
                            result.Data = dataResult;
                            result.ErrorCode = "00";
                        }
                        else
                        {
                            result.isSuccess = false;
                            dataResult.message = "Operation failed";
                            result.Data = dataResult;
                            result.ErrorCode = "02";
                        }
                    }
                    catch (SqlException ex)
                    {
                        result.isSuccess = false;
                        dataResult.message = ex.Message;
                        result.Data = dataResult;
                        result.ErrorCode = "99";
                        result.ErrorMessage = ex.Message;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return result;
            }


        }

        internal ResultModel<ReturnMessageInsertDC> SentProsesBongkarToko(QueryModel<TransportTrackingDetailDataToko> data, DataTable ListData, string _conString)
        {
            lock (_lockObject)
            {
                var result = new ResultModel<ReturnMessageInsertDC>();
                var dataResult = new ReturnMessageInsertDC();

                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[TransportTracking].[UpdateHeaderLPTokoProsesBongkar]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdReferent", data.Data.SentScanLPToko.IdReferent);
                        command.Parameters.AddWithValue("@IdHeaderLPDC", data.Data.SentScanLPToko.IdHeaderLPDC);
                        command.Parameters.AddWithValue("@DepartureSite", data.locationid);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                        command.Parameters.AddWithValue("@Plat_Nomor", data.Data.SentScanLPToko.Plat_Nomor);
                        command.Parameters.AddWithValue("@DataTransportTracking", ListData);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                        {
                            result.isSuccess = true;
                            dataResult.message = "Operation succeeded";
                            result.Data = dataResult;
                            result.ErrorCode = "00";
                        }
                        else
                        {
                            result.isSuccess = false;
                            dataResult.message = "Operation failed";
                            result.Data = dataResult;
                            result.ErrorCode = "02";
                        }
                    }
                    catch (SqlException ex)
                    {
                        result.isSuccess = false;
                        dataResult.message = ex.Message;
                        result.Data = dataResult;
                        result.ErrorCode = "99";
                        result.ErrorMessage = ex.Message;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return result;
            }
        }

        internal ResultModel<ReturnMessageInsertDC> SentSelesaiBongkarToko(QueryModel<TransportTrackingDetailDataToko> data, DataTable ListData, string _conString)
        {
            lock (_lockObject)
            {
                var result = new ResultModel<ReturnMessageInsertDC>();
                var dataResult = new ReturnMessageInsertDC();

                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[TransportTracking].[UpdateHeaderLPTokoSelesaiBongkar]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdReferent", data.Data.SentScanLPToko.IdReferent);
                        command.Parameters.AddWithValue("@IdHeaderLPDC", data.Data.SentScanLPToko.IdHeaderLPDC);
                        command.Parameters.AddWithValue("@DepartureSite", data.locationid);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
                        command.Parameters.AddWithValue("@Plat_Nomor", data.Data.SentScanLPToko.Plat_Nomor);
                        command.Parameters.AddWithValue("@DataTransportTracking", ListData);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                        {
                            result.isSuccess = true;
                            dataResult.message = "Operation succeeded";
                            result.Data = dataResult;
                            result.ErrorCode = "00";
                        }
                        else
                        {
                            result.isSuccess = false;
                            dataResult.message = "Operation failed";
                            result.Data = dataResult;
                            result.ErrorCode = "02";
                        }
                    }
                    catch (SqlException ex)
                    {
                        result.isSuccess = false;
                        dataResult.message = ex.Message;
                        result.Data = dataResult;
                        result.ErrorCode = "99";
                        result.ErrorMessage = ex.Message;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return result;
            }
        }

        internal DataTable GetHeaderPicklistTokoSummary(string _conString, AGetHeaderTrackingMobilModel AGetHeaderPicklistTokoModel, int RowsOfPage)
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
                    command.CommandText = "[TransportTracking].[GetHeaderTrackingMobil]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSideId", AGetHeaderPicklistTokoModel.GetHeaderTrackingMobilModel.DepartureSite);
                    command.Parameters.AddWithValue("@PageNumber", AGetHeaderPicklistTokoModel.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", AGetHeaderPicklistTokoModel.Condition);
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

        internal DataTable GetDetailTrackingMobilDC(string _conString, string idheaderlpdc, Int32 departuresite)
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
                    command.CommandText = "[TransportTracking].[GetDetailTrackingMobil]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSideId", departuresite);
                    command.Parameters.AddWithValue("@IdHeaderLPDC", idheaderlpdc);
                    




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


        internal DataTable GetHeaderPicklistTokoSummaryTotalRow(string _conString, AGetHeaderTrackingMobilModel SummaryHeaderBarangBermasalahData, int RowsOfPage)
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
                    command.CommandText = "[TransportTracking].[GetHeaderTrackingMobilTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSideId", SummaryHeaderBarangBermasalahData.GetHeaderTrackingMobilModel.DepartureSite);
                 
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", SummaryHeaderBarangBermasalahData.Condition);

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

        internal DataTable FindExpeditionData(string _conString, string nopolisi)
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
                    command.CommandText = "[TransportTracking].[GetTypeMobil]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@PlatNo", nopolisi);
                    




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


        internal ResultModel<ReturnMessageInsertDC> SentInboundData(QueryModel<TransportTrackingDetailDataOutbound> data, DataTable ListData, string _conString)
        {
            lock (_lockObject)
            {
                var result = new ResultModel<ReturnMessageInsertDC>();
                var dataResult = new ReturnMessageInsertDC();

                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[TransportTracking].[UpdateHeaderLPDCInbound]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdHeaderLPDC", data.Data.SentScanLPDC.IdHeaderLPDC);
                        command.Parameters.AddWithValue("@FromSideId", data.locationid);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.Parameters.AddWithValue("@DataTransportTracking", ListData);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                        {
                            result.isSuccess = true;
                            dataResult.message = "Operation succeeded";
                            result.Data = dataResult;
                            result.ErrorCode = "00";
                        }
                        else
                        {
                            result.isSuccess = false;
                            dataResult.message = "Operation failed";
                            result.Data = dataResult;
                            result.ErrorCode = "02";
                        }
                    }
                    catch (SqlException ex)
                    {
                        result.isSuccess = false;
                        dataResult.message = ex.Message;
                        result.Data = dataResult;
                        result.ErrorCode = "99";
                        result.ErrorMessage = ex.Message;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return result;
            }
        }


        internal ResultModel<ReturnMessageInsertDC> SentInboundDataSelesaiBongkar(QueryModel<TransportTrackingDetailDataOutbound> data, DataTable ListData, string _conString)
        {
            lock (_lockObject)
            {
                var result = new ResultModel<ReturnMessageInsertDC>();
                var dataResult = new ReturnMessageInsertDC();

                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[TransportTracking].[UpdateHeaderLPDCInboundSelesaiBongkar]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdHeaderLPDC", data.Data.SentScanLPDC.IdHeaderLPDC);
                        command.Parameters.AddWithValue("@FromSideId", data.locationid);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.Parameters.AddWithValue("@DataTransportTracking", ListData);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                        {
                            result.isSuccess = true;
                            dataResult.message = "Operation succeeded";
                            result.Data = dataResult;
                            result.ErrorCode = "00";
                        }
                        else
                        {
                            result.isSuccess = false;
                            dataResult.message = "Operation failed";
                            result.Data = dataResult;
                            result.ErrorCode = "02";
                        }
                    }
                    catch (SqlException ex)
                    {
                        result.isSuccess = false;
                        dataResult.message = ex.Message;
                        result.Data = dataResult;
                        result.ErrorCode = "99";
                        result.ErrorMessage = ex.Message;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return result;
            }
        }



        internal DataTable SentMenungguMuatan(string idheaderlpdc, string _conString, Int32 departuresite, string useremail)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[TransportTracking].[UpdateHeaderLPDCInboundMenungguMuatan]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Menambahkan parameter yang diperlukan untuk stored procedure
                command.Parameters.AddWithValue("@IdHeaderLPDC", idheaderlpdc);
                command.Parameters.AddWithValue("@FromSideId", departuresite);
                command.Parameters.AddWithValue("@AuditUsername", useremail);

                try
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }
                }
                catch (Exception ex)
                {
                    throw ex; // Atau penanganan eksepsi yang lebih spesifik
                }
                finally
                {
                    con.Close();
                }
            }

            return dataTable;
        }



        internal DataTable CekLMDulu(string _conString, QueryModel<TransportTrackingDetailDataOutboundLM> data, DataTable ListData)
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
                    command.CommandText = "[TransportTracking].[GetLMOutboundData]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@DataTransportTrackingLoadingManifest", ListData);
                    command.Parameters.AddWithValue("@DepartureSite", data.Data.CekLMDuluAh.DepartureSite);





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

       
            internal DataTable GetDetailFotoTrackingMobilDC(string _conString, string IdStatus, string IdHeaderLPDC, string idtracking, Int32 departuresite)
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
                    command.CommandText = "[TransportTracking].[GetTransportTrackingFile]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@SideId", departuresite);
                    command.Parameters.AddWithValue("@IdHeaderLPDC", IdHeaderLPDC);
                    command.Parameters.AddWithValue("@IdTracking", idtracking);
                    command.Parameters.AddWithValue("@IdStatus", IdStatus);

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
        internal DataTable CancelData(string _conString, string IdHeaderLPDC, string Reason, string email, Int32 toSiteId)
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
                    command.CommandText = "[TransportTracking].[UpdateHeaderLPDCOutboundCancel]";
                    command.CommandTimeout = 10000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@IdHeaderLPDC", IdHeaderLPDC);

                    command.Parameters.AddWithValue("@FromSideId", toSiteId);
                    command.Parameters.AddWithValue("@Reason", Reason);
                    command.Parameters.AddWithValue("@AuditUsername", email);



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


        internal ResultModel<ReturnMessageInsertDC> SentKedatanganSupplier(QueryModel<TransportTrackingDataSupplier> data, DataTable ListData, string _conString)
        {
            lock (_lockObject)
            {
                var result = new ResultModel<ReturnMessageInsertDC>();
                var dataResult = new ReturnMessageInsertDC();

                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[TransportTracking].[InsertLPDCSupplier]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@FromSideId", data.locationid);
                        command.Parameters.AddWithValue("@NamaSupplier", data.Data.DataSupplier.NamaSupplier);
                        command.Parameters.AddWithValue("@Plat_Nomor", data.Data.DataSupplier.NoPolisi);
                     
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.Parameters.AddWithValue("@DataTransportTracking", ListData);
                      
                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                        {
                            result.isSuccess = true;
                            dataResult.message = "Operation succeeded";
                            result.Data = dataResult;
                            result.ErrorCode = "00";
                        }
                        else
                        {
                            result.isSuccess = false;
                            dataResult.message = "Operation failed";
                            result.Data = dataResult;
                            result.ErrorCode = "02";
                        }
                    }
                    catch (SqlException ex)
                    {
                        result.isSuccess = false;
                        dataResult.message = ex.Message;
                        result.Data = dataResult;
                        result.ErrorCode = "99";
                        result.ErrorMessage = ex.Message;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return result;
            }
        }


        internal DataTable GetDataNoPolisiSupplier(string _conString, string nopolisi, Int32 departuresite)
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
                    command.CommandText = "[TransportTracking].[GetNopolSupplier]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Plat_Nomor", nopolisi);
                    command.Parameters.AddWithValue("@DepartureSite", departuresite);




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

        internal ResultModel<ReturnMessageInsertDC> SentInboundDataSupplier(QueryModel<TransportTrackingDetailDataInboundSupplier> data, DataTable ListData, string _conString)
        {
            lock (_lockObject)
            {
                var result = new ResultModel<ReturnMessageInsertDC>();
                var dataResult = new ReturnMessageInsertDC();

                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[TransportTracking].[UpdateHeaderLPDCInboundSupplier]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdHeaderSupplier", data.Data.SentScanLPDCSupplier.IdHeaderSupplier);
                        command.Parameters.AddWithValue("@FromSideId", data.locationid);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.Parameters.AddWithValue("@DataTransportTracking", ListData);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                        {
                            result.isSuccess = true;
                            dataResult.message = "Operation succeeded";
                            result.Data = dataResult;
                            result.ErrorCode = "00";
                        }
                        else
                        {
                            result.isSuccess = false;
                            dataResult.message = "Operation failed";
                            result.Data = dataResult;
                            result.ErrorCode = "02";
                        }
                    }
                    catch (SqlException ex)
                    {
                        result.isSuccess = false;
                        dataResult.message = ex.Message;
                        result.Data = dataResult;
                        result.ErrorCode = "99";
                        result.ErrorMessage = ex.Message;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return result;
            }
        }


        internal ResultModel<ReturnMessageInsertDC> SentInboundDataSupplierSelesaiBongkar(QueryModel<TransportTrackingDetailDataInboundSupplier> data, DataTable ListData, string _conString)
        {
            lock (_lockObject)
            {
                var result = new ResultModel<ReturnMessageInsertDC>();
                var dataResult = new ReturnMessageInsertDC();

                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[TransportTracking].[UpdateHeaderLPDCInboundSupplierBongkar]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdHeaderSupplier", data.Data.SentScanLPDCSupplier.IdHeaderSupplier);
                        command.Parameters.AddWithValue("@FromSideId", data.locationid);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.Parameters.AddWithValue("@DataTransportTracking", ListData);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                        {
                            result.isSuccess = true;
                            dataResult.message = "Operation succeeded";
                            result.Data = dataResult;
                            result.ErrorCode = "00";
                        }
                        else
                        {
                            result.isSuccess = false;
                            dataResult.message = "Operation failed";
                            result.Data = dataResult;
                            result.ErrorCode = "02";
                        }
                    }
                    catch (SqlException ex)
                    {
                        result.isSuccess = false;
                        dataResult.message = ex.Message;
                        result.Data = dataResult;
                        result.ErrorCode = "99";
                        result.ErrorMessage = ex.Message;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return result;
            }
        }


        internal ResultModel<ReturnMessageInsertDC> SentInboundDataSupplierMeninggalkanDC(QueryModel<TransportTrackingDetailDataInboundSupplier> data, DataTable ListData, string _conString)
        {
            lock (_lockObject)
            {
                var result = new ResultModel<ReturnMessageInsertDC>();
                var dataResult = new ReturnMessageInsertDC();

                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();

                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[TransportTracking].[UpdateHeaderLPDCInboundSupplierMeninggalkanDC]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@IdHeaderSupplier", data.Data.SentScanLPDCSupplier.IdHeaderSupplier);
                        command.Parameters.AddWithValue("@FromSideId", data.locationid);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        command.Parameters.AddWithValue("@DataTransportTracking", ListData);

                        int ret = command.ExecuteNonQuery();

                        if (ret >= 0)
                        {
                            result.isSuccess = true;
                            dataResult.message = "Operation succeeded";
                            result.Data = dataResult;
                            result.ErrorCode = "00";
                        }
                        else
                        {
                            result.isSuccess = false;
                            dataResult.message = "Operation failed";
                            result.Data = dataResult;
                            result.ErrorCode = "02";
                        }
                    }
                    catch (SqlException ex)
                    {
                        result.isSuccess = false;
                        dataResult.message = ex.Message;
                        result.Data = dataResult;
                        result.ErrorCode = "99";
                        result.ErrorMessage = ex.Message;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
                return result;
            }
        }

        internal DataTable GetSummarySupplier(string _conString, AGetHeaderTrackingMobilModel AGetHeaderPicklistTokoModel, int RowsOfPage)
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
                    command.CommandText = "[TransportTracking].[GetHeaderTrackingMobilSupplier]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSideId", AGetHeaderPicklistTokoModel.GetHeaderTrackingMobilModel.DepartureSite);
                    command.Parameters.AddWithValue("@PageNumber", AGetHeaderPicklistTokoModel.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", AGetHeaderPicklistTokoModel.Condition);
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

        internal DataTable GetSummarySupplierTotalRow(string _conString, AGetHeaderTrackingMobilModel SummaryHeaderBarangBermasalahData, int RowsOfPage)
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
                    command.CommandText = "[TransportTracking].[GetHeaderTrackingMobilSupplierTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSideId", SummaryHeaderBarangBermasalahData.GetHeaderTrackingMobilModel.DepartureSite);

                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", SummaryHeaderBarangBermasalahData.Condition);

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
        internal DataTable GetDetailTrackingMobilDCSupplier(string _conString, string IdHeaderSupplier, Int32 departuresite)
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
                    command.CommandText = "[TransportTracking].[GetDetailTrackingMobilSupplier]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSideId", departuresite);
                    command.Parameters.AddWithValue("@IdHeaderSupplier", IdHeaderSupplier);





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
        internal DataTable GetAllHeaderPicklistTokoSummary(string _conString, AGetHeaderTrackingMobilModel AGetHeaderPicklistTokoModel, int RowsOfPage)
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
                    command.CommandText = "[TransportTracking].[GetAllHeaderTrackingMobil]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSideId", AGetHeaderPicklistTokoModel.GetHeaderTrackingMobilModel.DepartureSite);
                    command.Parameters.AddWithValue("@PageNumber", AGetHeaderPicklistTokoModel.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", AGetHeaderPicklistTokoModel.Condition);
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
        internal DataTable GetAllHeaderPicklistTokoSummaryTotalRow(string _conString, AGetHeaderTrackingMobilModel SummaryHeaderBarangBermasalahData, int RowsOfPage)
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
                    command.CommandText = "[TransportTracking].[GetAllHeaderTrackingMobilTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSideId", SummaryHeaderBarangBermasalahData.GetHeaderTrackingMobilModel.DepartureSite);

                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", SummaryHeaderBarangBermasalahData.Condition);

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




        internal DataTable GetAllSummaryTokoReport(string _conString, AGetHeaderTrackingMobilModel AGetHeaderPicklistTokoModel, int RowsOfPage)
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
                    command.CommandText = "[TransportTracking].[GetHeaderTrackingMobilToko]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSideId", AGetHeaderPicklistTokoModel.GetHeaderTrackingMobilModel.DepartureSite);
                    command.Parameters.AddWithValue("@PageNumber", AGetHeaderPicklistTokoModel.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", AGetHeaderPicklistTokoModel.Condition);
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
        internal DataTable GetAllSummaryTokoReportTotalRow(string _conString, AGetHeaderTrackingMobilModel SummaryHeaderBarangBermasalahData, int RowsOfPage)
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
                    command.CommandText = "[TransportTracking].[GetHeaderTrackingMobilTokoTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSideId", SummaryHeaderBarangBermasalahData.GetHeaderTrackingMobilModel.DepartureSite);

                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", SummaryHeaderBarangBermasalahData.Condition);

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



        internal DataTable GetDetailTrackingToko(string _conString, string idheaderlpdc, string fromSiteId)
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
                    command.CommandText = "[TransportTracking].[GetDetailTrackingMobilToko]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSideId", fromSiteId);
                    command.Parameters.AddWithValue("@IdHeaderLPDC", idheaderlpdc);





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



        internal DataTable GetDetailFotoTrackingMobilToko(string _conString, string IdStatus, string IdHeaderLPDC, string idtracking, string fromSideID)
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
                    command.CommandText = "[TransportTracking].[GetTransportTrackingFile]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@SideId", fromSideID);
                    command.Parameters.AddWithValue("@IdHeaderLPDC", IdHeaderLPDC);
                    command.Parameters.AddWithValue("@IdTracking", idtracking);
                    command.Parameters.AddWithValue("@IdStatus", IdStatus);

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


        internal DataTable GetDetailFotoTrackingMobilSupplierDC(string _conString, string IdStatus, string IdHeaderSupplier, string idtrackingSupplier, Int32 departuresite)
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
                    command.CommandText = "[TransportTracking].[GetTransportTrackingFileSupplier]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@SideId", departuresite);
                    command.Parameters.AddWithValue("@IdHeaderSupplier", IdHeaderSupplier);
                    command.Parameters.AddWithValue("@IdTrackingSupplier", idtrackingSupplier);
                    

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



        internal DataTable GetReportExpeditionDC(string _conString, string FromSide, string initials, string StartDate, string EndDate)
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
                    command.CommandText = "[TransportTracking].[GetTrackingExpeditionReport]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    command.Parameters.AddWithValue("@DepartureSite", FromSide);

                    command.Parameters.AddWithValue("@Initial", initials);
                    command.Parameters.AddWithValue("@StartDate", StartDate);
                    command.Parameters.AddWithValue("@EndDate", EndDate);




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


        internal DataTable GetReportSupplierDC(string _conString, string FromSide, string initials, string StartDate, string EndDate)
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
                    command.CommandText = "[TransportTracking].[GetTrackingSupplierReport]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    command.Parameters.AddWithValue("@DepartureSite", FromSide);

                    command.Parameters.AddWithValue("@Initial", initials);
                    command.Parameters.AddWithValue("@StartDate", StartDate);
                    command.Parameters.AddWithValue("@EndDate", EndDate);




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
    }

}
