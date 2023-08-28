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
using System.Text;

public partial class monthly_loan_details : Page
{

    int Year;
    int Month;


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Monthly Loan Detail";
        DataRow dr = LCS.checkrights("004", "002", "010"); page_id = "004002010";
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

        ddlloantype.Items.Clear();
        DataTable dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, @"SELECT hl.Code, hl.FullName  FROM hr_loantypes hl order by fullname asc");

        if (dt == null)
        {
            dt = new DataTable();
            dt.Columns.Add("col1");
            dt.Columns.Add("col2");
        }
        if (dt.Rows.Count != 0)
        {
            dt.DefaultView.Sort = dt.Columns[1] + " asc";
        }
        DataRow row = dt.NewRow();
        row[1] = "All";
        row[0] = "00";
        dt.Rows.InsertAt(row, 0);

        ddlloantype.DataSource = dt;
        ddlloantype.DataTextField = dt.Columns[1].ToString();
        ddlloantype.DataValueField = dt.Columns[0].ToString();
        ddlloantype.DataBind();
        ddlloantype.SelectedValue = "00";

    }


    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {

            string criteria = "''";

            var resultSet = GetLoan();

            if (ddlExport.SelectedValue != "1")
            {
                ReportsClass rptClass = new ReportsClass(
                resultSet,
                @"Rpts\Monthly_Loan_Detail_New.rpt",
                "Monthly Loan Detail of " + ddlMonth.SelectedItem.Text + ", " + ddlYear.SelectedValue,
                "Leopards Courier Service Pvt. Ltd",
                (Export)ddlExport.SelectedIndex,
                Response
                );
                criteria += (ddlCity.SelectedItem.Text.Trim()).ToNewLine();
                criteria += (ddlloantype.SelectedItem.Text.Trim()).ToNewLine();

                rptClass.Criteria = criteria;
                rptClass.PrintReport();

            }
            else
            {
                LCS.ExportToExcel(resultSet, Response, "Monthly Loan Detail", Context, "", "");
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
    protected DataTable GetLoan()
    {
        DataSet resultSet = new DataSet();
        Year = int.Parse(ddlYear.SelectedValue);
        Month = int.Parse(ddlMonth.SelectedValue);
        StringBuilder sb = new StringBuilder();
        StringBuilder sb_groupBy = new StringBuilder();
        StringBuilder sb_OrderBy = new StringBuilder();
        string sqlQuery = "";

        #region OldQuery
        sqlQuery = string.Format(@"
SELECT 
  lnDed.Emp_No,  
  GetRouteCodeWithName(lnDed.Emp_No) NAME,
GetEmpDepartmentName(lnDed.Emp_No,NOW())Department,  
lnTyp.FullName type,
  -- lnDis.DisbursedAmount,
  SUM(lnDed.DeductionAmount) loan,
  -- (SUM(lnDed.Balance)-sum(lnDed.DeductionAmount))loan_balance 
MIN(lnDed.Balance) loan_balance 
  FROM hr_employeeloandeduction lnDed
  INNER JOIN hr_employeeloandisbursed lnDis ON lnDed.LD_No = lnDis.LD_No
  INNER JOIN hr_loantypes lnTyp ON lnDed.LoanCode = lnTyp.Code
  INNER JOIN hr_employeepersonaldetail perDet ON lnDed.Emp_No = perDet.EMP_NO
WHERE lnDed.Comments like {0}
AND perDet.P_CITY_CODE=@cityID", string.Format("'%{0} {1}%'", DateTimeFormatInfo.CurrentInfo.GetMonthName(Month), Year));
        #endregion

        sqlQuery = @"Select Fintab.* from ( SELECT
  z.FullName AS Zone,
  c.FullName AS City,
  lnDed.Emp_No,
  GetRouteCodeWithName (lnDed.Emp_No) NAME,
  GetEmpDepartmentName (lnDed.Emp_No, NOW()) Department,
  lnTyp.FullName TYPE,
  DATE(lnDis.DisbursedDate) AS DisbursedDate,
  lnDis.DisbursedAmount,
  SUM(lnDed.DeductionAmount) loan,
  req.RequestInstallments AS TotalInstallments,
  lnDis.DeductionStartDate,
  DATE_ADD(
    lnDis.DeductionStartDate,
    INTERVAL req.RequestInstallments MONTH
  ) AS ENDDATE,
  (SELECT
    COUNT(*)
  FROM
    hr_employeeloandeduction eld
  WHERE eld.emp_No = lnDed.Emp_No
    AND eld.LD_NO = lnDed.LD_NO
    AND eld.LoanCode = lnDed.LoanCode
    AND eld.DeductionDate <= lnDed.DeductionDate) AS DeductionInstallments,
  lnDed.DeductionDate,
  lnDed.DeductionAmount,
  MIN(lnDed.Balance) loan_balance,
  req.RequestAmount,
  (
    req.RequestAmount - MIN(lnDed.Balance)
  ) AS DeductedAmount
FROM
  hr_employeeloandeduction lnDed
  INNER JOIN hr_employeeloandisbursed lnDis
    ON lnDed.LD_No = lnDis.LD_No
    AND lnDed.Emp_No = lnDis.Emp_No
  INNER JOIN hr_loantypes lnTyp
    ON lnDed.LoanCode = lnTyp.Code
    AND lnDis.LoanCode = lnTyp.Code
    AND lntyp.`Code` <> '009'
  INNER JOIN hr_employeepersonaldetail perDet
    ON lnDed.Emp_No = perDet.EMP_NO
  INNER JOIN hr_employeeloanrequest req
    ON req.Emp_No = lnDed.Emp_No
    AND req.LR_No = lnDis.LR_No
  INNER JOIN hr_city c
    ON c.Code = perDet.P_CITY_CODE
  INNER JOIN hr_regionalzones z
    ON z.Code = c.RZoneCode
WHERE req.Status = 'A'
  AND perDet.EMP_STATUS <> 'I'
  AND lnDed.Comments LIKE {0} {1}
UNION
ALL
SELECT
  z.FullName AS Zone,
  c.FullName AS City,
  lnDed.Emp_No,
  GetRouteCodeWithName (lnDed.Emp_No) NAME,
  GetEmpDepartmentName (lnDed.Emp_No, NOW()) Department,
  lnTyp.FullName TYPE,
  DATE(lnDis.DisbursedDate) AS DisbursedDate,
  lnDis.DisbursedAmount,
  SUM(lnDed.DeductionAmount) loan,
  req.RequestInstallments AS TotalInstallments,
  lnDis.DeductionStartDate,
  DATE_ADD(
    lnDis.DeductionStartDate,
    INTERVAL req.RequestInstallments MONTH
  ) AS ENDDATE,
  IFNULL((SELECT
    COUNT(*)
  FROM
    hr_employeeloandeduction eld
  WHERE eld.emp_No = lnDed.Emp_No
    AND eld.LD_NO = lnDed.LD_NO
    AND eld.LoanCode = lnDed.LoanCode
    AND eld.DeductionDate <= lnDed.DeductionDate),0) AS DeductionInstallments,
  lnDed.DeductionDate,
  lnDed.DeductionAmount,
  MIN(lnDed.Balance) loan_balance,
  req.RequestAmount,
  (
    req.RequestAmount - MIN(lnDed.Balance)
  ) AS DeductedAmount
FROM
  hr_employeeloanrequest req
  INNER JOIN hr_employeepersonaldetail perDet
    ON perDet.EMP_NO = req.`Emp_No`
    AND req.`LoanCode` = '009'
  INNER JOIN hr_employeejobdetails ej
    ON ej.Emp_No = perDet.EMP_NO
    AND ej.EffectiveTo IS NULL
  INNER JOIN hr_Jobs J
    ON J.Code = ej.JobCode
  INNER JOIN hr_city c
    ON c.Code = perDet.P_CITY_CODE
  INNER JOIN hr_regionalzones z
    ON z.Code = c.RZoneCode
  LEFT JOIN hr_employeeloandisbursed lnDis
    ON lnDis.`LR_No` = req.`LR_No`
    AND lnDis.Emp_No = req.`Emp_No` --	AND req.`LR_No` = '0000008598'
   LEFT JOIN hr_employeeloandeduction lnDed
    ON lnDed.Emp_No = req.Emp_No
    AND lnded.`LD_No` = lndis.`LD_No`
  LEFT JOIN hr_loantypes lnTyp
    ON lnDed.LoanCode = lnTyp.Code
    AND lnDis.LoanCode = lnTyp.Code
WHERE req.Status = 'A'
  AND perDet.EMP_STATUS <> 'I'
  AND lnDed.Comments LIKE {0} {1})Fintab {2}";
                    

        sb.Append(string.Format("'%{0} {1}%'", DateTimeFormatInfo.CurrentInfo.GetMonthName(Month), Year));

        if (ddlZone.SelectedValue != "00" && ddlZone.SelectedValue != "")
        {
            sb.Append(" AND z.Code = @Zone");
        }

        if (ddlCity.SelectedValue != "00" && ddlCity.SelectedValue != "")
        {
            sb.Append(" AND perDet.P_CITY_CODE = @cityID");
        }
        if (ddlloantype.SelectedValue != "00")
        {
            sb.Append(" AND lnTyp.Code=@loantype");
        }
        sb_groupBy.Append(" GROUP BY lnDed.Emp_No,lnDed.LD_No,lnTyp.Code");
        sb_OrderBy.Append(" Order BY Fintab.Emp_No");

        List<MySqlParameter> _params = new List<MySqlParameter>();
        using (var con = DAL.GetConnection())
        {
            _params.Add(new MySqlParameter("@year", Year));
            _params.Add(new MySqlParameter("@month", Month));
            _params.Add(new MySqlParameter("@Zone", ddlZone.SelectedValue.Trim()));
            _params.Add(new MySqlParameter("@cityID", ddlCity.SelectedValue.Trim()));
            _params.Add(new MySqlParameter("@loantype", ddlloantype.SelectedValue.Trim()));

            resultSet = DAL.ExecuteDataset(con, CommandType.Text, string.Format(sqlQuery, sb.ToString(), sb_groupBy.ToString(),sb_OrderBy.ToString()), _params.ToArray());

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
}