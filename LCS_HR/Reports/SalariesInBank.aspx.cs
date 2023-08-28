using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.Services;
using AjaxControlToolkit;


public partial class SalariesInBank : Page
{

    int Year;
    int Month;
    public string bankaddress;


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Salaries In Bank Report";
        DataRow dr = LCS.checkrights("004", "002", "004"); page_id = "004002004";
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
            Response.Redirect(redirectPath,true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }




    private void GetData()
    {
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth,StateHelper.workingdate.Month);
        BindZoneCombo();

    }
    private void BindCityCombo()
    {

        using (var _connection = DAL.GetConnection())
        {
            var cities = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city where `RZoneCode`  =  {0}", ddlZone.SelectedValue.ToString()));
            if (cities != null)
            {
                DataRow newRow = cities.NewRow();
                newRow[0] = "00";
                newRow[1] = "All";
                cities.Rows.InsertAt(newRow, 0);

                ddlCity.DataTextField = "FullName";
                ddlCity.DataValueField = "Code";
                ddlCity.DataSource = cities;
                ddlCity.DataBind();
            }
        }
    }
    private void BindZoneCombo()
    {

        using (var _connection = DAL.GetConnection())
        {
            DataTable  zones =  DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, string.Format(@"SELECT CODE, FullName  FROM `hr_regionalzones` WHERE CODE IN (SELECT `RZoneCode` FROM `hr_city` WHERE CODE IN  ({0}))", StateHelper.usercities));
            if (zones != null)
            {
                DataRow AllZone = zones.NewRow();
                DataRow newRow = zones.NewRow();
                //newRow[0] = "";
                //newRow[1] = "Please Select";
                AllZone[0] = "00";
                AllZone[1] = "All";
                //zones.Rows.InsertAt(newRow, 0);
                zones.Rows.InsertAt(AllZone, 0);

                ddlZone.DataTextField = "FullName";
                ddlZone.DataValueField = "CODE";
                ddlZone.DataSource = zones;
                ddlZone.DataBind();
            }
        }
        BindCityCombo();
        BindBankCombo();
    }
    private void BindBankCombo()
    {

        using (var _connection = DAL.GetConnection())
        {
            string sqlQuery = $@"SELECT DISTINCT  b.BankName FROM `hr_employeebankdetails` b
   INNER JOIN hr_employeepersonaldetail he1 ON b.emp_no = he1.emp_no AND he1.generate_salary = 'Y'
   WHERE b.ToDate IS NULL AND he1.P_City_Code IN  ";

            if (string.IsNullOrEmpty(ddlCity.SelectedValue.ToString()) || ddlCity.SelectedValue.ToString() == "00")
            {
                if (ddlZone.SelectedValue.ToString() == "00")
                {
                    sqlQuery += $" (SELECT c.code FROM hr_city c ) ";
                }
                else
                {
                    sqlQuery += $" (SELECT c.code FROM hr_city c WHERE c.RZoneCode = '{ddlZone.SelectedValue.ToString()}')";
                }
                
            }
            else
            {
                sqlQuery += $"('{ddlCity.SelectedValue.ToString()}')";
            }
            DataTable bankList = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, sqlQuery);
            if (bankList != null)
            {
                //DataRow newRow = bankList.NewRow();
                //newRow[0] = "0";
                //newRow[1] = "Please Select";
                //bankList.Rows.InsertAt(newRow, 0);


                ddlBank.DataTextField = "BankName";
                ddlBank.DataValueField = "BankName";
                ddlBank.DataSource = bankList;
                ddlBank.DataBind();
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

            string sqlQuery = "";
            string empMode = ddlempmode.SelectedValue.Trim() == "01" ? " Not " : "";
            string deptIds = string.Empty;
            foreach (ListItem item in cbldepartments.Items)
            {
                if (item.Selected)
                {
                    deptIds += item.Value + ",";
                }
            }
            //if (ddlExport.SelectedValue != "1")
            //{

            sqlQuery = $@"SELECT
he.BranchCode,
IFNULL(he.AccountNo,'N/A')AccountNo,
ROUND(SUM(hsh.amount_bank)) Amount_Bank,
c.Fullname AS City,
hsh.emp_no AS Empcode,
GetRouteCodeWithName(hsh.emp_no) NAME,
p.`NIC_NO`,
hd.FullName  
FROM hr_salaryprocessed_hdr hsh
INNER JOIN hr_subdepartment hd
ON hsh.Dept = hd.`SDID`
INNER JOIN hr_employeebankdetails he
ON hsh.emp_no = he.emp_no AND he.toDate IS NULL
INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` =hsh.`Emp_No` AND p.`generate_salary`='Y'
INNER JOIN hr_city c ON c.`Code` = p.`P_CITY_CODE`
WHERE hsh.SalaryYEAR = @year AND hsh.SalaryMONTH = @month AND hsh.amount_bank > 0 AND p.IsExecutive = {(StateHelper.user_role == "023" ? "1" : "0")}
AND hsh.Payment_Mode='Bank' AND   he.`BankName` = @bankName ";
            if (ddlempmode.SelectedValue.Trim() != "00")
            {
                sqlQuery += $" AND {empMode} EXISTS(SELECT hrc.Emp_No FROM hr_employeeroutecode hrc WHERE hrc.Emp_No = hsh.EMP_NO)";
            }
            
           

                if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                {

                    sqlQuery += " AND c.RZoneCode   = '" + ddlZone.SelectedValue + "' ";
                }

                if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
                {
                    sqlQuery += "  AND c.`Code`= '" + ddlCity.SelectedValue.Trim() + "'";

                }
                else
                {
                    sqlQuery += "  AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                }

                if (!string.IsNullOrEmpty(deptIds.TrimEnd(',')))
                {
                    sqlQuery += $" and  FIND_IN_SET(hd.`SDID`,'{deptIds.TrimEnd(',')}')";
                }

                sqlQuery += " GROUP BY hsh.emp_no, he.AccountNo ORDER BY c.FullName, he.AccountNo";


             //  AND hd.city_id = @cityID   AND   

            /*}
            else
            //*** Excel Report Qry
            {
                sqlQuery = string.Format(@"SELECT
c.Fullname AS City,
  CONCAT('PK001',he.BranchCode) COMPANY_CODE,
  he.BranchCode Branch_code,
  IFNULL(he.AccountNo,'N/A')AccountNo,
    hsh.emp_no as empcode,
  SUM(hsh.amount_bank) Amount,
  'SALARY' DESCRIPTION 
FROM hr_salaryprocessed_hdr hsh
  INNER JOIN hr_department hd
    ON hsh.Dept = hd.Code
  INNER JOIN hr_employeebankdetails he
    ON hsh.emp_no = he.emp_no
  INNER JOIN hr_employeepersonaldetail he1
    ON hsh.emp_no = he1.emp_no and he1.generate_salary = 'Y' 
 INNER JOIN `hr_city` c ON c.code= hd.city_id
WHERE hsh.SalaryYEAR = @year AND hsh.SalaryMONTH = @month AND hsh.amount_bank > 0
AND hsh.Payment_Mode='Bank' AND {0} EXISTS(SELECT hrc.Emp_No FROM hr_employeeroutecode hrc WHERE hrc.Emp_No = hsh.EMP_NO)


AND hd.city_id = @cityID   AND FIND_IN_SET(hd.Code,@deptCode)  GROUP BY  hsh.emp_no, he.AccountNo ", ddlempmode.SelectedValue.Trim() == "00" ? " Not " : "");
            }*/

            List<MySqlParameter> _params = new List<MySqlParameter>();
           
          
            using (var con = DAL.GetConnection())
            {
                
                _params.Add(new MySqlParameter("@year", Year));
                _params.Add(new MySqlParameter("@month", Month));
                _params.Add(new MySqlParameter("@cityID", ddlCity.SelectedValue.Trim()));
                _params.Add(new MySqlParameter("@zoneID", ddlZone.SelectedValue.Trim()));
                _params.Add(new MySqlParameter("@bankName", ddlBank.SelectedItem.Text.Trim()));


                if (!string.IsNullOrEmpty(deptIds))
                {
                  
                      //  sqlQuery += " and FIND_IN_SET(hd.Code,@deptCode)";
                        _params.Add(new MySqlParameter("@deptCode", deptIds.TrimEnd(',')));
                }
              
             //   sqlQuery += " order by he.AccountNo";

                var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());


                if (ddlBank.SelectedValue.ToString() == "Bank Alfalah")
                {
                    DSReports.BAF_LetterDataTable baf = new DSReports.BAF_LetterDataTable();
                    for (int i = 0; i < 10; i++)
                    {
                        baf.Rows.Add("24234234223", "3453454534", "PKR", 600034, "Salary", "BAFL");
                    }

                    resultSet = baf;
                }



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
                       string RptName = ddlBank.SelectedValue.ToString() == "Bank Alfalah" ? "BankAlflah.rpt" : "empSalaryInBank.rpt";
                    
                        ReportsClass rptClass = new ReportsClass(
                        resultSet,
                        @"Rpts\"+ RptName,
                        "Salaries_In_Bank",
                        "Leopards Courier Service Pvt.Ltd",
                        (Export)ddlExport.SelectedIndex,
                        Response
                        );

                        rptClass.FormulaParameters.Add("salaryDate", new DateTime(Year, Month, 1).ToString("MMMM,yyyy"));
                        rptClass.CrystallParameters.Add("chequeNo", txtChequeNo.Text.Trim());
                        rptClass.FormulaParameters.Add("BankName", ddlBank.SelectedValue.ToString());//ViewState["BankName"]==null?string.Empty: ViewState["BankName"]);
                        rptClass.FormulaParameters.Add("BankAddress", ViewState["bankaddress"] == null ? string.Empty : ViewState["bankaddress"]);
                        criteria += (ddlZone.SelectedItem.Text.Trim()).ToNewLine();
                        criteria += (ddlCity.SelectedItem.Text.Trim()).ToNewLine();
                        rptClass.Criteria = criteria;
                        rptClass.PrintReport();
                    

                }
                else
                {
                    resultSet.Columns["FullName"].ColumnName = "Dept";
                    //LCS.ExportToExcel(resultSet,Response,"Salaries_in_Banks",Context,"","");
                    string fileName = string.Format("Salaries_in_Bank({2}_{1}_{0})",ddlYear.SelectedItem.Text,ddlMonth.SelectedItem.Text,ddlempmode.SelectedIndex == 0 ? "WOC" : "WC");
                    LCS.ExportToExcel(resultSet, Response, fileName, Context, "", "",100,12, fileName);


                    //ExcelExport exPort = new ExcelExport(
                    //    true,
                    //    fileName,
                    //    100,
                    //    12f,
                    //    14f,
                    //    false,
                    //    "",
                    //    "",
                    //    false
                    //    );
                    //exPort.AddSummary = true;

                    //exPort.ExportToHttpResponse(resultSet,Response,Context,fileName.GetCustomFileName());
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
   /* [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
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
    */
    protected void ddlCity_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlCity.SelectedValue != "00")
        {
            //var dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, "SELECT hs.bank_desc,hs.name,hs.address  FROM hr_salarybanks hs WHERE hs.city_id='"+ddlCity.SelectedValue+"'");
            //if (dt != null && dt.Rows.Count >0)
            //{
            //    ddlBank.SelectedValue = dt.Rows[0][0].ToString();
            //    ViewState["BankName"] = dt.Rows[0][1].ToString(); 
            //    ViewState["bankaddress"] = dt.Rows[0][2].ToString(); 
            //}
            //else
            //{
            //    ddlBank.SelectedValue = "0";
            //}
            BindBankCombo();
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
            ddlBank.SelectedValue = "0";
        }
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
    }

    protected void ddlZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindCityCombo();
        BindBankCombo();
    }
}