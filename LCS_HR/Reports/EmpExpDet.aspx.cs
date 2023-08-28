using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class EmpExpDet: System.Web.UI.Page
{



    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");

        title.Text = "Employee Experience Detail Report";
        DataRow dr = LCS.checkrights("004", "001", "017"); page_id = "004001017";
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
                    getdata();
                }
                else
                {

                   // if(txtJoiningToDate.Enabled)
                        if(Request[txtJoiningToDate.UniqueID].Length > 0)
                        {
                            txtJoiningToDate.Text = Request[txtJoiningToDate.UniqueID];
                            _JoiningToDate.SelectedDate = DateTime.Parse(Request[txtJoiningToDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                   // if(txtJoiningFromDate.Enabled)
                        if(Request[txtJoiningFromDate.UniqueID].Length > 0)
                        {
                            txtJoiningFromDate.Text = Request[txtJoiningFromDate.UniqueID];
                            _JoiningFromDate.SelectedDate = DateTime.Parse(Request[txtJoiningFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                   // if(txtRetirementFromDate.Enabled)
                   // {
                        if(Request[txtRetirementFromDate.UniqueID].Length > 0)
                        {
                            txtRetirementFromDate.Text = Request[txtRetirementFromDate.UniqueID];
                            _RetirementFromDate.SelectedDate = DateTime.Parse(Request[txtRetirementFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                   // }
                   // if(txtRetirementDateToDate.Enabled)
                   // {
                        if(Request[txtRetirementDateToDate.UniqueID].Length > 0)
                        {
                            txtRetirementDateToDate.Text = Request[txtRetirementDateToDate.UniqueID];
                            _RetirementDateToDate.SelectedDate = DateTime.Parse(Request[txtRetirementDateToDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                   // }
                    if(!string.IsNullOrEmpty(Request[txtEmployeeCode.UniqueID]))
                    {
                        if(Request[txtEmployeeCode.UniqueID].Length > 0)
                        {
                            if(!string.IsNullOrEmpty(txtEmployeeDescription.Text))
                            {
                                txtEmployeeCode.Text = Request[txtEmployeeCode.UniqueID];
                            }
                            else
                            {

                                txtEmployeeCode.Clear();
                                txtEmployeeDescription.Clear();
                            }
                        }
                    }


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

    protected void getdata()
    {
        var workingDate = StateHelper.workingdate;
        _JoiningFromDate.SelectedDate = workingDate;
        txtJoiningFromDate.Text = workingDate.ToString("dd/MM/yyyy");

        _JoiningToDate.SelectedDate = workingDate;
        txtJoiningToDate.Text = workingDate.ToString("dd/MM/yyyy");

        _RetirementFromDate.SelectedDate = workingDate;
        txtRetirementFromDate.Text = workingDate.ToString("dd/MM/yyyy");

        _RetirementDateToDate.SelectedDate = workingDate;
        txtRetirementDateToDate.Text = workingDate.ToString("dd/MM/yyyy");

        //  bindCombo(ddlDepartments);
        BindParentDept();
        txtJoiningFromDate.Enabled = false;
        txtJoiningToDate.Enabled = false;
        txtRetirementDateToDate.Enabled = false;
        txtRetirementFromDate.Enabled = false;
        cbJoiningDate.Checked = false;
        cbRetirement.Checked = false;
        txtEmployeeDescription.Enabled = true;



    }

    protected void btnreset_Click(object sender, EventArgs e)
    {

        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }



    public void bindCombo(DropDownList ddl)
    {
        ddl.Items.Clear();
        DataTable dt = null;

        if(ddl.ID == ddlDepartments.ID)
        {
            dt = LCS.GetDepartments(DAL.GetConnection(), true, "<-------All------->");
        }

        if(dt == null)
        {
            dt = new DataTable();
            dt.Columns.Add("col1");
            dt.Columns.Add("col2");
        }

        ddl.DataSource = dt;
        ddl.DataTextField = dt.Columns[1].ToString();
        ddl.DataValueField = dt.Columns[0].ToString();
        ddl.DataBind();
        ddl.SelectedValue = "00";
    }


    protected void checkBoxDate_CheckedChanged(object sender, EventArgs e)
    {

        txtJoiningFromDate.Enabled = cbJoiningDate.Checked;
        txtJoiningToDate.Enabled = cbJoiningDate.Checked;
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            bool employeeSelected = false;
            string criteria = "''";
            StringBuilder sqlQuery = new StringBuilder();
            sqlQuery.Append(@"   
SELECT
empDet.emp_no,
empDet.Name,
empDet.F_NAME,
empDet.NIC_NO,
cities.Code CityCode,
UPPER(cities.FullName) City,
deptDet.DeptCode DepartmentCode,
pd.`PDName` Department ,
dep.FullName Sub_Department,  
exper.SNo,
exper.OrganizationName,
exper.Designation,
exper.FromDate,
exper.ToDate

FROM hr_employeeexperience exper
INNER JOIN hr_employeepersonaldetail empDet
ON exper.emp_no = empDet.emp_no
INNER JOIN hr_city cities
ON cities.Code = empDet.P_CITY_CODE 
INNER JOIN hr_employeedepartmentdetails deptDet ON empDet.EMP_NO = deptDet.Emp_No AND deptDet.`ToDate` IS NULL
INNER  JOIN hr_subdepartment dep ON deptDet.DeptCode = dep.`SDID`
INNER JOIN  hr_parentdepartment pd ON pd.`PDID` = dep.`ParentID`
INNER JOIN lcs_user_location lul ON empDet.P_CITY_CODE=lul.city_code
WHERE deptDet.ToDate IS NULL and lul.userid=@userID");
            List<MySqlParameter> _parameters = new List<MySqlParameter>();
            _parameters.Add(new MySqlParameter("@userID", StateHelper.userid));


            if(!string.IsNullOrEmpty(txtEmployeeDescription.Text))
            {
                if(LCS.CheckEmployeeExistence(txtEmployeeDescription.Text.Trim(), txtEmployeeCode.Text.Trim()))
                {
                    employeeSelected = true;
                }
            }

            if(employeeSelected)
            {
                sqlQuery.Append(" AND exper.emp_no=@emp_no");
                _parameters.Add(new MySqlParameter("@emp_no", txtEmployeeCode.Text.Trim()));
                criteria += string.Format("Emp_No : {0}", txtEmployeeCode.Text).ToNewLine();
            }
            else
            {

                if(!string.IsNullOrEmpty(dropDownCity.SelectedValue) && dropDownCity.SelectedValue != "00")
                {
                    sqlQuery.Append(" AND empDet.P_CITY_CODE="+dropDownCity.SelectedValue+" ");
                }
                else
                {
                    sqlQuery.Append(" AND empDet.P_CITY_CODE IN () ");
                }
                if(!string.IsNullOrEmpty(ddlPdept.SelectedValue) && ddlPdept.SelectedValue !="0")
                {
                    sqlQuery.Append(" AND dep.`ParentID`=" + ddlPdept.SelectedValue + " ");
                }
                if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue !="0")
                {
                    sqlQuery.Append(" AND dep.`SDID`="+ddlDepartments.SelectedValue+" ");
                }




                //if(dropDownCity.SelectedValue != "00" && !string.IsNullOrEmpty(dropDownCity.SelectedValue))
                //{
                //    if(ddlDepartments.SelectedValue != "00" && !string.IsNullOrEmpty(ddlDepartments.SelectedValue))
                //    {
                //        /* Incase user selects both city and department */


                //        /* Filtering data for query */
                //        sqlQuery.Append(" AND empDet.P_CITY_CODE=@userCityID");//selected city ID
                //        sqlQuery.Append(" AND deptDet.DeptCode=@DeptCode");//selected department ID
                //        _parameters.Add(new MySqlParameter("@userCityID", dropDownCity.SelectedValue.Trim()));
                //        _parameters.Add(new MySqlParameter("@DeptCode", ddlDepartments.SelectedValue.Trim()));

                //        /* Criteria for report printing */
                //        criteria += string.Format("City : {0}", dropDownCity.SelectedItem.Text.Trim()).ToNewLine();
                //        criteria += string.Format("Department : {0}", ddlDepartments.SelectedItem.Text.Trim()).ToNewLine();
                //    }
                //    else
                //    {
                //        /* Incase user selects city but no department*/

                //        /* Filtering data for query */
                //        sqlQuery.Append(" AND empDet.P_CITY_CODE=@userCityID");//selected city ID

                //        _parameters.Add(new MySqlParameter("@userCityID", dropDownCity.SelectedValue.Trim()));


                //        /* Criteria for report printing */
                //        criteria += string.Format("City : {0}", dropDownCity.SelectedItem.Text.Trim()).ToNewLine();
                //        criteria += string.Format("Department : {0}", "All").ToNewLine();

                //    }
                //}
                //else
                //{
                //    /* Criteria for report printing */
                //    criteria += string.Format("City : {0}", "All").ToNewLine();
                //    criteria += string.Format("Department : {0}", "All").ToNewLine();
                //}
            }

            if(cbJoiningDate.Checked)
            {
                sqlQuery.Append(" and empDet.APPOINT_DATE BETWEEN @appointFrom AND @appointTo");
                _parameters.Add(new MySqlParameter("@appointFrom", _JoiningFromDate.SelectedDate.Value));
                _parameters.Add(new MySqlParameter("@appointTo", _JoiningToDate.SelectedDate.Value));
                criteria += string.Format("Joining : {0} To {1}", _JoiningFromDate.SelectedDate.Value.ToString("dd-MM-yyyy"), _JoiningToDate.SelectedDate.Value.ToString("dd-MM-yyyy")).ToNewLine();
            }

            if(cbRetirement.Checked)
            {
                sqlQuery.Append(" and empDet.LEFT_DATE BETWEEN @retireFrom AND @retireTo");
                _parameters.Add(new MySqlParameter("@retireFrom", _RetirementFromDate.SelectedDate.Value));
                _parameters.Add(new MySqlParameter("@retireTo", _RetirementDateToDate.SelectedDate.Value));
                criteria += string.Format("Retirement : {0} To {1}", _RetirementFromDate.SelectedDate.Value.ToString("dd-MM-yyyy"), _RetirementDateToDate.SelectedDate.Value.ToString("dd-MM-yyyy")).ToNewLine();
            }




            sqlQuery.Append(@" ORDER BY empDet.P_CITY_CODE ASC, empDet.emp_no ASC, exper.SNo ASC");


            DataTable _fetchedData = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());

            if(_fetchedData != null)
            {
                if(_fetchedData.Rows.Count == 0)
                {
                    throw new ArgumentException("No records found.");
                }
            }
            else
            {
                throw new ArgumentException("No records found.");
            }



            if(ddlExport.SelectedValue != "1")
            {
                ReportsClass rptClass = new ReportsClass(
                       _fetchedData.Copy(),
                       @"Rpts\empExperienceLHR.rpt",
                       "Employee Experience Details",
                       "Leopards Courier Service Pvt. Ltd",
                       (Export)ddlExport.SelectedIndex,
                       Response
                       );


                rptClass.Criteria = criteria;
                rptClass.PrintReport();
            }
            else
            {
                LCS.ExportToExcel(_fetchedData, Response, "EmployeeExperienceDetails", Context);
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
    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            var ParentDeptList = DAL.ExecuteDataTable(con, CommandType.Text, " SELECT PDID, PDName FROM hr_parentdepartment ");

            DataRow row = ParentDeptList.NewRow();

            row[1] = "All";
            row[0] = "0";
            ParentDeptList.Rows.InsertAt(row, 0);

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
    protected void btnReset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void cbRetirement_CheckedChanged(object sender, EventArgs e)
    {

        txtRetirementDateToDate.Enabled = cbRetirement.Checked;
        txtRetirementFromDate.Enabled = cbRetirement.Checked;

    }



    protected void btnView_Click(object sender, EventArgs e)
    {

    }

    protected void ddlPdept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}
