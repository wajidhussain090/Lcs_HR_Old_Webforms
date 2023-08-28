using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class Shifts : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Shifts";
        DataRow dr = LCS.checkrights("002", "003", "003");page_id = "002003003";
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

            txtbid.Text = "Auto Generated";


            txtBeginIn.Clear();
            txtBeginOut.Clear();
            txtcfname.Clear();
            txtEndIn.Clear();
            txtEndOut.Clear();
            txtendtime.Clear();
            txtGraceTimeIn.Clear();
            txtGraceTimeOut.Clear();
            txtovertime.Clear();
            txtsearch.Clear();
            txtStartTime.Clear();



            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"
SELECT 
  CODE,
  NAME,
  TIME_FORMAT(Start_Time, '%H:%i') Start_Time,
  TIME_FORMAT(End_Time, '%H:%i') End_Time,
  TIME_FORMAT(Grace_Time_IN, '%H:%i') Grace_Time_IN,
  TIME_FORMAT(Grace_Time_OUT, '%H:%i') Grace_Time_OUT,
  NightShift 
FROM
  hr_shiftdetails where active='Y' 
ORDER BY CODE desc 
");
                if (dt != null)
                {
                    if (dt.Rows.Count == 0)
                    {
                        dt.Rows.Add(dt.NewRow());
                    }
                    dg1.DataSource = dt;
                    dg1.DataBind();
                    if (dt.Rows[0][0].ToString() == "")
                    {
                        dg1.Rows[0].Visible = false;
                    }
                }

                Session[page_id] = dt;
                Editmode.Value = "0";
            }
        }
        catch (Exception ex)
        {
            throw new ArgumentException("Error while fetching data.", ex);
        }

    }
    protected void bid_Click(object sender, EventArgs e)
    {
        try
        {
            Editmode.Value = "1";
            LinkButton _linkShiftCode = sender as LinkButton;
            string _shiftID = _linkShiftCode.Text.Trim();
            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"
SELECT 
    Code,
    Name,
    Start_Time,
    End_Time,
    Grace_Time_IN,
    Grace_Time_OUT,
    Begin_IN,
    End_IN,
    Begin_OUT,
    End_OUT,
    NightShift,
    OT_Start_Time
FROM
    hr_shiftdetails
where Code=@Code;
", new MySqlParameter("@Code", _shiftID));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtbid.Text = _shiftID;
                        txtcfname.Text = dt.Rows[0]["Name"].ToString();
                        txtStartTime.Text = TimeSpan.Parse(dt.Rows[0]["Start_Time"].ToString()).ToString(@"hh\:mm");
                        txtendtime.Text = TimeSpan.Parse(dt.Rows[0]["End_Time"].ToString()).ToString(@"hh\:mm");
                        txtGraceTimeIn.Text = TimeSpan.Parse(dt.Rows[0]["Grace_Time_IN"].ToString()).ToString(@"hh\:mm");
                        txtGraceTimeOut.Text = TimeSpan.Parse(dt.Rows[0]["Grace_Time_OUT"].ToString()).ToString(@"hh\:mm");
                        txtBeginIn.Text = TimeSpan.Parse(dt.Rows[0]["Begin_IN"].ToString()).ToString(@"hh\:mm");
                        txtEndIn.Text = TimeSpan.Parse(dt.Rows[0]["End_IN"].ToString()).ToString(@"hh\:mm");
                        txtBeginOut.Text = TimeSpan.Parse(dt.Rows[0]["Begin_OUT"].ToString()).ToString(@"hh\:mm");
                        txtEndOut.Text = TimeSpan.Parse(dt.Rows[0]["End_OUT"].ToString()).ToString(@"hh\:mm");
                        txtovertime.Text = TimeSpan.Parse(dt.Rows[0]["OT_Start_Time"].ToString()).ToString(@"hh\:mm");
                        if (dt.Rows[0]["NightShift"].ToString() == "Y") chknightshift.Checked = true; else chknightshift.Checked = false;
                    }

                }
            }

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
    private void ValidateInputs()
    {
        if(TimeSpan.Parse(txtStartTime.Text.Trim()) >= TimeSpan.Parse(txtendtime.Text.Trim()))
        {
            txtStartTime.Focus();
            throw new ArgumentException("Start Time should be less than End Time");
        }
        //if(TimeSpan.Parse(txtGraceTimeIn.Text.Trim()) > TimeSpan.Parse(txtGraceTimeOut.Text.Trim()))
        //{
        //    txtGraceTimeIn.Focus();
        //    throw new ArgumentException("Grace Time In should be less than or equal Grace Time Out");
        //}
        if(TimeSpan.Parse(txtBeginIn.Text.Trim()) >= TimeSpan.Parse(txtEndIn.Text.Trim()))
        {
            txtBeginIn.Focus();
            throw new ArgumentException("Begin In should be less than Begin Out");
        }
        if(TimeSpan.Parse(txtBeginOut.Text.Trim()) >= TimeSpan.Parse(txtEndOut.Text.Trim()))
        {
            txtBeginOut.Focus();
            throw new ArgumentException("Begin In should be less than Begin Out");
        }
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            DateTime start = DateTime.Parse(txtStartTime.Text, System.Globalization.CultureInfo.CurrentCulture);
            DateTime END = DateTime.Parse(txtendtime.Text, System.Globalization.CultureInfo.CurrentCulture);

            var TotalHours = END.TimeOfDay - start.TimeOfDay;

            using (var con = DAL.GetConnection())
            {
                if (DAL.checkexist("hr_shiftdetails", "NAME='" + txtcfname.Text.Trim() + "'") == "no")
                {
                    string ID = LCS.GetID("hr_shiftdetails", "CODE");
                    string qry = @"INSERT INTO hr_shiftdetails 
VALUES
  (
    @Code,
    @Name,
    @Start_Time,
    @End_Time,
    @Grace_Time_IN,
    @Grace_Time_OUT,
    @Begin_IN,
    @End_IN,
    @Begin_OUT,
    @End_OUT,
    @OT_Start_Time,
    @active,
    @NightShift,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date,
    @TotalHours
  ) ;

";
                    MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@Code",ID),
    new MySqlParameter("@Name",txtcfname.Text.Trim()),
    new MySqlParameter("@Start_Time",txtStartTime.Text.Trim()),
    new MySqlParameter("@End_Time",txtendtime.Text.Trim()),
    new MySqlParameter("@Grace_Time_IN",txtGraceTimeIn.Text.Trim()),
    new MySqlParameter("@Grace_Time_OUT",txtGraceTimeOut.Text.Trim()),
    new MySqlParameter("@Begin_IN",txtBeginIn.Text.Trim()),
    new MySqlParameter("@End_IN",txtEndIn.Text.Trim()),
    new MySqlParameter("@Begin_OUT",txtBeginOut.Text.Trim()),
    new MySqlParameter("@End_OUT",txtEndOut.Text.Trim()),
    new MySqlParameter("@OT_Start_Time","00:00"),
    new MySqlParameter("@Active","Y"),
    new MySqlParameter("@NightShift",chknightshift.Checked==true?"Y":"N"),
    new MySqlParameter("@CreatedBy",StateHelper.userid),
    new MySqlParameter("@Created_Date",DateTime.Now),
    new MySqlParameter("@UpdatedBy",StateHelper.userid),
    new MySqlParameter("@Updated_Date",DateTime.Now),
    new MySqlParameter("@TotalHours",decimal.Parse(TotalHours.Hours.ToString()))
                            
                          
                        };
                    int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                    if (i == -1)
                    {
                        throw new ArgumentException("Error while inserting data in the database.");
                    }
                    getdata();

                    buttonscheck();
                    message("Record Saved Successfully", false);
                }
                else
                {
                    throw new ArgumentException("Shift already exists");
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
                if (DAL.checkexist("hr_shiftdetails", "NAME='" + txtcfname.Text.Trim() + "' and CODE <> '" + txtbid.Text.Trim() + "'") == "no")
                {
                    string qry = @"UPDATE 
  hr_shiftdetails 
SET
  
  Name = @Name,
  Start_Time = @Start_Time,
  End_Time = @End_Time,
  Grace_Time_IN = @Grace_Time_IN,
  Grace_Time_OUT = @Grace_Time_OUT,
  Begin_IN = @Begin_IN,
  End_IN = @End_IN,
  Begin_OUT = @Begin_OUT,
  End_OUT = @End_OUT,
  OT_Start_Time = @OT_Start_Time,
  NightShift = @NightShift,    
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date 
WHERE Code = @Code ;

";
                    MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                         new MySqlParameter("@code",txtbid.Text.Trim()),
                            new MySqlParameter("@Name",txtcfname.Text.Trim()),
    new MySqlParameter("@Start_Time",txtStartTime.Text.Trim()),
    new MySqlParameter("@End_Time",txtendtime.Text.Trim()),
    new MySqlParameter("@Grace_Time_IN",txtGraceTimeIn.Text.Trim()),
    new MySqlParameter("@Grace_Time_OUT",txtGraceTimeOut.Text.Trim()),
    new MySqlParameter("@Begin_IN",txtBeginIn.Text.Trim()),
    new MySqlParameter("@End_IN",txtEndIn.Text.Trim()),
    new MySqlParameter("@Begin_OUT",txtBeginOut.Text.Trim()),
    new MySqlParameter("@End_OUT",txtEndOut.Text.Trim()),
    new MySqlParameter("@OT_Start_Time",txtovertime.Text.Trim()),
    new MySqlParameter("@NightShift",chknightshift.Checked==true?"Y":"N"),
    new MySqlParameter("@UpdatedBy",StateHelper.userid),
                            new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                    /* Recording Changes */
                    LCS.AuditChanges(con,"hr_shiftdetails","U",
                        new MySqlParameter[] { new MySqlParameter("@code",txtbid.Text.Trim()) });
                    int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                    if (i == -1)
                    {
                        throw new ArgumentException("Error while updating data in the database");
                    }
                    getdata();

                    buttonscheck();
                    message("Record updated successfully.", false);
                }
                else
                {
                    throw new ArgumentException("Shift already exists");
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

                if (LCS.CheckReferences("hr_shiftdetails", new Dictionary<string, object> { { "Code", txtbid.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }

                string qry = @"delete from hr_shiftdetails where CODE = @CODE";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@CODE",txtbid.Text.Trim()),
                        };
                /* Recording Changes */               

                LCS.AuditChanges(con,"hr_shiftdetails","D",
                        new MySqlParameter[] { new MySqlParameter("@code",txtbid.Text.Trim()) });
                int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                if (i == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                getdata();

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
            message("Unknown Error", true);
        }

    }
}