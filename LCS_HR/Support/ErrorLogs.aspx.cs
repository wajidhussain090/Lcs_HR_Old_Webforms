using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.IO;
using Telerik.Web.UI;



public partial class ErrorLogs: Page
{

    protected void Page_PreInit(object sender,EventArgs e)
    {
        try
        {
            Label title = (Label)Master.FindControl("_pageTitle");
            title.Text = "Error Logs";

            if(Session["userid"] != null)
            {
                DataRow dr = LCS.checkrights("005","001","004");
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
            else
            {
                string redirectPath = LCS.GetRedirectUrl("~/login.aspx", Request);
            Session.Abandon();
                Response.Redirect(redirectPath,true);
            Context.ApplicationInstance.CompleteRequest();
            }

        }
        catch
        {
            /* No need to check , will figure out in future */

        }
    }
    #region Common Function
    public void SetColumns()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("text",typeof(string));
        dt.Columns.Add("value",typeof(string));

        int coulm = dg1.Columns.Count;
        for(int i = 0;i < coulm;i++)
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
    protected void btnSearch_click(object sender,EventArgs e)
    {
        try
        {
            DataTable dt = (DataTable)Session["GridData"];
            DataView dv = new DataView(dt);
            StringBuilder sb = new StringBuilder();
            if(ddlsearch.SelectedItem.Text != "All")
            {

                if(dv.Table.Columns[ddlsearch.SelectedValue].DataType != typeof(String))
                {
                    sb.Append(string.Concat("CONVERT(",dv.Table.Columns[ddlsearch.SelectedValue],", System.String)"));
                    sb.Append(string.Concat(" LIKE '%",txtsearch.Text.Trim(),"%'"));
                    dv.RowFilter = sb.ToString();
                }
                else
                {
                    dv.RowFilter = ddlsearch.SelectedValue + "  like '%" + txtsearch.Text + "%'";
                }
            }

            if(dv.Count == 0)
            {
                dv = dt.DefaultView;
                message("Record not found.",true);
            }
            dg1.DataSource = dv;
            dg1.DataBind();
            // //Session["GridData"]= dv.ToTable();
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.",true);
        }

    }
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
        //todo:
    }

    #endregion
    protected void Page_Load(object sender,EventArgs e)
    {

                if (Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            pnlmessage.Visible = false;

            try
            {
                if(!IsPostBack)
                {

                    Session["GridData"] = null;
                    getdata();
                    SetColumns();
                    /// buttonscheck();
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
            string redirectPath = LCS.GetRedirectUrl("~/login.aspx", Request);
            Session.Abandon();
            Response.Redirect(redirectPath,true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }
    private static DataTable GetGridTable(MySqlConnection con,string userid = "")
    {
        string sqlQuery = @"SELECT ge.ErrorID,
       DATE_FORMAT(ge.LogDateTime,'%d/%m/%Y %h:%i:%s %p')LogDateTime,  
ge.Message,       
ge.UserIP,       
       ge.UserName,
       ge.UserLocation FROM gl_errorlog ge where 1=1 ";

        List<MySqlParameter> _parmas = new List<MySqlParameter>();
        if(!string.IsNullOrEmpty(userid))
        {
            sqlQuery += " and ge.UserName = @userid";
            _parmas.Add(new MySqlParameter("@userid",userid));
        }
        sqlQuery += @" ORDER BY ge.ErrorID DESC";
        return DAL.ExecuteDataTable(con,CommandType.Text,sqlQuery,_parmas.ToArray());
    }
    protected void getdata()
    {

        try
        {


            using(var con = DAL.GetConnection())
            {



                string sqlQuery = "";


                DataTable gridTable = GetGridTable(con);


                if(gridTable != null)
                {

                    if(gridTable.Rows.Count == 0)
                    {
                        gridTable.Rows.Add(gridTable.NewRow());
                    }
                }
                dg1.DataSource = gridTable;
                dg1.DataBind();
                Session["GridData"] = gridTable;

                sqlQuery = @"SELECT lu.Name userID,lu.username FROM lcs_users lu;";
                var usersList = DAL.ExecuteDataTable(con,CommandType.Text,sqlQuery);
                if(usersList != null)
                {
                    var row = usersList.NewRow();
                    row[0] = "00";
                    row[1] = "All Users";
                    usersList.Rows.InsertAt(row,0);
                }
                ddlUsers.DataTextField = "username";
                ddlUsers.DataValueField = "userID";
                ddlUsers.DataSource = usersList;
                ddlUsers.DataBind();
            }
        }
        catch(Exception ex)
        {
            throw new ArgumentException("Error while fetching data.",ex);



        }

    }

    protected void btnreset_Click(object sender,EventArgs e)
    {
        Response.Redirect(Request.RawUrl,false);
        Context.ApplicationInstance.CompleteRequest();
    }



    protected void dg1_PageIndexChanging(object sender,GridViewPageEventArgs e)
    {
        try
        {
            if(Session["GridData"] != null)
            {
                DataTable _dataTable = (DataTable)Session["GridData"];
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
            message("Unknown Error!",true);

        }

    }


    protected void btnShowPopUp_Click(object sender,EventArgs e)
    {
        try
        {

            RadButton ls = sender as RadButton;
            string _errorLog = ls.Text.Trim();
            string sqlQuery = @"SELECT
  eLogs.LogDateTime,
  eLogs.Source,
  eLogs.Message,
  eLogs.TargetSite,
  eLogs.StackTrace,
  eLogs.RequestURL,
  eLogs.UserName
FROM gl_errorlog eLogs
WHERE eLogs.ErrorID = @ErrorID";

            using(var _connection = DAL.GetConnection())
            {
                var resultSet = DAL.ExecuteDataTable(_connection,CommandType.Text,sqlQuery,new MySqlParameter("@ErrorID",_errorLog));
                if(resultSet != null)
                {
                    if(resultSet.Rows.Count == 1)
                    {
                        StringBuilder sb = new StringBuilder();
                        sb.Append(@"UserName :" + resultSet.Rows[0]["UserName"] + Environment.NewLine);
                        sb.Append(@"LogDateTime :" + resultSet.Rows[0]["LogDateTime"] + Environment.NewLine);
                        sb.Append(@"Source :" + resultSet.Rows[0]["Source"] + Environment.NewLine);
                        sb.Append(@"Message :" + resultSet.Rows[0]["Message"] + Environment.NewLine);
                        sb.Append(@"TargetSite :" + resultSet.Rows[0]["TargetSite"] + Environment.NewLine);
                        sb.Append(@"StackTrace :" + resultSet.Rows[0]["StackTrace"] + Environment.NewLine);
                        sb.Append(@"RequestURL :" + resultSet.Rows[0]["RequestURL"] + Environment.NewLine);

                        txtCategoryID.Text = sb.ToString();
                    }
                }
            }

            buttonscheck();
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred",true);

        }


        string script = "function f(){$find(\"" + modalPopup.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
        ScriptManager.RegisterStartupScript(Page,Page.GetType(),"key",script,true);


    }
    protected void ddlUsers_SelectedIndexChanged(object sender,EventArgs e)
    {
        try
        {
            using(var con = DAL.GetConnection())
            {

                BindGrid(con,ddlUsers.SelectedValue.Trim());
            }

        }
        catch(Exception ex)
        {

            message(ex.Message,true);
        }
    }
    protected void btnReset_Click(object sender,EventArgs e)
    {
        try
        {
            using(var con = DAL.GetConnection())
            {
                BindGrid(con,"");
            }

        }
        catch(Exception ex)
        {

            message(ex.Message,true);
        }
    }
    private void BindGrid(MySqlConnection con,string userid)
    {
        var _resultSet = GetGridTable(con,userid);
        if(_resultSet != null)
        {

            if(_resultSet.Rows.Count == 0)
            {
                _resultSet.Rows.Add(_resultSet.NewRow());
            }
        }
        dg1.DataSource = _resultSet;
        dg1.DataBind();
        Session["GridData"] = _resultSet;
    }
}
