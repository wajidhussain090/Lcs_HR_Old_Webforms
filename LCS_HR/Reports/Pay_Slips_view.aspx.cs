using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.IO;
using System.Text;
using System.Xml.Serialization;
using AjaxControlToolkit;
using System.Web.Services;

public partial class SalaryTracking2: Page
{

    string page_id = "";
    protected void Page_PreInit(object sender,EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Pay Slips View";
        DataRow dr = LCS.checkrights("004","002","009"); page_id = "004002009";
        if(dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();

        }
        else
        {
            Response.Redirect("~/home.aspx",false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
    #region Common Function
    protected void message(string msg,bool error)
    {
        string color = "";
        if(error)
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
    protected void Page_Load(object sender,EventArgs e)
    {
        if(Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            pnlmessage.Visible = false;
            try
            {
                if(!IsPostBack)
                {

                    GetData();
                    departDiv.Visible = false;
                    buttonscheck();
                    bindCombo(ddldept);
                    dept_CheckedChanged(null,null);


                }

            }
            catch(ArgumentException ex)
            {

                message(ex.Message,true);
            }
            catch(MySqlException ex)
            {
                ErrorLogger.LogError(ex);
                message("Database Error",true);
            }
            catch(Exception ex)
            {
                ErrorLogger.LogError(ex);
                message("Unknown Error",true);
            }
        }
        else
        {
            string redirectPath = LCS.GetRedirectUrl("~/login.aspx",Request);
            Session.Abandon();
            Response.Redirect(redirectPath,true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }
    private void GetData()
    {
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth,StateHelper.workingdate.Month);
    }
    protected void btnsave_Click(object sender,EventArgs e)
    {
        try
        {
            ResetPage();
            using(var con = DAL.GetConnection())
            {
                if(dept.Checked)
                {
                    BindDepartGrid(con);
                }
                else
                {
                    BindEmpGrid(con,txtempcode.Text);
                }
            }
        }
        catch(ArgumentException ex)
        {
            message(ex.Message,true);
        }
        catch(MySqlException ex)
        {
            ErrorLogger.LogError(ex);
            message("Database Error",true);
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error",true);
        }

    }
    void BindEmpGrid(MySqlConnection con,string empNo)
    {

        StringBuilder sqlQuery = new StringBuilder();
        sqlQuery.Append(@"SELECT    s.SalaryYEAR,
  s.SalaryMONTH,
  s.Emp_No,
  GetEmpCode(s.emp_no) emp_code,
  concat(CONCAT(CONVERT(s.SalaryYear,char),CONVERT(s.Salarymonth,char),right(s.Emp_No,5)),' | ',ifnull(p.Emp_WalletNumber,'N/A')) voucherno,
  GetRouteCodeWithName(s.emp_no) NAME,
p.APPOINT_DATE,
ifnull(p.Emp_WalletNumber,'N/A') as WalletNumber,
  GetRoutCode(s.emp_no) route,
  Dept,
  CONCAT(d.FullName,' (',hc.FullName,')') fullname,
  SalaryProcessedDate,
  -- BasicSalary,
currentsalary As BasicSalary,
  WorkedDays,
  currentsalary,
  AbsentDays,
RAbsentDays,
  Absent_amt,
  OT_Amount,
  PT_Amount,
  extra_hours,
  extra_hours_amt,
  extra_days,
  extra_days_amt,
  extra_fuel,
  extra_fuel_amt,
  extra_amount,
`Extra_Amount_Taxable` ,
  Fuel_pday,
  Fuel_days,
  Fuel_Amount,
Fuel_Card_Usage,
  CommAmount,
  Allowances,
  deductions,
  Loan,
  loan_balance,
  Advance,
  Tax,
  GrossPay,
  Total_Deduction,
  NetPay,
  CashPayment,
  amount_bank,
  amount_cash,
payment_mode,
s.Comments,'DUPLICATE' status,
p.IsExecutive

FROM hr_salaryprocessed_hdr s INNER JOIN hr_employeepersonaldetail p ON s.Emp_No=p.EMP_NO
INNER JOIN hr_employeedepartmentdetails pd ON pd.`Emp_No` = p.`EMP_NO` -- AND pd.`ToDate` IS NULL
INNER JOIN hr_subdepartment d ON d.`SDID`=pd.`DeptCode` 
INNER JOIN hr_city hc ON hc.`Code`=p.`P_CITY_CODE`

where s.Salaryyear=@year and s.Salarymonth=@month");

        sqlQuery.Append(" and s.Emp_No=@Emp_No");


        sqlQuery.Append(@"  ORDER BY pd.`Created_Date`  DESC LIMIT 1 ;SELECT d.* FROM hr_salaryprocessed_dtl d INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=d.SalaryYear AND h.SalaryMonth=d.SalaryMonth AND h.Emp_No=d.emp_no WHERE h.SalaryYear =@year
AND h.SalaryMonth = @month AND  d.Description NOT IN ('COD','DLD','Domestic Cash','Domestic Credit','Local Cash','Local Credit','DomesticDelivery','Porter','INTL','Stickers-Domestic','Stickers-Local')");



        sqlQuery.Append(" and h.Emp_No=@Emp_No");

        sqlQuery.Append(@" ORDER BY d.emp_no, d.Type DESC;SELECT d.* FROM hr_salaryprocessed_dtl d INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=d.SalaryYear AND h.SalaryMonth=d.SalaryMonth AND h.Emp_No=d.emp_no WHERE h.SalaryYear =@year
AND h.SalaryMonth = @month AND d.type='A' AND LEFT(d.Description,9) <> 'Allowance' ");



        sqlQuery.Append(" and h.Emp_No=@Emp_No ");


        sqlQuery.Append(" ORDER BY d.emp_no, d.Type DESC;");
        List<MySqlParameter> _parameters = new List<MySqlParameter>();
        _parameters.Add(new MySqlParameter("@month",int.Parse(ddlMonth.SelectedValue)));
        _parameters.Add(new MySqlParameter("@year",int.Parse(ddlYear.SelectedValue)));

        _parameters.Add(new MySqlParameter("@emp_no",empNo));



        DataSet _fetchedData = DAL.ExecuteDataset(con, CommandType.Text,sqlQuery.ToString(),_parameters.ToArray());


        var cmd = con.CreateCommand();//DAL.GetConnection()
        cmd.Parameters.AddRange(_parameters.ToArray());
        cmd.CommandText = sqlQuery.ToString();
        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);

        _fetchedData.DataSetName = "EmployeeSalaries";
        _fetchedData.Tables[0].TableName = "SalaryHeaders";
        _fetchedData.Tables[1].TableName = "SalaryDetailsEarningsDeductions";
        _fetchedData.Tables[2].TableName = "SalaryDetailsCommissions";

        bool IsExecutiveEmp = false;
        if (_fetchedData.Tables["SalaryHeaders"] != null && _fetchedData.Tables["SalaryHeaders"].Rows.Count > 0)
        {
            IsExecutiveEmp = Convert.ToBoolean(_fetchedData.Tables["SalaryHeaders"].Rows[0]["IsExecutive"]);
            if (IsExecutiveEmp && StateHelper.user_role != "023")
            {
                _fetchedData.Tables["SalaryHeaders"].Rows.Clear();
                _fetchedData.Tables["SalaryDetailsEarningsDeductions"].Rows.Clear();
                _fetchedData.Tables["SalaryDetailsCommissions"].Rows.Clear();
            }
           else if (!IsExecutiveEmp && StateHelper.user_role == "023")
            {
                _fetchedData.Tables["SalaryHeaders"].Rows.Clear();
                _fetchedData.Tables["SalaryDetailsEarningsDeductions"].Rows.Clear();
                _fetchedData.Tables["SalaryDetailsCommissions"].Rows.Clear();
            }
        }


        _fetchedData.Tables["SalaryHeaders"].PrimaryKey=new DataColumn[]{_fetchedData.Tables[0].Columns["emp_no"]};
        _fetchedData.Tables["SalaryHeaders"].ChildRelations.Add(
            new DataColumn[]{ _fetchedData.Tables["SalaryHeaders"].Columns["emp_no"]},
            new DataColumn[]{ _fetchedData.Tables["SalaryDetailsEarningsDeductions"].Columns["emp_no"]}
            );

        _fetchedData.Tables["SalaryHeaders"].ChildRelations.Add(
            new DataColumn[]{ _fetchedData.Tables["SalaryHeaders"].Columns["emp_no"]},
            new DataColumn[]{ _fetchedData.Tables["SalaryDetailsCommissions"].Columns["emp_no"]}
            );
        
        
        //_fetchedData.Tables["SalaryDetailsEarningsDeductions"].PrimaryKey=new DataColumn[]{
        //    _fetchedData.Tables["SalaryDetailsEarningsDeductions"].Columns["emp_no"],
        //    _fetchedData.Tables["SalaryDetailsEarningsDeductions"].Columns["year"],
        //    _fetchedData.Tables["SalaryDetailsEarningsDeductions"].Columns["month"],
        //    _fetchedData.Tables["SalaryDetailsEarningsDeductions"].Columns["deduction_Type"],
        //    _fetchedData.Tables["SalaryDetailsEarningsDeductions"].Columns["type"],
        //    _fetchedData.Tables["SalaryDetailsEarningsDeductions"].Columns["description"]

        //};

         _fetchedData.Tables["SalaryDetailsCommissions"].PrimaryKey=new DataColumn[]{
            _fetchedData.Tables["SalaryDetailsCommissions"].Columns["emp_no"],
            _fetchedData.Tables["SalaryDetailsCommissions"].Columns["Salaryyear"],
            _fetchedData.Tables["SalaryDetailsCommissions"].Columns["Salarymonth"],
            _fetchedData.Tables["SalaryDetailsCommissions"].Columns["type"],            
            _fetchedData.Tables["SalaryDetailsCommissions"].Columns["description"]

           
        };
        
       //  _fetchedData.WriteXml(Server.MapPath("emp.xml"));
      //  _fetchedData.WriteXmlSchema(Server.MapPath("empSchema.xml"));

        XmlSerializer serializer = new XmlSerializer(typeof(EmployeeSalaries));

        EmployeeSalaries empSalary = null;


        using(MemoryStream _stream = new MemoryStream())
        {
            _fetchedData.WriteXml(_stream);
            _stream.Position = 0;
            empSalary = (EmployeeSalaries)serializer.Deserialize(_stream);
        }

        DataTable dtEarnings = new DataTable("Earnings");
        dtEarnings.Columns.Add("Name",typeof(object));
        dtEarnings.Columns.Add("Value",typeof(object));


        DataTable dtDeductions = new DataTable("Deductions");
        dtDeductions.Columns.Add("Name",typeof(object));
        dtDeductions.Columns.Add("Value",typeof(object));




        if(empSalary != null)
        {

            if(empSalary.SalaryHeaders != null)
            {
                if(empSalary.SalaryHeaders.Count() == 1)
                {
                    tblSalary.Visible = true;
                    var sal = empSalary.SalaryHeaders[0];

                    if(sal.fullname.Contains("courier"))
                    {
                        lblCharges.InnerText = "Charges Of";
                    }
                    else
                    {
                        lblCharges.InnerText = "Salary Of";
                    }
                    dtEarnings.Rows.Add(sal.fullname.Contains("courier") ? "Delivery Charges" : "Basic Salary",(object)sal.BasicSalary);
                    dtEarnings.Rows.Add("Extra Days", string.Format("{0} ({1})", (object)sal.extra_days, sal.extra_days_amt));
                    dtEarnings.Rows.Add("Extra Hours", string.Format("{0} ({1})", (object)sal.extra_hours, sal.extra_hours_amt));//(object)sal.extra_hours);
                    dtEarnings.Rows.Add("Extra Fuel", string.Format("{0} ({1})", (object)sal.extra_fuel, sal.extra_fuel_amt));//(object)sal.extra_fuel_amt);
                    dtEarnings.Rows.Add("Extra Amount",(object)sal.extra_amount);
                    dtEarnings.Rows.Add("Taxable Extra Amount",(object)sal.Extra_Amount_Taxable);

                  
                       DataTable dtFMode = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, "SELECT Fuel_Mode FROM `hr_employeefueldetails` WHERE Emp_no = '"+ empNo + "' AND ToDate IS NULL;");

                    bool IsShowDays = dtFMode != null && dtFMode.Rows.Count > 0 ? dtFMode.Rows[0][0].ToString() == "PD" ? true : false : false;



                    dtEarnings.Rows.Add(IsShowDays? "Fuel Per Day": "Fuel", sal.Fuel_Amount > 0 && IsShowDays ? (object)(string.Format("({0} Days) {1}",sal.Fuel_days,sal.Fuel_Amount)) : (object)sal.Fuel_Amount);
                    dtEarnings.Rows.Add("Commission",(object)sal.CommAmount);
                    dtEarnings.Rows.Add("Allowance",(object)sal.Allowances);
                    dtEarnings.Rows.Add("Part Time",(object)sal.PT_Amount);
                    dtEarnings.Rows.Add("Cash Payment",(object)sal.CashPayment);


                    grdEarnings.DataSource = dtEarnings;
                    grdEarnings.DataBind();
                    grdEarnings.FooterRow.Cells[0].Text = "Gross Earnings";
                    grdEarnings.FooterRow.Cells[0].Font.Bold = true;
                    grdEarnings.FooterRow.Cells[0].Font.Size = FontUnit.Medium;

                    grdEarnings.FooterRow.Cells[1].Font.Bold = true;
                    grdEarnings.FooterRow.Cells[1].Font.Size = FontUnit.Medium;


                    var grossEarningsAmount = (sal.currentsalary
                        + sal.extra_hours_amt
                        + sal.extra_days_amt
                        + sal.extra_fuel_amt
                         + sal.Fuel_Amount + sal.CommAmount
                         + sal.Allowances + sal.PT_Amount 
                         + sal.extra_amount
                         + sal.Extra_Amount_Taxable);
                    grdEarnings.FooterRow.Cells[1].Text =
                        grossEarningsAmount.ToString().ToCurrencyString();
                    ;

                    dtDeductions.Rows.Add("Absents/Rule Absents",sal.Absent_amt > 0 ? (string.Format("({0}+{1} Days) {2}",sal.AbsentDays,sal.RAbsentDays,sal.Absent_amt)) : (object)sal.Absent_amt);
                    //dtDeductions.Rows.Add("Loan",sal.Loan);
                    dtDeductions.Rows.Add("Loan", string.Format("{0} ({1})", (object)sal.Loan, "Rem-Bal "+sal.loan_balance));
                    dtDeductions.Rows.Add("Advance",sal.Advance);
                    dtDeductions.Rows.Add("Tax",sal.Tax);
                    dtDeductions.Rows.Add("Fuel Card Usage ", sal.Fuel_Card_Usage);
                    dtDeductions.Rows.Add("Other Deductions",sal.deductions);

                    grdDeductions.DataSource = dtDeductions;
                    grdDeductions.DataBind();

                    grdDeductions.FooterRow.Cells[0].Text = "Gross Deductions";
                    grdDeductions.FooterRow.Cells[0].Font.Bold = true;
                    grdDeductions.FooterRow.Cells[0].Font.Size = FontUnit.Medium;



                    var grossDeductionAmount = (sal.Absent_amt + sal.Loan + sal.Advance
                        + sal.deductions + sal.Tax+sal.Fuel_Card_Usage);
                    grdDeductions.FooterRow.Cells[1].Text =

                        grossDeductionAmount.ToString().ToCurrencyString();

                    grdDeductions.FooterRow.Cells[1].Font.Bold = true;
                    grdDeductions.FooterRow.Cells[1].Font.Size = FontUnit.Medium;


                    lblName.Text = sal.NAME;
                    lblEmpNo.Text = sal.Emp_No;
                    lblDepartment.Text = sal.fullname;
                    //lblChargesOF.Text = sal.SalaryMONTH.ToString();
                    lblChargesOF.Text = System.Globalization.DateTimeFormatInfo.CurrentInfo.GetAbbreviatedMonthName(Convert.ToInt32(sal.SalaryMONTH));

                    lblAppointDate.Text = sal.APPOINT_DATE.ToString("dd/MM/yyyy");
                    lblVoucherNo.Text = sal.voucherno;
                   // lblWalletNumber.Text = sal.WalletNumber;
                    lblBankCheque.Text = sal.amount_bank.ToString().ToCurrencyString();
                    lblNetPayableInWords.Text = "";
                    lblCashAmount.Text = sal.amount_cash.ToString().ToCurrencyString();

                    /* 
                     Round({@gross_earnings}-{@gross_deductions}) 
                     */
                    lblNetPayable.Text = ((grossEarningsAmount - grossDeductionAmount))
                        .ToString().ToCurrencyString();
                    lblNetPayableInWords.Text =
                        string.Format("{0} Only",LCS.NumberToWords(
                       long.Parse(Math.Round((grossEarningsAmount - grossDeductionAmount)).ToString()))).ToTitleCase();

                    if(empSalary.SalaryDetailsEarningsDeductions != null)
                    {
                        if(empSalary.SalaryDetailsEarningsDeductions.Count() > 0)
                        {
                            DataTable dtAd = new DataTable();
                            dtAd.Columns.Add("Name",typeof(object));
                            dtAd.Columns.Add("Earning",typeof(object));
                            dtAd.Columns.Add("Deduction",typeof(object));
                            var adDeductions = empSalary.SalaryDetailsEarningsDeductions;

                            foreach(var ad in adDeductions)
                            {
                                dtAd.Rows.Add(ad.Description,ad.type == "A"|| ad.type == "E" ? (object)ad.Amount.ToString().ToCurrencyString() : (object)0,ad.type == "D" ? (object)ad.Amount.ToString().ToCurrencyString() : (object)0);
                            }
                            grdAllownceDeductioin.DataSource = dtAd;
                            grdAllownceDeductioin.DataBind();


                            grdAllownceDeductioin.FooterRow.Cells[1].Text = adDeductions.Where(a => a.type == "A" ||   a.type == "E").Sum(a => a.Amount).ToString().ToCurrencyString();
                            grdAllownceDeductioin.FooterRow.Cells[1].Font.Bold = true;
                            grdAllownceDeductioin.FooterRow.Cells[1].Font.Size = FontUnit.Medium;

                            grdAllownceDeductioin.FooterRow.Cells[2].Text = adDeductions.Where(a => a.type == "D").Sum(a => a.Amount).ToString().ToCurrencyString(); ;
                            grdAllownceDeductioin.FooterRow.Cells[2].Font.Bold = true;
                            grdAllownceDeductioin.FooterRow.Cells[2].Font.Size = FontUnit.Medium;




                        }
                        else
                        {
                            grdAllownceDeductioin.DataSource = null;
                            grdAllownceDeductioin.DataBind();
                        }
                    }
                    if(empSalary.SalaryDetailsCommissions != null)
                    {

                        if(empSalary.SalaryDetailsCommissions.Count() > 0)
                        {
                            DataTable dtAd = new DataTable();
                            dtAd.Columns.Add("Name",typeof(object));
                            dtAd.Columns.Add("Value",typeof(object));

                            var adCommissions = empSalary.SalaryDetailsCommissions;

                            foreach(var ad in adCommissions)
                            {
                                dtAd.Rows.Add(ad.Description,ad.Amount.ToString().ToCurrencyString());
                            }
                            grdCommissions.DataSource = dtAd;
                            grdCommissions.DataBind();


                            grdCommissions.FooterRow.Cells[0].Text = "Total";
                            grdCommissions.FooterRow.Cells[0].Font.Bold = true;
                            grdCommissions.FooterRow.Cells[0].Font.Size = FontUnit.Medium;

                            grdCommissions.FooterRow.Cells[1].Text = adCommissions.Sum(a => a.Amount).ToString().ToCurrencyString();
                            grdCommissions.FooterRow.Cells[1].Font.Bold = true;
                            grdCommissions.FooterRow.Cells[1].Font.Size = FontUnit.Medium;



                        }
                        else
                        {
                            grdCommissions.DataSource = null;
                            grdCommissions.DataBind();
                        }
                    }

                }
                else
                {
                    message("No records found",true);
                }

                grdDeductions.Height = grdEarnings.Height;

            }
            else
            {
                tblSalary.Visible = false;
                message("No records found",true);
            }
        }
        else
        {
            tblSalary.Visible = false;
            message("No records found",true);
        }
    }
    private void BindDepartGrid(MySqlConnection _connection)
    {
        string sqlQuery = @"
SELECT perDet.EMP_NO,perDet.NAME,perDet.F_NAME 
FROM hr_employeepersonaldetail perDet
INNER JOIN `hr_employeedepartmentdetails` dp ON dp.`Emp_No` = perDet.`EMP_NO` and dp.ToDate is Null
inner join  hr_subdepartment sd on sd.sdid=dp.`DeptCode` 
WHERE perDet.`LEFT_DATE` IS NULL AND dp.`DeptCode`= @deptID and perDet.`P_CITY_CODE`=@cityID;";
        int year = int.Parse(ddlYear.SelectedItem.Text);
        int month = int.Parse(ddlMonth.SelectedItem.Value);

        List<MySqlParameter> _list = new List<MySqlParameter>(){
        new MySqlParameter("@toDate",new DateTime(year,month,DateTime.DaysInMonth(year,month))),
        new MySqlParameter("@deptID",ddldept.SelectedValue.Trim())   ,
           new MySqlParameter("@cityID",ddlCity.SelectedValue.Trim()) 

        };

        var resultSet = DAL.ExecuteDataTable(_connection,CommandType.Text,sqlQuery,_list.ToArray());
        if(resultSet != null)
        {
            if(resultSet.Rows.Count > 0)
            {
                grdDepart.DataSource = resultSet;
                grdDepart.DataBind();
                departDiv.Visible = true;

            }
            else
            {
                ResetPage();
            }
        }
        else
        {
            ResetPage();
        }
    }
    private void ResetPage()
    {
        lblName.Text = "";
        lblDepartment.Text = "";
        lblAppointDate.Text = "";
        lblEmpNo.Text = "";
        lblChargesOF.Text = "";
        lblVoucherNo.Text = "";
        //lblWalletNumber.Text = "";

        lblNetPayable.Text = "";
        lblNetPayableInWords.Text = "";
        lblBankCheque.Text = "";
        lblCashAmount.Text = "";

        lblCharges.InnerText = "";

        RebindGrids();
        grdDepart.DataSource = null;
        grdDepart.DataBind();

        departDiv.Visible = false;
        tblSalary.Visible = false;


    }
    private void RebindGrids()
    {
        grdAllownceDeductioin.DataSource = null;
        grdAllownceDeductioin.DataBind();

        grdCommissions.DataSource = null;
        grdCommissions.DataBind();

        grdDeductions.DataSource = null;
        grdDeductions.DataBind();

        grdEarnings.DataSource = null;
        grdEarnings.DataBind();


    }
    protected void btnreset_Click(object sender,EventArgs e)
    {
        Response.Redirect(Request.RawUrl);

    }
    public void bindCombo(DropDownList ddl)
    {
        ddl.Items.Clear();
        DataTable dt = null;
        if(ddl.ID == ddldept.ID)
        {

            dt = LCS.GetDepartments(DAL.GetConnection(),true);
        }

        ddl.DataSource = dt;
        ddl.DataTextField = dt.Columns[1].ToString();
        ddl.DataValueField = dt.Columns[0].ToString();
        ddl.DataBind();
    }
    protected void dept_CheckedChanged(object sender,EventArgs e)
    {
        lblvouchertype.InnerText = "Department";
        btnUpload.Text = "View Pay Slips";
       // ddldept.SelectedValue = "00";
        ddldept.Visible = true;
        txtempdesc.Visible = false;
        txtempcode.Visible = false;
        rfvdept.Enabled = true;
        rfvemp.Enabled = false;
        pDeparLabel.Visible = true;
        ddlpdept.Visible = true;
        DivLabel.Visible = true;
        ddlBU.Visible = true;
        CityLabel.Visible = true;
        ddlCity.Visible = true;

        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtempdesc.Enabled = StateHelper.user_role == "021" ? false : true;

    }
    protected void emp_CheckedChanged(object sender,EventArgs e)
    {
        btnUpload.Text = "View Pay Slip";
        lblvouchertype.InnerText = "Employee";
        txtempdesc.Text = "";
        txtempcode.Text = "";
        ddldept.Visible = false;
        txtempdesc.Visible = true;
        txtempcode.Visible = true;
        rfvdept.Enabled = false;
        pDeparLabel.Visible = false;
        ddlpdept.Visible = false;
        DivLabel.Visible = false;
        ddlBU.Visible = false;
        CityLabel.Visible = false;
        ddlCity.Visible = false;

        rfvemp.Enabled = true;
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtempdesc.Enabled = StateHelper.user_role == "021" ? false : true;
        ResetPage();
    }
    protected void txtempdesc_TextChanged(object sender,EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtempdesc.Text.Trim());
            if(result != null)
            {
                if(result.Length == 2)
                {


                    if(result[0].Split('~').Count() == 2)
                    {
                        if(LCS.CheckEmployeeExistenceInactive(result[0].Split('~')[1],result[1]))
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
    protected void ddlYear_SelectedIndexChanged(object sender,EventArgs e)
    {
        if(int.Parse(ddlYear.SelectedValue.Trim()) < StateHelper.workingdate.Year)
        {
            LCS.BindMonthDropDown(ddlMonth);
        }
        else
        {
            LCS.BindMonthDropDown(ddlMonth,StateHelper.workingdate.Month);
        }
    }
    protected void lblEmpNo_Click(object sender,EventArgs e)
    {
        try
        {
            RebindGrids();
            LinkButton empLnk = (LinkButton)sender;
            using(var con = DAL.GetConnection())
            {
                BindEmpGrid(con,empLnk.Text.Trim());
            }

        }
        catch(ArgumentException ex)
        {
            message(ex.Message,true);
        }
        catch(MySqlException ex)
        {
            ErrorLogger.LogError(ex);
            message("Database Error",true);
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error",true);
        }
    }

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues)
    {

        List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var zoneCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city c
INNER JOIN `lcs_user_location` ul ON ul.`city_code`=c.`Code`
                       where  ul.`userid` = '{0}' ;",  StateHelper.userid));
            while (reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }
        return _cities.ToArray();

    }

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetBU()
    {

        List<CascadingDropDownNameValue> _bussinessUnit = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT bu.`BUID`,bu.`Name` FROM `lcs_setup`.`BusinessUnit` bu WHERE bu.`IsDeleted` =0 ORDER BY bu.`SOrder` ASC;"));
            while (reader.Read())
            {
                _bussinessUnit.Add(new CascadingDropDownNameValue(reader["Name"].ToString(), reader["BUID"].ToString()));
            }
        }


        return _bussinessUnit.ToArray();

    }

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetDepartments(string knownCategoryValues)
    {

        List<CascadingDropDownNameValue> _departmentsList = new List<CascadingDropDownNameValue>();
        var bUnit = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        string sqlQuery = $@"SELECT pd.`PDID`,pd.`PDName` FROM `hr_parentdepartment` pd
WHERE pd.`CompanyId` = 1 AND pd.`BUID` = {bUnit["BUnit"]} AND pd.`IsDeleted` =0
ORDER BY pd.`PDName` ASC";

        using (var con = DAL.GetConnection())
        {

            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery);
            while (reader.Read())
            {
                _departmentsList.Add(new CascadingDropDownNameValue(reader["PDName"].ToString(), reader["PDID"].ToString()));

            }
        }


        return _departmentsList.ToArray();

    }

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetSubDepartments(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _SubdepartmentsList = new List<CascadingDropDownNameValue>();
        string sqlQuery = @"SELECT sd.`SDID`,sd.`FullName` AS SubDept FROM `hr_subdepartment` sd WHERE sd.`ParentID` = @pDeptID AND sd.`IsDeleted` =0 ORDER BY sd.`FullName`;";
        var PDID = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@pDeptID", PDID["Department"]));
            while (reader.Read())
            {
                _SubdepartmentsList.Add(new CascadingDropDownNameValue(reader["SubDept"].ToString(), reader["SDID"].ToString()));

            }
        }


        return _SubdepartmentsList.ToArray();

    }
}





/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "",IsNullable = false)]
public partial class EmployeeSalaries
{

    private EmployeeSalariesSalaryHeaders[] salaryHeadersField;

    private EmployeeSalariesSalaryDetailsEarningsDeductions[] salaryDetailsEarningsDeductionsField;

    private EmployeeSalariesSalaryDetailsCommissions[] salaryDetailsCommissionsField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SalaryHeaders")]
    public EmployeeSalariesSalaryHeaders[] SalaryHeaders
    {
        get
        {
            return this.salaryHeadersField;
        }
        set
        {
            this.salaryHeadersField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SalaryDetailsEarningsDeductions")]
    public EmployeeSalariesSalaryDetailsEarningsDeductions[] SalaryDetailsEarningsDeductions
    {
        get
        {
            return this.salaryDetailsEarningsDeductionsField;
        }
        set
        {
            this.salaryDetailsEarningsDeductionsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SalaryDetailsCommissions")]
    public EmployeeSalariesSalaryDetailsCommissions[] SalaryDetailsCommissions
    {
        get
        {
            return this.salaryDetailsCommissionsField;
        }
        set
        {
            this.salaryDetailsCommissionsField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class EmployeeSalariesSalaryHeaders
{

    private ushort yEARField;

    private byte mONTHField;

    private string emp_NoField;

    private string emp_codeField;

    private string vouchernoField;

    private string nAMEField;
    private DateTime APPOINT_DATEField;

    private string Emp_WalletNumber;

    private string routeField;

    private string deptField;

    private string fullnameField;

    private System.DateTime salaryProcessedDateField;

    private decimal basicSalaryField;

    private byte workedDaysField;

    private decimal currentsalaryField;

    private byte absentDaysField;

    private byte rAbsentDaysField;

    private decimal absent_amtField;

    private decimal oT_AmountField;

    private decimal pT_AmountField;

    private decimal extra_hoursField;

    private decimal extra_hours_amtField;

    private decimal extra_daysField;

    private decimal extra_days_amtField;

    private decimal extra_fuelField;

    private decimal extra_fuel_amtField;

    private decimal extra_amountField;

    private decimal Extra_Amount_TaxableField;

    private decimal fuel_pdayField;

    private byte fuel_daysField;

    private decimal fuel_AmountField;

    private decimal commAmountField;

    private decimal allowancesField;

    private decimal deductionsField;

    private decimal loanField;

    private decimal loan_balanceField;

    private decimal advanceField;

    private decimal taxField;
    private decimal fuelCard;

    private decimal grossPayField;

    private decimal total_DeductionField;

    private decimal netPayField;

    private decimal cashPaymentField;

    private decimal amount_bankField;

    private decimal amount_cashField;

    private string payment_modeField;

    private string commentsField;

    private string statusField;

    /// <remarks/>
    public ushort YEAR
    {
        get
        {
            return this.yEARField;
        }
        set
        {
            this.yEARField = value;
        }
    }

    /// <remarks/>
    public byte SalaryMONTH
    {
        get
        {
            return this.mONTHField;
        }
        set
        {
            this.mONTHField = value;
        }
    }

    /// <remarks/>
    public string Emp_No
    {
        get
        {
            return this.emp_NoField;
        }
        set
        {
            this.emp_NoField = value;
        }
    }

    /// <remarks/>
    public string emp_code
    {
        get
        {
            return this.emp_codeField;
        }
        set
        {
            this.emp_codeField = value;
        }
    }

    /// <remarks/>
    public string voucherno
    {
        get
        {
            return this.vouchernoField;
        }
        set
        {
            this.vouchernoField = value;
        }
    }
    public string WalletNumber
    {
        get
        {
            return this.Emp_WalletNumber;
        }
        set
        {
            this.Emp_WalletNumber = value;
        }
    }

    /// <remarks/>
    public string NAME
    {
        get
        {
            return this.nAMEField;
        }
        set
        {
            this.nAMEField = value;
        }
    }


    public DateTime APPOINT_DATE
    {
        get
        {
            return APPOINT_DATEField;
        }
        set
        {
            APPOINT_DATEField = value;
        }
    }


    /// <remarks/>
    public string route
    {
        get
        {
            return this.routeField;
        }
        set
        {
            this.routeField = value;
        }
    }

    /// <remarks/>
    public string Dept
    {
        get
        {
            return this.deptField;
        }
        set
        {
            this.deptField = value;
        }
    }

    /// <remarks/>
    public string fullname
    {
        get
        {
            return this.fullnameField;
        }
        set
        {
            this.fullnameField = value;
        }
    }

    /// <remarks/>
    public System.DateTime SalaryProcessedDate
    {
        get
        {
            return this.salaryProcessedDateField;
        }
        set
        {
            this.salaryProcessedDateField = value;
        }
    }

    /// <remarks/>
    public decimal BasicSalary
    {
        get
        {
            return this.basicSalaryField;
        }
        set
        {
            this.basicSalaryField = value;
        }
    }

    /// <remarks/>
    public byte WorkedDays
    {
        get
        {
            return this.workedDaysField;
        }
        set
        {
            this.workedDaysField = value;
        }
    }

    /// <remarks/>
    public decimal currentsalary
    {
        get
        {
            return this.currentsalaryField;
        }
        set
        {
            this.currentsalaryField = value;
        }
    }

    /// <remarks/>
    public byte AbsentDays
    {
        get
        {
            return this.absentDaysField;
        }
        set
        {
            this.absentDaysField = value;
        }
    }

    /// <remarks/>
    public byte RAbsentDays
    {
        get
        {
            return this.rAbsentDaysField;
        }
        set
        {
            this.rAbsentDaysField = value;
        }
    }

    /// <remarks/>
    public decimal Absent_amt
    {
        get
        {
            return this.absent_amtField;
        }
        set
        {
            this.absent_amtField = value;
        }
    }

    /// <remarks/>
    public decimal OT_Amount
    {
        get
        {
            return this.oT_AmountField;
        }
        set
        {
            this.oT_AmountField = value;
        }
    }

    /// <remarks/>
    public decimal PT_Amount
    {
        get
        {
            return this.pT_AmountField;
        }
        set
        {
            this.pT_AmountField = value;
        }
    }

    /// <remarks/>
    public decimal extra_hours
    {
        get
        {
            return this.extra_hoursField;
        }
        set
        {
            this.extra_hoursField = value;
        }
    }

    /// <remarks/>
    public decimal extra_hours_amt
    {
        get
        {
            return this.extra_hours_amtField;
        }
        set
        {
            this.extra_hours_amtField = value;
        }
    }

    /// <remarks/>
    public decimal extra_days
    {
        get
        {
            return this.extra_daysField;
        }
        set
        {
            this.extra_daysField = value;
        }
    }

    /// <remarks/>
    public decimal extra_days_amt
    {
        get
        {
            return this.extra_days_amtField;
        }
        set
        {
            this.extra_days_amtField = value;
        }
    }

    /// <remarks/>
    public decimal extra_fuel
    {
        get
        {
            return this.extra_fuelField;
        }
        set
        {
            this.extra_fuelField = value;
        }
    }

    /// <remarks/>
    public decimal extra_fuel_amt
    {
        get
        {
            return this.extra_fuel_amtField;
        }
        set
        {
            this.extra_fuel_amtField = value;
        }
    }

    /// <remarks/>
    public decimal extra_amount
    {
        get
        {
            return this.extra_amountField;
        }
        set
        {
            this.extra_amountField = value;
        }
    }
    public decimal Extra_Amount_Taxable
    {
        get
        {
            return this.Extra_Amount_TaxableField;
        }
        set
        {
            this.Extra_Amount_TaxableField = value;
        }
    }
    /// <remarks/>
    public decimal Fuel_pday
    {
        get
        {
            return this.fuel_pdayField;
        }
        set
        {
            this.fuel_pdayField = value;
        }
    }

    /// <remarks/>
    public byte Fuel_days
    {
        get
        {
            return this.fuel_daysField;
        }
        set
        {
            this.fuel_daysField = value;
        }
    }

    /// <remarks/>
    public decimal Fuel_Amount
    {
        get
        {
            return this.fuel_AmountField;
        }
        set
        {
            this.fuel_AmountField = value;
        }
    }

    /// <remarks/>
    public decimal CommAmount
    {
        get
        {
            return this.commAmountField;
        }
        set
        {
            this.commAmountField = value;
        }
    }

    /// <remarks/>
    public decimal Allowances
    {
        get
        {
            return this.allowancesField;
        }
        set
        {
            this.allowancesField = value;
        }
    }

    /// <remarks/>
    public decimal deductions
    {
        get
        {
            return this.deductionsField;
        }
        set
        {
            this.deductionsField = value;
        }
    }

    /// <remarks/>
    public decimal Loan
    {
        get
        {
            return this.loanField;
        }
        set
        {
            this.loanField = value;
        }
    }

    /// <remarks/>
    public decimal loan_balance
    {
        get
        {
            return this.loan_balanceField;
        }
        set
        {
            this.loan_balanceField = value;
        }
    }

    /// <remarks/>
    public decimal Advance
    {
        get
        {
            return this.advanceField;
        }
        set
        {
            this.advanceField = value;
        }
    }

    /// <remarks/>
    public decimal Tax
    {
        get
        {
            return this.taxField;
        }
        set
        {
            this.taxField = value;
        }
    }
    public decimal Fuel_Card_Usage
    {
        get
        {
            return this.fuelCard;
        }
        set
        {
            this.fuelCard = value;
        }
    }
    /// <remarks/>
    public decimal GrossPay
    {
        get
        {
            return this.grossPayField;
        }
        set
        {
            this.grossPayField = value;
        }
    }

    /// <remarks/>
    public decimal Total_Deduction
    {
        get
        {
            return this.total_DeductionField;
        }
        set
        {
            this.total_DeductionField = value;
        }
    }

    /// <remarks/>
    public decimal NetPay
    {
        get
        {
            return this.netPayField;
        }
        set
        {
            this.netPayField = value;
        }
    }

    /// <remarks/>
    public decimal CashPayment
    {
        get
        {
            return this.cashPaymentField;
        }
        set
        {
            this.cashPaymentField = value;
        }
    }

    /// <remarks/>
    public decimal amount_bank
    {
        get
        {
            return this.amount_bankField;
        }
        set
        {
            this.amount_bankField = value;
        }
    }

    /// <remarks/>
    public decimal amount_cash
    {
        get
        {
            return this.amount_cashField;
        }
        set
        {
            this.amount_cashField = value;
        }
    }

    /// <remarks/>
    public string payment_mode
    {
        get
        {
            return this.payment_modeField;
        }
        set
        {
            this.payment_modeField = value;
        }
    }

    /// <remarks/>
    public string Comments
    {
        get
        {
            return this.commentsField;
        }
        set
        {
            this.commentsField = value;
        }
    }

    /// <remarks/>
    public string status
    {
        get
        {
            return this.statusField;
        }
        set
        {
            this.statusField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class EmployeeSalariesSalaryDetailsEarningsDeductions
{

    private ushort yearField;

    private byte monthField;

    private string emp_noField;

    private string descriptionField;

    private decimal amountField;

    private string deduction_TypeField;

    private string typeField;

    /// <remarks/>
    public ushort Year
    {
        get
        {
            return this.yearField;
        }
        set
        {
            this.yearField = value;
        }
    }

    /// <remarks/>
    public byte Month
    {
        get
        {
            return this.monthField;
        }
        set
        {
            this.monthField = value;
        }
    }

    /// <remarks/>
    public string emp_no
    {
        get
        {
            return this.emp_noField;
        }
        set
        {
            this.emp_noField = value;
        }
    }

    /// <remarks/>
    public string Description
    {
        get
        {
            return this.descriptionField;
        }
        set
        {
            this.descriptionField = value;
        }
    }

    /// <remarks/>
    public decimal Amount
    {
        get
        {
            return this.amountField;
        }
        set
        {
            this.amountField = value;
        }
    }

    /// <remarks/>
    public string Deduction_Type
    {
        get
        {
            return this.deduction_TypeField;
        }
        set
        {
            this.deduction_TypeField = value;
        }
    }

    /// <remarks/>
    public string type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class EmployeeSalariesSalaryDetailsCommissions
{

    private ushort yearField;

    private byte monthField;

    private string emp_noField;

    private string descriptionField;

    private decimal amountField;

    private string typeField;

    /// <remarks/>
    public ushort Year
    {
        get
        {
            return this.yearField;
        }
        set
        {
            this.yearField = value;
        }
    }

    /// <remarks/>
    public byte Month
    {
        get
        {
            return this.monthField;
        }
        set
        {
            this.monthField = value;
        }
    }

    /// <remarks/>
    public string emp_no
    {
        get
        {
            return this.emp_noField;
        }
        set
        {
            this.emp_noField = value;
        }
    }

    /// <remarks/>
    public string Description
    {
        get
        {
            return this.descriptionField;
        }
        set
        {
            this.descriptionField = value;
        }
    }

    /// <remarks/>
    public decimal Amount
    {
        get
        {
            return this.amountField;
        }
        set
        {
            this.amountField = value;
        }
    }

    /// <remarks/>
    public string type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }
}






