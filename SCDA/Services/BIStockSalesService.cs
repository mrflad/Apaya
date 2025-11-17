using Microsoft.Data.SqlClient;
using System.Data;
using SCDA.Models.DbModel;
using SCDA.Models.BIStockSales;
using System.Reflection;

namespace SCDA.Services
{
    public class BIStockSalesService
    {
        private static object _lockObject = new object();

        #region Utility
        internal string Base64Decode(string base64EncodedData)
        {
            lock (_lockObject)
            {
                var base64EncodedBytes = Convert.FromBase64String(base64EncodedData);
                return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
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

        #endregion
        #region Get
        internal DataTable GetBIStockSalesData(string _conString, BIStockSalesData BIStockSalesData, int RowsOfPage)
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
                    command.CommandText = "[dbo].[BIStockSalesGetData]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    command.Parameters.AddWithValue("@PageNumber", BIStockSalesData.PageNumber);
                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", BIStockSalesData.Condition);
                    command.Parameters.AddWithValue("@PeriodStart", BIStockSalesData.PeriodStart);
                    command.Parameters.AddWithValue("@PeriodEnd", BIStockSalesData.PeriodEnd);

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

        internal DataTable GetBIStockSalesDataTotalRow(string _conString, BIStockSalesData BIStockSalesData, int RowsOfPage)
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
                    command.CommandText = "[dbo].[BIStockSalesGetDataTotalRow]";
                    command.CommandTimeout = 1000;

                    command.Parameters.Clear();

                    command.Parameters.AddWithValue("@RowsOfPage", RowsOfPage);
                    command.Parameters.AddWithValue("@Condition", BIStockSalesData.Condition);
                    command.Parameters.AddWithValue("@PeriodStart", BIStockSalesData.PeriodStart);
                    command.Parameters.AddWithValue("@PeriodEnd", BIStockSalesData.PeriodEnd);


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
        internal DataTable BIStockSalesGetDownload(string _conString, BIStockSalesDownload data)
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
                    command.CommandText = "[dbo].[BIStockSalesGetDownload]";
                    command.CommandTimeout = 1800;

                    command.Parameters.Clear();

                    command.Parameters.AddWithValue("@IdCategory", data.BIStockSalesDownloadData.ItemCategory);
                    command.Parameters.AddWithValue("@PeriodStart", data.BIStockSalesDownloadData.PeriodStart);
                    command.Parameters.AddWithValue("@PeriodEnd", data.BIStockSalesDownloadData.PeriodEnd);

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
        internal DataTable BIStockSalesGetCategory(string _conString, BIStockSalesCategory BIstocksalescategory)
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
                    command.CommandText = "[dbo].[BIStockSalesGetCategory]";
                    command.CommandTimeout = 1000;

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
    }
}