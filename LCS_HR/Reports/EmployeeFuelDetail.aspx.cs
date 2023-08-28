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
public partial class Reports_EmployeeFuelDetail : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Fuel Detail Report";
        DataRow dr = LCS.checkrights("004", "001", "031"); page_id = "004001031";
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

            using (var con = DAL.GetConnection())
            {

                string sqlQuery = string.Empty;

            
                    sqlQuery = $@"SELECT 
rz.`FullName` AS Zone
,c.`FullName` AS City
,f.`Emp_No`,p.`NAME`
,pd.`PDName` AS DeptName
 ,Dept.`FullName` AS SubDeptName
 ,j.`FullName` AS Designation
 ,p.`NIC_NO`
,ft.`Type`,f.`Fuel_Pday`,f.`Fuel_Mode` 
,fc.`FuelCardName`
,fc.`FuelCardNo`
FROM `hr_employeefueldetails` f
INNER JOIN `hr_employeepersonaldetail` p ON p.`EMP_NO` =f.`Emp_No` 
INNER JOIN `hr_fueltype` ft ON ft.`Code` = f.`Fcode`
INNER JOIN hr_employeedepartmentdetails deptDet  ON deptDet.emp_no = p.`EMP_NO` AND deptDet.TODate IS NULL
INNER JOIN `hr_subdepartment` Dept ON deptDet.DeptCode = Dept.`SDID`
INNER JOIN `hr_parentdepartment` pd ON pd.`PDID`=dept.`ParentID`
INNER JOIN lcs_hr.`hr_employeejobdetails` jd ON p.EMP_NO = jd.Emp_No AND jd.`EffectiveTo` IS NULL
INNER  JOIN lcs_hr.`hr_jobs` j ON jd.`JobCode` = j.Code
INNER JOIN `hr_city` c ON c.`Code` = p.`P_CITY_CODE` 
INNER JOIN lcs_hr.`hr_regionalzones` rz ON rz.`Code` = c.`RZoneCode`
LEFT JOIN `hr_fuelcarddetail` fc ON fc.`Emp_No` = p.`EMP_NO` and fc.ToDate IS NULL
WHERE f.`ToDate` IS NULL  AND p.`LEFT_DATE` IS NULL ";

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
                    if(!string.IsNullOrEmpty(ddlDivision.SelectedValue) && ddlDivision.SelectedValue!="0")
                    {
                    sqlQuery += " AND pd.`BUID`="+ddlDivision.SelectedValue+" ";
                    }
                    if(!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue!="0")
                    {
                    sqlQuery += " AND pd.`PDID`="+ddlPDept.SelectedValue+" ";
                    }

                    if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue))
                    {
                        if (ddlDepartments.SelectedValue.Trim() != "0")
                        {
                            sqlQuery += " and Dept.`SDID` = '" + ddlDepartments.SelectedValue.Trim() + "'";
                           
                        }
                    }

                  

                    sqlQuery += "  ORDER BY Zone,City,DeptName; ";
          
              

                DataTable resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
                if (resultSet != null && resultSet.Rows.Count > 0)
                {
                    LCS.ExportToExcel(resultSet, Response, "Employee Fuel Detail Report", Context, "", "");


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

        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        
  
    }
    protected void emp_CheckedChanged(object sender, EventArgs e)
    {

        rowZone.Visible = false;
        rowCity.Visible = false;
        rowDept.Visible = false;

        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
       
       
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