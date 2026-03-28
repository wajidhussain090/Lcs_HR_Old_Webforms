using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;
using OfficeOpenXml;

public partial class EmployeeLeaveRequest : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Leave  Request";
        DataRow dr = LCS.checkrights("003", "005", "001"); page_id = "003005001";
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
    public void SetColumns()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("text", typeof(string));
        dt.Columns.Add("value", typeof(string));

        int coulm = dg1.Columns.Count;
        for (int i = 0; i < coulm; i++)
        {
            if (dg1.Columns[i].HeaderText != "")
            {
                DataRow dr = dt.NewRow();
                dr[0] = dg1.Columns[i].HeaderText;
                dr[1] = dg1.Columns[i].SortExpression;
                dt.Rows.Add(dr);
            }
        }
        ddlsearch.DataSource = dt;
        ddlsearch.DataTextField = "text";
        ddlsearch.DataValueField = "value";
        ddlsearch.DataBind();

    }
    protected void btnSearch_click(object sender, ImageClickEventArgs e)
    {
        try
        {
            DataTable dt = (DataTable)Session[page_id];
            DataView dv = new DataView(dt);
            StringBuilder sb = new StringBuilder();
            if (ddlsearch.SelectedItem.Text != "All")
            {

                if (dv.Table.Columns[ddlsearch.SelectedValue].DataType != typeof(String))
                {
                    sb.Append(string.Concat("CONVERT(", dv.Table.Columns[ddlsearch.SelectedValue], ", System.String)"));
                    sb.Append(string.Concat(" LIKE '%", txtsearch.Text.Trim(), "%'"));
                    dv.RowFilter = sb.ToString();
                }
                else
                {
                    dv.RowFilter = ddlsearch.SelectedValue + "  like '%" + txtsearch.Text.Trim() + "%'";
                }
            }
            if (dv.Count == 0)
            {
                dv = dt.DefaultView;
                message("Record not found.", true);
            }
            dg1.DataSource = dv;
            dg1.DataBind();
            //Session[page_id] = dv.ToTable();
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.", true);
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
    protected void buttonscheck()
    {
        btnsave.Enabled = false;
        btnupdate.Enabled = false;
        btndelete.Enabled = false;
        if (Editmode.Value == "0")
        {
            if (StateHelper.Insert == "1")
            {
                btnsave.Enabled = true;
            }
        }
        else
        {
            if (StateHelper.Update == "1")
            {
                btnupdate.Enabled = true;
            }
            if (StateHelper.Delete == "1")
            {
                btndelete.Enabled = true;
            }
        }
    }

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {
                    if (Session["UploadSuccessMessage"] != null)
                    {
                        lblMessage.Text = Session["UploadSuccessMessage"].ToString();
                        lblMessage.Visible = true;

                        Session.Remove("UploadSuccessMessage");
                    }
                    Session[page_id] = null;
                    getdata();
                    SetColumns();
                    buttonscheck();

                }
                else
                {

                    if (txtRequestDate.Enabled)
                        if (Request[txtRequestDate.UniqueID].Length > 0)
                        {
                            txtRequestDate.Text = Request[txtRequestDate.UniqueID];
                            _requestDate.SelectedDate = DateTime.Parse(Request[txtRequestDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
                        }
                    if (txtFromDate.Enabled)
                        if (Request[txtFromDate.UniqueID].Length > 0)
                        {
                            txtFromDate.Text = Request[txtFromDate.UniqueID];
                            _FromDate.SelectedDate = DateTime.Parse(Request[txtFromDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
                        }

                    if (txtToDate.Enabled)
                        if (Request[txtToDate.UniqueID].Length > 0)
                        {
                            txtToDate.Text = Request[txtToDate.UniqueID];
                            _ToDate.SelectedDate = DateTime.Parse(Request[txtToDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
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
    protected void getdata()
    {
        try
        {
            Editmode.Value = "0";
            txtCode.Text = "Auto Generated";
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Text = "";
            txtReason.Text = "";
            txtAuthoriazor.Text = "";
            txtLeaveCode.Text = "";
            txtLeaveCodeDescription.Text = "";


            _requestDate.SelectedDate = StateHelper.workingdate;
            _ToDate.SelectedDate = StateHelper.workingdate;
            _FromDate.SelectedDate = StateHelper.workingdate;


            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT 
  elr.ELReq_No,
  epd.NAME,
  epd.`EMP_NO`,
  elr.RequestDate,
  elr.Reason,
  elr.AppAuth_PersonName,
  (CASE
    elr.Status 
    WHEN 'UP' 
    THEN 'Under Process' 
    WHEN 'A' 
    THEN 'Approved' 
    ELSE 'Rejected' 
  END )AS STATUS
FROM
  hr_employeeleaverequest elr 
  INNER JOIN hr_employeepersonaldetail epd 
    ON elr.emp_NO = epd.EMP_NO
INNER JOIN lcs_user_location lul ON lul.city_code= epd.P_CITY_CODE
  WHERE lul.userid='" + StateHelper.userid + "' ORDER BY elr.ELReq_No DESC ");
                if (dt != null)
                {
                    if (dt.Rows.Count == 0)
                    {
                        dt.Rows.Add(dt.NewRow());
                    }
                    dg1.DataSource = dt;
                    dg1.DataBind();
                    if (dt.Rows[0][0].ToString() == "")
                    {
                        dg1.Rows[0].Visible = false;
                    }
                }
                Session[page_id] = dt;

            }
        }
        catch
        {
            throw new ArgumentException("Error while fetching data.");
        }

    }
    protected void bid_Click(object sender, EventArgs e)
    {
        try
        {
            Editmode.Value = "1";
            LinkButton _leaveRequestCode = sender as LinkButton;

            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"
SELECT 
  elr.ELReq_No,
  epd.`EMP_NO`,  
  elr.LeaveCode,
 elr.RuleCode,
  lvS.fullName,
 atr.LeaveName,
  epd.NAME,
  elr.RequestDate,
  elr.LeaveFromDate,
  elr.LeaveToDate,
  elr.Reason,
  elr.AppAuth_PersonName,  
  elr.Status   
  
FROM
  hr_employeeleaverequest elr 
  INNER JOIN hr_employeepersonaldetail epd 
    ON elr.emp_NO = epd.EMP_NO 
    inner join hr_leavestructure lvS on elr.LeaveCode=lvS.Code
 left join hr_attendancerules atr on elr.RuleCode=atr.RuleCode
where elr.ELReq_No=@ELReq_No
", new MySqlParameter("@ELReq_No", _leaveRequestCode.Text.Trim()));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtCode.Text = _leaveRequestCode.Text.Trim();
                        txtEmployeeDescription.Text = dt.Rows[0]["NAME"].ToString();
                        txtEmployeeCode.Text = dt.Rows[0]["Emp_No"].ToString();
                        txtLeaveCode.Text = dt.Rows[0]["LeaveCode"].ToString();
                        txtLeaveCodeDescription.Text = dt.Rows[0]["fullName"].ToString();
                        txtAttandanceRuleCode.Text = dt.Rows[0]["RuleCode"].ToString();
                        txtAttandanceRuleDescription.Text = dt.Rows[0]["LeaveName"].ToString();
                        _requestDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["RequestDate"]);
                        _FromDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["LeaveFromDate"]);
                        _ToDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["LeaveToDate"]);
                        txtReason.Text = dt.Rows[0]["Reason"].ToString();
                        txtAuthoriazor.Text = dt.Rows[0]["AppAuth_PersonName"].ToString();
                        ddlStatus.SelectedValue = dt.Rows[0]["Status"].ToString();
                    }

                }
            }
            buttonscheck();

        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred", true);
        }
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    private void ValidateInuptsForInsertion(MySqlConnection con, bool IsUpdate)
    {

        var employeeGenderAndMartial_Status = DAL.ExecuteDataTable(con, CommandType.Text, $@"SELECT p.`EMP_NO`,p.`MARITAL_STATUS`,p.`GENDER` FROM `hr_employeepersonaldetail` p WHERE p.`EMP_NO`='{txtEmployeeCode.Text.Trim()}';");
        if (employeeGenderAndMartial_Status.Rows.Count > 0)
        {
            if (employeeGenderAndMartial_Status.Rows[0][1].ToString() == "M")
            {
                if (txtLeaveCode.Text.Trim() == "004" || txtLeaveCode.Text.Trim() == "009")
                {
                    throw new ArgumentException("Employee does not eligible for this category.");
                }
                else if (txtLeaveCode.Text.Trim() == "003")
                {
                    if (employeeGenderAndMartial_Status.Rows[0][2].ToString() == "S")
                    { throw new ArgumentException("Employee Martial Status is singal."); }
                }
            }
            else if (employeeGenderAndMartial_Status.Rows[0][1].ToString() == "F")
            {
                if (txtLeaveCode.Text.Trim() == "003")
                {
                    throw new ArgumentException("Employee does not eligible for this category.");
                }
                else if (txtLeaveCode.Text.Trim() == "004" || txtLeaveCode.Text.Trim() == "009")
                {
                    if (employeeGenderAndMartial_Status.Rows[0][2].ToString() == "S")
                    { throw new ArgumentException("Employee Martial Status is singal."); }
                }
            }
        }




        /* Checking Whether employee exists or not */
        var employeeExistence = LCS.Exists(
                                               new List<Tuple<string, string>>() {
                                                   Tuple.Create<string, string>("hr_employeepersonaldetail", "EMP_NO=@EMP_NO and NAME=@NAME and EMP_STATUS <> 'I'"),
                                                       Tuple.Create<string, string>("hr_leavestructure", "Code=@Code and FullName=@FullName")

                                               }, con, new MySqlParameter[] {
                                                   new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()),
                                                   new MySqlParameter("@NAME", txtEmployeeDescription.Text.Trim()),
                                                   new MySqlParameter("@Code", txtLeaveCode.Text.Trim()),
                                                   new MySqlParameter("@FullName", txtLeaveCodeDescription.Text.Trim())
                                               }
                                               );

        if (employeeExistence.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.InvariantCultureIgnoreCase))
        {
            throw new ArgumentException("Employee does not exists.");
        }
        //if (employeeExistence.Tables[1].Rows[0][0].ToString().Equals("0", StringComparison.InvariantCultureIgnoreCase))
        //{
        //    throw new ArgumentException(" description does not exists.");
        //}
        /* From Date Validation */
        //if (_FromDate.SelectedDate < _requestDate.SelectedDate)
        //{
        //    throw new ArgumentException("From Date cannot be smaller than Request Date.");

        //}
        /* From Date and To Date Validation */
        if (_FromDate.SelectedDate > _ToDate.SelectedDate)
        {
            throw new ArgumentException("From Date cannot be greater than To Date.");

        }
        if (!IsUpdate)
        {


            // Cheeck Emp Leave Already Exist
            DataTable LeaveFromDate = DAL.ExecuteDataTable(con,
                CommandType.Text, @"SELECT * FROM (
SELECT * FROM 
(SELECT ADDDATE('2008-01-01',t4.i*10000 + t3.i*1000 + t2.i*100 + t1.i*10 + t0.i) selected_date FROM
 (SELECT 0 i UNION SELECT 1 UNION SELECT 2 UNION SELECT 3 UNION SELECT 4 UNION SELECT 5 UNION SELECT 6 UNION SELECT 7 UNION SELECT 8 UNION SELECT 9) t0,
 (SELECT 0 i UNION SELECT 1 UNION SELECT 2 UNION SELECT 3 UNION SELECT 4 UNION SELECT 5 UNION SELECT 6 UNION SELECT 7 UNION SELECT 8 UNION SELECT 9) t1,
 (SELECT 0 i UNION SELECT 1 UNION SELECT 2 UNION SELECT 3 UNION SELECT 4 UNION SELECT 5 UNION SELECT 6 UNION SELECT 7 UNION SELECT 8 UNION SELECT 9) t2,
 (SELECT 0 i UNION SELECT 1 UNION SELECT 2 UNION SELECT 3 UNION SELECT 4 UNION SELECT 5 UNION SELECT 6 UNION SELECT 7 UNION SELECT 8 UNION SELECT 9) t3,
 (SELECT 0 i UNION SELECT 1 UNION SELECT 2 UNION SELECT 3 UNION SELECT 4 UNION SELECT 5 UNION SELECT 6 UNION SELECT 7 UNION SELECT 8 UNION SELECT 9) t4) v
WHERE selected_date BETWEEN  @fromDate AND @toDate) AS t
INNER JOIN 
(
SELECT DATE(`LeaveFromDate`) AS LeaveFromDate FROM `hr_employeeleaverequest`  WHERE Emp_no = @EMPNO
) AS t2 ON t.selected_date = t2.LeaveFromDate", new MySqlParameter("@EMPNO", txtEmployeeCode.Text.Trim()), new MySqlParameter("@fromDate", Convert.ToDateTime(_FromDate.SelectedDate).ToString("yyyy-MM-dd")), new MySqlParameter("@toDate", Convert.ToDateTime(_ToDate.SelectedDate).ToString("yyyy-MM-dd")));
            if (LeaveFromDate.Rows.Count > 0)
            {
                throw new ArgumentException("From  Date Already Exist!");
            }

            DataTable LeaveToDate = DAL.ExecuteDataTable(con,
               CommandType.Text, @"SELECT * FROM (
SELECT * FROM 
(SELECT ADDDATE('2008-01-01',t4.i*10000 + t3.i*1000 + t2.i*100 + t1.i*10 + t0.i) selected_date FROM
 (SELECT 0 i UNION SELECT 1 UNION SELECT 2 UNION SELECT 3 UNION SELECT 4 UNION SELECT 5 UNION SELECT 6 UNION SELECT 7 UNION SELECT 8 UNION SELECT 9) t0,
 (SELECT 0 i UNION SELECT 1 UNION SELECT 2 UNION SELECT 3 UNION SELECT 4 UNION SELECT 5 UNION SELECT 6 UNION SELECT 7 UNION SELECT 8 UNION SELECT 9) t1,
 (SELECT 0 i UNION SELECT 1 UNION SELECT 2 UNION SELECT 3 UNION SELECT 4 UNION SELECT 5 UNION SELECT 6 UNION SELECT 7 UNION SELECT 8 UNION SELECT 9) t2,
 (SELECT 0 i UNION SELECT 1 UNION SELECT 2 UNION SELECT 3 UNION SELECT 4 UNION SELECT 5 UNION SELECT 6 UNION SELECT 7 UNION SELECT 8 UNION SELECT 9) t3,
 (SELECT 0 i UNION SELECT 1 UNION SELECT 2 UNION SELECT 3 UNION SELECT 4 UNION SELECT 5 UNION SELECT 6 UNION SELECT 7 UNION SELECT 8 UNION SELECT 9) t4) v
WHERE selected_date BETWEEN @fromDate AND @toDate) AS t
INNER JOIN 
(
SELECT DATE(`LeaveToDate`) AS LeaveToDate FROM `hr_employeeleaverequest` WHERE Emp_no  = @EMPNO
) AS t4 ON t.selected_date = t4.LeaveToDate", new MySqlParameter("@EMPNO", txtEmployeeCode.Text.Trim()), new MySqlParameter("@fromDate", Convert.ToDateTime(_FromDate.SelectedDate).ToString("yyyy-MM-dd")), new MySqlParameter("@toDate", Convert.ToDateTime(_ToDate.SelectedDate).ToString("yyyy-MM-dd")));
            if (LeaveToDate.Rows.Count > 0)
            {
                throw new ArgumentException("To Date Already Exist!");
            }

        }

        DataTable emp0no = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT elr.`Emp_No`,elr.`NIC_No`   FROM `hr_employeepersonaldetail` elr WHERE  elr.`Emp_No`= @EMPNO ", new MySqlParameter("@EMPNO", txtEmployeeCode.Text.Trim()));
        if (emp0no.Rows.Count == 0)
        {
            throw new ArgumentException("Employee does not exists.");
        }

        DataTable edit = new DataTable();
        if (!string.IsNullOrEmpty(txtCode.Text))
        {
            edit = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT *  FROM `hr_employeeleaverequest` elr WHERE  elr.`ELReq_NO`= @EMPNO ", new MySqlParameter("@EMPNO", txtCode.Text.Trim()));
        }

        StringBuilder sb = new StringBuilder();
        if (!string.IsNullOrEmpty(txtCode.Text.Trim()) && !(txtCode.Text.Contains("Auto Generated")))
        {
            sb.Append("AND elr.ELReq_No <> " + txtCode.Text.Trim());
        }
        DataTable chkemply = DAL.ExecuteDataTable(con, CommandType.Text, string.Format(@"SELECT DISTINCT epd.EMP_NO,TRIM(epd.`NIC_NO`) NIC_NO,epd.`NAME`, epd.`APPOINT_DATE`
,IF(DATE(epd.`APPOINT_DATE`) >  DATE(STR_TO_DATE(CONCAT(MONTH(epd.`APPOINT_DATE`),'/15/',YEAR(epd.`APPOINT_DATE`)), '%m/%d/%Y')),DATE_ADD(epd.`APPOINT_DATE`,INTERVAL 1 MONTH),  epd.`APPOINT_DATE`)  AS NEWAPDATE 
,IF(epd.LEFT_DATE IS NOT NULL OR epd.EMP_STATUS = 'I','Left','Working') OnJobStatus
,epd.LEFT_DATE,epd.EMP_STATUS,epd.Isconfirmed
,TIMESTAMPDIFF(MONTH,  IF(DATE(epd.`APPOINT_DATE`) >  DATE(CONCAT(YEAR(epd.`APPOINT_DATE`),'-',MONTH(epd.`APPOINT_DATE`),'-15')),DATE_ADD(epd.`APPOINT_DATE`,INTERVAL 1 MONTH),  epd.`APPOINT_DATE`), CURDATE()) APP_MON_DIFF
,(SELECT `GetCurrentSalary`(epd.EMP_NO,NOW())) AS currSalary
,Annualqouta.AnnualQoutaMonth
,Annualqouta.AnnualQoutaRemaining 
,Casualqouta.CasualQoutaMonth
,Casualqouta.CasualQoutaRemaining
-- ,CASE WHEN (SELECT COUNT(*) FROM  hr_employeepersonaldetail dualjob WHERE dualjob.`NIC_NO`= epd.NIC_NO AND dualjob.LEFT_DATE IS NOT NULL AND dualjob.EMP_STATUS <> 'I' GROUP BY dualjob.`NIC_NO`  ) > 1 THEN 'YES' ELSE 'NO'  END IsDualJob
,CASE 
WHEN Annualqouta.EMP_NO IS NOT NULL OR Casualqouta.EMP_NO IS NOT NULL
THEN 'Y'
ELSE 'N'
END  IsSelectJobLeaveSetting  


FROM 
 
 hr_employeepersonaldetail epd
/*LEFT JOIN (

SELECT he.emp_no,(( CASE WHEN DATE('2017-09-16')<=he.EffectiveFrom  THEN he.SalaryAmount  WHEN DATE('2017-09-16')>he.EffectiveFrom 
    THEN he.IncrementAmount ELSE NULL END ) + (SELECT IFNULL(SUM(amount),0) FROM ( SELECT inc.ID AS emp_no, 
    CASE WHEN inc.Type = 'D' THEN SUM(IFNULL( inc.Amount,0)) * (-1) ELSE CASE WHEN inc.Type = 'I' THEN SUM(IFNULL( inc.Amount,0))
     END END AS amount FROM lcs_hr.hr_increment inc WHERE inc.fromDate >=DATE('2017-09-16') GROUP BY inc.type, inc.ID ) I WHERE emp_no = he.emp_no )) 
     AS currSalary,  he.AmtCash AS basic, CASE WHEN he.Current_Flag = 'Q' THEN 'Cheque' ELSE CASE WHEN he.Current_Flag = 'B' 
     THEN 'Bank' ELSE 'Cash' END END AS paymode  FROM lcs_hr.hr_employeesalarydetails he



) AS empsalary ON empsalary.emp_no=epd.emp_no*/
 
 
 LEFT JOIN  
 (


SELECT emply.EMP_NO
 ,emply.NEWAPDATE
 ,TIMESTAMPDIFF(MONTH, emply.NEWAPDATE, CURDATE()) MONTHDIFF
,IF(emply.`IsConfirmed`=1   ,ls.Total_Leaves,(ls.Total_Leaves/12) *
 TIMESTAMPDIFF(MONTH, emply.NEWAPDATE, CURDATE()) ) AnnualQoutaMonth
,IF(emply.`IsConfirmed`=1 ,(ls.Total_Leaves - 
IFNULL(SUM(DATEDIFF(DATE(elr.LeaveToDate),DATE(elr.LeaveFromDate)) + 1),0)),((ls.Total_Leaves/12) * 
TIMESTAMPDIFF(MONTH, emply.NEWAPDATE, CURDATE())) - IFNULL(SUM(IF(DATE(elr.LeaveToDate) = 
DATE(elr.LeaveFromDate),1,DATEDIFF(DATE(elr.LeaveToDate),DATE(elr.LeaveFromDate)))),0)) AnnualQoutaRemaining
FROM `hr_employeeleaverequest` elr
INNER JOIN hr_leavestructure ls ON elr.LeaveCode=ls.Code
INNER JOIN (

SELECT e.`EMP_NO`,e.`APPOINT_DATE`,e.`IsConfirmed` 
,IF(DATE(e.`APPOINT_DATE`) >  DATE(CONCAT(YEAR(e.`APPOINT_DATE`),'-',MONTH(e.`APPOINT_DATE`),'-15'))
,DATE_ADD(e.`APPOINT_DATE`,INTERVAL 1 MONTH), e.`APPOINT_DATE`)  AS NEWAPDATE

FROM hr_employeepersonaldetail e WHERE EMP_NO = @pEMP_NO

) emply ON emply.EMP_NO=elr.EMP_NO
WHERE elr.LeaveCode = '001'  -- annual leave
{0}
AND ((emply.`IsConfirmed`=1 ) OR (TIMESTAMPDIFF(MONTH, emply.NEWAPDATE, CURDATE()) > 3 ))

AND  CASE WHEN MONTH(NOW()) >= 7  THEN LeaveFromDate BETWEEN  DATE(CONCAT(YEAR(NOW()),'-07','-01')) AND DATE(CONCAT((YEAR(NOW()) + 1),'-06','-30')) ELSE LeaveFromDate BETWEEN DATE(CONCAT((YEAR(NOW())- 1),'-07','-01')) AND DATE(CONCAT(YEAR(NOW()),'-06','-30')) END
AND  CASE WHEN MONTH(NOW()) >= 7  THEN LeaveToDate   BETWEEN  DATE(CONCAT(YEAR(NOW()),'-07','-01')) AND DATE(CONCAT((YEAR(NOW()) + 1),'-06','-30')) ELSE LeaveToDate   BETWEEN DATE(CONCAT((YEAR(NOW())- 1),'-07','-01')) AND DATE(CONCAT(YEAR(NOW()),'-06','-30')) END




) AS Annualqouta ON Annualqouta.EMP_NO=epd.EMP_NO



 LEFT JOIN  
 (
 
 SELECT emply.EMP_NO,emply.NEWAPDATE,TIMESTAMPDIFF(MONTH, emply.NEWAPDATE, CURDATE()) MONTHDIFF
,ls.Total_Leaves CasualQoutaMonth
,(ls.Total_Leaves - IFNULL(SUM(DATEDIFF(DATE(elr.LeaveToDate),DATE(elr.LeaveFromDate)) + 1),0)) CasualQoutaRemaining

FROM `hr_employeeleaverequest` elr
INNER JOIN hr_leavestructure ls ON elr.LeaveCode=ls.Code
INNER JOIN (

SELECT e.`EMP_NO`,e.`APPOINT_DATE`,e.`IsConfirmed` 
,IF(DATE(e.`APPOINT_DATE`) >  DATE(STR_TO_DATE(CONCAT(MONTH(e.`APPOINT_DATE`),'/15/',YEAR(e.`APPOINT_DATE`)), '%m/%d/%Y'))
,DATE_ADD(e.`APPOINT_DATE`,INTERVAL 1 MONTH),  e.`APPOINT_DATE`)  AS NEWAPDATE

FROM hr_employeepersonaldetail e WHERE EMP_NO = @pEMP_NO

) emply ON emply.EMP_NO=elr.EMP_NO

WHERE elr.LeaveCode = '002' -- casual leave
{0}
AND ((emply.`IsConfirmed`=1) OR (TIMESTAMPDIFF(MONTH, emply.NEWAPDATE, CURDATE()) > 3 ))
AND  CASE WHEN MONTH(NOW()) >= 7  THEN LeaveFromDate BETWEEN  DATE(CONCAT(YEAR(NOW()),'-07','-01')) AND DATE(CONCAT((YEAR(NOW()) + 1),'-06','-30')) ELSE LeaveFromDate BETWEEN DATE(CONCAT((YEAR(NOW())- 1),'-07','-01')) AND DATE(CONCAT(YEAR(NOW()),'-06','-30')) END
AND  CASE WHEN MONTH(NOW()) >= 7  THEN LeaveToDate   BETWEEN  DATE(CONCAT(YEAR(NOW()),'-07','-01')) AND DATE(CONCAT((YEAR(NOW()) + 1),'-06','-30')) ELSE LeaveToDate   BETWEEN DATE(CONCAT((YEAR(NOW())- 1),'-07','-01')) AND DATE(CONCAT(YEAR(NOW()),'-06','-30')) END

-- GROUP BY elr.`EMP_NO`,elr.LeaveCode

) AS Casualqouta ON Casualqouta.EMP_NO=epd.EMP_NO
WHERE epd.NIC_NO IS NOT NULL AND TRIM(epd.NIC_NO) <> ''
AND TRIM(epd.NIC_NO)=TRIM(@pNIC_NO) AND epd.`LEFT_DATE` IS NULL AND epd.`EMP_STATUS` = 'A'
ORDER BY epd.NIC_NO;", sb.ToString()), new MySqlParameter("@pEMP_NO", emp0no.Rows[0]["Emp_No"].ToString()), new MySqlParameter("@pNIC_NO", emp0no.Rows[0]["NIC_No"].ToString()));

        bool checkeligibilty = true;
        DataRow dr;



        if (chkemply.Rows.Count == 0)
        {
            throw new ArgumentException("Employee does not exists.");
        }
        else if (chkemply.Rows.Count == 1)
        {

            dr = chkemply.Rows[0];
            if (dr["ONJobStatus"].ToString() == "Left")
            {
                throw new ArgumentException("Employee Left .");
            }


            if (dr["IsConfirmed"].ToString() == "0")
            {
                throw new ArgumentException("Employee  not Confirmed.");
            }
            //Validate Leave Qouta
            DateTime requestDate = _FromDate.SelectedDate.Value;
            string LeaveCategory = txtLeaveCode.Text.ToString();
            string EmpCode = txtEmployeeCode.Text.ToString();

            DateTime fiscalSDate = LCS.StartDdateFiscalDate(Convert.ToInt32(requestDate.Month), Convert.ToInt32(requestDate.Year));
            DateTime fiscalESDate = LCS.EndDdateFiscalDate(Convert.ToInt32(requestDate.Month), Convert.ToInt32(requestDate.Year));
            DataTable dt_Leavebalance = new DataTable();

            /*Query by uziar */
            string Query_LeaveBalance = $@"SELECT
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
elr.Emp_No = @EMP_NO AND elr.`LeaveFromDate` BETWEEN @FromDate AND @ToDate
GROUP BY elr.Emp_No, elr.LeaveCode ) AS ab ON ab.LeaveCode = ls.Code WHERE ls.Code =@LeaveCategory"; /// 

            string Query_MobileAppAttendence = @"SELECT * FROM hr_mobileappattendence WHERE Empno LIKE @EMP_NO AND AttendenceDate BETWEEN @FromDate AND @ToDate";

            string Query_Emp_Attendence = @"SELECT * FROM hr_employeeattendance WHERE Emp_no LIKE @EMP_NO AND Checktime BETWEEN @FromDate AND @ToDate and Status <> 'D'";

            string Query_Emp_AdjustMent = @"Select * from hr_employeeattandenceadjust where  emp_no = @Emp_No  AND (adjustmentDate Between @LeaveFromDate AND @LeaveToDate);";

            dt_Leavebalance = DAL.ExecuteDataTable(con, CommandType.Text, Query_LeaveBalance.ToString(), new MySqlParameter("@EMP_NO", EmpCode.ToString()), new MySqlParameter("@LeaveCategory", LeaveCategory),
                            new MySqlParameter("@FromDate", fiscalSDate), new MySqlParameter("@ToDate", fiscalESDate));

            DataTable dt_MobileApp_Attendance = DAL.ExecuteDataTable(con, CommandType.Text, Query_MobileAppAttendence.ToString(), new MySqlParameter("@EMP_NO", EmpCode.ToString()),
                            new MySqlParameter("@FromDate", _FromDate.SelectedDate.Value), new MySqlParameter("@ToDate", _ToDate.SelectedDate.Value));

            if (dt_MobileApp_Attendance != null && dt_MobileApp_Attendance.Rows.Count > 0)
            {
                string query = @"DELETE FROM `hr_mobileappattendence`  WHERE  Empno = @Emp_No 
                                        AND (AttendenceDate Between @LeaveFromDate AND @LeaveToDate);";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                        new MySqlParameter("@LeaveFromDate",_FromDate.SelectedDate.Value),
                        new MySqlParameter("@LeaveToDate",_ToDate.SelectedDate.Value)
                };
                DAL.ExecuteNonQuery(con, CommandType.Text, query, paramaters.ToArray());
            }

            DataTable dt_Emp_Attendance = DAL.ExecuteDataTable(con, CommandType.Text, Query_Emp_Attendence.ToString(), new MySqlParameter("@EMP_NO", EmpCode.ToString()),
                new MySqlParameter("@FromDate", _FromDate.SelectedDate.Value), new MySqlParameter("@ToDate", _ToDate.SelectedDate.Value));
            if (dt_Emp_Attendance != null && dt_Emp_Attendance.Rows.Count > 0)
            {
                string query = @"DELETE FROM `hr_employeeattendance`  WHERE  Emp_no = @Emp_No 
                                        AND ( Checktime Between @LeaveFromDate AND @LeaveToDate );";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                        new MySqlParameter("@LeaveFromDate",_FromDate.SelectedDate.Value),
                        new MySqlParameter("@LeaveToDate",_ToDate.SelectedDate.Value)
                };
                DAL.ExecuteNonQuery(con, CommandType.Text, query, paramaters.ToArray());


            }

            DataTable dt_emp_Adjustment = DAL.ExecuteDataTable(con, CommandType.Text, Query_Emp_AdjustMent.ToString(), new MySqlParameter("@Emp_No", EmpCode.ToString()),
             new MySqlParameter("@LeaveFromDate", _FromDate.SelectedDate.Value), new MySqlParameter("@LeaveToDate", _ToDate.SelectedDate.Value));
            if (dt_emp_Adjustment != null && dt_emp_Adjustment.Rows.Count > 0)
            {
                string query = @"DELETE FROM `hr_employeeattandenceadjust`  WHERE  emp_no = @Emp_No 
                                        AND (adjustmentDate Between @LeaveFromDate AND @LeaveToDate);";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                        new MySqlParameter("@LeaveFromDate",_FromDate.SelectedDate.Value),
                        new MySqlParameter("@LeaveToDate",_ToDate.SelectedDate.Value)
                };
                DAL.ExecuteNonQuery(con, CommandType.Text, query, paramaters.ToArray());

            }


            double Request_Leave_Days = (_ToDate.SelectedDate.Value - _FromDate.SelectedDate.Value).TotalDays + 1;

            if (dt_Leavebalance != null && dt_Leavebalance.Rows.Count > 0)
            {
                if (Convert.ToDouble(dt_Leavebalance.Rows[0]["Balance_Leaves"].ToString()) < 0)
                {
                    throw new ArgumentException("Qouta Exceed .");
                }
                if (Request_Leave_Days > Convert.ToDouble(dt_Leavebalance.Rows[0]["Balance_Leaves"].ToString()))
                {
                    //ThrowException
                    throw new ArgumentException("Qouta Completed...!!! Remaining Leave Balance (" + dt_Leavebalance.Rows[0]["Balance_Leaves"].ToString() + ").");
                }
            }
            else
            {
                DataTable dt_Leavebalance_FromMaster = new DataTable();
                string Query_LBFromMastertable = @"SELECT 
                                                    ls.`Total_Leaves` AS RLeave, ls.*
                                                     FROM hr_leavestructure ls
                                                     WHERE ls.`Code`= @LeaveCategory";
                dt_Leavebalance_FromMaster = DAL.ExecuteDataTable(con, CommandType.Text, Query_LBFromMastertable.ToString(), new MySqlParameter("@LeaveCategory", LeaveCategory));
                if (dt_Leavebalance_FromMaster != null && dt_Leavebalance_FromMaster.Rows.Count > 0)
                {
                    if (Request_Leave_Days > Convert.ToDouble(dt_Leavebalance_FromMaster.Rows[0]["RLeave"].ToString()))
                    {
                        //ThrowException
                        throw new ArgumentException("Qouta Completed...!!! Remaining Leave Balance (" + dt_Leavebalance_FromMaster.Rows[0]["RLeave"].ToString() + ").");
                    }
                }
            }


            if (!string.IsNullOrEmpty(dr["AnnualQoutaMonth"].ToString()) && txtLeaveCode.Text == "001")
            {


                double daydiff = (_ToDate.SelectedDate.Value - _FromDate.SelectedDate.Value).TotalDays + 1;
                double editdatdiff = 0;

                if (edit.Rows.Count > 0)
                    editdatdiff = (Convert.ToDateTime(edit.Rows[0]["LeaveToDate"]) - Convert.ToDateTime(edit.Rows[0]["LeaveFromDate"])).TotalDays + 1;

                double totalremaining = Convert.ToDouble(dr["AnnualQoutaRemaining"]) - daydiff + editdatdiff;

                /*if (Convert.ToDouble(dr["AnnualQoutaRemaining"]) > 1)
                {
                    if (totalremaining == 0)
                        throw new ArgumentException("Qouta Completed .");
                }*/

                if (totalremaining < 0)
                    throw new ArgumentException("Qouta Exceed .");

            }


            if (!string.IsNullOrEmpty(dr["CasualQoutaMonth"].ToString()) && txtLeaveCode.Text == "002")
            {


                double daydiff = (_ToDate.SelectedDate.Value - _FromDate.SelectedDate.Value).TotalDays + 1;
                double editdatdiff = 0;

                if (string.IsNullOrEmpty(txtCode.Text.Trim()))
                {
                    if (edit.Rows.Count > 0)
                        editdatdiff = (Convert.ToDateTime(edit.Rows[0]["LeaveToDate"]) - Convert.ToDateTime(edit.Rows[0]["LeaveFromDate"])).TotalDays + 1;
                }
                double totalremaining = Convert.ToDouble(dr["CasualQoutaRemaining"]) - (daydiff + editdatdiff);


                //if (totalremaining == 0)
                //    throw new ArgumentException("Qouta Completed .");

                if (totalremaining < 0)
                    throw new ArgumentException("Qouta Completed .");
            }

        }
        else
        {

            double maxbasicsalary = 0;

            double selectedbasicsalary = 0;


            DataRow eempselectedrow = null, eempmaxsalaryrow = null;

            for (int i = 0; i < chkemply.Rows.Count; i++)
            {
                dr = chkemply.Rows[i];

                if (Convert.ToDouble(dr["currSalary"]) > maxbasicsalary)
                {
                    maxbasicsalary = Convert.ToDouble(dr["currSalary"]);
                    eempmaxsalaryrow = dr;
                }





                if (dr["EMP_NO"].ToString() != txtEmployeeCode.Text.Trim())
                    continue;


                eempselectedrow = dr;

                selectedbasicsalary = Convert.ToDouble(dr["currSalary"]);


                if (dr["ONJobStatus"].ToString() == "Left")
                {
                    throw new ArgumentException("Employee Left .");
                }


                if (dr["IsConfirmed"].ToString() == "0")
                {
                    throw new ArgumentException("Employee  not Confirmed.");
                }


                if (!string.IsNullOrEmpty(dr["AnnualQoutaMonth"].ToString()))
                {
                    if (Convert.ToInt32(dr["AnnualQoutaRemaining"]) == 0)
                    {
                        throw new ArgumentException("Qouta Completed .");
                    }

                    double daydiff = (_ToDate.SelectedDate.Value - _FromDate.SelectedDate.Value).TotalDays + 1;
                    double editdatdiff = 0;



                    if (edit != null && edit.Rows.Count > 0)
                    {
                        editdatdiff = (Convert.ToDateTime(edit.Rows[0]["LeaveToDate"]) - Convert.ToDateTime(edit.Rows[0]["LeaveFromDate"])).TotalDays + 1;
                    }

                    double totalremaining = Convert.ToDouble(dr["AnnualQoutaRemaining"]) - daydiff + editdatdiff;

                    if (totalremaining < 0)
                    {
                        throw new ArgumentException("Qouta Exceed .");
                    }


                }



            }



            //if(eempmaxsalaryrow != null && eempselectedrow["Emp_NO"].ToString() != eempmaxsalaryrow["Emp_NO"].ToString())
            //{
            //    throw new ArgumentException("Dual Job, Kindly select greater basic Salary" );
            //}

            // DataRow IsSelectJobLeaveSetting = chkemply.AsEnumerable().Where( r => ((string)r["IsSelectJobLeaveSetting"]) == "Y").Single();
            //if (!IsSelectJobLeaveSetting.IsNull(0) && IsSelectJobLeaveSetting["Emp_NO"].ToString() != eempselectedrow["Emp_NO"].ToString())
            //{
            //    throw new ArgumentException("Dual Job, Kindly select " + eempselectedrow["Emp_NO"].ToString());
            //}

        }

    }


    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                _transaction = con.BeginTransaction();
                /* Validation checking */
                ValidateInuptsForInsertion(con, false);



                string _leaveRequestCode = LCS.GetID("hr_employeeleaverequest", "ELReq_No");
                string _sqlQuery = @"INSERT INTO hr_employeeleaverequest VALUES
  (
    @ELReq_No,
    @Emp_No,
    @LeaveCode,
    @RuleCode,
    @RequestDate,
    @LeaveFromDate,
    @LeaveToDate,
    @Reason,
    @AppAuth_PersonName,
    @Status,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  ) ;
";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                        new MySqlParameter("@ELReq_No",_leaveRequestCode),
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                        new MySqlParameter("@LeaveCode",txtLeaveCode.Text.Trim()),
                        new MySqlParameter("@RuleCode",txtAttandanceRuleCode.Text.Trim()),
                        new MySqlParameter("@RequestDate",_requestDate.SelectedDate.Value),
                        new MySqlParameter("@LeaveFromDate",_FromDate.SelectedDate.Value),
                        new MySqlParameter("@LeaveToDate",_ToDate.SelectedDate.Value),
                        new MySqlParameter("@Reason",txtReason.Text.Trim()),
                        new MySqlParameter("@AppAuth_PersonName",DBNull.Value),
                        new MySqlParameter("@Status",ddlStatus.SelectedValue.Trim()),
                        new MySqlParameter("@createdby",StateHelper.userid),
                        new MySqlParameter("@Created_Date",DateTime.Now),
                        new MySqlParameter("@updatedby",StateHelper.userid),
                        new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                //toDate Validation



                int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

                if (noOfRowsInserted == -1)
                {
                    throw new ArgumentException("Error while inserting data in the database.");
                }
                _transaction.Commit();
                getdata();
                buttonscheck();
                message("Record Saved Successfully", false);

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

    private void ValidateInputsForUpdate(MySqlConnection con)
    {

        ValidateInuptsForInsertion(con, true);
        ValidateInputsForDeletion(con);
    }
    private void ValidateInputsForDeletion(MySqlConnection con)
    {

        /* ToDo 
         status checking , whether request has been appr or not ??
         */
        var status = DAL.ExecuteScalar(con, CommandType.Text, "SELECT Status FROM hr_employeeleaverequest where ELReq_No=@ELReq_No", new MySqlParameter("@ELReq_No", txtCode.Text.Trim()));


        if (!Convert.IsDBNull(status))
        {
            string __status = status.ToString();
            if (__status.Equals("R", StringComparison.InvariantCultureIgnoreCase))
            {
                throw new ArgumentException("Your request has been rejected.You cannot Update or Delete this records.");
            }
            else if (__status.Equals("A", StringComparison.InvariantCultureIgnoreCase))
            {
                throw new ArgumentException("Your request has been approved.You cannot Update or Delete this records.");

            }
        }


    }
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        using (var con = DAL.GetConnection())
        {
            try
            {

                _transaction = con.BeginTransaction();
                ValidateInputsForUpdate(con);


                string _sqlQuery = @"UPDATE 
  hr_employeeleaverequest 
SET
    
  Emp_No = @Emp_No,
  RuleCode = @RuleCode,
 LeaveCode = @LeaveCode,
  RequestDate = @RequestDate,
  LeaveFromDate = @LeaveFromDate,
  LeaveToDate = @LeaveToDate,
  Reason = @Reason,    
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date 
WHERE ELReq_No = @ELReq_No
;
";
                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                        new MySqlParameter("@ELReq_No",txtCode.Text.Trim()),
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                        new MySqlParameter("@LeaveCode",txtLeaveCode.Text.Trim()),
                         new MySqlParameter("@RuleCode",txtAttandanceRuleCode.Text.Trim()),
                        new MySqlParameter("@RequestDate",_requestDate.SelectedDate.Value),
                        new MySqlParameter("@LeaveFromDate",_FromDate.SelectedDate.Value),
                        new MySqlParameter("@LeaveToDate",_ToDate.SelectedDate.Value),
                        new MySqlParameter("@Reason",txtReason.Text.Trim()),
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                int updatedRecords = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

                if (updatedRecords == -1)
                {
                    throw new ArgumentException("Error while updating data in the database");
                }
                _transaction.Commit();
                getdata();
                buttonscheck();
                message("Record updated Successfully", false);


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
    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {

                ValidateInputsForDeletion(con);
                _transaction = con.BeginTransaction();
                if (LCS.CheckReferences("hr_employeeleaverequest", new Dictionary<string, object> { { "ELReq_No", txtCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from hr_employeeleaverequest where ELReq_No = @ELReq_No";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@ELReq_No",txtCode.Text.Trim()),
                        };
                int noOfRecordsDeleted = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                if (noOfRecordsDeleted == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                _transaction.Commit();
                getdata();
                buttonscheck();
                message("Record deleted Successfully", false);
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

    protected void dg1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if (Session[page_id] != null)
            {
                DataTable _dataTable = (DataTable)Session[page_id];
                if (_dataTable != null)
                {
                    if (_dataTable.Rows.Count > 0)
                    {
                        dg1.PageIndex = e.NewPageIndex;
                        dg1.DataSource = _dataTable;
                        dg1.DataBind();
                    }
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
            Label _requestDate = (Label)e.Row.FindControl("lblRequestDate");



            if (_requestDate != null)
            {
                if (!string.IsNullOrEmpty(_requestDate.Text))
                {
                    _requestDate.Text = DateTime.Parse(_requestDate.Text.Trim()).ToString("dd/MM/yyyy");
                }

            }
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = (DataTable)Session[page_id];
            DataView dv = new DataView(dt);
            StringBuilder sb = new StringBuilder();
            if (ddlsearch.SelectedItem.Text != "All")
            {

                if (dv.Table.Columns[ddlsearch.SelectedValue].DataType != typeof(String))
                {
                    sb.Append(string.Concat("CONVERT(", dv.Table.Columns[ddlsearch.SelectedValue], ", System.String)"));
                    sb.Append(string.Concat(" LIKE '%", txtsearch.Text.Trim(), "%'"));
                    dv.RowFilter = sb.ToString();
                }
                else
                {
                    dv.RowFilter = ddlsearch.SelectedValue + "  like '%" + txtsearch.Text.Trim() + "'";
                }
            }
            if (dv.Count == 0)
            {
                dv = dt.DefaultView;
                message("Record not found.", true);
            }
            dg1.DataSource = dv;
            dg1.DataBind();
            //Session[page_id] = dv.ToTable();
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.", true);
        }

    }


    protected void btnBulkUpload_Click(object sender, EventArgs e)
    {
        if (!LeaveRequestFile.HasFile)
        {
            message("Please select an Excel file to upload.", true);
            return;
        }

        MySqlTransaction _transaction = null;

        try
        {
            using (var con = DAL.GetConnection())
            {

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage(LeaveRequestFile.FileContent))
                {
                    if (package.Workbook.Worksheets.Count == 0)
                        throw new Exception("The uploaded Excel file does not contain any worksheets.");

                    ExcelWorksheet worksheet = package.Workbook.Worksheets.First();
                    DataTable dt = new DataTable();

                    for (int col = 1; col <= worksheet.Dimension.Columns; col++)
                        dt.Columns.Add(worksheet.Cells[1, col].Text.Trim());

                    for (int row = 2; row <= worksheet.Dimension.Rows; row++)
                    {
                        DataRow dataRow = dt.NewRow();
                        for (int col = 1; col <= dt.Columns.Count; col++)
                            dataRow[col - 1] = worksheet.Cells[row, col].Text.Trim();
                        dt.Rows.Add(dataRow);
                    }



                    foreach (DataRow row in dt.Rows)
                    {
                        string empCode = row["EmpCode"].ToString().Trim();
                        if (empCode.Length == 13)
                        {
                            empCode = empCode.PadLeft(14, '0');
                        }
                        if (!string.IsNullOrEmpty(empCode) && empCode.Length <= 5)
                            empCode = empCode.PadLeft(14, '0');

                        DateTime RequestedDate = DateTime.Parse(row["RequestedDate"].ToString());
                        DateTime fromDate = DateTime.Parse(row["FromDate"].ToString());
                        string toDateText = row["ToDate"].ToString().Trim();
                        DateTime? toDate = string.IsNullOrEmpty(toDateText) ? (DateTime?)null : DateTime.Parse(toDateText);
                        string Status = row["Status"].ToString().Trim();

                        string comments = row["Comments"].ToString().Trim();

                        string LeaveCategoryQuery = "SELECT t.`Code` FROM `hr_leavestructure` t WHERE t.`FullName` LIKE @LeaveCategory LIMIT 1";
                        MySqlParameter LeaveCategoryParam = new MySqlParameter("@LeaveCategory", row["LeaveCategory"].ToString().Trim());
                        object LeaveCategoryCodeObj = DAL.ExecuteScalar(con, CommandType.Text, LeaveCategoryQuery, LeaveCategoryParam);

                        if (LeaveCategoryCodeObj == null || LeaveCategoryCodeObj == DBNull.Value)
                            throw new Exception($"Leave Category '{row["LeaveCategory"]}' not found.");



                        string AttendanceRuleQuery = "SELECT a.`RuleCode` FROM `hr_attendancerules` a WHERE a.`LeaveName` LIKE @AttendanceRule LIMIT 1";
                        MySqlParameter AttendanceRuleParam = new MySqlParameter("@AttendanceRule", row["LeaveType"].ToString().Trim());
                        object AttendanceRuleCodeObj = DAL.ExecuteScalar(con, CommandType.Text, AttendanceRuleQuery, AttendanceRuleParam);

                        if (AttendanceRuleCodeObj == null || AttendanceRuleCodeObj == DBNull.Value)
                            throw new Exception($"Attendance Rule '{row["LeaveType"]}' not found.");


                        ValidateBulkUploaderDates(fromDate, toDate, empCode);




                        string _leaveRequestCode = LCS.BulkUploadGetID("hr_employeeleaverequest", "ELReq_No");

                        string insertQuery = @"INSERT INTO hr_employeeleaverequest VALUES
  (
    @ELReq_No,
    @Emp_No,
    @LeaveCode,
    @RuleCode,
    @RequestDate,
    @LeaveFromDate,
    @LeaveToDate,
    @Reason,
    @AppAuth_PersonName,
    @Status,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  ) ;
";
                        List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                        new MySqlParameter("@ELReq_No",_leaveRequestCode),
                        new MySqlParameter("@Emp_No",empCode),
                        new MySqlParameter("@LeaveCode",LeaveCategoryCodeObj),
                        new MySqlParameter("@RuleCode",AttendanceRuleCodeObj),
                        new MySqlParameter("@RequestDate",RequestedDate),
                        new MySqlParameter("@LeaveFromDate",fromDate),
                        new MySqlParameter("@LeaveToDate",toDate),
                        new MySqlParameter("@Reason",comments),
                        new MySqlParameter("@AppAuth_PersonName",DBNull.Value),
                        new MySqlParameter("@Status",Status),
                        new MySqlParameter("@createdby",StateHelper.userid),
                        new MySqlParameter("@Created_Date",DateTime.Now),
                        new MySqlParameter("@updatedby",StateHelper.userid),
                        new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                        int insertResult = DAL.ExecuteNonQuery(con, CommandType.Text, insertQuery, paramaters.ToArray());
                        if (insertResult <= 0)
                            throw new Exception($"Insert failed for EmpCode: {empCode}");



                    }
                }

                //_transaction.Commit();
                Session["UploadSuccessMessage"] = "Bulk upload completed successfully.";
                Response.Redirect(Request.RawUrl);
                getdata();
                buttonscheck();
            }
        }
        catch (Exception ex)
        {
            if (_transaction != null && _transaction.Connection?.State == ConnectionState.Open)
                _transaction.Rollback();

            ErrorLogger.LogError(ex);
            message("Bulk upload failed: " + ex.Message, true);
        }
    }
    private void ValidateBulkUploaderDates(DateTime fromDate, DateTime? toDate, string empCode)
    {
        if (toDate.HasValue && toDate.Value < fromDate)
        {
            throw new Exception($"Invalid dates for EmpCode: {empCode}. 'ToDate' must be greater than or equal to 'FromDate'.");
        }
    }


}