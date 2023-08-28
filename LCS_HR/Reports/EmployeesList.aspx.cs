using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.Services;
using AjaxControlToolkit;
using System.Globalization;


public partial class EmployeesList: Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employees List Report";
        DataRow dr = LCS.checkrights("004", "001", "014"); page_id = "004001014";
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


    protected void message(string msg,bool error)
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
        btnUpload.Enabled = false;
        //btnupdate.Enabled = false;
        //btndelete.Enabled = false;
        if(ModeUpdate.Value == "0")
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
            Response.Redirect(redirectPath,true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }




    private void GetData()
    {
        // left blank on purpose
        BindParentDept();
    }


    protected void btnsave_Click(object sender, EventArgs e)
    {

        try
        {

            string criteria = "''";

            using(var con = DAL.GetConnection())
            {
                string sqlQuery = @"SELECT
City.Code CityCode,
City.FullName cityName,
Dept.`SDID` DeptCode,
pd.`PDName` DeptName,
Dept.FullName Sub_deptName,
deptDet.emp_no,
IFNULL(GetEmpCurrentDesignationName(perDet.EMP_NO,NOW()),'NILL')Designation,
-- GetEmpCode(deptDet.emp_no)EmpCode, 
perDet.name `Name`,
perDet.F_NAME,
perDet.NIC_NO,
perDet.`Emp_WalletNumber`,
bnk.`AccountNo` AS BankAccountNo,
IFNULL(GetRoutCode(deptDet.emp_no),'NILL') RouteCode
FROM hr_employeedepartmentdetails deptDet
INNER JOIN hr_subdepartment Dept
ON deptDet.DeptCode = Dept.`SDID`
INNER JOIN hr_parentdepartment pd ON pd.`PDID`=dept.`ParentID`
INNER JOIN hr_employeepersonaldetail perDet ON deptDet.emp_no = perDet.emp_no AND deptDet.`ToDate` IS NULL
INNER JOIN hr_city City ON perdet.`P_CITY_CODE` = City.Code
LEFT JOIN `hr_employeebankdetails`  bnk ON bnk.`Emp_No` = perDet.`EMP_NO` AND bnk.`ToDate` IS NULL
WHERE deptDet.ToDate IS NULL AND perDet.EMP_STATUS = 'A' AND perDet.LEFT_DATE IS NULL ";



                if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
                {
                    sqlQuery += string.Format(" AND perdet.`P_CITY_CODE`={0}", ddlCity.SelectedValue);
                }
                else
                {
                    sqlQuery +=string.Format(" AND perdet.`P_CITY_CODE` IN ({0})" , StateHelper.usercities);
                }
                if(!string.IsNullOrEmpty(ddlPdept.SelectedValue) && ddlPdept.SelectedValue!="0")
                {
                    sqlQuery += " AND dept.`ParentID`="+ddlPdept.SelectedValue+" ";
                }
                if(!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue !="0")
                {
                    sqlQuery += " AND Dept.`SDID`="+ddlDepartments.SelectedValue+" ";
                }

                //if(string.IsNullOrEmpty(ddlCity.SelectedValue))
                //{
                //    if(string.IsNullOrEmpty(ddlDepartments.SelectedValue))
                //    {
                //        sqlQuery += string.Format(" AND dept.city_id IN ({0})", StateHelper.usercities);
                //    }
                //    else
                //    {
                //        sqlQuery += string.Format(" AND  dept.city_id = ({0}) and AND dept.Code='{1}'", ddlCity.SelectedValue.Trim(), ddlDepartments.SelectedValue.Trim());
                //    }

                //}
                //else
                //{
                //    if(string.IsNullOrEmpty(ddlDepartments.SelectedValue))
                //    {
                //        //sqlQuery += string.Format(" AND dept.city_id IN ({0}) and dept.city_id ='{1}'", StateHelper.usercities, ddlCity.SelectedValue.Trim());
                //        sqlQuery += string.Format("  and dept.city_id ='{0}'",  ddlCity.SelectedValue.Trim());
                //    }
                //    else
                //    {
                //        sqlQuery += string.Format(" AND   dept.city_id ='{0}' AND dept.Code='{1}'", ddlCity.SelectedValue.Trim(), ddlDepartments.SelectedValue.Trim());
                //    }
                //}


                var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);

                if (ddlExport.SelectedValue != "1")
                {
                    resultSet.Columns.Remove("RouteCode");
                    ReportsClass rptClass = new ReportsClass(
                            resultSet,
                            @"Rpts\empsList.rpt",
                            "List Of Employees Report",
                            "Leopards Courier Service Pvt. Ltd",
                            (Export)0,
                            Response
                            );


                    if (Request[ddlCity.UniqueID] == "00")
                    {
                        criteria += string.Format("City : {0}", "All Cities".ToDQuote()).ToNewLine();
                    }
                    else
                    {
                        criteria += string.Format("City : {0}", ddlCity.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();
                    }

                    if (Request[ddlDepartments.UniqueID] == "0")
                    {
                        criteria += string.Format("Department : {0}", "All Departments".ToDQuote()).ToNewLine();

                    }
                    else
                    {
                        criteria += string.Format("Department : {0}", ddlDepartments.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();
                    }


                    rptClass.Criteria = criteria;
                    rptClass.PrintReport(); 
                }
                else
                {
                    //Exporting to excel format
                    //  LCS.ExportToExcel(resultSet, Response, "List_Of_Employees_Report", Context);
                    ExcelExport exExport = null;
                    // LCS.ExportToExcel(resultSet,Response,"List_Of_Employees_Report",Context,"deptName","");
                    float contentSize = 12f;
                    float headingSize = 14f;
                    string _mainSheetHeading = "List Of Employees";

                    if(string.IsNullOrEmpty(ddlCity.SelectedValue))//All Cities
                    {
                        
                        
                        exExport = new ExcelExport(
                                                        true,
                                                        _mainSheetHeading,
                                                        100,
                                                        contentSize,
                                                        headingSize,
                                                        true,
                                                        "cityName",
                                                        "City :",
                                                        false
                                                        );
                        exExport.MainSheetName = "ListOfEmployees";
                    }
                    else //Specific City
                    {
                        if(string.IsNullOrEmpty(ddlDepartments.SelectedValue))// All Departs
                        {
                            exExport = new ExcelExport(
                                true,
                                                            _mainSheetHeading,
                                                            100,
                                                            contentSize,
                                                            headingSize,
                                                            true,
                                                            "Sub_deptName",
                                                            "Department:",
                                                            false
                                                            );
                            exExport.MainSheetName = "ListOfEmployees";
                        }
                        else
                        {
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
                            exExport.MainSheetName = "ListOfEmployees";
                        }
                    }

                    exExport.ExportToHttpResponse(resultSet,Response,Context,"ListOfEmployees");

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

    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();

    }

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();

        using(var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city where Code in ({0})", StateHelper.usercities));
            while(reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _cities.ToArray();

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



    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetDepartments(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _departmentsList = new List<CascadingDropDownNameValue>();
        string sqlQuery = @"SELECT d.Code,d.FullName DeptName FROM hr_department d INNER JOIN hr_city c ON d.city_id = c.Code where d.city_id in (" + StateHelper.usercities + ") and d.city_id=@cityID ORDER BY d.FullName ";
        var cityCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        using(var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@cityID", cityCode["city"]));
            while(reader.Read())
            {
                _departmentsList.Add(new CascadingDropDownNameValue(reader["DeptName"].ToString(), reader["Code"].ToString()));

            }
        }


        return _departmentsList.ToArray();

    }


    protected void ddlPdept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}