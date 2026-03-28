using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;
using System.Web.Services;
using AjaxControlToolkit;

public partial class AdvanceSalaryVouchers : System.Web.UI.Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");

        title.Text = "Employee Advance Salary Voucher Report";
        DataRow dr = LCS.checkrights("004", "002", "002"); page_id = "004002002";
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

        if (Session["userid"] != null)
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
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);

        //  bindCombo(ddlDepartments);
        BindParentDept();
        //ddlYear.Enabled = false;
        //ddlMonth.Enabled = false;
        cbJoiningDate.Checked = true;
        txtEmployeeDescription.Enabled = false;



    }

    protected void btnreset_Click(object sender, EventArgs e)
    {

        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    //    protected void btnView_Click(object sender, EventArgs e)
    //    {
    //        try
    //        {
    //            StringBuilder sqlQuery = new StringBuilder();
    //            sqlQuery.Append(@"
    //SELECT DISTINCT 
    //has.Code,
    //has.emp_no,
    //he.Name,
    //has.Year,
    //has.Month,
    //has.Amount ,
    //DATE_FORMAT(has.lPrintDate,'%d/%m/%Y %H:%i:%s' )lPrintDate
    //FROM hr_advance_salary has
    //INNER JOIN hr_employeepersonaldetail he ON has.emp_no = he.emp_no
    //INNER JOIN hr_employeedepartmentdetails dep ON has.emp_no = dep.Emp_No AND dep.`ToDate` IS NULL
    //INNER JOIN hr_subdepartment hd ON dep.DeptCode = hd.`SDID`
    //INNER JOIN hr_parentdepartment pd ON pd.`PDID`= hd.`ParentID` where has.Status='A' AND he.`IsExecutive` = @exec ");

    //            List<MySqlParameter> _parameters = new List<MySqlParameter>();


    //            _parameters.Add(new MySqlParameter("@exec", StateHelper.user_role == "023" ? "1" : "0"));
    //            if (cbEmpID.Checked)
    //            {
    //                sqlQuery.Append(" and he.EMP_NO=@emp_no");
    //                _parameters.Add(new MySqlParameter("@emp_no", txtEmployeeCode.Text.Trim()));
    //                ddlDepartments.Enabled = false;
    //                ddlPDept.Enabled = false;
    //                txtEmployeeDescription.Enabled = true;
    //            }
    //            else
    //            {
    //                ddlPDept.Enabled = true;
    //                ddlDepartments.Enabled = true;
    //                txtEmployeeDescription.Enabled = false;




    //                if(!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue !="00")
    //                {
    //                    sqlQuery.Append(" and he.`P_CITY_CODE`=@city");
    //                    _parameters.Add(new MySqlParameter("@city", ddlCity.SelectedValue.Trim()));
    //                }
    //                else
    //                {
    //                    sqlQuery.Append(string.Format(" and he.`P_CITY_CODE` in ({0})", StateHelper.usercities));                    
    //                }
    //                if (!string.IsNullOrEmpty(ddlLocation.SelectedValue) && ddlLocation.SelectedValue != "0")
    //                {
    //                    sqlQuery.Append(@"
    //    AND EXISTS (
    //        SELECT 1 
    //        FROM lcs_setup.`opsfacilityhub` HubL
    //        INNER JOIN lcs_setup.`locations` Loc ON loc.`LocationID` = HubL.`ErpLocationId`
    //        WHERE loc.`IsDeleted` = 0 
    //        AND loc.`CityID` = he.`P_CITY_CODE`
    //        AND loc.`LocationID` = @location
    //    )");
    //                    _parameters.Add(new MySqlParameter("@location", ddlLocation.SelectedValue.Trim()));
    //                }


    //                if (!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue !="0")
    //                {
    //                    sqlQuery.Append(" AND hd.`ParentID`=@pdid ");
    //                    _parameters.Add(new MySqlParameter("@pdid", ddlPDept.SelectedValue.Trim()));
    //                }
    //                if(!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue !="0")
    //                {
    //                    sqlQuery.Append(" AND hd.SDID=@sdept ");
    //                    _parameters.Add(new MySqlParameter("@sdept", ddlDepartments.SelectedValue.Trim()));
    //                }



    //                if(cbJoiningDate.Checked)
    //                {
    //                    sqlQuery.Append(" and has.Year=@year and has.Month=@month");
    //                    _parameters.Add(new MySqlParameter("@year", ddlYear.SelectedValue));
    //                    _parameters.Add(new MySqlParameter("@month", ddlMonth.SelectedValue));
    //                }
    //            }

    //            sqlQuery.Append(" order by has.code desc");

    //            DataTable _dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());

    //            if(_dt != null)
    //            {
    //                if(_dt.Rows.Count == 0)
    //                {
    //                    dg1.DataSource = _dt;
    //                    dg1.DataBind();
    //                    throw new ArgumentException("No Records Found.");

    //                }

    //            }
    //            else
    //            {
    //                throw new ArgumentException("No Records Found.");
    //            }
    //            dg1.DataSource = _dt;
    //            dg1.DataBind();


    //            Session[page_id] = _dt;

    //        }
    //        catch(ArgumentException ex)
    //        {
    //            message(ex.Message, true);
    //        }
    //        catch(Exception ex)
    //        {
    //            ErrorLogger.LogError(ex);
    //            message("Error Occurred", true);
    //        }


    //    }

    //    protected void btnView_Click(object sender, EventArgs e)
    //    {
    //        try
    //        {
    //            StringBuilder sqlQuery = new StringBuilder();
    //            sqlQuery.Append(@"
    //SELECT DISTINCT 
    //    has.Code,
    //    has.emp_no,
    //    he.Name,
    //    has.Year,
    //    has.Month,
    //    has.Amount,
    //    DATE_FORMAT(has.lPrintDate, '%d/%m/%Y %H:%i:%s') AS lPrintDate
    //FROM hr_advance_salary has
    //INNER JOIN hr_employeepersonaldetail he ON has.emp_no = he.emp_no
    //INNER JOIN hr_employeedepartmentdetails dep ON has.emp_no = dep.Emp_No AND dep.`ToDate` IS NULL
    //INNER JOIN hr_subdepartment hd ON dep.DeptCode = hd.`SDID`
    //INNER JOIN hr_parentdepartment pd ON pd.`PDID`= hd.`ParentID`
    //LEFT JOIN lcs_hr.`hr_employeelocationdetails` EmpLoc ON EmpLoc.`Emp_No` = has.`emp_no`
    //LEFT JOIN lcs_setup.`locations` Loc ON Loc.`LocationID` = EmpLoc.`LocationID`
    //LEFT JOIN lcs_setup.`opsfacilityhub` HubL ON Loc.`LocationID` = HubL.`ErpLocationId`
    //WHERE has.Status = 'A' 
    //AND he.`IsExecutive` = @exec");

    //            List<MySqlParameter> _parameters = new List<MySqlParameter>();
    //            _parameters.Add(new MySqlParameter("@exec", StateHelper.user_role == "023" ? "1" : "0"));


    //            Console.WriteLine("User Role: " + StateHelper.user_role);
    //            Console.WriteLine("Is Executive: " + (StateHelper.user_role == "023" ? "1" : "0"));

    //            if (cbEmpID.Checked)
    //            {
    //                sqlQuery.Append(" AND he.EMP_NO = @emp_no");
    //                _parameters.Add(new MySqlParameter("@emp_no", txtEmployeeCode.Text.Trim()));

    //                ddlDepartments.Enabled = false;
    //                ddlPDept.Enabled = false;
    //                txtEmployeeDescription.Enabled = true;
    //            }
    //            else
    //            {
    //                ddlPDept.Enabled = true;
    //                ddlDepartments.Enabled = true;
    //                txtEmployeeDescription.Enabled = false;


    //                if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
    //                {
    //                    sqlQuery.Append(" AND he.`P_CITY_CODE` = @city");
    //                    _parameters.Add(new MySqlParameter("@city", ddlCity.SelectedValue.Trim()));
    //                }
    //                else
    //                {
    //                    sqlQuery.Append(string.Format(" AND he.`P_CITY_CODE` IN ({0})", StateHelper.usercities));
    //                }


    //                if (!string.IsNullOrEmpty(ddlLocation.SelectedValue) && ddlLocation.SelectedValue != "0")
    //                {
    //                    sqlQuery.Append(" AND Loc.`LocationID` = @location");
    //                    _parameters.Add(new MySqlParameter("@location", ddlLocation.SelectedValue.Trim()));


    //                    Console.WriteLine("Location Filter Applied: " + ddlLocation.SelectedValue.Trim());
    //                }


    //                if (!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue != "0")
    //                {
    //                    sqlQuery.Append(" AND hd.`ParentID` = @pdid");
    //                    _parameters.Add(new MySqlParameter("@pdid", ddlPDept.SelectedValue.Trim()));


    //                    Console.WriteLine("Parent Dept Filter Applied: " + ddlPDept.SelectedValue.Trim());
    //                }


    //                if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue != "0")
    //                {
    //                    sqlQuery.Append(" AND hd.SDID = @sdept");
    //                    _parameters.Add(new MySqlParameter("@sdept", ddlDepartments.SelectedValue.Trim()));


    //                    Console.WriteLine("Sub Dept Filter Applied: " + ddlDepartments.SelectedValue.Trim());
    //                }


    //                if (cbJoiningDate.Checked)
    //                {
    //                    sqlQuery.Append(" AND has.Year = @year AND has.Month = @month");
    //                    _parameters.Add(new MySqlParameter("@year", ddlYear.SelectedValue));
    //                    _parameters.Add(new MySqlParameter("@month", ddlMonth.SelectedValue));


    //                    Console.WriteLine("Year: " + ddlYear.SelectedValue + ", Month: " + ddlMonth.SelectedValue);
    //                }
    //            }

    //            sqlQuery.Append(" ORDER BY has.code DESC");


    //            DataTable _dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());

    //            if (_dt != null)
    //            {
    //                if (_dt.Rows.Count == 0)
    //                {
    //                    dg1.DataSource = _dt;
    //                    dg1.DataBind();
    //                    throw new ArgumentException("No Records Found.");
    //                }
    //            }
    //            else
    //            {
    //                throw new ArgumentException("No Records Found.");
    //            }


    //            dg1.DataSource = _dt;
    //            dg1.DataBind();


    //            Session[page_id] = _dt;
    //        }
    //        catch (ArgumentException ex)
    //        {
    //            message(ex.Message, true);
    //        }
    //        catch (Exception ex)
    //        {
    //            ErrorLogger.LogError(ex);
    //            message("Error Occurred", true);
    //        }
    //    }



    protected void temp_CheckedChange(object sender, EventArgs e)
    {
        if (temp.Checked)
        {

            btnView.Enabled = false;
            BtnTempView.Enabled = true;
        }
        else
        {

            btnView.Enabled = true;
            BtnTempView.Enabled = false;
        }
    }


    protected void btn_temp_View_Click(object sender, EventArgs e)
    {
        try
        {
            StringBuilder sqlQuery = new StringBuilder();
            sqlQuery.Append(@"
SELECT DISTINCT 
    has.Code,
    has.emp_no,
    he.Name,
    hd.FullName AS `Department Name`,
    hc.FullName AS `City Name`,
    HubL.LocationName AS `Location Name`,
    has.Year,
    has.Month,
    has.Amount,
    DATE_FORMAT(has.lPrintDate, '%d/%m/%Y %H:%i:%s') AS lPrintDate
FROM hr_advance_salary has
INNER JOIN hr_employeepersonaldetail he ON has.emp_no = he.emp_no
INNER JOIN hr_employeedepartmentdetails dep ON has.emp_no = dep.Emp_No AND dep.`ToDate` IS NULL
INNER JOIN hr_subdepartment hd ON dep.DeptCode = hd.`SDID`
INNER JOIN hr_parentdepartment pd ON pd.`PDID`= hd.`ParentID`
LEFT JOIN lcs_hr.`hr_employeelocationdetails` EmpLoc ON EmpLoc.`Emp_No` = has.`emp_no` AND EmpLoc.ToDate IS NULL
LEFT JOIN lcs_setup.`locations` Loc ON Loc.`LocationID` = EmpLoc.`LocationID`
LEFT JOIN lcs_setup.`opsfacilityhub` HubL ON Loc.`LocationID` = HubL.`ErpLocationId`
LEFT JOIN hr_city hc ON Loc.CityID = hc.station_id
WHERE has.Status = 'A' 
AND he.`IsExecutive` = @exec and he.Istemperory=1");

            List<MySqlParameter> _parameters = new List<MySqlParameter>();
            _parameters.Add(new MySqlParameter("@exec", StateHelper.user_role == "023" ? "1" : "0"));

            Console.WriteLine("User Role: " + StateHelper.user_role);
            Console.WriteLine("Is Executive: " + (StateHelper.user_role == "023" ? "1" : "0"));

            if (cbEmpID.Checked)
            {
                sqlQuery.Append(" AND he.EMP_NO = @emp_no");
                _parameters.Add(new MySqlParameter("@emp_no", txtEmployeeCode.Text.Trim()));

                ddlDepartments.Enabled = false;
                ddlPDept.Enabled = false;
                txtEmployeeDescription.Enabled = true;
            }
            else
            {
                ddlPDept.Enabled = true;
                ddlDepartments.Enabled = true;
                txtEmployeeDescription.Enabled = false;

                if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
                {
                    sqlQuery.Append(" AND he.`P_CITY_CODE` = @city");
                    _parameters.Add(new MySqlParameter("@city", ddlCity.SelectedValue.Trim()));
                }
                else
                {
                    sqlQuery.Append(string.Format(" AND he.`P_CITY_CODE` IN ({0})", StateHelper.usercities));
                }

                if (!string.IsNullOrEmpty(ddlLocation.SelectedValue) && ddlLocation.SelectedValue != "0")
                {
                    sqlQuery.Append(" AND Loc.`LocationID` = @location");
                    _parameters.Add(new MySqlParameter("@location", ddlLocation.SelectedValue.Trim()));

                    Console.WriteLine("Location Filter Applied: " + ddlLocation.SelectedValue.Trim());
                }

                if (!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue != "0")
                {
                    sqlQuery.Append(" AND hd.`ParentID` = @pdid");
                    _parameters.Add(new MySqlParameter("@pdid", ddlPDept.SelectedValue.Trim()));

                    Console.WriteLine("Parent Dept Filter Applied: " + ddlPDept.SelectedValue.Trim());
                }

                if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue != "0")
                {
                    sqlQuery.Append(" AND hd.SDID = @sdept");
                    _parameters.Add(new MySqlParameter("@sdept", ddlDepartments.SelectedValue.Trim()));

                    Console.WriteLine("Sub Dept Filter Applied: " + ddlDepartments.SelectedValue.Trim());
                }

                if (cbJoiningDate.Checked)
                {
                    sqlQuery.Append(" AND has.Year = @year AND has.Month = @month");
                    _parameters.Add(new MySqlParameter("@year", ddlYear.SelectedValue));
                    _parameters.Add(new MySqlParameter("@month", ddlMonth.SelectedValue));

                    Console.WriteLine("Year: " + ddlYear.SelectedValue + ", Month: " + ddlMonth.SelectedValue);
                }
            }

            sqlQuery.Append(" ORDER BY has.code DESC");

            DataTable _dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());

            if (_dt != null)
            {
                if (_dt.Rows.Count == 0)
                {
                    dg1.DataSource = _dt;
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
    protected void btnView_Click(object sender, EventArgs e)
    {
        try
        {
            StringBuilder sqlQuery = new StringBuilder();
            sqlQuery.Append(@"
SELECT DISTINCT 
    has.Code,
    has.emp_no,
    he.Name,
    hd.FullName AS `Department Name`,
    hc.FullName AS `City Name`,
    HubL.LocationName AS `Location Name`,
    has.Year,
    has.Month,
    has.Amount,
    DATE_FORMAT(has.lPrintDate, '%d/%m/%Y %H:%i:%s') AS lPrintDate
FROM hr_advance_salary has
INNER JOIN hr_employeepersonaldetail he ON has.emp_no = he.emp_no
INNER JOIN hr_employeedepartmentdetails dep ON has.emp_no = dep.Emp_No AND dep.`ToDate` IS NULL
INNER JOIN hr_subdepartment hd ON dep.DeptCode = hd.`SDID`
INNER JOIN hr_parentdepartment pd ON pd.`PDID`= hd.`ParentID`
LEFT JOIN lcs_hr.`hr_employeelocationdetails` EmpLoc ON EmpLoc.`Emp_No` = has.`emp_no` AND EmpLoc.ToDate IS NULL
LEFT JOIN lcs_setup.`locations` Loc ON Loc.`LocationID` = EmpLoc.`LocationID`
LEFT JOIN lcs_setup.`opsfacilityhub` HubL ON Loc.`LocationID` = HubL.`ErpLocationId`
LEFT JOIN hr_city hc ON Loc.CityID = hc.station_id
WHERE has.Status = 'A' 
AND he.`IsExecutive` = @exec and he.Istemperory=0");

            List<MySqlParameter> _parameters = new List<MySqlParameter>();
            _parameters.Add(new MySqlParameter("@exec", StateHelper.user_role == "023" ? "1" : "0"));

            Console.WriteLine("User Role: " + StateHelper.user_role);
            Console.WriteLine("Is Executive: " + (StateHelper.user_role == "023" ? "1" : "0"));

            if (cbEmpID.Checked)
            {
                sqlQuery.Append(" AND he.EMP_NO = @emp_no");
                _parameters.Add(new MySqlParameter("@emp_no", txtEmployeeCode.Text.Trim()));

                ddlDepartments.Enabled = false;
                ddlPDept.Enabled = false;
                txtEmployeeDescription.Enabled = true;
            }
            else
            {
                ddlPDept.Enabled = true;
                ddlDepartments.Enabled = true;
                txtEmployeeDescription.Enabled = false;

                if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
                {
                    sqlQuery.Append(" AND he.`P_CITY_CODE` = @city");
                    _parameters.Add(new MySqlParameter("@city", ddlCity.SelectedValue.Trim()));
                }
                else
                {
                    sqlQuery.Append(string.Format(" AND he.`P_CITY_CODE` IN ({0})", StateHelper.usercities));
                }

                if (!string.IsNullOrEmpty(ddlLocation.SelectedValue) && ddlLocation.SelectedValue != "0")
                {
                    sqlQuery.Append(" AND Loc.`LocationID` = @location");
                    _parameters.Add(new MySqlParameter("@location", ddlLocation.SelectedValue.Trim()));

                    Console.WriteLine("Location Filter Applied: " + ddlLocation.SelectedValue.Trim());
                }

                if (!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue != "0")
                {
                    sqlQuery.Append(" AND hd.`ParentID` = @pdid");
                    _parameters.Add(new MySqlParameter("@pdid", ddlPDept.SelectedValue.Trim()));

                    Console.WriteLine("Parent Dept Filter Applied: " + ddlPDept.SelectedValue.Trim());
                }

                if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue != "0")
                {
                    sqlQuery.Append(" AND hd.SDID = @sdept");
                    _parameters.Add(new MySqlParameter("@sdept", ddlDepartments.SelectedValue.Trim()));

                    Console.WriteLine("Sub Dept Filter Applied: " + ddlDepartments.SelectedValue.Trim());
                }

                if (cbJoiningDate.Checked)
                {
                    sqlQuery.Append(" AND has.Year = @year AND has.Month = @month");
                    _parameters.Add(new MySqlParameter("@year", ddlYear.SelectedValue));
                    _parameters.Add(new MySqlParameter("@month", ddlMonth.SelectedValue));

                    Console.WriteLine("Year: " + ddlYear.SelectedValue + ", Month: " + ddlMonth.SelectedValue);
                }
            }

            sqlQuery.Append(" ORDER BY has.code DESC");

            DataTable _dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());

            if (_dt != null)
            {
                if (_dt.Rows.Count == 0)
                {
                    dg1.DataSource = _dt;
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
            dt = LCS.GetDepartments(DAL.GetConnection(), true, "<-------All------->");
        }

        if (dt == null)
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

        ddlYear.Enabled = cbJoiningDate.Checked;
        ddlMonth.Enabled = cbJoiningDate.Checked;


    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            int result = 0;
            List<string> listOfEmployees = new List<string>();
            bool allrecords = false;
            var headerCheckBox = (CheckBox)dg1.HeaderRow.FindControl("chkheader");
            //if(headerCheckBox.Checked)
            //{
            //    allrecords = true;
            //}
            //else
            //{
            //    allrecords = false;

            //}
            foreach (GridViewRow gr in dg1.Rows)
            {
                CheckBox cb = (CheckBox)gr.FindControl("checkEmp_N");
                Label _empNumber = (Label)gr.FindControl("lblcode");
                if (cb.Checked == true)
                {
                    listOfEmployees.Add(_empNumber.Text.Trim());
                    result = 1;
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
SELECT DISTINCT
  advSal.Code,
 CONCAT(advSal.emp_no,' | ',IFNULL(he.Emp_WalletNumber,'N/A')) AS emp_no,
 -- GetEmpCode(advSal.emp_no) emp_code,
 -- ifnull(he.Emp_WalletNumber,'N/A') emp_code,
  he.Name,
  he.NIC_NO, 
  hd.FullName,
  advSal.Year,
  advSal.Month,
  advSal.Amount,
DATE_FORMAT(advSal.lPrintDate,'%d/%m/%Y %H:%i:%s' )lPrintDate
FROM hr_advance_salary advSal
  INNER JOIN hr_employeepersonaldetail he
    ON advSal.emp_no = he.emp_no
  INNER JOIN hr_employeedepartmentdetails dep
    ON advSal.emp_no = dep.emp_no AND dep.`ToDate` IS NULL
  INNER JOIN hr_subdepartment hd ON dep.DeptCode = hd.`SDID`
INNER JOIN lcs_user_location lul ON he.P_CITY_CODE=lul.city_code  where lul.userid='" + StateHelper.userid + @"' and
dep.ToDate IS NULL  ");

            List<MySqlParameter> _parameters = new List<MySqlParameter>();
            _parameters.Add(new MySqlParameter("@Year", ddlYear.SelectedValue));
            _parameters.Add(new MySqlParameter("@Month", ddlMonth.SelectedValue));

            if (cbJoiningDate.Checked)
            {
                sqlQuery.Append(" AND advSal.Year=@Year AND advSal.Month=@Month");
            }


            //int counter = 0;
            //foreach (string employeeID in listOfEmployees)
            //{
            //    _parameters.Add(new MySqlParameter(string.Format("@empID_{0}", counter), employeeID));
            //    counter++;
            //}

            string jointEmpIds = "";
            jointEmpIds = string.Join(",", listOfEmployees);

            sqlQuery.Append(string.Format(" AND advSal.Code IN ({0})", jointEmpIds));
            //if(!allrecords)
            //{

            //}
            sqlQuery.Append(" ORDER BY advSal.code asc ");

            DataSet _fetchedData = null;
            using (var con = DAL.GetConnection())
            {
                _fetchedData = DAL.ExecuteDataset(con, CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());

                BulkUpdateTable(con, jointEmpIds);
            }


            if (_fetchedData.Tables[0].Rows.Count > 0)
            {
                IsDataSourceEmpty.Value = "0";
            }
            else
            {
                IsDataSourceEmpty.Value = "1";
            }

            if (ddlExport.SelectedValue != "1")
            {
                ReportsClass rptClass = new ReportsClass(
                    _fetchedData.Tables[0].Copy(),
                    @"Rpts\Advance_salary.rpt",
                    "EmployeeAdvance Salary Voucher",
                    "Leopards Courier Service Pvt. Ltd",
                    (Export)ddlExport.SelectedIndex,
                    Response
                    );
                //_fetchedData.Tables.RemoveAt(0);





                if (cbEmpID.Checked)
                {
                    criteria += string.Format("Emp_No : {0}", txtEmployeeCode.Text).ToNewLine();

                }
                else
                {
                    criteria += string.Format("Emp_No : {0}", "Filtered Employees").ToNewLine();

                }


                if (cbJoiningDate.Checked)
                {
                    if (ddlDepartments.SelectedIndex != 0 && ddlDepartments.SelectedIndex != -1)
                    {
                        criteria += string.Format("Department : {0}", ddlDepartments.SelectedItem.Text.Trim()).ToNewLine();
                    }
                    else
                    {
                        criteria += string.Format("Department : {0}", "All").ToNewLine();
                    }

                    criteria += string.Format("Month : {0} To {1}", ddlYear.SelectedValue, ddlMonth.SelectedValue).ToNewLine();
                }


                rptClass.Criteria = criteria;

                rptClass.PrintReport();


            }
            else
            {
                LCS.ExportToExcel(_fetchedData.Tables[0].Copy(), Response, "AdvanceSalary", Context, "FullName", "Department : ", 100, 12, string.Format("Advance Salary For month {0},{1}", ddlMonth.SelectedItem.Text.Trim(), ddlYear.SelectedItem.Text.Trim()));
            }
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred ", true);
        }

    }

    private void BulkUpdateTable(MySqlConnection con, string selectedAdvs)
    {
        var dt = new DataTable();

        using (var cmd = con.CreateCommand())
        {
            string sqlQuery = string.Format(@"SELECT advSal.Code,advSal.lPrintDate FROM hr_advance_salary advSal
WHERE advSal.Code IN ({0})", selectedAdvs);
            cmd.Connection = con;
            cmd.CommandText = sqlQuery;

            using (var adapter = new MySqlDataAdapter(cmd))
            {
                using (new MySqlCommandBuilder(adapter))
                {
                    adapter.Fill(dt);
                    foreach (DataRow _row in dt.Rows)
                    {
                        _row["lPrintDate"] = DateTime.Now;
                    }
                    var updatedRows = adapter.Update(dt.Select(null, null, DataViewRowState.ModifiedCurrent));

                }
            }
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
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
    protected void dg1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if(e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    Label hireDate = (Label)e.Row.FindControl("lblAppointDate");



        //    if(hireDate != null)
        //    {
        //        if(!string.IsNullOrEmpty(hireDate.Text))
        //        {
        //            hireDate.Text = DateTime.Parse(hireDate.Text.Trim()).ToString("dd/MM/yyyy");

        //        }

        //    }
        //}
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
    private void BindYearDropDown()
    {
        var _years = Enumerable.Range(StateHelper.workingdate.Year - 10, 11);
        ddlYear.DataSource = _years;
        ddlYear.DataBind();
        ddlYear.SelectedValue = StateHelper.workingdate.Year.ToString();
    }
    private void BindMonthDropDown()
    {
        var monthsLists = CultureInfo.CurrentCulture.DateTimeFormat.MonthGenitiveNames
            .Take(StateHelper.workingdate.Month)
            .Select((month, index) => new
            {
                month,
                index = index + 1
            }).ToArray();
        ddlMonth.DataValueField = "index";
        ddlMonth.DataTextField = "month";
        ddlMonth.DataSource = monthsLists;
        ddlMonth.DataBind();
        ddlMonth.SelectedValue = StateHelper.workingdate.Month.ToString();
    }
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city where Code in ({0})", StateHelper.usercities));
            while (reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _cities.ToArray();

    }
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetDepartments(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _departmentsList = new List<CascadingDropDownNameValue>();
        string sqlQuery = @"SELECT d.Code,d.FullName DeptName FROM hr_department d INNER JOIN hr_city c ON d.city_id = c.Code where d.city_id in (" + StateHelper.usercities + ") and d.city_id=@cityID ORDER BY d.FullName ";
        var cityCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@cityID", cityCode["city"]));
            while (reader.Read())
            {
                _departmentsList.Add(new CascadingDropDownNameValue(reader["DeptName"].ToString(), reader["Code"].ToString()));

            }
        }


        return _departmentsList.ToArray();

    }
    [System.Web.Services.WebMethod]
    [System.Web.Script.Services.ScriptMethod]
    public static CascadingDropDownNameValue[] GetLocations(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _LocationList = new List<CascadingDropDownNameValue>();
        string sqlQuery = @"
SELECT loc.`LocationID`,loc.`LocationName` FROM lcs_setup.`opsfacilityhub` HubL
INNER JOIN lcs_setup.`locations` Loc ON loc.`LocationID` = HubL.`ErpLocationId`
WHERE loc.`IsDeleted` = 0 AND loc.`CityID` = (SELECT ct.`station_id` FROM lcs_hr.`hr_city` ct WHERE ct.`Code` = @cityID );";
        var cityCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@cityID", cityCode["city"]));
            while (reader.Read())
            {
                _LocationList.Add(new CascadingDropDownNameValue(reader["LocationName"].ToString(), reader["LocationID"].ToString()));

            }
        }


        return _LocationList.ToArray();

    }

    //protected void lblEmp_No_Click(object sender, EventArgs e)
    //{
    //    var empID = (LinkButton)sender;

    //    string redirectURL = "EmpPerDetail_rpt.aspx?empid=" + empID.Text.Trim() + "&export=" + ddlExport.SelectedValue;       
    //    Response.Redirect(redirectURL, "self", "fullscreen=1, status=yes, toolbar=0, menubar=0, location=no,scrollbars=1");
    //}

    protected void ddlDepartments_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void ddlPDept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}
