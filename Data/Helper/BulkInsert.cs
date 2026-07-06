using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace WSClient
{
    public class BulkUploaderToDb
    {
        private string connection;
        private Dictionary<string, string> dicMapping;

        public BulkUploaderToDb SetMapping(Dictionary<string,string> mappings)
        {
            dicMapping = mappings;
            return this;
        }

        public BulkUploaderToDb SetConnectionString(string s)
        {
            connection = s;
            return this;
        }

        //public int CommitBatchSize { get; set; }
        private string GetConnectionString() {
            return connection;
        }
        public void BulkInsert(string table_name, DataTable data_table)
        {
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(
                    conn
                ))
                {
                    foreach (var item in dicMapping)
                    {
                        var mapping = new SqlBulkCopyColumnMapping(item.Key, item.Value);
                        sqlBulkCopy.ColumnMappings.Add(mapping);
                    }
                    sqlBulkCopy.DestinationTableName = table_name;
                    conn.Open();
                    try
                    {
                        sqlBulkCopy.WriteToServer(data_table);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex);
                        throw;
                    }
                    finally
                    {
                        conn.Close();
                    }
                    
                }
            }
        }

    }
}
