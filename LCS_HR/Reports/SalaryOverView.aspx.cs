using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Globalization;
using System.Text;
using System.Web.Services;
using AjaxControlToolkit;
using Telerik.Web.UI;




public partial class SalaryOverView : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Salary Overview Report";


        DataRow dr = LCS.checkrights("004", "001", "011"); page_id = "004001011";
        if(dr != null)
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
        btnupdate.Enabled = true;
        btndelete.Enabled = false;
        if (StateHelper.Insert == "1")
        {
            btnUpload.Enabled = true;
        }
        if (StateHelper.Update == "1")
        {
            btnupdate.Enabled = true;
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

    public void manager_AjaxRequest(object sender, AjaxRequestEventArgs e)
    {
        ViewState["status"] = "";
        ViewState["Code"] = "";
        string[] seriesName = e.Argument.Split('|');
        var level = seriesName[0].ToString();
        var code = seriesName[1].Split('(').GetValue(1).ToString().Split(')').GetValue(0).ToString();

        if (level == "CityWise")
        {
            dropDownCity.ClearSelection();
            dropDownCity.Items.Clear();
            dropDownCity.Items.Add(new ListItem("MY Department", code));
            dropDownCity.DataBind();
            cddDdlCity.SelectedValue = code;
            ViewState["status"] = "CityWise";
            ViewState["Code"] = code;
        }
        else if (level == "DepartmentWise")
        {
            ddlDepartments.ClearSelection();
            ddlDepartments.Items.Clear();
            ddlDepartments.Items.Add(new ListItem("MY Department", code));
            ddlDepartments.DataBind();
            cddDdlDepartments.SelectedValue = code;
            ViewState["status"] = "DepartmentWise";
            ViewState["Code"] = code;
            
        }
        else if (level == "NAME")
        {
            
        }
        

       
        


        //cddDdlDepartments.DataBind();



       // cddDdlDepartments.SelectedValue = "005";
        btnupdate_Click(null, null);

        //if(seriesName == "Cities")
        //{

        //    string cityCode = e.Argument;
        //    //SqlDataSource2.SelectParameters[0].DefaultValue = cityCode;
        //    chart.PlotArea.XAxis.DataLabelsField = "Quarter";
        //    chart.PlotArea.Series[0].DataFieldY = "Rev";
        //    chart.PlotArea.Series[0].Name = "Quarters";
        //    chart.DataSourceID = "SqlDataSource2";
        //}
        //else if (1==2)
        //{
        //    if(seriesName == "Departments")
        //    {
        //        int quarter = int.Parse(e.Argument);
        //        //  SqlDataSource3.SelectParameters[0].DefaultValue = Year.ToString();
        //        //SqlDataSource3.SelectParameters[1].DefaultValue = quarter.ToString();
        //        chart.PlotArea.XAxis.DataLabelsField = "Month";
        //        chart.PlotArea.Series[0].DataFieldY = "Rev";
        //        chart.PlotArea.Series[0].Name = "Months";
        //        chart.DataSourceID = "SqlDataSource3";
        //    }
        //}    
    }





    private void LoanYears()
    {
        var years = Enumerable.Range(StateHelper.workingdate.Year - 5, 6);
        ddlYears.DataSource = years;
        ddlYears.DataBind();
        ddlYears.SelectedValue = StateHelper.workingdate.Year.ToString();
    }
    private void LoanLastNthYear()
    {
        var lastNthYears = Enumerable.Range(1, 5);
        ddlLastNthYear.DataSource = lastNthYears;
        ddlLastNthYear.DataBind();
        ddlLastNthYear.SelectedValue = "1";
        ddlLastNthYear.Enabled = false;



    }
    private void GetData()
    {

        LoanYears();
        LoanLastNthYear();



    }



    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            btnupdate_Click(null, null);


        }
        catch (ArgumentException ex)
        {

            message(ex.Message, true);
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred ", true);
        }

    }


    private void ResetPage()
    {

    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
         Response.Redirect(Request.RawUrl, false);
         Context.ApplicationInstance.CompleteRequest();
    }



    [WebMethod]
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
    [WebMethod]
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



    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {

            int currentYear = int.Parse(ddlYears.Text.Trim());
            int lastNYear = int.Parse(ddlLastNthYear.Text.Trim());


            StringBuilder sqlQuery = new StringBuilder();
            List<MySqlParameter> _params = new List<MySqlParameter>() { 
            
            new MySqlParameter("@year", currentYear),
                new MySqlParameter("@preYear", currentYear - lastNYear)
            
            };

            if (string.IsNullOrEmpty(dropDownCity.SelectedValue) || dropDownCity.SelectedValue == "00")
            {
                sqlQuery.Append(string.Format(@"SELECT 
CONCAT(hc.FullName,' (',hc.Code,')') CityWise ,SUM(hsh.GrossPay + hsh.CashPayment) {0},
(SELECT IFNULL(SUM(h.GrossPay + h.CashPayment),0) FROM hr_salaryprocessed_hdr h WHERE h.Salaryyear=@preYear ) {1}
  FROM hr_salaryprocessed_hdr hsh INNER JOIN hr_employeepersonaldetail he ON hsh.Emp_No = he.EMP_NO INNER JOIN 
  hr_department hd ON hd.Code=hsh.Dept INNER JOIN hr_city hc ON hd.city_id=hc.Code 
  WHERE hsh.SalaryYear=@year AND hc.Code in (" + StateHelper.usercities + ") GROUP BY hd.city_id", ("Year_" + currentYear.ToString("0000")).ToSQuote(), ("Year_" + (currentYear - lastNYear).ToString("0000")).ToSQuote()));

            }
            else
            {


                if (string.IsNullOrEmpty(ddlDepartments.SelectedValue) || ddlDepartments.SelectedValue == "00")
                {
                    sqlQuery.Append(string.Format(@"SELECT  
   CONCAT(dept.FullName,' (',dept.Code,')') Department,
  SUM(salHdr.GrossPay + salHdr.CashPayment) {0},
  (SELECT
      IFNULL(SUM(h.GrossPay + h.CashPayment), 0) 
    FROM hr_salaryprocessed_hdr h
    WHERE h.SalaryYear = @preYear AND h.Dept = salHdr.Dept) {1}

FROM hr_salaryprocessed_hdr salHdr
  INNER JOIN hr_employeepersonaldetail empDet
    ON salHdr.emp_no = empDet.emp_no
  INNER JOIN hr_department dept
    ON dept.Code = salHdr.Dept
WHERE salHdr.SalaryYear = @year
AND dept.city_id=@cityID 
GROUP BY salHdr.Dept ", ("Year_" + currentYear.ToString("0000")).ToSQuote(), ("Year_" + (currentYear - lastNYear).ToString("0000")).ToSQuote()));
                    _params.Add(new MySqlParameter("@cityID", dropDownCity.SelectedValue.Trim()));


                }
                else
                {
                    sqlQuery.Append(string.Format(@"SELECT
  CONCAT(perDet.NAME,' (',GetEmpCode(perDet.Emp_No),')') NAME,  
  SUM(salHdr.GrossPay + salHdr.CashPayment) {0},
  (SELECT
      IFNULL(SUM(h.GrossPay + h.CashPayment), 0)
    FROM hr_salaryprocessed_hdr h
    WHERE h.SalaryYear = @preYear AND h.Dept = salHdr.Dept AND h.emp_no = salHdr.emp_no) {1}

FROM hr_salaryprocessed_hdr salHdr
  INNER JOIN hr_employeepersonaldetail perDet
    ON salHdr.emp_no = perDet.emp_no
  INNER JOIN hr_department dept
    ON dept.Code = salHdr.Dept
WHERE salHdr.SalaryYear = @year
and dept.Code =@deptid
GROUP BY salHdr.Emp_No ", ("Year_" + currentYear.ToString("0000")).ToSQuote(), ("Year_" + (currentYear - lastNYear).ToString("0000")).ToSQuote()));

                    _params.Add(new MySqlParameter("@deptid", ddlDepartments.SelectedValue.Trim()));


                }
            }



            DataTable _fetchedData = null;
            using (var con = DAL.GetConnection())
            {


                _fetchedData = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery.ToString(), _params.ToArray());

            }
            if (_fetchedData.Rows.Count == 0)
            {
                throw new ArgumentException("No data found.");
            }

            BindChart(_fetchedData);




        }
        catch (ArgumentException ex)
        {

            message(ex.Message, true);
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred ", true);
        }

    }
    private void BindChart(DataTable _FetchedData)
    {
        chart.DataSource = null;
        chart.DataBind();
        chart.PlotArea.Series.Clear();
        chart.Visible = true;
        BarSeries b1 = new BarSeries();
        b1.Name = _FetchedData.Columns[1].ColumnName;//2015
        b1.DataFieldY = _FetchedData.Columns[1].ColumnName;//year1
        b1.LabelsAppearance.Visible = false;
             
        





        //  b1.LabelsAppearance.DataFormatString = "Rs. {0}";
        b1.Gap = 1.5;
        b1.Spacing = 0.5;

        chart.PlotArea.Series.Add(b1);
        b1 = new Telerik.Web.UI.BarSeries();
        b1.Name = _FetchedData.Columns[2].ColumnName; //2014
        b1.DataFieldY = _FetchedData.Columns[2].ColumnName;//year2
        b1.LabelsAppearance.Visible = false;


        // b1.LabelsAppearance.DataFormatString = "Rs. {0}";
        b1.Gap = 1.5;
        b1.Spacing = 0.5;
        chart.PlotArea.Series.Add(b1);

        chart.PlotArea.XAxis.DataLabelsField = _FetchedData.Columns[0].ColumnName;

        DataSet ds = new DataSet();
        ds.Tables.Add(_FetchedData);
        chart.DataSource = ds;
        chart.DataBind();

    }

    protected void chart_CreatingModelDataSource(object sender, CreatingModelDataSourceEventArgs e)
    {
        var dataSource = e.ModelDataSource;
    }
    protected void chart_CallingDataMethods(object sender, CallingDataMethodsEventArgs e)
    {
        var datasourcemethod = e.DataMethodsObject;
        var abc = e.DataMethodsType;
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        var city = dropDownCity.SelectedValue;
        var department = ddlDepartments.SelectedValue;

        if (!string.IsNullOrEmpty(department))
        {
            ddlDepartments.ClearSelection();
            ddlDepartments.Items.Clear();
            ddlDepartments.Items.Add(new ListItem("MY Department", "00"));
            ddlDepartments.DataBind();
            cddDdlDepartments.SelectedValue = "00";
            btnupdate_Click(null, null);
            
        }
        else if (!string.IsNullOrEmpty(city))
        {
            dropDownCity.ClearSelection();
            dropDownCity.Items.Clear();
            dropDownCity.Items.Add(new ListItem("MY Department", "00"));
            dropDownCity.DataBind();
            cddDdlCity.SelectedValue = "00";
            btnupdate_Click(null, null);
        }



        //if (ViewState["status"].ToString() == "DepartmentWise")
        //{
        //    ddlDepartments.ClearSelection();
        //    ddlDepartments.Items.Clear();
        //    ddlDepartments.Items.Add(new ListItem("MY Department", "00"));
        //    ddlDepartments.DataBind();
        //    cddDdlDepartments.SelectedValue = "00";
        //    btnupdate_Click(null, null);
            
        //}
    }
}