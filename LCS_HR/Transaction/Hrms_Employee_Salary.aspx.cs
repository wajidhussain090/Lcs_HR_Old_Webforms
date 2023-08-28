using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Transaction_Hrms_Employee_Salary : System.Web.UI.Page
{


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Salary Details";
        DataRow dr = LCS.checkrights("003", "002", "004"); page_id = "003002004";
        if (dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();
            StateHelper.isAdmin = dr[3].ToString();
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
                  
                }
                else
                {
                    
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
    protected void buttonscheck()
    {
        btnsave.Enabled = false;
      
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
                
            }
            if (StateHelper.Delete == "1")
            {
               
            }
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
    protected void getdata()
    {
        try
        {
         
            using (var con = DAL.GetConnection())
            {
                string query = $@"  SELECT a.ID AS ID ,a.EMP_NO ,ad.FullName AS Allownce,a.Amount,a.Comments AS Comments,IF(a.IsActive=b'1','True','False') AS IsActive,
u.Name AS Created_By
FROM hrms_fix_allownces a
INNER JOIN hrms_allownces_dedcution_detail ad ON ad.AD_Code=a.AD_Code
INNER JOIN lcs_users u ON u.userID=a.Created_By
ORDER BY a.EMP_NO DESC; ";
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
        catch(Exception ex)
        {
            throw new ArgumentException("Error while fetching data.");
        }

    }


    protected void btnsave_Click(object sender, EventArgs e)
    {
        decimal Salary = 0;
        decimal BasicSalary = 0;
        decimal AllownceAmount = 0;
        decimal HouseRent = 0;
        decimal Medical = 0;
        decimal Utility = 0;
        string query = "";    //(basic) (house rent) (medical) (utility)
        string[] ADCodes = { "F000001", "F000002", "F000003", "F000004" };
        try
        {

            Salary = decimal.Parse(txtFixBasicSalary.Text);
            if (Salary >= 40000)
            {
                BasicSalary = ((Salary * 65) / 100);
                AllownceAmount = Salary - BasicSalary;
                HouseRent = ((BasicSalary * 30) / 100);
                Medical = ((BasicSalary * 10) / 100);
                Utility = AllownceAmount - (HouseRent + Medical);  
            }
            decimal[] SalaryBreakup = { BasicSalary, HouseRent, Medical, Utility };
            MySqlTransaction _trans = null;
            using (var con = DAL.GetConnection())
            {

                if (StateHelper.isAdmin != "1")
                {
                    if (Convert.ToDateTime(StateHelper.workingdate.ToString("MM/dd/yyyy")) != Convert.ToDateTime(LCS.GetEmpCreatedate(txtEmployeeCode.Text.Trim()).ToString("MM/dd/yyyy")))
                    {
                        throw new ArgumentException("Employee Entry Date is not matched.");
                    }

                }

                var chkentry = DAL.ExecuteDataTable(con, CommandType.Text, "select if(exists(SELECT 1 FROM hrms_fix_allownces WHERE EMP_NO='"+txtEmployeeCode.Text+"' LIMIT 1),1,0);");
                if (chkentry != null)
                {
                    if (chkentry.Rows[0][0].ToString() == "1")
                    {
                        throw new ArgumentException("Record already exist, For increment use Increment Form.");
                    }

                }
                _trans = con.BeginTransaction();

                if(Salary >=40000)
                {
                    for (int i = 0; i <4; i++)
                    {
                        query += $@"INSERT INTO lcs_hr.hrms_fix_allownces (
                              EMP_NO,
                              AD_Code,
                              Amount,
                              Comments,
                              MONTH,
                              YEAR,
                              Created_By,
                              created_Date
                            )
                            VALUES
                              (
                              @EMP_NO,
                              '{ADCodes[i]}',
                              {SalaryBreakup[i]},
                              @Comments,
                              @MONTH,
                              @YEAR,
                              @Created_By,
                              @created_Date
                              ); ";
                    }
                }
                else
                {
                    query = $@"INSERT INTO lcs_hr.hrms_fix_allownces (
                              EMP_NO,
                              AD_Code,
                              Amount,
                              Comments,
                              MONTH,
                              YEAR,
                              Created_By,
                              created_Date
                            )
                            VALUES
                              (
                              @EMP_NO,
                              'F000001',
                              {Salary},
                              @Comments,
                              @MONTH,
                              @YEAR,
                              @Created_By,
                              @created_Date
                              ); ";
                }


                
                MySqlParameter[] paramaters = new MySqlParameter[]
                       {
                          new MySqlParameter("@EMP_NO",txtEmployeeCode.Text.Trim()),
                          new MySqlParameter("@Comments","Standard salary breakup"),
                          new MySqlParameter("@MONTH",DateTime.Now.Month),
                          new MySqlParameter("@YEAR",DateTime.Now.Year),
                          new MySqlParameter("@Created_By",StateHelper.userid),
                          new MySqlParameter("@created_Date",DateTime.Now)
                        
                       };
                if (DAL.ExecuteNonQuery(_trans, CommandType.Text, query, paramaters.ToArray()) >= 1)
                {
                    getdata();
                    btnreset_Click(null, null);
                    message("Record Saved Successfully", false);
                    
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
            DropDownList ddlCountries = dg1.FooterRow.FindControl("DDAllownces") as DropDownList;
            TextBox empCode = dg1.FooterRow.FindControl("txtEmployeeCodeGrid") as TextBox;
            TextBox TxtAmount = dg1.FooterRow.FindControl("TxtAmount") as TextBox;
            TextBox TxtComments = dg1.FooterRow.FindControl("TxtComments") as TextBox;
            CheckBox IsActiveCheck = dg1.FooterRow.FindControl("IsActiveCheck") as CheckBox;
            MySqlTransaction _trans = null;
            using (var con = DAL.GetConnection())
            {
                _trans = con.BeginTransaction();
                string query = $@"INSERT INTO lcs_hr.hrms_fix_allownces (
                              EMP_NO,
                              AD_Code,
                              Amount,
                              Comments,
                              IsActive,
                              MONTH,
                              YEAR,
                              Created_By,
                              created_Date
                            )
                            VALUES
                              (
                               @EMP_NO,
                              @AD_Code,
                              @Amount,
                              @Comments,
                              @IsActive,
                              @MONTH,
                              @YEAR,
                              @Created_By,
                              @created_Date
                             
                              ); ";

                MySqlParameter[] paramaters = new MySqlParameter[]
                       {
                          new MySqlParameter("@EMP_NO",empCode.Text.Trim()),
                          new MySqlParameter("@AD_Code",ddlCountries.SelectedValue),
                          new MySqlParameter("@Amount",decimal.Parse(TxtAmount.Text)),
                          new MySqlParameter("@Comments",TxtComments.Text.Trim()),
                          new MySqlParameter("@IsActive",IsActiveCheck.Checked?true:false),
                          new MySqlParameter("@MONTH",DateTime.Now.Month),
                          new MySqlParameter("@YEAR",DateTime.Now.Year),
                          new MySqlParameter("@Created_By",StateHelper.userid),
                          new MySqlParameter("@created_Date",DateTime.Now)

                       };
                if (DAL.ExecuteNonQuery(_trans, CommandType.Text, query, paramaters.ToArray()) >= 1)
                {
                    getdata();
                    btnreset_Click(null, null);
                    message("Record Saved Successfully", false);

                }
                else
                {
                    throw new ArgumentException("Database Error");
                }

            }




        }
        catch(ArgumentException)
        {


        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.", true);
        }
    }

    protected void dg1_DataBound(object sender, EventArgs e)
    {
        DropDownList ddlCountries = dg1.FooterRow.FindControl("DDAllownces") as DropDownList;
        
        DataTable dt = new DataTable();
        using(var con = DAL.GetConnection())
        {
            dt = DAL.ExecuteDataTable(con,CommandType.Text ,"SELECT AD_Code,FullName FROM hrms_allownces_dedcution_detail WHERE Type_ID NOT IN (2,1);");
        }

        ddlCountries.DataSource = dt;
        ddlCountries.DataTextField = "FullName";
        ddlCountries.DataValueField = "AD_Code";
        ddlCountries.DataBind();
        ddlCountries.Items.Insert(0, new ListItem("Select Allownce", "0"));

        


    }





    protected void dg1_RowEditing(object sender, GridViewEditEventArgs e)
    {
                
        dg1.EditIndex = e.NewEditIndex;
       
        getdata();
    }
    protected void dg1_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
    {
        //Setting the EditIndex property to -1 to cancel the Edit mode in Gridview  
        dg1.EditIndex = -1;
        getdata();
    }

    protected void dg1_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
       
    }

    
}
