using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;

public partial class EmployeeLoanApproveEdit : Page
{

    //string page_id = "";
    //protected void Page_PreInit(object sender, EventArgs e)
    //{
    //    Label title = (Label)Master.FindControl("_pageTitle");
    //    title.Text = "Loan Approve Edit";
    //    DataRow dr = LCS.checkrights("003", "004", "001"); page_id = "003004002";
    //    if (dr != null)
    //    {
    //        StateHelper.Insert = dr[0].ToString();
    //        StateHelper.Update = dr[1].ToString();
    //        StateHelper.Delete = dr[2].ToString();
    //    }
    //    else
    //    {
    //        Response.Redirect("~/home.aspx", false);
    //        Context.ApplicationInstance.CompleteRequest();
    //    }
    //}
    //protected void Page_Load(object sender, EventArgs e)
    //{
    //    if (!IsPostBack)
    //    {
    //        Editmode.Value = "0";
    //        LoadLoanDetails();
    //    }
    //}

    //private void LoadLoanDetails()
    //{
    //    string loanCode = Request.QueryString["LR_No"];
    //    if (!string.IsNullOrWhiteSpace(loanCode))
    //    {
    //        using (var con = DAL.GetConnection())
    //        {
    //            var dt = DAL.ExecuteDataTable(con, CommandType.Text,
    //                "SELECT * FROM hr_employeeloanrequest WHERE LR_No = @LR_No",
    //                new MySqlParameter("@LR_No", loanCode));

    //            if (dt.Rows.Count > 0)
    //            {
    //                var row = dt.Rows[0];
    //                txtCode.Text = row["LR_No"].ToString();
    //                txtEmployeeDescription.Text = row["Emp_No"].ToString();
    //                txtEmployeeCode.Text = row["Emp_No"].ToString();
    //                txtLoanDescription.Text = row["LoanCode"].ToString();
    //                txtLoanCode.Text = row["LoanCode"].ToString();

    //                txtRequestDate.Text = GetDateString(row["RequestDate"]);
    //                txtStartDate.Text = GetDateString(row["StartDate"]);
    //                txtReason.Text = row["Reason"].ToString();
    //                txtInstallments.Text = row["RequestInstallments"].ToString();
    //                txtAmount.Text = row["RequestAmount"].ToString();
    //                txtAuthoriazor.Text = row["AppAuth_PersonName"].ToString();
    //            }
    //            else
    //            {
    //                message("Loan details not found.", true);
    //            }
    //        }
    //    }
    //    else
    //    {
    //        message("Invalid Loan Code.", true);
    //    }
    //}

    //protected void btnupdate_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        using (var con = DAL.GetConnection())
    //        {
    //            DAL.ExecuteNonQuery(con, CommandType.Text, @"
    //                UPDATE hr_employeeloanrequest
    //                SET Emp_No = @Emp_No, LoanCode = @LoanCode, RequestDate = @RequestDate,
    //                    Reason = @Reason, RequestAmount = @RequestAmount, RequestInstallments = @RequestInstallments,
    //                    AppAuth_PersonName = @AppAuth_PersonName, StartDate = @StartDate
    //                WHERE LR_No = @LR_No",
    //                new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()),
    //                new MySqlParameter("@LoanCode", txtLoanCode.Text.Trim()),
    //                new MySqlParameter("@RequestDate", ParseDate(txtRequestDate.Text)),
    //                new MySqlParameter("@Reason", txtReason.Text.Trim()),
    //                new MySqlParameter("@RequestAmount", ParseDecimal(txtAmount.Text)),
    //                new MySqlParameter("@RequestInstallments", ParseInt(txtInstallments.Text)),
    //                new MySqlParameter("@AppAuth_PersonName", txtAuthoriazor.Text.Trim()),
    //                new MySqlParameter("@StartDate", ParseDate(txtStartDate.Text)),
    //                new MySqlParameter("@LR_No", txtCode.Text.Trim())
    //            );

    //            message("Updated successfully!", false);
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        ErrorLogger.LogError(ex);
    //        message("Error updating data: " + ex.Message, true);
    //    }
    //}

    //private string GetDateString(object dbValue)
    //{
    //    if (dbValue == DBNull.Value) return "";
    //    DateTime dt;
    //    if (DateTime.TryParse(dbValue.ToString(), out dt))
    //        return dt.ToString("yyyy-MM-dd");
    //    return "";
    //}

    //private DateTime ParseDate(string input)
    //{
    //    DateTime dt;
    //    if (DateTime.TryParse(input, out dt))
    //        return dt;
    //    return DateTime.Now; // fallback
    //}

    //private decimal ParseDecimal(string input)
    //{
    //    decimal val;
    //    if (decimal.TryParse(input, out val))
    //        return val;
    //    return 0;
    //}

    //private int ParseInt(string input)
    //{
    //    int val;
    //    if (int.TryParse(input, out val))
    //        return val;
    //    return 0;
    //}

    //private void message(string text, bool isError)
    //{
    //    ScriptManager.RegisterStartupScript(this, GetType(), "msg",
    //        $"alert('{text}');", true);
    //}


    string page_id = "";
    int userId = 0;

    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Loan Approve Edit";
        DataRow dr = LCS.checkrights("003", "004", "005");
        page_id = "003004002";

        if (dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();


            userId = int.Parse(StateHelper.userid);
        }
        else
        {
            Response.Redirect("~/home.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Editmode.Value = "0";
            LoadLoanDetails();
        }
    }

    private void LoadLoanDetails()
    {
        string loanCode = Request.QueryString["LR_No"];
        if (!string.IsNullOrWhiteSpace(loanCode))
        {
            using (var con = DAL.GetConnection())
            {
                var dt = DAL.ExecuteDataTable(con, CommandType.Text,
                    "SELECT * FROM hr_employeeloanrequest WHERE LR_No = @LR_No",
                    new MySqlParameter("@LR_No", loanCode));

                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    txtCode.Text = row["LR_No"].ToString();
                    txtEmployeeDescription.Text = row["Emp_No"].ToString();
                    txtEmployeeCode.Text = row["Emp_No"].ToString();
                    txtLoanDescription.Text = row["LoanCode"].ToString();
                    txtLoanCode.Text = row["LoanCode"].ToString();

                    txtRequestDate.Text = GetDateString(row["RequestDate"]);
                    txtStartDate.Text = GetDateString(row["StartDate"]);
                    txtReason.Text = row["Reason"].ToString();
                    txtInstallments.Text = row["RequestInstallments"].ToString();
                    txtAmount.Text = row["RequestAmount"].ToString();
                    txtAuthoriazor.Text = row["AppAuth_PersonName"].ToString();

                    // Load new fields
                    txtHRAmount.Text = row["HRAmount"].ToString();
                    txtHRInstallments.Text = row["HRInstallments"].ToString();
                    txtHRComments.Text = row["HRComments"].ToString();
                    ddlHRRecom.SelectedValue = row["HRRecom"].ToString();
                    txtCEOAmount.Text = row["RequestAmount"].ToString();
                    txtCEOInstallments.Text = row["RequestInstallments"].ToString();
                    ddlCEOApproval.Text = row["Status"].ToString();

                    // Show/hide panels
                    if (userId == 191)
                    {
                        txtHRAmount.Enabled = false;
                        txtHRInstallments.Enabled = false;
                        txtHRComments.Enabled = false;
                        ddlHRRecom.Enabled = false;
                        HRPanel.Visible = true;
                        CEOPanel.Visible = true;
                    }
                    else if (userId == 195)
                    {
                        HRPanel.Visible = true;
                        CEOPanel.Visible = false;
                    }
                    else
                    {
                        HRPanel.Visible = false;
                        CEOPanel.Visible = false;
                    }
                }
                else
                {
                    message("Loan details not found.", true);
                }
            }
        }
        else
        {
            message("Invalid Loan Code.", true);
        }
    }

    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                DAL.ExecuteNonQuery(con, CommandType.Text, @"
                UPDATE hr_employeeloanrequest
                SET Emp_No = @Emp_No, LoanCode = @LoanCode, RequestDate = @RequestDate,
                    Reason = @Reason, RequestAmount = @RequestAmount, RequestInstallments = @RequestInstallments,
                    AppAuth_PersonName = @AppAuth_PersonName, StartDate = @StartDate,
                    HRAmount = @HRAmount, HRInstallments = @HRInstallments, HRComments = @HRComments, HRRecom = @HRRecom,
                    CEOAmount = @CEOAmount, CEOInstallments = @CEOInstallments, Status = @Status
                WHERE LR_No = @LR_No",
                    new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()),
                    new MySqlParameter("@LoanCode", txtLoanCode.Text.Trim()),
                    new MySqlParameter("@RequestDate", ParseDate(txtRequestDate.Text)),
                    new MySqlParameter("@Reason", txtReason.Text.Trim()),
                    new MySqlParameter("@RequestAmount", ParseDecimal(txtAmount.Text)),
                    new MySqlParameter("@RequestInstallments", ParseInt(txtInstallments.Text)),
                    new MySqlParameter("@AppAuth_PersonName", txtAuthoriazor.Text.Trim()),
                    new MySqlParameter("@StartDate", ParseDate(txtStartDate.Text)),
                    new MySqlParameter("@HRAmount", ParseDecimal(txtHRAmount.Text)),
                    new MySqlParameter("@HRInstallments", ParseInt(txtHRInstallments.Text)),
                    new MySqlParameter("@HRComments", txtHRComments.Text.Trim()),
                    new MySqlParameter("@HRRecom", ddlHRRecom.SelectedValue),
                    new MySqlParameter("@CEOAmount", ParseDecimal(txtCEOAmount.Text)),
                    new MySqlParameter("@CEOInstallments", ParseInt(txtCEOInstallments.Text)),
                    new MySqlParameter("@Status", ddlCEOApproval.Text.Trim()),
                    new MySqlParameter("@LR_No", txtCode.Text.Trim())
                );

                message("Updated successfully!", false);
                //Response.Redirect("~/transaction/EmployeeLoanApprove.aspx");
                Response.Redirect("~/transaction/EmployeeLoanApprove.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error updating data: " + ex.Message, true);
        }
    }

    private string GetDateString(object dbValue)
    {
        if (dbValue == DBNull.Value) return "";
        DateTime dt;
        if (DateTime.TryParse(dbValue.ToString(), out dt))
            return dt.ToString("yyyy-MM-dd");
        return "";
    }

    private DateTime ParseDate(string input)
    {
        DateTime dt;
        if (DateTime.TryParse(input, out dt))
            return dt;
        return DateTime.Now; // fallback
    }

    private decimal ParseDecimal(string input)
    {
        decimal val;
        if (decimal.TryParse(input, out val))
            return val;
        return 0;
    }

    private int ParseInt(string input)
    {
        int val;
        if (int.TryParse(input, out val))
            return val;
        return 0;
    }

    private void message(string text, bool isError)
    {
        ScriptManager.RegisterStartupScript(this, GetType(), "msg",
            $"alert('{text}');", true);
    }


}