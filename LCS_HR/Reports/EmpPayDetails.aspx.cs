using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.IO;
using System.Globalization;
using System.Text;




public partial class EmpPayDetails : Page
{
    

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Pay Details";
        DataRow dr = LCS.checkrights("004", "001", "002"); page_id = "004001002";
        page_id = "003002002";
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
        //btnupdate.Enabled = false;
        //btndelete.Enabled = false;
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
    
    private void BindDepartmentsDropDown()
    {

        var departmentsLists = LCS.GetDepartments(DAL.GetConnection(), true);
        ddlDepartments.DataTextField = "FullName";
        ddlDepartments.DataValueField = "code";
        ddlDepartments.DataSource = departmentsLists;
        ddlDepartments.DataBind();
    }
    private void GetData()
    {
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
      //  BindDepartmentsDropDown();
        BindBussinessUnitCombo();
    }


    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {

            string criteria = "''";
            StringBuilder sqlQuery = new StringBuilder();
            sqlQuery.Append(@"
SELECT
sph.emp_no,
empDet.Name,
sph.Dept,
dep.FullName departName,  
sph.BasicSalary,  
sph.currentsalary,  
sph.OT_Amount,
IFNULL(sph.PT_Amount,0)PT_Amount,
sph.extra_hours_amt,
sph.extra_days_amt,
sph.extra_fuel_amt,
sph.Fuel_Amount,
sph.CommAmount,
sph.Allowances,
sph.GrossPay,
sph.deductions,
sph.Loan,
sph.Advance,
sph.Tax,
sph.Total_Deduction,
sph.NetPay,
sph.CashPayment,
sph.Absent_amt
FROM hr_salaryprocessed_hdr sph
INNER JOIN hr_employeepersonaldetail empDet
ON sph.emp_no = empDet.emp_no
INNER JOIN hr_subdepartment dep
ON sph.Dept = dep.`SDID`
INNER JOIN hr_parentdepartment pd ON pd.`PDID`=dep.`ParentID`
where empDet.`IsExecutive` = @exec AND sph.SalaryYear=@year and sph.SalaryMonth=@month 

    ");

            if(!string.IsNullOrEmpty(ddlDivision.SelectedValue) && ddlDivision.SelectedValue!="0")
            {
                sqlQuery.Append(" AND pd.`BUID`=@buid ");
            }
            if(!string.IsNullOrEmpty(ddlPdept.SelectedValue) && ddlPdept.SelectedValue!="0")
            {
                sqlQuery.Append(" AND pd.`PDID`=@pdid ");
            }
            if(!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue!="0")
            {
                sqlQuery.Append(" and sph.Dept=@deptCode ");
            }

            sqlQuery.Append(" order by sph.emp_no asc ");
            List<MySqlParameter> _parameters = new List<MySqlParameter>() { 
            
            new MySqlParameter("@year",int.Parse(ddlYear.SelectedValue.Trim())),
            new MySqlParameter("@month",int.Parse(ddlMonth.SelectedValue.Trim())),
            new MySqlParameter("@exec",StateHelper.user_role == "023" ? "1" : "0"),
            new MySqlParameter("@buid",int.Parse(ddlDivision.SelectedValue.Trim())),
            new MySqlParameter("@pdid",int.Parse(ddlPdept.SelectedValue.Trim())),
            new MySqlParameter("@deptCode", ddlDepartments.SelectedValue.Trim())
            };
            DataTable _fetchedData = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());
            if(_fetchedData.Rows.Count == 0)
            {
                throw new ArgumentException("No data found.");
            }

            ReportsClass rptClass = new ReportsClass(
                _fetchedData,
                @"Rpts\empPayDet.rpt",
                string.Format("Employee Pay Details ({0},{1})", ddlMonth.SelectedItem.Text, ddlYear.SelectedItem.Text),
                "Leopards Courier Service Pvt. Ltd",
                (Export)ddlExport.SelectedIndex,
                Response
                );
            criteria += string.Format("Department : {0}", ddlDepartments.SelectedItem.Text.Trim()).ToNewLine();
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

    private void BindBussinessUnitCombo()
    {

        using (var _connection = DAL.GetConnection())
        {
            DataTable bussinessUnit = LCS.GetBussinessUnit(_connection);
            DataRow row = bussinessUnit.NewRow();
            row[1] = "All";
            row[0] = "0";
            bussinessUnit.Rows.InsertAt(row, 0);
            if (bussinessUnit != null)
            {
                ddlDivision.DataTextField = "Name";
                ddlDivision.DataValueField = "BUID";
                ddlDivision.DataSource = bussinessUnit;
                ddlDivision.DataBind();
            }
        }
    }

    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            var ParentDeptList = LCS.GetParentDepartmentsByID(con, 1, Convert.ToInt32(ddlDivision.SelectedValue.Trim()), true);


            ddlPdept.DataTextField = "PDName";
            ddlPdept.DataValueField = "PDID";
            ddlPdept.DataSource = ParentDeptList;
            ddlPdept.DataBind();


        }
    }

    private void BindSubDept()
    {
        using (var con = DAL.GetConnection())
        {

            var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(ddlPdept.SelectedValue.Trim()), true);


            ddlDepartments.DataTextField = "FullName";
            ddlDepartments.DataValueField = "SDID";
            ddlDepartments.DataSource = SubDeptList;
            ddlDepartments.DataBind();


        }
    }

    protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (int.Parse(ddlYear.SelectedValue.Trim()) < StateHelper.workingdate.Year)
        {
            LCS.BindMonthDropDown(ddlMonth);
        }
        else
        {
            LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        }
    }

    protected void ddlDivision_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindParentDept();
    }

    protected void ddlPdept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}