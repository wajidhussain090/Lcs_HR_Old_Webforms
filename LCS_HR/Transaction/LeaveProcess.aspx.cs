using AjaxControlToolkit;
using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Transaction_LeaveProcess : System.Web.UI.Page
{
    // Screen created by Muhammad Uzair 
    private float EmpSalary;
    private float currentSalary = 0;
    private float perdaySlary = 0;
    private float leaveCashmentAmount = 0;
    private int totalLeaves = 0;
    private int balanceLeave = 0;
    private int cashableLeaves = 0;
    private int CashAbleQouta = 0;
    private int totalMonth = 0;
    private DataTable TempDataTable = new DataTable();
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Leave Process";
        DataRow dr = LCS.checkrights("003", "003", "021"); page_id = "003003021";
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
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {
                    GetData();
                    dept_CheckedChanged(null, null);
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

    private void genrateColumnIntempDataTable()
    {       // by uzair
        TempDataTable.Columns.Add("city", typeof(string));
        TempDataTable.Columns.Add("emp_no", typeof(string));
        TempDataTable.Columns.Add("APPOINT_DATE", typeof(DateTime));
        TempDataTable.Columns.Add("Name", typeof(string));
        TempDataTable.Columns.Add("fatherName", typeof(string));
        TempDataTable.Columns.Add("designation", typeof(string));
        TempDataTable.Columns.Add("NIC_No", typeof(string));
        TempDataTable.Columns.Add("Depart", typeof(string));
        TempDataTable.Columns.Add("leaves", typeof(int));
        TempDataTable.Columns.Add("basicSalary", typeof(decimal));
        TempDataTable.Columns.Add("GrossPay", typeof(decimal));
        TempDataTable.Columns.Add("leave_enchash", typeof(decimal));
        TempDataTable.Columns.Add("total_amount", typeof(decimal));
        TempDataTable.Columns.Add("mode", typeof(string));
        TempDataTable.Columns.Add("createDate", typeof(string));
        TempDataTable.Columns.Add("comments", typeof(string));
        TempDataTable.Columns.Add("LeMonth", typeof(int));
        TempDataTable.Columns.Add("LeYear", typeof(int));

    }
    private void DeleteExistingEmployee()
    {
        string query = $@"DELETE l FROM `hr_leave_encashment` l 
                    INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=l.`Emp_No`
                    INNER JOIN hr_employeedepartmentdetails pd ON pd.`Emp_No`=p.`EMP_NO` AND pd.`ToDate` IS NULL
                    INNER JOIN hr_subdepartment sd ON sd.`SDID` = pd.`DeptCode`
                    INNER JOIN hr_parentdepartment dp ON dp.PDID=sd.ParentID
                    INNER JOIN hr_city c ON c.`Code`=l.`City`
                    WHERE  LEMonth =@month  AND LEYear =@Lyear";



        if (emp.Checked)
        { query += " AND l.`Emp_No`='" + txtEmployeeCode.Text.Trim() + "' "; }
        else
        {
            if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
            {
                query += " AND c.`RZoneCode`='" + ddlZone.SelectedValue + "' ";
            }

            if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
            {
                query += " AND c.`Code`='" + ddlCity.SelectedValue + "' ";
            }
            else
            {
                query += " AND c.`Code` IN ( SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "' ) ";
            }
            if(!string.IsNullOrEmpty(ddlBU.SelectedValue) && ddlBU.SelectedValue!="0")
            {
                query += " AND dp.BUID=" + ddlBU.SelectedValue + " ";
            }
            if (!string.IsNullOrEmpty(ddlDepartment.SelectedValue) && ddlDepartment.SelectedValue != "0")
            {
                query += " AND sd.`ParentID`=" + ddlDepartment.SelectedValue + "";
            }
            if (!string.IsNullOrEmpty(ddlSubDepartments.SelectedValue) && ddlSubDepartments.SelectedValue != "0")
            {
                query += " AND sd.`SDID`=" + ddlSubDepartments.SelectedValue + "";
            }
        }


        List<MySqlParameter> paramaters = new List<MySqlParameter>() {
                new MySqlParameter("@month", 7),
                new MySqlParameter("@Lyear", ddlYear.Text) };

        using (var con = DAL.GetConnection())
        {
            int NoOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, query, paramaters.ToArray());
            //if (NoOfRowsInserted <= 0)
            //{
            //    throw new ArgumentException("Error while deleting data from the database.");
            //}
        }
    }
    private DataTable ProcessLeave(DataTable dt)
    {

        string from = int.Parse(ddlYear.Text) - 1 + "-07-01";
        string to = ddlYear.Text + "-06-30";
        string query;


        if (dt.Rows.Count > 0)
        {
            using (var con = DAL.GetConnection())
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataTable salary = new DataTable();
                    // salary = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT FixGrossSalary('" + dt.Rows[i]["EMP_NO"] + "') AS 'gross Salary' ");
                    salary = DAL.ExecuteDataTable(con, CommandType.Text,
    "SELECT CASE " +
    "WHEN '" + dt.Rows[i]["EMP_NO"] + "' IN ('00000000038860', '00000000042558') THEN " +
    "(SELECT TotalFixedGross FROM hr_employeepersonaldetail WHERE emp_no = '" + dt.Rows[i]["EMP_NO"] + "') " +
    "ELSE FixGrossSalary('" + dt.Rows[i]["EMP_NO"] + "') " +
    "END AS `gross Salary`");


                    EmpSalary = float.Parse(salary.Rows[0][0].ToString());
                    salary = new DataTable();
                    //salary = DAL.ExecuteDataTable(con, CommandType.Text, " SELECT `GetCurrentSalary`('" + dt.Rows[i]["EMP_NO"] + "','" + DateTime.Now.ToString("yyyy-MM-dd") + "') ;");
                    salary = DAL.ExecuteDataTable(con, CommandType.Text,
    "SELECT newbasicsalary as BasicSalary FROM hr_employeepersonaldetail WHERE emp_no = '" + dt.Rows[i]["EMP_NO"] + "' AND left_date IS NULL;");

                    currentSalary = float.Parse(salary.Rows[0][0].ToString());
                    query = @"SELECT
                        ab.EMP_NO
                        ,ab.NAME 
                        ,ls.Code AS LeaveCode
                        ,ls.`FullName` AS LeaveType
                        ,ls.`Total_Leaves`
                        ,IFNULL(ab.Availed_Leaves,0) AS Availed_Leaves
                        ,IFNULL((ls.`Total_Leaves`- Availed_Leaves),Total_Leaves) AS Balance_Leaves 
                        FROM hr_leavestructure ls 
                            LEFT JOIN  
                            (
                        SELECT DISTINCT emd.`EMP_NO`,emd.NAME,depart.FullName AS Dept,elr.LeaveCode 
                        -- ,elr.LeaveFromDate,elr.LeaveToDate
                        ,SUM(DATEDIFF(elr.`LeaveToDate`,elr.`LeaveFromDate`)+1) AS Availed_Leaves 
                        FROM hr_employeepersonaldetail emd
                        INNER JOIN hr_employeeleaverequest elr ON emd.`EMP_NO` =elr.`Emp_No`
                        INNER JOIN hr_employeedepartmentdetails em ON em.`Emp_No`=emd.`EMP_NO` AND em.`ToDate` IS NULL
                        INNER JOIN hr_subdepartment depart ON depart.`SDID`=em.`DeptCode`
                        WHERE 
                        elr.Emp_No = '" + dt.Rows[i]["EMP_NO"] + "' AND elr.`LeaveFromDate` BETWEEN '" + from + "' AND '" + to + "'  GROUP BY elr.Emp_No, elr.LeaveCode ) AS ab ON ab.LeaveCode = ls.Code WHERE ls.Code ='001' ";

                    DataTable leaves = DAL.ExecuteDataTable(con, CommandType.Text, query);
                    if (leaves.Rows.Count > 0)
                    {
                       
                            perdaySlary = currentSalary / 30;
                            if (EmpSalary >= 50000)
                            {
                                if (Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"].ToString()) < Convert.ToDateTime(from))
                                {
                                    totalMonth = int.Parse(dt.Rows[i]["Month"].ToString());
                                    totalLeaves = int.Parse(leaves.Rows[0]["Total_Leaves"].ToString());
                                    balanceLeave = totalLeaves - int.Parse(leaves.Rows[0]["Availed_Leaves"].ToString());
                                    CashAbleQouta = totalMonth < 6 ? 0 : totalLeaves / 2;
                                    cashableLeaves = balanceLeave >= CashAbleQouta ? CashAbleQouta : balanceLeave;
                                    leaveCashmentAmount = cashableLeaves * perdaySlary;

                                }
                                else
                                {
                                    totalMonth = int.Parse(dt.Rows[i]["Month"].ToString());
                                    totalLeaves = totalMonth * 2;
                                    CashAbleQouta = totalMonth < 6 ? 0 : totalLeaves / 2;
                                    balanceLeave = totalLeaves - int.Parse(leaves.Rows[0]["Availed_Leaves"].ToString());
                                    cashableLeaves = balanceLeave >= CashAbleQouta ? CashAbleQouta : balanceLeave;
                                    leaveCashmentAmount = perdaySlary * cashableLeaves;
                                }

                                //TempDataTable.Rows.Add(dt.Rows[i]["city"], dt.Rows[i]["EMP_NO"], dt.Rows[i]["APPOINT_DATE"], dt.Rows[i]["NAME"], dt.Rows[i]["F_NAME"],
                                //dt.Rows[i]["Design"], dt.Rows[i]["NIC_NO"], dt.Rows[i]["Department"], cashableLeaves, currentSalary, EmpSalary,
                                //leaveCashmentAmount, leaveCashmentAmount, 'C', DateTime.Now.ToString("yyyy-MM-dd"), "Leave Encashment of " + ddlYear.Text,
                                //7, int.Parse(ddlYear.Text));
                            }
                            else
                            {
                                if (Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"].ToString()) < Convert.ToDateTime(from))
                                {
                                    totalLeaves = int.Parse(leaves.Rows[0]["Total_Leaves"].ToString());
                                    balanceLeave = totalLeaves - int.Parse(leaves.Rows[0]["Availed_Leaves"].ToString());
                                    cashableLeaves = balanceLeave;
                                    leaveCashmentAmount = perdaySlary * cashableLeaves;
                                }
                                else
                                {
                                    totalMonth = int.Parse(dt.Rows[i]["Month"].ToString());

                                    totalLeaves = totalMonth * 2;
                                    balanceLeave = totalLeaves - int.Parse(leaves.Rows[0]["Availed_Leaves"].ToString());
                                    cashableLeaves = balanceLeave;
                                    leaveCashmentAmount = perdaySlary * cashableLeaves;
                                }
                                //TempDataTable.Rows.Add(dt.Rows[i]["city"], dt.Rows[i]["EMP_NO"], dt.Rows[i]["APPOINT_DATE"], dt.Rows[i]["NAME"], dt.Rows[i]["F_NAME"],
                                //dt.Rows[i]["Design"], dt.Rows[i]["NIC_NO"], dt.Rows[i]["Department"], cashableLeaves, currentSalary, EmpSalary,
                                //leaveCashmentAmount, leaveCashmentAmount, 'C', DateTime.Now.ToString("yyyy-MM-dd"), "Leave Encashment of " + ddlYear.Text,
                                //7, int.Parse(ddlYear.Text));
                            }

                                TempDataTable.Rows.Add(dt.Rows[i]["city"], dt.Rows[i]["EMP_NO"], dt.Rows[i]["APPOINT_DATE"], dt.Rows[i]["NAME"], dt.Rows[i]["F_NAME"],
                                dt.Rows[i]["Design"], dt.Rows[i]["NIC_NO"], dt.Rows[i]["Department"], cashableLeaves, currentSalary, EmpSalary,
                                leaveCashmentAmount, leaveCashmentAmount, 'C', DateTime.Now.ToString("yyyy-MM-dd"), "Leave Encashment of "+ from +"-"+ to ,
                                7, int.Parse(ddlYear.Text));
                    }
                }
            }
        }
        return TempDataTable;
    }
    protected void btnUpload_Click(object sender, EventArgs e)
    {
        DataTable empData = new DataTable();
        string from = int.Parse(ddlYear.Text) - 1 + "-07-01";
        string to = ddlYear.Text + "-06-30";
        string jan = ddlYear.Text + "-01-01";
        MySqlTransaction _transaction = null;
        try
        {


            using (var con = DAL.GetConnection())
            {

                string sqlQuery = $@"SELECT distinct
                                rz.`FullName` AS  Zone ,
                                c.`Code` AS city ,
                                p.`EMP_NO`,
                                p.`APPOINT_DATE`,
                                p.`NAME`,
                                p.`F_NAME`,
                                j.`FullName` AS Design,
                                p.`NIC_NO`,
                                dept.`FullName` AS Department ,
                                dept.`SDID` AS `Code`,
                                p.`EMPLOYEE_TYPE`,
                                p.`IsConfirmed`,
                                p.`JobTypeId`,
                                IF(DAY(p.`APPOINT_DATE`)>15,TIMESTAMPDIFF(MONTH,p.`APPOINT_DATE`, '{to}'  ),TIMESTAMPDIFF(MONTH,p.`APPOINT_DATE`,'{to}' )+1) AS 'Month' 
                                FROM `hr_employeepersonaldetail` p 
                                INNER JOIN  hr_city c ON c.`Code`=p.`P_CITY_CODE`
                                INNER JOIN  hr_regionalzones rz ON rz.`Code`=c.`RZoneCode`
                                INNER JOIN `hr_employeedepartmentdetails` empd ON empd.`Emp_No`=p.`EMP_NO` AND empd.`ToDate` IS NULL
                                INNER JOIN `hr_subdepartment` dept ON dept.`SDID`=empd.`DeptCode`
                                INNER JOIN `hr_parentdepartment` pd ON pd.`PDID`=dept.`ParentID`
                                INNER JOIN  `hr_employeejobdetails` ej ON ej.`Emp_No`=p.`EMP_NO` AND ej.`EffectiveTo` IS NULL
                                INNER JOIN `hr_jobs` j ON j.`Code`=ej.`JobCode` 
                                WHERE p.`LEFT_DATE` IS NULL AND p.EMPLOYEE_TYPE IN ('001','003') 
                                AND p.`JobTypeId`=1
                                AND p.IsConfirmed=1 
                              -- AND p.`APPOINT_DATE` <= '{jan}' 
                                ";

                if (emp.Checked)
                {
                    sqlQuery += " AND p.`EMP_NO`='" + txtEmployeeCode.Text.Trim() + "' ";
                }
                else
                {
                    if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                    {
                        sqlQuery += " AND rz.`Code`='" + ddlZone.SelectedValue + "' ";
                    }
                    if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
                    {
                        sqlQuery += " AND p.`P_CITY_CODE`='" + ddlCity.SelectedValue + "' ";
                    }
                    else
                    {
                        sqlQuery += " AND p.`P_CITY_CODE` IN ( SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "' ) ";
                    }

                    if (!string.IsNullOrEmpty(ddlBU.SelectedValue) && ddlBU.SelectedValue != "0")
                    {
                        sqlQuery += " AND pd.`BUID`=" + ddlBU.SelectedValue + " ";
                    }
                    if (!string.IsNullOrEmpty(ddlDepartment.SelectedValue) && ddlDepartment.SelectedValue != "0")
                    {
                        sqlQuery += " AND pd.`PDID`=" + ddlDepartment.SelectedValue + " ";
                    }
                    if (!string.IsNullOrEmpty(ddlSubDepartments.SelectedValue) && ddlSubDepartments.SelectedValue != "0")
                    {
                        sqlQuery += " AND dept.`SDID`=" + ddlSubDepartments.SelectedValue + " ";
                    }

                }
                sqlQuery += "  HAVING `Month` > 5 ;";

              //  var emps = con.Query<EmployeeData>(sqlQuery).ToList();               
              
                empData = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);

                genrateColumnIntempDataTable();

                if (empData != null)
                {
                    if (empData.Rows.Count > 0)
                    {
                        int result = 0;
                      //  _transaction = con.BeginTransaction();
                        DeleteExistingEmployee();
                        DataTable d = ProcessLeave(empData);
                        result += MasterDetailEntry(d,con).Result;
                        if (result > 0)
                        {
                            message(result + " Records process ", false);
                          //  _transaction.Commit();
                        }
                        else
                        {
                            throw new ArgumentException("Error while inserting data in the database.");
                        }
                    }
                    else
                    {
                        throw new ArgumentException("No record found");
                    }
                }
                else
                {
                    throw new ArgumentException("No record found");
                }

            }
        }
        catch (ArgumentException ex)
        {

            try
            {
                if (_transaction != null)
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
                            _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }

            message(ex.Message, true);
        }
        catch (MySqlException ex)
        {
            try
            {
                if (_transaction != null)
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
                            _transaction.Rollback();

            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Database Error", true);

        }
        catch (Exception ex)
        {
            try
            {
                if (_transaction != null)
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
                            _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }

    }
    public async Task<int> MasterDetailEntry(DataTable dt, MySqlConnection con)
    {


        int result = 0;
        var trans = con.BeginTransactionAsync().Result;
        try
        {
            if (TempDataTable.Rows.Count > 0)
            {
                List<EmpolyeesLeaveProcessDataModel> objectLeaveProcess = new List<EmpolyeesLeaveProcessDataModel>();
                objectLeaveProcess = (from DataRow dr in dt.Rows
                                      select new EmpolyeesLeaveProcessDataModel()
                                      {
                                          city = dr["city"].ToString(),
                                          empNo = dr["emp_no"].ToString(),
                                          ApointDate = Convert.ToDateTime(dr["APPOINT_DATE"].ToString()).ToString("yyyy-MM-dd"),
                                          Name = dr["Name"].ToString(),
                                          Father_Name = dr["fatherName"].ToString(),
                                          designation = dr["designation"].ToString(),
                                          Nic_NO = dr["NIC_No"].ToString(),
                                          department = dr["Depart"].ToString(),
                                          leaves = Convert.ToInt32(dr["leaves"].ToString()),
                                          BasicSalary = Convert.ToDecimal(dr["basicSalary"].ToString()),
                                          GrossPay = Convert.ToDecimal(dr["GrossPay"].ToString()),
                                          leave_encashment = Convert.ToDecimal(dr["leave_enchash"].ToString()),
                                          Total_Amount = Convert.ToDecimal(dr["total_amount"].ToString()),
                                          mode = dr["mode"].ToString(),
                                          createOn = dr["createDate"].ToString(),
                                          comments = dr["comments"].ToString(),
                                          leaveMonth = 7,
                                          leaveYear = int.Parse(dr["LeYear"].ToString())
                                      }).ToList();


                string query = string.Empty;
                query = @"Replace INTO `hr_leave_encashment` 
                    (City,Emp_No,Appoint_Date,`Name`,FatherName,Designation,NIC_NO,Department,
                    `leaves`,BasicSalary,GrossSalary,Leave_Encashment,Total_Amount,`Mode`,CreatedOn,
                    Comments,LEMonth,LEYear)
                    VALUES 
                    (@City,@Emp_No,@Appoint_Date,@Name,@FatherName,@Designation,@NIC_NO,@Department,
                    @leaves,@BasicSalary,@GrossSalary,@Leave_Encashment,@Total_Amount,@Mode,@CreatedOn,
                     @Comments,@LEMonth,@LEYear)";

                result = await con.ExecuteAsync(query, objectLeaveProcess.Select(x => new
                {
                    @city = x.city,
                    @Emp_No = x.empNo,
                    @Appoint_Date = x.ApointDate,
                    @Name = x.Name,
                    @FatherName = x.Father_Name,
                    @Designation = x.designation,
                    @NIC_NO = x.Nic_NO,
                    @Department = x.department,
                    @leaves = x.leaves,
                    @BasicSalary = x.BasicSalary,
                    @GrossSalary = x.GrossPay,
                    @Leave_Encashment = x.leave_encashment,
                    @Total_Amount = x.Total_Amount,
                    @Mode = x.mode,
                    @CreatedOn = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss"),
                    @Comments = x.comments,
                    @LEMonth = x.leaveMonth,
                    @LEYear = x.leaveYear

                }), transaction: trans, commandTimeout: int.MaxValue);

                trans.Commit();
                con.CloseAsync().Wait();
            }
        }
        catch (MySqlException ex)
        {
            trans.Rollback();
            con.CloseAsync().Wait();
            throw ex;
        }
        catch (Exception ex)
        {
            trans.Rollback();
            con.CloseAsync().Wait();
            throw ex;
        }

        return result;

        #region old code for insert 
        //MySqlConnection myCon = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);
        //int NumberOfRecordsInserted = 0;
        //try
        //{
        //    for (int i = 0; i < dt.Rows.Count; i++)
        //    {
        //        if (myCon.State != ConnectionState.Open)
        //            myCon.Open();
        //        string _sqlQuery = $@"INSERT INTO `hr_leave_encashment` 
        //                        (City,Emp_No,Appoint_Date,`Name`,FatherName,Designation,NIC_NO,Department,
        //                        `leaves`,BasicSalary,GrossSalary,Leave_Encashment,Total_Amount,`Mode`,CreatedOn,
        //                        Comments,LEMonth,LEYear)
        //                        VALUES
        //                        ('{dt.Rows[i]["city"]}','{dt.Rows[i]["emp_no"]}','{Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"]).ToString("yyyy-MM-dd")}',
        //                        '{dt.Rows[i]["Name"]}','{dt.Rows[i]["fatherName"]}','{dt.Rows[i]["designation"]}','{dt.Rows[i]["NIC_No"]}',
        //                        '{dt.Rows[i]["Depart"]}','{dt.Rows[i]["leaves"]}','{dt.Rows[i]["basicSalary"]}','{dt.Rows[i]["GrossPay"]}',
        //                        '{dt.Rows[i]["leave_enchash"]}','{dt.Rows[i]["total_amount"]}','{dt.Rows[i]["mode"]}','{dt.Rows[i]["createDate"]}',
        //                        '{dt.Rows[i]["comments"]}','{dt.Rows[i]["LeMonth"]}','{dt.Rows[i]["LeYear"]}')";

        //        int noOfRowsInserted = DAL.ExecuteNonQuery(myCon, CommandType.Text, _sqlQuery);
        //        NumberOfRecordsInserted += noOfRowsInserted;
        //        if (myCon.State != ConnectionState.Closed)
        //            myCon.Close();
        //        if (noOfRowsInserted == -1)
        //            throw new ArgumentException("Error while inserting data in the database.");
        //    }
        //}
        //catch (ArgumentException ex)
        //{

        //    ErrorLogger.LogError(ex);
        //    throw;
        //}
        //catch (MySqlException ex)
        //{
        //    ErrorLogger.LogError(ex);
        //    throw;
        //}
        //catch (Exception ex)
        //{
        //    ErrorLogger.LogError(ex);
        //    throw;
        //}
        //return NumberOfRecordsInserted;
        #endregion
    }
    protected void dept_CheckedChanged(object sender, EventArgs e)
    {
        rowZone.Visible = true;
        rowCity.Visible = true;
        rowDept.Visible = true;
        rowDiv.Visible = true;
        rowEmp.Visible = false;
        rowSubDept.Visible = true;
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtEmployeeDescription.Enabled = StateHelper.user_role == "021" ? false : true;
    }
    protected void emp_CheckedChanged(object sender, EventArgs e)
    {
        rowZone.Visible = false;
        rowCity.Visible = false;
        rowDept.Visible = false;
        rowDiv.Visible = false;
        rowSubDept.Visible = false;
        rowEmp.Visible = true;
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtEmployeeDescription.Enabled = StateHelper.user_role == "021" ? false : true;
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

    private void CleanUp()
    {
        txtEmployeeDescription.Clear();
        txtEmployeeCode.Clear();
        txtEmployeeDescription.Focus();
    }
    private void GetData()
    {
        LCS.BindYearDropDown(ddlYear);
        // LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        BindBussinessUnitCombo();
    }
    private void BindBussinessUnitCombo()
    {

        using (var _connection = DAL.GetConnection())
        {
            DataTable bussinessUnit = LCS.GetBussinessUnit(_connection);
            DataRow row = bussinessUnit.NewRow();
            row[1] = "Please Select";
            row[0] = "0";
            bussinessUnit.Rows.InsertAt(row, 0);
            if (bussinessUnit != null)
            {
                ddlBU.DataTextField = "Name";
                ddlBU.DataValueField = "BUID";
                ddlBU.DataSource = bussinessUnit;
                ddlBU.DataBind();
            }
        }
    }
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
    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            var ParentDeptList = LCS.GetParentDepartmentsByID(con, 1, Convert.ToInt32(ddlBU.SelectedValue.Trim()), true);


            ddlDepartment.DataTextField = "PDName";
            ddlDepartment.DataValueField = "PDID";
            ddlDepartment.DataSource = ParentDeptList;
            ddlDepartment.DataBind();


        }
    }
    private void BindSubDept()
    {
        using (var con = DAL.GetConnection())
        {

            var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(ddlDepartment.SelectedValue.Trim()), true);

            SubDeptList.Rows[0]["FullName"] = "All";
            ddlSubDepartments.DataTextField = "FullName";
            ddlSubDepartments.DataValueField = "SDID";
            ddlSubDepartments.DataSource = SubDeptList;
            ddlSubDepartments.DataBind();


        }
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl);
    }
    protected void ddlBU_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindParentDept();
    }
    protected void ddlDepartment_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();

    }

    public class EmpolyeesLeaveProcessDataModel
    {
        public string city { get; set; }
        public string empNo { get; set; }
        public string ApointDate { get; set; }
        public string Name { get; set; }
        public string Father_Name { get; set; }
        public string designation { get; set; }
        public string Nic_NO { get; set; }
        public string department { get; set; }
        public int leaves { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal GrossPay { get; set; }
        public decimal leave_encashment { get; set; }
        public decimal Total_Amount { get; set; }
        public string mode { get; set; }
        public string createOn { get; set; }
        public string comments { get; set; }
        public int leaveMonth { get; set; }
        public int leaveYear { get; set; }

    }

    public class EmployeeData
    {
        public string Zone { get; set; }
        public string city { get; set; }
        public string EMP_NO { get; set; }
        public string APPOINT_DATE { get; set; }
        public string NAME { get; set; }
        public string F_NAME { get; set; }
        public string Design { get; set; }
        public string NIC_NO { get; set; }
        public string Department { get; set; }
        public string Code { get; set; }
        public string EMPLOYEE_TYPE { get; set; }
        public string IsConfirmed { get; set; }
        public string JobTypeId { get; set; }
        public string Month { get; set; }
    }


}
