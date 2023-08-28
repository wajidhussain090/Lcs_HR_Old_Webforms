using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.Services;
using AjaxControlToolkit;


public partial class Bonus_Vouchers : Page
{

    int Year;
    int Month;


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Bonus Vouchers";
        DataRow dr = LCS.checkrights("004", "002", "006"); page_id = "004002006";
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
            Response.Redirect(redirectPath,true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }




    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {

            string criteria = "''";

            string sqlQuery = "";
            //GetRouteCodeWithName(s.emp_no) Name,
            sqlQuery = @"
SELECT 
c1.`FullName` AS City
,p.`Emp_no`
,p.`NAME`
,p.`F_NAME` AS FatherName
,(SELECT FullName FROM `hr_jobs` WHERE CODE  = (SELECT jobCode FROM `hr_employeejobdetails` WHERE Emp_no =p.`Emp_No` 
AND `EffectiveTo` IS NULL LIMIT 1)) AS Designation
,p.`NIC_NO`
,d.`FullName` AS Department
,bn.`BasicSalary` AS salary
,bn.`BonusRating` as Leaves
,bn.`BonusAmount` AS Total_Amount
,bn.`Mode`
,GetRoutCode(p.Emp_No) route
FROM `hr_employeepersonaldetail` p
INNER JOIN `hr_employeedepartmentdetails` ed ON p.`EMP_NO` = ed.`Emp_No` AND ed.ToDate Is NULL
INNER JOIN `hr_department` d ON d.`Code` = ed.`DeptCode`
INNER JOIN lcs_hr.hr_city c1 ON p.P_CITY_CODE=c1.Code
INNER JOIN `hr_bonus` bn ON bn.`Emp_No` = p.`EMP_NO`
WHERE p.`P_CITY_CODE`=@cityID  AND bn.BonusAmount >0 ";
            

            List<MySqlParameter> _params = new List<MySqlParameter>();
            using (var con = DAL.GetConnection())
            {
                _params.Add(new MySqlParameter("@cityID", ddlCity.SelectedValue.Trim()));

                if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue))
                {
                    if (ddlDepartments.SelectedValue.Trim() != "00")
                    {
                        sqlQuery += " AND ed.`DeptCode` =@Dept";
                        _params.Add(new MySqlParameter("@Dept", ddlDepartments.SelectedValue.Trim()));
                    }
                }
                sqlQuery += ddlDepartments.SelectedValue.Trim() == "HEAD OFFICE LEOPARDS" || ddlDepartments.SelectedValue.Trim() == "KMT FLEET OPS" ? " ORDER BY route" : " ORDER BY p.`EMP_NO`";
                //sqlQuery += " ORDER BY hb.Department ASC, route ASC, hb.Emp_No ASC";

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

                if (ddlExport.SelectedValue == "1") // excel
                {
                    ExcelExport _excelExport = new ExcelExport();
                    _excelExport.DataSource = resultSet;
                    _excelExport.AddSummary = true;
                    _excelExport.HighlightNegatives = true;
                    _excelExport.IncludeHeader = true;



                        _excelExport.EnableGrouping = true;
                        _excelExport.GroupingColumnName = "Department";
                        _excelExport.GroupingColumnPrefix = "Department :";
                        _excelExport.MainSheetHeaderText = "Payment Voucher ";
                        _excelExport.MainSheetName = "SalaryDetail";


                    _excelExport.ExportToHttpResponse(resultSet, Response, Context);
                }
                else
                {
                    
                        ReportsClass rptClass = new ReportsClass(
                        resultSet,
                        @"Rpts\Bonus_Vouchers.rpt",
                        "Bonus Voucher 2018-2019",
                        "Leopards Courier Service Pvt. Ltd",
                        (Export)ddlExport.SelectedIndex,
                        Response
                        );
                        criteria += (ddlCity.SelectedItem.Text.Trim()).ToNewLine();
                        rptClass.Criteria = criteria;
                        rptClass.PrintReport();

                    

                    //rptClass.FormulaParameters.Add("salaryDate", new DateTime(Year, Month, 1).ToString("MMMM,yyyy"));
                    //rptClass.CrystallParameters.Add("chequeNo", txtChequeNo.Text.Trim());
                    //rptClass.FormulaParameters.Add("BankName", ddlBank.SelectedItem.Text.Trim());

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
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city where Code in ({0})", StateHelper.usercities));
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
        string sqlQuery = @"SELECT d.Code,d.fullname DeptName FROM hr_department d INNER JOIN hr_city c ON d.city_id=c.code where d.city_id in (" + StateHelper.usercities + ") and d.city_id=@cityID";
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


}