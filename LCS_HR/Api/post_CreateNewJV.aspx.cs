using MySql.Data.MySqlClient;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;

public partial class Api_post_CreateNewJV : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.HttpMethod == "GET")
        {
            return;
        }

        if (Request.HttpMethod == "POST")
        {
            try
            {
                string jsonString = new StreamReader(Request.InputStream).ReadToEnd();

                if (string.IsNullOrWhiteSpace(jsonString))
                {
                    Response.StatusCode = 400;
                    Response.Write("{\"error\":\"Empty request body.\"}");
                    Response.End();
                    return;
                }

                JObject json = JObject.Parse(jsonString);
                JArray empnosArray = (JArray)json["empnos"];

                if (empnosArray == null || empnosArray.Count == 0)
                {
                    Response.StatusCode = 400;
                    Response.Write("{\"error\":\"Invalid or missing 'empnos' array in request body.\"}");
                    Response.End();
                    return;
                }

                List<string> results = new List<string>();

                foreach (var emp in empnosArray)
                {
                    string empno = emp.ToString();
                    string result = ExecuteCreateNewJV(empno);
                    results.Add("{\"empno\":\"" + empno + "\", \"status\":\"" + result + "\"}");
                }

                Response.ContentType = "application/json";
                Response.Write("[" + string.Join(",", results) + "]");
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                Response.StatusCode = 400;
                Response.Write("{\"error\":\"Invalid JSON format. " + ex.Message + "\"}");
                Response.End();
            }
        }
        else
        {
            Response.StatusCode = 405;
            Response.Write("{\"error\":\"Only POST method is allowed.\"}");
            Response.End();
        }
    }

    private string ExecuteCreateNewJV(string empno)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                using (var cmd = new MySqlCommand("lcs_finance.CreateNewJV", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@empno", empno);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return reader["result"].ToString();
                        }
                    }
                }
            }

            return "No result returned.";
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }
}
