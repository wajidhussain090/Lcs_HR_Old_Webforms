using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class emp_PromotionAwards : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Promotion Awards";
        DataRow dr = LCS.checkrights("003", "002", "008");page_id = "003002008";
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
                if (!IsPostBack)
                {
                    Session[page_id] = null;
                    getdata();
                    SetColumns();
                    buttonscheck();

                }
                else
                {
                    if (txtanouncedate.Enabled)
                        if (Request[txtanouncedate.UniqueID].Length > 0)
                        {
                            txtanouncedate.Text = Request[txtanouncedate.UniqueID];
                            _annDate.SelectedDate = DateTime.Parse(Request[txtanouncedate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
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
            haveImage.Value = "0";
            _FromDate.SelectedDate = StateHelper.workingdate;
            _annDate.SelectedDate = StateHelper.workingdate;
            txtempdesc.Text = "";
            txtempcode.Text = "";
            txtreco.Text = "";
            txtamount.Text = "";
            txtcomments.Text = "";
            ddlpatype.SelectedValue = "00";
            txtbranchid.Text = "Auto Generated";
            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT 
    CODE,
    ep.name NAME,
ep.Emp_no,
    CASE PA_Type
        WHEN 'P' THEN 'Promotion'
        ELSE 'Award'
    END patype,
    ReasonForRecognition,
    DATE_FORMAT(Announcement_Date, '%e/%m/%Y') Announcement_Date,
    DATE_FORMAT(FromDate, '%e/%m/%Y') FromDate,
    Amount,
    (ifnull((SELECT count(*) FROM hr_docs where emp_no=pa.emp_no and SNo=pa.code and DocFlag='PA'),0))hasFile
    
FROM
    hr_employeepromotionawards pa
        INNER JOIN
    hr_employeepersonaldetail ep ON pa.emp_no = ep.EMP_NO INNER JOIN lcs_user_location lul ON ep.P_CITY_CODE = lul.city_code  WHERE lul.userid = '" + StateHelper.userid + "' ORDER BY CODE desc");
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
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT CODE, ep.name NAME, pa.Emp_No, PA_Type, ReasonForRecognition, Announcement_Date, FromDate, Amount, pa.Comments,(ifnull((SELECT count(*) FROM hr_docs where emp_no=pa.emp_no and SNo=pa.code and DocFlag='PA'),0))hasFile  FROM hr_employeepromotionawards pa INNER JOIN hr_employeepersonaldetail ep ON pa.emp_no=ep.EMP_NO WHERE pa.Code = '" + ls.Text.Trim() + "'");
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtbranchid.Text = ls.Text;
                        txtempdesc.Text = dt.Rows[0]["name"].ToString();
                        txtempcode.Text = dt.Rows[0]["emp_no"].ToString();
                        ddlpatype.SelectedValue = dt.Rows[0]["PA_Type"].ToString();
                        txtreco.Text = dt.Rows[0]["ReasonForRecognition"].ToString();
                        _annDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["Announcement_Date"]);
                        _FromDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["FromDate"]);
                        txtamount.Text = dt.Rows[0]["Amount"].ToString();
                        txtcomments.Text = dt.Rows[0]["comments"].ToString();
                        if (Convert.ToInt32(dt.Rows[0]["hasFile"]) > 0)
                        {
                            haveImage.Value = "1";
                        }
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

        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {

            using (var con = DAL.GetConnection())
            {
                // if (DAL.checkexist("hr_employeepromotionawards", "ShiftCode='" + ddlpatype.SelectedValue + "' and Emp_No = '" + txtempcode.Text.Trim() + "'") == "no")
                // {
                string ID = LCS.GetID("hr_employeepromotionawards", "CODE");
                string qry = @"insert into hr_employeepromotionawards values (@id,@emp_no,@PAtype,@reason,@announcedate,@fromdate,@amount,@comments,@createdby,@createddate,@updatedby,@updateddate);";

                decimal paAmount = 0m;
                if(!decimal.TryParse(txtamount.Text,out paAmount))
                {
                    paAmount = 0m;
                }
                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                          new MySqlParameter("@id",ID),
                          new MySqlParameter("@Emp_no",txtempcode.Text.Trim()),
                          new MySqlParameter("@PAtype",ddlpatype.SelectedValue),
                          new MySqlParameter("@reason",txtreco.Text.Trim()),
                          new MySqlParameter("@announcedate",_annDate.SelectedDate),
                          new MySqlParameter("@fromdate",_FromDate.SelectedDate),
                          new MySqlParameter("@amount",paAmount),
                          new MySqlParameter("@comments",txtcomments.Text.Trim()),
                          new MySqlParameter("@createdby",StateHelper.userid),
                          new MySqlParameter("@createddate",DateTime.Now),
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@updateddate",DateTime.Now),
                        };


                if (docUploader.UploadedFiles.Count > 0)
                {

                    qry += @"INSERT INTO hr_docs VALUES (@Emp_no,  @DocFlag,  @SNo,  @Doc, @Ext ) ;";
                    paramaters.Add(new MySqlParameter("@DocFlag", "PA"));
                    paramaters.Add(new MySqlParameter("@SNo", ID));
                    paramaters.Add(new MySqlParameter("@Doc", docUploader.UploadedFiles[0].InputStream.ReadAllBytes()));
                    paramaters.Add(new MySqlParameter("@Ext", docUploader.UploadedFiles[0].GetExtension()));

                }

                _transaction = con.BeginTransaction();
                int rowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters.ToArray());
                _transaction.Commit();

                if (rowsInserted == -1)
                {
                    throw new ArgumentException("Error while inserting data in the database.");
                }
                getdata();
                buttonscheck();
                message("Record Saved Successfully", false);
                //}
                //else
                //{
                //    throw new ArgumentException("Entry already exists.");
                //}
            }
        }
        catch (ArgumentException ex)
        {

            try
            {
                if (_transaction != null)
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }

            message(ex.Message, true);
        }
        catch (MySqlException ex)
        {
            try
            {
                if (_transaction != null)
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Database Error", true);

        }
        catch (Exception ex)
        {
            try
            {
                if (_transaction != null)
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }

    }

    protected void btnupdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                if (DAL.checkexist("hr_employeepromotionawards", "PA_Type='" + ddlpatype.SelectedValue + "' and Emp_No = '" + txtempcode.Text.Trim() + "' and Announcement_Date = '" + _annDate.SelectedDate + "' and CODE <> '" + txtbranchid.Text.Trim() + "'") == "no")
                {
                    string qry = @"update hr_employeepromotionawards set emp_no=@emp_no,PA_Type=@patype,ReasonForRecognition=@reason,Announcement_Date=@announcedate,fromdate=@fromdate,Amount=@amount,comments=@comments,updatedby = @updatedby,updated_date=@updateddate where CODE = @id;";

                    decimal paAmount = 0m;
                    if(!decimal.TryParse(txtamount.Text, out paAmount))
                    {
                        paAmount = 0m;
                    }
                    List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                          new MySqlParameter("@id",txtbranchid.Text),
                          new MySqlParameter("@emp_no",txtempcode.Text.Trim()),
                          new MySqlParameter("@PAtype",ddlpatype.SelectedValue),
                          new MySqlParameter("@reason",txtreco.Text.Trim()),
                          new MySqlParameter("@announcedate",_annDate.SelectedDate),
                          new MySqlParameter("@fromdate",_FromDate.SelectedDate),
                          new MySqlParameter("@amount",paAmount),
                          new MySqlParameter("@comments",txtcomments.Text.Trim()),
                          new MySqlParameter("@updatedby",Session["userid"]),
                          new MySqlParameter("@updateddate",DateTime.Now),
                        };
                    if (docUploader.UploadedFiles.Count > 0)
                    {

                        if (haveImage.Value == "1")
                            qry += @"UPDATE  hr_docs  SET 
    Doc = @Doc,Ext = @Ext  
WHERE Emp_no = @Emp_no  
  AND DocFlag = @DocFlag  
  AND SNo = @SNo ;";
                        else
                        {
                            qry += @"INSERT INTO hr_docs VALUES (@Emp_no,  @DocFlag,  @SNo,  @Doc, @Ext ) ;";
                        }
                        paramaters.Add(new MySqlParameter("@DocFlag", "PA"));
                        paramaters.Add(new MySqlParameter("@SNo", txtbranchid.Text.Trim()));
                        paramaters.Add(new MySqlParameter("@Doc", docUploader.UploadedFiles[0].InputStream.ReadAllBytes()));
                        paramaters.Add(new MySqlParameter("@Ext", docUploader.UploadedFiles[0].GetExtension()));

                    }
                    _transaction = con.BeginTransaction();

                    int rowsUpdated = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters.ToArray());
                    _transaction.Commit();


                    if (rowsUpdated == -1)
                    {
                        throw new ArgumentException("Error while updating data in the database");
                    }
                    getdata();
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

            try
            {
                if (_transaction != null)
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }

            message(ex.Message, true);
        }
        catch (MySqlException ex)
        {
            try
            {
                if (_transaction != null)
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Database Error", true);

        }
        catch (Exception ex)
        {
            try
            {
                if (_transaction != null)
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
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
                if (LCS.CheckReferences("hr_employeepromotionawards", new Dictionary<string, object> { { "CODE", txtbranchid.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = "Delete FROM hr_docs WHERE Emp_no=@empNo AND DocFlag='PA' AND trim(sno)=@sno;";
                qry += @"delete from hr_employeepromotionawards where CODE = @ID"; ;
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@ID",txtbranchid.Text.Trim()),
                          new MySqlParameter("@empNo",txtempcode.Text.Trim()),
                          new MySqlParameter("@sno",txtbranchid.Text.Trim()),
                        };
                int rowsDeleted = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                if (rowsDeleted == -1)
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

    public void bindCombo(DropDownList ddl)
    {
        ddl.Items.Clear();
        DataTable dt = null;
        if (ddl.ID == ddlpatype.ID)
        {
            dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, "SELECT CODE, Name FROM hr_shiftdetails ");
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
    protected void txtempdesc_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtempdesc.Text.Trim());
            if (result != null)
            {
                if (result.Length == 2)
                {


                    if(result[0].Split('~').Count()==2)
                    {
                        if(LCS.CheckEmployeeExistence(result[0].Split('~')[1], result[1]))
                    {
                            txtempdesc.Text = result[0].Split('~')[1];
                        txtempcode.Text = result[1];
                        ddlpatype.Focus();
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
    protected void lnkDownload_Click(object sender, EventArgs e)
    {
        try
        {
            ImageButton lnk = (ImageButton)sender;
            string PaAwardId = ((LinkButton)lnk.FindControl("lnkgbrid")).Text.Trim();
            string _empNo = ((Label)lnk.FindControl("lblEmp_no")).Text.Trim();

            string redirectPath = string.Format("../DownloadHandler.ashx?Emp_no={0}&DocFlag={1}&Sno={2}&fileName={3}", _empNo, "PA", PaAwardId, "_PromotionAward");
            Response.Redirect(redirectPath, false);
            Context.ApplicationInstance.CompleteRequest();

        }
        catch (Exception ex)
        {

            message(ex.Message, true);
        }
    }
}