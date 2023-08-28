using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class EmpEduDet: System.Web.UI.Page
{



    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");

        title.Text = "Employee Education Detail Report";
        DataRow dr = LCS.checkrights("004", "001", "016"); page_id = "004001016";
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

                    if(txtJoiningToDate.Enabled)
                        if(Request[txtJoiningToDate.UniqueID].Length > 0)
                        {
                            txtJoiningToDate.Text = Request[txtJoiningToDate.UniqueID];
                            _JoiningToDate.SelectedDate = DateTime.Parse(Request[txtJoiningToDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                    if(txtJoiningFromDate.Enabled)
                        if(Request[txtJoiningFromDate.UniqueID].Length > 0)
                        {
                            txtJoiningFromDate.Text = Request[txtJoiningFromDate.UniqueID];
                            _JoiningFromDate.SelectedDate = DateTime.Parse(Request[txtJoiningFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                    if(txtRetirementFromDate.Enabled)
                    {
                        if(Request[txtRetirementFromDate.UniqueID].Length > 0)
                        {
                            txtRetirementFromDate.Text = Request[txtRetirementFromDate.UniqueID];
                            _RetirementFromDate.SelectedDate = DateTime.Parse(Request[txtRetirementFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                    }
                    if(txtRetirementDateToDate.Enabled)
                    {
                        if(Request[txtRetirementDateToDate.UniqueID].Length > 0)
                        {
                            txtRetirementDateToDate.Text = Request[txtRetirementDateToDate.UniqueID];
                            _RetirementDateToDate.SelectedDate = DateTime.Parse(Request[txtRetirementDateToDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                    }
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
        //txtJoiningFromDate.Text = workingDate.ToString("dd/MM/yyyy");

        _JoiningToDate.SelectedDate = workingDate;
        //txtJoiningToDate.Text = workingDate.ToString("dd/MM/yyyy");

        _RetirementFromDate.SelectedDate = workingDate;
        //txtRetirementFromDate.Text = workingDate.ToString("dd/MM/yyyy");

        _RetirementDateToDate.SelectedDate = workingDate;
        //txtRetirementDateToDate.Text = workingDate.ToString("dd/MM/yyyy");

        bindCombo(ddlDepartments);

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
    protected void btnView_Click(object sender, EventArgs e)
    {
        try
        {
            StringBuilder sqlQuery = new StringBuilder();
            sqlQuery.Append(@"
SELECT 
    empDet.EMP_NO,
    empDet.attandanceid,
    empDet.NAME,
    empDet.APPOINT_DATE,
    empDet.NIC_NO,
    (SELECT 
            empJob.FullName
        FROM
            hr_employeejobdetails jobDet
                INNER JOIN
            hr_jobs empJob ON jobdet.JobCode = empJob.code
        WHERE
            jobdet.Emp_No = empDet.emp_no
                AND jobdet.EffectiveTo IS NULL
        LIMIT 0 , 1) AS Designation,
    tblDep.FullName department,
    tblDep.Code depCode,
    (CASE empDet.EMP_STATUS
        WHEN 'A' THEN 'Active'
        ELSE 'Inactive'
    END) EMP_STATUS
FROM
    hr_employeepersonaldetail empDet
        LEFT JOIN
    (SELECT 
        empDep.Code, empDep.FullName, depDet.Emp_No,empDep.city_id
    FROM
        hr_employeedepartmentdetails depDet
    LEFT JOIN hr_department empDep ON depDet.DeptCode = empDep.Code
    WHERE
        depDet.ToDate IS NULL) tblDep ON tblDep.Emp_No = empDet.EMP_NO

where 1=1  
");

            List<MySqlParameter> _parameters = new List<MySqlParameter>();



            //if(cbEmpID.Checked)
            //{
            //    sqlQuery.Append(" and empDet.emp_no=@emp_no");
            //    _parameters.Add(new MySqlParameter("@emp_no", txtEmployeeCode.Text.Trim()));
            //}

            if(ddlDepartments.SelectedValue != "00")
            {
                sqlQuery.Append(" and tblDep.Code=@departmentCode");
                _parameters.Add(new MySqlParameter("@departmentCode", ddlDepartments.SelectedValue.Trim()));
            }
            else
            {
                sqlQuery.Append(string.Format(" and tblDep.city_id in ({0})", StateHelper.usercities));
                //_parameters.Add(new MySqlParameter("@departmentCode", ddlDepartments.SelectedValue.Trim()));
            }
            if(cbJoiningDate.Checked)
            {
                sqlQuery.Append(" and empDet.APPOINT_DATE between @APPOINT_DATE_From and @APPOINT_DATE_To");
                _parameters.Add(new MySqlParameter("@APPOINT_DATE_From", _JoiningFromDate.SelectedDate.Value));
                _parameters.Add(new MySqlParameter("@APPOINT_DATE_To", _JoiningToDate.SelectedDate.Value));
            }
            if(cbRetirement.Checked)
            {
                sqlQuery.Append(" and empDet.RETIREMENT_DATE between @RETIREMENT_DATE_From and @RETIREMENT_DATE_To");
                _parameters.Add(new MySqlParameter("@RETIREMENT_DATE_From", _RetirementFromDate.SelectedDate.Value));
                _parameters.Add(new MySqlParameter("@RETIREMENT_DATE_To", _RetirementDateToDate.SelectedDate.Value));
            }

            sqlQuery.Append(" order by empDet.EMP_NO desc");

            DataTable _dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());

            if(_dt != null)
            {
                if(_dt.Rows.Count == 0)
                {
                    throw new ArgumentException("No Records Found.");

                }

            }
            else
            {
                throw new ArgumentException("No Records Found.");
            }


            //ViewState["GridDataTable"] = _dt;
            Session[page_id] = _dt;

        }
        catch(ArgumentException ex)
        {
            message(ex.Message, true);
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred", true);
        }


    }


    public void bindCombo(DropDownList ddl)
    {
        ddl.Items.Clear();
        DataTable dt = null;

        if(ddl.ID == ddlDepartments.ID)
        {
            //dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, @"SELECT t0.Code,concate t0.FullName FROM hr_department AS t0 ");
            dt = LCS.GetDepartments(DAL.GetConnection(), true, "<-------All------->");
        }

        if(dt == null)
        {
            dt = new DataTable();
            dt.Columns.Add("col1");
            dt.Columns.Add("col2");
        }
        //if (dt.Rows.Count != 0)
        //{
        //    dt.DefaultView.Sort = dt.Columns[1] + " asc";
        //}
        //DataRow row = dt.NewRow();
        //row[1] = "All";
        //row[0] = "00";
        //dt.Rows.InsertAt(row, 0);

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
  dep.FullName Department,  
  edu.SNo,
  edu.DegreeTitle,
  edu.Area,
  edu.InstitutionName,
  edu.InstitutionType,
  edu.FromDate,
  edu.ToDate,
  edu.Grade,
  edu.status

FROM hr_employeeeducation edu
  INNER JOIN hr_employeepersonaldetail empDet
    ON edu.emp_no = empDet.emp_no
  LEFT JOIN hr_city cities
    ON cities.Code = empDet.P_CITY_CODE 
  LEFT JOIN hr_employeedepartmentdetails deptDet ON empDet.EMP_NO = deptDet.Emp_No
  INNER  JOIN hr_department dep ON deptDet.DeptCode = dep.Code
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
                sqlQuery.Append(" AND edu.emp_no=@emp_no");
                _parameters.Add(new MySqlParameter("@emp_no", txtEmployeeCode.Text.Trim()));
            }
            else
            {

                if(dropDownCity.SelectedValue != "00" && !string.IsNullOrEmpty(dropDownCity.SelectedValue))
                {
                    if(ddlDepartments.SelectedValue != "00" && !string.IsNullOrEmpty(ddlDepartments.SelectedValue))
                    {
                        /* Incase user selects both city and department */


                        /* Filtering data for query */
                        sqlQuery.Append(" AND empDet.P_CITY_CODE=@userCityID");//selected city ID
                        sqlQuery.Append(" AND deptDet.DeptCode=@DeptCode");//selected department ID
                        _parameters.Add(new MySqlParameter("@userCityID", dropDownCity.SelectedValue.Trim()));
                        _parameters.Add(new MySqlParameter("@DeptCode", ddlDepartments.SelectedValue.Trim()));

                        /* Criteria for report printing */
                        criteria += string.Format("City : {0}", dropDownCity.SelectedItem.Text.Trim()).ToNewLine();
                        criteria += string.Format("Department : {0}", ddlDepartments.SelectedItem.Text.Trim()).ToNewLine();
                    }
                    else
                    {
                        /* Incase user selects city but no department*/

                        /* Filtering data for query */
                        sqlQuery.Append(" AND empDet.P_CITY_CODE=@userCityID");//selected city ID

                        _parameters.Add(new MySqlParameter("@userCityID", dropDownCity.SelectedValue.Trim()));


                        /* Criteria for report printing */
                        criteria += string.Format("City : {0}", dropDownCity.SelectedItem.Text.Trim()).ToNewLine();
                        criteria += string.Format("Department : {0}", "All").ToNewLine();

                    }
                }
                else
                {
                    /* Criteria for report printing */
                    criteria += string.Format("City : {0}", "All").ToNewLine();
                    criteria += string.Format("Department : {0}", "All").ToNewLine();
                }
            }




            sqlQuery.Append(@" ORDER BY empDet.P_CITY_CODE ASC, empDet.emp_no ASC, edu.SNo ASC");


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



            if(ddlExport.SelectedValue!="1")
            {
                ReportsClass rptClass = new ReportsClass(
                       _fetchedData.Copy(),
                       @"Rpts\empEducationLHR.rpt",
                       "Employee Education Details",
                       "Leopards Courier Service Pvt. Ltd",
                       (Export)ddlExport.SelectedIndex,
                       Response
                       );
                rptClass.Criteria = criteria;
                rptClass.PrintReport();
            }
            else
            {
                LCS.ExportToExcel(_fetchedData, Response, "EmployeeEducationDetails", Context);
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
}
