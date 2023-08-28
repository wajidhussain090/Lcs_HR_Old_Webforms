using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.Services;
using AjaxControlToolkit;


public partial class Advsalarydetail : Page
{

    int Year;
    int Month;


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Monthly Advance Salary Detail";
        DataRow dr = LCS.checkrights("004", "002", "011"); page_id = "004002011";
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
            var resultSet = GetAdvSalaries();

            if (ddlExport.SelectedValue != "1")
            {
                ReportsClass rptClass = new ReportsClass(
                resultSet,
                @"Rpts\Monthly_AdvSalaries_Detail.rpt",
                "Monthly Advance Salaries Detail of " + ddlMonth.SelectedItem.Text + ", " + ddlYear.SelectedValue,
                "Leopards Courier Service Pvt. Ltd",
                (Export)ddlExport.SelectedIndex,
                Response
                );
                criteria += (ddlCity.SelectedItem.Text.Trim()).ToNewLine();
                rptClass.Criteria = criteria;
                rptClass.PrintReport();
            }
            else
            {
                LCS.ExportToExcel(resultSet, Response, "Monthly_AdvSalary_Detail", Context, "Sub_Department", "Department :");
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
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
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

    protected DataTable GetAdvSalaries()
    {
        DataSet resultSet = new DataSet();
        Year = int.Parse(ddlYear.SelectedValue);
        Month = int.Parse(ddlMonth.SelectedValue);

        string sqlQuery = "";

        sqlQuery = @"SELECT z.`FullName` AS Zone,cty.`FullName` AS City, has.emp_no,GetRouteCodeWithName(has.emp_no) NAME,pd.`PDName` AS Depart ,hd.FullName Sub_Department,  has.Amount Advance_salary,
 IFNULL((SELECT hsh.Advance  FROM hr_salaryprocessed_hdr hsh WHERE hsh.SalaryYear=@year AND hsh.SalaryMonth=@month AND hsh.Emp_No=has.emp_no),0) Deduction
  FROM hr_advance_salary has INNER JOIN hr_employeedepartmentdetails he ON has.emp_no = he.Emp_No
  INNER JOIN hr_subdepartment hd ON he.DeptCode = hd.`SDID`
  INNER JOIN hr_parentdepartment pd ON pd.`PDID`=hd.`ParentID`
 INNER JOIN `hr_employeepersonaldetail` p ON p.`EMP_NO`=has.`emp_no`
INNER JOIN `hr_city` cty ON cty.Code = p.`P_CITY_CODE`
INNER JOIN lcs_hr.`hr_regionalzones` z ON z.`Code`  = cty.`RZoneCode`
  WHERE he.ToDate IS NULL AND has.Year=@year AND has.Month=@month AND has.status='A' 
AND p.`IsExecutive` = @exec ";






        List<MySqlParameter> _params = new List<MySqlParameter>();
        using (var con = DAL.GetConnection())
        {
            _params.Add(new MySqlParameter("@year", Year));
            _params.Add(new MySqlParameter("@month", Month));
            _params.Add(new MySqlParameter("@exec", StateHelper.user_role == "023" ? "1" : "0"));

            if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
            {

                sqlQuery += " AND z.`Code`  = '" + ddlZone.SelectedValue + "' ";
            }

            if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
            {
                sqlQuery += "  AND p.`P_CITY_CODE`=@cityID";
                _params.Add(new MySqlParameter("@cityID", ddlCity.SelectedValue.Trim()));
            }
            else
            {
                sqlQuery += "  AND p.`P_CITY_CODE` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
            }
            if(!string.IsNullOrEmpty(ddlPdept.SelectedValue) && ddlPdept.SelectedValue !="0")
            {
                sqlQuery += " AND hd.`ParentID`=" + ddlPdept.SelectedValue + " ";
            }


            if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue))
            {
                if (ddlDepartments.SelectedValue.Trim() != "0")
                {
                    sqlQuery += " and hd.SDID = @deptCode";
                    _params.Add(new MySqlParameter("@deptCode", ddlDepartments.SelectedValue.Trim()));
                }
            }


            sqlQuery += "  ORDER BY z.`Code`,cty.`FullName`, hd.FullName ASC ; ";
          

            resultSet = DAL.ExecuteDataset(con, CommandType.Text, sqlQuery, _params.ToArray());

            if (resultSet != null)
            {
                if (resultSet.Tables[0].Rows.Count == 0)
                {
                    throw new ArgumentException("No records found");
                }
                else
                {
                }
            }
            else
            {
                throw new ArgumentException("No records found");
            }

        }
        return resultSet.Tables[0];
    }


    protected void ddlPdept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}