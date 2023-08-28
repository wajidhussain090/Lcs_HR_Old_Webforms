using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.Services;
using AjaxControlToolkit;

public partial class Reports_SalariesInWallet : System.Web.UI.Page
{

    int Year;
    int Month;


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Salaries In Cheque / Wallet Report";
        DataRow dr = LCS.checkrights("004", "002", "017"); page_id = "004002004";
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
      //  BindCityCombo();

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
    protected void btnsave_Click(object sender, EventArgs e)
    {

        try
        {

            string criteria = "''";
            Year = int.Parse(ddlYear.SelectedValue);
            Month = int.Parse(ddlMonth.SelectedValue);
            string sqlQuery = string.Empty;
            if (Convert.ToInt32(ddlReportMode.SelectedValue)==1)
            {
                sqlQuery = @"SELECT
c.`FullName` AS City,
 hsh.emp_no AS EmpCode,
 he1.`NAME` AS EmpName,
  hd.FullName AS Dept,
he1.`Emp_WalletNumber`,
 SUM(hsh.`amount_bank`) AS Amount
FROM hr_salaryprocessed_hdr hsh
  INNER JOIN hr_subdepartment hd ON hsh.Dept = hd.`SDID`
  INNER JOIN hr_employeepersonaldetail he1 ON hsh.emp_no = he1.emp_no AND he1.generate_salary = 'Y'
INNER JOIN `hr_city` c ON c.`Code` = he1.`P_CITY_CODE`
WHERE hsh.amount_bank > 0 AND hsh.Payment_Mode='Cheuqe' AND he1.Left_date IS NULL  AND he1.`IsExecutive` = @exec AND hsh.SalaryYEAR = @year AND hsh.SalaryMONTH = @month";
                if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                {

                    sqlQuery += " AND c.`RZoneCode`  = '" + ddlZone.SelectedValue + "' ";
                }
                if (!string.IsNullOrEmpty(ddlCity.SelectedValue))
                {

                    sqlQuery += " AND c.`CODE` = '" + ddlCity.SelectedValue + "' ";
                }

                sqlQuery += "  GROUP BY  hsh.emp_no ORDER BY hd.FullName ASC;";


            }
            else
            {
                sqlQuery = @"SELECT
 hsh.emp_no AS EmpCode,
 he1.`NAME` AS EmpName,
  hd.FullName AS Dept,
he1.`Emp_WalletNumber`,
 SUM(hsh.`amount_cash`) AS Amount
FROM hr_salaryprocessed_hdr hsh
  INNER JOIN hr_subdepartment hd ON hsh.Dept = hd.`SDID`
  INNER JOIN hr_employeepersonaldetail he1 ON hsh.emp_no = he1.emp_no AND he1.generate_salary = 'Y'
INNER JOIN `hr_city` c ON c.`Code` = he1.`P_CITY_CODE`
WHERE hsh.amount_cash > 0 AND hsh.Payment_Mode='CASH' AND he1.Left_date IS NULL AND hsh.SalaryYEAR = @year AND hsh.SalaryMONTH = @month  
AND he1.`Emp_WalletNumber` IS NOT NULL AND he1.`IsExecutive` = @exec ";
                if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                {

                    sqlQuery += " AND c.`RZoneCode`  = '" + ddlZone.SelectedValue + "' ";
                }
                if (!string.IsNullOrEmpty(ddlCity.SelectedValue))
                {

                    sqlQuery += " AND c.`CODE` = '" + ddlCity.SelectedValue + "' ";
                }
                sqlQuery += "  GROUP BY  hsh.emp_no,he1.`Emp_WalletNumber` ORDER BY hd.FullName ASC; ";

            

            }


            List<MySqlParameter> _params = new List<MySqlParameter>();

            //string deptIds = string.Empty;
            //foreach (ListItem item in cbldepartments.Items)
            //{
            //    if (item.Selected)
            //    {
            //        deptIds += item.Value + ",";
            //    }
            //}
            using (var con = DAL.GetConnection())
            {
                _params.Add(new MySqlParameter("@year", Year));
                _params.Add(new MySqlParameter("@month", Month));
                _params.Add(new MySqlParameter("@exec", StateHelper.user_role == "023" ? "1" : "0"));
                _params.Add(new MySqlParameter("@cityID", ddlCity.SelectedValue.Trim()));



                //if (!string.IsNullOrEmpty(deptIds))
                //{

                //    //  sqlQuery += " and FIND_IN_SET(hd.Code,@deptCode)";
                //    _params.Add(new MySqlParameter("@deptCode", deptIds.TrimEnd(',')));
                //}

               

                var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());


                if (resultSet != null)
                {
                    if (resultSet.Rows.Count == 0)
                    {
                        throw new ArgumentException("No records found");
                    }
                }
                else
                {
                    throw new ArgumentException("No records found");
                }
                if (ddlExport.SelectedValue != "1")
                {

                    if (Convert.ToInt32(ddlReportMode.SelectedValue) == 1)
                    {
                        ReportsClass rptClass = new ReportsClass(
                      resultSet,
                      @"Rpts\EmpSalaryInCheque.rpt",
                      "Salaries_In_Cheque",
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
                        ReportsClass rptClass = new ReportsClass(
                   resultSet,
                   @"Rpts\EmpSalaryInWallet.rpt",
                   "Salaries_In_Wallet",
                   "Leopards Courier Service Pvt. Ltd",
                   (Export)ddlExport.SelectedIndex,
                   Response
                   );
                        criteria += (ddlCity.SelectedItem.Text.Trim()).ToNewLine();
                        rptClass.Criteria = criteria;
                        rptClass.PrintReport();
                    }
                   
                }
                else
                {
                    //LCS.ExportToExcel(resultSet,Response,"Salaries_in_Banks",Context,"","");
                    string fileName = string.Format("Salaries_in_Wallet");
                    ExcelExport exPort = new ExcelExport(
                        true,
                        fileName,
                        100,
                        12f,
                        14f,
                        false,
                        "",
                        "",
                        false
                        );
                    exPort.AddSummary = true;

                    exPort.ExportToHttpResponse(resultSet, Response, Context, fileName.GetCustomFileName());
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
  
    protected void ddlCity_SelectedIndexChanged(object sender, EventArgs e)
    {
      /*  if (ddlCity.SelectedValue != "00"&&!string.IsNullOrEmpty(ddlCity.SelectedValue))
        {
         
            if (ddlCity.SelectedValue == "00")
            {
                rowDept.Visible = false;

            }
            else
            {
                chkHeaderAll.Checked = false;
                cbldepartments.Items.Clear();
                DataTable dt1 = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, "SELECT CODE, FullName FROM hr_department where city_id = '" + ddlCity.SelectedValue + "' order by FullName asc");
                if (dt1 != null && dt1.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt1.Rows)
                    {
                        cbldepartments.Items.Add(new ListItem(dr[1].ToString(), dr[0].ToString()));

                    }
                    cbldepartments.DataBind();
                    rowDept.Visible = true;

                }
                else
                {
                    rowDept.Visible = false;

                }
            }
        }
        else
        {
           
        }
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
      */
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
}