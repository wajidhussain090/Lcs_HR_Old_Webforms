using AjaxControlToolkit;
using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

public partial class Transaction_EmpIncrementApprovedUnApproved : System.Web.UI.Page
{
    string page_id = "";
    static DataTable dtIncrementStatus;
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Increment Status";
        DataRow dr = LCS.checkrights("003", "001", "009"); page_id = "003006045";
        if (dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();
            StateHelper.isAdmin = dr[3].ToString();
        }
        else
        {
            Response.Redirect("~/home.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        btnsave.Visible = StateHelper.userid == "147" || StateHelper.userid == "126" || StateHelper.userid == "163" ? true : false;
        dtIncrementStatus = BindDDLIncrementStatus(DAL.GetConnection());

    }

    protected void btnClearSearch_Click(object sender, EventArgs e)
    {

    }

    //protected void btnSearch_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        DataTable dt = GetGridData(DAL.GetConnection());

    //        dg1.DataSource = dt;
    //        dg1.DataBind();
    //        decimal total = 0; 
    //        dg1.FooterRow.Cells[0].Text = "Total";
    //        dg1.FooterRow.Cells[1].Font.Bold = true;
    //        dg1.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
    //        total = dt.AsEnumerable().Sum(row => row.Field<decimal>(dt.Columns[6].ToString()));
    //        dg1.FooterRow.Cells[6].Text = total.ToString();
    //        dg1.FooterRow.Cells[6].Font.Bold = true;
    //        dg1.FooterRow.BackColor = System.Drawing.Color.Beige;
    //        Session[page_id] = dt;
    //    }
    //    catch (Exception ex)
    //    {
    //        ErrorLogger.LogError(ex);
    //        //  message("Error Occurred.", true);
    //    }
    //}
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = GetGridData(DAL.GetConnection());

            dg1.PageIndex = 0;
            dg1.DataSource = dt;
            dg1.DataBind();

            Session[page_id] = dt;


            decimal grandTotal = dt.AsEnumerable().Sum(row => row.Field<decimal>("Amount"));


            decimal pageTotal = 0;
            foreach (GridViewRow row in dg1.Rows)
            {
                Label lblAmount = (Label)row.FindControl("lblAmount");
                decimal amount = 0;
                if (lblAmount != null && decimal.TryParse(lblAmount.Text, out amount))
                {
                    pageTotal += amount;
                }
            }


            dg1.FooterRow.Cells[0].ColumnSpan = 6;
            dg1.FooterRow.Cells[0].Text = "Sub Total: " + pageTotal.ToString("N2") + " | Grand Total: " + grandTotal.ToString("N2");
            dg1.FooterRow.Cells[0].Font.Bold = true;
            dg1.FooterRow.Cells[0].HorizontalAlign = HorizontalAlign.Right;

            for (int i = 1; i <= 6; i++)
            {
                dg1.FooterRow.Cells.RemoveAt(1);
            }

            dg1.FooterRow.BackColor = System.Drawing.Color.Beige;
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
        }
    }


    private DataTable GetGridData(MySqlConnection con)
    {
        string sqlQuery = @"SELECT
                                    inc.Code,
                                    inc.ID,
                                    emp.Name AS Emp,
                                   
                                     (
                                     CASE inc.flag
                                       WHEN 'E' THEN 'Employee Wise' ELSE 'Department Wise'
                                     END
                                     ) AS 'flag',
                                     inc.type MODE,
                                     DATE_FORMAT(inc.FromDate,'%d/%m/%Y') AS FromDate,
                                     inc.Amount,
                                     inc.`Comments`,
                                    st.`StatusName`
                                   FROM hr_increment inc 
                                   INNER JOIN hr_employeepersonaldetail emp ON emp.`EMP_NO` = inc.`ID`
                                   INNER JOIN `hr_employeedepartmentdetails` dp ON dp.`Emp_No` = inc.`ID` AND dp.`ToDate` IS NULL
                                   INNER JOIN `hr_subdepartment` sd ON sd.`SDID`=dp.`DeptCode`
                                   INNER JOIN lcs_user_location lul ON lul.city_code=inc.city_id
                                   INNER JOIN `hr_incrementstatus` st ON st.`StatusID` = inc.`IncStatusId`
                                   WHERE lul.userid='" + StateHelper.userid + "' AND  inc.`IncStatusId` = 1 AND emp.`P_CITY_CODE` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "') ";
        if (ddlCity.SelectedValue != string.Empty)
        {
            sqlQuery += " AND sd.`ParentID` = '" + ddlCity.SelectedValue + "' ";
        }

        if (ddlDepartments.SelectedValue != string.Empty)
        {
            sqlQuery += " AND  dp.`DeptCode` = '" + ddlDepartments.SelectedValue + "' ";
        }
        sqlQuery += " AND emp.`LEFT_DATE` IS NULL   ORDER BY  inc.Code DESC";

        return DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
    }
    private static DataTable BindDDLIncrementStatus(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT  StatusID,StatusName FROM `hr_incrementstatus` WHERE `IsActive` = 1;");
    }
    //protected void dg1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{
    //    try
    //    {
    //        if (Session[page_id] != null)
    //        {
    //            DataTable _dataTable = (DataTable)Session[page_id];
    //            if (_dataTable != null)
    //            {
    //                if (_dataTable.Rows.Count > 0)
    //                {
    //                    dg1.PageIndex = e.NewPageIndex;
    //                    dg1.DataSource = _dataTable;
    //                    dg1.DataBind();
    //                    decimal total = 0; ;
    //                    dg1.FooterRow.Cells[0].Text = "Total";
    //                    dg1.FooterRow.Cells[1].Font.Bold = true;
    //                    dg1.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
    //                    total = _dataTable.AsEnumerable().Sum(row => row.Field<decimal>(_dataTable.Columns[6].ToString()));
    //                    dg1.FooterRow.Cells[6].Text = total.ToString();
    //                    dg1.FooterRow.Cells[6].Font.Bold = true;
    //                    dg1.FooterRow.BackColor = System.Drawing.Color.Beige;
    //                }
    //            }
    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //        ErrorLogger.LogError(ex);
    //        message("Unknown Error.", true);
    //    }
    //}
    protected void dg1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if (Session[page_id] != null)
            {
                DataTable dt = (DataTable)Session[page_id];
                if (dt != null && dt.Rows.Count > 0)
                {
                    dg1.PageIndex = e.NewPageIndex;
                    dg1.DataSource = dt;
                    dg1.DataBind();


                    decimal grandTotal = dt.AsEnumerable().Sum(row => row.Field<decimal>("Amount"));


                    decimal pageTotal = 0;
                    foreach (GridViewRow row in dg1.Rows)
                    {
                        Label lblAmount = (Label)row.FindControl("lblAmount");
                        decimal amount = 0;
                        if (lblAmount != null && decimal.TryParse(lblAmount.Text, out amount))
                        {
                            pageTotal += amount;
                        }
                    }

                    dg1.FooterRow.Cells[0].ColumnSpan = 6;
                    dg1.FooterRow.Cells[0].Text = "Sub Total: " + pageTotal.ToString("N2") + " | Grand Total: " + grandTotal.ToString("N2");
                    dg1.FooterRow.Cells[0].Font.Bold = true;
                    dg1.FooterRow.Cells[0].HorizontalAlign = HorizontalAlign.Right;

                    for (int i = 1; i <= 6; i++)
                    {
                        dg1.FooterRow.Cells.RemoveAt(1);
                    }

                    dg1.FooterRow.BackColor = System.Drawing.Color.Beige;
                }
            }
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error.", true);
        }
    }



    protected void dg1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //Find the DropDownList in the Row
            DropDownList ddlIncrementStatus = (e.Row.FindControl("ddlIncrementStatus") as DropDownList);
            ddlIncrementStatus.DataSource = dtIncrementStatus;
            ddlIncrementStatus.DataTextField = "StatusName";
            ddlIncrementStatus.DataValueField = "StatusID";
            ddlIncrementStatus.DataBind();

            ////Add Default Item in the DropDownList
            //ddlIncrementStatus.Items.Insert(0, new ListItem("Please select"));

            ////Select the Country of Customer in DropDownList
            //string country = (e.Row.FindControl("lblCountry") as Label).Text;
            //ddlIncrementStatus.Items.FindByValue(country).Selected = true;
        }
    }




    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT PDID,PDName FROM `hr_parentdepartment` "));
            while (reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["PDName"].ToString(), reader["PDID"].ToString()));
            }
        }


        return _cities.ToArray();

    }
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetDepartments(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _departmentsList = new List<CascadingDropDownNameValue>();
        string sqlQuery = @"SELECT SDID,FullName FROM `hr_subdepartment` d WHERE ParentID=@cityID ORDER BY d.FullName ";
        var cityCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@cityID", cityCode["city"]));
            while (reader.Read())
            {
                _departmentsList.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["SDID"].ToString()));

            }
        }


        return _departmentsList.ToArray();

    }

    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        string query = string.Empty;
        string EmpSalaryQuery = string.Empty;
        int noOfRowsAffected = 0;
        decimal FixGross = 0;
        decimal BasicSalary = 0;
        decimal AllownceAmnt = 0;
        decimal HouseRent = 0;
        decimal Medical = 0;
        decimal Utility = 0;
        decimal BasicImcrementAmount = 0;
        decimal BasicDecrementAmount = 0;
        //decimal FinalIncrementAmount = 0;
        decimal FinalDecrementAmount = 0;
        string code;




        try
        {

            using (var con = DAL.GetConnection())
            {
                _transaction = con.BeginTransaction();

                foreach (GridViewRow row in dg1.Rows)
                {

                    Label EmpNO = (Label)row.FindControl("lblEmp_No");
                    Label DecrementAmount = (Label)row.FindControl("lblAmount");
                    Label IncrementAmount = (Label)row.FindControl("lblAmount");
                    DropDownList incStatus = (DropDownList)row.FindControl("ddlIncrementStatus");
                    Label DecrementDate = (Label)row.FindControl("lblFromDate");
                    Label IncementDate = (Label)row.FindControl("lblFromDate");
                    Label type = (Label)row.FindControl("lblmode");
                    LinkButton btn = (LinkButton)row.FindControl("lnkgbrid");
                    // for increment 
                    if (type.Text != "D")
                    {

                        if (incStatus.SelectedValue == "2")
                        {
                            BasicSalary = 0;
                            AllownceAmnt = 0;
                            HouseRent = 0;
                            Medical = 0;
                            Utility = 0;

                            EmpSalaryQuery = $@"SELECT 
  hr.`Code`,
  hr.`Emp_No`,

  empdet.`NAME`,


  (SELECT `FixGrossSalary`(hr.`Emp_No`)) AS FixGrossSalary,
 (SELECT `GrossSalaryWithFixAllownce`(hr.`Emp_No`)) as GrossSalaryWithFixAllownce,

 -- (SELECT GetEmpFuel(hr.`Emp_No`)) AS EmpFuel,
  (SELECT
  ((IFNULL((SELECT Amount FROM hr_employee_parttime WHERE emp_no = hr.`Emp_No` AND
 NOW() BETWEEN fromdate AND IFNULL(todate,'2099-08-28') ORDER BY CODE DESC LIMIT 1),0)+
 IFNULL((SELECT  SUM(VALUE) amt 
 FROM hr_employeeextras WHERE emp_no=hr.`Emp_No` 
 AND YEAR=" + DateTime.Now.Year + " AND MONTH=" + DateTime.Now.Month + " AND `Extra_type`='A'),0)+ " +
     " (IFNULL((SELECT  SUM(VALUE) amt  FROM hr_employeeextras WHERE emp_no=hr.`Emp_No`  AND YEAR=" + DateTime.Now.Year + " AND MONTH=" + DateTime.Now.Month + " AND `Extra_type`='D'),0) * ((SELECT `GetCurrentSalary`(hr.`Emp_No`,NOW()))/30))+ " +
    " (IFNULL((SELECT  SUM(VALUE) amt FROM hr_employeeextras WHERE emp_no=hr.`Emp_No` AND YEAR=" + DateTime.Now.Year + " AND MONTH=" + DateTime.Now.Month + " AND `Extra_type`='H'),0) *  ((((SELECT `GetCurrentSalary`(hr.`Emp_No`,NOW()))/30))/8)) + IFNULL((SELECT  SUM(Amount) Amount  FROM hr_employeecommissiondetails WHERE " +
     " Emp_No = hr.`Emp_No` AND YEAR = YEAR(CURRENT_DATE()) AND MONTH = MONTH(CURRENT_DATE()) GROUP BY CommType),0.00) ) " +
     " +(IFNULL(( SELECT SUM(`Fix_Amount`) FROM `hr_allow_ded_details` al " +
     "     INNER JOIN `hr_employeead_details` ad ON ad.`AD_Code` = al.`Code` " +
      "    WHERE ad.`Emp_No` = hr.`Emp_No` AND ad.IsFixedAllownce = b'0' AND al.Type='A' AND ad.`EffectiveTo` IS NULL),0))  " +
    " ) ) AS OtherAllownces, hr.`EffectiveFrom`,hr.`EffectiveTo`, hr.`amtCash`,hr.`current_flag`,hr.comments " +

    " FROM `hr_employeesalarydetails` hr INNER JOIN `hr_employeepersonaldetail` empDet ON hr.`Emp_No`=empDet.`EMP_NO` " +
    " WHERE hr.`Emp_No`='" + EmpNO.Text + "' order by hr.`Code` desc ;";

                            var _salaryDetailList = DAL.ExecuteDataTable(con, CommandType.Text, EmpSalaryQuery);

                            // FixGross = Convert.ToDecimal(IncrementAmount.Text) + Convert.ToDecimal(_salaryDetailList.Rows[0]["GrossSalaryWithFixAllownce"].ToString());
                            decimal increment = 0;
                            decimal.TryParse(IncrementAmount.Text, out increment);

                            decimal gross = 0;
                            decimal.TryParse(_salaryDetailList.Rows[0]["FixGrossSalary"].ToString(), out gross);

                            string CurrentFlag = _salaryDetailList.Rows[0]["current_flag"].ToString();

                            FixGross = increment + gross;

                            code = _salaryDetailList.Rows[0]["Code"].ToString();

                            if (FixGross >= 40000)
                            {
                                //BasicSalary = Math.Round(((Convert.ToDecimal( FixGross * 65) / 100), 0));
                                BasicSalary = Math.Round(Convert.ToDecimal(FixGross * 65) / 100, 0);


                                AllownceAmnt = Math.Round(FixGross - BasicSalary, 0);
                                HouseRent = Math.Round((BasicSalary * 30 / 100), 0);
                                Medical = Math.Round((BasicSalary * 10 / 100), 0);
                                Utility = Math.Round((AllownceAmnt - (HouseRent + Medical)), 0);
                                BasicImcrementAmount = Math.Round(((Convert.ToDecimal(IncrementAmount.Text) * 65) / 100), 0);

                                // FinalIncrementAmount = BasicSalary - BasicImcrementAmount;






                                string _sqlQuery = @"
             SET @salAmt = " + Convert.ToDecimal(BasicSalary) + " - ((SELECT IFNULL(SUM(IFNULL( inc.Amount,0)),0)  FROM hr_increment inc " +

            " WHERE TRIM(inc.ID)='" + EmpNO.Text + "' AND fromDate<=NOW() AND inc.Type='I')- (SELECT IFNULL(SUM(IFNULL( inc.Amount,0)),0)  FROM hr_increment inc " +
                    " WHERE TRIM(inc.ID)= '" + EmpNO.Text + "' AND fromDate<=NOW() AND inc.Type='D')); " +
                    "UPDATE hr_employeesalarydetails SET SalaryAmount=@salAmt, EffectiveFrom=@EffectiveFrom,  IncrementAmount= @salAmt, Current_Flag = @Current_Flag,AmtCash = @AmtCash,Comments = @Comments,   UpdatedBy = @UpdatedBy,Updated_Date = @Updated_Date WHERE Code = @Code ;";


                                //                       string _sqlQuery = @"  
                                //                                              SET @salAmt = " + Convert.ToDecimal(BasicSalary <= 0 ? 0 : BasicSalary) +
                                //        " - ((SELECT IFNULL(SUM(IFNULL( inc.Amount,0)),0)  FROM hr_increment inc " +
                                //    " WHERE TRIM(inc.ID)='" + EmpNO.Text + "' AND fromDate<=NOW() AND inc.Type='I' AND inc.IncStatusID=2 )- (SELECT IFNULL(SUM(IFNULL( inc.Amount,0)),0)  FROM hr_increment inc " +
                                //    " WHERE TRIM(inc.ID)= '" + EmpNO.Text + "' AND fromDate<=NOW() AND inc.Type='D' AND inc.IncStatusID=2 )); " +
                                //"UPDATE hr_employeesalarydetails SET SalaryAmount=@salAmt, IncrementAmount= @salAmt, UpdatedBy = @UpdatedBy,Updated_Date = @Updated_Date WHERE Code = @Code ;";


                                var allowncesCodes = con.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = HouseRent, @medical = Medical, @utility = Utility }, commandTimeout: int.MaxValue).Result;




                                var dictionary = new Dictionary<int, string> { { 1, "House Rent " + HouseRent }, { 2, "Medical " + Medical }, { 3, "Utility " + Utility } };
                                var ShortName = new Dictionary<int, string> { { 1, "HR" }, { 2, "MD" }, { 3, "UT" } /*, { 4, "ENT" }, { 5, "CN" }, { 6, "COLA" } */ };
                                var glCodes = new Dictionary<int, int> { { 1, 164 }, { 2, 167 }, { 3, 164 } /* , { 4, 263 }, { 5, 306 }, { 6, 164 } */ };

                                if (allowncesCodes.ToList().Count == 0)
                                {
                                    string QueryinsertAllownces = string.Empty;
                                    for (int i = 1; i <= 3; i++)
                                    {
                                        string val = dictionary.Single(x => x.Key == i).Value;
                                        string shtName = ShortName.Single(x => x.Key == i).Value;
                                        int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                        QueryinsertAllownces += @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                          Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Auto Allownce Open','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";
                                    }

                                    DAL.ExecuteNonQuery(con, CommandType.Text, QueryinsertAllownces);


                                    var abc = con.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (
SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = HouseRent, @medical = Medical, @utility = Utility }, commandTimeout: int.MaxValue).Result;


                                    allowncesCodes = abc;

                                }


                                if (allowncesCodes.ToList().Count > 0)
                                {

                                    string _insertQuery = string.Empty;
                                    _insertQuery = @"UPDATE hr_employeead_details SET `EffectiveTo` = now() WHERE Emp_no = '" + EmpNO.Text + "' AND `EffectiveTo` IS NULL AND IsFixedAllownce = b'1';";

                                    for (int i = 1; i <= 3; i++)
                                    {
                                        var allownceObj = allowncesCodes.FirstOrDefault(x => x.ID == i);
                                        if (allownceObj == null)
                                        {
                                            string val = dictionary.Single(x => x.Key == i).Value;
                                            string shtName = ShortName.Single(x => x.Key == i).Value;
                                            int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                            string QueryinsertAllowncesSingle = @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                              Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Auto Allownce Open','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";


                                            DAL.ExecuteNonQuery(con, CommandType.Text, QueryinsertAllowncesSingle);
                                            // throw new ArgumentException(val+" Allownce not Found.Firstly Open Allownce!");
                                        }

                                        else
                                        {

                                            _insertQuery += @"
                            SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_employeead_details`);
                            INSERT INTO hr_employeead_details VALUES (@CID,'" + EmpNO.Text + "','" + allownceObj.Code + "','" + Convert.ToDateTime(IncementDate.Text.Split('/')[2] + "-" + IncementDate.Text.Split('/')[1] + "-" + IncementDate.Text.Split('/')[0]).ToString("yyyy-MM-dd") + "',NULL," + DateTime.Now.Year + ",NULL,'Salary Breakup',b'1','" + StateHelper.userid + "',Now(),'" + StateHelper.userid + "',Now());";

                                        }
                                    }

                                    DAL.ExecuteNonQuery(con, CommandType.Text, _insertQuery);

                                }

                                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                                            new MySqlParameter("@Code",code),
                                            new MySqlParameter("@Emp_No",EmpNO.Text),
                                            new MySqlParameter("@SalaryAmount",BasicSalary),
                                            new MySqlParameter("@EffectiveFrom",DateTime.Now),
                                            new MySqlParameter("@IncrementAmount",BasicSalary),
                                           new MySqlParameter("@Current_Flag",CurrentFlag),
                                           new MySqlParameter("@AmtCash","0"),
                                         // new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text)?DBNull.Value:(object)txtComments.Text.Trim()),
                                           
                                            new MySqlParameter("@UpdatedBy",StateHelper.userid),
                                            new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                                int noOfRowsUpdated = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

                                if (!string.IsNullOrEmpty(EmpNO.Text) && !string.IsNullOrEmpty(incStatus.SelectedValue))
                                {
                                    query = string.Format("Update hr_increment Set IncStatusId = {0} , Amount={1}, Updated_Date=now() where ID = '{3}' and IncStatusId = 1 and code='{4}';", incStatus.SelectedValue.ToString(), increment, DateTime.Now, EmpNO.Text, btn.Text);
                                }
                            }

                            else if (FixGross < 40000)
                            {
                                BasicSalary = Math.Round(((FixGross * 80) / 100), 0);
                                AllownceAmnt = Math.Round(FixGross - BasicSalary, 0);
                                HouseRent = Math.Round((BasicSalary * 13.93m / 100), 0);
                                Medical = Math.Round((BasicSalary * 2.59m / 100), 0);
                                Utility = Math.Round((AllownceAmnt - (HouseRent + Medical)), 0);
                                BasicImcrementAmount = Math.Round(((Convert.ToDecimal(IncrementAmount.Text) * 80) / 100), 0);
                                //FinalIncrementAmount = BasicSalary - BasicImcrementAmount;




                                string _sqlQuery = @"
             SET @salAmt = " + Convert.ToDecimal(BasicSalary) + " - ((SELECT IFNULL(SUM(IFNULL( inc.Amount,0)),0)  FROM hr_increment inc " +
                     " WHERE TRIM(inc.ID)='" + EmpNO.Text + "' AND fromDate<=NOW() AND inc.Type='I')- (SELECT IFNULL(SUM(IFNULL( inc.Amount,0)),0)  FROM hr_increment inc " +
                    " WHERE TRIM(inc.ID)= '" + EmpNO.Text + "' AND fromDate<=NOW() AND inc.Type='D')); " +
                    "UPDATE hr_employeesalarydetails SET SalaryAmount=@salAmt, EffectiveFrom=@EffectiveFrom,  IncrementAmount= @salAmt, Current_Flag = @Current_Flag,AmtCash = @AmtCash,Comments = @Comments,   UpdatedBy = @UpdatedBy,Updated_Date = @Updated_Date WHERE Code = @Code ;";



                                var allowncesCodes = con.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = HouseRent, @medical = Medical, @utility = Utility }, commandTimeout: int.MaxValue).Result;




                                var dictionary = new Dictionary<int, string> { { 1, "House Rent " + HouseRent }, { 2, "Medical " + Medical }, { 3, "Utility " + Utility } };
                                var ShortName = new Dictionary<int, string> { { 1, "HR" }, { 2, "MD" }, { 3, "UT" } /*, { 4, "ENT" }, { 5, "CN" }, { 6, "COLA" } */ };
                                var glCodes = new Dictionary<int, int> { { 1, 164 }, { 2, 167 }, { 3, 164 } /* , { 4, 263 }, { 5, 306 }, { 6, 164 } */ };

                                if (allowncesCodes.ToList().Count == 0)
                                {
                                    string QueryinsertAllownces = string.Empty;
                                    for (int i = 1; i <= 3; i++)
                                    {
                                        string val = dictionary.Single(x => x.Key == i).Value;
                                        string shtName = ShortName.Single(x => x.Key == i).Value;
                                        int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                        QueryinsertAllownces += @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                          Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Auto Allownce Open','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";
                                    }

                                    DAL.ExecuteNonQuery(con, CommandType.Text, QueryinsertAllownces);


                                    var abc = con.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (
SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = HouseRent, @medical = Medical, @utility = Utility }, commandTimeout: int.MaxValue).Result;


                                    allowncesCodes = abc;

                                }


                                if (allowncesCodes.ToList().Count > 0)
                                {

                                    string _insertQuery = string.Empty;
                                    _insertQuery = @"UPDATE hr_employeead_details SET `EffectiveTo` = now() WHERE Emp_no = '" + EmpNO.Text + "' AND `EffectiveTo` IS NULL AND IsFixedAllownce = b'1';";

                                    for (int i = 1; i <= 3; i++)
                                    {
                                        var allownceObj = allowncesCodes.FirstOrDefault(x => x.ID == i);
                                        if (allownceObj == null)
                                        {
                                            string val = dictionary.Single(x => x.Key == i).Value;
                                            string shtName = ShortName.Single(x => x.Key == i).Value;
                                            int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                            string QueryinsertAllowncesSingle = @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                              Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Auto Allownce Open','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";


                                            DAL.ExecuteNonQuery(con, CommandType.Text, QueryinsertAllowncesSingle);
                                            // throw new ArgumentException(val+" Allownce not Found.Firstly Open Allownce!");
                                        }
                                        else
                                        {



                                            _insertQuery += @"
                            SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_employeead_details`);
                            INSERT INTO hr_employeead_details VALUES (@CID,'" + EmpNO.Text + "','" + allownceObj.Code + "','" + Convert.ToDateTime(IncementDate.Text.Split('/')[2] + "-" + IncementDate.Text.Split('/')[1] + "-" + IncementDate.Text.Split('/')[0]).ToString("yyyy-MM-dd") + "',NULL," + DateTime.Now.Year + ",NULL,'Salary Breakup',b'1','" + StateHelper.userid + "',Now(),'" + StateHelper.userid + "',Now());";
                                        }
                                    }

                                    DAL.ExecuteNonQuery(con, CommandType.Text, _insertQuery);

                                }

                                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                                            new MySqlParameter("@Code",code),
                                            new MySqlParameter("@Emp_No",EmpNO.Text),
                                           new MySqlParameter("@SalaryAmount",BasicSalary),
                                            new MySqlParameter("@EffectiveFrom",DateTime.Now),
                                            new MySqlParameter("@IncrementAmount",BasicSalary),
                                           new MySqlParameter("@Current_Flag",CurrentFlag),
                                           new MySqlParameter("@AmtCash","0"),
                                          //new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text)?DBNull.Value:(object)txtComments.Text.Trim()),
                                          
                                            new MySqlParameter("@UpdatedBy",StateHelper.userid),
                                            new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                                int noOfRowsUpdated = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

                                if (!string.IsNullOrEmpty(EmpNO.Text) && !string.IsNullOrEmpty(incStatus.SelectedValue))
                                {
                                    query = string.Format("Update hr_increment Set IncStatusId = {0} , Amount={1}, Updated_Date=now() where ID = '{3}' and IncStatusId = 1 and code='{4}';", incStatus.SelectedValue.ToString(), increment, DateTime.Now, EmpNO.Text, btn.Text);
                                }
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(EmpNO.Text) && !string.IsNullOrEmpty(incStatus.SelectedValue))
                                {
                                    query = string.Format("Update hr_increment Set IncStatusId = {0} , Updated_Date=now()  where ID = {1} and IncStatusId = 1 and code='{2}';", incStatus.SelectedValue.ToString(), EmpNO.Text, btn.Text);
                                }
                            }


                        }

                        else if (incStatus.SelectedValue == "3")
                        {
                            if (!string.IsNullOrEmpty(EmpNO.Text) && !string.IsNullOrEmpty(incStatus.SelectedValue))
                            {
                                query = string.Format("Update hr_increment Set IncStatusId = {0} , Updated_Date=now()  where ID = {1} and IncStatusId = 1 and code='{2}';", incStatus.SelectedValue.ToString(), EmpNO.Text, btn.Text);
                            }
                        }
                    }

                    else if (type.Text == "D")
                    {
                        if (incStatus.SelectedValue == "2")
                        {
                            BasicSalary = 0;
                            AllownceAmnt = 0;
                            HouseRent = 0;
                            Medical = 0;
                            Utility = 0;

                            EmpSalaryQuery = $@"SELECT 
  hr.`Code`,
  hr.`Emp_No`,
  empdet.`NAME`,

  (SELECT `FixGrossSalary`(hr.`Emp_No`)) AS FixGrossSalary,
  (SELECT `GrossSalaryWithFixAllownce`(hr.`Emp_No`)) as GrossSalaryWithFixAllownce,

 -- (SELECT GetEmpFuel(hr.`Emp_No`)) AS EmpFuel,
  (SELECT
  ((IFNULL((SELECT Amount FROM hr_employee_parttime WHERE emp_no = hr.`Emp_No` AND
 NOW() BETWEEN fromdate AND IFNULL(todate,'2099-08-28') ORDER BY CODE DESC LIMIT 1),0)+
 IFNULL((SELECT  SUM(VALUE) amt 
 FROM hr_employeeextras WHERE emp_no=hr.`Emp_No` 
 AND YEAR=" + DateTime.Now.Year + " AND MONTH=" + DateTime.Now.Month + " AND `Extra_type`='A'),0)+ " +
     " (IFNULL((SELECT  SUM(VALUE) amt  FROM hr_employeeextras WHERE emp_no=hr.`Emp_No`  AND YEAR=" + DateTime.Now.Year + " AND MONTH=" + DateTime.Now.Month + " AND `Extra_type`='D'),0) * ((SELECT `GetCurrentSalary`(hr.`Emp_No`,NOW()))/30))+ " +
    " (IFNULL((SELECT  SUM(VALUE) amt FROM hr_employeeextras WHERE emp_no=hr.`Emp_No` AND YEAR=" + DateTime.Now.Year + " AND MONTH=" + DateTime.Now.Month + " AND `Extra_type`='H'),0) *  ((((SELECT `GetCurrentSalary`(hr.`Emp_No`,NOW()))/30))/8)) + IFNULL((SELECT  SUM(Amount) Amount  FROM hr_employeecommissiondetails WHERE " +
     " Emp_No = hr.`Emp_No` AND YEAR = YEAR(CURRENT_DATE()) AND MONTH = MONTH(CURRENT_DATE()) GROUP BY CommType),0.00) ) " +
     " +(IFNULL(( SELECT SUM(`Fix_Amount`) FROM `hr_allow_ded_details` al " +
     "     INNER JOIN `hr_employeead_details` ad ON ad.`AD_Code` = al.`Code` " +
      "    WHERE ad.`Emp_No` = hr.`Emp_No` AND ad.IsFixedAllownce = b'0' AND al.Type='A' AND ad.`EffectiveTo` IS NULL),0))  " +
    " ) ) AS OtherAllownces, hr.`EffectiveFrom`,hr.`EffectiveTo`, hr.`amtCash`,hr.`current_flag`,hr.comments " +

    " FROM `hr_employeesalarydetails` hr INNER JOIN `hr_employeepersonaldetail` empDet ON hr.`Emp_No`=empDet.`EMP_NO` " +
    " WHERE hr.`Emp_No`='" + EmpNO.Text + "' order by hr.`Code` desc ;";


                            var _salaryDetailList = DAL.ExecuteDataTable(con, CommandType.Text, EmpSalaryQuery);


                            decimal gross = Convert.ToDecimal(_salaryDetailList.Rows[0]["FixGrossSalary"].ToString());
                            string CurrentFlag = _salaryDetailList.Rows[0]["current_flag"].ToString();
                            decimal decrementAmount = Convert.ToDecimal(DecrementAmount.Text);
                            FixGross = gross - decrementAmount;
                            code = _salaryDetailList.Rows[0]["Code"].ToString();

                            if (FixGross >= 40000)
                            {
                                BasicSalary = Math.Round(((FixGross * 65) / 100), 0);
                                AllownceAmnt = Math.Round(FixGross - BasicSalary, 0);
                                HouseRent = Math.Round((BasicSalary * 30 / 100), 0);
                                Medical = Math.Round((BasicSalary * 10 / 100), 0);
                                Utility = Math.Round((AllownceAmnt - (HouseRent + Medical)), 0);
                                BasicDecrementAmount = Math.Round(((Convert.ToDecimal(DecrementAmount.Text) * 65) / 100), 0);

                                FinalDecrementAmount = BasicSalary - BasicDecrementAmount;



                                // decimal salAmt = FinalDecrementAmount <= 0 ? 0 : FinalDecrementAmount;

                                //                            string _sqlQuery = @"
                                //UPDATE hr_employeesalarydetails 
                                //SET SalaryAmount = @salAmt, 
                                //
                                //
                                //
                                //
                                //    Amount = @salAmt, 
                                //    UpdatedBy = @UpdatedBy, 
                                //    Updated_Date = @Updated_Date 
                                //WHERE Code = @Code;";


                                string _sqlQuery = @"  
                                                       SET @salAmt = " + Convert.ToDecimal(BasicSalary <= 0 ? 0 : BasicSalary) + " - ((SELECT IFNULL(SUM(IFNULL( inc.Amount,0)),0)  FROM hr_increment inc " +
             " WHERE TRIM(inc.ID)='" + EmpNO.Text + "' AND fromDate<=NOW() AND inc.Type='I' AND inc.IncStatusID=2 )- (SELECT IFNULL(SUM(IFNULL( inc.Amount,0)),0)  FROM hr_increment inc " +
             " WHERE TRIM(inc.ID)= '" + EmpNO.Text + "' AND fromDate<=NOW() AND inc.Type='D' AND inc.IncStatusID=2 )); " +
         "UPDATE hr_employeesalarydetails SET SalaryAmount=@salAmt, IncrementAmount= @salAmt, UpdatedBy = @UpdatedBy,Updated_Date = @Updated_Date WHERE Code = @Code ;";



                                var allowncesCodes = con.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = HouseRent, @medical = Medical, @utility = Utility }, commandTimeout: int.MaxValue).Result;




                                var dictionary = new Dictionary<int, string> { { 1, "House Rent " + HouseRent }, { 2, "Medical " + Medical }, { 3, "Utility " + Utility } };
                                var ShortName = new Dictionary<int, string> { { 1, "HR" }, { 2, "MD" }, { 3, "UT" } /*, { 4, "ENT" }, { 5, "CN" }, { 6, "COLA" } */ };
                                var glCodes = new Dictionary<int, int> { { 1, 164 }, { 2, 167 }, { 3, 164 } /* , { 4, 263 }, { 5, 306 }, { 6, 164 } */ };

                                if (allowncesCodes.ToList().Count == 0)
                                {
                                    string QueryinsertAllownces = string.Empty;
                                    for (int i = 1; i <= 3; i++)
                                    {
                                        string val = dictionary.Single(x => x.Key == i).Value;
                                        string shtName = ShortName.Single(x => x.Key == i).Value;
                                        int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                        QueryinsertAllownces += @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                          Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Auto Allownce Open','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";
                                    }

                                    DAL.ExecuteNonQuery(con, CommandType.Text, QueryinsertAllownces);


                                    var abc = con.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (
SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = HouseRent, @medical = Medical, @utility = Utility }, commandTimeout: int.MaxValue).Result;


                                    allowncesCodes = abc;

                                }


                                if (allowncesCodes.ToList().Count > 0)
                                {

                                    string _insertQuery = string.Empty;
                                    _insertQuery = @"UPDATE hr_employeead_details SET `EffectiveTo` = now() WHERE Emp_no = '" + EmpNO.Text + "' AND `EffectiveTo` IS NULL AND IsFixedAllownce = b'1';";

                                    for (int i = 1; i <= 3; i++)
                                    {
                                        var allownceObj = allowncesCodes.FirstOrDefault(x => x.ID == i);
                                        if (allownceObj == null)
                                        {
                                            string val = dictionary.Single(x => x.Key == i).Value;
                                            string shtName = ShortName.Single(x => x.Key == i).Value;
                                            int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                            string QueryinsertAllowncesSingle = @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                              Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Auto Allownce Open','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";


                                            DAL.ExecuteNonQuery(con, CommandType.Text, QueryinsertAllowncesSingle);
                                            // throw new ArgumentException(val+" Allownce not Found.Firstly Open Allownce!");
                                        }

                                        _insertQuery += @"
                            SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_employeead_details`);
                            INSERT INTO hr_employeead_details VALUES (@CID,'" + EmpNO.Text + "','" + allownceObj.Code + "','" + Convert.ToDateTime(DecrementDate.Text.Split('/')[2] + "-" + DecrementDate.Text.Split('/')[1] + "-" + DecrementDate.Text.Split('/')[0]).ToString("yyyy-MM-dd") + "',NULL," + DateTime.Now.Year + ",NULL,'Salary Breakup',b'1','" + StateHelper.userid + "',Now(),'" + StateHelper.userid + "',Now());";

                                    }

                                    DAL.ExecuteNonQuery(con, CommandType.Text, _insertQuery);

                                }

                                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                                            new MySqlParameter("@Code",code),
                                            new MySqlParameter("@Emp_No",EmpNO.Text),
                                            new MySqlParameter("@SalaryAmount",BasicSalary),
                                            new MySqlParameter("@EffectiveFrom",DateTime.Now),
                                            new MySqlParameter("@IncrementAmount",BasicSalary),
                                           new MySqlParameter("@Current_Flag",CurrentFlag),
                                           new MySqlParameter("@AmtCash","0"),
                                         // new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text)?DBNull.Value:(object)txtComments.Text.Trim()),
                                           
                                            new MySqlParameter("@UpdatedBy",StateHelper.userid),
                                            new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                                int noOfRowsUpdated = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

                                if (!string.IsNullOrEmpty(EmpNO.Text) && !string.IsNullOrEmpty(incStatus.SelectedValue))
                                {
                                    query += string.Format("Update hr_increment Set IncStatusId = {0} , Amount={1}, Updated_Date=now() where ID = '{3}' and IncStatusId = 1 and code='{4}';", incStatus.SelectedValue.ToString(), decrementAmount, DateTime.Now, EmpNO.Text, btn.Text);
                                }
                            }

                            else if (FixGross < 40000)
                            {
                                BasicSalary = Math.Round(((FixGross * 80) / 100), 0);
                                AllownceAmnt = Math.Round(FixGross - BasicSalary, 0);
                                HouseRent = Math.Round((BasicSalary * 13.93m / 100), 0);
                                Medical = Math.Round((BasicSalary * 2.59m / 100), 0);
                                Utility = Math.Round((AllownceAmnt - (HouseRent + Medical)), 0);
                                BasicDecrementAmount = Math.Round(((Convert.ToDecimal(DecrementAmount.Text) * 80) / 100), 0);



                                // FinalDecrementAmount = BasicSalary - BasicDecrementAmount;


                                //                            decimal salAmt = FinalDecrementAmount <= 0 ? 0 : FinalDecrementAmount;

                                //                            string _sqlQuery = @"
                                //UPDATE hr_employeesalarydetails 
                                //SET SalaryAmount = @salAmt, 
                                //    IncrementAmount = @salAmt, 
                                //    UpdatedBy = @UpdatedBy, 
                                //    Updated_Date = @Updated_Date 
                                //WHERE Code = @Code;";


                                string _sqlQuery = @"  
                                                       SET @salAmt = " + Convert.ToDecimal(BasicSalary <= 0 ? 0 : BasicSalary) + " - ((SELECT IFNULL(SUM(IFNULL( inc.Amount,0)),0)  FROM hr_increment inc " +
             " WHERE TRIM(inc.ID)='" + EmpNO.Text + "' AND fromDate<=NOW() AND inc.Type='I' AND inc.IncStatusID=2 )- (SELECT IFNULL(SUM(IFNULL( inc.Amount,0)),0)  FROM hr_increment inc " +
             " WHERE TRIM(inc.ID)= '" + EmpNO.Text + "' AND fromDate<=NOW() AND inc.Type='D' AND inc.IncStatusID=2 )); " +
         "UPDATE hr_employeesalarydetails SET SalaryAmount=@salAmt, IncrementAmount= @salAmt, UpdatedBy = @UpdatedBy,Updated_Date = @Updated_Date WHERE Code = @Code ;";




                                var allowncesCodes = con.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = HouseRent, @medical = Medical, @utility = Utility }, commandTimeout: int.MaxValue).Result;




                                var dictionary = new Dictionary<int, string> { { 1, "House Rent " + HouseRent }, { 2, "Medical " + Medical }, { 3, "Utility " + Utility } };
                                var ShortName = new Dictionary<int, string> { { 1, "HR" }, { 2, "MD" }, { 3, "UT" } /*, { 4, "ENT" }, { 5, "CN" }, { 6, "COLA" } */ };
                                var glCodes = new Dictionary<int, int> { { 1, 164 }, { 2, 167 }, { 3, 164 } /* , { 4, 263 }, { 5, 306 }, { 6, 164 } */ };

                                if (allowncesCodes.ToList().Count == 0)
                                {
                                    string QueryinsertAllownces = string.Empty;
                                    for (int i = 1; i <= 3; i++)
                                    {
                                        string val = dictionary.Single(x => x.Key == i).Value;
                                        string shtName = ShortName.Single(x => x.Key == i).Value;
                                        int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                        QueryinsertAllownces += @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                          Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Auto Allownce Open','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";
                                    }

                                    DAL.ExecuteNonQuery(con, CommandType.Text, QueryinsertAllownces);


                                    var abc = con.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (
SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = HouseRent, @medical = Medical, @utility = Utility }, commandTimeout: int.MaxValue).Result;


                                    allowncesCodes = abc;

                                }


                                if (allowncesCodes.ToList().Count > 0)
                                {

                                    string _insertQuery = string.Empty;
                                    _insertQuery = @"UPDATE hr_employeead_details SET `EffectiveTo` = now() WHERE Emp_no = '" + EmpNO.Text + "' AND `EffectiveTo` IS NULL AND IsFixedAllownce = b'1';";

                                    for (int i = 1; i <= 3; i++)
                                    {
                                        var allownceObj = allowncesCodes.FirstOrDefault(x => x.ID == i);
                                        if (allownceObj == null)
                                        {
                                            string val = dictionary.Single(x => x.Key == i).Value;
                                            string shtName = ShortName.Single(x => x.Key == i).Value;
                                            int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                            string QueryinsertAllowncesSingle = @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                              Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Auto Allownce Open','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";


                                            DAL.ExecuteNonQuery(con, CommandType.Text, QueryinsertAllowncesSingle);
                                            // throw new ArgumentException(val+" Allownce not Found.Firstly Open Allownce!");
                                        }

                                        _insertQuery += @"
                            SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_employeead_details`);
                            INSERT INTO hr_employeead_details VALUES (@CID,'" + EmpNO.Text + "','" + allownceObj.Code + "','" + Convert.ToDateTime(DecrementDate.Text.Split('/')[2] + "-" + DecrementDate.Text.Split('/')[1] + "-" + DecrementDate.Text.Split('/')[0]).ToString("yyyy-MM-dd") + "',NULL," + DateTime.Now.Year + ",NULL,'Salary Breakup',b'1','" + StateHelper.userid + "',Now(),'" + StateHelper.userid + "',Now());";

                                    }

                                    DAL.ExecuteNonQuery(con, CommandType.Text, _insertQuery);

                                }

                                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                                            new MySqlParameter("@Code",code),
                                            new MySqlParameter("@Emp_No",EmpNO.Text),
                                           new MySqlParameter("@SalaryAmount",BasicSalary),
                                            new MySqlParameter("@EffectiveFrom",DateTime.Now),
                                            new MySqlParameter("@IncrementAmount",BasicSalary),
                                           new MySqlParameter("@Current_Flag",CurrentFlag),
                                           new MySqlParameter("@AmtCash","0"),
                                         // new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text)?DBNull.Value:(object)txtComments.Text.Trim()),
                                           
                                            new MySqlParameter("@UpdatedBy",StateHelper.userid),
                                            new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                                int noOfRowsUpdated = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

                                if (!string.IsNullOrEmpty(EmpNO.Text) && !string.IsNullOrEmpty(incStatus.SelectedValue))
                                {
                                    query += string.Format("Update hr_increment Set IncStatusId = {0} , Amount={1}, Updated_Date=now() where ID = '{3}' and IncStatusId = 1 and code='{4}';", incStatus.SelectedValue.ToString(), decrementAmount, DateTime.Now, EmpNO.Text, btn.Text);
                                }
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(EmpNO.Text) && !string.IsNullOrEmpty(incStatus.SelectedValue))
                                {
                                    query += string.Format("Update hr_increment Set IncStatusId = {0} , Updated_Date=now()  where ID = {1} and IncStatusId = 1 and code='{2}';", incStatus.SelectedValue.ToString(), EmpNO.Text, btn.Text);
                                }
                            }


                        }

                        else if (incStatus.SelectedValue == "3")
                        {
                            if (!string.IsNullOrEmpty(EmpNO.Text) && !string.IsNullOrEmpty(incStatus.SelectedValue))
                            {
                                query += string.Format("Update hr_increment Set IncStatusId = {0} , Updated_Date=now()  where ID = {1} and IncStatusId = 1 and code='{2}';", incStatus.SelectedValue.ToString(), EmpNO.Text, btn.Text);
                            }
                        }
                    }

                    else
                    {
                        query += string.Format("Update hr_increment Set IncStatusId = {0} , Updated_Date=now()  where ID = {1} and IncStatusId = 1 and code='{2}';", incStatus.SelectedValue.ToString(), EmpNO.Text, btn.Text);
                    }

                    noOfRowsAffected += DAL.ExecuteNonQuery(con, CommandType.Text, query);
                }


                if (noOfRowsAffected == -1)
                {
                    throw new ArgumentException("Error while inserting data in the database.");
                }
                _transaction.Commit();
                btnSearch_Click(null, null);

                message(noOfRowsAffected + " Record Update Successfully", false);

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

    protected void btnreset_Click(object sender, EventArgs e)
    {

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


    public class EmpAllowncesDetail
    {
        public int ID { get; set; }
        public string Code { get; set; }
        public int Fix_Amount { get; set; }



    }


    protected void StatusDD_SelectedIndexChanged(object sender, EventArgs e)
    {

        foreach (GridViewRow row in dg1.Rows)
        {

            DropDownList incStatus = (DropDownList)row.FindControl("ddlIncrementStatus");
            if (StatusDD.SelectedValue == "1")
            {
                incStatus.SelectedIndex = 0;
            }
            else if (StatusDD.SelectedValue == "2")
            {
                incStatus.SelectedIndex = 1;
            }
            else if (StatusDD.SelectedValue == "3")
            {
                incStatus.SelectedIndex = 2;
            }

        }
    }
}