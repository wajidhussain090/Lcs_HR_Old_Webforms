using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class Country : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Countries";
        DataRow dr = LCS.checkrights("002", "001", "001");page_id = "002001001";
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
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.", true);
        }

    }
    protected void message(string msg, bool error = true)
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

            }
            catch (ArgumentException ex)
            {
                ErrorLogger.LogError(ex);            
                message(ex.Message, true);
            }
            catch (MySqlException ex)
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
          //  Session["userid"] = null;
            Session.Abandon();
            Response.Redirect(redirectPath, true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }
    protected void getdata()
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT  CODE,  FullName,  ShortName FROM hr_country  order by CODE desc");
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
                Editmode.Value = "0";
            }
        }
        catch (Exception ex)
        {
            throw new ArgumentException("Error while fetching data.",ex);
        }

    }
    protected void bid_Click(object sender, EventArgs e)
    {
        try
        {
            Editmode.Value = "1";
            LinkButton ls = sender as LinkButton;
            Label fname = (Label)ls.FindControl("lblfname");
            Label sname = (Label)ls.FindControl("lblsname");
            txtbid.Text = ls.Text;
            txtcfname.Text = fname.Text;
            txtcsname.Text = sname.Text;
            buttonscheck();
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);            
            message("Error Occurred.");
        }
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl,false);
Context.ApplicationInstance.CompleteRequest();
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                if (DAL.checkexist("hr_country", "FullName='" + txtcfname.Text.Trim() + "' and ShortName = '"+txtcsname.Text.Trim()+"'") == "no")
                {
                    string ID = LCS.GetID("hr_country", "CODE");
                    string qry = @"insert into hr_country values (@code,@fname,@sname,@createdby,@createddate,@updatedby,@updateddate)";
                    MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@code",ID),
                          new MySqlParameter("@fname",txtcfname.Text.Trim()),
                          new MySqlParameter("@sname",txtcsname.Text.Trim()),
                          new MySqlParameter("@createdby",Session["userid"]),
                          new MySqlParameter("@createddate",DateTime.Now),
                          new MySqlParameter("@updatedby",Session["userid"]),
                          new MySqlParameter("@updateddate",DateTime.Now),
                        };
                    int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                    if (i == -1)
                    {
                        throw new ArgumentException("Error while inserting data in the database.");
                    }
                    getdata();
                    txtcfname.Text = "";
                    txtcsname.Text = "";
                    txtbid.Text = "Auto Generated";
                    buttonscheck();
                    message("Record Saved Successfully", false);
                }
                else
                {
                    throw new ArgumentException("Country already exists");
                }
            }
        }
        catch (ArgumentException ex)
        {
            ErrorLogger.LogError(ex);            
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

    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                if (DAL.checkexist("hr_country", "(FullName='" + txtcfname.Text.Trim() + "' or ShortName = '"+ txtcsname.Text.Trim() +" ') and CODE <> '" + txtbid.Text.Trim() + "'") == "no")
                {
                    string qry = @"update hr_country set FullName = @fname,ShortName=@sname,updatedby = @updatedby,updated_date=@updateddate where CODE = @CODE";
                    MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@CODE",txtbid.Text.Trim()),
                          new MySqlParameter("@fname",txtcfname.Text.Trim()),
                          new MySqlParameter("@sname",txtcsname.Text.Trim()),
                          new MySqlParameter("@updatedby",Session["userid"]),
                          new MySqlParameter("@updateddate",DateTime.Now),
                        };
                    int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                    if (i == -1)
                    {
                        throw new ArgumentException("Error while updating data in the database");
                    }
                    getdata();
                    txtcfname.Text = "";
                    txtcsname.Text = "";
                    txtbid.Text = "Auto Generated";
                    buttonscheck();
                    message("Record updated successfully.", false);
                }
                else
                {
                    throw new ArgumentException("Country already exists");
                }
            }
        }
        catch (ArgumentException ex)
        {
            ErrorLogger.LogError(ex);            
            message(ex.Message, true);
        }
        catch (MySqlException ex)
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
            using (var con = DAL.GetConnection())
            {

                if (LCS.CheckReferences("hr_country", new Dictionary<string, object> { { "Code", txtbid.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                
                string qry = @"delete from hr_country where CODE = @CODE";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@CODE",txtbid.Text.Trim()),
                        };
                int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                if (i == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                getdata();
                txtcfname.Text = "";
                txtcsname.Text = "";
                txtbid.Text = "Auto Generated";
                buttonscheck();
                message("Record deleted Successfully", false);
            }
        }
        catch (ArgumentException ex)
        {
            ErrorLogger.LogError(ex);            
            message(ex.Message, true);
        }
        catch (MySqlException ex)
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
}