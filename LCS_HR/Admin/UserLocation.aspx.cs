using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.UI;



public partial class UserLocation : Page
{
    #region Common Function

    protected void GetData()
    {
        try
        {
            DataTable dt = null;

            using (var con = DAL.GetConnection())
            {
                dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT 
        ul.city_code code,c.fullname
    FROM
        lcs_user_location ul INNER JOIN hr_city c ON ul.city_code=c.CODE
        INNER JOIN lcs_users u ON u.userID=ul.userid
         where ul.userid='" + txtUserDescription.Text.Trim() + "'");
            }

            if (dt != null)
            {


                if (dt.Rows.Count == 0)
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
                    dg1.Rows[0].Visible = true;
                }

            }
            Session[page_id] = dt;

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

        DataTable curruntTable =(DataTable) Session[page_id];
        bool IsGridEmpty = IsEmpty(curruntTable);
        if (IsGridEmpty)
        {
            curruntTable.Rows.Clear();

        }
        List<MySqlParameter> _params = new List<MySqlParameter>();
        _params.Add(new MySqlParameter("@userid", txtUserDescription.Text.Trim()));
        _params.Add(new MySqlParameter("@city_code", ""));


        bool isExists = LCS.Exists("lcs_users", new KeyValuePair<string, object>("userID", txtUserDescription.Text.Trim()));
        if (!isExists)
        {
            throw new ArgumentException("User ID does not exists in database.");
        }
        /* Deleting records from userLocations Table */
        string deleteQuery = @"delete from lcs_user_location WHERE userid = @userid;";
        DAL.ExecuteNonQuery(con, CommandType.Text, deleteQuery, _params.ToArray());

        /* Inserting data in userLocation Table */
        foreach (DataRow _dataRow in curruntTable.Rows)
        {

            string _insertQuery = @"insert into lcs_user_location values
        (@userid,@city_code);";
            _params.ElementAt(1).Value = _dataRow["code"];
            DAL.ExecuteNonQuery(con, CommandType.Text, _insertQuery, _params.ToArray());

        }
    }
    #endregion
    #region Events



    private bool IsEmpty(DataTable _table)
    {
        try
        {
            return _table.AsEnumerable().Any(a => string.IsNullOrEmpty(a.Field<string>("DESCR")) || string.IsNullOrEmpty(a.Field<string>("Loc_code")));
        }
        catch
        {
            return false;
        }

    }

    protected void btnShow_Click(object sender, EventArgs e)
    {
        try
        {
            GetData();
        }
        catch
        {
            dg1.DataSource = null;
            dg1.DataBind();
            message("Error while fetching data.", true);

        }
    }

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
                ResetPage();


                message("Record Saved Successfully", false);

            }
            catch (ArgumentException ex)
            {
                message(ex.Message, true);
            }
            catch (Exception)
            {
                if(_trans != null)
                    if(_trans.Connection != null)
                        if(_trans.Connection.State == ConnectionState.Open)
                _trans.Rollback();
                message("Error occurred while saving data in database.", true);
            }
        }
    }

    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl,false);
Context.ApplicationInstance.CompleteRequest();
    }
    protected void ResetPage()
    {
        txtUserID.Text = "";
        txtUserDescription.Text = "";
        GetData();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        //&& StateHelper.roleDesc == "Administrator"
        if (Session["userid"] != null && StateHelper.roleDesc == "Administrator")
        {
            pnlmessage.Visible = false;
            try
            {
                
                if (!IsPostBack)
                {
                    Session[page_id] = null;
                    if (Session[page_id] == null)
                        GetData();
                    else
                    {
                        var _dt = Session[page_id] as DataTable;
                        dg1.DataSource = _dt;
                        dg1.DataBind();
                    }

                }
                else
                {
                    string controlName = Page.Request.Params["__EVENTTARGET"];
                    if (!string.IsNullOrEmpty(controlName))
                    {
                        if (controlName.Substring(controlName.LastIndexOf("$")) == "txtLocation")
                        {
                            txtLocation_TextChanged(dg1.FooterRow.FindControl("txtLocation"), null);
                        }
                    }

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
        title.Text = "User Location";
        page_id = "userlocation";
    }

    #endregion
    protected void txtLocation_TextChanged(object sender, EventArgs e)
    {
        TextBox txtCcRegionDescription = (TextBox)sender;
        string[] result = LCS.SplitString(txtCcRegionDescription.Text.Trim());
        if (result != null)
        {
            if (result.Length == 2)
            {

                var locationDescription = (TextBox)dg1.FooterRow.FindControl("txtLocationDescription");
                var locationID = (TextBox)dg1.FooterRow.FindControl("txtLocation");
                locationDescription.Text = result[0].Trim();
                locationID.Text = result[1].Trim();

                if (Session[page_id] != null)
                {
                    DataTable dtCurrentTable = (DataTable)Session[page_id];
                    if (dtCurrentTable.Rows.Count > 0)
                    {

                        TextBox locationDesc = (TextBox)dg1.FooterRow.FindControl("txtLocationDescription");

                        if (dtCurrentTable.Rows[0][0].ToString() == "")
                        {
                            dtCurrentTable.Rows.RemoveAt(0);
                        }

                        var isExists = dtCurrentTable.AsEnumerable().Any(a => a.Field<string>("code") == locationID.Text.Trim());
                        if (isExists)
                        {
                            message("Location already exists in list.", true);
                            locationID.Text = "";
                            locationDescription.Text = "";
                            locationDescription.Focus();
                            Session[page_id] = dtCurrentTable;
                            dg1.DataSource = dtCurrentTable;
                            dg1.DataBind();
                            return;
                        }


                        DataRow dr = dtCurrentTable.NewRow();
                        dr[0] = locationID.Text.Trim();
                        dr[1] = locationDescription.Text.Trim();


                        dtCurrentTable.Rows.Add(dr);
                        Session[page_id] = dtCurrentTable;

                        dg1.DataSource = dtCurrentTable;
                        dg1.DataBind();


                        string boxID = locationDesc.ClientID;
                        string script = @"document.getElementById('" + boxID + "').scrollIntoView(true) ; document.getElementById('" + boxID + "').focus();";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "abc", script, true);


                    }
                }
                else
                {
                    message("Unknown Error", true);
                    return;

                }




            }

        }
    }
    protected void btndeletrow_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btn = (ImageButton)sender;
            int rowIndex = Convert.ToInt32(btn.Attributes["RowIndex"]);
            if (Session[page_id] != null)
            {
                DataTable dtCurrentTable = (DataTable)Session[page_id];
                if (dtCurrentTable.Rows.Count > 0)
                {
                    dtCurrentTable.Rows.RemoveAt(rowIndex);
                    if (dtCurrentTable.Rows.Count == 0)
                    {
                        dtCurrentTable.Rows.Add(dtCurrentTable.NewRow());
                    }
                    Session[page_id] = dtCurrentTable;
                    dg1.DataSource = dtCurrentTable;
                    dg1.DataBind();

                    if (((Label)dg1.Rows[0].Cells[0].Controls[0].FindControl("lblLocation")).Text == "")
                    {
                        dg1.Rows[0].Visible = false;
                    }
                }
                TextBox tb = (TextBox)dg1.FooterRow.FindControl("txtLocation");
                tb.Focus();
            }
            else
            {
                message("Unknown Error", true);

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
    protected void txtUserID_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtUserID.Text.Trim());
            if (result != null)
            {
                if (result.Length == 2)
                {
                    txtUserID.Text = result[0];
                    txtUserDescription.Text = result[1];
                    txtUserDescription.Focus();
                    btnShow_Click(btnShow, EventArgs.Empty);
                }
                else
                {
                    txtUserID.Text = "";
                    txtUserDescription.Text = "";
                    txtUserID.Focus();
                    GetData();

                }
            }
            else
            {
                txtUserID.Text = "";
                txtUserDescription.Text = "";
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


    protected void checkBoxLoadall_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable _dataTable = null;

            CheckBox checkBoxLoadAll = dg1.HeaderRow.FindControl("checkBoxLoadall") as CheckBox;
            CheckBox CHk = new CheckBox();

            if (checkBoxLoadAll.Checked)
            {
                

                using (var con = DAL.GetConnection())
                {
                    _dataTable = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT CODE, FullName FROM hr_city ");
                }

                if (_dataTable != null)
                {


                    if (_dataTable.Rows.Count == 0)
                    {
                        _dataTable.Rows.Add(_dataTable.NewRow());
                        dg1.DataSource = _dataTable;
                        CHk = dg1.HeaderRow.FindControl("checkBoxLoadall") as CheckBox;
                        dg1.DataBind();

                        dg1.Rows[0].Visible = false;
                    }
                    else
                    {
                        dg1.DataSource = _dataTable;
                        CHk = dg1.HeaderRow.FindControl("checkBoxLoadall") as CheckBox;
                        
                        dg1.DataBind();
                        dg1.Rows[0].Visible = true;


                    }

                }
            }
            else
            {
                GetData();
            }
            Session[page_id] = _dataTable;
            checkBoxLoadAll = dg1.HeaderRow.FindControl("checkBoxLoadall") as CheckBox;
            checkBoxLoadAll.Checked = CHk.Checked;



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


}