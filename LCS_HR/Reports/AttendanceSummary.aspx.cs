using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.Services;
using AjaxControlToolkit;


public partial class AttendanceSummary: Page
{

    int Year;
    int Month;


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Attendance Summary Report";
        DataRow dr = LCS.checkrights("004", "001", "008"); page_id = "004001008";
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
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        BindParentDept();

    }

    private DataTable FetchAttandanceData(MySqlConnection con)
    {
        DataTable _attandanceData = new DataTable();

        string sqlQuery = "";
        List<MySqlParameter> _params = new List<MySqlParameter>(){
        
        new MySqlParameter("@year",Year),
        new MySqlParameter("@month",Month)

        };


        sqlQuery = @"
SELECT
perDet.emp_no,
attDta.CHECKTIME,
attDta.Day AS `day`
FROM hr_employeeattendance attDta
INNER JOIN hr_employeepersonaldetail perDet
ON attDta.emp_no = perDet.emp_no
INNER JOIN hr_employeedepartmentdetails deptDet
ON perDet.emp_no = deptDet.emp_no AND deptDet.`ToDate` IS NULL
INNER JOIN hr_subdepartment dept
ON deptDet.DeptCode = dept.`SDID`
WHERE attDta.status <> 'D' AND attDta.Month = @month AND attDta.Year = @year AND deptDet.ToDate IS NULL ";
        //AND  GetEmpCurrntLoc(perDet.Emp_No) IN ({0})",string.IsNullOrEmpty(ddlDepartments.SelectedValue)?StateHelper.usercities:"");
      
        if(!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue!="00")
        {
            sqlQuery += string.Format(" AND perDet.`P_CITY_CODE` = {0} ", ddlCity.SelectedValue);
        }
        else
        {
            sqlQuery += string.Format(" AND perDet.`P_CITY_CODE` IN (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "' )");
        }
        if(!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue != "0")
        {
            sqlQuery += " AND dept.`ParentID`="+ddlPDept.SelectedValue+" ";
        }

        if(!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue !="0")
        {
            sqlQuery += " AND dept.`SDID`="+ddlDepartments.SelectedValue+" ";
        }

        //if(string.IsNullOrEmpty(ddlCity.SelectedValue))
        //{
        //    if(string.IsNullOrEmpty(ddlDepartments.SelectedValue))
        //    {
        //        sqlQuery += string.Format(" AND dept.city_id IN ({0})", StateHelper.usercities);
        //    }
        //    else
        //    {
        //        sqlQuery += string.Format(" AND  dept.city_id IN ({0}) and AND dept.Code='{1}'", StateHelper.usercities, ddlDepartments.SelectedValue.Trim());
        //    }

        //}
        //else
        //{
        //    if(string.IsNullOrEmpty(ddlDepartments.SelectedValue))
        //    {
        //        sqlQuery += string.Format(" AND dept.city_id IN ({0}) and dept.city_id ='{1}'", StateHelper.usercities, ddlCity.SelectedValue.Trim());
        //    }
        //    else
        //    {
        //        sqlQuery += string.Format(" AND  dept.city_id IN ({0}) and dept.city_id ='{2}' AND dept.Code='{1}'", StateHelper.usercities, ddlDepartments.SelectedValue.Trim(), ddlCity.SelectedValue.Trim());
        //    }
        //}
        try
        {
            _attandanceData = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());

            if(_attandanceData.Rows.Count == 0)
            {
                throw new ArgumentException("No data found in selected month.");
            }
            _attandanceData.PrimaryKey = new DataColumn[] { _attandanceData.Columns["Emp_No"] ,
            _attandanceData.Columns["CHECKTIME"]
            };
        }
        catch(MySqlException)
        {

            throw new ArgumentException("Make sure Shift timings have been defined for all employees.");
        }

        return _attandanceData;
    }


    private void ProcessRecords(DataSet customDataTables, DataTable __attendanceData, MySqlConnection con)
    {

        if(customDataTables.Tables["Departments"] != null)
        {
            if(customDataTables.Tables["Departments"].Rows.Count > 0)
            {
                if(customDataTables.Tables["DepartmentDetails"] != null)
                {
                    if(customDataTables.Tables["DepartmentDetails"].Rows.Count > 0)
                    {
                        int numberOfDays = DateTime.DaysInMonth(Year, Month);

                        var departmentDetaislEnum = customDataTables.Tables["DepartmentDetails"].AsEnumerable();
                        var attandanceEnum = __attendanceData.AsEnumerable().GroupBy(a => a.Field<int>("day"));

                        foreach(DataRow departmentRow in customDataTables.Tables["Departments"].Rows)
                        {
                            var Row = customDataTables.Tables["rptTable"].NewRow();
                            Row["CityID"] = departmentRow.Field<string>("CityID");
                            Row["City"] = departmentRow.Field<string>("City");
                            Row["DeptID"] = departmentRow.ItemArray[0].ToString();  // departmentRow.Field<string>("Code").ToString( );
                            Row["DepartmentName"] = departmentRow.Field<string>("FullName");

                            var empsIInDeparts = departmentDetaislEnum
                                    .Where(a => a.Field<int>("DeptCode").Equals(departmentRow.Field<int>("Code")));
                            for(int day = 1; day <= numberOfDays; day++)
                            {
                                string colName = day.ToString("00");
                                var reEnumAttandance = attandanceEnum
                                                    .Where(a => a.Key == int.Parse(colName))
                                                     .SingleOrDefault();

                                IEnumerable<string> empsInDeparts = null;
                                //IEnumerable<string> empsInDeparts = null; empsIInDeparts
                                //                                    .Where(a => Range.DateTime(a.Field<DateTime>("FromDate"), a.Field<Nullable<DateTime>>("ToDate") ?? DateTime.Now).Contains(new DateTime(year, month, day)))
                                //                                    .Select(a => a.Field<string>("Emp_No"));
                                if(empsIInDeparts.FirstOrDefault() != null)
                                {

                                    string expression = string.Format("#{0}# >= FromDate and FromDate <= ISNULL(ToDate,#{1}#)", (new DateTime(Year, Month, day)).ToString("yyyy/MM/dd"), DateTime.Now.ToString("yyyy/MM/dd"));
                                    var colonDt = empsIInDeparts.CopyToDataTable();
                                    empsInDeparts = colonDt.Select(expression).AsEnumerable().Select(a => a.Field<string>("Emp_No"));

                                    if(empsInDeparts != null)
                                    {
                                        if(empsInDeparts.FirstOrDefault() != null)
                                        {
                                            empsInDeparts = empsInDeparts.Distinct();
                                        }
                                    }

                                }

                                if(empsInDeparts != null)
                                {
                                    if(reEnumAttandance != null)
                                    {
                                        var result = reEnumAttandance
                                                                      .Where(a => empsInDeparts.Contains(a.Field<string>("Emp_No"))).Select(a => a.Field<string>("Emp_No")).Distinct();
                                        if(result != null)
                                        {
                                            Row[colName] = result.Count();
                                            Row["TE_" + colName] = empsInDeparts.Count();
                                        }
                                        else
                                        {
                                            Row[colName] = result.Count();
                                            //Row["TE_" + colName] = "0";
                                            Row["TE_" + colName] = empsInDeparts.Count();
                                        }

                                    }
                                    else
                                    {
                                        Row[colName] = "0";
                                        //Row["TE_" + colName] = "0";
                                        Row["TE_" + colName] = empsInDeparts.Count();
                                    }

                                }
                                else
                                {
                                    Row[colName] = "0";
                                    //Row["TE_" + colName] = "0";
                                    Row["TE_" + colName] = empsInDeparts.Count();

                                }



                            }
                            customDataTables.Tables["rptTable"].Rows.Add(Row);
                        }
                    }
                    else
                    {
                        throw new ArgumentException("No departments details found.");

                    }
                }
                else
                {
                    throw new ArgumentException("No departments details found.");

                }
            }
            else
            {
                throw new ArgumentException("No departments found.");
            }
        }
        else
        {
            throw new ArgumentException("No departments found.");
        }
       
    }


    private DataSet GetDataTableSchema()
    {
        DataSet _dataSet = new DataSet();
        _dataSet.Tables.Add(GetCustomDt());
        return _dataSet;
    }

    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {

            string criteria = "''";
            Year = int.Parse(ddlYear.SelectedValue);
            Month = int.Parse(ddlMonth.SelectedValue);
            using(var con = DAL.GetConnection())
            {

                /* -----------------------------Getting Attendance of selected Month-------------------------------------- */
                var _attendanceData = FetchAttandanceData(con);

                /* Creating Custom Data Table for Report */

                var _tableSchema = GetDataTableSchema();

                /* -----------------------------Getting Departments Details-------------------------------------- */
                var departmentDetailsDataSource = GetDeparmentDetails(con);

                /* -----------------------------Getting List of Departments-------------------------------------- */
                var departmentsDataSource = GetDepartments(con);
                _tableSchema.Tables.Add(departmentDetailsDataSource);
                _tableSchema.Tables.Add(departmentsDataSource);


                _tableSchema.Tables[0].TableName = "rptTable";
                _tableSchema.Tables[1].TableName = "DepartmentDetails";
                _tableSchema.Tables[2].TableName = "Departments";

                /* ***************************Doing Main Calculations********************************************** */
                ProcessRecords(_tableSchema, _attendanceData, con);
                _tableSchema.Tables.Remove("DepartmentDetails");
                _tableSchema.Tables.Remove("Departments");

                ReportsClass rptClass = new ReportsClass(
                null,
                @"Rpts\attendance -Summary.rpt",
                string.Format("Employee Attendance Summary Report ({0},{1})", ddlMonth.SelectedItem.Text, ddlYear.SelectedItem.Text),
                "Leopards Courier Service Pvt. Ltd",
                (Export)0,
                Response
                );


                if(Request[ddlCity.UniqueID] == "00")
                {
                    criteria += string.Format("City : {0}", "All Cities".ToDQuote()).ToNewLine();
                }
                else
                {
                    criteria += string.Format("City : {0}", ddlCity.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();
                }

                if(Request[ddlDepartments.UniqueID] == "00")
                {
                    criteria += string.Format("Department : {0}", "All Departments".ToDQuote()).ToNewLine();
                    
                }
                else
                {
                    criteria += string.Format("Department : {0}", ddlDepartments.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();
                }


                rptClass.Criteria = criteria;


                rptClass.Data = _tableSchema.Tables["rptTable"].Copy();
                rptClass.PrintReport();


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

    private DataTable GetDeparmentDetails(MySqlConnection con)
    {
        string sqlQuery = @"SELECT  he.Emp_No,  he.DeptCode,  he.FromDate,  he.ToDate FROM hr_employeedepartmentdetails he WHERE he.`ToDate` IS NULL";

        //        string sqlQuery = @"SELECT DISTINCT deptDet.Emp_No, deptDet.DeptCode,deptDet.FromDate,deptDet.ToDate
        //FROM hr_employeeattendance attDta
        //INNER JOIN hr_employeedepartmentdetails deptDet ON attDta.emp_no = deptDet.Emp_No
        //INNER JOIN hr_department dept ON deptDet.DeptCode = dept.Code
        //INNER JOIN hr_city City ON dept.city_id = City.Code
        //WHERE deptDet.ToDate IS NULL";


        return DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
    }
    private DataTable GetDepartments(MySqlConnection con)
    {
        //string sqlQuery = @"SELECT  Dept.Code,  Dept.FullName,  City.Code CityID,  City.FullName City FROM hr_department Dept  INNER JOIN hr_city City ON Dept.city_id = City.Code ";


        /* 04-Aug-2016 (B/C Status Column)
         * string sqlQuery = @"SELECT DISTINCT dept.Code, dept.FullName, City.Code CityID, City.FullName City
  FROM hr_employeeattendance attDta
  INNER JOIN hr_employeedepartmentdetails deptDet ON attDta.emp_no = deptDet.Emp_No
  INNER JOIN hr_department dept ON deptDet.DeptCode = dept.Code
  INNER JOIN hr_city City ON dept.city_id = City.Code
  WHERE deptDet.ToDate IS NULL  and MONTH(attDta.CHECKTIME) =@month AND YEAR(attDta.CHECKTIME) =@year "; */




        string sqlQuery = @"

SELECT DISTINCT
dept.`SDID` as Code,
dept.FullName,
City.Code CityID,
City.FullName City
FROM hr_employeeattendance attDta
INNER JOIN hr_employeepersonaldetail pd ON pd.`EMP_NO`=attDta.`emp_no`
INNER JOIN hr_employeedepartmentdetails deptDet ON pd.`EMP_NO` = deptDet.emp_no AND deptDet.`ToDate` IS NULL
INNER JOIN hr_subdepartment dept ON deptDet.DeptCode = dept.`SDID`
INNER JOIN hr_city City ON pd.`P_CITY_CODE` = City.Code
WHERE attDta.Status<>'D' AND  deptDet.ToDate IS NULL AND attDta.Month = @month AND attDta.Year = @year ";

        List<MySqlParameter> _params = new List<MySqlParameter>() { 
        
        new MySqlParameter("@month",Month),
        new MySqlParameter("@year",Year)
        };
        if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue!="00")
        { sqlQuery += string.Format(" AND City.Code = {0}", ddlCity.SelectedValue) ; }
        else
        {
            sqlQuery += string.Format(" AND City.Code IN (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "' )");
        }
        if(!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue!="0")
        {
            sqlQuery += " AND dept.ParentID=" + ddlPDept.SelectedValue +" ";
        }
        if(!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue!="0")
        {
            sqlQuery += " AND dept.`SDID`="+ddlDepartments.SelectedValue+" ";
        }

            //if(string.IsNullOrEmpty(ddlCity.SelectedValue))
            //{
            //    if(string.IsNullOrEmpty(ddlDepartments.SelectedValue))
            //    {
            //        sqlQuery += string.Format(" AND dept.city_id IN ({0})", StateHelper.usercities);
            //    }
            //    else
            //    {
            //        sqlQuery += string.Format(" AND  dept.city_id IN ({0}) and AND dept.Code='{1}'", StateHelper.usercities, ddlDepartments.SelectedValue.Trim());
            //    }

            //}
            //else
            //{
            //    if(string.IsNullOrEmpty(ddlDepartments.SelectedValue))
            //    {
            //        sqlQuery += string.Format(" AND dept.city_id IN ({0}) and dept.city_id ='{1}'", StateHelper.usercities, ddlCity.SelectedValue.Trim());
            //    }
            //    else
            //    {
            //        sqlQuery += string.Format(" AND  dept.city_id IN ({0}) and dept.city_id ='{2}' AND dept.Code='{1}'", StateHelper.usercities, ddlDepartments.SelectedValue.Trim(), ddlCity.SelectedValue.Trim());
            //    }
            //}

            return DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());
    }
    private DataTable GetCustomDt()
    {
        DataTable _customDt = new DataTable();

        DataColumn _col = new DataColumn("CityID", typeof(string));
        _col.AllowDBNull = true;
        _col.DefaultValue = null;
        _customDt.Columns.Add(_col);


        _col = new DataColumn("City", typeof(string));
        _col.AllowDBNull = true;
        _col.DefaultValue = null;
        _customDt.Columns.Add(_col);

        _col = new DataColumn("DeptID", typeof(string));
        _col.AllowDBNull = true;
        _col.DefaultValue = null;
        _customDt.Columns.Add(_col);


        _col = new DataColumn("DepartmentName", typeof(string));
        _col.AllowDBNull = true;
        _col.DefaultValue = null;
        _customDt.Columns.Add(_col);

        for(int day = 1; day <= 31; day++)
        {
            _col = new DataColumn(day.ToString("00"), typeof(string));
            _col.AllowDBNull = true;
            _col.DefaultValue = "0";
            _customDt.Columns.Add(_col);

            _col = new DataColumn("TE_" + day.ToString("00"), typeof(string));
            _col.AllowDBNull = true;
            _col.DefaultValue = "0";
            _customDt.Columns.Add(_col);

        }

        _customDt.PrimaryKey = new DataColumn[] { _customDt.Columns["CityID"], _customDt.Columns["DeptID"] };

        return _customDt;
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();

    }
    protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(int.Parse(ddlYear.SelectedValue.Trim()) < StateHelper.workingdate.Year)
        {
            LCS.BindMonthDropDown(ddlMonth);
        }
        else
        {
            LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        }

        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;

    }
    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            var ParentDeptList = DAL.ExecuteDataTable(con, CommandType.Text, " SELECT PDID, PDName FROM hr_parentdepartment ");

            DataRow row = ParentDeptList.NewRow();

            row[1] = "Please Select";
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
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetDepartments(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _departmentsList = new List<CascadingDropDownNameValue>();
        string sqlQuery = @"SELECT d.Code,d.fullname DeptName FROM hr_department d INNER JOIN hr_city c ON d.city_id=c.code where d.city_id in (" + StateHelper.usercities + ") and d.city_id=@cityID";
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


    protected void ddlPDept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}