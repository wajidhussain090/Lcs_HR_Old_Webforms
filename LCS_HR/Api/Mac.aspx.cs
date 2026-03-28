using System;
using System.Data;
using System.IO;
using Newtonsoft.Json;
using MySql.Data.MySqlClient;
using System.Web.UI;

public partial class Api_Mac : Page
{
    public class Mac
    {
   

        // Additional fields for MAC info
        public string SystemUsername { get; set; }
        public string MacAddress { get; set; }
        public string InterfaceType { get; set; }
        public string UniqueKey { get; set; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.HttpMethod == "POST")
        {
            string jsonString;
            using (var reader = new StreamReader(Request.InputStream))
            {
                jsonString = reader.ReadToEnd();
            }

            try
            {
                Mac data = JsonConvert.DeserializeObject<Mac>(jsonString);

                // Pass extracted data to UpdateMac
                UpdateMac(data.SystemUsername, data.MacAddress, data.InterfaceType, data.UniqueKey);

                Response.ContentType = "application/json";
                Response.Write("{\"success\": true, \"message\": \" processed successfully.\"}");
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                Response.ContentType = "application/json";
                Response.Write("{\"success\": false, \"error\": \"" + ex.Message.Replace("\"", "'") + "\"}");
            }
        }
    }

    public void UpdateMac(string username, string macAddress, string interfaceType, string uniqueKey)
    {
        string connectionString = "server=94.74.92.97;database=ecom_stage_main_db;uid=hamza_khan;pwd=hamza@123*;Port=3313;Allow User Variables=True;SslMode=none;";

        using (var conn = new MySqlConnection(connectionString))
        {
            conn.Open();

            string checkQuery = "SELECT COUNT(*) FROM system_identity_info WHERE mac_address = @mac";
            using (var checkCmd = new MySqlCommand(checkQuery, conn))
            {
                checkCmd.Parameters.AddWithValue("@mac", macAddress);
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count > 0)
                {
                    string updateQuery = @"UPDATE system_identity_info 
                                           SET system_username = @username,
                                               interface_type = @type,
                                               unique_key = @key,
                                               created_at = CURRENT_TIMESTAMP
                                           WHERE mac_address = @mac";

                    using (var updateCmd = new MySqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@username", username);
                        updateCmd.Parameters.AddWithValue("@mac", macAddress);
                        updateCmd.Parameters.AddWithValue("@type", interfaceType);
                        updateCmd.Parameters.AddWithValue("@key", uniqueKey);
                        updateCmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    string insertQuery = @"INSERT INTO system_identity_info 
                                           (system_username, mac_address, interface_type, unique_key)
                                           VALUES (@username, @mac, @type, @key)";

                    using (var insertCmd = new MySqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@username", username);
                        insertCmd.Parameters.AddWithValue("@mac", macAddress);
                        insertCmd.Parameters.AddWithValue("@type", interfaceType);
                        insertCmd.Parameters.AddWithValue("@key", uniqueKey);
                        insertCmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
