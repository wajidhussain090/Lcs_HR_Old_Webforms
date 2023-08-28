using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Setup_Hrms_Allownce_Deduction : System.Web.UI.Page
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
                    GetCodeType();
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
    public void GetCodeType()
    {
        try
        {
            using (var con = DAL.GetConnection()) 
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT c.ID,c.Code FROM lcs_hr.hrms_allownce_code_type c WHERE c.IDeleted=b'0';");
                if(dt!=null)
                {
                    if (dt.Rows.Count > 0) 
                    {
                        ddltype.DataSource = dt;
                        ddltype.DataTextField = "Code";
                        ddltype.DataValueField = "ID";
                        ddltype.DataBind();
                        ddltype.Items.Insert(0, new ListItem("Select Code Type", "00"));
                    }
                }
            }
        }
        catch (Exception)
        {

            throw new ArgumentException("Error while fetching Code Type.");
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
    protected void getdata()
    {
        try
        {
            Editmode.Value = "0";
            using (var con = DAL.GetConnection())
            {
                string query = $@"SELECT ad.ID,c.ID as code_ID,c.Code AS Code_Type,ad.Description,u.Name AS Created_By
 FROM lcs_hr.hrms_allownces_deduction_code ad 
 INNER JOIN lcs_hr.hrms_allownce_code_type c ON c.ID=ad.Code_ID
 INNER JOIN lcs_hr.lcs_users u ON u.userID=ad.Created_By 
 ORDER BY ad.ID DESC;";
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, query);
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
    protected void btnSearch_Click(object sender, EventArgs e)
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
    protected void bid_Click(object sender, EventArgs e)
    {
        try
        {
            Editmode.Value = "1";

            LinkButton ID = sender as LinkButton;
            string _ID = ID.Text.ToString();
            Label _lbl_code_ID = (Label)ID.FindControl("lblCodeID");
            Label _lbl_Code_Type = (Label)ID.FindControl("lblCodeType");
            Label _lbl_Description = (Label)ID.FindControl("lblDescription");
           


                GetCodeType();
                txtID.Text = _ID;
                ddltype.SelectedValue = _lbl_code_ID.Text.ToString();
                TxtDescription.Text = _lbl_Description.Text.ToString();
                buttonscheck();
            




        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.",true);
        }
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            MySqlTransaction _trans = null;
            using (var con = DAL.GetConnection())
            {
                _trans = con.BeginTransaction();
                string query = @"INSERT INTO 
                                    lcs_hr.hrms_allownces_deduction_code (                                   
                                      Code_ID,
                                      Code_Type,
                                      Description,                                    
                                      Created_By,
                                      Created_Date                                     
                                    )
                                    VALUES
                                      (                                        
                                        @Code_ID,
                                        @Code_Type,
                                        @Description,                                                                            
                                        @Created_By,
                                        @Created_Date             
                                      );";
                MySqlParameter[] paramaters = new MySqlParameter[]
                       {
                          new MySqlParameter("@Code_ID",ddltype.SelectedValue),
                          new MySqlParameter("@Code_Type",ddltype.SelectedItem),
                          new MySqlParameter("@Description",TxtDescription.Text),
                          new MySqlParameter("@Created_By",StateHelper.userid),
                          new MySqlParameter("@Created_Date",DateTime.Now)
                         
                       };
                if (DAL.ExecuteNonQuery(_trans, CommandType.Text, query, paramaters.ToArray()) == 1)
                {
                    getdata();
                    buttonscheck();
                    message("Record Saved Successfully", false);
                    btnreset_Click(null, null);
                }
                else
                {
                    throw new ArgumentException("Database Error");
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
            message(ex.Message, true);
        }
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
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {
            MySqlTransaction _trans = null;
            using (var con = DAL.GetConnection())
            {
                _trans = con.BeginTransaction();
                string query = @"UPDATE lcs_hr.hrms_allownces_deduction_code c 
                                SET 
                                c.Code_ID=@Code_ID,
                                c.Code_Type=@Code_Type,
                                c.Description=@Description,
                                c.Updated_By=@Updated_By,
                                c.Updated_Date=@Updated_Date
                                WHERE 
                                c.ID=@ID;";
                MySqlParameter[] paramaters = new MySqlParameter[]
                       {
                          new MySqlParameter("@@ID",txtID.Text),
                          new MySqlParameter("@Code_ID",ddltype.SelectedValue),
                          new MySqlParameter("@Code_Type",ddltype.SelectedItem),
                          new MySqlParameter("@Description",TxtDescription.Text),
                          new MySqlParameter("@Updated_By",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now)

                       };
                if (DAL.ExecuteNonQuery(_trans, CommandType.Text, query, paramaters.ToArray()) == 1)
                {
                    getdata();
                    buttonscheck();
                    message("Record Saved Successfully", false);
                    btnreset_Click(null, null);
                }
                else
                {
                    throw new ArgumentException("Database Error");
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
            message(ex.Message, true);
        }
    }
}