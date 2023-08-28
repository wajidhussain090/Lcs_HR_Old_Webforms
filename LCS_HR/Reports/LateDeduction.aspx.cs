using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.Services;
using AjaxControlToolkit;


public partial class LateDeduction : Page
{

    int Year;
    int Month;


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Late Deduction Detail";
        DataRow dr = LCS.checkrights("004", "002", "008"); page_id = "004002008";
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
        BindCityCombo();
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {

            string criteria = "''";

            var resultSet = getlatededuction();

            if (ddlExport.SelectedValue != "1")
            {
                ReportsClass rptClass = new ReportsClass(
                resultSet,
                @"Rpts\LateDeductionRpt.rpt",
                "Late Deduction Detail of " + ddlMonth.SelectedItem.Text + ", " + ddlYear.SelectedValue,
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
                LCS.ExportToExcel(resultSet, Response, "Late Deduction Detail", Context, "", "");
            }




        }
        catch (ArgumentException ex)
        {
            ErrorLogger.LogError(ex);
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
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city where Code in ({0})", StateHelper.usercities));
            while (reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _cities.ToArray();

    }
    protected DataTable getlatededuction()
    {
        DataSet resultSet = new DataSet();
        Year = int.Parse(ddlYear.SelectedValue);
        Month = int.Parse(ddlMonth.SelectedValue);
        int citycode = int.Parse(ddlCity.SelectedValue);

        string sqlQuery = "";

         sqlQuery = @"SELECT emp.NAME, j.FullName AS Desg, d.FullName AS dept, xgb.* FROM ( SELECT emp_no, P_CITY_CODE, SUM(ONTIMEIN) AS 'ONTIMEIN',  SUM(LATE)+SUM(TooLate) AS 'LATE',  SUM(NotIn) AS 'NotIn',  SUM(ONTIMEOUT) AS 'ONTIMEOUT' , SUM(EARLY)+SUM(`Too Early`) AS 'EARLY', SUM(`NO OUT`) AS'NO OUT', SUM(Absent) AS'Absent', IFNULL(SUM(avghour/60)/SUM(avgday),0) AS avg_hours FROM (
 SELECT * , CASE WHEN InTime > Begin_IN AND InTime < Grace_Time_IN THEN 1 ELSE 0 END AS 'ONTIMEIN',
 CASE WHEN InTime >= Grace_Time_IN AND InTime < End_IN THEN 1 ELSE 0 END AS 'LATE',
 CASE WHEN InTime >= End_IN THEN 1 ELSE 0 END AS 'TooLate',
 CASE WHEN (InTime IS NULL OR InTime = TIMESTAMP('1900-01-01')) AND (OutTime IS NOT NULL OR OutTime <> TIMESTAMP('1900-01-01')) THEN 1 ELSE 0 END AS 'NotIn',
 CASE WHEN OutTime < End_IN AND OutTime > Grace_Time_OUT THEN 1 ELSE 0 END AS 'ONTIMEOUT' ,
 CASE WHEN OutTime < Grace_Time_IN AND OutTime > Begin_OUT THEN 1 ELSE 0 END AS 'EARLY',
 CASE WHEN OutTime <= Begin_OUT THEN 1 ELSE 0 END AS 'Too Early',
 CASE WHEN (InTime IS NOT NULL OR InTime <> TIMESTAMP('1900-01-01')) AND (OutTime IS NULL OR OutTime = TIMESTAMP('1900-01-01')) THEN 1 ELSE 0 END AS 'NO OUT',
 CASE WHEN (InTime IS NULL OR InTime = TIMESTAMP('1900-01-01')) AND (OutTime IS NULL OR OutTime = TIMESTAMP('1900-01-01')) AND daycount = 1 THEN 1 ELSE 0 END AS 'Absent',
 CASE WHEN (InTime IS NOT NULL AND InTime <> TIMESTAMP('1900-01-01')) AND (OutTime IS NOT NULL AND OutTime <> TIMESTAMP('1900-01-01')) THEN 1 ELSE 0 END AS 'avgday',
 CASE WHEN (InTime IS NOT NULL AND InTime <> TIMESTAMP('1900-01-01')) AND (OutTime IS NOT NULL AND OutTime <> TIMESTAMP('1900-01-01')) THEN TIMESTAMPDIFF(MINUTE,InTime, OutTime) ELSE 0 END AS 'avghour'
 FROM (
 SELECT abb.dt, abb.emp_no, abb.p_city_code, TIMESTAMP(CONCAT(abb.dt, ' ' ,s.Begin_IN)) AS Begin_IN, TIMESTAMP(CONCAT(abb.dt, ' ' ,s.Start_Time)) AS Start_Time,
 ADDTIME(TIMESTAMP(CONCAT(abb.dt, ' ' ,s.Start_Time)), s.Grace_Time_IN) AS Grace_Time_IN
 ,TIMESTAMP(CONCAT(abb.dt, ' ' ,s.End_IN)) AS End_IN,
 TIMESTAMP(CONCAT(abb.dt, ' ' ,s.Begin_OUT)) AS Begin_OUT, TIMESTAMP(CONCAT(abb.dt, ' ' ,s.End_Time)) AS End_Time,
 ADDTIME(TIMESTAMP(CONCAT(abb.dt, ' ' ,s.End_Time)), s.Grace_Time_OUT) AS Grace_Time_OUT, TIMESTAMP(CONCAT(abb.dt, ' ' ,s.End_OUT)) AS End_OUT
 , TIMESTAMP(xxb.InTime) AS InTime, TIMESTAMP(xxb.OutTime) AS OutTime,
 CASE WHEN WEEKDAY(abb.dt) = 6 THEN 0 WHEN abb.dt = dbb.hdt THEN 0 ELSE 1 END AS daycount, 
 CASE WHEN WEEKDAY(abb.dt) = 6 THEN 'Sunday' WHEN abb.dt = dbb.hdt THEN 'Holiday' END AS Remarks
 FROM (
 SELECT * FROM (SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-01')) AS dt UNION
 SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-02')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-03')) UNION
 SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-04')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-05')) UNION
 SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-06')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-07')) UNION
 SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-08')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-09')) UNION
 SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-10')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-11')) UNION
 SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-12')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-13')) UNION
 SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-14')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-15')) UNION
 SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-16')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-17')) UNION
 SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-18')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-19')) UNION
 SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-20')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-21')) UNION
 SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-22')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-23')) UNION
 SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-24')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-25')) UNION
 SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-26')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-27')) UNION
 SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-28')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-29')) UNION
 SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-30')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-31'))) AS ab
 INNER JOIN (SELECT 1 AS b, emp_no, P_CITY_CODE FROM hr_employeepersonaldetail WHERE EMP_STATUS = 'A') AS cb
 ON ab.a = cb.b
 WHERE dt IS NOT NULL
 ) AS abb
 LEFT JOIN
 (SELECT dt AS Hdt FROM (SELECT dt, CASE WHEN dt BETWEEN FromDate AND ToDate THEN 'H' END AS stat FROM (SELECT 1 AS a, FromDate, ToDate FROM hr_gazetted_holidays WHERE YEAR = @year AND MONTH = @month) AS db INNER JOIN ( SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-01')) AS dt UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-02')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-03')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-04')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-05')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-06')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-07')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-08')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-09')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-10')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-11')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-12')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-13')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-14')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-15')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-16')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-17')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-18')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-19')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-20')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-21')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-22')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-23')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-24')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-25')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-26')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-27')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-28')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-29')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-30')) UNION SELECT 1 AS a, DATE(CONCAT(@year, '-', @month, '-31'))) eb ON eb.a = db.a) fb WHERE fb.stat IS NOT NULL) AS dbb ON abb.dt = dbb.Hdt
 INNER JOIN hr_employeeshifttimings es ON es.Emp_No = abb.emp_no
 INNER JOIN hr_shiftdetails s ON s.Code = es.ShiftCode AND es.ToDate IS NULL
  LEFT JOIN (SELECT emp_no, YEAR, MONTH, DAY, DATE(CONCAT(YEAR, '-', MONTH , '-', DAY)) AS dt, city, MAX(InTime) AS InTime, MAX(OutTime) AS OutTime FROM (
 SELECT emp_no, YEAR, MONTH, DAY, city,
 CASE WHEN CHECKTYPE = 'I' THEN  CHECKTIME ELSE TIMESTAMP('1900-01-01') END AS InTime,
 CASE WHEN CHECKTYPE = 'O' THEN CHECKTIME ELSE TIMESTAMP('1900-01-01') END AS OutTime
 FROM hr_employeeattendance WHERE YEAR = @year AND MONTH = @month) AS xb GROUP BY emp_no, YEAR, MONTH, DAY, city) AS xxb ON xxb.dt = abb.dt AND abb.emp_no = xxb.emp_no) AS xbd
  ) AS xxbb GROUP BY emp_no, P_CITY_CODE) AS xgb
 INNER JOIN hr_employeepersonaldetail emp          ON emp.emp_no = xgb.emp_no
 INNER JOIN hr_employeedepartmentdetails ed      ON ed.emp_no = emp.emp_no AND ed.ToDate IS NULL
 INNER JOIN hr_employeejobdetails ej ON ej.emp_no = emp.emp_no AND ej.EffectiveTo IS NULL
 INNER JOIN hr_subdepartment d ON d.sdid = ed.DeptCode
 INNER JOIN hr_jobs j  ON j.code = ej.JobCode
 -- inner join hr_city c c.Code = emp.P_CITY_CODE
 WHERE xgb.P_CITY_CODE = @city";
 
       /* sqlQuery = @"SELECT p.`EMP_NO`
,p.`NAME`
,d.`FullName` AS Dept
,j.`FullName` AS Desg
,c.`FullName` AS City
,ap.`Leaves`
,ap.`Absents`
,ap.`Late` 
,ap.`adjustmentAbsent`
,ap.`adjustmentLate`
,ap.AvgHrs
FROM `hr_employeeattendanceprocess` ap
LEFT JOIN `hr_employeepersonaldetail` p ON  p.`EMP_NO` = ap.`emp_no` 
INNER JOIN `hr_employeedepartmentdetails` dp ON dp.`Emp_No` = ap.`emp_no` AND dp.`ToDate` IS NULL
INNER JOIN `hr_department` d ON d.`Code` = dp.`DeptCode`
INNER JOIN `hr_employeejobdetails` jd ON jd.`Emp_No` = ap.`emp_no` AND jd.`EffectiveTo` IS NULL
INNER JOIN `hr_jobs` j ON j.`Code` = jd.`JobCode`
INNER JOIN `hr_city` c ON c.`Code` = ap.`city`
WHERE  ap.YEAR =@year AND ap.MONTH = @month AND p.`P_CITY_CODE` = @city ORDER BY ap.`emp_no`;";*/

        List<MySqlParameter> _params = new List<MySqlParameter>();
        using (var con = DAL.GetConnection())
        {
            _params.Add(new MySqlParameter("@year", Year));
            _params.Add(new MySqlParameter("@month", Month));
            _params.Add(new MySqlParameter("@city", ddlCity.SelectedValue.Trim()));

            resultSet = DAL.ExecuteDataset(con, CommandType.Text, sqlQuery, _params.ToArray());

            if (resultSet != null)
            {
                if (resultSet.Tables[0].Rows.Count == 0)
                {
                    throw new ArgumentException("No records found");
                }
                else
                {
                    resultSet.Tables[0].TableName = "DtLateDeduction";
                    return resultSet.Tables[0];
                }
            }
            else
            {
                throw new ArgumentException("No records found");
            }

        }
        return resultSet.Tables[0];
    }


    private void BindCityCombo()
    {

        using (var _connection = DAL.GetConnection())
        {
            var cities = LCS.GetCities(_connection, "001", StateHelper.userid, true);
            if (cities != null)
            {
                ddlCity.DataTextField = "FullName";
                ddlCity.DataValueField = "Code";
                ddlCity.DataSource = cities;
                ddlCity.DataBind();
            }
        }
    }

}