using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class emp_overtime : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Overtime Detail";
        DataRow dr = LCS.checkrights("003", "006", "001");page_id = "003006001";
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
        if (Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            pnlmessage.Visible = false;
            try
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ddd", "$('#txtduration').numeric();$('#txtamount').numeric();", true);
                if (!IsPostBack)
                {
                    Session[page_id] = null;
                    getdata();
                    SetColumns();
                    buttonscheck();

                }
                else
                {
                    if (txtFromDate.Enabled)
                        if (Request[txtFromDate.UniqueID].Length > 0)
                        {
                            txtFromDate.Text = Request[txtFromDate.UniqueID];
                            _FromDate.SelectedDate = DateTime.Parse(Request[txtFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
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
            _FromDate.SelectedDate = StateHelper.workingdate;
            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT 
                                                                          CODE,
                                                                          ep.NAME empname,
                                                                          DATE_FORMAT(DATE,'%e/%m/%Y') DATE,
                                                                          CONCAT(Duration,' / ',Unit) DU,
                                                                          TOTALAMOUNT amount
                                                                        FROM
                                                                          hr_employeeovertimedetails es INNER JOIN hr_employeepersonaldetail ep ON es.Emp_No=ep.EMP_NO
    INNER JOIN lcs_user_location lul ON lul.city_code= ep.P_CITY_CODE WHERE lul.userid='" + StateHelper.userid + "' order by CODE desc");
                if (dt != null)
                {
                    if (dt.Rows.Count == 0)
                    {
                        dt.Rows.Add(dt.NewRow());
                    }
                    dg1.DataSource = dt;
                    dg1.DataBind();
                    if(dt.Rows[0][0].ToString() == "")
                    {
                        dg1.Rows[0].Visible = false;
                    }
                }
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
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT CODE,es.Emp_No,ep.NAME,DATE,Duration,Unit,TotalAmount,Reason,AppAuth_PersonName FROM hr_employeeovertimedetails es INNER JOIN hr_employeepersonaldetail ep ON es.Emp_No = ep.EMP_NO WHERE es.code = '" + ls.Text.Trim() + "'");
                if (dt!=null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtbranchid.Text = ls.Text;
                        txtempdesc.Text = dt.Rows[0]["name"].ToString();
                        txtempcode.Text = dt.Rows[0]["emp_no"].ToString();
                        _FromDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["date"]);
                        txtduration.Text = dt.Rows[0]["duration"].ToString();
                        ddlunit.SelectedValue = dt.Rows[0]["unit"].ToString();
                        txtamount.Text = dt.Rows[0]["totalamount"].ToString();
                        txtcomments.Text = dt.Rows[0]["reason"].ToString();
                        txtauth.Text = dt.Rows[0]["AppAuth_PersonName"].ToString();
                    }
                    
                }
                
               
                //ddlcountry.SelectedValue = countryid.Text;
                //txtfname.Text = fname.Text;
                //txtsname.Text = sname.Text; 
            }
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
                DataSet ds = new DataSet();
                string qry = "";
                qry = "SELECT 1 FROM hr_employeeovertimedetails WHERE DATE= @date AND EMP_NO='" + txtempcode.Text.Trim() + "'";
                List<MySqlParameter> _params = new List<MySqlParameter>() { 
                        new MySqlParameter("@date",_FromDate.SelectedDate)};
                ds = DAL.ExecuteDataset(con,CommandType.Text,qry,_params.ToArray());
                if (ds.Tables[0].Rows.Count >0)
                {
                    throw new ArgumentException("Record already exist");
                }
                else
                {
                    string ID = LCS.GetID("hr_employeeovertimedetails", "CODE");
                    qry = @"insert into hr_employeeovertimedetails values (@id,@emp_no,@date,@Duration,@unit,@amount,@reason,@authperson,@createdby,@createddate,@updatedby,@updateddate)";
                    MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@id",ID),
                          new MySqlParameter("@emp_no",txtempcode.Text.Trim()),
                          new MySqlParameter("@date",_FromDate.SelectedDate),
                          new MySqlParameter("@Duration",txtduration.Text.Trim()),
                          new MySqlParameter("@Unit",ddlunit.SelectedValue),
                          new MySqlParameter("@amount",txtamount.Text.Trim()),
                          new MySqlParameter("@reason",txtcomments.Text.Trim()),
                          new MySqlParameter("@authperson",txtauth.Text.Trim()),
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
                    
                    ddlunit.SelectedValue = "00";
                    txtbranchid.Text = "Auto Generated";
                    txtempcode.Text = ""; txtempdesc.Text = ""; txtduration.Text = ""; txtamount.Text = ""; txtcomments.Text = ""; txtauth.Text = "";
                    getdata();
                    buttonscheck();
                    message("Record Saved Successfully", false);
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
                DataSet ds = new DataSet();
                string qry = "";
                qry = "SELECT 1 FROM hr_employeeovertimedetails WHERE date=@date AND EMP_NO='" + txtempcode.Text.Trim() + "'";
                List<MySqlParameter> _params = new List<MySqlParameter>() { 
                        new MySqlParameter("@date",_FromDate.SelectedDate)};
                ds = DAL.ExecuteDataset(con,CommandType.Text,qry,_params.ToArray());
                if (ds.Tables[0].Rows.Count >0)
                {
                    throw new ArgumentException("Record is already exist");
                }
                else
                {
                //if (DAL.checkexist("hr_employeeshifttimings", "ShiftCode='" + ddlshifts.SelectedValue + "' and Emp_No = '" + txtempcode.Text.Trim() + "' and ID <> '" + txtbranchid.Text.Trim() + "'") == "no")
                //{
                    qry = @"update hr_employeeovertimedetails set emp_no=@emp_no,date=@date,duration=@Duration,Unit=@unit,TotalAmount=@amount,Reason=@reason,AppAuth_PersonName=@authperson,updatedby = @updatedby,updated_date=@updateddate where CODE = @id";
                    MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@id",txtbranchid.Text),
                          new MySqlParameter("@emp_no",txtempcode.Text.Trim()),
                          new MySqlParameter("@date",_FromDate.SelectedDate),
                          new MySqlParameter("@Duration",txtduration.Text.Trim()),
                          new MySqlParameter("@Unit",ddlunit.SelectedValue),
                          new MySqlParameter("@amount",txtamount.Text.Trim()),
                          new MySqlParameter("@reason",txtcomments.Text.Trim()),
                          new MySqlParameter("@authperson",txtauth.Text.Trim()),
                          new MySqlParameter("@updatedby",Session["userid"]),
                          new MySqlParameter("@updateddate",DateTime.Now),
                        };
                    int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                    if (i == -1)
                    {
                        throw new ArgumentException("Error while updating data in the database");
                    }
                    
                    ddlunit.SelectedValue = "00"; 
                    txtbranchid.Text = "Auto Generated";
                    txtempcode.Text = ""; txtempdesc.Text = ""; txtduration.Text = ""; txtamount.Text = ""; txtcomments.Text = ""; txtauth.Text = "";
                    getdata();
                    buttonscheck();
                    message("Record updated Successfully", false);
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
                if (LCS.CheckReferences("hr_employeeovertimedetails", new Dictionary<string, object> { { "CODE", txtbranchid.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from hr_employeeovertimedetails where CODE = @ID";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@ID",txtbranchid.Text.Trim()),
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

    protected void dg1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if (Session[page_id] != null)
            {
                DataTable _dataTable = (DataTable) Session[page_id];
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
    
    protected void txtempdesc_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtempdesc.Text.Trim());
            if (result != null)
            {
                if (result.Length == 2)
                {


                    if(result[0].Split('~').Count() == 2)
                    {
                        if(LCS.CheckEmployeeExistence(result[0].Split('~')[1], result[1]))
                    {
                            txtempdesc.Text = result[0].Split('~')[1];
                        txtempcode.Text = result[1];
                        txtFromDate.Focus();
                    }
                    else
                    {
                        txtempdesc.Clear();
                        txtempcode.Clear();
                        txtempdesc.Focus();
                    }
                }
                else
                {
                    txtempdesc.Clear();
                    txtempcode.Clear();
                    txtempdesc.Focus();
                }
            }
            else
            {
                txtempdesc.Clear();
                txtempcode.Clear();
                txtempdesc.Focus();
            }
        }
            else
            {
                txtempdesc.Clear();
                txtempcode.Clear();
                txtempdesc.Focus();
            }
        }
        catch
        {
            txtempdesc.Clear();
            txtempcode.Clear();
            txtempdesc.Focus();
        }
    }
}