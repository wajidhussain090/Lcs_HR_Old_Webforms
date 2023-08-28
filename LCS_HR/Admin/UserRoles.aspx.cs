using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class UserRoles : Page
{
    #region Common Function

    protected void getdata()
    {

        txtRoleID.Text = "Auto Generated";


        txtRoleDescription.Text = "";
        txtRemarks.Text = "";
        ModeUpdate.Value = "0";

        try
        {
            using (var con = DAL.GetConnection())
            {
                var sqlQuery = @"
     SELECT RoleID,Description,Remarks FROM
        lcs_users_roles AS t0;
    ";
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
        }
        catch (Exception)
        {
            throw new ArgumentException("Error while fetching data.");
        }

    }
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
        }
        catch (ArgumentException ex)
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
            btnsave.Enabled = true;
        }
        else
        {
            btnupdate.Enabled = true;
            btndelete.Enabled = true;
        }
    }

    #endregion
    #region Custom Functions

    private void ValidateUserInputs(MySqlConnection con)
    {
        string __sqlQuery = "";
        List<MySqlParameter> _parameters = new List<MySqlParameter>{
        new MySqlParameter("@description",txtRoleDescription.Text.Trim())       
		
		};

        if (ModeUpdate.Value == "1")
        {
            _parameters.Add(new MySqlParameter("@RoleID", txtRoleID.Text.Trim()));
            __sqlQuery = @"
	
select if(exists(select description from lcs_users_roles where description=@description and RoleID<>@RoleID limit 1),1,0);

";
        }
        else
        {

            __sqlQuery = @"
	
select if(exists(select description from lcs_users_roles where description=@description limit 1),1,0);

";
        }
        var dataReader = DAL.ExecuteReader(con, CommandType.Text, __sqlQuery, _parameters.ToArray());
        if (dataReader != null)
        {
            using (dataReader)
            {
                dataReader.Read();

                if (dataReader.GetInt32(0) == 1)
                {

                    txtRoleDescription.Focus();
                    throw new ArgumentException("Description already exists in database.");

                }
            }
        }
    }

    #endregion
    #region Events

    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                ValidateUserInputs(con);
                string _roleID = LCS.GetID("lcs_users_roles", "roleid ");

                string _insertQuery = @"
INSERT INTO lcs_users_roles
VALUES
(
@RoleID,
@Description,
@Remarks
)
";
                MySqlParameter[] paramaters = new MySqlParameter[]
						{
new MySqlParameter("@RoleID",_roleID),
new MySqlParameter("@Description",txtRoleDescription.Text.Trim()),
new MySqlParameter("@Remarks",txtRemarks.Text.Trim())
						};
                int i = DAL.ExecuteNonQuery(con, CommandType.Text, _insertQuery, paramaters);

                if (i == -1)
                {
                    throw new ArgumentException("Error while inserting data in the database.");
                }
                getdata();
                buttonscheck();
                message("Record Saved Successfully", false);
            }
        }
        catch (ArgumentException ex)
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

    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl,false);
Context.ApplicationInstance.CompleteRequest();
    }
    protected void lnkCode_Click(object sender, EventArgs e)
    {
        try
        {

            LinkButton lnkbtnBankBookID = (LinkButton)sender;
            var _RoleIDDescription = (Label)lnkbtnBankBookID.FindControl("lblDescription");
            var _RoleRemarks = (Label)lnkbtnBankBookID.FindControl("lblRemarks");
            ModeUpdate.Value = "1";
            txtRoleID.Text = lnkbtnBankBookID.Text.Trim();
            txtRoleDescription.Text = _RoleIDDescription.Text.Trim() ?? "";
            txtRemarks.Text = _RoleRemarks.Text.Trim() ?? "";
            buttonscheck();
        }
        catch (Exception)
        {
            message("Error while fetching data.", true);
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] != null && StateHelper.roleDesc == "Administrator")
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

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "User Roles";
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
        catch (Exception)
        {
            message("Unknown Error.", true);
        }

    }


    protected void btndelete_Click(object sender, EventArgs e)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {



                string qry = @"delete from lcs_users_roles where RoleID= @RoleID";
                MySqlParameter[] paramaters = new MySqlParameter[]
						{
						  new MySqlParameter("@RoleID",txtRoleID.Text.Trim()),
						};

                int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                if (i == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                getdata();
                buttonscheck();
                message("Record deleted Successfully", false);
            }
        }
        catch (ArgumentException ex)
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
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {



            string _sqlQuery = @" 
UPDATE lcs_users_roles
SET
Description = @Description,
Remarks=@Remarks
WHERE RoleID =@RoleID;
";

            using (var con = DAL.GetConnection())
            {

                ValidateUserInputs(con);
                MySqlParameter[] paramaters = new MySqlParameter[]
						{
                         new MySqlParameter("@Description",txtRoleDescription.Text.Trim()),
                         new MySqlParameter("@RoleID",txtRoleID.Text.Trim()),
                         new MySqlParameter("@Remarks",txtRemarks.Text.Trim())
                                                
						};
                int i = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters);

                if (i == -1)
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
    #endregion




}