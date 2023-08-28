using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class EmpPerDet_rpt : System.Web.UI.Page
{



    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");

        title.Text = "Employee Information Report";
        DataRow dr = LCS.checkrights("004", "001", "001");page_id = "004001001";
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
                    getdata();
                    ViewState["GridDataTable"] = null;
                    Session[page_id] = null;


                }
                else
                {

                  //  if (txtJoiningToDate.Enabled)
                        if (Request[txtJoiningToDate.UniqueID].Length > 0)
                        {
                            txtJoiningToDate.Text = Request[txtJoiningToDate.UniqueID];
                            _JoiningToDate.SelectedDate = DateTime.Parse(Request[txtJoiningToDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                  //  if (txtJoiningFromDate.Enabled)
                        if (Request[txtJoiningFromDate.UniqueID].Length > 0)
                        {
                            txtJoiningFromDate.Text = Request[txtJoiningFromDate.UniqueID];
                            _JoiningFromDate.SelectedDate = DateTime.Parse(Request[txtJoiningFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                    if (txtRetirementFromDate.Enabled)
                    {
                        if (Request[txtRetirementFromDate.UniqueID].Length > 0)
                        {
                            txtRetirementFromDate.Text = Request[txtRetirementFromDate.UniqueID];
                            _RetirementFromDate.SelectedDate = DateTime.Parse(Request[txtRetirementFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                    }
                    if (txtRetirementDateToDate.Enabled)
                    {
                        if (Request[txtRetirementDateToDate.UniqueID].Length > 0)
                        {
                            txtRetirementDateToDate.Text = Request[txtRetirementDateToDate.UniqueID];
                            _RetirementDateToDate.SelectedDate = DateTime.Parse(Request[txtRetirementDateToDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                    }
                    if(Request[txtEmployeeCode.UniqueID].Length > 0)
                    {
                        txtEmployeeCode.Text = Request[txtEmployeeCode.UniqueID];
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
    protected void dg1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if (Session[page_id] != null)
            {
                DataTable _dataTable = (DataTable)Session[page_id];
                if (_dataTable != null)
                {
                    if (_dataTable.Rows.Count > 0)
                    {
                        dg1.PageIndex = e.NewPageIndex;
                        dg1.DataSource = _dataTable;
                        dg1.DataBind();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error.", true);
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
        BindBussinessUnitCombo();
        txtJoiningFromDate.Enabled = false;
        txtJoiningToDate.Enabled = false;
        txtRetirementDateToDate.Enabled = false;
        txtRetirementFromDate.Enabled = false;
        cbJoiningDate.Checked = false;
        cbRetirement.Checked = false;
        txtEmployeeDescription.Enabled = false;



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
tblDep.sdid depCode,
(CASE empDet.EMP_STATUS
WHEN 'A' THEN 'Active'
ELSE 'Inactive'
END) EMP_STATUS
FROM
hr_employeepersonaldetail empDet
LEFT JOIN
(SELECT 
empDep.`SDID`, empDep.FullName, depDet.Emp_No,pd.`PDID`,pd.`BUID`
FROM
hr_employeedepartmentdetails depDet
INNER JOIN hr_subdepartment empDep ON depDet.DeptCode = empDep.`SDID`
INNER JOIN hr_parentdepartment pd ON pd.`PDID` = empDep.`ParentID`
WHERE
depDet.ToDate IS NULL) tblDep ON tblDep.Emp_No = empDet.EMP_NO

WHERE 1=1  
");

            List<MySqlParameter> _parameters = new List<MySqlParameter>();



            if (cbEmpID.Checked)
            {
                sqlQuery.Append(" and empDet.emp_no=@emp_no");
                _parameters.Add(new MySqlParameter("@emp_no", txtEmployeeCode.Text.Trim()));
            }
            else
            {

                if (dropDownCity.SelectedValue != "00" && !string.IsNullOrEmpty(dropDownCity.SelectedValue))
                {
                    sqlQuery.Append(" and empdet.`P_CITY_CODE`=@userCityID");
                    _parameters.Add(new MySqlParameter("@userCityID", dropDownCity.SelectedValue.Trim()));
                }
                else
                {
                    sqlQuery.Append(string.Format(" and empdet.`P_CITY_CODE` in ({0})", StateHelper.usercities));
                }

                if(!string.IsNullOrEmpty(ddlDivision.SelectedValue) && ddlDivision.SelectedValue!="0")
                {
                    sqlQuery.Append(" and TblDep.BUID=@Buid ");
                    _parameters.Add(new MySqlParameter("@Buid", ddlDivision.SelectedValue.Trim()));
                }
                if(!string.IsNullOrEmpty(ddlPdept.SelectedValue) && ddlPdept.SelectedValue!="0")
                {
                    sqlQuery.Append(" and tblDep.PDID=@pdept ");
                    _parameters.Add(new MySqlParameter("@pdept", ddlPdept.SelectedValue.Trim())); 
                }
                if(!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue !="0")
                {
                    sqlQuery.Append(" and tblDep.sdid=@departmentCode");
                   _parameters.Add(new MySqlParameter("@departmentCode", ddlDepartments.SelectedValue.Trim()));
                }

                //    if (dropDownCity.SelectedValue != "00" && !string.IsNullOrEmpty(dropDownCity.SelectedValue))
                //    {
                //    if (ddlDepartments.SelectedValue != "0" && !string.IsNullOrEmpty(ddlDepartments.SelectedValue))
                //    {
                //        /* Incase user selects both city and department */

                //        /* Filtering data for query */
                //        sqlQuery.Append(" and empdet.`P_CITY_CODE`=@userCityID");
                //        sqlQuery.Append(" and tblDep.sdid=@departmentCode");

                //        _parameters.Add(new MySqlParameter("@departmentCode", ddlDepartments.SelectedValue.Trim()));
                //        _parameters.Add(new MySqlParameter("@userCityID", dropDownCity.SelectedValue.Trim()));
                //    }
                //    else
                //    {
                //        /* Incase user selects city but no department*/

                //        /* Filtering data for query */
                //        sqlQuery.Append(" and empdet.`P_CITY_CODE`=@userCityID");//selected city ID
                //        _parameters.Add(new MySqlParameter("@userCityID", dropDownCity.SelectedValue.Trim()));
                //    }
                //}
                //else
                //{
                //    sqlQuery.Append(string.Format(" and empdet.`P_CITY_CODE` in ({0})", StateHelper.usercities));
                //}
            }
            if (cbJoiningDate.Checked)
            {
                sqlQuery.Append(" and empDet.APPOINT_DATE between @APPOINT_DATE_From and @APPOINT_DATE_To");
                _parameters.Add(new MySqlParameter("@APPOINT_DATE_From", _JoiningFromDate.SelectedDate.Value));
                _parameters.Add(new MySqlParameter("@APPOINT_DATE_To", _JoiningToDate.SelectedDate.Value));
            }
            if (cbRetirement.Checked)
            {
                sqlQuery.Append(" and empDet.RETIREMENT_DATE between @RETIREMENT_DATE_From and @RETIREMENT_DATE_To");
                _parameters.Add(new MySqlParameter("@RETIREMENT_DATE_From", _RetirementFromDate.SelectedDate.Value));
                _parameters.Add(new MySqlParameter("@RETIREMENT_DATE_To", _RetirementDateToDate.SelectedDate.Value));
            }

            sqlQuery.Append(" order by empDet.EMP_NO desc");

            DataTable _dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());            

            if (_dt != null)
            {
                if (_dt.Rows.Count == 0)
                {
                    dg1.DataSource = null;
                    dg1.DataBind();
                    throw new ArgumentException("No Records Found.");
                }

            }
            else
            {
                throw new ArgumentException("No Records Found.");
            }
            dg1.DataSource = _dt;
            dg1.DataBind();

            //ViewState["GridDataTable"] = _dt;
            Session[page_id] = _dt;

        }
        catch (ArgumentException ex)
        {
            message(ex.Message, true);
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred", true);
        }


    }

    protected void chkheader_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            CheckBox chkhead = (CheckBox)sender;
            bool res = chkhead.Checked;

            CheckBox cb = new CheckBox();
            foreach (GridViewRow gr in dg1.Rows)
            {
                cb = (CheckBox)gr.FindControl("checkEmp_N");
                cb.Checked = res;
            }

        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error.", true);
        }

    }
    public void bindCombo(DropDownList ddl)
    {
        ddl.Items.Clear();
        DataTable dt = null;

        if (ddl.ID == ddlDepartments.ID)
        {
            //dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, @"SELECT t0.Code,concate t0.FullName FROM hr_department AS t0 ");
            dt = LCS.GetDepartments(DAL.GetConnection(), true, "<-------All------->");
        }

        if (dt == null)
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
            int result = 0;

            bool allEmployeesSelection = false;

            var allEmpCheckBox = (CheckBox)dg1.HeaderRow.FindControl("chkheader");
            if(allEmpCheckBox != null)
            {
                if(allEmpCheckBox.Checked)
                {
                    allEmployeesSelection = true;
                }
            }



            List<string> listOfEmployees = new List<string>();

            if(!allEmployeesSelection)
            {
                foreach(GridViewRow gr in dg1.Rows)
                {
                    CheckBox cb = (CheckBox)gr.FindControl("checkEmp_N");
                    LinkButton _empNumber = (LinkButton)gr.FindControl("lblEmp_No");
                    if(cb.Checked == true)
                    {
                        listOfEmployees.Add(_empNumber.Text.Trim());
                        result = 1;
                    }
                }
            }
            else
            {
                var gridData = (DataTable)Session[page_id];
                if(gridData != null)
                {
                    if(gridData.Rows.Count > 0)
                    {
                        DataView dt = new DataView(gridData);
                        var listOfEmps = dt.ToTable(false, "emp_no");
                        if(listOfEmps != null)
                        {
                            if(listOfEmps.Rows.Count > 0)
                            {
                                listOfEmployees.AddRange(listOfEmps.Rows.Cast<DataRow>().Select(a=>a[0].ToString()));
                            }

                            result = 1;
                        }
                    }
                }

            }

            if (result == 0)
            {
                message("Please Select At least one employee", true);
                return;
            }



            string criteria = "''";
            StringBuilder sqlQuery = new StringBuilder();
            sqlQuery.Append(@"

  SELECT 
empDet.EMP_NO,
empDet.APPOINT_DATE,
empDet.LEFT_DATE,
empDet.NAME,
empDet.F_NAME,
(CASE empDet.MARITAL_STATUS
WHEN 'S' THEN 'Single'
ELSE 'Married'
END) MARITAL_STATUS,
(CASE empDet.GENDER
WHEN 'M' THEN 'Male'
ELSE 'Female'
END) GENDER,
empDet.P_ADDRESS_1,
(SELECT 
c.FullName
FROM
hr_country c
WHERE
c.Code = empDet.P_COUNTRY_CODE
LIMIT 0 , 1) P_COUNTRY_CODE,
(SELECT 
c.FullName
FROM
hr_city c
WHERE
c.Code = empDet.P_CITY_CODE
LIMIT 0 , 1) P_CITY_CODE,
(SELECT 
dep.FullName
FROM
hr_employeedepartmentdetails depDet
INNER JOIN
hr_subdepartment dep ON depDet.DeptCode = dep.SDID
WHERE
depDet.ToDate IS NULL
AND emp_no = empDet.emp_no
LIMIT 0 , 1) department,
empDet.P_PHONE,
empDet.T_ADDRESS_1,
empDet.T_ADDRESS_2,
(SELECT 
c.FullName
FROM
hr_city c
WHERE
c.Code = empDet.T_CITY_CODE
LIMIT 0 , 1) T_CITY_CODE,
(SELECT 
c.FullName
FROM
hr_country c
WHERE
c.Code = empDet.T_COUNTRY_CODE
LIMIT 0 , 1) T_COUNTRY_CODE,
empDet.T_PHONE,
empDet.CELL_CONTACT_1,
empDet.CELL_CONTACT_2,
empDet.EMERG_CONTACT_1,
empDet.EMERG_CONTACT_2,
empDet.RELIGION,
empDet.NATIONALITY,
empDet.NIC_NO,
empDet.BLOOD_GRP,
empDet.NTN_NO,
empDet.EOBI_NO,
empDet.BIRTH_DATE,
(SELECT 
c.FullName
FROM
hr_country c
WHERE
c.Code = empDet.BIRTH_COUNTRY_CODE
LIMIT 0 , 1) BIRTH_COUNTRY_CODE,
(SELECT 
c.FullName
FROM
hr_city c
WHERE
c.Code = empDet.BIRTH_CITY_CODE
LIMIT 0 , 1) BIRTH_CITY_CODE,
(CASE empDet.EMP_STATUS
WHEN 'A' THEN 'Active'
ELSE 'Inactive'
END) EMP_STATUS,
empDet.MOTHER_TONGUE,
empDet.MARRIAGE_DATE,
empDet.RETIREMENT_DATE,
empDet.EMAIL_ADD,
empDet.MARK_OF_ID,
empDet.PASSPORT_NO,
empDet.PAYROLL_START_DATE,
(SELECT 
empTyp.FullName
FROM
hr_employeetype empTyp
WHERE
empTyp.code = empDet.EMPLOYEE_TYPE) EMPLOYEE_TYPE,
empDet.Comments,
empDet.photo,
empDet.attandanceid
FROM
hr_employeepersonaldetail empDet WHERE 1=1
    ");
            List<MySqlParameter> _parameters = new List<MySqlParameter>();


            //int counter = 0;
            //foreach (string employeeID in listOfEmployees)
            //{
            //    _parameters.Add(new MySqlParameter(string.Format("@empID_{0}", counter), employeeID));
            //    counter++;
            //}

            string jointEmpIds = string.Join(",", listOfEmployees);

            sqlQuery.Append(string.Format(" and empDet.emp_no in ({0})", jointEmpIds));

            sqlQuery.Append(@";SELECT 
    Emp_No,
    sno,
    DiseaseName,
    DiagnosticDetail,
    Checkup_HospitalName,
    FromDate,
    ToDate
FROM
    hr_employeemedical where 1=1 ");

            sqlQuery.Append(string.Format(" and emp_no in ({0})", jointEmpIds));
            sqlQuery.Append(@";SELECT 
    Emp_No,
    sno, 
    DegreeTitle,
    Area,
    InstitutionName,
    InstitutionType,
    FromDate,
    ToDate,
    Grade,
    Status
FROM
    hr_employeeeducation where 1=1 ");
            sqlQuery.Append(string.Format(" and emp_no in ({0})", jointEmpIds));
            sqlQuery.Append(@";SELECT 
    Emp_No, sno, OrganizationName, Designation, FromDate, ToDate
FROM
    hr_employeeexperience where 1=1 ");
            sqlQuery.Append(string.Format(" and emp_no in ({0})", jointEmpIds));
            sqlQuery.Append(";");


            DataSet _fetchedData = DAL.ExecuteDataset(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());

            if (_fetchedData.Tables[0].Rows.Count > 0)
            {
                IsDataSourceEmpty.Value = "0";
            }
            else
            {
                IsDataSourceEmpty.Value = "1";
            }


            ReportsClass rptClass = new ReportsClass(
                _fetchedData.Tables[0].Copy(),
                @"Rpts\empDet_rpt.rpt",
                "Employee Details",
                "Leopards Courier Service Pvt. Ltd",
                (Export)ddlExport.SelectedIndex,
                Response
                );
            _fetchedData.Tables.RemoveAt(0);
            _fetchedData.Tables[0].TableName = "empMedicals";
            _fetchedData.Tables[1].TableName = "empEducations";
            _fetchedData.Tables[2].TableName = "ExperienceSubReport";



            if (cbEmpID.Checked)
            {
                criteria += string.Format("Emp_No : {0}", txtEmployeeCode.Text).ToNewLine();

            }
            else
            {
                criteria += string.Format("Emp_No : {0}", "Filtered Employees").ToNewLine();

            }
            if (ddlDepartments.SelectedIndex != 0)
            {
                criteria += string.Format("Department : {0}", ddlDepartments.SelectedItem.Text.Trim()).ToNewLine();
            }
            else
            {
                criteria += string.Format("Department : {0}", "All").ToNewLine();
            }
            if (cbJoiningDate.Checked)
            {
                criteria += string.Format("Joining : {0} To {1}", _JoiningFromDate.SelectedDate.Value.ToString("dd-MM-yyyy"), _JoiningToDate.SelectedDate.Value.ToString("dd-MM-yyyy")).ToNewLine();
            }

            if (cbRetirement.Checked)
            {
                criteria += string.Format("Retirement : {0} To {1}", _RetirementFromDate.SelectedDate.Value.ToString("dd-MM-yyyy"), _RetirementDateToDate.SelectedDate.Value.ToString("dd-MM-yyyy")).ToNewLine();
            }


            rptClass.SubReports = _fetchedData;
            rptClass.Criteria = criteria;

            rptClass.PrintReport();


        }
        catch (Exception ex)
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
    protected void dg1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label hireDate = (Label)e.Row.FindControl("lblAppointDate");



            if (hireDate != null)
            {
                if (!string.IsNullOrEmpty(hireDate.Text))
                {
                    hireDate.Text = DateTime.Parse(hireDate.Text.Trim()).ToString("dd/MM/yyyy");
                }

            }
        }
    }
    protected void lblEmp_No_Click(object sender, EventArgs e)
    {
        var empID = (LinkButton)sender;

        string redirectURL = "EmpPerDetail_rpt.aspx?empid=" + empID.Text.Trim() + "&export=" + ddlExport.SelectedValue;
        //Response.Redirect(redirectURL, "_blank", "height=900, width=800, status=yes, toolbar=0, menubar=0, location=no,scrollbars=1");
        Response.Redirect(redirectURL, "new", "fullscreen=1, status=yes, toolbar=0, menubar=0, location=no,scrollbars=1");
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
    protected void cbEmpID_CheckedChanged(object sender, EventArgs e)
    {
        if (cbEmpID.Checked)
        {
            txtEmployeeDescription.Text = "";
            txtEmployeeDescription.Enabled = true;
            cddDdlCity.SelectedValue = "00";
            dropDownCity.Enabled = false;
            ddlDepartments.Enabled = false;
            ddlDivision.Enabled = false;
            ddlPdept.Enabled = false;
        }
        else
        {
            txtEmployeeDescription.Text = "";
            txtEmployeeDescription.Enabled = false;
            cddDdlCity.SelectedValue = "00";
            dropDownCity.Enabled = true;
            ddlDepartments.Enabled = true;
            ddlDivision.Enabled = true;
            ddlPdept.Enabled = true;

        }
        btnSave.Enabled = StateHelper.user_role == "021" ? false : true;
        btnView.Enabled = StateHelper.user_role == "021" ? false : true;
        txtEmployeeDescription.Enabled = StateHelper.user_role == "021" ? false : true;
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
