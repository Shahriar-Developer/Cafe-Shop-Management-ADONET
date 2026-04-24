using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProject 
{
 
    public class DBHelper
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["DbCon"].ConnectionString;

        
        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        conn.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                string paramInfo = parameters != null ? string.Join(", ", parameters.Select(p => $"{p.ParameterName}={p.Value}")) : "None";
                throw new Exception($"SQL Error: {sqlEx.Number} - {sqlEx.Message}. Query: {query}. Parameters: {paramInfo}", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception($"Database Error: {ex.Message}. Query: {query}", ex);
            }
        }

        public static object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        return result ?? DBNull.Value;
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                string paramInfo = parameters != null ? string.Join(", ", parameters.Select(p => $"{p.ParameterName}={p.Value}")) : "None";
                throw new Exception($"SQL Error: {sqlEx.Number} - {sqlEx.Message}. Query: {query}. Parameters: {paramInfo}", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception($"Database Error: {ex.Message}. Query: {query}", ex);
            }
        }

       
        public static DataTable ExecuteDataTable(string query, SqlParameter[] parameters = null)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                string paramInfo = parameters != null ? string.Join(", ", parameters.Select(p => $"{p.ParameterName}={p.Value}")) : "None";
                throw new Exception($"SQL Error: {sqlEx.Number} - {sqlEx.Message}. Query: {query}. Parameters: {paramInfo}", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception($"Database Error: {ex.Message}. Query: {query}", ex);
            }
        }


        public static DataSet ExecuteMultipleResultSets(string query, SqlParameter[] parameters = null)
        {
            DataSet ds = new DataSet();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.CommandTimeout = 30; 
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            int tableIndex = 0;

                    
                            DataTable dt1 = new DataTable($"ResultSet{tableIndex}");
                            dt1.Load(reader);
                            ds.Tables.Add(dt1);
                            tableIndex++;

          
                            while (reader.NextResult())
                            {
                                DataTable dtNext = new DataTable($"ResultSet{tableIndex}");
                                dtNext.Load(reader);
                                ds.Tables.Add(dtNext);
                                tableIndex++;
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                string paramInfo = parameters != null ? string.Join(", ", parameters.Select(p => $"{p.ParameterName}={p.Value}")) : "None";
                throw new Exception($"SQL Error: {sqlEx.Number} - {sqlEx.Message}. Query: {query}. Parameters: {paramInfo}", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception($"Database Error in ExecuteMultipleResultSets: {ex.Message}. Query: {query}", ex);
            }

            return ds;
        }

     
        public static string GetConnectionString()
        {
            return connectionString;
        }

   
        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
