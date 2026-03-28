using System;
using System.Data;
using System.IO;
using Newtonsoft.Json;
using MySql.Data.MySqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web;

public partial class Api_InsertEmployeeLoanRequest : Page
{
    public class LoanRequest
    {
        public string LR_No { get; set; }
        public string Emp_No { get; set; }
        public string LoanCode { get; set; }
        public DateTime RequestDate { get; set; }
        public string Reason { get; set; }
        public decimal RequestAmount { get; set; }
        public int RequestInstallments { get; set; }
        public string AppAuth_PersonName { get; set; }
        public DateTime StartDate { get; set; }
        public string Status { get; set; }
        public string CreatedBy { get; set; }
        public DateTime Created_Date { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime Updated_Date { get; set; }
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
                LoanRequest data = JsonConvert.DeserializeObject<LoanRequest>(jsonString);
                bool isSuccess = InsertOrUpdateLoanRequest(data);

                Response.ContentType = "application/json";

                if (isSuccess)
                {
                    Response.Write("{\"success\": true, \"message\": \"Loan request processed successfully.\"}");
                }
                // else block not required since errors are already handled inside InsertOrUpdateLoanRequest
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                Response.Write("{\"success\": false, \"error\": \"" + ex.Message.Replace("\"", "'") + "\"}");
            }
        }
    }

    private bool InsertOrUpdateLoanRequest(LoanRequest data)
    {
        string connStr = ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString;

        try
        {
            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                con.Open();

                using (MySqlCommand cmd = new MySqlCommand("Sp_InsertOrUpdate_EmployeeLoanRequest", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("p_LR_No", data.LR_No);
                    cmd.Parameters.AddWithValue("p_Emp_No", data.Emp_No);
                    cmd.Parameters.AddWithValue("p_LoanCode", data.LoanCode);
                    cmd.Parameters.AddWithValue("p_RequestDate", data.RequestDate);
                    cmd.Parameters.AddWithValue("p_Reason", data.Reason);
                    cmd.Parameters.AddWithValue("p_RequestAmount", data.RequestAmount);
                    cmd.Parameters.AddWithValue("p_RequestInstallments", data.RequestInstallments);
                    cmd.Parameters.AddWithValue("p_AppAuth_PersonName", data.AppAuth_PersonName);
                    cmd.Parameters.AddWithValue("p_StartDate", data.StartDate);
                    cmd.Parameters.AddWithValue("p_Status", data.Status);
                    cmd.Parameters.AddWithValue("p_CreatedBy", data.CreatedBy);
                    cmd.Parameters.AddWithValue("p_Created_Date", data.Created_Date);
                    cmd.Parameters.AddWithValue("p_UpdatedBy", data.UpdatedBy);
                    cmd.Parameters.AddWithValue("p_Updated_Date", data.Updated_Date);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }
        }
        catch (Exception ex)
        {
            // Log the exception or handle as needed
            HttpContext.Current.Response.StatusCode = 500;
            HttpContext.Current.Response.ContentType = "application/json";
            HttpContext.Current.Response.Write("{\"success\": false, \"error\": \"" + ex.Message.Replace("\"", "'") + "\"}");
            return false;
        }
    }

}
