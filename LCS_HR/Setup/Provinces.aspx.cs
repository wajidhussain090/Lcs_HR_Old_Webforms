using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class Provinces : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Provinces";
        DataRow dr = LCS.checkrights("002", "001", "002");page_id = "002001002";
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
                    bindCombo(ddlcountry);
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
    protected void getdata()
    {
        try
        {
            Editmode.Value = "0";
            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT p.Code, CountryCode, c.FullName countryname, p.FullName, p.ShortName FROM hr_provinces p INNER JOIN hr_country c ON p.CountryCode=c.Code order by p.Code desc");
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
        catch
        {
            throw new ArgumentException("Error while fetching data.");
        }

    }
    protected void bid_Click(object sender, EventArgs e)
    {
        try
        {
            Editmode.Value = "1";
            LinkButton ls = sender as LinkButton;
            Label country = (Label)ls.FindControl("lblcname");
            Label countryid = (Label)ls.FindControl("lblcid");
            Label fname = (Label)ls.FindControl("lblfname");
            Label sname = (Label)ls.FindControl("lblsname");
            txtbranchid.Text = ls.Text;
            ddlcountry.SelectedValue = countryid.Text;
            txtfname.Text = fname.Text;
            txtsname.Text = sname.Text;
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
    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                if (DAL.checkexist("hr_provinces", "CountryCode='" + ddlcountry.SelectedValue + "' and FullName = '" + txtfname.Text.Trim() + "'") == "no")
                {
                    string ID = LCS.GetID("hr_provinces", "CODE");
                    string qry = @"insert into hr_provinces values (@pid,@CountryID,@fname,@sname,@createdby,@createddate,@updatedby,@updateddate)";
                    MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@CountryID",ddlcountry.SelectedValue),
                          new MySqlParameter("@pid",ID),
                          new MySqlParameter("@fname",txtfname.Text),
                          new MySqlParameter("@sname",txtsname.Text),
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
                    ddlcountry.SelectedValue = "00"; txtfname.Text = ""; txtsname.Text = ""; 
                    txtbranchid.Text = "Auto Generated";
                    buttonscheck();
                    message("Record Saved Successfully", false);
                }
                else
                {
                    throw new ArgumentException("Province already exists.");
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

    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                if (DAL.checkexist("hr_provinces", "FullName='" + txtfname.Text.Trim() + "' and CountryCode = '" + ddlcountry.SelectedValue + "' and CODE <> '" + txtbranchid.Text.Trim() + "'") == "no")
                {
                    string qry = @"update hr_provinces set FullName=@fname,ShortName=@sname,CountryCode=@country,updatedby = @updatedby,updated_date=@updateddate where CODE = @pid";
                    MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@fname",txtfname.Text.Trim()),
                          new MySqlParameter("@sname",txtsname.Text.Trim()),
                          new MySqlParameter("@country",ddlcountry.SelectedValue),
                          new MySqlParameter("@pid",txtbranchid.Text),
                          new MySqlParameter("@updatedby",Session["userid"]),
                          new MySqlParameter("@updateddate",DateTime.Now),
                        };
                    int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                    if (i == -1)
                    {
                        throw new ArgumentException("Error while updating data in the database");
                    }
                    getdata();
                    ddlcountry.SelectedValue = "00"; txtfname.Text = ""; txtsname.Text = "";
                    //txtbdesc.Text = "";
                    txtbranchid.Text = "Auto Generated";
                    buttonscheck();
                    message("Record updated Successfully", false);
                }
                else
                {
                    throw new ArgumentException("Province already exists.");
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
    protected void btndelete_Click(object sender, EventArgs e)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                if (LCS.CheckReferences("hr_provinces", new Dictionary<string, object> { { "Code", txtbranchid.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from hr_provinces where Code = @branchid";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@branchid",txtbranchid.Text.Trim()),
                        };
                int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                if (i == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                getdata();
                //txtbdesc.Text = "";
                //txtbid.Text = "Auto Generated";
                buttonscheck();
                message("Record deleted Successfully", false);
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
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);
        }

    }
    protected void txtbank_TextChanged(object sender, EventArgs e)
    {
        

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
    
    public void bindCombo(DropDownList ddl)
    {
        ddl.Items.Clear();
        DataTable dt = null;
        if (ddl.ID == ddlcountry.ID)
        {
            dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, "SELECT CODE, FullName FROM hr_country ");
        }
        
        if (dt == null)
        {
            dt = new DataTable();
            dt.Columns.Add("col1");
            dt.Columns.Add("col2");
        }
        if (dt.Rows.Count != 0)
        {
            dt.DefaultView.Sort = dt.Columns[1].ToString() + " asc";
        }
        DataRow row = dt.NewRow();
        row[1] = "<- Please Select ->";
        row[0] = "00";
        dt.Rows.InsertAt(row, 0);

        ddl.DataSource = dt;
        ddl.DataTextField = dt.Columns[1].ToString();
        ddl.DataValueField = dt.Columns[0].ToString();
        ddl.DataBind();
    }
}