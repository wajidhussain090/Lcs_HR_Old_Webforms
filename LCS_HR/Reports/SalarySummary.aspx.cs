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
using AjaxControlToolkit;
using Telerik.Web.UI;




public partial class SalarySummary: Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Salary Summary Report";


        DataRow dr = LCS.checkrights("004", "002", "003"); page_id = "004002003";
        if(dr != null)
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
        if(error)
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
        btnExport.Enabled = true;
        btnReset.Enabled = true;
        //if(StateHelper.Insert == "1")
        //{
        //    btnExport.Enabled = true;
        //}
        //if(StateHelper.View == "1")
        //{
        //    btnExport.Enabled = true;
        //}
    }

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {

        if(Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {
                if(!IsPostBack)
                {

                    GetData();
                    buttonscheck();

                }


            }
            catch(ArgumentException ex)
            {

                message(ex.Message, true);
            }
            catch(MySqlException ex)
            {
                ErrorLogger.LogError(ex);
                message("Database Error", true);
            }
            catch(Exception ex)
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

        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        BindParentDept();


    }



    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {


            string criteria = "''";
            StringBuilder sqlQuery = new StringBuilder();

            sqlQuery.Append(@"SELECT
DISTINCT perDet.emp_no,
GetEmpCode(perDet.emp_no)empCode,
perDet.Name,
salHdr.NetPay,
salHdr.CashPayment,
salHdr.Payment_Mode
FROM hr_salaryprocessed_hdr salHdr
INNER JOIN hr_employeepersonaldetail perDet
ON salHdr.emp_no = perDet.emp_no
INNER JOIN hr_subdepartment dept
ON salHdr.dept = dept.`SDID`
INNER JOIN lcs_user_location lul ON perDet.P_CITY_CODE=lul.city_code
WHERE perDet.`IsExecutive` = @exec And salHdr.SalaryMonth =@month AND salHdr.SalaryYear =@year ");
            List<MySqlParameter> _params = new List<MySqlParameter>()
            {
                new MySqlParameter("@year",ddlYear.SelectedValue),
                new MySqlParameter("@month",ddlMonth.SelectedValue),
                new MySqlParameter("@exec",StateHelper.user_role == "023" ? "1" : "0")
            };


            _params.Add(new MySqlParameter("@cityCode", dropDownCity.SelectedValue));
            sqlQuery.Append(" and perDet.P_CITY_CODE=@cityCode");
            criteria += string.Format("City : {0}", dropDownCity.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();

            if(ddlPaymentMode.SelectedValue != "00")
            {
                _params.Add(new MySqlParameter("@paymentMode", ddlPaymentMode.SelectedValue));
                sqlQuery.Append(" and salHdr.Payment_Mode=@paymentMode");
                
                criteria += string.Format("Payment Mode : {0}", ddlPaymentMode.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();

            }
            else
            {
                
                criteria += string.Format("Payment Mode : {0}", "All".ToDQuote()).ToNewLine();

            }

            if(!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue!="0")
            {
                _params.Add(new MySqlParameter("@pdid",ddlPDept.SelectedValue.Trim()));
                 sqlQuery.Append(@" AND dept.`ParentID`=@pdid");
                criteria += string.Format("Department : {0}", ddlPDept.SelectedItem.Text.ToDQuote()).ToNewLine();
            }
            else
            {
                criteria += string.Format("Department : {0}", "All Department".ToDQuote()).ToNewLine();
            }


            if(ddlDepartments.SelectedValue !="0")
            {
                _params.Add(new MySqlParameter("@deptId", ddlDepartments.SelectedValue.Trim()));
                sqlQuery.Append(@" and salHdr.dept=@deptId");
                criteria += string.Format("Sub Department : {0}", ddlDepartments.SelectedItem.Text.ToDQuote()).ToNewLine();

            }
            else
            {
                criteria += string.Format("Sub Department : {0}", "All Sub Department".ToDQuote()).ToNewLine();
            }




            DataTable _fetchedData = null;
            using(var con = DAL.GetConnection())
            {


                _fetchedData = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery.ToString(), _params.ToArray());

            }
            if(_fetchedData.Rows.Count == 0)
            {
                throw new ArgumentException("No data found.");
            }


            if(ddlExport.SelectedValue!="1")
            {
                ReportsClass rptClass = null;

                rptClass = new ReportsClass(
                        _fetchedData,
                        @"Rpts\SalarySummary.rpt",
                string.Format("Employee Salary Summary Report ({0},{1})", ddlMonth.SelectedItem.Text, ddlYear.SelectedItem.Text),
                        "Leopards Courier Service Pvt. Ltd",
                        (Export)ddlExport.SelectedIndex,
                        Response
                        );

                rptClass.Criteria = criteria;
                rptClass.PrintReport();
                ResetPage();
            }
            else
            {
                LCS.ExportToExcel(_fetchedData, Response, "Salary Summary", Context, "payment_mode","",100,6);
              //  ExcelExport _export = new ExcelExport()
              //  {
              //      EnableGrouping = true,
              //      GroupingColumnName = "payment_mode",
              //      GroupingColumnPrefix = "Payment Mode : "
              //  };
              //  _export.ExportToZiplHttpResponse(_fetchedData, Response, Context);
            }

        }
        catch(ArgumentException ex)
        {

            message(ex.Message, true);
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred ", true);
        }

    }


    private void ResetPage()
    {

    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {




            StringBuilder sqlQuery = new StringBuilder();
            List<MySqlParameter> _params = new List<MySqlParameter>()
            {


            };

            _params.Add(new MySqlParameter("@deptid", ddlDepartments.SelectedValue.Trim()));

            DataTable _fetchedData = null;
            using(var con = DAL.GetConnection())
            {


                _fetchedData = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery.ToString(), _params.ToArray());

            }
            if(_fetchedData.Rows.Count == 0)
            {
                throw new ArgumentException("No data found.");
            }

        }
        catch(ArgumentException ex)
        {

            message(ex.Message, true);
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred ", true);
        }

    }



    protected void Button1_Click(object sender, EventArgs e)
    {
        var city = dropDownCity.SelectedValue;
        var department = ddlDepartments.SelectedValue;

        if(!string.IsNullOrEmpty(department))
        {
            ddlDepartments.ClearSelection();
            ddlDepartments.Items.Clear();
            ddlDepartments.Items.Add(new ListItem("MY Department", "00"));
            ddlDepartments.DataBind();
        //    cddDdlDepartments.SelectedValue = "00";
            btnupdate_Click(null, null);

        }
        else if(!string.IsNullOrEmpty(city))
        {
            dropDownCity.ClearSelection();
            dropDownCity.Items.Clear();
            dropDownCity.Items.Add(new ListItem("MY Department", "00"));
            dropDownCity.DataBind();
            cddDdlCity.SelectedValue = "00";
            btnupdate_Click(null, null);
        }


    }
    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            var ParentDeptList = DAL.ExecuteDataTable(con, CommandType.Text, " SELECT PDID, PDName FROM hr_parentdepartment ");

            DataRow row = ParentDeptList.NewRow();

            row[1] = "All";
            row[0] = "0";
            ParentDeptList.Rows.InsertAt(row, 0);

            ddlPDept.DataTextField = "PDName";
            ddlPDept.DataValueField = "PDID";
            ddlPDept.DataSource = ParentDeptList;
            ddlPDept.DataBind();


        }
    }
    private void BindSubDept()
    {
        using (var con = DAL.GetConnection())
        {

            var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(ddlPDept.SelectedValue.Trim()), true);


            ddlDepartments.DataTextField = "FullName";
            ddlDepartments.DataValueField = "SDID";
            ddlDepartments.DataSource = SubDeptList;
            ddlDepartments.DataBind();


        }
    }
    protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(int.Parse(ddlYear.SelectedValue.Trim()) < StateHelper.workingdate.Year)
        {
            LCS.BindMonthDropDown(ddlMonth);
        }
        else
        {
            LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        }
        btnExport.Enabled = StateHelper.user_role == "021" ? false : true;
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {

    }

    protected void ddlPDept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}