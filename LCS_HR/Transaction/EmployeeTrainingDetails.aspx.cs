using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;



public partial class EmployeeTrainingDetails
 : Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Training Details";
        DataRow dr = LCS.checkrights("003", "001", "002"); page_id = "003001002";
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
    public void SetColumns()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("text", typeof(string));
        dt.Columns.Add("value", typeof(string));

        int coulm = dg1.Columns.Count;
        for(int i = 0; i < coulm; i++)
        {

            if(dg1.Columns[i].HeaderText != "")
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
    protected void btnSearch_click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = (DataTable)Session[page_id];
            DataView dv = new DataView(dt);
            StringBuilder sb = new StringBuilder();
            if(ddlsearch.SelectedItem.Text != "All")
            {

                if(dv.Table.Columns[ddlsearch.SelectedValue].DataType != typeof(String))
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
            if(dv.Count == 0)
            {
                dv = dt.DefaultView;
                message("Record not found.", true);
            }
            dg1.DataSource = dv;
            dg1.DataBind();
            //Session[page_id] = dv.ToTable();
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.", true);
        }

    }
    protected void message(string msg, bool error)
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
        btnsave.Enabled = false;
        btnupdate.Enabled = false;
        btndelete.Enabled = false;
        if(ModeUpdate.Value == "0")
        {
            if(StateHelper.Insert == "1")
            {
                btnsave.Enabled = true;
            }
        }
        else
        {
            if(StateHelper.Update == "1")
            {
                btnupdate.Enabled = true;
            }
            if(StateHelper.Delete == "1")
            {
                btndelete.Enabled = true;
            }
        }
    }

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if(Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ddd", "$('#txtAmount').numeric({ decimalPlaces: 2 });", true);

                if(!IsPostBack)
                {
                    Session[page_id] = null;
                    getdata();
                    
                    SetColumns();
                    buttonscheck();


                }
                else
                {
                    if(Request[txtToDate.UniqueID].Length > 0)
                    {
                        if(!string.IsNullOrEmpty(Request[txtToDate.UniqueID]))
                        {
                            DateTime t;

                            if(DateTime.TryParse(Request[txtToDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out t))
                            {
                                txtToDate.Text = Request[txtToDate.UniqueID];
                                _ToDate.SelectedDate = t;
                            }
                            else
                            {
                                txtToDate.Text = "";
                                _ToDate.SelectedDate = null;


                            }

                        }
                    }
                    else
                    {
                        txtToDate.Text = "";
                        _ToDate.SelectedDate = null;


                    }

                    if(Request[txtFromDate.UniqueID].Length > 0)
                    {
                        if(!string.IsNullOrEmpty(Request[txtFromDate.UniqueID]))
                        {
                            DateTime t;

                            if(DateTime.TryParse(Request[txtFromDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out t))
                            {
                                txtFromDate.Text = Request[txtFromDate.UniqueID];
                                _FromDate.SelectedDate = t;
                            }
                            else
                            {
                                txtFromDate.Text = "";
                                _FromDate.SelectedDate = null;


                            }

                        }
                    }
                    else
                    {
                        txtFromDate.Text = "";
                        _FromDate.SelectedDate = null;


                    }

                }

            }
            catch(ArgumentException ex)
            {
                message(ex.Message, true);
            }
            catch(MySqlException ex)
            {
                ErrorLogger.LogError(ex);
                message("Database Error", true);
            }
            catch(Exception ex)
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
    private void BindGridData(MySqlConnection con)
    {
        var sqlQuery = @"
SELECT
  hr.Code,
  hr.Emp_No,
  (CASE LENGTH(TRIM(hr.Emp_No))
    WHEN 3 THEN (SELECT
        FullName
      FROM hr_department
      WHERE Code = TRIM(hr.Emp_No)) ELSE (SELECT
      Name
    FROM hr_employeepersonaldetail
    WHERE emp_no = TRIM(hr.Emp_No))
  END) AS 'Emp/Department',
    (
  CASE flag
    WHEN 'E' THEN 'Employee Wise' ELSE 'Department Wise'
  END
  )AS 'flag',
hr.NAME,  
  hr.FromDate,
  hr.ToDate,
  hr.AMOUNT
FROM hr_employeetrainingdetails hr INNER JOIN lcs_user_location lul ON hr.CityCode=lul.city_code
  WHERE lul.userid='" + StateHelper.userid + "' ORDER BY Code desc;";

        /* Binding Grid */
        DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
        if(dt != null)
        {
            if(dt.Rows.Count == 0)
            {
                dt.Rows.Add(dt.NewRow());
                dg1.DataSource = dt;
                dg1.DataBind();
                dg1.Rows[0].Visible = false;
            }
            else
            {
                dg1.DataSource = dt;
                dg1.DataBind();
            }
        }

        Session[page_id] = dt;

    }
    private void BindCombos()
    {
        


        using(var con = DAL.GetConnection())
        {
            var deptList = LCS.GetParentDepartments(con, true);
            PdeptDll.DataSource = deptList.Copy();
            PdeptDll.DataTextField = "fullname";
            PdeptDll.DataValueField = "PDID";
            PdeptDll.DataBind();

            var countryiesList = LCS.GetCountries(con, true);

            ddlCountry.DataTextField = "FullName";
            ddlCountry.DataValueField = "code";
            ddlCountry.DataSource = countryiesList.Copy();
            ddlCountry.DataBind();

        }
    }
    protected void getdata()
    {

        txtTrainingCode.Text = "Auto Generated";
        txtAmount.Text = "";

        txtComments.Text = "";
        txtEmpcode.Text = "";
        txtEmpDescription.Text = "";
        txtTrainingName.Text = "";
        txtInstitutionName.Text = "";
        txtReason.Text = "";
        ddldept.SelectedIndex = 0;
        _FromDate.SelectedDate = StateHelper.workingdate;
        txtFromDate.Text = _FromDate.SelectedDate.Value.ToString("dd/MM/yyyy");
        txtFromDate.Clear();
        dept_CheckedChanged(null, null);
        _ToDate.SelectedDate = null;
        txtToDate.Clear();
        BindCombos();
        ddlCountry.SelectedIndex = 0;
        ddlCity.SelectedIndex = 0;


        ModeUpdate.Value = "0";

        try
        {
            using(var con = DAL.GetConnection())
            {
                BindGridData(con);
            }
        }
        catch(Exception)
        {
            throw new ArgumentException("Error while fetching data from database.");
        }

    }
    protected void txtEmployeeDescription_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtEmpDescription.Text.Trim());
            if(result != null)
            {
                if(result.Length == 2)
                {
                    txtEmpDescription.Text = result[0];
                    txtEmpcode.Text = result[1];
                    txtTrainingName.Focus();
                }
            }
        }
        catch
        {
            //do nothing.
        }
    }
    protected void lnkCode_Click(object sender, EventArgs e)
    {
        try
        {

            LinkButton _trainingCode = (LinkButton)sender;

            string __trainingCode = _trainingCode.Text.Trim();

            ModeUpdate.Value = "1";
            using(var _connection = DAL.GetConnection())
            {
                string sqlQuery = @"
SELECT
  hr.Code,  
  hr.Emp_No,
  (CASE LENGTH(TRIM(hr.Emp_No))
    WHEN 3 THEN (SELECT
        FullName
      FROM hr_department
      WHERE Code = TRIM(hr.Emp_No)) ELSE (SELECT
      Name
    FROM hr_employeepersonaldetail
    WHERE emp_no = TRIM(hr.Emp_No))
  END) AS 'Emp/Department',    
  hr.flag ,  
  hr.NAME,
  hr.Reason,
  hr.InstitutionName,
  hr.CityCode,
  hr.CountryCode,
  hr.FromDate,
  hr.ToDate,
  hr.AMOUNT,
  hr.`Comments`
FROM hr_employeetrainingdetails hr  
WHERE hr.`Code` = @Code";
                var trainingList = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, new MySqlParameter("@Code", __trainingCode));
                if(trainingList != null)
                {
                    if(trainingList.Rows.Count == 1)
                    {
                        txtTrainingCode.Text = trainingList.Rows[0]["Code"].ToString();

                        if(trainingList.Rows[0].Field<string>("flag").Equals("E", StringComparison.InvariantCultureIgnoreCase))
                        {
                            rbEmployeeWise.Checked = true;
                            emp_CheckedChanged(null, null);
                            txtEmpcode.Text = trainingList.Rows[0].Field<string>("Emp_No");
                            txtEmpDescription.Text = trainingList.Rows[0].Field<string>("Emp/Department");

                        }
                        else
                        {
                            rbDepartmetWise.Visible = true;
                            dept_CheckedChanged(null, null);
                            ddldept.SelectedValue = trainingList.Rows[0].Field<string>("Emp_No");

                        }
                        txtTrainingName.Text = trainingList.Rows[0]["Name"].ToString();
                        txtReason.Text = trainingList.Rows[0]["Reason"].ToString();
                        txtInstitutionName.Text = trainingList.Rows[0]["InstitutionName"].ToString();
                       //  BindCombos();
                        ddlCountry.SelectedValue = trainingList.Rows[0]["CountryCode"] == DBNull.Value ? "00" : int.Parse(trainingList.Rows[0]["CountryCode"].ToString()).ToString();
                        if(trainingList.Rows[0]["CountryCode"] != DBNull.Value)
                        {
                            if(trainingList.Rows[0]["CountryCode"].ToString() != "00")
                            {
                                var citiesList = LCS.GetCities(_connection, trainingList.Rows[0]["CountryCode"].ToString(),"0", true);

                                ddlCity.DataTextField = "FullName";
                                ddlCity.DataValueField = "Code";
                                ddlCity.DataSource = citiesList;
                                ddlCity.DataBind();
                                ddlCity.SelectedValue = trainingList.Rows[0]["CityCode"] == DBNull.Value ? "00" : trainingList.Rows[0]["CityCode"].ToString();
                            }

                        }

                        if(trainingList.Rows[0]["FromDate"] != DBNull.Value)
                        {
                            _FromDate.SelectedDate = Convert.ToDateTime(trainingList.Rows[0]["FromDate"].ToString());
                        }
                        else
                        {
                            _FromDate.SelectedDate = null;
                            txtFromDate.Clear();

                        }
                        if(trainingList.Rows[0]["ToDate"] != DBNull.Value)
                        {
                            _ToDate.SelectedDate = Convert.ToDateTime(trainingList.Rows[0]["ToDate"].ToString());
                        }
                        else
                        {
                            _ToDate.SelectedDate = null;
                            txtToDate.Clear();

                        }
                        txtAmount.Text = trainingList.Rows[0]["Amount"] == DBNull.Value ? "" : trainingList.Rows[0]["Amount"].ToString();
                        txtComments.Text = trainingList.Rows[0]["Comments"] == DBNull.Value ? "" : trainingList.Rows[0]["Comments"].ToString();
                    }

                }


            }


            buttonscheck();
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error while fetching data from database.", true);
        }
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            using(var con = DAL.GetConnection())
            {

                ValidatePageForInsert(con);

                string _trainingCode = LCS.GetID("hr_employeetrainingdetails", "Code");
                string _insertQuery = @"
INSERT INTO hr_employeetrainingdetails 
VALUES
(
	@Code,
	@Emp_No,
	@Name,
	@Reason,
	@InstitutionName,
	@CityCode,
	@CountryCode,
	@FromDate,
	@ToDate,
	@Amount,
	@Comments,
	@CreatedBy,
	@Created_Date,
	@UpdatedBy,
	@Updated_Date,
	@flag
)";



                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                                        {
                                            new MySqlParameter("@Code",_trainingCode),    
    new MySqlParameter("@Name",txtTrainingName.Text.Trim()),
    new MySqlParameter("@Reason",txtReason.Text.Trim()),
    new MySqlParameter("@InstitutionName",txtInstitutionName.Text.Trim()),
    new MySqlParameter("@CityCode",ddlCity.SelectedValue=="00"?DBNull.Value:(object)ddlCity.SelectedValue),
    new MySqlParameter("@CountryCode",ddlCountry.SelectedValue=="00"?DBNull.Value:(object)ddlCountry.SelectedValue),
    new MySqlParameter("@FromDate",_FromDate.SelectedDate),
    new MySqlParameter("@ToDate",_ToDate.SelectedDate),
    new MySqlParameter("@Amount",string.IsNullOrEmpty(txtAmount.Text)?DBNull.Value:(object)decimal.Parse(txtAmount.Text.Trim())),
    new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text)?DBNull.Value:(object)txtComments.Text.Trim()),
                                             new MySqlParameter("@CreatedBy",StateHelper.userid),
                                             new MySqlParameter("@Created_Date",DateTime.Now),
                                             new MySqlParameter("@UpdatedBy",StateHelper.userid),
                                             new MySqlParameter("@Updated_Date",DateTime.Now),
                                             new MySqlParameter("@flag",rbDepartmetWise.Checked?"D":"E")
                                        };
                if(rbDepartmetWise.Checked)
                {
                    paramaters.Add(new MySqlParameter("@Emp_No", ddldept.SelectedValue.Trim()));
                }
                else
                {
                    paramaters.Add(new MySqlParameter("@Emp_No", txtEmpcode.Text.Trim()));

                }


                int NoOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, _insertQuery, paramaters.ToArray());

                if(NoOfRowsInserted == -1)
                {
                    throw new ArgumentException("Error while inserting data in the database.");
                }
                getdata();
                buttonscheck();
                message("Record Saved Successfully", false);

            }
        }
        catch(ArgumentException ex)
        {

            message(ex.Message, true);
        }
        catch(MySqlException ex)
        {
            ErrorLogger.LogError(ex);
            message("Database Error", true);
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);
        }
    }
    #region Custom Functions

    private void ValidatePageForInsert(MySqlConnection con)
    {

        //if(_ToDate.SelectedDate < _FromDate.SelectedDate)
        //{
        //    txtToDate.Focus();
        //    throw new ArgumentException("To date cannot be smaller than From date.");
        //}

        //List<MySqlParameter> _params = new List<MySqlParameter>() { 

        //new MySqlParameter("@Emp_No",txtEmpcode.Text.Trim()),
        //new MySqlParameter("@InstitutionName",txtInstitutionName.Text.Trim()),
        //new MySqlParameter("@Name",txtTrainingName.Text.Trim())
        //};
        //var validations = LCS.Exists(new List<Tuple<string, string>>(){                   
        //        Tuple.Create<string,string>("hr_employeetrainingdetails","Emp_No=@Emp_No  and InstitutionName=@InstitutionName and Name=@Name")            

        //}, con, _params.ToArray());

        //if(validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
        //{

        //    throw new ArgumentException("Employee has done this training before.");
        //}
    }

    #endregion
    private void ValidatePageForUpdate(MySqlConnection con)
    {

        //if(_ToDate.SelectedDate < _FromDate.SelectedDate)
        //{
        //    txtToDate.Focus();
        //    throw new ArgumentException("To date cannot be smaller than From date.");
        //}
        //List<MySqlParameter> _params = new List<MySqlParameter>() { 

        //new MySqlParameter("@Emp_No",txtEmpcode.Text.Trim()),
        //new MySqlParameter("@InstitutionName",txtInstitutionName.Text.Trim()),
        //new MySqlParameter("@Name",txtTrainingName.Text.Trim()),
        //new MySqlParameter("@Code",txtTrainingCode.Text.Trim()),
        //};
        //var validations = LCS.Exists(new List<Tuple<string, string>>(){                   
        //        Tuple.Create<string,string>("hr_employeetrainingdetails","Emp_No=@Emp_No  and InstitutionName=@InstitutionName and Name=@Name and Code<>@Code")            

        //}, con, _params.ToArray());

        //if(validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
        //{

        //    throw new ArgumentException("Employee has done this training before.");
        //}


    }
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {

            string _sqlQuery = @" UPDATE 
  hr_employeetrainingdetails 
SET    
Emp_No=@Emp_No,  
Name = @Name,
  Reason = @Reason,
  InstitutionName = @InstitutionName,
  CityCode = @CityCode,
  CountryCode = @CountryCode,
  FromDate = @FromDate,
  ToDate = @ToDate,
  Amount = @Amount,
  Comments = @Comments,  
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date,
flag=@flag
WHERE Code = @Code ;";


            using(var _connection = DAL.GetConnection())
            {

                ValidatePageForUpdate(_connection);
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
						{
                           new MySqlParameter("@Code",txtTrainingCode.Text),                            
                            new MySqlParameter("@Name",txtTrainingName.Text.Trim()),
                            new MySqlParameter("@Reason",txtReason.Text.Trim()),
                            new MySqlParameter("@InstitutionName",txtInstitutionName.Text.Trim()),
                            new MySqlParameter("@CityCode",ddlCity.SelectedValue=="00"?DBNull.Value:(object)ddlCity.SelectedValue),
                            new MySqlParameter("@CountryCode",ddlCountry.SelectedValue=="00"?DBNull.Value:(object)ddlCountry.SelectedValue),
                            new MySqlParameter("@FromDate",_FromDate.SelectedDate),
                            new MySqlParameter("@ToDate",_ToDate.SelectedDate),
                            new MySqlParameter("@Amount",string.IsNullOrEmpty(txtAmount.Text)?DBNull.Value:(object)decimal.Parse(txtAmount.Text.Trim())),
                            new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text)?DBNull.Value:(object)txtComments.Text.Trim()),              
                             new MySqlParameter("@UpdatedBy",StateHelper.userid),
                             new MySqlParameter("@Updated_Date",DateTime.Now),
                                             new MySqlParameter("@flag",rbDepartmetWise.Checked?"D":"E")
                     
						};
                if(rbDepartmetWise.Checked)
                {
                    paramaters.Add(new MySqlParameter("@Emp_No", ddldept.SelectedValue.Trim()));
                }
                else
                {
                    paramaters.Add(new MySqlParameter("@Emp_No", txtEmpcode.Text.Trim()));

                }

                int noOfRowsUpdated = DAL.ExecuteNonQuery(_connection, CommandType.Text, _sqlQuery, paramaters.ToArray());

                if(noOfRowsUpdated == -1)
                {
                    throw new ArgumentException("Error while updating data in the database");
                }
                getdata();
                buttonscheck();
                message("Record updated Successfully", false);

            }
        }
        catch(ArgumentException ex)
        {

            message(ex.Message, true);
        }
        catch(MySqlException ex)
        {
            ErrorLogger.LogError(ex);
            message("Database Error", true);
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);
        }

    }

    protected void btndelete_Click(object sender, EventArgs e)
    {
        try
        {
            using(var _connection = DAL.GetConnection())
            {
                string deleteQuery = @"DELETE FROM hr_employeetrainingdetails WHERE Code = @Code";
                MySqlParameter[] paramaters = new MySqlParameter[]
						{
						  new MySqlParameter("@Code",txtTrainingCode.Text.Trim())
						};

                if(LCS.CheckReferences("hr_employeetrainingdetails", new Dictionary<string, object> { { "Code", txtTrainingCode.Text.Trim() } }))
                {
                    throw new ArgumentException("Cannot delete selected record.");
                }

                int noOfRowsDeleted = DAL.ExecuteNonQuery(_connection, CommandType.Text, deleteQuery, paramaters);

                if(noOfRowsDeleted == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                getdata();
                buttonscheck();
                message("Record deleted successfully", false);
            }
        }
        catch(ArgumentException ex)
        {
            message(ex.Message, true);
        }
        catch(MySqlException ex)
        {
            ErrorLogger.LogError(ex);
            message("Database Error", true);
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);
        }

    }

    protected void dg1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if(Session[page_id] != null)
            {
                DataTable _dataTable = (DataTable) Session[page_id];
                if(_dataTable != null)
                {
                    if(_dataTable.Rows.Count > 0)
                    {
                        dg1.PageIndex = e.NewPageIndex;
                        dg1.DataSource = _dataTable;
                        dg1.DataBind();
                    }
                }
            }
        }
        catch(Exception ex)
        {

            ErrorLogger.LogError(ex);
            message("Unknown Error", true);
        }

    }
    protected void ddlCountry_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            using(var con = DAL.GetConnection())
            {

                var citiesList = LCS.GetCities(con, ddlCountry.SelectedValue.Trim(),"0", true);

                ddlCity.DataTextField = "FullName";
                ddlCity.DataValueField = "Code";
                ddlCity.DataSource = citiesList;
                ddlCity.DataBind();
            }
        }
        catch(ArgumentException ex)
        {

            message(ex.Message, true);
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown error occurred.", true);
        }
    }
    protected void dg1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if(e.Row.RowType == DataControlRowType.DataRow)
        {

            Label fromDate = (Label)e.Row.FindControl("lblFromDate");
            Label toDate = (Label)e.Row.FindControl("lblToDate");


            if(fromDate != null)
            {
                if(!string.IsNullOrEmpty(fromDate.Text))
                {
                    fromDate.Text = DateTime.Parse(fromDate.Text.Trim()).ToString("dd/MM/yyyy");

                }
            }
            if(toDate != null)
            {
                if(!string.IsNullOrEmpty(toDate.Text))
                {

                    toDate.Text = DateTime.Parse(toDate.Text.Trim()).ToString("dd/MM/yyyy");
                }
            }

        }
    }
    protected void txtempdesc_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtEmpDescription.Text.Trim());
            if(result != null)
            {
                if(result.Length == 2)
                {
                    if(result[0].Split('~').Count() == 2)
                    {
                        txtEmpDescription.Text = result[0].Split('~')[1];
                    txtEmpcode.Text = result[1];
                    txtTrainingName.Focus();
                    }
                    else
                    {
                        txtEmpcode.Text = "";
                        txtEmpDescription.Text = "";
                        txtEmpDescription.Focus();
                    }

                }
                else
                {
                    txtEmpcode.Text = "";
                    txtEmpDescription.Text = "";
                    txtEmpDescription.Focus();
                }

            }
            else
            {
                txtEmpcode.Text = "";
                txtEmpDescription.Text = "";
                txtEmpDescription.Focus();
            }
        }
        catch
        {
            txtEmpcode.Text = "";
            txtEmpDescription.Text = "";
            txtEmpDescription.Focus();
        }
    }

    protected void dept_CheckedChanged(object sender, EventArgs e)
    {
        lblvouchertype.InnerText = "Department";
        ddldept.SelectedValue = "00";
        rbDepartmetWise.Checked = true;
        rbEmployeeWise.Checked = false;
        ddldept.Visible = true;
        txtEmpDescription.Visible = false;
        txtEmpcode.Visible = false;
        rfvdept.Enabled = true;
        rfvemp.Enabled = false;

    }
    protected void emp_CheckedChanged(object sender, EventArgs e)
    {
        lblvouchertype.InnerText = "Employee";
        txtEmpDescription.Text = "";
        txtEmpcode.Text = "";
        ddldept.Visible = false;
        txtEmpDescription.Visible = true;
        rbDepartmetWise.Checked = false;
        rbEmployeeWise.Checked = true;
        txtEmpcode.Visible = true;
        rfvdept.Enabled = false;
        rfvemp.Enabled = true;


    }
    public void bindCombo(DropDownList ddl,int pdept)
    {
        ddl.Items.Clear();
        DataTable dt = null;
        if(ddl.ID == ddldept.ID)
        {
            dt = LCS.GetDepartments(DAL.GetConnection(), true,"Please Select",pdept);
        }
        ddl.DataSource = dt;
        ddl.DataTextField = dt.Columns[1].ToString();
        ddl.DataValueField = dt.Columns[0].ToString();
        ddl.DataBind();
    }



    protected void PdeptDll_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindCombo(ddldept,Convert.ToInt32(PdeptDll.SelectedValue));
    }
}