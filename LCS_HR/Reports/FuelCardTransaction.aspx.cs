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
using System.Configuration;

public partial class Reports_FuelCardTransaction : Page
{
    string page_id = "";
    int startday = Convert.ToInt32(ConfigurationManager.AppSettings["MonthStartDay"].ToString());
    int endday = Convert.ToInt32(ConfigurationManager.AppSettings["MonthEndDay"].ToString());
    int monthDiff = Convert.ToInt32(ConfigurationManager.AppSettings["MonthStartDiff"].ToString());
    DateTime tmpstartdt = new DateTime(); 
    DateTime tmpenddt = new DateTime(); 
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Fuel Card Transaction Report";
        DataRow dr = LCS.checkrights("004", "001", "032"); page_id = "004001032";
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

                    LCS.BindYearDropDown(ddlYear);
                    LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
                    BindBussinessUnitCombo();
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

    protected void btnsave_Click(object sender, EventArgs e)
    {

        try
        {

            string criteria = "''";
            tmpstartdt = new DateTime(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), startday).AddMonths(monthDiff);
            tmpenddt = new DateTime(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), endday);
            using (var con = DAL.GetConnection())
            {

                string sqlQuery = string.Empty;
                if (Convert.ToInt32(ddlReportType.SelectedValue)==1)
                {
                    sqlQuery = $@"SELECT z.`FullName` AS Zone,c.`FullName` AS City, p.`EMP_NO`, p.`NAME`,p.`EMP_STATUS`,
f.`FuelCardName`,f.`FuelCardNo`,ft.`UnitPrice`,SUM(ft.`Quantity`) AS Quantity,SUM(ft.`GrossAmount`) AS GrossAmount,
CONCAT('Fuel Card (',ft.`DriverName`,') ',SUM(ft.`Quantity`),' Ltrs Usage Deduction (','{tmpstartdt.ToString("yyyy-MM-dd")}',' To ','{tmpenddt.ToString("yyyy-MM-dd")}',')' ) AS Remarks
 FROM `hr_employeepersonaldetail` p 
INNER JOIN `hr_fuelcarddetail` f ON f.`Emp_No` = p.`EMP_NO`
INNER  JOIN `hr_fuel_transaction` ft ON ft.`CardNumber` = f.`FuelCardNo`
INNER JOIN `hr_city` c ON c.`Code` = p.`P_CITY_CODE`
INNER JOIN `hr_regionalzones` z ON z.`Code` =c.`RZoneCode`
INNER JOIN `hr_employeedepartmentdetails` dp ON dp.`Emp_No` = p.`EMP_NO` 
INNER JOIN `hr_subdepartment` sdpt ON sdpt.`SDID`= dp.`DeptCode`
INNER JOIN `hr_parentdepartment` pd ON pd.`PDID`=sdpt.`ParentID`
LEFT JOIN   `hr_employeedivisiondetails`emdiv ON emdiv.`Emp_No` = p.`EMP_NO` AND emdiv.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` di ON di.`DivisionID` = emdiv.`Divisionid`
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.`BUID`
WHERE DATE(ft.`DeliveryDate`) BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' ";

                    if (rowEmp.Visible)
                    {
                        if (!string.IsNullOrEmpty(txtEmployeeCode.Text))
                        {
                            sqlQuery += " and  p.`EMP_NO` = '" + txtEmployeeCode.Text + "'";

                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                        {

                            sqlQuery += " AND z.`Code`  = '" + ddlZone.SelectedValue + "' ";
                        }

                        if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
                        {
                            sqlQuery += "  AND c.`Code`= '" + ddlCity.SelectedValue + "'";

                        }
                        else
                        {
                            sqlQuery += "  AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                        }
                      

                        if (!string.IsNullOrEmpty(ddlDivision.SelectedValue) && ddlDivision.SelectedValue != "0")
                        {
                            sqlQuery += " and bu.`BUID` = '" + ddlDivision.SelectedValue + "'";
                        }

                        if (!string.IsNullOrEmpty(ddlPdept.SelectedValue) && ddlPdept.SelectedValue != "0")
                        {
                            sqlQuery += " and pd.`PDID` = '" + ddlPdept.SelectedValue + "'";
                        }

                        if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue != "0")
                        {
                            sqlQuery += " and dp.`DeptCode` = '" + ddlDepartments.SelectedValue + "'";
                        }

                    }

                    sqlQuery += " GROUP BY  FuelCardNo,EMP_NO,ROUND( ft.`UnitPrice`); ";
                }
                else if (Convert.ToInt32(ddlReportType.SelectedValue) == 2)
                {
                    sqlQuery = $@"SELECT z.`FullName` AS Zone,c.`FullName` AS City, p.`EMP_NO`, p.`NAME`
,pd.`PDName` AS Department
,sdt.`FullName` AS Sub_Dept
,ft.`DriverName`
,f.`FuelCardNo`
,DATE_FORMAT(ft.`DeliveryDate`,'%d/%m/%Y') AS  DeliveryDate
,ft.`DTime` 
,ft.`ReceiptNumber`
,ft.`SiteName`
,ft.`Quantity`
,ft.`UnitPrice`
,ft.`GrossAmount` AS BillingAmount

  FROM `hr_fuel_transaction` ft 
 LEFT OUTER JOIN `hr_fuelcarddetail` f ON ft.`CardNumber` = f.`FuelCardNo`
INNER JOIN `hr_employeepersonaldetail` p   ON f.`Emp_No` = p.`EMP_NO`
INNER JOIN `hr_city` c ON c.`Code` = p.`P_CITY_CODE`
INNER JOIN `hr_regionalzones` z ON z.`Code` =c.`RZoneCode`
INNER JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = p.`EMP_NO` AND dd.`ToDate` IS NULL
INNER JOIN `hr_employeedepartmentdetails` pdt ON pdt.`Emp_No` = p.`EMP_NO` AND pdt.`ToDate` IS NULL
INNER JOIN `hr_subdepartment` sdt ON sdt.`SDID`=pdt.`DeptCode`
INNER JOIN `hr_parentdepartment` pd ON  pd.`PDID`=sdt.`ParentID`
WHERE DATE(ft.`DeliveryDate`) BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' ";
                    if (rowEmp.Visible)
                    {
                        if (!string.IsNullOrEmpty(txtEmployeeCode.Text))
                        {
                            sqlQuery += " and  p.`EMP_NO` = '" + txtEmployeeCode.Text + "'";

                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                        {

                            sqlQuery += " AND z.`Code`  = '" + ddlZone.SelectedValue + "' ";
                        }

                        if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
                        {
                            sqlQuery += "  AND c.`Code`= '" + ddlCity.SelectedValue.Trim() + "'";

                        }
                        else
                        {
                            sqlQuery += "  AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                        }

                        if (!string.IsNullOrEmpty(ddlDivision.SelectedValue) && ddlDivision.SelectedValue != "0")
                        {
                            sqlQuery += " and pd.`Buid` = '" + ddlDivision.SelectedValue + "'";
                        }

                        if (!string.IsNullOrEmpty(ddlPdept.SelectedValue) && ddlPdept.SelectedValue != "0")
                        {
                            sqlQuery += " and pd.`PDID` = '" + ddlPdept.SelectedValue + "'";
                        }

                        if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue != "0")
                        {
                            sqlQuery += " and sdt.`SDID` = '" + ddlDepartments.SelectedValue + "'";
                        }

                    }

                    sqlQuery += " ORDER BY EMP_NO; ";


                }
                else if (Convert.ToInt32(ddlReportType.SelectedValue) == 3)
                {
                    sqlQuery = $@"SELECT 
 ft.`DriverName`
,ft.`CardNumber`
,SUM(ft.`Quantity`) AS Quantity
,SUM(ft.`GrossAmount`) AS BillingAmount
,f.Emp_No 
 FROM `hr_fuel_transaction` ft 
 LEFT OUTER JOIN `hr_fuelcarddetail` f ON ft.`CardNumber` = f.`FuelCardNo`
WHERE f.FuelCardNo IS NULL AND DATE(ft.`DeliveryDate`) BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' GROUP BY ft.`CardNumber`;";

                }
                else
                {
                    sqlQuery = $@"SELECT z.`FullName` AS Zone,c.`FullName` AS City, p.`EMP_NO`, p.`NAME`
,f.`FuelCardNo`
,f.FuelCardName
,f.CardLimit
,DATE_FORMAT(f.FromDate,'%Y-%m-%d') AS  FromDate
,DATE_FORMAT(f.ToDate,'%Y-%m-%d') AS  ToDate
,DATE_FORMAT( p.LEFT_DATE,'%Y-%m-%d') AS  LEFT_DATE  
,IFNULL(f.Comments,'') AS Remarks
 FROM `hr_fuelcarddetail` f 
INNER JOIN `hr_employeepersonaldetail` p   ON f.`Emp_No` = p.`EMP_NO`
INNER JOIN `hr_employeedepartmentdetails` pdet ON pdet.`Emp_No` = p.`EMP_NO` AND pdet.ToDate IS NULL
INNER JOIN  `hr_subdepartment` sd ON sd.`SDID`=pdet.`DeptCode`
INNER JOIN  hr_parentdepartment pd ON pd.`PDID`=sd.`ParentID`
INNER JOIN `hr_city` c ON c.`Code` = p.`P_CITY_CODE`
INNER JOIN `hr_regionalzones` z ON z.`Code` =c.`RZoneCode`
WHERE -- f.FromDate >= CONCAT({int.Parse(ddlYear.SelectedValue)},'-',{int.Parse(ddlMonth.SelectedValue)},'-','01')
 p.LEFT_DATE IS NULL
";

                    if (rowEmp.Visible)
                    {
                        if (!string.IsNullOrEmpty(txtEmployeeCode.Text))
                        {
                            sqlQuery += " and  p.`EMP_NO` = '" + txtEmployeeCode.Text + "'";

                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                        {

                            sqlQuery += " AND z.`Code`  = '" + ddlZone.SelectedValue + "' ";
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

                        if (!string.IsNullOrEmpty(ddlPdept.SelectedValue) && ddlPdept.SelectedValue !="0")
                        {
                            sqlQuery += " AND sd.`ParentID`=" + ddlPdept.SelectedValue + " ";
                        }
                        if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue!="0")
                        {
                            sqlQuery += " AND sd.SDID=" + ddlDepartments.SelectedValue + " ";
                        }

                    }

                    sqlQuery += " ORDER BY EMP_NO; ";



                }


                DataTable resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
                if (resultSet != null && resultSet.Rows.Count > 0)
                {

                    string sheetName = string.Empty;
                    switch (ddlReportType.SelectedValue)
                    {
                        case "2":
                            sheetName = "Fuel Card Transaction Report";
                            break;
                        case "3":
                            sheetName = "Not Enrolled Fuel Cards";
                            break;
                        case "4":
                            sheetName = "Enrolled Fuel Cards";
                            break;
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
                        string _mainSheetHeading = sheetName;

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
                            exExport.MainSheetName = sheetName;
                        }
                      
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
                        exExport.MainSheetName = sheetName;
                        exExport.ExportToHttpResponse(resultSet, Response, Context, sheetName);

                    }
                }
                message("No Record Found", true);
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
        rowEmp.Visible = false;
        rowDiv.Visible = true;
        rowPdept.Visible = true;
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
        rowDiv.Visible = false;
        rowPdept.Visible = false;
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
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city where `RZoneCode`  =  {0}", zoneCode["Zone"]));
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

    protected void ddlPdept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}
#endregion