
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.Services;
using AjaxControlToolkit;
using System.Globalization;
public partial class Reports_HumLeopardAttendance :Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Hum Leopard Attendance Report";
        DataRow dr = LCS.checkrights("004", "001", "029"); page_id = "004001029";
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
        if (ModeUpdate.Value == "0")
        {
            btnUpload.Enabled = true;
        }
        //else
        //{
        //    btnupdate.Enabled = true;
        //    btndelete.Enabled = true;
        //}
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {

                    BindBussinessUnitCombo();
                    buttonscheck();
                    _FromDate.SelectedDate = StateHelper.workingdate;
                    _ToDate.SelectedDate = StateHelper.workingdate;
                }
                else
                {
                
                        if (Request[txtFromDate.UniqueID].Length > 0)
                        {
                        txtFromDate.Text = Request[txtFromDate.UniqueID];
                            _FromDate.SelectedDate = DateTime.Parse(Request[txtFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }

                    if (Request[txtToDate.UniqueID].Length > 0)
                    {
                        txtToDate.Text = Request[txtToDate.UniqueID];
                        _ToDate.SelectedDate = DateTime.Parse(Request[txtToDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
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

    protected void btnsave_Click(object sender, EventArgs e)
    {

        try
        {
            int pdept = 0;
            int subdept = 0;
            string criteria = "''";

            pdept = string.IsNullOrEmpty(ddlPDept.SelectedValue) ? 0 : Convert.ToInt32(ddlPDept.SelectedValue);
            subdept = string.IsNullOrEmpty(ddlDepartments.SelectedValue) ? 0 : Convert.ToInt32(ddlDepartments.SelectedValue);
          



            using (var con = DAL.GetConnection())
            {

                string sqlQuery = string.Empty;

                if (ddlEmployeeType.SelectedValue =="1")
                {

                if (rowEmp.Visible)
                {
                    sqlQuery = @"Call attendanceRecord('','',0,0,'" + txtEmployeeCode.Text + "','" + _FromDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "','" + _ToDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "'," + ddlViaProcedure.SelectedValue + ",'" + StateHelper.userid + "') ";
                }
                else
                {
                    sqlQuery = @"Call attendanceRecord('"+ddlZone.SelectedValue+"','"+ddlCity.SelectedValue+"',"+pdept+","+subdept+",'" + txtEmployeeCode.Text + "','" + _FromDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "','" + _ToDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "'," + ddlViaProcedure.SelectedValue + ",'" + StateHelper.userid + "')";
                }

                }
                else
                {
                    sqlQuery = @"SELECT DISTINCT 
 rz.`FullName` AS Zone,c.`FullName` AS City,
 p.`EMP_NO`,p.`NAME`
 ,pd.`PDName` AS Department
 ,d.`FullName` AS sub_Dept
 FROM lcs_hr.`hr_employeepersonaldetail` p
 INNER JOIN `lcs_hr`.`hr_city` c ON c.`Code` = p.`P_CITY_CODE` 
 INNER JOIN lcs_hr.`hr_regionalzones` rz ON rz.`Code` =c.`RZoneCode`
 INNER JOIN lcs_hr.hr_employeedepartmentdetails ed ON p.EMP_NO = ed.Emp_No AND ed.ToDate IS NULL
 INNER JOIN lcs_hr.`hr_subdepartment` d ON ed.DeptCode = d.`SDID`
 INNER JOIN lcs_hr.`hr_parentdepartment` pd ON pd.`PDID`=d.`ParentID`
 WHERE  p.`LEFT_DATE` IS NULL ";

                    if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                    {

                        sqlQuery += " AND rz.`Code`  = '" + ddlZone.SelectedValue + "' ";
                    }

                    if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
                    {
                        sqlQuery += "  AND c.`Code`= '" + ddlCity.SelectedValue.Trim() + "'";
                        
                    }
                    else
                    {
                        sqlQuery += "  AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                    }

                    if (!string.IsNullOrEmpty(ddlDivision.SelectedValue) && ddlDivision.SelectedValue!="0")
                    {
                        sqlQuery += " AND pd.`BUID`="+ddlDivision.SelectedValue+" ";
                    }
                    if(!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue != "0")
                    {
                        sqlQuery += " AND pd.`PDID`="+ddlPDept.SelectedValue+" ";
                    }

                    if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue))
                    {
                        if (ddlDepartments.SelectedValue.Trim() != "0")
                        {
                            sqlQuery += " and d.`sdid` = '" + ddlDepartments.SelectedValue.Trim() + "'";
                           
                        }
                    }

                    if (rowEmp.Visible)
                    {
                        if (!string.IsNullOrEmpty(txtEmployeeCode.Text))
                        {
                            sqlQuery += " and  p.`EMP_NO` = '" + txtEmployeeCode.Text + "'";

                        }
                    }

                    sqlQuery += " AND NOT EXISTS (SELECT * FROM `hr_mobileappattendence` ma WHERE ma.`EmpNo` = p.`EMP_NO` ); ";
                }


                DataTable resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
                if (resultSet != null && resultSet.Rows.Count > 0)
                {

                    if (ddlEmployeeType.SelectedValue == "1")
                    {
                        resultSet.Columns.Add("MarkAttendanceCount", typeof(System.Int32));
                        resultSet.Columns.Add("UnMarkAttendanceCount", typeof(System.Int32));
                        
                        for (int i = 0; i < resultSet.Rows.Count; i++)
                        {
                            int markedAttendanceCount = 0;
                            int UnmarkedAttendanceCount = 0;
                            for (int j = 5; j < resultSet.Columns.Count-2; j++)
                            {
                                if (resultSet.Rows[i][j].ToString()!="|")
                                {
                                    markedAttendanceCount++;

                                }
                                else
                                {
                                    UnmarkedAttendanceCount++;

                                }
                            }
                            resultSet.Rows[i]["MarkAttendanceCount"] = markedAttendanceCount;
                            resultSet.Rows[i]["UnMarkAttendanceCount"] = UnmarkedAttendanceCount;
                        }

                        resultSet.AcceptChanges();

                    }

                    if (ddlExport.SelectedValue != "1")
                    {

                    }
                    else
                    {
                        //Exporting to excel format
                        //  LCS.ExportToExcel(resultSet, Response, "List_Of_Employees_Report", Context);
                        ExcelExport exExport = null;
                        // LCS.ExportToExcel(resultSet,Response,"List_Of_Employees_Report",Context,"deptName","");
                        float contentSize = 12f;
                        float headingSize = 14f;
                        string _mainSheetHeading = "Hum Leopard Attendance Report";

                        if (string.IsNullOrEmpty(ddlCity.SelectedValue))//All Cities
                        {

                            exExport = new ExcelExport(
                                                            true,
                                                            _mainSheetHeading,
                                                            100,
                                                            contentSize,
                                                            headingSize,
                                                            true,
                                                            "City",
                                                            "City :",
                                                            false
                                                            );
                            exExport.MainSheetName = "Hum Leopard Attendance Report";
                        }
                        /*  else //Specific City
                          {
                              if (string.IsNullOrEmpty(ddlDepartments.SelectedValue))// All Departs
                              {
                                  exExport = new ExcelExport(
                                      true,
                                                                  _mainSheetHeading,
                                                                  100,
                                                                  contentSize,
                                                                  headingSize,
                                                                  true,
                                                                  "Dept",
                                                                  "Department:",
                                                                  false
                                                                  );
                                  exExport.MainSheetName = "Basic_Salary_Comparison Report";
                              }
                              else
                              {

                              }
                          }*/
                        exExport = new ExcelExport(
                                                               true,
                                                               _mainSheetHeading,
                                                               100,
                                                               contentSize,
                                                               headingSize,
                                                               false,
                                                               "",
                                                               "",
                                                               false
                                                               );
                        exExport.MainSheetName = "Hum Leopard Attendance Report";
                        exExport.ExportToHttpResponse(resultSet, Response, Context, "Hum Leopard Attendance Report");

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

    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();

    }

    protected void dept_CheckedChanged(object sender, EventArgs e)
    {
        rowZone.Visible = true;
        rowCity.Visible = true;
        rowDept.Visible = true;
        DivRow.Visible = true;
       rowEmp.Visible = false;
        PDeptrow.Visible = true;
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtEmployeeDescription.Enabled = StateHelper.user_role == "021" ? false : true;
        /*  lblvouchertype.InnerText = "Department";
          btnUpload.Text = "Export Pay Slips";
          //ddldept.SelectedValue = "00";
          ddlDepartments.Visible = true;
          ddlCity.Visible = true;
          txtempdesc.Visible = false;
          txtempcode.Visible = false;
          rfvdept.Enabled = true;
          rfvCity.Enabled = true;
          rfvemp.Enabled = false;
          rowdept.Visible = true;*/
    }
    protected void emp_CheckedChanged(object sender, EventArgs e)
    {

        rowZone.Visible = false;
        rowCity.Visible = false;
        rowDept.Visible = false;
        DivRow.Visible = false;
        PDeptrow.Visible = false;


        rowEmp.Visible = true;
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtEmployeeDescription.Enabled = StateHelper.user_role == "021" ? false : true;
        /* btnUpload.Text = "Export Pay Slip";
         lblvouchertype.InnerText = "Employee";
         txtempdesc.Text = "";
         txtempcode.Text = "";

         txtempdesc.Visible = true;
         txtempcode.Visible = true;
         rfvdept.Enabled = false;
         rfvCity.Enabled = false;
         rfvemp.Enabled = true;
         rowdept.Visible = false;*/
    }

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetZones(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _Zones = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT CODE, FullName  FROM `hr_regionalzones` WHERE CODE IN (SELECT `RZoneCode` FROM `hr_city` WHERE CODE IN  ({0}))", StateHelper.usercities));
            while (reader.Read())
            {
                _Zones.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _Zones.ToArray();

    }

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var zoneCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city c
INNER JOIN `lcs_user_location` ul ON ul.`city_code`=c.`Code`
                       where `RZoneCode`  =  {0} AND ul.`userid` = '{1}' ;", zoneCode["Zone"], StateHelper.userid));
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

    protected void txtEmployeeDescription_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtEmployeeDescription.Text.Trim());
            if (result != null)
            {
                if (result.Length == 2)
                {


                    if (result[0].Split('~').Count() == 2)
                    {
                        if (LCS.CheckEmployeeExistence(result[0].Split('~')[1], result[1]))
                        {
                            txtEmployeeDescription.Text = result[0].Split('~')[1];
                            txtEmployeeCode.Text = result[1];
                            ddlExport.Focus();
                        }
                        else
                        {
                            CleanUp();
                        }
                    }
                    else
                    {
                        CleanUp();
                    }
                }
                else
                {
                    CleanUp();
                }
            }
            else
            {
                CleanUp();
            }
        }
        catch
        {
            CleanUp();
        }
    }

    private void CleanUp()
    {
        txtEmployeeDescription.Clear();
        txtEmployeeCode.Clear();
        txtEmployeeDescription.Focus();
    }




    protected void ddlDivision_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindParentDept();
    }

    protected void ddlPDept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}
#endregion