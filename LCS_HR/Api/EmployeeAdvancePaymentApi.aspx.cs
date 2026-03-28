using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Api_EmployeeadvancePaymentApi : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.HttpMethod == "POST")
        {
            string jsonString;
            using (var reader = new StreamReader(Request.InputStream))
            {
                jsonString = reader.ReadToEnd();
            }

            JavaScriptSerializer js = new JavaScriptSerializer();
            js.MaxJsonLength = int.MaxValue;

            List<EmployeeAdvancePaymentModel> data = js.Deserialize<List<EmployeeAdvancePaymentModel>>(jsonString);

            bool allSuccess = true;

            foreach (var record in data)
            {
                bool success = InsertEmployeeAdvncePaymentRecord(record);
                if (!success) allSuccess = false;
            }


            Response.ContentType = "application/json";
            Response.Write("{\"message\": \"" + (allSuccess ? "All Inserted Successfully" : "Some Records Failed") + "\"}");
        }

    }

    private bool InsertEmployeeAdvncePaymentRecord(EmployeeAdvancePaymentModel data)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {


                //           string Checking_old_EmployeeNumber = @"Select Emp_No from hr_advance_salary where Month = @month and Year=@year limit 1";
                //           List<MySqlParameter> param = new List<MySqlParameter> {

                //new MySqlParameter("@month",data.Month),
                //new MySqlParameter("@Year",data.Year)
                //  };

                //           object Result1 = DAL.ExecuteScalar(con, CommandType.Text, Checking_old_EmployeeNumber, param.ToArray());



                //               if (Result1 != null)
                //               {
                //                   Response.Write($"{{\"message\": \"Employee {data.Emp_No} already exists in the same month.\"}}");
                //                   return false;
                //               }






                string code = LCS.BulkUploadGetID("hr_advance_salary", "Code");

                string insertQuery = @"
                INSERT INTO hr_advance_salary
                (
                    Code, Emp_No, Year, Month, Amount, Status,
                    CreatedBy, Created_Date, UpdatedBy, Updated_Date,
                    ApprovedBy, ApprovedDate, lPrintDate
                )
                VALUES
                (
                    @Code, @Emp_No, @Year, @Month, @Amount, @Status,
                    @CreatedBy, @Created_Date, @UpdatedBy, @Updated_Date,
                    @ApprovedBy, @ApprovedDate, @PrintDate1
                )";

                List<MySqlParameter> parameters = new List<MySqlParameter>
            {
                new MySqlParameter("@Code", code),
                new MySqlParameter("@Emp_No", data.Emp_No),
                new MySqlParameter("@Year", data.Year),
                new MySqlParameter("@Month", data.Month),
                new MySqlParameter("@Amount", data.Amount),
                new MySqlParameter("@Status", data.Status),
                new MySqlParameter("@CreatedBy", data.CreatedBy),
                new MySqlParameter("@Created_Date", data.Created_Date),
                new MySqlParameter("@UpdatedBy", data.UpdatedBy),
                new MySqlParameter("@Updated_Date", data.Updated_Date),
                new MySqlParameter("@ApprovedBy", data.ApprovedBy),
                new MySqlParameter("@ApprovedDate", data.ApprovedDate),
                new MySqlParameter("@PrintDate1", data.PrintDate1)
            };

                int result = DAL.ExecuteNonQuery(con, CommandType.Text, insertQuery, parameters.ToArray());

                if (result <= 0)
                {
                    throw new Exception($"Invalid Data : {data.Emp_No}. Some Parameters are Missing ");
                }
                return true;
            }

        }
        catch (MySqlException ex)
        {
            ErrorLogger.LogError(ex);
            return false;

        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);

            return false;
        }
    }




    //protected void message(string msg, bool error)
    //{
    //    string color = "";
    //    if (error)
    //    {
    //        color = "error";
    //        pnlmessage.InnerHtml = "<div class='" + color + "'><div class='message-box-wrap'><strong>Error! </strong>" + msg + "</div></div>";
    //    }
    //    else
    //    {
    //        color = "success";
    //        pnlmessage.InnerHtml = "<div class='" + color + "'><div class='message-box-wrap'><strong>Success! </strong>" + msg + "</div></div>";
    //    }
    //    pnlmessage.Visible = true;
    //}



    public class EmployeeAdvancePaymentModel
    {
        public string Emp_No { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public string CreatedBy { get; set; }
        public DateTime Created_Date { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime Updated_Date { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime ApprovedDate { get; set; }
        public DateTime PrintDate1 { get; set; }
    }


}