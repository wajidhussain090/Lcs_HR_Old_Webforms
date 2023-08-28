using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class allowance_deduction : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Allowance & Deduction";
        DataRow dr = LCS.checkrights("002", "003", "006"); page_id = "002003006";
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
        ScriptManager.RegisterStartupScript(this, this.GetType(), "ddd", "$('#txtpercent').numeric();$('#txtfixed').numeric();", true);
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
    protected void getdata()
    {
        try
        {
            Editmode.Value = "0";
            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT CODE, FullName, ShortName, CASE TYPE WHEN  'A' THEN 'Allowance' ELSE 'Deduction' END TYPE  , Pct_Amount, Fix_Amount FROM hr_allow_ded_details  order by Code desc");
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
            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT   CODE, FullName, ShortName, TYPE, Pct_Amount, Fix_Amount,exclude_absent, EmpWise_Flag,Comments,GlCode FROM hr_allow_ded_details WHERE CODE='" + ls.Text + "'  order by Code asc");
                txtbranchid.Text = ls.Text;
                // ddlcountry.SelectedValue = countryid.Text;
                txtfname.Text = dt.Rows[0]["fullname"].ToString();
                txtsname.Text = dt.Rows[0]["shortname"].ToString();
                ddltype.SelectedValue = dt.Rows[0]["type"].ToString();
                txtpercent.Text = dt.Rows[0]["pct_amount"].ToString();
                txtfixed.Text = dt.Rows[0]["fix_amount"].ToString();
                txtcomments.Text = dt.Rows[0]["comments"].ToString();
                if (dt.Rows[0]["exclude_absent"].ToString() == "Q")
                {
                    chkQuarter.Checked = true;
                    chkMonth.Checked = false;
                    chkNone.Checked = false;
                }
                else if (dt.Rows[0]["exclude_absent"].ToString() == "M")
                {
                    chkMonth.Checked = true;
                    chkQuarter.Checked = false;
                    chkNone.Checked = false;
                }
                else
                {
                    chkNone.Checked = true;
                    chkQuarter.Checked = false;
                    chkMonth.Checked = false;
                }

                if (dt.Rows[0]["EmpWise_Flag"].ToString() == "All")
                {
                    chkapply.Checked = true;
                    chkdept.Checked = false;
                    depttr.Visible = false;
                }
                else if (dt.Rows[0]["EmpWise_Flag"].ToString() == "NIL")
                {
                    chkapply.Checked = false;
                    chkdept.Checked = false;
                    depttr.Visible = false;
                    chkind.Checked = true;
                }
                else
                {
                    txtDepartmentCode.Text = dt.Rows[0]["EmpWise_Flag"].ToString();
                    dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT FullName FROM hr_department WHERE CODE='" + dt.Rows[0]["EmpWise_Flag"].ToString() + "'  order by Code asc");
                    chkdept.Checked = true;
                    txtDepartmentDescription.Text = dt.Rows[0]["Fullname"].ToString();
                    depttr.Visible = true;

                }
                if (dt.Rows[0]["GlCode"] != DBNull.Value)
                {
                    if (!string.IsNullOrEmpty(dt.Rows[0]["GlCode"].ToString()))
                    {
                        txtglcode.Text = dt.Rows[0]["GlCode"].ToString();
                    }
                }


                buttonscheck();
            }
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred", true);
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
            if (chkapply.Checked && chkdept.Checked)
            {
                throw new ArgumentException("Can not apply to all and department at a time");
            }
            if (txtglcode.Text == "")
            {
                throw new ArgumentException("GLCODE Can not be left empty");
            }
            string flag = "";
            string deductiontype = "";
            if (chkQuarter.Checked) deductiontype = "Q"; else if (chkMonth.Checked) deductiontype = "M"; else deductiontype = "N";
            if (chkapply.Checked)
            {
                flag = "All";
            }
            else if (chkdept.Checked)
            {
                flag = txtDepartmentCode.Text.Trim();
            }
            else
            {
                flag = "NIL";
            }
            using (var con = DAL.GetConnection())
            {
                if (DAL.checkexist("hr_allow_ded_details", "TYPE='" + ddltype.SelectedValue + "' and FullName = '" + txtfname.Text.Trim() + "'") == "no")
                {
                    string ID = LCS.GetID("hr_allow_ded_details", "CODE");
                    string qry = @"insert into hr_allow_ded_details values (@id,@fname,@sname,@type,@percent,@fixed,@exclude,@apply,@comments,@createdby,@createddate,@updatedby,@updateddate,@glcode)";
                    MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@id",ID),
                          new MySqlParameter("@fname",txtfname.Text),
                          new MySqlParameter("@sname",txtsname.Text),
                          new MySqlParameter("@type",ddltype.SelectedValue),
                          new MySqlParameter("@percent",txtpercent.Text),
                          new MySqlParameter("@fixed",txtfixed.Text),
                          new MySqlParameter("@exclude",deductiontype),
                          new MySqlParameter("@apply",flag),
                          new MySqlParameter("@comments",txtcomments.Text),
                          new MySqlParameter("@createdby",Session["userid"]),
                          new MySqlParameter("@createddate",DateTime.Now),
                          new MySqlParameter("@updatedby",Session["userid"]),
                          new MySqlParameter("@updateddate",DateTime.Now),
                          new MySqlParameter("@glcode",txtglcode.Text),
                        };
                    int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                    if (i == -1)
                    {
                        throw new ArgumentException("Error while inserting data in the database.");
                    }
                    getdata();
                    ddltype.SelectedValue = "00"; txtfname.Text = ""; txtsname.Text = ""; txtpercent.Text = "0"; txtfixed.Text = "0"; chkapply.Checked = false; txtcomments.Text = ""; chkdept.Checked = false; txtDepartmentCode.Text = ""; txtDepartmentDescription.Text = ""; depttr.Visible = false; chkind.Checked = true; chkMonth.Checked = true; txtglcode.Text = "";
                    txtbranchid.Text = "Auto Generated";
                    buttonscheck();
                    message("Record Saved Successfully", false);
                }
                else
                {
                    throw new ArgumentException("Entry already exists.");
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
            if (chkapply.Checked && chkdept.Checked)
            {
                throw new ArgumentException("Can not apply to all and department at a time");
            }
            if (txtglcode.Text == "")
            {
                throw new ArgumentException("GLCODE Can not be left empty");
            }
            string flag = "";
            string deductiontype = "";
            if (chkQuarter.Checked) deductiontype = "Q"; else if (chkMonth.Checked) deductiontype = "M"; else deductiontype = "N";
            if (chkapply.Checked)
            {
                flag = "All";
            }
            else if (chkdept.Checked)
            {
                flag = txtDepartmentCode.Text.Trim();
            }
            else
            {
                flag = "NIL";
            }
            using (var con = DAL.GetConnection())
            {
                if (DAL.checkexist("hr_allow_ded_details", "FullName='" + txtfname.Text.Trim() + "' and type = '" + ddltype.SelectedValue + "' and CODE <> '" + txtbranchid.Text.Trim() + "'") == "no")
                {
                    string qry = @"update hr_allow_ded_details set FullName=@fname,ShortName=@sname,TYPE=@type,Pct_Amount=@percent,Fix_Amount=@fixed,exclude_absent=@exclude,EmpWise_Flag=@apply,Comments=@comments,updatedby = @updatedby,updated_date=@updateddate, GlCode= @glcode where CODE = @id";
                    MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@id",txtbranchid.Text),
                          new MySqlParameter("@fname",txtfname.Text),
                          new MySqlParameter("@sname",txtsname.Text),
                          new MySqlParameter("@type",ddltype.SelectedValue),
                          new MySqlParameter("@percent",txtpercent.Text),
                          new MySqlParameter("@fixed",txtfixed.Text),
                          new MySqlParameter("@exclude",deductiontype),
                          new MySqlParameter("@apply",flag),
                          new MySqlParameter("@comments",txtcomments.Text),

                          new MySqlParameter("@updatedby",Session["userid"]),
                          new MySqlParameter("@updateddate",DateTime.Now),
                          new MySqlParameter("@glcode",txtglcode.Text),
                        };

                    /* Recording Changes before update */
                    LCS.AuditChanges(con, "hr_allow_ded_details", "U", new MySqlParameter("@CODE", txtbranchid.Text.Trim()));
                    int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                    if (i == -1)
                    {
                        throw new ArgumentException("Error while updating data in the database");
                    }
                    getdata();
                    ddltype.SelectedValue = "00"; txtfname.Text = ""; txtsname.Text = ""; txtpercent.Text = "0"; txtfixed.Text = "0"; chkapply.Checked = false; txtcomments.Text = ""; chkdept.Checked = false; txtDepartmentCode.Text = ""; txtDepartmentDescription.Text = ""; depttr.Visible = false; chkind.Checked = true; chkMonth.Checked = true; txtglcode.Text = "";
                    txtbranchid.Text = "Auto Generated";
                    buttonscheck();
                    message("Record updated Successfully", false);
                }
                else
                {
                    throw new ArgumentException("Entry already exists.");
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
                if (LCS.CheckReferences("hr_allow_ded_details", new Dictionary<string, object> { { "Code", txtbranchid.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from hr_allow_ded_details where Code = @branchid";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@branchid",txtbranchid.Text.Trim()),
                        };

                /* Recording Changes before Delete */
                LCS.AuditChanges(con, "hr_allow_ded_details", "D", new MySqlParameter("@CODE", txtbranchid.Text.Trim()));

                int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                if (i == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                getdata();
                //txtbdesc.Text = "";
                //txtbid.Text = "Auto Generated";
                ddltype.SelectedValue = "00"; txtfname.Text = ""; txtsname.Text = ""; txtpercent.Text = "0"; txtfixed.Text = "0"; chkapply.Checked = false; txtcomments.Text = ""; chkdept.Checked = false; txtDepartmentCode.Text = ""; txtDepartmentDescription.Text = ""; depttr.Visible = false; chkind.Checked = true;
                txtbranchid.Text = "Auto Generated";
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
            message("Unknown Error.", true);
        }
    }
    protected void txtDepartmentDescription_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtDepartmentDescription.Text.Trim());
            if (result != null)
            {
                if (result.Length == 2)
                {
                    txtDepartmentDescription.Text = result[0];
                    txtDepartmentCode.Text = result[1];
                    txtcomments.Focus();
                }
            }
        }
        catch
        {
            //do nothing.
        }
    }


    protected void chkdept_CheckedChanged(object sender, EventArgs e)
    {
        if (chkdept.Checked)
        {
            depttr.Visible = true;
        }
        else
        {
            depttr.Visible = false;
        }
    }

    protected void txtsname_TextChanged(object sender, EventArgs e)
    {
        try
        {
            using (var _connection = DAL.GetConnection())
            {
                string query = @"select GlCode from hr_allow_ded_details where ShortName='" + txtsname.Text.Trim() + "' ";
                string glcode = DAL.ExecuteScalar(_connection, CommandType.Text, query).ToString();
                if (!string.IsNullOrEmpty(glcode))
                {
                    txtglcode.Text = glcode;
                    txtglcode.Enabled = false;
                }

            }
        }
        catch (Exception ex)
        {
            //ErrorLogger.LogError(ex);
            //message("Unknown Error.", true);
            txtglcode.Text = "";
            txtglcode.Enabled = true;
        }
    }
}