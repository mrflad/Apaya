using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using SCDA.Models;
using SCDA.Models.DbModel;
using SCDA.Models.TransportTracking;
using SCDA.Models.TransportTrackingV2;
using System.Data;
using System.Reflection;

namespace SCDA.Services
{
   
        public class TransportTrackingV2DAService
        {
            private static object _lockObject = new object();

        internal DataTable GetTypeKendaraan(string _conString, Int32 fromSite)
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
                    command.CommandText = "[TransportTrackingV2].[GetTypeKendaraan]";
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


        internal DataTable GetCekNoPolisiDC(string _conString, string nopol, Int32 fromSite)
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
                    command.CommandText = "[TransportTrackingV2].[GetCekNoPolisiDC]";
                    command.CommandTimeout = 1000;
                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Nopol", nopol);
                    command.Parameters.AddWithValue("@ToSideId", fromSite);
                   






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


        internal void SaveSentListArrivalDC(string _conString, string OutbondId, string SiteId, string SiteName, string Type, string Jenis, string Nopol, string DriverName, string Expedisi, string muatan, string muatlagi, string auditUsername)
        {
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand("[TransportTrackingV2].[InsertDataMasukDC]", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Adding the required parameters for the stored procedure

                command.Parameters.AddWithValue("@OutbondId", OutbondId);
                command.Parameters.AddWithValue("@SiteId", SiteId);
                command.Parameters.AddWithValue("@SiteName", SiteName);
                command.Parameters.AddWithValue("@Type", Type);
                command.Parameters.AddWithValue("@Jenis", Jenis);
                command.Parameters.AddWithValue("@Nopol", Nopol);
                command.Parameters.AddWithValue("@DriverName", DriverName);
                command.Parameters.AddWithValue("@Expedisi", Expedisi);
                command.Parameters.AddWithValue("@Muatan", muatan);
                command.Parameters.AddWithValue("@Muatlagi", muatlagi);
                command.Parameters.AddWithValue("@AuditUserName", auditUsername);


                try
                {
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw ex; // Or more specific exception handling
                }
                finally
                {
                    con.Close();
                }
            }
        }


        internal DataTable GetAntrianMobil(string _conString, AGetTrackingMobilModel AGetTrackingMobilModel, int RowsOfPage)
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
                    command.CommandText = "[TransportTrackingV2].[DaftarAntrianDC]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSideId", AGetTrackingMobilModel.GetTrackingMobilModels.DepartureSite);
                    command.Parameters.AddWithValue("@PageNumber", AGetTrackingMobilModel.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", AGetTrackingMobilModel.Condition);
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

        internal DataTable GetAntrianMobilTotalRow(string _conString, AGetTrackingMobilModel GetTrackingMobilModel, int RowsOfPage)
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
                    command.CommandText = "[TransportTrackingV2].[DaftarAntrianDCTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSideId", GetTrackingMobilModel.GetTrackingMobilModels.DepartureSite);

                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", GetTrackingMobilModel.Condition);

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

        internal DataTable CekNopolOutboundV2(string _conString, string nopol, int jumlahLM, string departureSite, DataTable dataLoadingManifest)
        {
            DataTable Data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[TransportTrackingV2].[GetNopolAntrian]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    // Parameter 1: @Plat_Nomor
                    command.Parameters.AddWithValue("@Plat_Nomor", nopol);

                    // Parameter 2: @JumlahLM (INT)
                    command.Parameters.AddWithValue("@JumlahLM", jumlahLM);

                    // Parameter 3: @DepartureSite (schema name)
                    command.Parameters.AddWithValue("@DepartureSite", departureSite);

                    // Parameter 4: @DataTransportTrackingLoadingManifest (TVP)
                    SqlParameter tvpParam = command.Parameters.AddWithValue("@DataTransportTrackingLoadingManifest", dataLoadingManifest);
                    tvpParam.SqlDbType = SqlDbType.Structured;
                    tvpParam.TypeName = "[TransportTrackingV2].[TransportTrackingLoadingManifest]";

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


        //internal ResultModel<ReturnMessageInsertDC> SentOutboundDataProsesMuatV2(QueryModel<TransportTrackingDetailParam> data, DataTable ListData, string _conString)
        //{
        //    lock (_lockObject)
        //    {
        //        var result = new ResultModel<ReturnMessageInsertDC>();
        //        var dataResult = new ReturnMessageInsertDC();

        //        using (SqlConnection con = new SqlConnection(_conString))
        //        {
        //            con.Open();
        //            SqlCommand command = new SqlCommand();

        //            try
        //            {
        //                command.Connection = con;
        //                command.CommandType = CommandType.StoredProcedure;
        //                command.CommandText = "[TransportTrackingV2].[UpdateHeaderProsesMuat]";
        //                command.CommandTimeout = 1000;

        //                command.Parameters.Clear();
        //                command.Parameters.AddWithValue("@OutbondId", data.Data.ScanProsesMuatDC.OutbondId);
        //                command.Parameters.AddWithValue("@FromSideId", data.locationid);
        //                command.Parameters.AddWithValue("@AuditUsername", data.userEmail);
        //                command.Parameters.AddWithValue("@DataTransportTracking", ListData);

        //                int ret = command.ExecuteNonQuery();

        //                if (ret >= 0)
        //                {
        //                    result.isSuccess = true;
        //                    dataResult.message = "Operation succeeded";
        //                    result.Data = dataResult;
        //                    result.ErrorCode = "00";
        //                }
        //                else
        //                {
        //                    result.isSuccess = false;
        //                    dataResult.message = "Operation failed";
        //                    result.Data = dataResult;
        //                    result.ErrorCode = "02";
        //                }
        //            }
        //            catch (SqlException ex)
        //            {
        //                result.isSuccess = false;
        //                dataResult.message = ex.Message;
        //                result.Data = dataResult;
        //                result.ErrorCode = "99";
        //                result.ErrorMessage = ex.Message;
        //            }
        //            finally
        //            {
        //                con.Close();
        //            }
        //        }
        //        return result;
        //    }
        //}
        //public DataTable ListToDataTable<T>(List<T> list, string auditUser, string auditAction, DateTime auditDate, string _tableName)
        //{
        //    DataTable dt = new DataTable(_tableName);

        //    foreach (PropertyInfo info in typeof(T).GetProperties())
        //    {
        //        dt.Columns.Add(new DataColumn(info.Name, Nullable.GetUnderlyingType(info.PropertyType) ?? info.PropertyType));
        //    }

        //    foreach (T t in list)
        //    {
        //        DataRow row = dt.NewRow();

        //        foreach (PropertyInfo info in typeof(T).GetProperties())
        //        {
        //            row[info.Name] = info.GetValue(t, null) ?? DBNull.Value;
        //        }

        //        dt.Rows.Add(row);
        //    }
        //    return dt;

        //}



        // DA SERVICE
        internal ResultModel<ReturnMessageInsertDC> SentOutboundDataProsesMuatV2(
            QueryModel<TransportTrackingDetailParam> data,
            DataTable ListData,
            DataTable ListDataLoadingManifestv2,
            string _conString)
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
                        command.CommandText = "[TransportTrackingV2].[UpdateHeaderProsesMuat]";
                        command.CommandTimeout = 1000;
                        command.Parameters.Clear();

                        // Validasi parameter
                        if (string.IsNullOrEmpty(data.Data.ScanProsesMuatDC.OutbondId))
                        {
                            throw new Exception("OutbondId is null or empty");
                        }

                        if (string.IsNullOrEmpty(data.Data.ScanProsesMuatDC.LMId))
                        {
                            throw new Exception("LMId is null or empty");
                        }

                        // Log untuk debugging
                        Console.WriteLine($"OutbondId: {data.Data.ScanProsesMuatDC.OutbondId}");
                        Console.WriteLine($"LMId: {data.Data.ScanProsesMuatDC.LMId}");
                        Console.WriteLine($"LMId: {data.Data.ScanProsesMuatDC.JumlahTRExcel}");
                        Console.WriteLine($"ListData Rows: {ListData.Rows.Count}");
                        Console.WriteLine($"ListDataLoadingManifestv2 Rows: {ListDataLoadingManifestv2.Rows.Count}");

                        // Parameter biasa
                        command.Parameters.AddWithValue("@OutbondId", data.Data.ScanProsesMuatDC.OutbondId);
                        command.Parameters.AddWithValue("@FromSideId", data.locationid);
                        command.Parameters.AddWithValue("@LMId", data.Data.ScanProsesMuatDC.LMId);
                        command.Parameters.AddWithValue("@JumlahTRExcel", data.Data.ScanProsesMuatDC.JumlahTRExcel);
                        command.Parameters.AddWithValue("@ToSiteId", data.Data.ScanProsesMuatDC.ToSiteId ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@ToSiteName", data.Data.ScanProsesMuatDC.ToSiteName ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        // Table-valued parameter untuk file
                        SqlParameter tvpParam = command.Parameters.AddWithValue("@DataTransportTracking", ListData);
                        tvpParam.SqlDbType = SqlDbType.Structured;
                        tvpParam.TypeName = "[TransportTrackingV2].[TransportTrackingTypeFile]";

                        // Table-valued parameter untuk loading manifest
                        SqlParameter loadingmanifesttv = command.Parameters.AddWithValue("@DataTransportTrackingLoadingManifest", ListDataLoadingManifestv2);
                        loadingmanifesttv.SqlDbType = SqlDbType.Structured;
                        loadingmanifesttv.TypeName = "[TransportTrackingV2].[TransportTrackingLoadingManifest]";

                        // Log struktur DataTable untuk debugging
                        Console.WriteLine("ListDataLoadingManifestv2 Columns:");
                        foreach (DataColumn col in ListDataLoadingManifestv2.Columns)
                        {
                            Console.WriteLine($"  - {col.ColumnName} ({col.DataType})");
                        }

                        // Gunakan ExecuteReader untuk membaca result
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader["MESSAGE"].ToString();
                                Console.WriteLine($"SP Response: {message}");

                                if (message == "BERHASIL")
                                {
                                    result.isSuccess = true;
                                    dataResult.message = message;
                                    result.Data = dataResult;
                                    result.ErrorCode = "00";
                                }
                                else
                                {
                                    result.isSuccess = false;
                                    dataResult.message = message;
                                    result.Data = dataResult;
                                    result.ErrorCode = "02";
                                    result.ErrorMessage = message;
                                }
                            }
                            else
                            {
                                result.isSuccess = false;
                                dataResult.message = "No response from stored procedure";
                                result.Data = dataResult;
                                result.ErrorCode = "02";
                                result.ErrorMessage = "No response from stored procedure";
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        result.isSuccess = false;
                        dataResult.message = $"SQL Error: {ex.Message} | Number: {ex.Number} | Line: {ex.LineNumber}";
                        result.Data = dataResult;
                        result.ErrorCode = "99";
                        result.ErrorMessage = ex.Message;

                        Console.WriteLine($"SQL Exception: {ex.ToString()}");
                    }
                    catch (Exception ex)
                    {
                        result.isSuccess = false;
                        dataResult.message = $"Error: {ex.Message}";
                        result.Data = dataResult;
                        result.ErrorCode = "99";
                        result.ErrorMessage = ex.Message;

                        Console.WriteLine($"Exception: {ex.ToString()}");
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


        internal DataTable CekNopolLMV2(string _conString, string nopol, string username, Int32 locationID, DataTable ListDataLoadingManifestv2)
        {
            DataTable Data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[TransportTrackingV2].[GetCekNoPolisiLM]"; // Sesuaikan dengan nama SP yang benar
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@Nopol", nopol);              // Sesuaikan dengan parameter SP
                    command.Parameters.AddWithValue("@ToSideId", locationID);      // Sesuaikan dengan parameter SP

                    SqlParameter loadingmanifesttv = command.Parameters.AddWithValue("@DataTransportTrackingLoadingManifest", ListDataLoadingManifestv2);
                    loadingmanifesttv.SqlDbType = SqlDbType.Structured;
                    loadingmanifesttv.TypeName = "[TransportTrackingV2].[TransportTrackingLoadingManifest]";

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




        internal ResultModel<ReturnMessageInsertDC> SentOutboundDataSelesaiMuatV2(
     QueryModel<TransportTrackingSentSelesaiMuatParam> data,
     DataTable ListData, // hanya file TVP yang dibutuhkan oleh SP
     string _conString)
        {
            lock (_lockObject)
            {
                var result = new ResultModel<ReturnMessageInsertDC>();
                var dataResult = new ReturnMessageInsertDC();

                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    using (SqlCommand command = new SqlCommand())
                    {
                        try
                        {
                            command.Connection = con;
                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandText = "[TransportTrackingV2].[UpdateHeaderSelesaiMuat]";
                            command.CommandTimeout = 1000;
                            command.Parameters.Clear();

                            // Validasi parameter wajib
                            if (string.IsNullOrEmpty(data.Data?.SentDataSelesaiMuat?.OutbondId))
                                throw new Exception("OutbondId is null or empty");

                           

                            // Konversi string ke int dengan safe parse untuk RTG
                            int rtg = 0;
                            int.TryParse(data.Data.SentDataSelesaiMuat.RTG, out rtg);

                            // Konversi/trim string lainnya (jika null -> DBNull)
                            string toSiteId = string.IsNullOrWhiteSpace(data.Data.SentDataSelesaiMuat.ToSiteId)
                                ? null
                                : data.Data.SentDataSelesaiMuat.ToSiteId.Trim();

                            string toSiteName = string.IsNullOrWhiteSpace(data.Data.SentDataSelesaiMuat.ToSiteName)
                                ? null
                                : data.Data.SentDataSelesaiMuat.ToSiteName.Trim();

                            string safetyChecklist = string.IsNullOrWhiteSpace(data.Data.SentDataSelesaiMuat.SafetyChecklist)
                                ? null
                                : data.Data.SentDataSelesaiMuat.SafetyChecklist;

                            string checker = string.IsNullOrWhiteSpace(data.Data.SentDataSelesaiMuat.Checker)
                                ? null
                                : data.Data.SentDataSelesaiMuat.Checker;

                            string operatorName = string.IsNullOrWhiteSpace(data.Data.SentDataSelesaiMuat.Operator)
                                ? null
                                : data.Data.SentDataSelesaiMuat.Operator;

                            string note = string.IsNullOrWhiteSpace(data.Data.SentDataSelesaiMuat.Note)
                                ? null
                                : data.Data.SentDataSelesaiMuat.Note;

                            string auditUsername = string.IsNullOrWhiteSpace(data.userEmail)
                                ? null
                                : data.userEmail;

                            // Logging untuk debugging
                            Console.WriteLine("=== START SELESAI MUAT V2 (DA Service) ===");
                            Console.WriteLine($"OutbondId: {data.Data.SentDataSelesaiMuat.OutbondId}");
                            Console.WriteLine($"FromSideId: {data.locationid}");
                            Console.WriteLine($"ToSiteId: {toSiteId}");
                            Console.WriteLine($"ToSiteName: {toSiteName}");
                            Console.WriteLine($"RTG: {rtg}");
                            Console.WriteLine($"SafetyChecklist: {safetyChecklist}");
                            Console.WriteLine($"Checker: {checker}");
                            Console.WriteLine($"Operator: {operatorName}");
                            Console.WriteLine($"Note: {note}");
                            Console.WriteLine($"AuditUsername: {auditUsername}");
                            Console.WriteLine($"ListData (Files) Rows: {ListData?.Rows.Count ?? 0}");

                            // Parameter wajib / optional sesuai SP
                            command.Parameters.AddWithValue("@OutbondId", data.Data.SentDataSelesaiMuat.OutbondId);
                            command.Parameters.AddWithValue("@FromSideId", data.locationid);

                            command.Parameters.AddWithValue("@ToSiteId",
                                string.IsNullOrEmpty(toSiteId) ? (object)DBNull.Value : toSiteId);

                            command.Parameters.AddWithValue("@ToSiteName",
                                string.IsNullOrEmpty(toSiteName) ? (object)DBNull.Value : toSiteName);

                            command.Parameters.AddWithValue("@RTG", rtg);

                            command.Parameters.AddWithValue("@SafetyChecklist",
                                string.IsNullOrEmpty(safetyChecklist) ? (object)DBNull.Value : safetyChecklist);

                            command.Parameters.AddWithValue("@Checker",
                                string.IsNullOrEmpty(checker) ? (object)DBNull.Value : checker);

                            command.Parameters.AddWithValue("@Operator",
                                string.IsNullOrEmpty(operatorName) ? (object)DBNull.Value : operatorName);

                            command.Parameters.AddWithValue("@Note",
                                string.IsNullOrEmpty(note) ? (object)DBNull.Value : note);

                            command.Parameters.AddWithValue("@AuditUsername",
                                string.IsNullOrEmpty(auditUsername) ? (object)DBNull.Value : auditUsername);

                            // TVP: DataTransportTracking -> hanya ListData (TransportTrackingTypeFile)
                            SqlParameter tvpParam = command.Parameters.AddWithValue("@DataTransportTracking", ListData ?? new DataTable());
                            tvpParam.SqlDbType = SqlDbType.Structured;
                            tvpParam.TypeName = "[TransportTrackingV2].[TransportTrackingTypeFile]";

                            // Debug print kolom TVP bila perlu
                            if (ListData != null)
                            {
                                Console.WriteLine("ListData Columns:");
                                foreach (DataColumn col in ListData.Columns)
                                    Console.WriteLine($"  - {col.ColumnName} ({col.DataType})");
                            }

                            // Eksekusi stored procedure dan baca hasilnya
                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string message = reader["MESSAGE"]?.ToString();
                                    Console.WriteLine($"SP Response MESSAGE: {message}");

                                    int rowsAffected = 0;
                                    if (reader.FieldCount > 1 && reader["ROWS_AFFECTED"] != DBNull.Value)
                                        int.TryParse(reader["ROWS_AFFECTED"].ToString(), out rowsAffected);

                                    Console.WriteLine($"SP Response ROWS_AFFECTED: {rowsAffected}");

                                    if (!string.IsNullOrEmpty(message) && (message == "BERHASIL" || message.StartsWith("BERHASIL")))
                                    {
                                        result.isSuccess = true;
                                        dataResult.message = message;
                                        result.Data = dataResult;
                                        result.ErrorCode = "00";
                                        result.ErrorMessage = "Success";
                                        Console.WriteLine("=== SUCCESS ===");
                                    }
                                    else
                                    {
                                        result.isSuccess = false;
                                        dataResult.message = message ?? "Unknown message from SP";
                                        result.Data = dataResult;
                                        result.ErrorCode = "02";
                                        result.ErrorMessage = message ?? "Failed without message";
                                        Console.WriteLine($"=== FAILED: {message} ===");
                                    }
                                }
                                else
                                {
                                    result.isSuccess = false;
                                    dataResult.message = "No response from stored procedure";
                                    result.Data = dataResult;
                                    result.ErrorCode = "02";
                                    result.ErrorMessage = "No response from stored procedure";
                                    Console.WriteLine("=== NO RESPONSE FROM SP ===");
                                }
                            }
                        }
                        catch (SqlException ex)
                        {
                            result.isSuccess = false;
                            dataResult.message = $"SQL Error: {ex.Message} | Number: {ex.Number} | Line: {ex.LineNumber}";
                            result.Data = dataResult;
                            result.ErrorCode = "99";
                            result.ErrorMessage = ex.Message;

                            Console.WriteLine("=== SQL EXCEPTION ===");
                            Console.WriteLine($"Error Number: {ex.Number}");
                            Console.WriteLine($"Error Line: {ex.LineNumber}");
                            Console.WriteLine($"Error Message: {ex.Message}");
                            Console.WriteLine(ex.StackTrace);
                        }
                        catch (Exception ex)
                        {
                            result.isSuccess = false;
                            dataResult.message = $"Error: {ex.Message}";
                            result.Data = dataResult;
                            result.ErrorCode = "99";
                            result.ErrorMessage = ex.Message;

                            Console.WriteLine("=== GENERAL EXCEPTION ===");
                            Console.WriteLine($"Error Message: {ex.Message}");
                            Console.WriteLine(ex.StackTrace);
                        }
                        finally
                        {
                            if (con.State == ConnectionState.Open) con.Close();
                            Console.WriteLine("=== END SELESAI MUAT V2 (DA Service) ===");
                        }
                    } // using command
                } // using connection
                return result;
            } // lock
        }




        internal DataTable GetNopolLM(string _conString, List<SentLoadingManifestV2> loadingManifestList, Int32 fromSite)
        {
            DataTable Data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();
                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[TransportTrackingV2].[GetNopolLM]";
                    command.CommandTimeout = 1000;
                    command.Parameters.Clear();

                    // Buat DataTable untuk Table-Valued Parameter
                    DataTable tvpLoadingManifest = new DataTable();
                    tvpLoadingManifest.Columns.Add("LoadingManifest", typeof(string));

                    // Isi DataTable dengan data dari list
                    foreach (var lm in loadingManifestList)
                    {
                        if (!string.IsNullOrWhiteSpace(lm.LoadingManifestV2))
                        {
                            tvpLoadingManifest.Rows.Add(lm.LoadingManifestV2.Trim());
                        }
                    }

                    // Add Table-Valued Parameter
                    SqlParameter tvpParam = command.Parameters.AddWithValue("@DataTransportTrackingLoadingManifest", tvpLoadingManifest);
                    tvpParam.SqlDbType = SqlDbType.Structured;
                    tvpParam.TypeName = "[TransportTrackingV2].[TransportTrackingLoadingManifest]";

                    command.Parameters.AddWithValue("@ToSideId", fromSite);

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

        internal DataTable ReconcileOutboundDataSelesaiMuatV2(string _conString, ParameterSelesaiMuat parameterSelesaiMuat, int locationId)
        {
            DataTable Data = new DataTable();
            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[TransportTrackingV2].[GetJumlahTRReconcile]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    // Buat DataTable untuk TransportTrackingNoKoli
                    DataTable dtNoKoli = new DataTable();
                    dtNoKoli.Columns.Add("NoKoli", typeof(string));
                    foreach (var item in parameterSelesaiMuat.TransportTrackingNoKoliV2Parameter)
                    {
                        dtNoKoli.Rows.Add(item.Nokoli);
                    }

                    SqlParameter paramNoKoli = command.Parameters.AddWithValue("@DataTransportTrackingNoKoli", dtNoKoli);
                    paramNoKoli.SqlDbType = SqlDbType.Structured;
                    paramNoKoli.TypeName = "[TransportTrackingV2].[TransportTrackingNoKoli]";

                    command.Parameters.AddWithValue("@ToSideId", locationId);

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
        internal DataTable SentUpdateDataAntrian(string _conString, SaveUpdateAntrianDCParam header, string userEmail)
        {
            lock (_lockObject)
            {
                var data = new DataTable();
                using (var con = new SqlConnection(_conString))
                using (var command = new SqlCommand("[TransportTrackingV2].[UpdateAndInsertHistoryCancel]", con))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 1000;

                    // Pastikan ukuran sesuai definisi SP
                    var pOutbond = new SqlParameter("@OutbondId", SqlDbType.NVarChar, 150)
                    { Value = (object?)header?.OutbondId ?? DBNull.Value };
                    var pFromSite = new SqlParameter("@FromSiteId", SqlDbType.NVarChar, 150)
                    { Value = (object?)header?.locationID ?? DBNull.Value };
                    var pReason = new SqlParameter("@Reason", SqlDbType.NVarChar, 150)
                    { Value = (object?)header?.Comment ?? DBNull.Value };
                    var pUser = new SqlParameter("@AuditUsername", SqlDbType.NVarChar, 320)
                    { Value = (object?)userEmail ?? DBNull.Value };

                    command.Parameters.AddRange(new[] { pOutbond, pFromSite, pReason, pUser });

                    using (var da = new SqlDataAdapter(command))
                    {
                        con.Open();
                        da.Fill(data);
                    }
                }
                return data;
            }
        }
        internal DataTable GetDataModApproved(string _conString, string OutbondId, Int32 departureSite)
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
                    command.CommandText = "[TransportTrackingV2].[GetDataApproved]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@ToSideId", departureSite);
                    command.Parameters.AddWithValue("@OutbondId", OutbondId);
                 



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


        internal DataTable UpdateApprovedMOD(string _conString, UpdateApprovedMODParam header,  string UserEmail)
        {
            lock (_lockObject)
            {
                DataTable data = new DataTable();
                using (SqlConnection con = new SqlConnection(_conString))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand();
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[TransportTrackingV2].[UpdateApprovedMOD]";
                        command.CommandTimeout = 1000;

                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@OutbondId", SqlDbType.NVarChar) { Value = header.OutbondId });
                        command.Parameters.Add(new SqlParameter("@FromSideId", SqlDbType.NVarChar) { Value = header.FromSiteId });
                        command.Parameters.Add(new SqlParameter("@Type", SqlDbType.NVarChar) { Value = header.Type });
                        command.Parameters.Add(new SqlParameter("@NourutAwal", SqlDbType.NVarChar) { Value = header.nourut });
                        command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar) { Value = UserEmail });








                        SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = command;
                        da.Fill(data);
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
                return data;
            }
        }

        internal DataTable CekKeluarDC(string _conString, int toSiteId, DataTable dataLoadingManifest)
        {
            DataTable Data = new DataTable();

            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                using (SqlCommand command = new SqlCommand())
                {
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[TransportTrackingV2].[CekKeluarDC]";
                        command.CommandTimeout = 1000;
                        command.Parameters.Clear();

                        // Param 1: TVP - WAJIB: TypeName harus sama dengan user-defined table type di DB
                        SqlParameter tvpParam = command.Parameters.AddWithValue(
                            "@DataTransportTrackingLoadingManifest",
                            (object)dataLoadingManifest ?? DBNull.Value
                        );
                        tvpParam.SqlDbType = SqlDbType.Structured;
                        tvpParam.TypeName = "[TransportTrackingV2].[TransportTrackingLoadingManifest]";

                        // Param 2: ToSiteId (nama param di SP: @ToSideId)
                        command.Parameters.Add("@ToSideId", SqlDbType.Int).Value = toSiteId;

                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            da.Fill(Data);
                        }
                    }
                    catch (SqlException ex)
                    {
                        // Bubble up biar ketangkep controller
                        throw;
                    }
                }
            }

            return Data;
        }
        internal DataTable SentInsertKeluarDC(string _conString, SaveUpdateAntrianDCParam param, string userEmail)
        {
            lock (_lockObject)
            {
                var data = new DataTable();

                using (var con = new SqlConnection(_conString))
                using (var command = new SqlCommand("[TransportTrackingV2].[InsertKeluarDC]", con))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 1000;

                    // Parameter dasar
                    command.Parameters.Add(new SqlParameter("@OutboundId", SqlDbType.NVarChar, 250) { Value = (object)param.OutbondId ?? DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@DepartureSite", SqlDbType.NVarChar, 128) { Value = (object)param.locationID ?? DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar, 250) { Value = (object)(userEmail ?? string.Empty) });

                    // TVP : TransportTracking.TransportTrackingLoadingManifest
                    // buat DataTable dengan struktur yang sesuai tipe user-defined table
                    var dtTvps = new DataTable();
                    dtTvps.Columns.Add("LoadingManifest", typeof(string));

                    if (param.TransportTrackingLoadingManifestV2 != null && param.TransportTrackingLoadingManifestV2.Any())
                    {
                        foreach (var lm in param.TransportTrackingLoadingManifestV2)
                        {
                            // asumsi properti bernama LoadingManifestV2 (sesuai model Anda)
                            var value = lm?.LoadingManifestV2 ?? string.Empty;
                            dtTvps.Rows.Add(value);
                        }
                    }
                    else
                    {
                        // jika kosong, tambahkan row kosong agar TVP tidak null (opsional)
                        // dtTvps.Rows.Add(string.Empty);
                    }

                    var paramTvp = new SqlParameter("@DataTransportTrackingLoadingManifest", SqlDbType.Structured)
                    {
                        TypeName = "TransportTrackingV2.TransportTrackingLoadingManifest",
                        Value = dtTvps
                    };
                    command.Parameters.Add(paramTvp);

                    try
                    {
                        con.Open();
                        using (var da = new SqlDataAdapter(command))
                        {
                            da.Fill(data);
                        }
                    }
                    catch (SqlException ex)
                    {
                        // melempar kembali exception agar controller menanganinya
                        throw;
                    }
                    finally
                    {
                        if (con.State != ConnectionState.Closed) con.Close();
                    }
                }

                return data;
            }
        }






        internal ResultModel<ReturnMessageInsertDC> SentOutboundDataProsesMuatMultiDropV2(
    QueryModel<TransportTrackingMultiDropParam> data,
    DataTable listData,                      // TVP File
    DataTable listDataLoadingManifestV2,     // TVP LM
    DataTable listDataLocation,              // TVP Location
    string conString)
        {
            lock (_lockObject)
            {
                var resultModel = new ResultModel<ReturnMessageInsertDC>();
                var dataResult = new ReturnMessageInsertDC();

                using (SqlConnection con = new SqlConnection(conString))
                {
                    using (SqlCommand command = new SqlCommand())
                    {
                        try
                        {
                            con.Open();

                            command.Connection = con;
                            command.CommandType = CommandType.StoredProcedure;
                            command.CommandText = "[TransportTrackingV2].[UpdateHeaderProsesMuatMultiDrop]";
                            command.CommandTimeout = 1000;
                            command.Parameters.Clear();

                            // ===== Validasi wajib =====
                            if (data == null || data.Data == null || data.Data.ScanProsesMuatMultDropDC == null)
                                throw new Exception("Payload ScanProsesMuatMultDropDC is null");

                            if (string.IsNullOrEmpty(data.Data.ScanProsesMuatMultDropDC.OutbondId))
                                throw new Exception("OutbondId is null or empty");

                            if (string.IsNullOrEmpty(data.Data.ScanProsesMuatMultDropDC.LMId))
                                throw new Exception("LMId is null or empty");

                            // ===== Scalar params =====
                            command.Parameters.AddWithValue("@OutbondId", data.Data.ScanProsesMuatMultDropDC.OutbondId);
                            command.Parameters.AddWithValue("@FromSideId", data.locationid);
                            command.Parameters.AddWithValue("@LMId", data.Data.ScanProsesMuatMultDropDC.LMId);

                            // Kirim @JumlahTRExcel sebagai NVARCHAR(150)
                            object jumlahTrExcelObj = data.Data.ScanProsesMuatMultDropDC.JumlahTRExcel;
                            SqlParameter pJumlah = command.Parameters.Add("@JumlahTRExcel", SqlDbType.NVarChar, 150);
                            pJumlah.Value = (jumlahTrExcelObj == null) ? (object)DBNull.Value : jumlahTrExcelObj.ToString();

                            // SP masih punya @ToSiteId / @ToSiteName (tidak dipakai untuk insert LM), kirim NULL
                            command.Parameters.AddWithValue("@ToSiteId", DBNull.Value);
                            command.Parameters.AddWithValue("@ToSiteName", DBNull.Value);

                            command.Parameters.AddWithValue("@AuditUsername", (object)(data.userEmail ?? string.Empty));

                            // ===== TVP: File =====
                            if (listData == null) listData = new DataTable();
                            SqlParameter tvpFile = command.Parameters.AddWithValue("@DataTransportTracking", listData);
                            tvpFile.SqlDbType = SqlDbType.Structured;
                            tvpFile.TypeName = "[TransportTrackingV2].[TransportTrackingTypeFile]";

                            // ===== TVP: Loading Manifest =====
                            if (listDataLoadingManifestV2 == null) listDataLoadingManifestV2 = new DataTable();
                            SqlParameter tvpLm = command.Parameters.AddWithValue("@DataTransportTrackingLoadingManifest", listDataLoadingManifestV2);
                            tvpLm.SqlDbType = SqlDbType.Structured;
                            tvpLm.TypeName = "[TransportTrackingV2].[TransportTrackingLoadingManifest]";

                            // ===== TVP: Location =====
                            if (listDataLocation == null) listDataLocation = new DataTable();
                            SqlParameter tvpLoc = command.Parameters.AddWithValue("@DataTransportTrackingLocation", listDataLocation);
                            tvpLoc.SqlDbType = SqlDbType.Structured;
                            tvpLoc.TypeName = "[TransportTrackingV2].[TransportTrackingLocation]";

                            // ===== Execute & baca MESSAGE =====
                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                bool hasRow = reader.Read();   // <<< JANGAN pakai nama 'result' di sini
                                if (hasRow)
                                {
                                    string message = reader["MESSAGE"] == DBNull.Value ? null : reader["MESSAGE"].ToString();

                                    if (string.Equals(message, "BERHASIL", StringComparison.OrdinalIgnoreCase))
                                    {
                                        resultModel.isSuccess = true;
                                        dataResult.message = message ?? "BERHASIL";
                                        resultModel.Data = dataResult;
                                        resultModel.ErrorCode = "00";
                                        resultModel.ErrorMessage = string.Empty;
                                    }
                                    else
                                    {
                                        resultModel.isSuccess = false;
                                        dataResult.message = message ?? "Unknown error";
                                        resultModel.Data = dataResult;
                                        resultModel.ErrorCode = "02";
                                        resultModel.ErrorMessage = message ?? "Stored procedure returned error.";
                                    }
                                }
                                else
                                {
                                    resultModel.isSuccess = false;
                                    dataResult.message = "No response from stored procedure";
                                    resultModel.Data = dataResult;
                                    resultModel.ErrorCode = "02";
                                    resultModel.ErrorMessage = "No response from stored procedure";
                                }
                            }
                        }
                        catch (SqlException ex)
                        {
                            resultModel.isSuccess = false;
                            dataResult.message = $"SQL Error: {ex.Message} | Number: {ex.Number} | Line: {ex.LineNumber}";
                            resultModel.Data = dataResult;
                            resultModel.ErrorCode = "99";
                            resultModel.ErrorMessage = ex.Message;
                        }
                        catch (Exception ex)
                        {
                            resultModel.isSuccess = false;
                            dataResult.message = $"Error: {ex.Message}";
                            resultModel.Data = dataResult;
                            resultModel.ErrorCode = "99";
                            resultModel.ErrorMessage = ex.Message;
                        }
                    } // using command
                }     // using connection

                return resultModel;
            }
        }
        internal DataTable GetDataStore(string _conString, string toSiteId, DataTable dataLoadingManifest)
        {
            DataTable Data = new DataTable();

            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                using (SqlCommand command = new SqlCommand())
                {
                    try
                    {
                        command.Connection = con;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "[TransportTrackingV2].[CekDataStore]";
                        command.CommandTimeout = 1000;
                        command.Parameters.Clear();

                        // Param 1: TVP - WAJIB: TypeName harus sama dengan user-defined table type di DB
                        SqlParameter tvpParam = command.Parameters.AddWithValue(
                            "@DataTransportTrackingLoadingManifest",
                            (object)dataLoadingManifest ?? DBNull.Value
                        );
                        tvpParam.SqlDbType = SqlDbType.Structured;
                        tvpParam.TypeName = "[TransportTrackingV2].[TransportTrackingLoadingManifest]";

                        // Param 2: ToSiteId (nama param di SP: @ToSideId)
                        command.Parameters.Add("@ToSideId", SqlDbType.Int).Value = toSiteId;

                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            da.Fill(Data);
                        }
                    }
                    catch (SqlException ex)
                    {
                        // Bubble up biar ketangkep controller
                        throw;
                    }
                }
            }

            return Data;
        }


        internal DataTable SentInsertMasukToko(
     string _conString,
     SaveMasukTokoParam header,
     List<SentLoadingManifestV2> loadingManifestList,
     string userEmail)
        {
            DataTable result = new DataTable();

            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                SqlCommand command = new SqlCommand();

                try
                {
                    command.Connection = con;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "[TransportTrackingV2].[InsertSampaiToko]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    // ============================
                    // TVP: DataTransportTrackingLoadingManifest
                    // ============================

                    DataTable dtLM = new DataTable();
                    dtLM.Columns.Add("LoadingManifest", typeof(string));  // harus sama EXACT dengan TYPE

                    if (loadingManifestList != null)
                    {
                        foreach (var item in loadingManifestList)
                        {
                            // ambil nilainya (pastikan properti nama sesuai)
                            // Jika SentLoadingManifestV2 punya properti "LoadingManifest"
                            string value = item?.LoadingManifestV2?.ToString()?.Trim();

                            if (!string.IsNullOrWhiteSpace(value))
                                dtLM.Rows.Add(value);
                        }
                    }

                    SqlParameter pLM = command.Parameters.AddWithValue("@DataTransportTrackingLoadingManifest", dtLM);
                    pLM.SqlDbType = SqlDbType.Structured;
                    pLM.TypeName = "TransportTrackingV2.TransportTrackingLoadingManifest";


                    // ============================
                    // PARAMETER BIASA SP
                    // ============================

                    command.Parameters.AddWithValue("@OutboundId", (object?)header?.OutbondId ?? DBNull.Value);
                    command.Parameters.AddWithValue("@DepartureSite", (object?)header?.locationID ?? DBNull.Value);
                    command.Parameters.AddWithValue("@AuditUsername", (object?)userEmail ?? DBNull.Value);


                    // ============================
                    // EXECUTE SP
                    // ============================

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(result);
                }
                catch (SqlException ex)
                {
                    throw;
                }
                finally
                {
                    con.Close();
                }
            }

            return result;
        }
        internal ResultModel<ReturnMessageInsertDC> SentOutboundDataSelesaiMuatAwalV2(
    QueryModel<TransportTrackingSentSelesaiMuatParam> data,
    DataTable ListDataLoadingManifestv2,
    DataTable ListDataSJKoli,
    DataTable ListDataNoKoli,
    DataTable ListDataOTS,
    string _conString)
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
                        command.CommandText = "[TransportTrackingV2].[UpdateHeaderSelesaiMuatAwal]";   // <= FIXED
                        command.CommandTimeout = 1000;
                        command.Parameters.Clear();

                        if (string.IsNullOrEmpty(data.Data.SentDataSelesaiMuat.OutbondId))
                            throw new Exception("OutbondId is null or empty");

                        int jumlahPalet = Convert.ToInt32(data.Data.SentDataSelesaiMuat.JumlahPalet ?? "0");
                        int jumlahBoxKoli = Convert.ToInt32(data.Data.SentDataSelesaiMuat.JumlahBoxKoli ?? "0");
                        int jumlahTR = Convert.ToInt32(data.Data.SentDataSelesaiMuat.JumlahTR ?? "0");
                        int jumlahKoli = Convert.ToInt32(data.Data.SentDataSelesaiMuat.QtyKoli ?? "0");
                        int qtyLD = Convert.ToInt32(data.Data.SentDataSelesaiMuat.QtyLD ?? "0");
                        int qtyKoli = Convert.ToInt32(data.Data.SentDataSelesaiMuat.QtyKoli ?? "0");

                        // ========== PARAMETER SESUAI SP ==========
                        command.Parameters.AddWithValue("@OutbondId", data.Data.SentDataSelesaiMuat.OutbondId);
                        command.Parameters.AddWithValue("@FromSideId", data.locationid);

                        command.Parameters.AddWithValue("@ToSiteId",
                            string.IsNullOrEmpty(data.Data.SentDataSelesaiMuat.ToSiteId)
                            ? (object)DBNull.Value
                            : data.Data.SentDataSelesaiMuat.ToSiteId);

                        command.Parameters.AddWithValue("@ToSiteName",
                            string.IsNullOrEmpty(data.Data.SentDataSelesaiMuat.ToSiteName)
                            ? (object)DBNull.Value
                            : data.Data.SentDataSelesaiMuat.ToSiteName);

                        command.Parameters.AddWithValue("@JumlahPalet", jumlahPalet);
                        command.Parameters.AddWithValue("@JumlahBoxKoli", jumlahBoxKoli);
                        command.Parameters.AddWithValue("@JumlahTR", jumlahTR);
                        command.Parameters.AddWithValue("@JumlahKoli", jumlahKoli);
                        command.Parameters.AddWithValue("@QtyLD", qtyLD);
                        command.Parameters.AddWithValue("@QtyKoli", qtyKoli);
                        command.Parameters.AddWithValue("@AuditUsername", data.userEmail);

                        // ========== TVP SESUAI SP ==========

                        var lm = command.Parameters.AddWithValue("@DataTransportTrackingLoadingManifest", ListDataLoadingManifestv2);
                        lm.SqlDbType = SqlDbType.Structured;
                        lm.TypeName = "[TransportTrackingV2].[TransportTrackingLoadingManifest]";

                        var sj = command.Parameters.AddWithValue("@DataTransportTrackingSJKoli", ListDataSJKoli);
                        sj.SqlDbType = SqlDbType.Structured;
                        sj.TypeName = "[TransportTrackingV2].[TransportTrackingSJKoli]";

                        var nk = command.Parameters.AddWithValue("@DataTransportTrackingNoKoli", ListDataNoKoli);
                        nk.SqlDbType = SqlDbType.Structured;
                        nk.TypeName = "[TransportTrackingV2].[TransportTrackingNoKoliSelesaiMuat]";

                        var ots = command.Parameters.AddWithValue("@DataTransportTrackingOTS", ListDataOTS);
                        ots.SqlDbType = SqlDbType.Structured;
                        ots.TypeName = "[TransportTrackingV2].[TransportTrackingOTS]";

                        // ========== EXECUTE ==========
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader["MESSAGE"].ToString();
                                int rowsAffected = Convert.ToInt32(reader["ROWS_AFFECTED"]);

                                result.isSuccess = message.StartsWith("BERHASIL");
                                dataResult.message = message;
                                result.Data = dataResult;
                                result.ErrorCode = result.isSuccess ? "00" : "02";
                                result.ErrorMessage = message;
                            }
                            else
                            {
                                result.isSuccess = false;
                                dataResult.message = "No response from stored procedure";
                                result.Data = dataResult;
                                result.ErrorCode = "02";
                                result.ErrorMessage = "No response from stored procedure";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        result.isSuccess = false;
                        dataResult.message = ex.Message;
                        result.Data = dataResult;
                        result.ErrorCode = "99";
                        result.ErrorMessage = ex.Message;
                    }
                    finally
                    {
                        if (con.State == ConnectionState.Open)
                            con.Close();
                    }
                }

                return result;
            }
        }

        internal ResultModel<ReturnMessageInsertDC> SentInsertSelesaiBongkarTokoV2(
    string _conString,
    SaveMasukTokoParam header,    // atau TransportTrackingSaveSelesaiBongkarTokoParam sesuai definisi Anda
    DataTable dtLoadingManifest,  // TVP: TransportTrackingLoadingManifest (kolom LoadingManifest)
    DataTable dtFiles,            // TVP: TransportTrackingTypeFile (kolom sesuai TVP)
    string userEmail)
        {
            var resultModel = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            DataTable spResult = new DataTable();

            using (SqlConnection con = new SqlConnection(_conString))
            using (SqlCommand command = new SqlCommand("[TransportTrackingV2].[InsertSelesaiBongkarTokoV2]", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;

                try
                {
                    con.Open();

                    // TVP LM
                    if (dtLoadingManifest == null)
                    {
                        dtLoadingManifest = new DataTable();
                        dtLoadingManifest.Columns.Add("LoadingManifest", typeof(string));
                    }

                    var pLM = command.Parameters.AddWithValue("@DataTransportTrackingLoadingManifest", dtLoadingManifest);
                    pLM.SqlDbType = SqlDbType.Structured;
                    pLM.TypeName = "TransportTrackingV2.TransportTrackingLoadingManifest";

                    // TVP Files
                    if (dtFiles == null)
                    {
                        dtFiles = new DataTable();
                        // isi kolom minimal sesuai definisi TVP TransportTrackingTypeFile
                        dtFiles.Columns.Add("FileName", typeof(string));
                        dtFiles.Columns.Add("FileType", typeof(string));
                        dtFiles.Columns.Add("FilePath", typeof(string));
                        dtFiles.Columns.Add("Extension", typeof(string));
                        dtFiles.Columns.Add("Size", typeof(int));
                    }

                    var pFiles = command.Parameters.AddWithValue("@DataTransportTracking", dtFiles);
                    pFiles.SqlDbType = SqlDbType.Structured;
                    pFiles.TypeName = "TransportTrackingV2.TransportTrackingTypeFile";

                    // Parameter biasa: @OutboundId, @DepartureSite, @AuditUsername
                    // Pastikan header memiliki properti yang dipakai (OutbondId dan locationID)
                    command.Parameters.AddWithValue("@OutboundId", (object?)header?.OutbondId ?? DBNull.Value);
                    command.Parameters.AddWithValue("@DepartureSite", (object?)header?.locationID ?? DBNull.Value);
                    command.Parameters.AddWithValue("@AuditUsername", (object?)userEmail ?? DBNull.Value);

                    // Execute
                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        da.Fill(spResult);
                    }

                    // Parsing hasil dari SP: SP meng-SELECT kolom MESSAGE, OutbondId, RowsUpdated, OutbondInserted, InsertedFiles
                    if (spResult != null && spResult.Rows.Count > 0)
                    {
                        var row = spResult.Rows[0];
                        string message = row.Table.Columns.Contains("MESSAGE") && row["MESSAGE"] != DBNull.Value
                            ? row["MESSAGE"].ToString()
                            : string.Empty;

                        string outbondId = row.Table.Columns.Contains("OutbondId") && row["OutbondId"] != DBNull.Value
                            ? row["OutbondId"].ToString()
                            : string.Empty;

                        int rowsUpdated = row.Table.Columns.Contains("RowsUpdated") && row["RowsUpdated"] != DBNull.Value
                            ? Convert.ToInt32(row["RowsUpdated"])
                            : 0;

                        int outbondInserted = row.Table.Columns.Contains("OutbondInserted") && row["OutbondInserted"] != DBNull.Value
                            ? Convert.ToInt32(row["OutbondInserted"])
                            : 0;

                        int insertedFiles = row.Table.Columns.Contains("InsertedFiles") && row["InsertedFiles"] != DBNull.Value
                            ? Convert.ToInt32(row["InsertedFiles"])
                            : 0;

                        dataResult.message = message;
                        // Anda bisa tambahkan properti lain ke ReturnMessageInsertDC jika ada
                        resultModel.Data = dataResult;

                        // Anggap sukses bila message = 'BERHASIL'
                        if (!string.IsNullOrEmpty(message) && message.ToUpper().Contains("BERHASIL"))
                        {
                            resultModel.isSuccess = true;
                            resultModel.ErrorCode = "00";
                            resultModel.ErrorMessage = null;
                        }
                        else
                        {
                            resultModel.isSuccess = false;
                            resultModel.ErrorCode = "01";
                            resultModel.ErrorMessage = message;
                        }
                    }
                    else
                    {
                        resultModel.isSuccess = false;
                        resultModel.ErrorCode = "02";
                        resultModel.ErrorMessage = "Stored procedure tidak mengembalikan data.";
                    }
                }
                catch (SqlException ex)
                {
                    resultModel.isSuccess = false;
                    resultModel.ErrorCode = ex.Number.ToString();
                    resultModel.ErrorMessage = ex.Message;
                    // optional: logging ex
                }
                catch (Exception ex)
                {
                    resultModel.isSuccess = false;
                    resultModel.ErrorCode = "99";
                    resultModel.ErrorMessage = ex.Message;
                    // optional: logging ex
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();
                }
            }

            return resultModel;
        }
        internal DataTable GetNopolInbound(string _conString, string nopol, int toSiteId)
        {
            DataTable dtResult = new DataTable();

            using (SqlConnection con = new SqlConnection(_conString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("[TransportTrackingV2].[CekNopolInbound]", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 1000;
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@Nopol", nopol);
                    cmd.Parameters.AddWithValue("@ToSideId", toSiteId);

                    try
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dtResult);
                    }
                    catch (SqlException ex)
                    {
                        throw;
                    }
                }
            }

            return dtResult;
        }

        internal ResultModel<ReturnMessageInsertDC> SentInsertSelesaiBongkarInbound(
    string _conString,
    SaveSelesaiBongkarParam header,   

    DataTable dtFiles,           
    string userEmail)
        {
            var resultModel = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            DataTable spResult = new DataTable();

            using (SqlConnection con = new SqlConnection(_conString))
            using (SqlCommand command = new SqlCommand("[TransportTrackingV2].[InsertSelesaiBongkarInboundV2]", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 1000;

                try
                {
                    con.Open();

                    if (dtFiles == null)
                    {
                        dtFiles = new DataTable();
                        // isi kolom minimal sesuai definisi TVP TransportTrackingTypeFile
                        dtFiles.Columns.Add("FileName", typeof(string));
                        dtFiles.Columns.Add("FileType", typeof(string));
                        dtFiles.Columns.Add("FilePath", typeof(string));
                        dtFiles.Columns.Add("Extension", typeof(string));
                        dtFiles.Columns.Add("Size", typeof(int));
                    }

                    var pFiles = command.Parameters.AddWithValue("@DataTransportTracking", dtFiles);
                    pFiles.SqlDbType = SqlDbType.Structured;
                    pFiles.TypeName = "TransportTrackingV2.TransportTrackingTypeFile";

              



                    command.Parameters.AddWithValue("@InboundId", (object?)header?.InboundId ?? DBNull.Value);
                    command.Parameters.AddWithValue("@DepartureSite", (object?)header?.locationID ?? DBNull.Value);
                    command.Parameters.AddWithValue("@RTG", (object?)header?.RTG ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Checker", (object?)header?.Checker ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Operator", (object?)header?.Operator ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Note", (object?)header?.Note ?? DBNull.Value);
                    command.Parameters.AddWithValue("@AuditUsername", (object?)userEmail ?? DBNull.Value);

         
                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        da.Fill(spResult);
                    }

                  
                    if (spResult != null && spResult.Rows.Count > 0)
                    {
                        var row = spResult.Rows[0];
                        string message = row.Table.Columns.Contains("MESSAGE") && row["MESSAGE"] != DBNull.Value
                            ? row["MESSAGE"].ToString()
                            : string.Empty;

                        

                        dataResult.message = message;
                        // Anda bisa tambahkan properti lain ke ReturnMessageInsertDC jika ada
                        resultModel.Data = dataResult;

                        // Anggap sukses bila message = 'BERHASIL'
                        if (!string.IsNullOrEmpty(message) && message.ToUpper().Contains("BERHASIL"))
                        {
                            resultModel.isSuccess = true;
                            resultModel.ErrorCode = "00";
                            resultModel.ErrorMessage = null;
                        }
                        else
                        {
                            resultModel.isSuccess = false;
                            resultModel.ErrorCode = "01";
                            resultModel.ErrorMessage = message;
                        }
                    }
                    else
                    {
                        resultModel.isSuccess = false;
                        resultModel.ErrorCode = "02";
                        resultModel.ErrorMessage = "Stored procedure tidak mengembalikan data.";
                    }
                }
                catch (SqlException ex)
                {
                    resultModel.isSuccess = false;
                    resultModel.ErrorCode = ex.Number.ToString();
                    resultModel.ErrorMessage = ex.Message;
                    // optional: logging ex
                }
                catch (Exception ex)
                {
                    resultModel.isSuccess = false;
                    resultModel.ErrorCode = "99";
                    resultModel.ErrorMessage = ex.Message;
                    // optional: logging ex
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();
                }
            }

            return resultModel;
        }
        internal DataTable SentInsertKeluarDCInbound(string _conString, SaveInsertKeluarDCInboundParam param, string userEmail)
        {
            lock (_lockObject)
            {
                var data = new DataTable();

                using (var con = new SqlConnection(_conString))
                using (var command = new SqlCommand("[TransportTrackingV2].[InsertKeluarDCInbound]", con))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 1000;

                    // Parameter dasar
                    command.Parameters.Add(new SqlParameter("@InboundId", SqlDbType.NVarChar, 250) { Value = (object)param.InboundId ?? DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@DepartureSite", SqlDbType.NVarChar, 128) { Value = (object)param.locationID ?? DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@AuditUsername", SqlDbType.NVarChar, 250) { Value = (object)(userEmail ?? string.Empty) });

                   

                  
                    try
                    {
                        con.Open();
                        using (var da = new SqlDataAdapter(command))
                        {
                            da.Fill(data);
                        }
                    }
                    catch (SqlException ex)
                    {
                        // melempar kembali exception agar controller menanganinya
                        throw;
                    }
                    finally
                    {
                        if (con.State != ConnectionState.Closed) con.Close();
                    }
                }

                return data;
            }
        }
        internal DataTable GetAntrianMobilIN(string _conString, AGetTrackingMobilModel AGetTrackingMobilModel, int RowsOfPage)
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
                    command.CommandText = "[TransportTrackingV2].[DaftarAntrianInboundDC]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSideId", AGetTrackingMobilModel.GetTrackingMobilModels.DepartureSite);
                    command.Parameters.AddWithValue("@PageNumber", AGetTrackingMobilModel.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", AGetTrackingMobilModel.Condition);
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

        internal DataTable GetAntrianMobilTotalRowIN(string _conString, AGetTrackingMobilModel GetTrackingMobilModel, int RowsOfPage)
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
                    command.CommandText = "[TransportTrackingV2].[DaftarAntrianInboundDCTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSideId", GetTrackingMobilModel.GetTrackingMobilModels.DepartureSite);

                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", GetTrackingMobilModel.Condition);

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


        internal DataTable GetDetailTrackingMobilDCSupplierIN(string _conString, string InboundId, Int32 departuresite)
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
                    command.CommandText = "[TransportTrackingV2].[GetDetailTrackingMobilIN]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSideId", departuresite);
                    command.Parameters.AddWithValue("@InboundId", InboundId);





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


        internal DataTable GetDetailFotoTrackingMobilDCIN(string _conString, string InboundId, Int32 departuresite)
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
                    command.CommandText = "[TransportTrackingV2].[GetTransportTrackingFileIN]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@SideId", departuresite);
                    command.Parameters.AddWithValue("@InboundId", InboundId);
                   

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


        internal DataTable GetDetailTrackingMobilDC(string _conString, string InboundId, Int32 departuresite)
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
                    command.CommandText = "[TransportTrackingV2].[GetDetailTrackingMobilOUT]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@FromSideId", departuresite);
                    command.Parameters.AddWithValue("@OutbondId", InboundId);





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


        internal DataTable GetDetailFotoTrackingMobilDCOUT(string _conString, string OutbondId, Int32 departuresite)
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
                    command.CommandText = "[TransportTrackingV2].[GetTransportTrackingFileOUT]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@SideId", departuresite);
                    command.Parameters.AddWithValue("@OutbondId", OutbondId);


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
        internal DataTable GetDataReportMobilDC(string _conString, string tanggalAwal, string tanggalAkhir, Int32 toSideId)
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
                    command.CommandText = "[TransportTrackingV2].[GetReportTransportTracking]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    command.Parameters.AddWithValue("@DepartureSite", toSideId);

                    command.Parameters.AddWithValue("@TanggalAwal", tanggalAwal);
                    command.Parameters.AddWithValue("@TanggalAkhir", tanggalAkhir);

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
