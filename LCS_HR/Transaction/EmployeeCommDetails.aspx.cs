using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;



public partial class EmployeeCommDetails : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Commissioin Detail";
        DataRow dr = LCS.checkrights("003", "002", "009");page_id = "003002009";
        if (dr != null)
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
    protected void btnSearch_click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = GetGridData(DAL.GetConnection());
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
                    dv.RowFilter = ddlsearch.SelectedValue + "  like '%" + txtsearch.Text + "%'";
                }
            }
            else
            {
                sb.Append(" 1=1 and( ");
                int counter = 1;
                foreach (DataColumn col in dv.Table.Columns)
                {
                    if (counter > 1)
                    {
                        sb.Append(" or ");
                    }
                    sb.Append(string.Concat(" CONVERT(", col.ColumnName, ", System.String)"));
                    sb.Append(string.Concat(" LIKE '%", txtsearch.Text.Trim(), "%'"));
                    counter++;
                }
                sb.Append(" )");
                dv.RowFilter = sb.ToString();
            }
            if (dv.Count == 0)
            {
                dv = dt.DefaultView;
                message("Record not found.", true);
            }
            dg1.DataSource = dv;
            dg1.DataBind();
            Session[page_id] = dv.ToTable();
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
                    Session[page_id] = null;
                    getdata();
                    SetColumns();
                    buttonscheck();

                }
                else
                {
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
    protected void getdata()
    {
        try
        {
            LCS.BindYearDropDown(ddlYear);
            LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
            BindCityCombo();
            Editmode.Value = "0";
            txtCode.Text = "Auto Generated";
            txtRouteCode.Text = "";
            txtRouteDescription.Text = "";
            ddlcommtype.SelectedValue = "00";
            txtrate.Text = "";
            txtQuantity.Text = "";
            txtReason.Text = "";
            dropDownCity.SelectedValue = "00";

            using (var con = DAL.GetConnection())
            {
                DataTable dt = GetGridData(con);
                if (dt != null)
                {
                    if (dt.Rows.Count == 0)
                    {
                        dt.Rows.Add(dt.NewRow());
                    }
                    dg1.PageIndex = 0;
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

    private static DataTable GetGridData(MySqlConnection con)
    {
        DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT he.Code, CONVERT(CONCAT(he.Month,'-',he.Year),CHAR) CommDate,he.cour_id,he1.Name,CASE he.CommType WHEN 'L' THEN 'Local' ELSE 'Domestic' END CommType, he.Quantity, he.rate, he.Amount FROM hr_employeecommissiondetails he
                INNER JOIN hr_employeepersonaldetail he1 ON he.Emp_No = he1.EMP_NO INNER JOIN lcs_user_location lul ON lul.city_code= he1.P_CITY_CODE WHERE lul.userid='" + StateHelper.userid + "' ORDER BY he.Code DESC ");
        return dt;
    }
    protected void bid_Click(object sender, EventArgs e)
    {
        try
        {
            Editmode.Value = "1";
            LinkButton _empCommCode = sender as LinkButton;

            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT he.Code,he.citycode, he.cour_id,hrh.Description, he.Month,he.Year,he.CommType , he.Quantity,he.rate, he.Amount,he.Reason FROM hr_employeecommissiondetails he
  INNER JOIN hr_routecodes_hdr hrh ON he.citycode = hrh.CityCode AND hrh.RouteCode=he.cour_id  WHERE he.Code=@Code",new MySqlParameter("@Code",_empCommCode.Text.Trim()));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtCode.Text = _empCommCode.Text.Trim();
                        dropDownCity.SelectedValue = dt.Rows[0]["citycode"].ToString();
                        txtRouteCode.Text = dt.Rows[0]["cour_id"].ToString();
                        txtRouteDescription.Text = dt.Rows[0]["Description"].ToString();
                        ddlcommtype.SelectedValue = dt.Rows[0]["CommType"].ToString();
                        ddlYear.SelectedValue = dt.Rows[0]["year"].ToString();
                        ddlMonth.SelectedValue = dt.Rows[0]["month"].ToString();

                        if (Convert.IsDBNull(dt.Rows[0]["rate"]))
                        {
                            txtrate.Text = "";
                        }
                        else
                        {
                            decimal _Amount;
                            if (decimal.TryParse(dt.Rows[0]["rate"].ToString(), out _Amount))
                            {
                                txtrate.Text = _Amount.ToString();
                            }
                        }

                        if (Convert.IsDBNull(dt.Rows[0]["Quantity"]))
                        {
                            txtrate.Text = "";
                        }
                        else
                        {
                            decimal _quantity;
                            if (decimal.TryParse(dt.Rows[0]["Quantity"].ToString(), out _quantity))
                            {                                
                                txtQuantity.Text = _quantity.ToString();
                            }
                        }



                        txtReason.Text = dt.Rows[0]["Reason"].ToString();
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
        Response.Redirect(Request.RawUrl,false);
Context.ApplicationInstance.CompleteRequest();
    }
    private void ValidateInuptsInsert(MySqlConnection con)
    {


        var isEmployeeExists = LCS.Exists(
           new List<Tuple<string, string>>(){
                 //   Tuple.Create<string,string>("hr_employeepersonaldetail","Emp_No=@Emp_No and EMP_STATUS <> 'I'"),
                    Tuple.Create<string,string>("hr_employeecommissiondetails","citycode=@citycode AND cour_id=@cour_id AND Year=@year AND Month=@month AND CommType=@type and rate=@rate")
                }, con, new MySqlParameter[] { new MySqlParameter("@citycode",dropDownCity.SelectedValue.Trim()), new MySqlParameter("@cour_id", txtRouteCode.Text.Trim()), new MySqlParameter("@year", ddlYear.SelectedValue), new MySqlParameter("@month", ddlMonth.SelectedValue), new MySqlParameter("@type", ddlcommtype.SelectedValue), new MySqlParameter("@rate", txtrate.Text.Trim()) }
           );

        if (isEmployeeExists != null)
        {
            //if (isEmployeeExists.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
            //{
            //    txtRouteDescription.Focus();
            //    throw new ArgumentException("Employee does not exist in database.");
            //}
            if (isEmployeeExists.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
            {
                txtRouteDescription.Focus();
                throw new ArgumentException("Record is already exists.");
            }

            //if (isEmployeeExists.Tables[2].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
            //{
            //    txtEmployeeDescription.Focus();
            //    throw new ArgumentException("Route does not exist in database.");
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
                ValidateInuptsInsert(con);

                var emp_no = DAL.ExecuteScalar(con, CommandType.Text, "SELECT he.Emp_No FROM hr_employeeroutecode he WHERE he.citycode='"+dropDownCity.SelectedValue+"' AND he.RouteCode='"+txtRouteCode.Text.Trim()+"' AND he.ToDate IS NULL");
                if (emp_no != null)
                {
                    if (string.IsNullOrEmpty(emp_no.ToString()))
                    {
                        throw new ArgumentException("This Route Code is not not assign to any employee.");
                    } 
                }
                else
                {
                    throw new ArgumentException("This Route Code is not not assign to any employee.");
                }


                decimal amount = Convert.ToDecimal(txtQuantity.Text.Trim()) * Convert.ToDecimal(txtrate.Text.Trim());
                string _routeCode = LCS.GetID("hr_employeecommissiondetails", "Code");
                string _sqlQuery = @"INSERT INTO hr_employeecommissiondetails
values
  (
       @Code,
       @Year,
       @Month,
       @Emp_No,
       @citycode,
       @cour_id,
       @CommType,
       @Quantity,
       @rate,
       @Amount,
       @Reason,
       @status,
       @CreatedBy,
       @Created_Date,
       @UpdatedBy,
       @Updated_Date
  ) ;";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@Code",_routeCode),
                            new MySqlParameter("@Year",ddlYear.SelectedValue),
                            new MySqlParameter("@Month",ddlMonth.SelectedValue),
                            new MySqlParameter("@Emp_No",emp_no.ToString().Trim()),
                            new MySqlParameter("@citycode",dropDownCity.SelectedValue),
                            new MySqlParameter("@cour_id",txtRouteCode.Text.Trim()),
                            new MySqlParameter("@CommType",ddlcommtype.SelectedValue),
                            new MySqlParameter("@Quantity",string.IsNullOrEmpty(txtQuantity.Text)?DBNull.Value:(object)txtQuantity.Text.Trim()),
                            new MySqlParameter("@rate",string.IsNullOrEmpty(txtrate.Text)?DBNull.Value:(object)txtrate.Text.Trim()),
                            new MySqlParameter("@Amount",amount),
                            new MySqlParameter("@Reason",string.IsNullOrEmpty(txtReason.Text)?DBNull.Value:(object)txtReason.Text.Trim()),
                            new MySqlParameter("@status","P"),
                            new MySqlParameter("@createdby",StateHelper.userid),
                            new MySqlParameter("@Created_Date",DateTime.Now),
                            new MySqlParameter("@updatedby",StateHelper.userid),
                            new MySqlParameter("@Updated_Date",DateTime.Now)
                        };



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
                if(_transaction!=null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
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
                if(_transaction!=null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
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
                if(_transaction!=null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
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
        var isEmployeeExists = LCS.Exists(
          new List<Tuple<string, string>>(){
                  //  Tuple.Create<string,string>("hr_employeepersonaldetail","Emp_No=@Emp_No and EMP_STATUS <> 'I'"),
                    Tuple.Create<string,string>("hr_employeecommissiondetails","citycode=@citycode AND cour_id=@cour_id AND Year=@year AND Month=@month AND CommType=@type and rate=@rate and code<>@code")
               }, con, new MySqlParameter[] { new MySqlParameter("@citycode",dropDownCity.SelectedValue.Trim()), new MySqlParameter("@cour_id", txtRouteCode.Text.Trim()), new MySqlParameter("@year", ddlYear.SelectedValue), new MySqlParameter("@month", ddlMonth.SelectedValue), new MySqlParameter("@type", ddlcommtype.SelectedValue), new MySqlParameter("@code", txtCode.Text.Trim()), new MySqlParameter("@rate", txtrate.Text.Trim()) }
          );

        if (isEmployeeExists != null)
        {
            //if (isEmployeeExists.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
            //{
            //    txtRouteDescription.Focus();
            //    throw new ArgumentException("Employee does not exist in database.");
            //}
            if (isEmployeeExists.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
            {
                txtRouteDescription.Focus();
                throw new ArgumentException("Record is already exists.");
            }

            //if (isEmployeeExists.Tables[2].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
            //{
            //    txtEmployeeDescription.Focus();
            //    throw new ArgumentException("Route does not exist in database.");
            //}

        }
    }
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                _transaction = con.BeginTransaction();
                 ValidateInputsForUpdate(con);

                 var emp_no = DAL.ExecuteScalar(con, CommandType.Text, "SELECT he.Emp_No FROM hr_employeeroutecode he WHERE he.citycode='" + dropDownCity.SelectedValue + "' AND he.RouteCode='" + txtRouteCode.Text.Trim() + "' AND he.ToDate IS NULL");
                 if (emp_no != null)
                 {
                     if (string.IsNullOrEmpty(emp_no.ToString()))
                     {
                         throw new ArgumentException("This Route Code is not not assign to any employee.");
                     }
                 }
                 else
                 {
                     throw new ArgumentException("This Route Code is not not assign to any employee.");
                 }

                 decimal amount = Convert.ToDecimal(txtQuantity.Text.Trim()) * Convert.ToDecimal(txtrate.Text.Trim());
                string _sqlQuery = @"UPDATE 
  hr_employeecommissiondetails 
SET 
  Year = @year,
  Month = @month,
  Emp_No = @Emp_No,
  citycode = @citycode,
 cour_id = @cour_id,
  CommType = @Commtype,
  Quantity = @Quantity,
  rate = @rate,
  Amount = @Amount,
  Reason = @Reason,  
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date 
WHERE Code = @Code ;


;
";
                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {                         
                            new MySqlParameter("@Code",txtCode.Text.Trim()),
                            new MySqlParameter("@Year",ddlYear.SelectedValue),
                            new MySqlParameter("@Month",ddlMonth.SelectedValue),
                            new MySqlParameter("@Emp_No",emp_no.ToString().Trim()),
                            new MySqlParameter("@citycode",dropDownCity.SelectedValue),
                            new MySqlParameter("@cour_id",txtRouteCode.Text.Trim()),
                            new MySqlParameter("@Commtype",ddlcommtype.SelectedValue),
                            new MySqlParameter("@Quantity",string.IsNullOrEmpty(txtQuantity.Text)?DBNull.Value:(object)txtQuantity.Text.Trim()),
                            new MySqlParameter("@rate",string.IsNullOrEmpty(txtrate.Text)?DBNull.Value:(object)txtrate.Text.Trim()),
                            new MySqlParameter("@Amount",amount),
                            new MySqlParameter("@Reason",string.IsNullOrEmpty(txtReason.Text)?DBNull.Value:(object)txtReason.Text.Trim()),                          
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };


                /* Recording Changes before update */

                var _params = new MySqlParameter[] {
                     new MySqlParameter("@Year",int.Parse(ddlYear.SelectedValue)),
                            new MySqlParameter("@Month",int.Parse(ddlMonth.SelectedValue)),
                            new MySqlParameter("@Emp_No",emp_no.ToString().Trim()),                            
                            new MySqlParameter("@Commtype",ddlcommtype.SelectedValue),                            
                            new MySqlParameter("@rate",string.IsNullOrEmpty(txtrate.Text)?DBNull.Value:(object)txtrate.Text.Trim())
                };

                LCS.AuditChanges(con,"hr_employeecommissiondetails","U",new MySqlParameter("@Code",txtCode.Text.Trim()),new MySqlParameter("@Emp_No",emp_no.ToString().Trim()));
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
        }
        catch (ArgumentException ex)
        {

            try
            {
                if(_transaction!=null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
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
                if(_transaction!=null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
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
                if(_transaction!=null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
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
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                _transaction = con.BeginTransaction();
                if (LCS.CheckReferences("hr_employeecommissiondetails", new Dictionary<string, object> { { "Code", txtCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from hr_employeecommissiondetails where Code = @Code";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@Code",txtCode.Text.Trim()),
                        };
                /* Recording Changes before delete */
                var emp_no = DAL.ExecuteScalar(con,CommandType.Text,"SELECT he.Emp_No FROM hr_employeeroutecode he WHERE he.citycode='" + dropDownCity.SelectedValue + "' AND he.RouteCode='" + txtRouteCode.Text.Trim() + "' AND he.ToDate IS NULL");
                if(emp_no == null || emp_no == DBNull.Value)
                {
                    emp_no = "";
                }

                var _params = new MySqlParameter[] {
                     new MySqlParameter("@Year",int.Parse(ddlYear.SelectedValue)),
                            new MySqlParameter("@Month",int.Parse(ddlMonth.SelectedValue)),
                            new MySqlParameter("@Emp_No",emp_no.ToString()),                            
                            new MySqlParameter("@Commtype",ddlcommtype.SelectedValue),                            
                            new MySqlParameter("@rate",string.IsNullOrEmpty(txtrate.Text)?DBNull.Value:(object)txtrate.Text.Trim())
                };
                LCS.AuditChanges(con,"hr_employeecommissiondetails","D",new MySqlParameter("@Code",txtCode.Text.Trim()),new MySqlParameter("@Emp_No",emp_no.ToString().Trim()));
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
                if(_transaction!=null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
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
                if(_transaction!=null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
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
                if(_transaction!=null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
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
    }
    private void BindCityCombo()
    {

        using (var _connection = DAL.GetConnection())
        {
            var cities = LCS.GetCities(_connection, "001", StateHelper.userid, true);
            if (cities != null)
            {
                dropDownCity.DataTextField = "FullName";
                dropDownCity.DataValueField = "Code";
                dropDownCity.DataSource = cities;
                dropDownCity.DataBind();
            }
        }
    }
    protected void btnClearSearch_Click(object sender, EventArgs e)
    {
        try
        {
            getdata();
            txtsearch.Clear();
            ddlsearch.SelectedIndex = 0;
            Editmode.Value = "0";
            buttonscheck();
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);

        }
    }
}