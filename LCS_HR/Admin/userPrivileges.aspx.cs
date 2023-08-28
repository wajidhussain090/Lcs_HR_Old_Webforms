using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.UI;
using System.Text;



public partial class userPrivileges : Page
{
    #region Common Function

    protected void getdata()
    {

        try
        {
            ModeUpdate.Value = "0";
            btnsave.Enabled = false;


            DataTable dt = LCS.GetPrivileges(ddlUserRole.SelectedValue);
            if (dt != null)
            {
                dt.Clear();
                dt.Rows.Add(dt.NewRow());

            }

            dg1.DataSource = dt;
            dg1.DataBind();
            if (((Label)dg1.Rows[0].FindControl("lblMenuLocation")).Text == "")
            {
                dg1.Rows[0].Visible = false;
            }


            Session[page_id] = dt;

            DataTable _dtRoleID = LCS.GetUserRoles();
            if (_dtRoleID != null)
            {

                DataRow row = _dtRoleID.NewRow();
                row[1] = "<- Please Select ->";
                row[0] = "00";
                _dtRoleID.Rows.InsertAt(row, 0);

                ddlUserRole.DataSource = _dtRoleID;
                ddlUserRole.DataValueField = "RoleID";
                ddlUserRole.DataTextField = "Description";
                ddlUserRole.DataBind();

        }

        }
        catch (Exception)
        {
            throw new ArgumentException("Error while fetching data.");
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


    #endregion
    #region Custom Functions



    private void UpdateData(MySqlConnection con)
    {
        string lastID = "";
        int counter = 0;
        foreach (GridViewRow gridRow in dg1.Rows)
        {


            if (gridRow.RowType == DataControlRowType.DataRow)
            {

                string _insertQuery = @"INSERT INTO lcs_roles_privileges
VALUES
(@ID,@RoleID,@MenuID,@SubMenuID,@SubmenudetID,@can_View,@can_Insert,@can_Update,@can_Delete);";

                string _updateQuery = @"UPDATE lcs_roles_privileges SET 
can_View = @can_View,
can_Insert = @can_Insert,can_Update = @can_Update,can_Delete = @can_Delete WHERE ID = @ID;";

                Label _priviligID = (Label)gridRow.FindControl("hfPrivID");
                Label _shouldInsert = (Label)gridRow.FindControl("hfShouldInsert");
                Label _menuID = (Label)gridRow.FindControl("hfMenuId");
                Label _subMenuID = (Label)gridRow.FindControl("hfSubMenuID");
                Label _subMenuDetailID = (Label)gridRow.FindControl("hfSubmenudetID");
                CheckBox _canView = (CheckBox)gridRow.FindControl("checkBoxView");
                CheckBox _canInsert = (CheckBox)gridRow.FindControl("checkBoxInsert");
                CheckBox _canUpdate = (CheckBox)gridRow.FindControl("checkBoxUpdate");
                CheckBox _canDelete = (CheckBox)gridRow.FindControl("checkBoxDelete");


                string __priviligID = "";
                if (_shouldInsert.Text == "0")
                {
                    __priviligID = _priviligID.Text;
                }
                else
                {
                    counter++;
                    __priviligID = LCS.GetID("lcs_roles_privileges", "ID");
                    if (counter == 1)
                    {
                        lastID = __priviligID;
                    }

                    if (counter > 1)
                    {
                        Int64 _test;
                        if (Int64.TryParse(lastID, out _test))
                        {
                            __priviligID = (++_test).ToString("D6");
                            lastID = __priviligID;
                        }
                    }

                }



                List<MySqlParameter> _params = new List<MySqlParameter>() { 
        new MySqlParameter("@ID",__priviligID),
new MySqlParameter("@RoleID",ddlUserRole.SelectedValue.Trim()),
new MySqlParameter("@MenuID",_menuID.Text.Trim()),
new MySqlParameter("@SubMenuID",_subMenuID.Text.Trim()),
new MySqlParameter("@SubmenudetID",_subMenuDetailID.Text.Trim()),
new MySqlParameter("@can_View",(_canView.Checked==true)?true:false),
new MySqlParameter("@can_Insert",(_canInsert.Checked==true)?true:false),
new MySqlParameter("@can_Update",(_canUpdate.Checked==true)?true:false),
new MySqlParameter("@can_Delete",(_canDelete.Checked==true)?true:false)     

	};


                int operationsDone = 0;
                if (_shouldInsert.Text == "0")
                {
                    operationsDone = DAL.ExecuteNonQuery(con, CommandType.Text, _updateQuery, _params.ToArray());
                }
                else
                {
                    operationsDone = DAL.ExecuteNonQuery(con, CommandType.Text, _insertQuery, _params.ToArray());
                }
                if (operationsDone == -1)
                {
                    throw new ArgumentException("Error during Insertion Process.");
                }
            }
        }
    }
    #endregion
    #region Events

    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _trans = null;
        using (var con = DAL.GetConnection())
        {
            try
            {

                _trans = con.BeginTransaction();
                UpdateData(con);
                _trans.Commit();
                getdata();


                message("Record Saved Successfully", false);

            }

            catch (ArgumentException ex)
            {
                if(_trans != null)
                    if(_trans.Connection != null)
                        if(_trans.Connection.State == ConnectionState.Open)
                _trans.Rollback();
                message(ex.Message, true);
            }
            catch (MySqlException)
            {
                if(_trans != null)
                    if(_trans.Connection != null)
                        if(_trans.Connection.State == ConnectionState.Open)
                _trans.Rollback();
                message("Database Error", true);
            }
            catch
            {
                if(_trans != null)
                    if(_trans.Connection != null)
                        if(_trans.Connection.State == ConnectionState.Open)
                _trans.Rollback();
                message("Unknown Error", true);
            }
        }
    }

    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl,false);
Context.ApplicationInstance.CompleteRequest();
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
                }

            }
            catch (ArgumentException ex)
            {
                message(ex.Message, true);
            }
            catch (MySqlException)
            {
                message("Database Error", true);
            }
            catch
            {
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

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "User Privileges";
    }

    #endregion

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
           // //Session[page_id] = dv.ToTable();
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.", true);
        }

    }



    protected void btnShow_Click(object sender, EventArgs e)
    {
        try
        {

            var datatable = LCS.GetPrivileges(ddlUserRole.SelectedValue);
            if (ddlUserRole.SelectedItem.Text.Trim() == "Administrator")
            {
                datatable.Clear();
                message("Administrator is not Allowed", true);
                datatable.Rows.Add(datatable.NewRow());
                dg1.DataSource = datatable;
                dg1.DataBind();
                if (((Label)dg1.Rows[0].FindControl("lblMenuLocation")).Text == "")
                {
                    dg1.Rows[0].Visible = false;
                }


            }
            else
            {


                if (datatable != null)
                {
                    if (datatable.Rows.Count > 0)
                    {
                        if (ddlUserRole.SelectedIndex != 0)
                        {

                            btnsave.Enabled = true;
                        }
                        else
                        {
                            datatable.Clear();
                        }
                    }
                }
                dg1.DataSource = datatable;
                dg1.DataBind();
            }
        }
        catch
        {
            dg1.DataSource = null;
            dg1.DataBind();
            message("Error while fetching data.", true);
        }

    }
}