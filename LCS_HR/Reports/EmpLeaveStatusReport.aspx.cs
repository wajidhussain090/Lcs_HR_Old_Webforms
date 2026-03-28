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
public partial class Reports_EmpLeaveStatusReport : System.Web.UI.Page
{

    string page_id = "";
    private DataTable tempDataTable = new DataTable();

    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Leave Status Report";
        DataRow dr = LCS.checkrights("004", "001", "028"); page_id = "004001028";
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

    private void genrateColumnIntempDataTable()
    {       // by uzair
        tempDataTable.Columns.Add("EMP_NO", typeof(string));
        tempDataTable.Columns.Add("NAME", typeof(string));
        tempDataTable.Columns.Add("Department", typeof(string));
        tempDataTable.Columns.Add("ELReq_No", typeof(string));
        tempDataTable.Columns.Add("LeaveCode", typeof(string));
        tempDataTable.Columns.Add("LeaveType", typeof(string));
        tempDataTable.Columns.Add("RequestDate", typeof(string));
        tempDataTable.Columns.Add("LeaveFromDate", typeof(string));
        tempDataTable.Columns.Add("LeaveToDate", typeof(string));
        tempDataTable.Columns.Add("Reason", typeof(string));
        tempDataTable.Columns.Add("Availed_Leaves", typeof(int));
        tempDataTable.Columns.Add("Total_Leaves", typeof(int));
        tempDataTable.Columns.Add("Balance_Leaves", typeof(int));

    }

    private void genrateMonthWiseDataTable()
    {
        string[] StartFiscalYear = ddlYear.SelectedItem.Text.Split('-');
        string fiscalSDate = StartFiscalYear[0].ToString() + "-07-01";
        string fiscalESDate = StartFiscalYear[1].ToString() + "-06-30";

        var start = new DateTime(int.Parse(StartFiscalYear[0].ToString()), 7, 1);
        var end = DateTime.Now;

        end = new DateTime(end.Year, end.Month, DateTime.DaysInMonth(end.Year, end.Month));

        var diff = Enumerable.Range(0, Int32.MaxValue)
                             .Select(e => start.AddMonths(e))
                             .TakeWhile(e => e <= end)
                             .Select(e => e.ToString("MMMM"));




        tempDataTable.Columns.Add("EMP_NO", typeof(string));
        tempDataTable.Columns.Add("NAME", typeof(string));
        // set end-date to end of month
        foreach (var item in diff)
        {
            tempDataTable.Columns.Add(item, typeof(int));
        }
        /*
        tempDataTable.Columns.Add("July", typeof(int));
        tempDataTable.Columns.Add("Agust", typeof(int));
        tempDataTable.Columns.Add("Sep", typeof(int));
        tempDataTable.Columns.Add("Oct", typeof(int));
        tempDataTable.Columns.Add("Nov", typeof(int));
        tempDataTable.Columns.Add("Dec", typeof(int));
        tempDataTable.Columns.Add("Jan", typeof(int));
        tempDataTable.Columns.Add("Feb", typeof(int));
        tempDataTable.Columns.Add("March", typeof(int));
        tempDataTable.Columns.Add("April", typeof(int));
        tempDataTable.Columns.Add("May", typeof(int));
        tempDataTable.Columns.Add("June", typeof(int)); */
        tempDataTable.Columns.Add("Total", typeof(int));

    }


    private void genrateBalanceDataTable()
    {
        tempDataTable.Columns.Add("Zone", typeof(string));
        tempDataTable.Columns.Add("City", typeof(string));
        tempDataTable.Columns.Add("EmpNo", typeof(string));
        tempDataTable.Columns.Add("Name", typeof(string));
        tempDataTable.Columns.Add("Department", typeof(string));
        tempDataTable.Columns.Add("LeaveCode", typeof(string));
        tempDataTable.Columns.Add("LeaveType", typeof(string));
        tempDataTable.Columns.Add("Leave_Quota", typeof(int));
        tempDataTable.Columns.Add("Cashable_Leaves_Quota", typeof(int));
        tempDataTable.Columns.Add("Availed_Leaves", typeof(int));
        tempDataTable.Columns.Add("Total_Balance_Leaves", typeof(int));
        tempDataTable.Columns.Add("Balance_Cashable_Leaves", typeof(int));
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

                    GetData();
                    buttonscheck();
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
    private void GetData()
    {
        LCS.BindFiscalYearDropDown(ddlYear);
        BindBussinessUnitCombo();
        //BindExtraTypeDDL();
        //LCS.BindYearDropDown(ddlYear);
        //LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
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
                ddlBU.DataTextField = "Name";
                ddlBU.DataValueField = "BUID";
                ddlBU.DataSource = bussinessUnit;
                ddlBU.DataBind();
            }
        }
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


            ddlSubDepartments.DataTextField = "FullName";
            ddlSubDepartments.DataValueField = "SDID";
            ddlSubDepartments.DataSource = SubDeptList;
            ddlSubDepartments.DataBind();


        }
    }

    //protected void BindExtraTypeDDL()
    //{
    //    using (var con = DAL.GetConnection())
    //    {
    //        DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT ETId,`ExtraType` FROM `hr_extratype` WHERE `IsDeleted` = 0;");
    //        if (dt != null)
    //        {
    //            DataRow toInsert = dt.NewRow();
    //            toInsert[0] = 0;
    //            toInsert[1] = "All";
    //            dt.Rows.InsertAt(toInsert, 0);

    //            if (dt.Rows.Count > 0)
    //            {
    //                ddlExtraType.DataSource = dt;

    //                ddlExtraType.DataTextField = "ExtraType";
    //                ddlExtraType.DataValueField = "ETId";
    //                ddlExtraType.DataBind();
    //            }

    //        }


    //    }
    //}


    private void EmployeeLeaveBalance(
    DataTable dt,
    DateTime fiscalFrom,
    DateTime fiscalTo)
    {
        using (var con = DAL.GetConnection())
        {
            // =====================================================
            // 1. Load Salaries (ONE TIME)
            // =====================================================
            DataTable salaryDT = DAL.ExecuteDataTable(
                con,
                CommandType.Text,
                "SELECT EMP_NO, FixGrossSalary as GrossSalary FROM hr_employeepersonaldetail where left_date is null;"
            );

            Dictionary<string, float> salaryDict = salaryDT.AsEnumerable()
                .ToDictionary(
                    r => r["EMP_NO"].ToString(),
                    r => Convert.ToSingle(r["GrossSalary"])
                );

            // =====================================================
            // 2. Selected Leave Codes
            // =====================================================
            string leaveCodes = string.Join(",",
                cblemps.Items.Cast<ListItem>()
                .Where(i => i.Selected)
                .Select(i => i.Value));

            if (string.IsNullOrEmpty(leaveCodes))
                return;

            // =====================================================
            // 3. Load Leaves (ONE TIME)
            // =====================================================
            string leaveQuery = string.Format(@"
    SELECT
        e.EMP_NO,
        e.NAME,
        ls.Code AS LeaveCode,
        ls.FullName AS LeaveType,
        ls.Total_Leaves,
        IFNULL(SUM(DATEDIFF(elr.LeaveToDate, elr.LeaveFromDate) + 1), 0) AS Availed_Leaves,
        ls.Total_Leaves 
            - IFNULL(SUM(DATEDIFF(elr.LeaveToDate, elr.LeaveFromDate) + 1), 0) AS Balance_Leaves
    FROM hr_employeepersonaldetail e
    CROSS JOIN hr_leavestructure ls
    LEFT JOIN hr_employeeleaverequest elr
        ON elr.Emp_No = e.EMP_NO
       AND elr.LeaveCode = ls.Code
       AND elr.LeaveFromDate BETWEEN @from AND @to
    WHERE ls.Code IN ({0})
      AND e.left_date IS NULL
    GROUP BY e.EMP_NO, ls.Code
", leaveCodes);


            DataTable leaveDT = DAL.ExecuteDataTable(
                con,
                CommandType.Text,
                leaveQuery,
                new MySqlParameter("@from", fiscalFrom),
                new MySqlParameter("@to", fiscalTo)
            );

            Dictionary<string, List<DataRow>> leaveLookup =
                leaveDT.AsEnumerable()
                    .GroupBy(r => r["EMP_NO"].ToString())
                    .ToDictionary(g => g.Key, g => g.ToList());

            // =====================================================
            // 4. Process Employees
            // =====================================================
            foreach (DataRow emp in dt.Rows)
            {
                string empNo = emp["EMP_NO"].ToString();
                if (!leaveLookup.ContainsKey(empNo))
                    continue;

                DateTime appointDate = Convert.ToDateTime(emp["APPOINT_DATE"]);
                bool confirmed = emp["IsConfirmed"].ToString() == "1";
                bool permanent = emp["JobTypeId"].ToString() == "1";
                bool married = emp["MARITAL_STATUS"].ToString() == "M";
                string gender = emp["GENDER"].ToString();

                float salary = salaryDict.ContainsKey(empNo)
                    ? salaryDict[empNo]
                    : 0;

                int monthsApart = (fiscalTo.Year - appointDate.Year) * 12
                                + fiscalTo.Month - appointDate.Month;

                if (appointDate.Day <= 15)
                    monthsApart++;

                foreach (DataRow leave in leaveLookup[empNo])
                {
                    string code = leave["LeaveCode"].ToString();
                    string type = leave["LeaveType"].ToString();
                    int total = Convert.ToInt32(leave["Total_Leaves"]);
                    int availed = Convert.ToInt32(leave["Availed_Leaves"]);
                    int balance = total - availed;
                    int quota = 0;
                    int cashable = 0;

                    switch (code)
                    {
                        case "001": // Annual
                            total = appointDate < fiscalFrom ? total : monthsApart * 2;
                            balance = total - availed;

                            if (confirmed && permanent)
                            {
                                quota = salary >= 50000 ? total / 2 : total;
                                cashable = Math.Max(0, Math.Min(balance, quota));
                            }
                            break;

                        case "002": // Casual
                            if (appointDate >= fiscalFrom)
                                total = (int)Math.Round(monthsApart * (8f / 12f));
                            balance = total - availed;
                            break;

                        case "003": // Paternity
                            if (!(married && gender == "M"))
                                total = availed = balance = 0;
                            break;

                        case "004":
                        case "009": // Maternity
                            if (!(married && gender == "F"))
                                total = availed = balance = 0;
                            break;

                        default:
                            balance = total - availed;
                            break;
                    }

                    tempDataTable.Rows.Add(
                        emp["Zone"],
                        emp["City"],
                        empNo,
                        emp["NAME"],
                        emp["Department"],
                        code,
                        type,
                        total,
                        quota,
                        availed,
                        balance,
                        cashable
                    );
                }
            }
        }
    }


    //private void employeeLeaveBalance(DataTable dt,string fiscaldat1, string fiscaldate2)
    //{
    //    float EmpSalary = 0;
    //    float perdaySalry = 0;
    //    int cashableLeave = 0;
    //    int totalleaved = 0;
    //    int balanceLeave = 0;
    //    int CashAbleQouta = 0;
    //    string query = "";
    //    string jan = StartFiscalYear[1]+ "-01-01";
    //    if(dt.Rows.Count>0)
    //    {
    //        using (var con = DAL.GetConnection())
    //        {
    //            for (int i = 0; i < dt.Rows.Count; i++)
    //            {
    //                DataTable salary = new DataTable();
    //                salary = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT FixGrossSalary('"+ dt.Rows[i]["EMP_NO"] + "') AS 'gross Salary' "); 
    //                EmpSalary = float.Parse(salary.Rows[0][0].ToString());

    //                query = @"SELECT
    //                        ab.EMP_NO
    //                        ,ab.NAME 
    //                        ,ls.Code AS LeaveCode
    //                        ,ls.`FullName` AS LeaveType
    //                        ,ls.`Total_Leaves`
    //                        ,IFNULL(ab.Availed_Leaves,0) AS Availed_Leaves
    //                        ,IFNULL((ls.`Total_Leaves`- Availed_Leaves),Total_Leaves) AS Balance_Leaves 
    //                        FROM hr_leavestructure ls 
    //                         LEFT JOIN  
    //                         (
    //                        SELECT DISTINCT emd.`EMP_NO`,emd.NAME,depart.FullName AS Dept,elr.LeaveCode 
    //                        -- ,elr.LeaveFromDate,elr.LeaveToDate
    //                        ,SUM(DATEDIFF(elr.`LeaveToDate`,elr.`LeaveFromDate`)+1) AS Availed_Leaves 
    //                        FROM hr_employeepersonaldetail emd
    //                        INNER JOIN hr_employeeleaverequest elr ON emd.`EMP_NO` =elr.`Emp_No`
    //                         INNER JOIN hr_employeedepartmentdetails em ON em.`Emp_No`=emd.`EMP_NO` AND em.`ToDate` IS NULL
    //                        INNER JOIN hr_subdepartment depart ON depart.`SDID`=em.`DeptCode`
    //                        WHERE 
    //                        elr.Emp_No = '" + dt.Rows[i]["EMP_NO"] + "' AND elr.`LeaveFromDate` BETWEEN '"+fiscaldat1+"' AND '"+fiscaldate2+"'  GROUP BY elr.Emp_No, elr.LeaveCode ) AS ab ON ab.LeaveCode = ls.Code WHERE ls.Code IN ( ";

    //                foreach (ListItem item in cblemps.Items)
    //                {

    //                    if(item.Selected)
    //                    {
    //                        query += item.Value + ",";
    //                    }

    //                }
    //                query=query.Remove(query.Length - 1);

    //                query += " ) ;";

    //                DataTable leaves = new DataTable();
    //                leaves = DAL.ExecuteDataTable(con, CommandType.Text,query);

    //                if (leaves.Rows.Count > 0)
    //                {
    //                    for (int a = 0; a < leaves.Rows.Count; a++)
    //                    {
    //                        if (EmpSalary >= 50000)
    //                        {
    //                            if (leaves.Rows[a]["LeaveCode"].ToString() == "001")
    //                            {
    //                                if (Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"]) < Convert.ToDateTime(fiscaldat1))
    //                                {
    //                                    totalleaved = int.Parse(leaves.Rows[a]["Total_Leaves"].ToString());
    //                                    balanceLeave = totalleaved - int.Parse(leaves.Rows[a]["Availed_Leaves"].ToString());

    //                                    if (dt.Rows[i]["IsConfirmed"].ToString() == "1" && dt.Rows[i]["JobTypeId"].ToString() == "1" && dt.Rows[i]["EMPLOYEE_TYPE"].ToString() == "001" && dt.Rows[i]["EMPLOYEE_TYPE"].ToString() == "003")
    //                                    {
    //                                        CashAbleQouta = totalleaved / 2;
    //                                        if (int.Parse(leaves.Rows[a]["Balance_Leaves"].ToString()) >= 12)
    //                                        { cashableLeave = 12; }
    //                                        else { cashableLeave = int.Parse(leaves.Rows[a]["Balance_Leaves"].ToString()); }
    //                                    }
    //                                    else
    //                                    {
    //                                        cashableLeave = 0;
    //                                        CashAbleQouta = 0;
    //                                    }
    //                                }
    //                                else
    //                                {


    //                                    int monthsApart = 12 * (Convert.ToDateTime(fiscaldate2).Year - Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"]).Year ) +  Convert.ToDateTime(fiscaldate2).Month - Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"]).Month;
    //                                    if (Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"]) <= Convert.ToDateTime("2022-01-01"))
    //                                    {
    //                                        monthsApart = Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"]).Day > 15 ? monthsApart : monthsApart + 1;
    //                                    }
    //                                    totalleaved = 2 * monthsApart;
    //                                   // totalleaved = 2 * monthsApart;
    //                                    if(dt.Rows[i]["IsConfirmed"].ToString()=="1" && dt.Rows[i]["JobTypeId"].ToString()=="1" )
    //                                    {
    //                                        CashAbleQouta = monthsApart < 6 ? 0 : totalleaved / 2;
    //                                        // CashAbleQouta = totalleaved / 2;
    //                                        balanceLeave = totalleaved - int.Parse(leaves.Rows[a]["Availed_Leaves"].ToString());
    //                                        if (balanceLeave >= CashAbleQouta)
    //                                        { cashableLeave = CashAbleQouta; }

    //                                        else { cashableLeave = balanceLeave; }

    //                                    }
    //                                    else
    //                                    {
    //                                        CashAbleQouta = 0 ;
    //                                        balanceLeave = totalleaved - int.Parse(leaves.Rows[a]["Availed_Leaves"].ToString());
    //                                        cashableLeave = 0;
    //                                    }



    //                                }


    //                                tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                   leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], totalleaved, CashAbleQouta
    //                                    , leaves.Rows[a]["Availed_Leaves"], balanceLeave, cashableLeave);
    //                            }
    //                            else if (leaves.Rows[a]["LeaveCode"].ToString() == "002")
    //                            {
    //                                if (Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"]) < Convert.ToDateTime(fiscaldat1))
    //                                {
    //                                    totalleaved = int.Parse(leaves.Rows[a]["Total_Leaves"].ToString());
    //                                    balanceLeave = totalleaved - int.Parse(leaves.Rows[a]["Availed_Leaves"].ToString());

    //                                }
    //                                else
    //                                {
    //                                    float countLeave = 8 / 12F;
    //                                    int monthsApart = 12 * (Convert.ToDateTime(fiscaldate2).Year - Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"]).Year) + Convert.ToDateTime(fiscaldate2).Month - Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"]).Month;

    //                                    monthsApart = Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"]).Day > 15 ? monthsApart : monthsApart + 1;
    //                                    totalleaved = int.Parse(Math.Round(monthsApart * countLeave,0).ToString());
    //                                    balanceLeave = totalleaved - int.Parse(leaves.Rows[a]["Availed_Leaves"].ToString());


    //                                }


    //                                    tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                    leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], totalleaved, 0
    //                                    , leaves.Rows[a]["Availed_Leaves"], balanceLeave , 0);
    //                            }
    //                            else if (leaves.Rows[a]["LeaveCode"].ToString() == "003")
    //                            {
    //                                if (dt.Rows[i]["MARITAL_STATUS"].ToString() == "M" && dt.Rows[i]["GENDER"].ToString()=="M")
    //                                {
    //                                    tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                        leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], leaves.Rows[a]["Total_Leaves"], 0
    //                                        , leaves.Rows[a]["Availed_Leaves"], leaves.Rows[a]["Balance_Leaves"], 0);
    //                                }
    //                                else
    //                                {
    //                                     tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                        leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], 0, 0
    //                                        , 0, 0, 0);
    //                                }
    //                            }
    //                            else if (leaves.Rows[a]["LeaveCode"].ToString() == "004")
    //                            {
    //                                if (dt.Rows[i]["MARITAL_STATUS"].ToString() == "M" && dt.Rows[i]["GENDER"].ToString() == "F")
    //                                {
    //                                    tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                    leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], leaves.Rows[a]["Total_Leaves"], 0
    //                                    , leaves.Rows[a]["Availed_Leaves"], leaves.Rows[a]["Balance_Leaves"], 0);
    //                                }
    //                                else
    //                                {
    //                                    tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                       leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], 0, 0
    //                                       , 0, 0, 0);
    //                                }
    //                            }
    //                            else if (leaves.Rows[a]["LeaveCode"].ToString() == "005")
    //                            {
    //                                tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                    leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], leaves.Rows[a]["Total_Leaves"], 0
    //                                    , leaves.Rows[a]["Availed_Leaves"], leaves.Rows[a]["Balance_Leaves"], 0);
    //                            }
    //                            else if (leaves.Rows[a]["LeaveCode"].ToString() == "006")
    //                            {
    //                                tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                    leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], leaves.Rows[a]["Total_Leaves"], 0
    //                                    , leaves.Rows[a]["Availed_Leaves"], leaves.Rows[a]["Balance_Leaves"], 0);
    //                            }
    //                            else if (leaves.Rows[a]["LeaveCode"].ToString() == "007")
    //                            {
    //                                tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                    leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], leaves.Rows[a]["Total_Leaves"], 0
    //                                    , leaves.Rows[a]["Availed_Leaves"], leaves.Rows[a]["Balance_Leaves"], 0);
    //                            }
    //                            else if (leaves.Rows[a]["LeaveCode"].ToString() == "008")
    //                            {
    //                                tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                   leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], leaves.Rows[a]["Total_Leaves"], 0
    //                                    , leaves.Rows[a]["Availed_Leaves"], leaves.Rows[a]["Balance_Leaves"], 0);
    //                            }
    //                            else if (leaves.Rows[a]["LeaveCode"].ToString() == "009")
    //                            {
    //                                if (dt.Rows[i]["MARITAL_STATUS"].ToString() == "M" && dt.Rows[i]["GENDER"].ToString() == "F")
    //                                {
    //                                    tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                    leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], leaves.Rows[a]["Total_Leaves"], 0
    //                                    , leaves.Rows[a]["Availed_Leaves"], leaves.Rows[a]["Balance_Leaves"], 0);
    //                                }
    //                                else
    //                                {
    //                                    tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                    leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], 0, 0
    //                                    , 0, 0, 0);
    //                                }
    //                            }
    //                        }

    //                        else
    //                        {

    //                            if (leaves.Rows[a]["LeaveCode"].ToString() == "001")
    //                            {
    //                                if (Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"]) < Convert.ToDateTime(fiscaldat1))
    //                                {
    //                                    totalleaved = int.Parse(leaves.Rows[a]["Total_Leaves"].ToString());
    //                                    balanceLeave = totalleaved - int.Parse(leaves.Rows[a]["Availed_Leaves"].ToString());
    //                                    if (dt.Rows[i]["IsConfirmed"].ToString() == "1" && dt.Rows[i]["JobTypeId"].ToString() == "1" )
    //                                    {

    //                                        CashAbleQouta = totalleaved;
    //                                        cashableLeave = int.Parse(leaves.Rows[a]["Balance_Leaves"].ToString());
    //                                    }
    //                                    else
    //                                    {
    //                                        cashableLeave = 0;
    //                                        CashAbleQouta = 0;
    //                                    }
    //                                }
    //                                else
    //                                {
    //                                    int monthsApart = 12 * (Convert.ToDateTime(fiscaldate2).Year - Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"]).Year) + Convert.ToDateTime(fiscaldate2).Month - Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"]).Month;

    //                                    if (Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"]) <= Convert.ToDateTime(jan))
    //                                    {
    //                                        monthsApart = Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"]).Day > 15 ? monthsApart : monthsApart + 1;
    //                                    }

    //                                    totalleaved = 2 * monthsApart;
    //                                    // totalleaved = 2 * monthsApart;
    //                                    balanceLeave = totalleaved - int.Parse(leaves.Rows[a]["Availed_Leaves"].ToString());
    //                                    if (dt.Rows[i]["IsConfirmed"].ToString() == "1" && dt.Rows[i]["JobTypeId"].ToString() == "1" )
    //                                    {
    //                                        if (monthsApart < 6)
    //                                        {
    //                                            CashAbleQouta = 0;
    //                                            cashableLeave = 0;
    //                                        }
    //                                        else
    //                                        {
    //                                            CashAbleQouta = totalleaved;
    //                                            cashableLeave = balanceLeave;
    //                                        }
    //                                    }
    //                                    else
    //                                    {
    //                                        CashAbleQouta = 0;
    //                                        cashableLeave = 0;
    //                                    }
    //                                }


    //                                tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"] , dt.Rows[i]["Department"], 
    //                                    leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], totalleaved, CashAbleQouta
    //                                    , leaves.Rows[a]["Availed_Leaves"], balanceLeave, cashableLeave);
    //                            }
    //                            else if (leaves.Rows[a]["LeaveCode"].ToString() == "002")
    //                            {
    //                                if (Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"]) < Convert.ToDateTime(fiscaldat1))
    //                                {
    //                                    totalleaved = int.Parse(leaves.Rows[a]["Total_Leaves"].ToString());
    //                                    balanceLeave = totalleaved - int.Parse(leaves.Rows[a]["Availed_Leaves"].ToString());

    //                                }
    //                                else
    //                                {
    //                                    float countLeave = 8 / 12F;
    //                                   // int count = Convert.ToInt32(Math.Round(countLeave, 0));
    //                                    int monthsApart = 12 * (Convert.ToDateTime(fiscaldate2).Year - Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"]).Year) + Convert.ToDateTime(fiscaldate2).Month - Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"]).Month;
    //                                    monthsApart= Convert.ToDateTime(dt.Rows[i]["APPOINT_DATE"]).Day > 15 ? monthsApart : monthsApart + 1;
    //                                    totalleaved = int.Parse( Math.Round(monthsApart * countLeave).ToString());
    //                                    balanceLeave = totalleaved - int.Parse(leaves.Rows[a]["Availed_Leaves"].ToString());


    //                                }


    //                                tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                      leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], totalleaved, 0
    //                                    , leaves.Rows[a]["Availed_Leaves"], balanceLeave, 0);
    //                            }
    //                            else if (leaves.Rows[a]["LeaveCode"].ToString() == "003")
    //                            {
    //                                if (dt.Rows[i]["MARITAL_STATUS"].ToString() == "M" && dt.Rows[i]["GENDER"].ToString() == "M")
    //                                {
    //                                    tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                        leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], leaves.Rows[a]["Total_Leaves"], 0
    //                                        , leaves.Rows[a]["Availed_Leaves"], leaves.Rows[a]["Balance_Leaves"], 0);
    //                                }
    //                                else
    //                                {
    //                                    tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                       leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], 0, 0
    //                                       , 0, 0, 0);
    //                                }
    //                            }
    //                            else if (leaves.Rows[a]["LeaveCode"].ToString() == "004")
    //                            {
    //                                if (dt.Rows[i]["MARITAL_STATUS"].ToString() == "M" && dt.Rows[i]["GENDER"].ToString() == "F")
    //                                {
    //                                    tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                    leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], leaves.Rows[a]["Total_Leaves"], 0
    //                                    , leaves.Rows[a]["Availed_Leaves"], leaves.Rows[a]["Balance_Leaves"], 0);
    //                                }
    //                                else
    //                                {
    //                                    tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                       leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], 0, 0
    //                                       , 0, 0, 0);
    //                                }
    //                            }
    //                            else if (leaves.Rows[a]["LeaveCode"].ToString() == "005")
    //                            {
    //                                tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                    leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], leaves.Rows[a]["Total_Leaves"], 0
    //                                    , leaves.Rows[a]["Availed_Leaves"], leaves.Rows[a]["Balance_Leaves"], 0);
    //                            }
    //                            else if (leaves.Rows[a]["LeaveCode"].ToString() == "006")
    //                            {
    //                                tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                     leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], leaves.Rows[a]["Total_Leaves"], 0
    //                                    , leaves.Rows[a]["Availed_Leaves"], leaves.Rows[a]["Balance_Leaves"], 0);
    //                            }
    //                            else if (leaves.Rows[a]["LeaveCode"].ToString() == "007")
    //                            {
    //                                tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"]
    //                                  , leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], leaves.Rows[a]["Total_Leaves"], 0
    //                                    , leaves.Rows[a]["Availed_Leaves"], leaves.Rows[a]["Balance_Leaves"], 0);
    //                            }
    //                            else if (leaves.Rows[a]["LeaveCode"].ToString() == "008")
    //                            {
    //                                tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                    leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], leaves.Rows[a]["Total_Leaves"], 0
    //                                    , leaves.Rows[a]["Availed_Leaves"], leaves.Rows[a]["Balance_Leaves"], 0);
    //                            }
    //                            else if (leaves.Rows[a]["LeaveCode"].ToString() == "009")
    //                            {
    //                                if (dt.Rows[i]["MARITAL_STATUS"].ToString() == "M" && dt.Rows[i]["GENDER"].ToString() == "F")
    //                                {
    //                                    tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                    leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], leaves.Rows[a]["Total_Leaves"], 0
    //                                    , leaves.Rows[a]["Availed_Leaves"], leaves.Rows[a]["Balance_Leaves"], 0);
    //                                }
    //                                else
    //                                {
    //                                    tempDataTable.Rows.Add(dt.Rows[i]["Zone"], dt.Rows[i]["City"], dt.Rows[i]["Emp_No"], dt.Rows[i]["NAME"], dt.Rows[i]["Department"],
    //                                    leaves.Rows[a]["LeaveCode"], leaves.Rows[a]["LeaveType"], 0, 0
    //                                    , 0, 0, 0);
    //                                }
    //                            }
    //                        }
    //                    }



    //                }



    //            }
    //        }
    //    }



    //}

    string[] StartFiscalYear;
    protected void btnsave_Click(object sender, EventArgs e)
    {   //code by Muhammad Uzair
        DataTable reportdt = new DataTable();

        int anual = 0;
        int casual = 0;
        int MLP = 0, MLM = 0, HL = 0, UL = 0, SL = 0, MLA = 0, IL = 0;
        DataTable summaryDt = new DataTable();
        string[] StartFiscalYear = ddlYear.SelectedItem.Text.Split('-');

        DateTime fiscalSDate = new DateTime(Convert.ToInt32(StartFiscalYear[0]), 7, 1);
        DateTime fiscalESDate = new DateTime(Convert.ToInt32(StartFiscalYear[1]), 6, 30);
        string yeardiffer = (int.Parse(DateTime.Now.Year.ToString()) - 1).ToString();
        string monthwiseYear = "2023-07-01";
        string sqlQuery = string.Empty;
        sqlQuery = @"SELECT p.`EMP_NO`,p.`NAME`,lr.`ELReq_No`,lr.`LeaveCode`,ls.`FullName` AS LEAVES ,
                        DATE_FORMAT(DATE(lr.`RequestDate`),'%m/%d/%Y') AS RequestDate,
                        DATE_FORMAT(DATE(lr.`LeaveFromDate`),'%m/%d/%Y') AS LeaveFromDate,
                        DATE_FORMAT(DATE(lr.`LeaveToDate`),'%m/%d/%Y') AS LeaveToDate,lr.`Reason`,
                        DATEDIFF(lr.`LeaveToDate`, lr.`LeaveFromDate`) + 1 AS NoOfdays,
                        ls.total_Leaves ,
                        (ls.Total_Leaves - (DATEDIFF(lr.`LeaveToDate`, lr.`LeaveFromDate`)+1)) AS Remaining,
                        dept.FullName AS DepName
                        FROM hr_employeepersonaldetail p 
                        INNER JOIN hr_employeeleaverequest lr ON lr.`Emp_No`=p.`EMP_NO` 
                        INNER JOIN hr_leavestructure ls  ON ls.`Code`=lr.`LeaveCode`
                        INNER JOIN `hr_employeedepartmentdetails` empd ON empd.`Emp_No`=p.`EMP_NO` AND empd.`ToDate` IS NULL
                        INNER JOIN `hr_subdepartment` dept ON dept.SDID =empd.`DeptCode` 
                        INNER JOIN `hr_parentdepartment` pd ON pd.PDID = dept.ParentID
                        LEFT JOIN   `hr_employeedivisiondetails`emdiv ON emdiv.`Emp_No` = p.`EMP_NO` AND emdiv.`ToDate` IS NULL
                        INNER JOIN `hr_city` c ON c.Code = p.`P_CITY_CODE`
                        INNER JOIN `hr_regionalzones` z ON z.`Code` =c.`RZoneCode`
                        LEFT JOIN `lcs_setup`.`divisions` di ON di.`DivisionID` = emdiv.`Divisionid`
                        LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.`BUID`
                        WHERE  p.LEFT_DATE IS NULL AND p.`EMP_STATUS`='A' AND lr.LeaveFromDate 
                        BETWEEN '" + fiscalSDate + "' AND '" + fiscalESDate + "' AND lr.LeaveCode IN (SELECT CODE FROM `hr_leavestructure`) ";
        string criteria = "''";

        try
        {

            using (var con = DAL.GetConnection())
            {


                if (simpleCheck.Checked)
                {
                    #region leave status summary report code
                    if (ddlReportType.SelectedValue == "Summary")
                    {
                        sqlQuery = @"
                                 SELECT 
rz.`FullName` AS Zone,
c.`FullName` AS City,
elr.`Emp_No`,
emd.`NAME`,
depart.`FullName` AS Department ,
elr.`LeaveCode`,
ls.`FullName` AS LeaveType,
ls.`Total_Leaves`
,SUM(DATEDIFF(elr.`LeaveToDate`,elr.`LeaveFromDate`)+1) AS Availed_Leaves, 
(ls.`Total_Leaves`- SUM(DATEDIFF(elr.`LeaveToDate`,elr.`LeaveFromDate`)+1)) AS Balance_Leaves  FROM hr_employeeleaverequest elr
INNER JOIN hr_employeepersonaldetail emd ON emd.`EMP_NO`=elr.`Emp_No`
INNER JOIN hr_leavestructure ls ON ls.`CODE`=elr.`LeaveCode`
INNER JOIN hr_employeedepartmentdetails em ON em.`Emp_No`=emd.`EMP_NO` AND em.`ToDate` IS NULL
INNER JOIN `hr_subdepartment` depart ON depart.`SDID`=em.`DeptCode`
INNER JOIN `hr_parentdepartment` pd ON pd.`PDID`=depart.`ParentID`
INNER JOIN `hr_city` c ON c.`CODE`=emd.`P_CITY_CODE`
INNER JOIN `hr_regionalzones` rz ON rz.`Code`=c.`RZoneCode`
LEFT JOIN   `hr_employeedivisiondetails`emdiv ON emdiv.`Emp_No` = emd.`EMP_NO` AND emdiv.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` di ON di.`DivisionID` = emdiv.`Divisionid`
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.`BUID`
WHERE elr.`LeaveCode` IN (SELECT CODE FROM hr_leavestructure) AND elr.`LeaveFromDate` BETWEEN '" + fiscalSDate + "' AND '" + fiscalESDate + "'  ";
                        if (emp.Checked)
                        { sqlQuery += " AND elr.`Emp_No = '" + txtempcode.Text + "' "; }
                        else if (dept.Checked)
                        {

                            if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "0")
                            {
                                sqlQuery += " AND rz.`Code`='" + ddlZone.SelectedValue + "'";
                            }
                            if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "0")
                            {
                                sqlQuery += " AND c.`Code`='" + ddlCity.SelectedValue + "'";
                            }
                            else
                            {
                                sqlQuery += " AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                            }
                            if (!string.IsNullOrEmpty(ddlBU.SelectedValue) && ddlBU.SelectedValue != "0")
                            {
                                sqlQuery += " AND bu.`BUID` ='" + ddlBU.SelectedValue + "'";
                            }
                            if (!string.IsNullOrEmpty(ddlDepartment.SelectedValue) && ddlDepartment.SelectedValue != "0")
                            {
                                sqlQuery += " AND pd.`PDID`='" + ddlDepartment.SelectedValue + "' ";
                            }
                            if (!string.IsNullOrEmpty(ddlSubDepartments.SelectedValue) && ddlSubDepartments.SelectedValue != "0")
                            {
                                sqlQuery += " AND depart.`SDID`='" + ddlSubDepartments.SelectedValue + "' ";
                            }

                        }
                        sqlQuery += "  GROUP BY  elr.`Emp_No`,emd.`NAME`,elr.`LeaveCode`,ls.`FullName` ,ls.`Total_Leaves`,depart.`FullName`,c.`FullName`,emd.F_NAME,emd.`NIC_NO`;";
                        summaryDt = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);


                    }
                    #endregion

                    #region leavstatus report detail code
                    else if (ddlReportType.SelectedValue == "Detail")
                    {

                        if (emp.Checked)//EmployeeWise
                        {
                            sqlQuery += " AND p.`EMP_NO`='" + txtempcode.Text + "'";
                        }
                        else if (dept.Checked)
                        {
                            if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "0")
                            {
                                sqlQuery += " AND z.Code='" + ddlZone.SelectedValue + "'";
                            }

                            if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "0")
                            {
                                sqlQuery += " AND c.Code='" + ddlCity.SelectedValue + "'";
                            }
                            else
                            {
                                sqlQuery += " AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                            }
                            if (!string.IsNullOrEmpty(ddlBU.SelectedValue) && ddlBU.SelectedValue != "0")
                            {
                                sqlQuery += " AND bu.BUID ='" + ddlBU.SelectedValue + "'";
                            }
                            if (!string.IsNullOrEmpty(ddlDepartment.SelectedValue) && ddlDepartment.SelectedValue != "0")
                            {
                                sqlQuery += " AND pd.PDID='" + ddlDepartment.SelectedValue + "' ";
                            }
                            if (!string.IsNullOrEmpty(ddlSubDepartments.SelectedValue) && ddlSubDepartments.SelectedValue != "0")
                            {
                                sqlQuery += " AND dept.SDID='" + ddlSubDepartments.SelectedValue + "' ";
                            }

                        }
                        sqlQuery += " ORDER BY p.`EMP_NO`,lr.`LeaveCode`; ";
                        DataTable resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);

                        if (resultSet.Rows.Count > 0)
                        {
                            genrateColumnIntempDataTable();
                            anual = 24; casual = 8; MLP = 2; MLM = 45; HL = 15; UL = 0; SL = 15; MLA = 60; IL = 130;


                            string employeeNO = resultSet.Rows[0]["EMP_NO"].ToString();
                            for (int i = 0; i < resultSet.Rows.Count; i++)
                            {
                                if (employeeNO == resultSet.Rows[i]["EMP_NO"].ToString())
                                {
                                    if (resultSet.Rows[i]["LeaveCode"].ToString() == "001")
                                    {
                                        anual -= int.Parse(resultSet.Rows[i]["NoOfDays"].ToString());
                                        tempDataTable.Rows.Add(resultSet.Rows[i]["EMP_NO"].ToString(), resultSet.Rows[i]["NAME"].ToString(), resultSet.Rows[i]["DepName"].ToString(),
                                        resultSet.Rows[i]["ELReq_No"].ToString(), resultSet.Rows[i]["LeaveCode"].ToString(), resultSet.Rows[i]["LEAVES"].ToString(),
                                        resultSet.Rows[i]["RequestDate"].ToString(), resultSet.Rows[i]["LeaveFromDate"].ToString(),
                                        resultSet.Rows[i]["LeaveToDate"].ToString(), resultSet.Rows[i]["Reason"].ToString(),
                                        int.Parse(resultSet.Rows[i]["NoOfDays"].ToString()), int.Parse(resultSet.Rows[i]["Total_Leaves"].ToString()),
                                        anual);
                                    }
                                    else if (resultSet.Rows[i]["LeaveCode"].ToString() == "002")
                                    {
                                        casual -= int.Parse(resultSet.Rows[i]["NoOfDays"].ToString());
                                        tempDataTable.Rows.Add(resultSet.Rows[i]["EMP_NO"].ToString(), resultSet.Rows[i]["NAME"].ToString(), resultSet.Rows[i]["DepName"].ToString(),
                                        resultSet.Rows[i]["ELReq_No"].ToString(), resultSet.Rows[i]["LeaveCode"].ToString(), resultSet.Rows[i]["LEAVES"].ToString(),
                                        resultSet.Rows[i]["RequestDate"].ToString(), resultSet.Rows[i]["LeaveFromDate"].ToString(),
                                        resultSet.Rows[i]["LeaveToDate"].ToString(), resultSet.Rows[i]["Reason"].ToString(),
                                        int.Parse(resultSet.Rows[i]["NoOfDays"].ToString()), int.Parse(resultSet.Rows[i]["Total_Leaves"].ToString()),
                                        casual);
                                    }
                                    else if (resultSet.Rows[i]["LeaveCode"].ToString() == "003")
                                    {
                                        MLP -= int.Parse(resultSet.Rows[i]["NoOfDays"].ToString());
                                        tempDataTable.Rows.Add(resultSet.Rows[i]["EMP_NO"].ToString(), resultSet.Rows[i]["NAME"].ToString(), resultSet.Rows[i]["DepName"].ToString(),
                                        resultSet.Rows[i]["ELReq_No"].ToString(), resultSet.Rows[i]["LeaveCode"].ToString(), resultSet.Rows[i]["LEAVES"].ToString(),
                                        resultSet.Rows[i]["RequestDate"].ToString(), resultSet.Rows[i]["LeaveFromDate"].ToString(),
                                        resultSet.Rows[i]["LeaveToDate"].ToString(), resultSet.Rows[i]["Reason"].ToString(),
                                        int.Parse(resultSet.Rows[i]["NoOfDays"].ToString()), int.Parse(resultSet.Rows[i]["Total_Leaves"].ToString()),
                                        MLP);
                                    }
                                    else if (resultSet.Rows[i]["LeaveCode"].ToString() == "004")
                                    {
                                        MLM -= int.Parse(resultSet.Rows[i]["NoOfDays"].ToString());
                                        tempDataTable.Rows.Add(resultSet.Rows[i]["EMP_NO"].ToString(), resultSet.Rows[i]["NAME"].ToString(), resultSet.Rows[i]["DepName"].ToString(),
                                        resultSet.Rows[i]["ELReq_No"].ToString(), resultSet.Rows[i]["LeaveCode"].ToString(), resultSet.Rows[i]["LEAVES"].ToString(),
                                        resultSet.Rows[i]["RequestDate"].ToString(), resultSet.Rows[i]["LeaveFromDate"].ToString(),
                                        resultSet.Rows[i]["LeaveToDate"].ToString(), resultSet.Rows[i]["Reason"].ToString(),
                                        int.Parse(resultSet.Rows[i]["NoOfDays"].ToString()), int.Parse(resultSet.Rows[i]["Total_Leaves"].ToString()),
                                        MLM);
                                    }
                                    else if (resultSet.Rows[i]["LeaveCode"].ToString() == "005")
                                    {
                                        HL -= int.Parse(resultSet.Rows[i]["NoOfDays"].ToString());
                                        tempDataTable.Rows.Add(resultSet.Rows[i]["EMP_NO"].ToString(), resultSet.Rows[i]["NAME"].ToString(), resultSet.Rows[i]["DepName"].ToString(),
                                        resultSet.Rows[i]["ELReq_No"].ToString(), resultSet.Rows[i]["LeaveCode"].ToString(), resultSet.Rows[i]["LEAVES"].ToString(),
                                        resultSet.Rows[i]["RequestDate"].ToString(), resultSet.Rows[i]["LeaveFromDate"].ToString(),
                                        resultSet.Rows[i]["LeaveToDate"].ToString(), resultSet.Rows[i]["Reason"].ToString(),
                                        int.Parse(resultSet.Rows[i]["NoOfDays"].ToString()), int.Parse(resultSet.Rows[i]["Total_Leaves"].ToString()),
                                        HL);
                                    }
                                    else if (resultSet.Rows[i]["LeaveCode"].ToString() == "006")
                                    {
                                        UL -= int.Parse(resultSet.Rows[i]["NoOfDays"].ToString());
                                        tempDataTable.Rows.Add(resultSet.Rows[i]["EMP_NO"].ToString(), resultSet.Rows[i]["NAME"].ToString(), resultSet.Rows[i]["DepName"].ToString(),
                                        resultSet.Rows[i]["ELReq_No"].ToString(), resultSet.Rows[i]["LeaveCode"].ToString(), resultSet.Rows[i]["LEAVES"].ToString(),
                                        resultSet.Rows[i]["RequestDate"].ToString(), resultSet.Rows[i]["LeaveFromDate"].ToString(),
                                        resultSet.Rows[i]["LeaveToDate"].ToString(), resultSet.Rows[i]["Reason"].ToString(),
                                        int.Parse(resultSet.Rows[i]["NoOfDays"].ToString()), int.Parse(resultSet.Rows[i]["Total_Leaves"].ToString()),
                                        UL);
                                    }
                                    else if (resultSet.Rows[i]["LeaveCode"].ToString() == "007")
                                    {
                                        SL -= int.Parse(resultSet.Rows[i]["NoOfDays"].ToString());
                                        tempDataTable.Rows.Add(resultSet.Rows[i]["EMP_NO"].ToString(), resultSet.Rows[i]["NAME"].ToString(), resultSet.Rows[i]["DepName"].ToString(),
                                       resultSet.Rows[i]["ELReq_No"].ToString(), resultSet.Rows[i]["LeaveCode"].ToString(), resultSet.Rows[i]["LEAVES"].ToString(),
                                       resultSet.Rows[i]["RequestDate"].ToString(), resultSet.Rows[i]["LeaveFromDate"].ToString(),
                                       resultSet.Rows[i]["LeaveToDate"].ToString(), resultSet.Rows[i]["Reason"].ToString(),
                                       int.Parse(resultSet.Rows[i]["NoOfDays"].ToString()), int.Parse(resultSet.Rows[i]["Total_Leaves"].ToString()),
                                       SL);
                                    }
                                    else if (resultSet.Rows[i]["LeaveCode"].ToString() == "008")
                                    {
                                        MLA -= int.Parse(resultSet.Rows[i]["NoOfDays"].ToString());
                                        tempDataTable.Rows.Add(resultSet.Rows[i]["EMP_NO"].ToString(), resultSet.Rows[i]["NAME"].ToString(), resultSet.Rows[i]["DepName"].ToString(),
                                       resultSet.Rows[i]["ELReq_No"].ToString(), resultSet.Rows[i]["LeaveCode"].ToString(), resultSet.Rows[i]["LEAVES"].ToString(),
                                       resultSet.Rows[i]["RequestDate"].ToString(), resultSet.Rows[i]["LeaveFromDate"].ToString(),
                                       resultSet.Rows[i]["LeaveToDate"].ToString(), resultSet.Rows[i]["Reason"].ToString(),
                                       int.Parse(resultSet.Rows[i]["NoOfDays"].ToString()), int.Parse(resultSet.Rows[i]["Total_Leaves"].ToString()),
                                       MLA);
                                    }
                                    else if (resultSet.Rows[i]["LeaveCode"].ToString() == "009")
                                    {
                                        IL -= int.Parse(resultSet.Rows[i]["NoOfDays"].ToString());
                                        tempDataTable.Rows.Add(resultSet.Rows[i]["EMP_NO"].ToString(), resultSet.Rows[i]["NAME"].ToString(), resultSet.Rows[i]["DepName"].ToString(),
                                         resultSet.Rows[i]["ELReq_No"].ToString(), resultSet.Rows[i]["LeaveCode"].ToString(), resultSet.Rows[i]["LEAVES"].ToString(),
                                         resultSet.Rows[i]["RequestDate"].ToString(), resultSet.Rows[i]["LeaveFromDate"].ToString(),
                                         resultSet.Rows[i]["LeaveToDate"].ToString(), resultSet.Rows[i]["Reason"].ToString(),
                                         int.Parse(resultSet.Rows[i]["NoOfDays"].ToString()), int.Parse(resultSet.Rows[i]["Total_Leaves"].ToString()),
                                         IL);
                                    }

                                }
                                else
                                {
                                    anual = 24;
                                    casual = 8;
                                    MLP = 2; MLM = 45; HL = 15; UL = 0; SL = 15; MLA = 60; IL = 130;
                                    employeeNO = resultSet.Rows[i]["EMP_NO"].ToString();
                                    if (resultSet.Rows[i]["LeaveCode"].ToString() == "001")
                                    {
                                        anual -= int.Parse(resultSet.Rows[i]["NoOfDays"].ToString());
                                        tempDataTable.Rows.Add(resultSet.Rows[i]["EMP_NO"].ToString(), resultSet.Rows[i]["NAME"].ToString(), resultSet.Rows[i]["DepName"].ToString(),
                                        resultSet.Rows[i]["ELReq_No"].ToString(), resultSet.Rows[i]["LeaveCode"].ToString(), resultSet.Rows[i]["LEAVES"].ToString(),
                                        resultSet.Rows[i]["RequestDate"].ToString(), resultSet.Rows[i]["LeaveFromDate"].ToString(),
                                        resultSet.Rows[i]["LeaveToDate"].ToString(), resultSet.Rows[i]["Reason"].ToString(),
                                        int.Parse(resultSet.Rows[i]["NoOfDays"].ToString()), int.Parse(resultSet.Rows[i]["Total_Leaves"].ToString()),
                                        anual);
                                    }
                                    else if (resultSet.Rows[i]["LeaveCode"].ToString() == "002")
                                    {
                                        casual -= int.Parse(resultSet.Rows[i]["NoOfDays"].ToString());
                                        tempDataTable.Rows.Add(resultSet.Rows[i]["EMP_NO"].ToString(), resultSet.Rows[i]["NAME"].ToString(), resultSet.Rows[i]["DepName"].ToString(),
                                        resultSet.Rows[i]["ELReq_No"].ToString(), resultSet.Rows[i]["LeaveCode"].ToString(), resultSet.Rows[i]["LEAVES"].ToString(),
                                        resultSet.Rows[i]["RequestDate"].ToString(), resultSet.Rows[i]["LeaveFromDate"].ToString(),
                                        resultSet.Rows[i]["LeaveToDate"].ToString(), resultSet.Rows[i]["Reason"].ToString(),
                                        int.Parse(resultSet.Rows[i]["NoOfDays"].ToString()), int.Parse(resultSet.Rows[i]["Total_Leaves"].ToString()),
                                        casual);
                                    }
                                    else if (resultSet.Rows[i]["LeaveCode"].ToString() == "003")
                                    {
                                        MLP -= int.Parse(resultSet.Rows[i]["NoOfDays"].ToString());
                                        tempDataTable.Rows.Add(resultSet.Rows[i]["EMP_NO"].ToString(), resultSet.Rows[i]["NAME"].ToString(), resultSet.Rows[i]["DepName"].ToString(),
                                        resultSet.Rows[i]["ELReq_No"].ToString(), resultSet.Rows[i]["LeaveCode"].ToString(), resultSet.Rows[i]["LEAVES"].ToString(),
                                        resultSet.Rows[i]["RequestDate"].ToString(), resultSet.Rows[i]["LeaveFromDate"].ToString(),
                                        resultSet.Rows[i]["LeaveToDate"].ToString(), resultSet.Rows[i]["Reason"].ToString(),
                                        int.Parse(resultSet.Rows[i]["NoOfDays"].ToString()), int.Parse(resultSet.Rows[i]["Total_Leaves"].ToString()),
                                        MLP);
                                    }
                                    else if (resultSet.Rows[i]["LeaveCode"].ToString() == "004")
                                    {
                                        MLM -= int.Parse(resultSet.Rows[i]["NoOfDays"].ToString());
                                        tempDataTable.Rows.Add(resultSet.Rows[i]["EMP_NO"].ToString(), resultSet.Rows[i]["NAME"].ToString(), resultSet.Rows[i]["DepName"].ToString(),
                                        resultSet.Rows[i]["ELReq_No"].ToString(), resultSet.Rows[i]["LeaveCode"].ToString(), resultSet.Rows[i]["LEAVES"].ToString(),
                                        resultSet.Rows[i]["RequestDate"].ToString(), resultSet.Rows[i]["LeaveFromDate"].ToString(),
                                        resultSet.Rows[i]["LeaveToDate"].ToString(), resultSet.Rows[i]["Reason"].ToString(),
                                        int.Parse(resultSet.Rows[i]["NoOfDays"].ToString()), int.Parse(resultSet.Rows[i]["Total_Leaves"].ToString()),
                                        MLM);
                                    }
                                    else if (resultSet.Rows[i]["LeaveCode"].ToString() == "005")
                                    {
                                        HL -= int.Parse(resultSet.Rows[i]["NoOfDays"].ToString());
                                        tempDataTable.Rows.Add(resultSet.Rows[i]["EMP_NO"].ToString(), resultSet.Rows[i]["NAME"].ToString(), resultSet.Rows[i]["DepName"].ToString(),
                                        resultSet.Rows[i]["ELReq_No"].ToString(), resultSet.Rows[i]["LeaveCode"].ToString(), resultSet.Rows[i]["LEAVES"].ToString(),
                                        resultSet.Rows[i]["RequestDate"].ToString(), resultSet.Rows[i]["LeaveFromDate"].ToString(),
                                        resultSet.Rows[i]["LeaveToDate"].ToString(), resultSet.Rows[i]["Reason"].ToString(),
                                        int.Parse(resultSet.Rows[i]["NoOfDays"].ToString()), int.Parse(resultSet.Rows[i]["Total_Leaves"].ToString()),
                                        HL);
                                    }
                                    else if (resultSet.Rows[i]["LeaveCode"].ToString() == "006")
                                    {
                                        UL -= int.Parse(resultSet.Rows[i]["NoOfDays"].ToString());
                                        tempDataTable.Rows.Add(resultSet.Rows[i]["EMP_NO"].ToString(), resultSet.Rows[i]["NAME"].ToString(), resultSet.Rows[i]["DepName"].ToString(),
                                        resultSet.Rows[i]["ELReq_No"].ToString(), resultSet.Rows[i]["LeaveCode"].ToString(), resultSet.Rows[i]["LEAVES"].ToString(),
                                        resultSet.Rows[i]["RequestDate"].ToString(), resultSet.Rows[i]["LeaveFromDate"].ToString(),
                                        resultSet.Rows[i]["LeaveToDate"].ToString(), resultSet.Rows[i]["Reason"].ToString(),
                                        int.Parse(resultSet.Rows[i]["NoOfDays"].ToString()), int.Parse(resultSet.Rows[i]["Total_Leaves"].ToString()),
                                        UL);
                                    }
                                    else if (resultSet.Rows[i]["LeaveCode"].ToString() == "007")
                                    {
                                        SL -= int.Parse(resultSet.Rows[i]["NoOfDays"].ToString());
                                        tempDataTable.Rows.Add(resultSet.Rows[i]["EMP_NO"].ToString(), resultSet.Rows[i]["NAME"].ToString(), resultSet.Rows[i]["DepName"].ToString(),
                                       resultSet.Rows[i]["ELReq_No"].ToString(), resultSet.Rows[i]["LeaveCode"].ToString(), resultSet.Rows[i]["LEAVES"].ToString(),
                                       resultSet.Rows[i]["RequestDate"].ToString(), resultSet.Rows[i]["LeaveFromDate"].ToString(),
                                       resultSet.Rows[i]["LeaveToDate"].ToString(), resultSet.Rows[i]["Reason"].ToString(),
                                       int.Parse(resultSet.Rows[i]["NoOfDays"].ToString()), int.Parse(resultSet.Rows[i]["Total_Leaves"].ToString()),
                                       SL);
                                    }
                                    else if (resultSet.Rows[i]["LeaveCode"].ToString() == "008")
                                    {
                                        MLA -= int.Parse(resultSet.Rows[i]["NoOfDays"].ToString());
                                        tempDataTable.Rows.Add(resultSet.Rows[i]["EMP_NO"].ToString(), resultSet.Rows[i]["NAME"].ToString(), resultSet.Rows[i]["DepName"].ToString(),
                                       resultSet.Rows[i]["ELReq_No"].ToString(), resultSet.Rows[i]["LeaveCode"].ToString(), resultSet.Rows[i]["LEAVES"].ToString(),
                                       resultSet.Rows[i]["RequestDate"].ToString(), resultSet.Rows[i]["LeaveFromDate"].ToString(),
                                       resultSet.Rows[i]["LeaveToDate"].ToString(), resultSet.Rows[i]["Reason"].ToString(),
                                       int.Parse(resultSet.Rows[i]["NoOfDays"].ToString()), int.Parse(resultSet.Rows[i]["Total_Leaves"].ToString()),
                                       MLA);
                                    }
                                    else if (resultSet.Rows[i]["LeaveCode"].ToString() == "009")
                                    {
                                        IL -= int.Parse(resultSet.Rows[i]["NoOfDays"].ToString());
                                        tempDataTable.Rows.Add(resultSet.Rows[i]["EMP_NO"].ToString(), resultSet.Rows[i]["NAME"].ToString(), resultSet.Rows[i]["DepName"].ToString(),
                                         resultSet.Rows[i]["ELReq_No"].ToString(), resultSet.Rows[i]["LeaveCode"].ToString(), resultSet.Rows[i]["LEAVES"].ToString(),
                                         resultSet.Rows[i]["RequestDate"].ToString(), resultSet.Rows[i]["LeaveFromDate"].ToString(),
                                         resultSet.Rows[i]["LeaveToDate"].ToString(), resultSet.Rows[i]["Reason"].ToString(),
                                         int.Parse(resultSet.Rows[i]["NoOfDays"].ToString()), int.Parse(resultSet.Rows[i]["Total_Leaves"].ToString()),
                                         IL);
                                    }

                                }


                            }

                        }
                        else
                        {
                            throw new ArgumentException("No data found");
                        }
                    }
                    #endregion

                    #region Leave Status Report Month wise

                    else if (ddlReportType.SelectedValue == "Month Wise")
                    {
                        string query = @"SELECT p.`EMP_NO`,p.NAME,dept.`FullName`,dept.`SDID` AS `Code`,p.`IsConfirmed`,p.`JobTypeId` 
FROM `hr_employeepersonaldetail` p 
INNER JOIN  hr_city c ON c.`Code`=p.`P_CITY_CODE`
INNER JOIN  hr_regionalzones rz ON rz.`Code`=c.`RZoneCode`
INNER JOIN `hr_employeedepartmentdetails` empd ON empd.`Emp_No`=p.`EMP_NO` AND empd.`ToDate` IS NULL
INNER JOIN `hr_subdepartment` dept ON dept.`SDID`=empd.`DeptCode`
INNER JOIN `hr_parentdepartment` pd ON pd.`PDID`=dept.`ParentID`
LEFT JOIN   `hr_employeedivisiondetails`emdiv ON emdiv.`Emp_No` = p.`EMP_NO` AND emdiv.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` di ON di.`DivisionID` = emdiv.`Divisionid`
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.`BUID`
WHERE p.`LEFT_DATE` IS NULL";

                        if (emp.Checked)
                        {
                            query += "  AND p.`EMP_NO`='" + txtempcode.Text + "'";
                        }
                        else if (dept.Checked)
                        {
                            if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "0")
                            {
                                query += " AND rz.`Code`='" + ddlZone.SelectedValue + "'";
                            }

                            if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "0")
                            {
                                query += " AND c.`Code`='" + ddlCity.SelectedValue + "'";
                            }
                            else
                            {
                                query += " AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                            }
                            if (!string.IsNullOrEmpty(ddlBU.SelectedValue) && ddlBU.SelectedValue != "0")
                            {
                                query += " AND bu.`BUID` ='" + ddlBU.SelectedValue + "'";
                            }
                            if (!string.IsNullOrEmpty(ddlDepartment.SelectedValue) && ddlDepartment.SelectedValue != "0")
                            {
                                query += " AND pd.`PDID`='" + ddlDepartment.SelectedValue + "' ";
                            }
                            if (!string.IsNullOrEmpty(ddlSubDepartments.SelectedValue) && ddlSubDepartments.SelectedValue != "0")
                            {
                                query += " AND dept.`SDID`='" + ddlSubDepartments.SelectedValue + "' ";
                            }
                        }
                        DataTable dt = new DataTable();
                        dt = DAL.ExecuteDataTable(con, CommandType.Text, query);
                        var empdata = dt.AsEnumerable().GroupBy(a => a.Field<string>("EMP_NO"));
                        if (empdata.IsAny())
                        {
                            genrateMonthWiseDataTable();
                            foreach (var leaveMonthWise in empdata)
                            {
                                var newDataRow = tempDataTable.NewRow();
                                newDataRow["EMP_NO"] = leaveMonthWise.Key;
                                newDataRow["NAME"] = leaveMonthWise.FirstOrDefault()["NAME"].ToString();

                                string q = @"SELECT 
                                        emd.`EMP_NO`,
                                        emd.`NAME`,
                                        YEAR(elr.`LeaveFromDate`) AS YEAR,
                                        MONTH(elr.`LeaveFromDate`) monthNo,
                                        MONTHNAME(STR_TO_DATE(MONTH(elr.`LeaveFromDate`), '%m')) AS Month_Name,
                                        SUM(DATEDIFF(elr.`LeaveToDate`,elr.`LeaveFromDate`)+1) AS Total_Avail_Leave
                                        FROM hr_employeeleaverequest elr
                                        INNER JOIN hr_employeepersonaldetail emd ON emd.`EMP_NO`=elr.`Emp_No`
                                        INNER JOIN hr_leavestructure ls ON ls.`CODE`=elr.`LeaveCode`
                                     /*   INNER JOIN hr_employeedepartmentdetails em ON em.`Emp_No`=emd.`EMP_NO` AND em.`ToDate` IS NULL
                                        INNER JOIN hr_department depart ON depart.`CODE`=em.`DeptCode`
                                        INNER JOIN `hr_city` c ON c.`CODE`=depart.`city_id`
                                        INNER JOIN `hr_regionalzones` rz ON rz.`Code`=c.`RZoneCode` */
                                        WHERE elr.`LeaveCode` IN (SELECT CODE FROM hr_leavestructure) AND elr.`LeaveFromDate` BETWEEN '" + monthwiseYear + "' AND '" + DateTime.Now.ToString("yyyy-MM-dd") + "' AND elr.`Emp_No`= '" + leaveMonthWise.Key + "'  GROUP BY emd.EMP_NO,emd.`NAME`, Month_Name ORDER BY  emd.`EMP_NO` ,  elr.`Created_Date`";
                                DataTable dtt = new DataTable();
                                dtt = DAL.ExecuteDataTable(con, CommandType.Text, q);
                                int total = 0;
                                if (dtt.Rows.Count > 0)
                                {

                                    for (int i = 0; i < dtt.Rows.Count; i++)
                                    {

                                        if (dtt.Rows[i]["monthNo"].ToString() == "7")
                                        { newDataRow["July"] = dtt.Rows[i]["Total_Avail_Leave"]; }

                                        if (dtt.Rows[i]["monthNo"].ToString() == "8")
                                        { newDataRow["August"] = dtt.Rows[i]["Total_Avail_Leave"]; }

                                        if (dtt.Rows[i]["monthNo"].ToString() == "9")
                                        { newDataRow["September"] = dtt.Rows[i]["Total_Avail_Leave"]; }

                                        if (dtt.Rows[i]["monthNo"].ToString() == "10")
                                        { newDataRow["October"] = dtt.Rows[i]["Total_Avail_Leave"]; }

                                        if (dtt.Rows[i]["monthNo"].ToString() == "11")
                                        { newDataRow["November"] = dtt.Rows[i]["Total_Avail_Leave"]; }

                                        if (dtt.Rows[i]["monthNo"].ToString() == "12")
                                        { newDataRow["December"] = dtt.Rows[i]["Total_Avail_Leave"]; }

                                        if (dtt.Rows[i]["monthNo"].ToString() == "1")
                                        { newDataRow["January"] = dtt.Rows[i]["Total_Avail_Leave"]; }

                                        if (dtt.Rows[i]["monthNo"].ToString() == "2")
                                        { newDataRow["February"] = dtt.Rows[i]["Total_Avail_Leave"]; }

                                        if (dtt.Rows[i]["monthNo"].ToString() == "3")
                                        { newDataRow["March"] = dtt.Rows[i]["Total_Avail_Leave"]; }

                                        if (dtt.Rows[i]["monthNo"].ToString() == "4")
                                        { newDataRow["April"] = dtt.Rows[i]["Total_Avail_Leave"]; }

                                        if (dtt.Rows[i]["monthNo"].ToString() == "5")
                                        { newDataRow["May"] = dtt.Rows[i]["Total_Avail_Leave"]; }

                                        if (dtt.Rows[i]["monthNo"].ToString() == "6")
                                        { newDataRow["June"] = dtt.Rows[i]["Total_Avail_Leave"]; }

                                        total += int.Parse(dtt.Rows[i]["Total_Avail_Leave"].ToString());

                                    }

                                }
                                else
                                {

                                }
                                newDataRow["Total"] = total;
                                tempDataTable.Rows.Add(newDataRow);


                            }
                        }





                    }
                    #endregion

                    if (ddlReportType.SelectedValue == "Summary")
                    { reportdt = summaryDt.Copy(); }

                    else if (ddlReportType.SelectedValue == "Detail")
                    {
                        reportdt = tempDataTable.Copy();
                    }
                    else if (ddlReportType.SelectedValue == "Month Wise")
                    {
                        reportdt = tempDataTable.Copy();
                    }
                }
                else if (balanceCheck.Checked)
                {
                    #region employe leave balance status
                    sqlQuery = @"SELECT p.`EMP_NO`,p.`APPOINT_DATE`,p.`NAME`,dept.`FullName` AS Department ,dept.`SDID` AS `Code`,p.`EMPLOYEE_TYPE`,p.`IsConfirmed`,
                                p.`JobTypeId`,rz.`FullName` AS  Zone ,c.`FullName` AS City,
                                p.`MARITAL_STATUS`,p.`GENDER`
                                FROM `hr_employeepersonaldetail` p 
                                INNER JOIN  hr_city c ON c.`Code`=p.`P_CITY_CODE`
                                INNER JOIN  hr_regionalzones rz ON rz.`Code`=c.`RZoneCode`
                                INNER JOIN `hr_employeedepartmentdetails` empd ON empd.`Emp_No`=p.`EMP_NO` AND empd.`ToDate` IS NULL
                                INNER JOIN `hr_subdepartment` dept ON dept.`SDID`=empd.`DeptCode`
                                INNER JOIN `hr_parentdepartment` pd ON pd.`PDID`=dept.`ParentID`
                                LEFT JOIN   `hr_employeedivisiondetails`emdiv ON emdiv.`Emp_No` = p.`EMP_NO` AND emdiv.`ToDate` IS NULL
                                LEFT JOIN `lcs_setup`.`divisions` di ON di.`DivisionID` = emdiv.`Divisionid`
                                LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.`BUID` 
                                WHERE p.`LEFT_DATE` IS NULL";

                    if (emp.Checked)
                    {
                        sqlQuery += " AND p.`EMP_NO`='" + txtempcode.Text + "'";
                        DataTable dt = new DataTable();
                        dt = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
                        if (dt.Rows.Count > 0)
                        {
                            genrateBalanceDataTable();
                            EmployeeLeaveBalance(dt, fiscalSDate, fiscalESDate);

                        }
                    }
                    else if (dept.Checked)
                    {
                        if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "0")
                        {
                            sqlQuery += " AND rz.`Code`='" + ddlZone.SelectedValue + "'";
                        }
                        if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "0")
                        {
                            sqlQuery += " AND  c.`Code`='" + ddlCity.SelectedValue + "'";
                        }
                        else
                        {
                            sqlQuery += " AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                        }
                        if (!string.IsNullOrEmpty(ddlBU.SelectedValue) && ddlBU.SelectedValue != "0")
                        {
                            sqlQuery += " AND bu.`BUID` ='" + ddlBU.SelectedValue + "'";
                        }
                        if (!string.IsNullOrEmpty(ddlDepartment.SelectedValue) && ddlDepartment.SelectedValue != "0")
                        {
                            sqlQuery += " AND pd.`PDID`='" + ddlDepartment.SelectedValue + "' ";
                        }
                        if (!string.IsNullOrEmpty(ddlSubDepartments.SelectedValue) && ddlSubDepartments.SelectedValue != "0")
                        {
                            sqlQuery += " AND dept.`SDID`='" + ddlSubDepartments.SelectedValue + "' ";
                        }

                        DataTable dt = new DataTable();
                        dt = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
                        if (dt.Rows.Count > 0)
                        {
                            genrateBalanceDataTable();
                            EmployeeLeaveBalance(dt, fiscalSDate, fiscalESDate);


                        }


                    }
                    reportdt = tempDataTable.Copy();

                    #endregion
                }

                if (ddlExport.SelectedValue != "1")
                {

                    ReportsClass rptClass = new ReportsClass(
                            reportdt,
                            @"Rpts\EmployeLeaveStatusReport.rpt",
                            "Employe Leave Status Report",
                            "Leopards Courier Service Pvt. Ltd",
                            (Export)Convert.ToInt32(ddlExport.SelectedValue),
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

                    if (Request[ddlDepartment.UniqueID] == "")
                    {
                        criteria += string.Format("Department : {0}", "All Departments".ToDQuote()).ToNewLine();
                    }
                    else
                    {
                        criteria += string.Format("Department : {0}", ddlDepartment.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();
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
                    string _mainSheetHeading = "";
                    if (simpleCheck.Checked)
                    {
                        if (ddlReportType.SelectedValue == "Summary")
                        {
                            _mainSheetHeading = "Employee Leave Status Report Summary";
                        }
                        else if (ddlReportType.SelectedValue == "Detail")
                        {
                            _mainSheetHeading = "Employee Leave Status Report Detail";
                        }
                        else
                        {
                            _mainSheetHeading = "Employee Leave Status Report Month wise";
                        }
                    }
                    else
                    {

                        _mainSheetHeading = "Employee Leave Balances Report";
                    }


                    if (string.IsNullOrEmpty(ddlCity.SelectedValue))//All Cities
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
                        exExport.MainSheetName = "EmployeLeaveStatusReport";
                    }
                    else //Specific City
                    {
                        if (ddlReportType.SelectedValue == "Month Wise")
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
                            exExport.MainSheetName = "EmployeLeaveStatusReport";

                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(ddlDepartment.SelectedValue))// All Departs
                            {
                                exExport = new ExcelExport(
                                    true,
                                                                _mainSheetHeading,
                                                                100,
                                                                contentSize,
                                                                headingSize,
                                                                true,
                                                                "Department",
                                                                "Department:",
                                                                false
                                                                );
                                exExport.MainSheetName = "EmployeLeaveStatusReport";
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
                                exExport.MainSheetName = "EmployeLeaveStatusReport";
                            }
                        }

                    }

                    exExport.ExportToHttpResponse(reportdt, Response, Context, "EmployeLeaveStatusReport");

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
    protected void dept_CheckedChanged(object sender, EventArgs e)
    {
        lblReportType.InnerText = "Department";
        ddlDepartment.Visible = true;
        diLbl.Visible = true;
        ddlBU.Visible = true;
        subDept.Visible = true;
        ddlSubDepartments.Visible = true;
        txtempdesc.Visible = false;
        txtempcode.Visible = false;
        // rfvdept.Enabled = true;
        rfvemp.Enabled = false;
        ddlCity.Visible = true;
        ddlZone.Visible = true;
        spanZone.Visible = true;
        spanCity.Visible = true;
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtempdesc.Enabled = StateHelper.user_role == "021" ? false : true;
    }
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    protected void emp_CheckedChanged(object sender, EventArgs e)
    {

        lblReportType.InnerText = "Employee";
        txtempdesc.Text = "";
        txtempcode.Text = "";
        ddlDepartment.Visible = false;
        diLbl.Visible = false;
        ddlBU.Visible = false;
        subDept.Visible = false;
        ddlSubDepartments.Visible = false;
        txtempdesc.Visible = true;
        txtempcode.Visible = true;
        ddlCity.Visible = false;
        ddlZone.Visible = false;
        spanZone.Visible = false;
        spanCity.Visible = false;
        //   rfvdept.Enabled = false;
        rfvemp.Enabled = true;
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtempdesc.Enabled = StateHelper.user_role == "021" ? false : true;
        // ResetPage();
    }
    protected void txtempdesc_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtempdesc.Text.Trim());
            if (result != null)
            {
                if (result.Length == 2)
                {


                    if (result[0].Split('~').Count() == 2)
                    {
                        if (LCS.CheckEmployeeExistenceInactive(result[0].Split('~')[1], result[1]))
                        {
                            txtempdesc.Text = result[0].Split('~')[1];
                            txtempcode.Text = result[1];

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
        txtempdesc.Clear();
        txtempcode.Clear();
        txtempdesc.Focus();
    }
    protected void rdMonthWise_CheckedChanged(object sender, EventArgs e)
    {
        ddlExport.SelectedValue = "1";
        ddlExport.Enabled = false;
        trYear.Visible = false;
        //trMonth.Visible = false;
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtempdesc.Enabled = StateHelper.user_role == "021" ? false : true;
    }
    protected void rdOther_CheckedChanged(object sender, EventArgs e)
    {
        ddlExport.SelectedValue = "0";
        ddlExport.Enabled = true;
        trYear.Visible = true;
        //trMonth.Visible = true;
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtempdesc.Enabled = StateHelper.user_role == "021" ? false : true;
    }
    protected void ddlReportType_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void ddlZone_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void balanceCheck_CheckedChanged(object sender, EventArgs e)
    {
        chkHeaderAll.Checked = false;
        cblemps.Items.Clear();
        string _query = @"SELECT code,concat(FullName,'-',code) as leaves FROM `hr_leavestructure`";

        DataTable dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, _query);
        if (dt != null && dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {
                cblemps.Items.Add(new ListItem(dr[1].ToString(), dr[0].ToString()));

            }

            cblemps.DataBind();
            rowEmp.Visible = true;
            cblemps.Items[0].Selected = true;
            cblemps.Items[1].Selected = true;

        }
        else
        {
            rowEmp.Visible = false;
        }


        ddlReportType.Visible = false;
        Span1.Visible = false;
        //   rfvdept.Enabled = false;

        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtempdesc.Enabled = StateHelper.user_role == "021" ? false : true;
        // ResetPage();
    }

    protected void simpleCheck_CheckedChanged(object sender, EventArgs e)
    {
        ddlReportType.Visible = true;
        Span1.Visible = true;
        //   rfvdept.Enabled = false;
        rowEmp.Visible = false;

        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtempdesc.Enabled = StateHelper.user_role == "021" ? false : true;
    }

    protected void ddlBU_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindParentDept();
    }

    protected void ddlDepartment_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }

    protected void ddlSubDepartments_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}