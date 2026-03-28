using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;
using System.IO;

public partial class Penalty_Fine : Page
{
    string page_id = "";
    private List<BulkInsertionEmpPenaltyRecords> EmpPenaltyList = new List<BulkInsertionEmpPenaltyRecords>();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Penalty/Fine";
        DataRow dr = LCS.checkrights("003", "006", "005");page_id = "003006005";
        if (dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();
            StateHelper.isAdmin = dr[3].ToString();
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
                    dv.RowFilter = ddlsearch.SelectedValue + "  like '%" + txtsearch.Text.Trim() + "%'";
                }
            }
            else
            {
                sb.Append(" 1=1 and( ");
                int counter = 1;
                foreach(DataColumn col in dv.Table.Columns)
                {
                    if(counter > 1)
                    {
                        sb.Append(" or ");
                    }
                    sb.Append(string.Concat(" CONVERT(",col.ColumnName,", System.String)"));
                    sb.Append(string.Concat(" LIKE '%",txtsearch.Text.Trim(),"%'"));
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
        if (Session["userid"] != null)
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
                    //trUploader.Visible = (StateHelper.isAdmin != null && StateHelper.isAdmin == "1") || StateHelper.userid == "135" || StateHelper.userid == "044" || StateHelper.userid == "127" || StateHelper.userid == "137" ? true : false;
                    //btnBulkUpload.Visible = (StateHelper.isAdmin != null && StateHelper.isAdmin == "1") || StateHelper.userid == "135" || StateHelper.userid == "044" || StateHelper.userid == "127" || StateHelper.userid == "137" ? true : false;
                    btnBulkDelete.Visible = StateHelper.userid == "135" || StateHelper.userid == "125" || StateHelper.userid == "112" || StateHelper.userid == "163" || StateHelper.userid == "191" ? true : false;
                }
                else
                {

                    if (txtRequestDate.Enabled)
                        if (Request[txtRequestDate.UniqueID].Length > 0)
                        {
                            txtRequestDate.Text = Request[txtRequestDate.UniqueID];
                            _requestDate.SelectedDate = DateTime.Parse(Request[txtRequestDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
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
            Response.Redirect(redirectPath,true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }

    private void RegisterPostBackControl()
    {
        foreach (RepeaterItem row in BDRepeater.Items)
        {
            Button download = row.FindControl("btnDownload") as Button;
            ScriptManager.GetCurrent(this).RegisterPostBackControl(download);
        }

     
    }

    private void BindBussinessUnitCombo()
    {

        using (var _connection = DAL.GetConnection())
        {
            DataTable bussinessUnit = LCS.GetBussinessUnit(_connection);
            DataRow row = bussinessUnit.NewRow();
            row[1] = "Please Select";
            row[0] = "0";
            bussinessUnit.Rows.InsertAt(row, 0);
            if (bussinessUnit != null)
            {
                ddlBU.DataTextField = "Name";
                ddlBU.DataValueField = "BUID";
                ddlBU.DataSource = bussinessUnit;
                ddlBU.DataBind();
            }
        }
    }
    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            var ParentDeptList = LCS.GetParentDepartmentsByID(con, 1, Convert.ToInt32(ddlBU.SelectedValue.Trim()), true);


            ddldept.DataTextField = "PDName";
            ddldept.DataValueField = "PDID";
            ddldept.DataSource = ParentDeptList;
            ddldept.DataBind();


        }
    }

    private void BindSubDept()
    {
        using (var con = DAL.GetConnection())
        {

            var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(ddldept.SelectedValue.Trim()), true);


            ddlSubDepartments.DataTextField = "FullName";
            ddlSubDepartments.DataValueField = "SDID";
            ddlSubDepartments.DataSource = SubDeptList;
            ddlSubDepartments.DataBind();


        }
    }

    //public void bindCombo(DropDownList ddl)
    //{
    //    ddl.Items.Clear();
    //    DataTable dt = null;
    //    if (ddl.ID == ddldept.ID)
    //    {
    //        dt = LCS.GetDepartments(DAL.GetConnection(), true);
    //    }


    //    ddl.DataSource = dt;
    //    ddl.DataTextField = dt.Columns[1].ToString();
    //    ddl.DataValueField = dt.Columns[0].ToString();
    //    ddl.DataBind();
    //}
    private static DataTable GetGridData(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con,CommandType.Text, @"select 
ID, fine.code,
(case length(trim(fine.code))
 when 3
then(
select FullName from hr_department where Code=trim(fine.code))
else(
select name from hr_employeepersonaldetail where emp_no=trim(fine.code)
)
end ) as 'Employee',
 (
 case flag
 when 'E' then 'Employee Wise'
 else 'Department Wise'
 end
 )
 as 'flag'
,pt.`PenaltyType` AS `type`
, FineDate
,amount
,u.UserName
 from hr_penalty_fine fine 
INNER JOIN lcs_user_location lul ON lul.city_code= fine.city_id
 INNER JOIN `hr_penaltytype` pt ON pt.PTID = fine.Type
INNER JOIN `lcs_users` u ON u.UserID = fine.CreatedBy
  WHERE lul.userid='" + StateHelper.userid + "' ORDER BY ID Desc");
    }
    protected void getdata()
    {
        try
        {
            Editmode.Value = "0";
            txtCode.Text = "Auto Generated";
            txtReason.Text = "";
            txtAmount.Text = "";
            txtempdesc.Enabled = true;
            _requestDate.SelectedDate = StateHelper.workingdate;
            rbEmployeeWise.Checked = true;
            rbDepartmetWise.Checked = false;
           // ddlType.SelectedValue = "00";
            emp_CheckedChanged(null, null);
            BindPenaltyTypeDDL();
            BindBussinessUnitCombo();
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
    protected void BindPenaltyTypeDDL()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT PTID,`PenaltyType` FROM `hr_penaltytype` WHERE `IsDeleted` = 0;");
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    ddlType.DataSource = dt;

                    ddlType.DataTextField = "PenaltyType";
                    ddlType.DataValueField = "PTID";
                    ddlType.DataBind();
                }

            }


        }
    }
    protected void bid_Click(object sender, EventArgs e)
    {
        try
        {
            Editmode.Value = "1";
            LinkButton _fineID = sender as LinkButton;

            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT
  ID,
  hr_pen.Code,
  (SELECT NAME FROM hr_employeepersonaldetail WHERE Emp_No = TRIM(hr_pen.Code)) AS 'Employee',
flag,
TYPE,
hr_pen.Remarks,
FineDate,
amount,
pd.`BUID`,
sd.`SDID`,
sd.`ParentID`
FROM hr_penalty_fine hr_pen
INNER JOIN `hr_employeedepartmentdetails` dp ON dp.`Emp_No` =  hr_pen.Code
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` =dp.`DeptCode`
INNER JOIN `hr_parentdepartment` pd ON pd.`PDID` = sd.`ParentID`
  WHERE hr_pen.ID=@id
", new MySqlParameter("@id",_fineID.Text.Trim()));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        ResetControls(dt.Rows[0].Field<string>("flag").Equals("D", StringComparison.InvariantCultureIgnoreCase));
                        txtCode.Text = dt.Rows[0].Field<string>("ID");
                        ddlType.SelectedValue = dt.Rows[0].Field<string>("type");
                        if (dt.Rows[0].Field<string>("flag").Equals("E", StringComparison.InvariantCultureIgnoreCase))
                        {
                            rbEmployeeWise.Checked = true;
                            rbDepartmetWise.Checked = false;
                            // emp_CheckedChanged(null, null);
                          

                        }
                        else
                        {
                            rbEmployeeWise.Checked = false;
                            rbDepartmetWise.Checked = true;
                            ddlBU.SelectedValue = dt.Rows[0]["BUID"].ToString();
                            ddlBU_SelectedIndexChanged(null, null);
                            ddldept.SelectedValue = dt.Rows[0]["ParentID"].ToString();
                            ddldept_SelectedIndexChanged(null, null);
                            ddlSubDepartments.SelectedValue = dt.Rows[0]["SDID"].ToString();

                        }
                        txtempcode.Text = dt.Rows[0].Field<string>("code");
                        txtempdesc.Text = dt.Rows[0].Field<string>("Employee");
                        _requestDate.SelectedDate = dt.Rows[0].Field<DateTime>("FineDate");
                        txtReason.Text = dt.Rows[0].Field<string>("Remarks");
                        txtAmount.Text = dt.Rows[0].Field<decimal>("amount").ToString();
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
    private void ResetControls(bool isDepartmentWise)
    {
        if (isDepartmentWise)
        {
            //lblEntryType.InnerText = "Department";
            //ddldept.SelectedValue = "00";
            //ddldept.Visible = false;
            //txtempdesc.Visible = true;
            //txtempdesc.Enabled = false;
            //txtRequestDate.Enabled = false;
            //txtempcode.Visible = true;
            //txtempcode.Enabled = false;
            //rfvemp.Enabled = true;
            divEmployee.Visible = false;
            divDeptDDLS.Visible = true;
            rbEmployeeWise.Enabled = false;
            rbDepartmetWise.Enabled = false;
            rbDepartmetWise.Checked = true;
            rbEmployeeWise.Checked = false;
            txtReason.Enabled = false;
        }
        else
        {
            //lblEntryType.InnerText = "Employee";
            //ddldept.Visible = false;
            //txtempdesc.Visible = true;
            //txtempdesc.Enabled = true;
            //txtempcode.Visible = true;
            //txtempcode.Enabled = false;
            //rfvemp.Enabled = true;
            divEmployee.Visible = true;
            divDeptDDLS.Visible = false;
            txtRequestDate.Enabled = true;
            rbEmployeeWise.Enabled = true;
            rbDepartmetWise.Enabled = false;
            rbDepartmetWise.Enabled = true;
            rbEmployeeWise.Checked = true;
            txtReason.Enabled = true;
        }
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    private void ValidateInuptsInsert(MySqlConnection _connection)
    {

        if (rbEmployeeWise.Checked)
        {
            var validations = LCS.Exists(new List<Tuple<string, string>>(){                   
                Tuple.Create<string,string>("hr_penalty_fine","code=@code and FineDate=@FineDate and Remarks=@Remarks" )            
        }, _connection, new MySqlParameter[] {new MySqlParameter("@code",txtempcode.Text.Trim()),new MySqlParameter("@FineDate",_requestDate.SelectedDate),new MySqlParameter("@Remarks",txtReason.Text.Trim())
        });
            if (validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(string.Format("Emp_no: {0} has a same entry on the selected date.", txtempcode.Text.Trim()));
            }
        }
        else
        {
            var validations = LCS.Exists(new List<Tuple<string, string>>(){                   
                Tuple.Create<string,string>("hr_penalty_fine","flag=@flag and FineDate=@FineDate and Remarks=@Remarks")            
        }, _connection, new MySqlParameter[] {new MySqlParameter("@flag","D"),new MySqlParameter("@FineDate",_requestDate.SelectedDate),new MySqlParameter("@Remarks",txtReason.Text.Trim())
        });
            if (validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(string.Format("Department: {0} has a same entry on the selected date.", ddldept.SelectedItem.Text.Trim().ToDQuote()));
            }
            var listOfEmplyees = LCS.GetCurrentDepartmentEmployeesWithLoc(_connection, _requestDate.SelectedDate.Value,Convert.ToInt32( ddldept.SelectedValue.Trim()),Convert.ToInt32(ddlSubDepartments.SelectedValue.Trim()));
            if (listOfEmplyees != null)
            {
                if (listOfEmplyees.Count > 0)
                {
                    var sqlQuery = string.Format(@"SELECT perDet.EMP_NO,perdet.NAME FROM hr_penalty_fine inc INNER JOIN hr_employeepersonaldetail perDet ON trim(inc.code)=perDet.EMP_NO
WHERE trim(code) in ({0}) AND FineDate=@FineDate and Remarks=@Remarks
ORDER BY perDet.EMP_NO LIMIT 1 ",string.Join(",",listOfEmplyees.Keys.ToList<string>().Select(a => a.ToSQuote())));
                    List<MySqlParameter> _params = new List<MySqlParameter>(){                    
                    new MySqlParameter("@FineDate",_requestDate.SelectedDate.Value),
                    new MySqlParameter("@Remarks",txtReason.Text.Trim())
                    };
                    var resultSet = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, _params.ToArray());
                    if (resultSet != null)
                    {
                        if (resultSet.Rows.Count > 0)
                        {
                            throw new ArgumentException(string.Format("Emp_NO '{0}' : {1} has a same entry on the selected date.", resultSet.Rows[0]["EMP_NO"], resultSet.Rows[0]["NAME"].ToString().ToDQuote()));
                        }
                    }
                }
            }
        }



    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using(var con = DAL.GetConnection())
            {
                _transaction = con.BeginTransaction();
                /* Validation checking */
                ValidateInuptsInsert(con);

                string _penaltyID = LCS.GetID("hr_penalty_fine", "ID");
                StringBuilder sqlQuery = new StringBuilder();
                sqlQuery.Append(@"INSERT INTO hr_penalty_fine (ID,code,city_id,flag,type,FineDate,Remarks,CreatedBy,Created_Date,UpdatedBy,Updated_Date,amount)
VALUES  ");

                List<MySqlParameter> _params = new List<MySqlParameter>();
                Dictionary<string, string> currentEmployees = new Dictionary<string, string>();




                if(rbDepartmetWise.Checked)
                {

                    currentEmployees = LCS.GetCurrentDepartmentEmployeesWithLoc(con, _requestDate.SelectedDate.Value,Convert.ToInt32( ddldept.SelectedValue.Trim()), Convert.ToInt32(ddlSubDepartments.SelectedValue.Trim()));
                    int counter = 0;
                    foreach(var empKey in currentEmployees)
                    {

                        sqlQuery.Append("(");
                        int paramCount = _params.Count;
                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, (int.Parse(_penaltyID) + counter++).ToString("000000")));//auto Generated ID

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, empKey.Key));//empNo

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, empKey.Value));//CityID

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, "D"));//Flag

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, ddlType.SelectedValue ));//type



                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, _requestDate.SelectedDate.Value));//FineDate

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, txtReason.Text.Trim()));//Remarks          

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, StateHelper.userid));//createdBy

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, DateTime.Now));//createdDate
                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, StateHelper.userid));//UpdatedBy
                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, DateTime.Now));//UpdatedTime
                        sqlQuery.Append("@" + ++paramCount);
                        _params.Add(new MySqlParameter("@" + paramCount, decimal.Parse(txtAmount.Text.Trim())));//amount
                        sqlQuery.Append("),");
                    }
                    if(currentEmployees.Count > 0)
                    {
                        sqlQuery.Remove(sqlQuery.Length - 1, 1);
                        sqlQuery.Append(";");
                    }
                    else
                    {
                        throw new ArgumentException("There is no employee in selected department.");
                    }
                }
                else
                {
                    sqlQuery.Append("(@ID,@code,@city_id,@flag,@type,@FineDate,@Remarks,@CreatedBy,@Created_Date,@UpdatedBy,@Updated_Date,@amount);");
                    _params.AddRange(new List<MySqlParameter>()
                        {
                            new MySqlParameter("ID",_penaltyID.Trim()),    
    new MySqlParameter("@flag","E"),
    new MySqlParameter("@type",ddlType.SelectedValue),
    new MySqlParameter("@FineDate",_requestDate.SelectedDate.Value),
    new MySqlParameter("@Remarks",txtReason.Text.Trim()),
    new MySqlParameter("@CreatedBy",StateHelper.userid),
    new MySqlParameter("@Created_Date",DateTime.Now),
    new MySqlParameter("@UpdatedBy",StateHelper.userid),
    new MySqlParameter("@Updated_Date",DateTime.Now),
    new MySqlParameter("@amount",decimal.Parse(txtAmount.Text.Trim())),
                        });


                    _params.Add(new MySqlParameter("@code", txtempcode.Text.Trim()));
                    _params.Add(new MySqlParameter("@city_id", getcity(txtempcode.Text.Trim(), "E")));
                }


                int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, sqlQuery.ToString(), _params.ToArray());

                if(noOfRowsInserted == -1)
                {
                    throw new ArgumentException("Error while inserting data in the database.");
                }
                _transaction.Commit();
                getdata();
                buttonscheck();
                message("Record Saved Successfully", false);
                rbDepartmetWise.Focus();

            }
        }
        catch(ArgumentException ex)
        {

            try
            {
                if(_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch(Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            message(ex.Message, true);
        }
        catch(MySqlException ex)
        {
            try
            {
                if(_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch(Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Database Error", true);

        }
        catch(Exception ex)
        {
            try
            {
                if(_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch(Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }
    }
    private void ValidateInputsForUpdate(MySqlConnection _connection)
    {
        if (rbEmployeeWise.Checked)
        {
            var validations = LCS.Exists(new List<Tuple<string, string>>(){                   
                Tuple.Create<string,string>("hr_penalty_fine","code=@code and FineDate=@FineDate and Remarks=@Remarks and id<>@id" )            
        }, _connection, new MySqlParameter[] {new MySqlParameter("@code",txtempcode.Text.Trim()),new MySqlParameter("@FineDate",_requestDate.SelectedDate),new MySqlParameter("@Remarks",txtReason.Text.Trim()),new MySqlParameter("@id",txtCode.Text.Trim())
        });
            if (validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(string.Format("Emp_no: {0} has a same entry on the selected date.", txtempcode.Text.Trim()));
            }
        }
        //        else
        //        {

        //            var validations = LCS.Exists(new List<Tuple<string, string>>(){                   
        //                Tuple.Create<string,string>("hr_penalty_fine","flag=@flag and FineDate=@FineDate and Remarks=@Remarks and id<>@id")            
        //        
        //        }, _connection, new MySqlParameter[] {new MySqlParameter("@flag","D"),new MySqlParameter("@FineDate",_requestDate.SelectedDate),new MySqlParameter("@Remarks",txtReason.Text.Trim()),new MySqlParameter("@id",txtCode.Text.Trim())
        //        
        //        });

        //            if(validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
        //            {
        //                throw new ArgumentException(string.Format("Department: {0} has a same entry on the selected date.", ddldept.SelectedItem.Text.Trim().ToDQuote()));
        //            }

        //            var listOfEmplyees = LCS.GetCurrentDepartmentEmployeesWithLoc(_connection, _requestDate.SelectedDate.Value, ddldept.SelectedValue.Trim());
        //            if(listOfEmplyees != null)
        //            {
        //                if(listOfEmplyees.Count > 0)
        //                {
        //                    var sqlQuery = string.Format(@"SELECT perDet.EMP_NO,perdet.NAME FROM hr_penalty_fine inc INNER JOIN hr_employeepersonaldetail perDet ON trim(inc.code)=perDet.EMP_NO
        //WHERE trim(code) in ({0}) AND FineDate=@FineDate and Remarks=@Remarks and inc.id<>@id
        //ORDER BY perDet.EMP_NO LIMIT 1 ", string.Join(",", listOfEmplyees.Keys.ToList<string>().Select(a => a.ToSQuote())));
        //                    List<MySqlParameter> _params = new List<MySqlParameter>(){                    
        //                    new MySqlParameter("@FineDate",_requestDate.SelectedDate.Value)
        //                    ,new MySqlParameter("@Remarks",txtReason.Text.Trim())
        //                    ,new MySqlParameter("@id",txtReason.Text.Trim())
        //                    };
        //                    var resultSet = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, _params.ToArray());
        //                    if(resultSet != null)
        //                    {
        //                        if(resultSet.Rows.Count > 0)
        //                        {
        //                            throw new ArgumentException(string.Format("Emp_NO '{0}' : {1} has a same entry on the selected date.", resultSet.Rows[0]["EMP_NO"], resultSet.Rows[0]["NAME"].ToString().ToDQuote()));
        //                        }
        //                    }
        //                }
        //            }
        //        }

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


                string _sqlQuery = @"UPDATE hr_penalty_fine 
SET
  code =@code
 ,city_id = @city_id
 ,flag =@flag
,type =@type
 ,FineDate =@FineDate
 ,Remarks =@Remarks
 ,CreatedBy =@CreatedBy
 ,Created_Date = @Created_Date
 ,UpdatedBy =@UpdatedBy
 ,Updated_Date =@Updated_Date
,amount=@amount
WHERE
  ID =@ID
;
";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@ID",txtCode.Text.Trim()),    
    new MySqlParameter("@flag",rbDepartmetWise.Checked?"D":"E"),
    new MySqlParameter("@type",ddlType.SelectedValue),
    new MySqlParameter("@FineDate",_requestDate.SelectedDate.Value),
    new MySqlParameter("@Remarks",txtReason.Text.Trim()),
    new MySqlParameter("@CreatedBy",StateHelper.userid),
    new MySqlParameter("@Created_Date",DateTime.Now),
    new MySqlParameter("@UpdatedBy",StateHelper.userid),
    new MySqlParameter("@Updated_Date",DateTime.Now),
    new MySqlParameter("@amount",decimal.Parse(txtAmount.Text.Trim())),
                        };


                if (rbDepartmetWise.Checked)
                {
                    _sqlQuery = @"UPDATE   hr_penalty_fine SET      Amount = @Amount,    UpdatedBy = @UpdatedBy,  Updated_Date = @Updated_Date WHERE ID =@ID;";
                    paramaters.Add(new MySqlParameter("@code", txtempcode.Text.Trim()));
                }
                else
                {
                    paramaters.Add(new MySqlParameter("@code", txtempcode.Text.Trim()));
                    paramaters.Add(new MySqlParameter("@city_id", getcity(txtempcode.Text.Trim(), rbDepartmetWise.Checked ? "D" : "E")));
                }


                LogChanges(con,"U");
                int updatedRecords = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

                if (updatedRecords == -1)
                {
                    throw new ArgumentException("Error while updating data in the database");
                }
                _transaction.Commit();
                ResetControls(false);
                getdata();
                buttonscheck();
                message("Record updated Successfully", false);

            }
        }
        catch (ArgumentException ex)
        {

            try
            {
                if (_transaction != null)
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
                if (_transaction != null)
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
                if (_transaction != null)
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
    private void LogChanges(MySqlConnection con,string OptType)
    {
        /* Recording Changes*/

        var _params = new List<MySqlParameter>() {
                    new MySqlParameter("@ID",txtCode.Text.Trim()),                                        
                    new MySqlParameter("@code",txtempcode.Text.Trim())                   
                    
                };
        





            LCS.AuditChanges(con,"hr_penalty_fine",OptType,_params.ToArray());

    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {


                _transaction = con.BeginTransaction();
                if (LCS.CheckReferences("hr_penalty_fine", new Dictionary<string, object> { { "ID", txtCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from hr_penalty_fine where ID = @ID";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@ID",txtCode.Text.Trim()),
                        };
                LogChanges(con,"D");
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
                if (_transaction != null)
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
                if (_transaction != null)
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
                DataTable _dataTable = (DataTable) Session[page_id];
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
            Label _fineDate = (Label)e.Row.FindControl("lblFineDate");



            if (_fineDate != null)
            {
                if (!string.IsNullOrEmpty(_fineDate.Text))
                {
                    _fineDate.Text = DateTime.Parse(_fineDate.Text.Trim()).ToString("dd/MM/yyyy");
                }

            }
        }
    }
    protected void dept_CheckedChanged(object sender, EventArgs e)
    {
        //lblEntryType.InnerText = "Department";
        ddldept.SelectedValue = "0";
       // ddldept.Visible = true;
        rbDepartmetWise.Checked = true;
        rbEmployeeWise.Checked = false;
        divEmployee.Visible = false;
        divDeptDDLS.Visible = true;
        //txtempdesc.Visible = false;
        //txtempcode.Visible = false;
        //rfvdept.Enabled = true;
        //rfvemp.Enabled = false;
        // trUploader.Visible = false;
       // btnBulkUpload.Visible = false;
    }
    protected void emp_CheckedChanged(object sender, EventArgs e)
    {
        //lblEntryType.InnerText = "Employee";
        txtempdesc.Text = "";
        txtempcode.Text = "";
        rbEmployeeWise.Checked = true;
        rbDepartmetWise.Checked = false;
        divEmployee.Visible = true;
        divDeptDDLS.Visible = false;
        //ddldept.Visible = false;
        //txtempdesc.Visible = true;
        //txtempcode.Visible = true;
        //rfvdept.Enabled = false;
        //rfvemp.Enabled = true;
        //trUploader.Visible = StateHelper.isAdmin != null && StateHelper.isAdmin == "1" ? true : false;
        //btnBulkUpload.Visible = StateHelper.isAdmin != null && StateHelper.isAdmin == "1" ? true : false;
        txtempdesc.Focus();
    }
    protected void txtempdesc_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtempdesc.Text.Trim());
            if (result != null)
            {
                if (result.Length == 2)
                {


                    if (result[0].Split('~').Count() == 2)
                    {
                        if (LCS.CheckEmployeeExistencePenalty(result[0].Split('~')[1], result[1]))
                        {
                            txtempdesc.Text = result[0].Split('~')[1];
                            txtempcode.Text = result[1];
                            ddlType.Focus();
                        }
                        else
                        {
                            txtempdesc.Clear();
                            txtempcode.Clear();
                            txtempdesc.Focus();
                        }
                    }
                    else
                    {
                        txtempdesc.Clear();
                        txtempcode.Clear();
                        txtempdesc.Focus();
                    }
                }
                else
                {
                    txtempdesc.Clear();
                    txtempcode.Clear();
                    txtempdesc.Focus();
                }
            }
            else
            {
                txtempdesc.Clear();
                txtempcode.Clear();
                txtempdesc.Focus();
            }
        }
        catch
        {
            //do nothing.
        }
    }
    protected string getcity(string id, string flag)
    {
        string query = "";
        using (var con = DAL.GetConnection())
        {
            if (flag == "E")
            {
                query = "SELECT he.P_CITY_CODE FROM hr_employeepersonaldetail he WHERE he.EMP_NO='" + id + "'";
            }
            else
            {
                query = "SELECT hd.city_id FROM hr_department hd WHERE hd.Code='" + id + "'";
            }
            var result = DAL.ExecuteDataTable(con, CommandType.Text, query);
            if (result != null && result.Rows.Count > 0)
            {
                return result.Rows[0][0].ToString();
            }
            else
            {
                throw new ArgumentException("Employee or Deparment City has not defined yet.");
            }

        }

    }
    protected void btnClearSearch_Click(object sender,EventArgs e)
    {
        try
        {
            getdata();
            txtsearch.Clear();
            ddlsearch.SelectedIndex = 0;
            Editmode.Value="0";
            buttonscheck();
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
        }
    }
    protected void bulkExtraFile_UploadComplete(object sender, AjaxControlToolkit.AjaxFileUploadEventArgs e)
    {
        try
        {
            StateHelper.SignatureFilePath = Server.MapPath("ExcelFiles\\" + e.FileName);
            if (!Directory.Exists(Server.MapPath(@"ExcelFiles")))
            {
                Directory.CreateDirectory(Server.MapPath(@"ExcelFiles"));
            }

            if (!Path.GetExtension(StateHelper.SignatureFilePath).Equals(".csv", StringComparison.InvariantCultureIgnoreCase))
            {
                File.Delete(StateHelper.SignatureFilePath);
                StateHelper.SignatureFilePath = null;
                throw new ArgumentException("File should have  .csv extension.");
            }
            if (e.FileSize > (10000000))
            {
                File.Delete(StateHelper.SignatureFilePath);
                StateHelper.SignatureFilePath = null;

                ScriptManager.RegisterStartupScript(this, this.GetType(), "Wolla", "alert('File Size should be less than 10 MB.');", true);
            }

            if (File.Exists(StateHelper.SignatureFilePath))
            {
                File.Delete(StateHelper.SignatureFilePath);
            }
            bulkExtraFile.SaveAs(StateHelper.SignatureFilePath);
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
    protected void btnBulkUpload_Click(object sender, EventArgs e)
    {

        if (StateHelper.SignatureFilePath != null)
        {
            int row = 0;
            bool isFormatCorrect = true;
            using (var reader = new StreamReader(StateHelper.SignatureFilePath))
            {

                while (!reader.EndOfStream)
                {
                    BulkInsertionEmpPenaltyRecords objModel = new BulkInsertionEmpPenaltyRecords();
                    var line = reader.ReadLine();
                    var values = line.Split(',');
                    if (values.Length != 5)
                    {
                        isFormatCorrect = false;
                        break;
                    }

                    if (row == 0)
                    {
                        row++;
                        continue;
                    }

                    row++;
                    try
                    {

                        objModel.RowNumber = row;
                        objModel.EmpNO = (values[0] == string.Empty) ? null : values[0].PadLeft(14, '0');
                        objModel.FineDate = (string.IsNullOrEmpty(values[1])) ? string.Empty : values[1].ToString();
                        objModel.PenaltyType = (values[2] == string.Empty) ? null : values[2];
                        objModel.amount = (string.IsNullOrEmpty(values[3])) ? 0 : Convert.ToDouble(values[3]);
                        objModel.Comments = (values[4] == string.Empty) ? null : values[4];

                        EmpPenaltyList.Add(objModel);
                    }
                    catch (Exception ex)
                    {
                        isFormatCorrect = false;
                        break;
                    }



                }
            }
            if (isFormatCorrect)
            {
                MySqlTransaction _transaction = null;
                try
                {
                    using (var con = DAL.GetConnection())
                    {
                        //if (ValidateInuptsInsertForBulk())
                        //{

                        //}
                        

                        _transaction = con.BeginTransaction();
                        StringBuilder sb = new StringBuilder();
                        string tranDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:MM:ss");
                        // ValidateInuptsForInsertion(con);
                        for (int i = 0; i < EmpPenaltyList.Count; i++)
                        {
                           
                           // string _penaltyID = LCS.GetID("hr_penalty_fine", "ID");
                            string _sqlQuery = @"
SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(ID)+ 1),6) AS ID FROM `hr_penalty_fine`);
Set @CityId = (SELECT he.P_CITY_CODE FROM hr_employeepersonaldetail he WHERE he.EMP_NO='" + EmpPenaltyList[i].EmpNO + "');" +
" INSERT INTO hr_penalty_fine (ID,code,city_id,flag,type,FineDate,Remarks,CreatedBy,Created_Date,UpdatedBy,Updated_Date,amount)" +
" VALUES(@CID,'" + EmpPenaltyList[i].EmpNO + "',@CityId,'E'," + EmpPenaltyList[i].PenaltyType + ",'" + Convert.ToDateTime(EmpPenaltyList[i].FineDate).ToString("yyyy-MM-dd") + "','" + EmpPenaltyList[i].Comments + "'," +
"'" + StateHelper.userid + "','" + tranDateTime + "', '" + StateHelper.userid + "','" + tranDateTime + "',"+ EmpPenaltyList[i].amount + ") ;";

                                /*  @ID,@code,@city_id,@flag,@type,@FineDate,@Remarks,@CreatedBy,@Created_Date,@UpdatedBy,@Updated_Date,@amount) ;";
                                  List<MySqlParameter> paramaters = new List<MySqlParameter>()
                              {
                               new MySqlParameter("ID",_penaltyID.Trim()),
                               new MySqlParameter("@code" ,EmpPenaltyList[i].EmpNO),
                               new MySqlParameter("@city_id", getcity(EmpPenaltyList[i].EmpNO, "E")),
                               new MySqlParameter("@flag","E"),
                               new MySqlParameter("@type",EmpPenaltyList[i].PenaltyType),
                               new MySqlParameter("@FineDate",EmpPenaltyList[i].FineDate),
                               new MySqlParameter("@Remarks",EmpPenaltyList[i].Comments),
                               new MySqlParameter("@CreatedBy",StateHelper.userid),
                               new MySqlParameter("@Created_Date",DateTime.Now),
                               new MySqlParameter("@UpdatedBy",StateHelper.userid),
                               new MySqlParameter("@Updated_Date",DateTime.Now),
                               new MySqlParameter("@amount",decimal.Parse(EmpPenaltyList[i].amount.ToString())),
                              }; */

                            sb.Append(_sqlQuery);
                          
                        }
                        int noOfRowsInserted = DAL.ExecuteNonQuery(_transaction, CommandType.Text, sb.ToString());

                        if (noOfRowsInserted <=0)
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
            else
            {
                message("File is not in correct format! Please review sample file.", true);
               // throw new ArgumentException("File is not in correct format! Please review sample file.");
            }
        }
        else
        {
            message("Please Upload File In CSV Formate.", true);
            // throw new ArgumentException("File is not in correct format! Please review sample file.");
        }
    }

    protected void btnBulkDelete_Click(object sender, EventArgs e)
    {
        
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT * FROM (
SELECT COUNT(pn.`code`) AS Records,u.`userID`, u.username AS `CreatedBy`,Created_Date
FROM  `hr_penalty_fine` pn 
INNER JOIN `lcs_users` u ON u.`userID` = pn.`CreatedBy`
WHERE  DATE(`Created_Date`) >= DATE_FORMAT(CURDATE(), '%Y-%m-01') - INTERVAL 2 MONTH
AND pn.`Remarks` <> 'Carry Forward'
GROUP BY  Created_Date ,pn.`CreatedBy`) AS xb WHERE xb.Records >1 ORDER BY xb.Created_Date DESC;");
            if (dt != null)
            {
          
                BDRepeater.DataSource = dt;
                BDRepeater.DataBind();
              RegisterPostBackControl();

            }
      

        }
    }

    protected void BDRepeater_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName=="Download")
        {
            using (var con = DAL.GetConnection())
            {
                string queryFileDownlaod = $@"SELECT p.`ID`,p.`code`,DATE(p.`FineDate`) AS FineDate
                                                                            ,p.`Remarks`,p.`CreatedBy`,p.`Created_Date`,p.`amount` 
                                                                            FROM `hr_penalty_fine` p 
                                                                            WHERE Created_Date = '{e.CommandArgument.ToString().Split(',')[1]}' AND CreatedBy = '{e.CommandArgument.ToString().Split(',')[0]}'; ";
                    DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, queryFileDownlaod);
                if (dt != null && dt.Rows.Count>0)
                {

                    LCS.ExportToExcel(dt, Response, $"Penalty Records({e.CommandArgument.ToString().Split(',')[1]})", Context, "", "");

                }


            }
        }
       else if (e.CommandName == "Delete")
        {
            using (var con = DAL.GetConnection())
            {
                string queryFileDel = $@"Delete  FROM `hr_penalty_fine`   WHERE Created_Date = '{e.CommandArgument.ToString().Split(',')[1]}' AND CreatedBy = '{e.CommandArgument.ToString().Split(',')[0]}' AND `Remarks` <> 'Carry Forward'; ";
                int rowsAffected = DAL.ExecuteNonQuery(con, CommandType.Text, queryFileDel);
                btnBulkDelete_Click(null,null);
                message(rowsAffected + " Record Delete Successfully", false);
            }
        }
    }

    protected void ddlBU_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindParentDept();


    }
    protected void ddldept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}

class BulkInsertionEmpPenaltyRecords
{
    public int RowNumber { get; set; }
    public string EmpNO { get; set; }
    public string FineDate { get; set; }
    public string PenaltyType { get; set; }
    public double amount { get; set; }
    public string Comments { get; set; }


}