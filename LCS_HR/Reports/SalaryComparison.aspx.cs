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
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System.IO;

public partial class Reports_SalaryComparison : System.Web.UI.Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Salary Comparison Report";
        DataRow dr = LCS.checkrights("004", "002", "016"); page_id = "004002016";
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
    protected string ConvertToDBFormate(string date)
    {
        string[] dateSplit = date.Split('-');
        return dateSplit[2]+"-"+ dateSplit[1] + "-" + dateSplit[0];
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


                    buttonscheck();
                    firstMonth.SelectedDate = StateHelper.workingdate;
                    var month  = new DateTime(StateHelper.workingdate.Year, StateHelper.workingdate.Month, 1);
                    firstMonth.SelectedDate = month.AddMonths(-1);
                    secondMonth.SelectedDate = StateHelper.workingdate;
                    BindParentDept();
                }
                else
                {

                    if (Request[txtfirstMonth.UniqueID].Length > 0)
                    {
                        txtfirstMonth.Text = Request[txtfirstMonth.UniqueID];
                        firstMonth.SelectedDate = DateTime.Parse(Request[txtfirstMonth.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                    }

                    if (Request[txtSecMonth.UniqueID].Length > 0)
                    {
                        txtSecMonth.Text = Request[txtSecMonth.UniqueID];
                        secondMonth.SelectedDate = DateTime.Parse(Request[txtSecMonth.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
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
    protected void btnsave_Click(object sender, EventArgs e)
    {

        try
        {
            if (firstMonth.SelectedDate > secondMonth.SelectedDate || firstMonth.SelectedDate == secondMonth.SelectedDate)
            {
                message("1'st Month is greater than 2'nd Month", true);
                return;
            }
        
            string criteria = "''";

            using (var con = DAL.GetConnection())
            {

                string _firstMonth = "01-" + txtfirstMonth.Text.Replace('/', '-').ToString();
                _firstMonth = ConvertToDBFormate(_firstMonth);

                string _secondMonth = "01-" + txtSecMonth.Text.Replace('/', '-').ToString();
                _secondMonth = ConvertToDBFormate(_secondMonth);

                string sqlQuery = $@"Call sp_getsalarydatatwomonths(
                                '{_firstMonth}',
                                '{_secondMonth}',
                                '{ddlZone.SelectedValue.ToString()}',
                                '{ddlCity.SelectedValue.ToString()}',
                                '{ddlPdept.SelectedValue}',
                                '{ddlDepartments.SelectedValue}',
                                '{StateHelper.userid}',
                                {(StateHelper.user_role == "023" ? "1" : "0")})";


                DataTable resultSet =  DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
                string fMonthName = new DateTime(firstMonth.SelectedDate.Value.Year, firstMonth.SelectedDate.Value.Month, 1).ToString("MMM", CultureInfo.InvariantCulture);
                string sMonthName = new DateTime(secondMonth.SelectedDate.Value.Year, secondMonth.SelectedDate.Value.Month, 1).ToString("MMM", CultureInfo.InvariantCulture);

                string fYear = new DateTime(firstMonth.SelectedDate.Value.Year, firstMonth.SelectedDate.Value.Month, 1).ToString("yyyy", CultureInfo.InvariantCulture);
                string sYear = new DateTime(secondMonth.SelectedDate.Value.Year, secondMonth.SelectedDate.Value.Month, 1).ToString("yyyy", CultureInfo.InvariantCulture);



                if (resultSet != null && resultSet.Rows.Count > 0)
                {

                  

                   /* resultSet.Columns["PreviousMonthBasicPay"].ColumnName   = "BasicPay(" + fMonthName +"-"+ fYear+")";
                    resultSet.Columns["PreviousMonthAllowances"].ColumnName = "Allowances(" + fMonthName + "-" + fYear + ")";*/
                    resultSet.Columns["PreviousTotal"].ColumnName = "FixedGross(" + fMonthName + "-" + fYear + ")";
                    resultSet.Columns["PreviousMonthGross"].ColumnName = "TotalGross(" + fMonthName + "-" + fYear + ")";

                   /* resultSet.Columns["CurrentMontBasicPay"].ColumnName = "BasicPay(" + sMonthName + "-" + sYear + ")";
                    resultSet.Columns["CurrentMontAllowances"].ColumnName = "Allowances(" + sMonthName + "-" + sYear + ")";*/
                    resultSet.Columns["CurrentTotal"].ColumnName =   "FixedGross(" + sMonthName + "-" + sYear + ")";
                    resultSet.Columns["CurrentMonthGross"].ColumnName =   "TotalGross(" + sMonthName + "-" + sYear + ")";
                  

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
                        string _mainSheetHeading = "Salary Comparison Report";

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
                            exExport.MainSheetName = "Salary Comparison Report";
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
                              else-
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
                        exExport.MainSheetName = "Salary_Comparison Report";
                        // exExport.ExportToHttpResponse(resultSet, Response, Context, "Salary Comparison Report");
                        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                        ExcelPackage excelPackage = exExport.GetExcelPackageFromDataTable(resultSet);
                        //foreach (var workSheet in excelPackage.Workbook.Worksheets)
                        //{
                        //    ApplyFormulas(workSheet);
                        //}

                        using (var memoryStream = new MemoryStream())
                        {
                            excelPackage.SaveAs(memoryStream);
                            Response.Clear();
                            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            Response.AddHeader("Content-Disposition", $"attachment; filename=Salary_Comparison_Report_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
                            Response.BinaryWrite(memoryStream.ToArray());
                            Response.End();
                        }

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

    private void ApplyFormulas(ExcelWorksheet subSheet)
    {
        if (subSheet.Dimension == null || subSheet.Dimension.Rows == 0 || subSheet.Dimension.Columns == 0)
        {
            throw new ArgumentException("Worksheet is empty or has invalid dimensions.");
        }

        int totalRows = subSheet.Dimension.Rows;
        int totalColumns = subSheet.Dimension.Columns;

        // Define ranges for conditional formatting
        var salAdformulaAddress = new ExcelAddress(1, 1, totalRows, Math.Min(4, totalColumns));
        var _nullValues = subSheet.ConditionalFormatting.AddEqual(salAdformulaAddress);

        _nullValues.Formula = @""".ToDQuote()";
        _nullValues.Style.Fill.PatternType = ExcelFillStyle.Solid;
        _nullValues.Style.Fill.BackgroundColor.Color = Color.Red;

        if (totalColumns >= 7) // Ensure we only apply formatting if there are enough columns
        {
            var salAd = new ExcelAddress(3, 7, totalRows, Math.Min(12, totalColumns)); // Adjust to valid range
            var _nullSalaries = subSheet.ConditionalFormatting.AddGreaterThan(salAd);

            _nullSalaries.Formula = "0";
            _nullSalaries.Style.Fill.PatternType = ExcelFillStyle.Solid;
            _nullSalaries.Style.Fill.BackgroundColor.Color = Color.Red;
            _nullSalaries.StopIfTrue = true;

            // Assign priorities
            _nullSalaries.Priority = 1;
            _nullValues.Priority = 2;
        }
    }


    //private void ApplyFormulas(ExcelWorksheet subSheet)
    //{
    //    var salAdformulaAddress = new ExcelAddress(1, 1, subSheet.Dimension.Rows , 4);

    //    var _nullValues = subSheet.ConditionalFormatting.AddEqual(salAdformulaAddress);

    //    _nullValues.Formula = @"".ToDQuote();
    //    _nullValues.Style.Fill.PatternType = ExcelFillStyle.Solid;
    //    _nullValues.Style.Fill.BackgroundColor.Color = Color.Red;



    //    var salAd = new ExcelAddress(3, 7, subSheet.Dimension.Rows , 6);

    //    var _nullSalaries = subSheet.ConditionalFormatting.AddGreaterThan(salAd);

    //    _nullSalaries.Formula = @"0";
    //    _nullSalaries.Style.Fill.PatternType = ExcelFillStyle.Solid;
    //    _nullSalaries.Style.Fill.BackgroundColor.Color = Color.Red;
    //    _nullSalaries.StopIfTrue = true;

    //    _nullSalaries.Priority = 1;
    //    _nullValues.Priority = 2;




    //}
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
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();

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

    protected void ddlPdept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}