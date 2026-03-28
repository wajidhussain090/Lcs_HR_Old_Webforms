using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class Jobs
 : Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (new List<string> { "126", "159", "135", "125", "147","163", "166","171" }.Contains(StateHelper.userid))
        {
            Label title = (Label)Master.FindControl("_pageTitle");
            title.Text = "Designations";
            DataRow dr = LCS.checkrights("002", "002", "002"); page_id = "002002002";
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
        else
        {
            Response.Redirect("~/home.aspx", false); Context.ApplicationInstance.CompleteRequest();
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
            DataTable dt = (DataTable)Session[page_id];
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
            if (dv.Count == 0)
            {
                dv = dt.DefaultView;
                message("Record not found.", true);
            }
            dg1.DataSource = dv;
            dg1.DataBind();
            //Session[page_id] = dv.ToTable();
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
        if (ModeUpdate.Value == "0")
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

    private void BindGridData(MySqlConnection con)
    {
        var sqlQuery = @"SELECT `Code`,`FullName`,`ShortName`,`Level`FROM `hr_jobs` order by Code desc";
       
        sqlQuery = @"SELECT J.`Code`,J.`FullName`,J.`ShortName`,J.`Level`, d.`PDID`,
	                        d.`PDName`,sd.`SDID`, sd.`FullName` AS SDName, j.`IsEligible`
	                        FROM `hr_jobs` j
                                      INNER JOIN hr_designationmapping dm ON dm.`DesignationId` = j.`Code`
                                      INNER JOIN `hr_parentdepartment` d ON d.`PDID` = dm.`PDeptId`
                                      INNER JOIN hr_subdepartment sd ON sd.`ParentID` = d.`PDID`
                                      AND sd.`SDID`= dm.`SDeptId`
                            ORDER BY CODE DESC";

        /* Binding Grid */
        DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
        if (dt != null)
        {
            if (dt.Rows.Count == 0)
            {
                dt.Rows.Add(dt.NewRow());
            }
        }
        dg1.DataSource = dt;
        dg1.DataBind();
        Session[page_id] = dt;
    }


    protected void getdata()
    {

        txtJobCode.Text = "Auto Generated";
        txtFullName.Text = "";
        txtShortName.Text = "";
        txtLevel.Text = "";


        ModeUpdate.Value = "0";

        try
        {
            using (var con = DAL.GetConnection())
            {
                BindGridData(con);
                BindparentDepartment(con);
            }
        }
        catch (Exception)
        {
            throw new ArgumentException("Error while fetching data from database.");
        }

    }

    protected void BindparentDepartment(MySqlConnection con)
    {
        DataTable dtParentDept = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT PDID,PDName FROM `hr_parentdepartment` WHERE `IsDeleted` = 0;");
        if (dtParentDept != null)
        {
            ddlParentDept.DataTextField = "PDName";
            ddlParentDept.DataValueField = "PDID";
            ddlParentDept.DataSource = dtParentDept;
            ddlParentDept.DataBind();
            ddlParentDept.Items.Insert(0, new ListItem("Please Select", "0"));
        }
    }

    protected void lnkCode_Click(object sender, EventArgs e)
    {
        try
        {

            LinkButton lnkbtnBankBookID = (LinkButton)sender;

            string _jobCode = lnkbtnBankBookID.Text.Trim();
            Label _level = (Label)lnkbtnBankBookID.FindControl("lblLevel");
            Label _FullName = (Label)lnkbtnBankBookID.FindControl("lblFullName");
            Label _ShortName = (Label)lnkbtnBankBookID.FindControl("lblShortName");
            Label _PDID = (Label)lnkbtnBankBookID.FindControl("lbl_PDepID");
            Label _DepName = (Label)lnkbtnBankBookID.FindControl("lbl_Department");
            Label _SDID = (Label)lnkbtnBankBookID.FindControl("lbl_SDepID");
            Label _SDepName = (Label)lnkbtnBankBookID.FindControl("lbl_SubDepartment");
            Label _IsEligible = (Label)lnkbtnBankBookID.FindControl("lblIsEligible");

            ModeUpdate.Value = "1";

            txtJobCode.Text = _jobCode;
            txtFullName.Text = _FullName.Text.Trim();
            txtShortName.Text = _ShortName.Text.Trim();
            txtLevel.Text = _level.Text.Trim();
            ddlParentDept.SelectedValue = _PDID.Text.ToString();
            ddlParentDept.SelectedItem.Text = _DepName.Text.ToString();
            BindSubDept();
            ddlSubDepartments.SelectedValue = _SDID.Text.ToString();
            ddlSubDepartments.SelectedItem.Text = _SDepName.Text.ToString();
            buttonscheck();
            int isEligible = int.Parse(_IsEligible.Text.ToString());
            if (isEligible == 1) { IsEligibleCheck.Checked = true; }
            else { IsEligibleCheck.Checked = false; }
        }
        catch (Exception ex)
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
            if (ddlParentDept.SelectedValue == "0" || ddlSubDepartments.SelectedValue == "0")
            { throw new ArgumentException("Please Select Parent and Sud Department...!!!"); }
            MySqlTransaction trans_personaldetail = null;
            using (var con = DAL.GetConnection())
            {
                trans_personaldetail = con.BeginTransaction();
            //    ValidateInuptsInsert(con);
                string _jobCode = LCS.GetID("hr_jobs", "Code");
                string _insertQuery = @"INSERT INTO hr_jobs 
                                        VALUES
                                          (
                                            @Code,
                                            @FullName,
                                            @ShortName,
                                            @Level,
                                            @CreatedBy,
                                            @Created_Date,
                                            @UpdatedBy,
                                            @Updated_Date,
                                            @IsEligible
                                          ) ;

                                       INSERT INTO hr_designationmapping (`PDeptId`,`SDeptId`,`DesignationId`) VALUES (@PDeptID,@SDeptID, @Code);
                                       ";




                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                             new MySqlParameter("@Code",_jobCode),
                             new MySqlParameter("@FullName",txtFullName.Text.Trim()),
                             new MySqlParameter("@ShortName",txtShortName.Text.Trim()),
                             new MySqlParameter("@Level",txtLevel.Text.Trim()),
                             new MySqlParameter("@CreatedBy",StateHelper.userid),
                             new MySqlParameter("@Updated_Date",DateTime.Now),
                             new MySqlParameter("@UpdatedBy",StateHelper.userid),
                             new MySqlParameter("@Created_Date",DateTime.Now),
                             new MySqlParameter("@PDeptID",ddlParentDept.SelectedValue.ToString()),
                             new MySqlParameter("@SDeptID",ddlSubDepartments.SelectedValue.ToString()),
                             new MySqlParameter("@IsEligible",IsEligibleCheck.Checked ? 1 : 0)
                        };

                //string[] bulkstring_query = new string[] { "" };
                //bulkstring_query = _insertQuery.Split(';');


                if (DAL.ExecuteNonQuery(trans_personaldetail, CommandType.Text, _insertQuery, paramaters.ToArray()) > 0)
                {
                    trans_personaldetail.Commit();
                    getdata();
                    buttonscheck();
                    message("Record Saved Successfully", false);
                    //message("Employee has been Saved Successfully... Emp No :(" + _empNo + ")", false);
                }
                else { throw new ArgumentException("Error while inserting data in the System."); }

                //int NoOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, _insertQuery, paramaters);

                //if (NoOfRowsInserted == -1)
                //{
                //    throw new ArgumentException("Error while inserting data in the database.");
                //}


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
    #region Custom Functions

    private void ValidateInuptsInsert(MySqlConnection con)
    {
        MySqlParameter[] _parameters ={
        new MySqlParameter("@FullName",txtFullName.Text.Trim()),
        new MySqlParameter("@ShortName",txtShortName.Text.Trim())

        };

        var _dataSet = LCS.Exists(
            new List<Tuple<string, string>>
            {
                Tuple.Create("hr_jobs","FullName=@FullName"),
                Tuple.Create("hr_jobs","ShortName=@ShortName")

            }, con, _parameters
            );

        if (_dataSet != null)
        {

            if (_dataSet.Tables[0].Rows[0][0].ToString() == "1")
            {
                txtFullName.Focus();
                throw new ArgumentException("Full Name already exists in database.");
            }
            if (_dataSet.Tables[1].Rows[0][0].ToString() == "1")
            {
                txtShortName.Focus();
                throw new ArgumentException("Short Name already exists in database.");
            }

        }


    }
    private void ValidateInputsForUpdate(MySqlConnection _connection)
    {

        MySqlParameter[] _parameters ={
        new MySqlParameter("@code",txtJobCode.Text.Trim()),
        new MySqlParameter("@FullName",txtFullName.Text.Trim()),
        new MySqlParameter("@ShortName",txtShortName.Text.Trim())

        };


        var _dataSetResults = LCS.Exists(
            new List<Tuple<string, string>>{
                Tuple.Create("hr_jobs","FullName=@FullName and code<>@code"),
                Tuple.Create("hr_jobs","ShortName=@ShortName and code<>@code")
            }
        , _connection, _parameters);

        if (_dataSetResults != null)
        {

            if (_dataSetResults.Tables[0].Rows[0][0].ToString() == "1")
            {
                txtFullName.Focus();
                throw new ArgumentException("Full Name already exists in database.");
            }
            if (_dataSetResults.Tables[1].Rows[0][0].ToString() == "1")
            {
                txtShortName.Focus();
                throw new ArgumentException("Short Name already exists in database.");
            }

        }
    }
    #endregion
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {

            string _sqlQuery = @" UPDATE 
                                  hr_jobs 
                                SET  
                                  FullName = @FullName,
                                  ShortName = @ShortName,
                                  Level = @Level,
                                  UpdatedBy = @UpdatedBy,
                                  Updated_Date = @Updated_Date, 
                                  IsEligible =@IsEligible  
                                WHERE Code = @Code ;
                                UPDATE hr_designationmapping SET PDeptId = @PDeptId, SDeptId= @SDeptId WHERE DesignationId = @Code;";

            MySqlTransaction trans_personaldetail = null;
            using (var _connection = DAL.GetConnection())
            {
                trans_personaldetail = _connection.BeginTransaction();
                ValidateInputsForUpdate(_connection);
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                        new MySqlParameter("@Code",txtJobCode.Text.Trim()),
                        new MySqlParameter("@FullName",txtFullName.Text.Trim()),
                        new MySqlParameter("@ShortName",  txtShortName.Text.Trim()),
                        new MySqlParameter("@Level",  txtLevel.Text.Trim()),
                        new MySqlParameter("@UpdatedBy",StateHelper.userid),
                        new MySqlParameter("@Updated_Date",DateTime.Now),
                        new MySqlParameter("@PDeptId",ddlParentDept.SelectedValue.ToString()),
                        new MySqlParameter("@SDeptId",ddlSubDepartments.SelectedValue.ToString()),
                        new MySqlParameter("@IsEligible",IsEligibleCheck.Checked ? 1 : 0)
                        };

                int noOfRowsUpdated = DAL.ExecuteNonQuery(_connection, CommandType.Text, _sqlQuery, paramaters);

                //if (noOfRowsUpdated == -1)
                //{
                //    throw new ArgumentException("Error while updating data in the database");
                //}
                //getdata();
                //buttonscheck();
                //message("Record updated Successfully", false);

                string[] bulkstring_query = new string[] { "" };
                bulkstring_query = _sqlQuery.Split(';');


                if (DAL.ExecuteNonQuery(trans_personaldetail, CommandType.Text, bulkstring_query, paramaters.ToArray()) >= 1)
                {
                    getdata();
                    buttonscheck();
                    message("Record updated Successfully", false);
                    //message("Employee has been Saved Successfully... Emp No :(" + _empNo + ")", false);
                }
                else { throw new ArgumentException("Error while updating data in the database"); }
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


    protected void btndelete_Click(object sender, EventArgs e)
    {
        try
        {
            MySqlTransaction trans_personaldetail = null;
            using (var _connection = DAL.GetConnection())
            {
                trans_personaldetail = _connection.BeginTransaction();

                string deleteQuery = @"DELETE FROM hr_jobs WHERE Code = @Code; DELETE FROM hr_designationmapping WHERE DesignationID = @Code";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@Code",txtJobCode.Text.Trim())
                        };

                if (LCS.CheckReferences("hr_jobs", new Dictionary<string, object> { { "Code", txtJobCode.Text.Trim() } }))
                {
                    throw new ArgumentException("Cannot delete selected record.");
                }

                string[] bulkstring_query = new string[] { "" };
                bulkstring_query = deleteQuery.Split(';');


                if (DAL.ExecuteNonQuery(trans_personaldetail, CommandType.Text, bulkstring_query, paramaters.ToArray()) == 1)
                {
                    getdata();
                    buttonscheck();
                    message("Record deleted successfully", false);
                }
                else { throw new ArgumentException("Error while deleting data in the database"); }

                //int noOfRowsDeleted = DAL.ExecuteNonQuery(_connection, CommandType.Text, deleteQuery, paramaters);

                //if (noOfRowsDeleted == -1)
                //{
                //    throw new ArgumentException("Error while deleting data in the database");
                //}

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
            message("Unknown Error", true);
        }

    }

    private void BindSubDept()
    {
        using (var con = DAL.GetConnection())
        {

            var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(ddlParentDept.SelectedValue.Trim()), true);


            ddlSubDepartments.DataTextField = "FullName";
            ddlSubDepartments.DataValueField = "SDID";
            ddlSubDepartments.DataSource = SubDeptList;
            ddlSubDepartments.DataBind();


        }
    }

    protected void ddlParentDept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}