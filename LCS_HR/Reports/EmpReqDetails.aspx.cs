using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Globalization;
using System.Text;
using System.Web.Services;




public partial class EmpReqDetails : Page
{


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Voice of Employee Report";
        DataRow dr = LCS.checkrights("004", "001", "003");page_id = "004001003";
        if (dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();
        }
        else
        {
            Response.Redirect("~/home.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
    #region Common Function


    protected void message(string msg, bool error)
    {
        string color = "";
        if (error)
        {
            color = "error";
            pnlmessage.InnerHtml = "<div class='" + color + "'><div class='message-box-wrap'><strong>Error! </strong>" + msg + "</div></div>";
        }
        else
        {
            color = "success";
            pnlmessage.InnerHtml = "<div class='" + color + "'><div class='message-box-wrap'><strong>Success! </strong>" + msg + "</div></div>";
        }
        pnlmessage.Visible = true;
    }
    protected void buttonscheck()
    {
        btnUpload.Enabled = false;
        btnupdate.Enabled = false;
        btndelete.Enabled = false;
        if (StateHelper.Insert == "1")
        {
            btnUpload.Enabled = true;
        }
    }

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {

                    GetData();
                    buttonscheck();

                }
                else
                {

                    if (Request[txtRequestDateFrom.UniqueID] != null)
                    {
                        if (Request[txtRequestDateFrom.UniqueID].Length > 0)
                        {
                            txtRequestDateFrom.Text = Request[txtRequestDateFrom.UniqueID];
                            _requestDateFrom.SelectedDate = DateTime.Parse(Request[txtRequestDateFrom.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
                        }
                    }

                    if (Request[txtRequestDateTo.UniqueID] != null)
                    {
                        if (Request[txtRequestDateTo.UniqueID].Length > 0)
                        {
                            txtRequestDateTo.Text = Request[txtRequestDateTo.UniqueID];
                            _requestDateTo.SelectedDate = DateTime.Parse(Request[txtRequestDateTo.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
                        }
                    }
                }

            }
            catch (ArgumentException ex)
            {

                message(ex.Message, true);
            }
            catch (MySqlException ex)
            {
                ErrorLogger.LogError(ex);
                message("Database Error", true);
            }
            catch (Exception ex)
            {
                ErrorLogger.LogError(ex);
                message("Unknown Error", true);
            }
        }
        else
        {
            string redirectPath = LCS.GetRedirectUrl("~/login.aspx", Request);
            Session.Abandon();
            Response.Redirect(redirectPath, true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }





    private void GetData()
    {
        _requestDateFrom.SelectedDate = StateHelper.workingdate;
        _requestDateTo.SelectedDate = StateHelper.workingdate;
        cbRequestDate.Checked = false;
        txtRequestDateFrom.Enabled = false;
        txtRequestDateTo.Enabled = false;

        cbEmpID.Checked = false;
        txtEmployeeDescription.Enabled = false;



    }


    private bool CheckEmpExists(MySqlConnection con)
    {
        bool flag = false;

        var isEmployeeExists = LCS.Exists(new List<Tuple<string, string>>(){       
            Tuple.Create<string,string>("hr_employeepersonaldetail","Emp_No=@Emp_No")            
            }, con, new MySqlParameter[] { new MySqlParameter("@Emp_No", Request[txtEmployeeCode.UniqueID].Trim())           
            });

        if (isEmployeeExists.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
        {

            flag = false;
            throw new ArgumentException("Employee does not exists in database!");
        }
        else
        {
            flag = true;
        }


        return flag;
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {

            string criteria = "''";
            StringBuilder sqlQuery = new StringBuilder();
            sqlQuery.Append(@"
 SELECT 
    empReq.`Request_No`,
    empDet.EMP_NO,
    empDet.`NAME`,
    empReq.`Request_Date`,
    (CASE empReq.`IssueType`
        WHEN 'A' THEN 'Administration'
        WHEN 'C' THEN 'Commission'
        WHEN 'S' THEN 'Salary'
        WHEN 'OT' THEN 'Overtime'
        WHEN 'RL' THEN 'Regarding Late'
        WHEN 'M' THEN 'Management'
        WHEN 'V' THEN 'Violence'
        WHEN 'T' THEN 'Theft'
        WHEN 'H' THEN 'Harassment'
        WHEN 'D' THEN 'Discrimination'
        WHEN 'O' THEN 'Other'
    END) AS IssueType,
    empReq.`ConcernAuth_PersonName`,
    (CASE empReq.`Status`
        WHEN 'I' THEN 'Issued'
        WHEN 'R' THEN 'Resolved'
        WHEN 'C' THEN 'Closed'
    END) AS STATUS
FROM
    `hr_employeerequest` empReq
        INNER JOIN
    `hr_employeepersonaldetail` empDet ON empReq.Emp_No = empDet.EMP_NO
INNER JOIN lcs_user_location lul ON lul.city_code= empDet.P_CITY_CODE
where lul.userid='" + StateHelper.userid + "'");
            List<MySqlParameter> _parameters = new List<MySqlParameter>();
            DataTable _fetchedData = null;
            using (var con = DAL.GetConnection())
            {
                if (cbEmpID.Checked)
                {
                    if (!string.IsNullOrEmpty(Request[txtEmployeeCode.UniqueID]))
                    {
                        var isExists = CheckEmpExists(con);
                        if (isExists)
                        {

                            sqlQuery.Append(" and empDet.EMP_NO=@EMP_NO");
                            _parameters.Add(new MySqlParameter("@EMP_NO", Request[txtEmployeeCode.UniqueID].Trim()));
                        }
                    }
                    else
                    {
                        txtEmployeeDescription.Focus();
                        throw new ArgumentException("Select an employee first.");
                    }
                }
                if (cbRequestDate.Checked)
                {

                    if (_requestDateFrom.SelectedDate > _requestDateTo.SelectedDate)
                    {
                        txtRequestDateFrom.Focus();
                        throw new ArgumentException("From date should be smaller than To date.");
                    }
                    sqlQuery.Append(" and empReq.`Request_Date` between @fromDate and @toDate");
                    _parameters.Add(new MySqlParameter("@fromDate", _requestDateFrom.SelectedDate));
                    _parameters.Add(new MySqlParameter("@toDate", _requestDateTo.SelectedDate));

                    criteria += string.Format("Request Date From \"{0}\" To \"{1}\"", _requestDateFrom.SelectedDate.Value.ToString("dd-MMM-yyyy"), _requestDateTo.SelectedDate.Value.ToString("dd-MMM-yyyy")).ToNewLine();

                }
                if (ddlStatus.SelectedIndex != 0)
                {
                    sqlQuery.Append(" and empReq.`Status`=@Status");
                    _parameters.Add(new MySqlParameter("@Status", ddlStatus.SelectedValue.Trim()));
                    criteria += string.Format("Status : \"{0}\"", ddlStatus.SelectedItem.Text.Trim()).ToNewLine();

                }

                _fetchedData = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());

            }
            if (_fetchedData.Rows.Count == 0)
            {
                throw new ArgumentException("No data found.");
            }

            ReportsClass rptClass = null;
            if (ddlReportType.SelectedIndex == 0)
            {
                rptClass = new ReportsClass(
                        _fetchedData,
                        @"Rpts\empReqDet.rpt",
                        "Employee Request (Detail Report)",
                        "Leopards Courier Service Pvt. Ltd",
                        (Export)ddlExport.SelectedIndex,
                        Response
                        );
            }
            else
            {
                rptClass = new ReportsClass(
                        _fetchedData,
                        @"Rpts\empReqDet-Summary.rpt",
                        "Employee Request (Summary Report)",
                        "Leopards Courier Service Pvt. Ltd",
                        (Export)ddlExport.SelectedIndex,
                        Response
                        );
            }

            if (cbEmpID.Checked)
            {
                /* Supressing controls */
                rptClass.SuppressedControls.Add("lblReportCriteria");
                rptClass.SuppressedControls.Add("txtCriterial");
                rptClass.SuppressedControls.Add("lblCriterialColon");

            }
            else
            {
                criteria += "Employees : All".ToNewLine();
            }

            rptClass.Criteria = criteria;
            rptClass.PrintReport();

        }
        catch (ArgumentException ex)
        {

            message(ex.Message, true);
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred ", true);
        }

    }


    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();

    }


    protected void ddlReportType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlReportType.SelectedIndex != 0)
        {
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Text = "";
            cbEmpID.Checked = false;
        }
    }
    
    
}