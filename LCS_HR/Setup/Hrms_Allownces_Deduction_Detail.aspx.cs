using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Setup_Hrms_Allownces_Deduction_Detail : System.Web.UI.Page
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
                    buttonscheck();
                    getdata();
                    SetColumns();
                    GetAllowncesCode();
                    GetComissionPolicyRate();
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

    protected void getdata()
    {
        try
        {
            Editmode.Value = "0";
            using (var con = DAL.GetConnection())
            {
                string query = $@" SELECT 
ad.ID,
c.Description AS `Type`,
ad.AD_Code AS ADCode,
ad.FullName AS FullName,
u.Name AS Created_By
FROM hrms_allownces_dedcution_detail ad 
INNER JOIN  hrms_allownces_deduction_code c ON c.ID=ad.Type_ID
INNER JOIN lcs_users u ON u.userID=ad.Created_By 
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
    public void GetAllowncesCode()
    {
        try
        {
            CommissionRateDD.Visible = false;
            commissionRate.Visible = false;
            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT c.ID ,c.Description FROM hrms_allownces_deduction_code c ORDER BY ID DESC;");
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        AdCodesTypeDD.DataSource = dt;
                        AdCodesTypeDD.DataTextField = "Description";
                        AdCodesTypeDD.DataValueField = "ID";
                        AdCodesTypeDD.DataBind();
                        AdCodesTypeDD.Items.Insert(0, new ListItem("Select Allownce Type", "0"));
                    }
                }
            }
        }
        catch (Exception)
        {

            throw new ArgumentException("Error while fetching Code Type.");
        }
    }

    public void GetComissionPolicyRate()
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT p.Rate,p.Type FROM hr_commissionpolicy p ;");
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        CommissionRateDD.DataSource = dt;
                        CommissionRateDD.DataTextField = "Type";
                        CommissionRateDD.DataValueField = "Rate";
                        CommissionRateDD.DataBind();
                        CommissionRateDD.Items.Insert(0, new ListItem("Select Commission Rate", "0"));
                    }
                }
            }
        }
        catch (Exception)
        {

            throw new ArgumentException("Error while fetching Rate.");
        }
    }

    protected void bid_Click(object sender, EventArgs e)
    {
        try
        {
            Editmode.Value = "1";



            LinkButton ID = sender as LinkButton;
            string _ID = ID.Text.ToString();
            GetAllowncesCode();
            GetComissionPolicyRate();
            buttonscheck();
            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT * FROM hrms_allownces_dedcution_detail ad WHERE ad.ID=" + _ID + ";");
                txtID.Text = dt.Rows[0]["ID"].ToString();
                AdCodesTypeDD.SelectedValue = dt.Rows[0]["Type_ID"].ToString();
                TxtAdCode.Text = dt.Rows[0]["AD_Code"].ToString();
                TxtName.Text = dt.Rows[0]["FullName"].ToString();
                IsTaxFlag.Checked = dt.Rows[0]["Tax_Flag"].ToString() == "1" ? true : false;
                OverTimeFlag.Checked = dt.Rows[0]["Over_Time_Flag"].ToString() == "1" ? true : false;
                IsExcludeAbsent.Checked = dt.Rows[0]["Exclude_Absent"].ToString() == "1" ? true : false;
                IsPayslipView.Checked = dt.Rows[0]["PaySlip_Visiable"].ToString() == "1" ? true : false;
                IsActive.Checked = dt.Rows[0]["Is_Active"].ToString() == "1" ? true : false;
                Payment_Mode.SelectedValue = dt.Rows[0]["PaymentMode"].ToString();
                CommissionRateDD.SelectedValue = dt.Rows[0]["RateID"].ToString();
                TxtComments.Text = dt.Rows[0]["Comments"].ToString();
            }
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.", true);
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
                string query = @"INSERT INTO lcs_hr.hrms_allownces_dedcution_detail (
                              Type_ID,
                              AD_Code,
                              FullName,
                              Tax_Flag,
                              PaymentMode,
                              Over_Time_Flag,
                              Exclude_Absent,
                              PaySlip_Visiable,
                              RateID,
                              Comments,
                              Created_By,
                              Created_Date,
                              Is_Active
                             
                            )
                            VALUES
                              (
    
                                @Type_ID,
                                @AD_Code,
                                @FullName,
                                @Tax_Flag,
                                @PaymentMode,
                                @Over_Time_Flag,
                                @Exclude_Absent, 
                                @PaySlip_Visiable,
                                @RateID,
                                @Comments,
                                @Created_By,
                                @Created_Date,
                                @Is_Active
                               
                              );";
                MySqlParameter[] paramaters = new MySqlParameter[]
                       {
                          new MySqlParameter("@Type_ID",AdCodesTypeDD.SelectedValue),
                          new MySqlParameter("@AD_Code",TxtAdCode.Text.Trim()),
                          new MySqlParameter("@FullName",TxtName.Text.Trim()),
                          new MySqlParameter("@Tax_Flag",IsTaxFlag.Checked?true:false),
                          new MySqlParameter("@PaymentMode",Payment_Mode.SelectedValue),
                          new MySqlParameter("@Over_Time_Flag",OverTimeFlag.Checked?true:false),
                          new MySqlParameter("@Exclude_Absent",IsExcludeAbsent.Checked?true:false),
                          new MySqlParameter("@PaySlip_Visiable",IsPayslipView.Checked?true:false),
                          new MySqlParameter("@RateID",CommissionRateDD.SelectedValue),
                          new MySqlParameter("@Comments",TxtComments.Text.Trim()),
                          new MySqlParameter("@Created_By",StateHelper.userid),
                          new MySqlParameter("@Created_Date",DateTime.Now),
                          new MySqlParameter("@Is_Active",IsActive.Checked?true:false)


                       };
                if (DAL.ExecuteNonQuery(_trans, CommandType.Text, query, paramaters.ToArray()) == 1)
                {
                    getdata();
                    buttonscheck();
                    message("Record Saved Successfully", false);
                   // btnreset_Click(null, null);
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

    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void AdCodesTypeDD_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(AdCodesTypeDD.SelectedItem.Text == "Commission")
        {
            CommissionRateDD.Visible = true;
            commissionRate.Visible = true;
        }
        else
        {
            CommissionRateDD.Visible = false;
            commissionRate.Visible = false;
        }
        
    }

    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {
            MySqlTransaction _trans = null;
            using (var con = DAL.GetConnection())
            {

                _trans = con.BeginTransaction();
                string query = @"update lcs_hr.hrms_allownces_dedcution_detail set
                              Type_ID= @Type_ID,
                              AD_Code=@AD_Code,
                              FullName=@FullName,
                              Tax_Flag=@Tax_Flag,
                              PaymentMode=@PaymentMode,
                              Over_Time_Flag=@Over_Time_Flag,
                              Exclude_Absent=@Exclude_Absent,
                              PaySlip_Visiable=@PaySlip_Visiable,
                              RateID=@RateID,
                              Comments=@Comments,
                              Updated_By=@Updated_By,
                              Updated_Date=@updated_Date,
                              Is_Active=@Is_Active
                              where ID=@ID; 
                            ";
                MySqlParameter[] paramaters = new MySqlParameter[]
                       {
                          new MySqlParameter("@Type_ID",AdCodesTypeDD.SelectedValue),
                          new MySqlParameter("@AD_Code",TxtAdCode.Text.Trim()),
                          new MySqlParameter("@FullName",TxtName.Text.Trim()),
                          new MySqlParameter("@Tax_Flag",IsTaxFlag.Checked?true:false),
                          new MySqlParameter("@PaymentMode",Payment_Mode.SelectedValue),
                          new MySqlParameter("@Over_Time_Flag",OverTimeFlag.Checked?true:false),
                          new MySqlParameter("@Exclude_Absent",IsExcludeAbsent.Checked?true:false),
                          new MySqlParameter("@PaySlip_Visiable",IsPayslipView.Checked?true:false),
                          new MySqlParameter("@RateID",CommissionRateDD.SelectedValue),
                          new MySqlParameter("@Comments",TxtComments.Text.Trim()),
                          new MySqlParameter("@Updated_By",StateHelper.userid),
                          new MySqlParameter("@updated_Date",DateTime.Now),
                          new MySqlParameter("@Is_Active",IsActive.Checked?true:false),
                          new MySqlParameter("@ID",txtID.Text)


                       };
                if (DAL.ExecuteNonQuery(_trans, CommandType.Text, query, paramaters.ToArray()) == 1)
                {
                    getdata();
                    buttonscheck();
                    message("Record Saved Successfully", false);
                    // btnreset_Click(null, null);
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