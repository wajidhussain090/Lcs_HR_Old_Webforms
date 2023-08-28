using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.Services;
using AjaxControlToolkit;


public partial class deductionsdetails : Page
{

    int Year;
    int Month;


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Monthly Deductions Detail";
        DataRow dr = LCS.checkrights("004", "002", "012"); page_id = "004002012";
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
        btnupdate.Enabled = false;
        btndelete.Enabled = false;
        if (ModeUpdate.Value == "0")
        {
            btnUpload.Enabled = true;
        }
        else
        {
            btnupdate.Enabled = true;
            btndelete.Enabled = true;
        }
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
    }


    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {

            string criteria = "''";

            var resultSet = GetDeductions();

            if (ddlExport.SelectedValue != "1")
            {
                ReportsClass rptClass = new ReportsClass(
                resultSet,
                @"Rpts\Monthly_Deduction_Detail.rpt",
                "Monthly Deduction Detail of " + ddlMonth.SelectedItem.Text + ", " + ddlYear.SelectedValue,
                "Leopards Courier Service Pvt. Ltd",
                (Export)ddlExport.SelectedIndex,
                Response
                );
                criteria += (ddlCity.SelectedItem.Text.Trim()).ToNewLine();
                criteria += (ddlType.SelectedItem.Text.Trim()).ToNewLine();
                rptClass.Criteria = criteria;
                rptClass.PrintReport();

            }
            else
            {
                LCS.ExportToExcel(resultSet, Response, "Deductions Detail", Context, "Description", "");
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
    protected DataTable GetDeductions()
    {
        DataSet resultSet = new DataSet();
        Year = int.Parse(ddlYear.SelectedValue);
        Month = int.Parse(ddlMonth.SelectedValue);

        string sqlQuery = "";

        sqlQuery = @"SELECT
  hsd.SalaryYear,
  hsd.SalaryMonth,
  hsd.emp_no,
  GetRouteCodeWithName(hsd.emp_no) NAME,
  pd.`PDName` Department,	
  hd.FullName Sub_Department,
  UPPER(SUBSTR(hsd.DESCRIPTION, 15, LENGTH(hsd.DESCRIPTION))) DESCRIPTION,
  hsd.Amount,
  hsd.Deduction_Type,
  hsd.Type
FROM hr_salaryprocessed_dtl hsd
  INNER JOIN hr_salaryprocessed_hdr hsh ON hsd.SalaryYear = hsh.SalaryYear AND hsd.SalaryMonth = hsh.SalaryMonth AND hsd.emp_no = hsh.emp_no
  INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = hsh.`Emp_No`
  INNER JOIN hr_subdepartment hd
    ON hsh.Dept = hd.`SDID`
    INNER JOIN hr_parentdepartment pd ON pd.`PDID`=hd.`ParentID`
WHERE hsd.SalaryYear = @year AND hsd.SalaryMonth = @month AND hsd.Type = 'D' AND p.`P_CITY_CODE`=@cityID
AND hsd.Deduction_Type = @type
ORDER BY hd.FullName ASC";


        List<MySqlParameter> _params = new List<MySqlParameter>();
        using (var con = DAL.GetConnection())
        {
            _params.Add(new MySqlParameter("@year", Year));
            _params.Add(new MySqlParameter("@month", Month));
            _params.Add(new MySqlParameter("@type", ddlType.SelectedValue.Trim()));
            _params.Add(new MySqlParameter("@cityID", ddlCity.SelectedValue.Trim()));

            resultSet = DAL.ExecuteDataset(con, CommandType.Text, sqlQuery, _params.ToArray());

            if (resultSet != null)
            {
                if (resultSet.Tables[0].Rows.Count == 0)
                {
                    throw new ArgumentException("No records found");
                }
            }
            else
            {
                throw new ArgumentException("No records found");
            }

        }
        return resultSet.Tables[0];
    }

}