using System;
using System.Data;
using System.IO;
using Newtonsoft.Json;
using MySql.Data.MySqlClient;
using System.Configuration;
using System.Web.UI;

public partial class Api_InsertEmployeeLoanDisbursed : Page
{
    public class LoanDisbursed
    {
        public string LD_No { get; set; }
        public string LR_No { get; set; }
        public string Emp_No { get; set; }
        public string LoanCode { get; set; }
        public DateTime DisbursedDate { get; set; }
        public string Reason { get; set; }
        public decimal DisbursedAmount { get; set; }
        public int DeductionInstallments { get; set; }
        public string AppAuth_PersonName { get; set; }
        public DateTime DeductionStartDate { get; set; }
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
                LoanDisbursed data = JsonConvert.DeserializeObject<LoanDisbursed>(jsonString);
                InsertOrUpdateLoanRequest(data);

                Response.ContentType = "application/json";
                Response.Write("{\"success\": true, \"message\": \"Loan request processed successfully.\"}");
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                Response.Write("{\"success\": false, \"error\": \"" + ex.Message.Replace("\"", "'") + "\"}");
            }
        }
    }

    private void InsertOrUpdateLoanRequest(LoanDisbursed data)
    {
        string connStr = ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString;

        using (MySqlConnection con = new MySqlConnection(connStr))
        {
            con.Open();

            using (MySqlCommand cmd = new MySqlCommand("Sp_Insert_EmployeeLoanDisbursed", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("p_LD_No", data.LD_No);
                cmd.Parameters.AddWithValue("p_LR_No", data.LR_No);
                cmd.Parameters.AddWithValue("p_Emp_No", data.Emp_No);
                cmd.Parameters.AddWithValue("p_LoanCode", data.LoanCode);
                cmd.Parameters.AddWithValue("p_DisbursedDate", data.DisbursedDate);
                cmd.Parameters.AddWithValue("p_Reason", data.Reason);
                cmd.Parameters.AddWithValue("p_DisbursedAmount", data.DisbursedAmount);
                cmd.Parameters.AddWithValue("p_DeductionInstallments", data.DeductionInstallments);
                cmd.Parameters.AddWithValue("p_DeductionStartDate", data.DeductionStartDate);
                cmd.Parameters.AddWithValue("p_AppAuth_PersonName", data.AppAuth_PersonName);
                cmd.Parameters.AddWithValue("p_CreatedBy", data.CreatedBy);
                cmd.Parameters.AddWithValue("p_Created_Date", data.Created_Date);
                cmd.Parameters.AddWithValue("p_UpdatedBy", data.UpdatedBy);
                cmd.Parameters.AddWithValue("p_Updated_Date", data.Updated_Date);

                cmd.ExecuteNonQuery();
            }
        }
    }
}