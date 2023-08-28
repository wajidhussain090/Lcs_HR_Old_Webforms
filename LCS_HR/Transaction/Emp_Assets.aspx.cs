using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;



public partial class emp_assets : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Assets";
        DataRow dr = LCS.checkrights("003", "001", "004");page_id = "003001004";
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
                    if (Request[txtToDate.UniqueID].Length > 0)
                    {
                        if (!string.IsNullOrEmpty(Request[txtToDate.UniqueID]))
                        {
                            DateTime t;

                            if (DateTime.TryParse(Request[txtToDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out t))
                            {
                                txtToDate.Text = Request[txtToDate.UniqueID];
                                _ToDate.SelectedDate = t;
                            }
                            else
                            {
                                txtToDate.Text = "";
                                _ToDate.SelectedDate = null;


                            }

                        }
                    }
                    else
                    {
                        txtToDate.Text = "";
                        _ToDate.SelectedDate = null;


                    }
                    if (txtFromDate.Enabled)
                        if (Request[txtFromDate.UniqueID].Length > 0)
                        {
                            txtFromDate.Text = Request[txtFromDate.UniqueID];
                            _FromDate.SelectedDate = DateTime.Parse(Request[txtFromDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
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
            _ToDate.SelectedDate = null;
            txtempdesc.Text = "";
            txtempcode.Text = "";
            txtempdesc.Enabled = true;
            txtassetdesc.Text = "";
            txtassetcode.Text = "";
            txtToDate.Text = "";
            txtcomments.Text = "";
            txtbranchid.Text = "Auto Generated";

            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT 
                                                                            ea.Code,
                                                                            ca.Name asset,
                                                                            pd.NAME emp_name,
                                                                            DATE_FORMAT(ea.FromDate,'%e/%m/%Y') FromDate,
                                                                            IFNULL(DATE_FORMAT(ea.todate,'%e/%m/%Y'),null) todate
                                                                            FROM
                                                                            hr_employeeassets ea INNER JOIN hr_companyassets ca ON ca.Code=ea.asset_code
                                                                            INNER JOIN hr_employeepersonaldetail pd ON ea.Emp_No=pd.EMP_NO
                                                                            order by eA.CODE desc");
                if (dt != null)
                {
                    if (dt.Rows.Count == 0)
                    {
                        dt.Rows.Add(dt.NewRow());
                        dg1.DataSource = dt;
                        dg1.DataBind();
                        dg1.Rows[0].Visible = false;
                    }
                    else
                    {
                        dg1.DataSource = dt;
                        dg1.DataBind();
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
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT ea.Code, ca.Name asset,ea.asset_code, pd.NAME emp_name, ea.Emp_No, ea.FromDate, ea.todate,ea.comments FROM hr_employeeassets ea INNER JOIN hr_companyassets ca ON ca.Code=ea.asset_code INNER JOIN hr_employeepersonaldetail pd ON ea.Emp_No=pd.EMP_NO WHERE ea.Code ='" + ls.Text.Trim() + "'");
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtbranchid.Text = ls.Text;
                        txtassetdesc.Text = dt.Rows[0]["asset"].ToString();
                        txtassetcode.Text = dt.Rows[0]["asset_code"].ToString();
                        txtempdesc.Text = dt.Rows[0]["emp_name"].ToString();
                        txtempcode.Text = dt.Rows[0]["emp_no"].ToString();
                        _FromDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["fromdate"]);
                        if (dt.Rows[0]["todate"] != DBNull.Value)
                        {
                            _ToDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["todate"]);
                        }
                        else
                        {
                            _ToDate.SelectedDate = null;
                            txtToDate.Clear();

                        }
                        txtcomments.Text = dt.Rows[0]["comments"].ToString();
                    }

                }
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
        try
        {
            using (var con = DAL.GetConnection())
            {
                DataSet ds = new DataSet();
                string qry = "";
                qry = "SELECT pd.NAME FROM hr_employeeassets ea  INNER JOIN hr_employeepersonaldetail pd ON ea.Emp_No=pd.EMP_NO WHERE todate IS NULL and ea.asset_code='" + txtassetcode.Text.Trim() + "'";

                ds = DAL.ExecuteDataset(con, CommandType.Text, qry);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    throw new ArgumentException(string.Format("Asset already assigned to \"{0}\"", ds.Tables[0].Rows[0][0]));
                }
                ds.Clear();
                qry = "SELECT 1 FROM hr_employeeassets WHERE asset_code='" + txtassetcode.Text.Trim() + "' AND @fromdate BETWEEN fromdate AND todate;SELECT 1 FROM hr_employeeassets WHERE asset_code='" + txtassetcode.Text.Trim() + "' AND @todate BETWEEN fromdate AND todate";

                List<MySqlParameter> _params = new List<MySqlParameter>()
                { 
                        new MySqlParameter("@fromdate",_FromDate.SelectedDate),
                        new MySqlParameter("@todate",_ToDate.SelectedDate)
                };

                ds = DAL.ExecuteDataset(con, CommandType.Text, qry, _params.ToArray());
                if (ds.Tables[0].Rows.Count > 0)
                {
                    throw new ArgumentException("From Date is already exist");
                }
                else if (ds.Tables[1].Rows.Count > 0)
                {
                    throw new ArgumentException("To Date is already exist");
                }
                ds.Clear();
                qry = "SELECT 1 FROM hr_employeeassets WHERE asset_code='" + txtassetcode.Text.Trim() + "' AND FromDate  between @fromdate and @todate;SELECT 1 FROM hr_employeeassets WHERE asset_code='" + txtassetcode.Text.Trim() + "' and ToDate  between @fromdate and @todate";
                ds = DAL.ExecuteDataset(con, CommandType.Text, qry, _params.ToArray());
                if (ds.Tables[0].Rows.Count > 0)
                {
                    throw new ArgumentException("From Date already in range");
                }
                else if (ds.Tables[1].Rows.Count > 0)
                {
                    throw new ArgumentException("To Date already in range");
                }
                else
                {
                    string ID = LCS.GetID("hr_employeeassets", "CODE");
                    qry = @"insert into hr_employeeassets values (@code,@asset,@emp_no,@fromdate,@todate,@comments,@createdby,@createddate,@updatedby,@updateddate)";
                    List<MySqlParameter> paramaters = new List<MySqlParameter>  
                        {
                          new MySqlParameter("@code",ID),
                          new MySqlParameter("@emp_no",txtempcode.Text.Trim()),
                          new MySqlParameter("@asset",txtassetcode.Text.Trim()),
                          new MySqlParameter("@fromdate",_FromDate.SelectedDate),
                          new MySqlParameter("@todate",_ToDate.SelectedDate),
                          new MySqlParameter("@comments",txtcomments.Text.Trim()),
                          new MySqlParameter("@createdby",Session["userid"]),
                          new MySqlParameter("@createddate",DateTime.Now),
                          new MySqlParameter("@updatedby",Session["userid"]),
                          new MySqlParameter("@updateddate",DateTime.Now),
                        };

                    //if (!string.IsNullOrEmpty(txtToDate.Text))
                    //{
                    //    DateTime t;
                    //    if (DateTime.TryParse(txtToDate.Text, new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out t))
                    //    {

                    //        paramaters.Add(new MySqlParameter("@todate", t));
                    //    }
                    //    else
                    //    {
                    //        txtToDate.Focus();
                    //        throw new ArgumentException("Enter a valid date.");
                    //    }
                    //}
                    //else
                    //{
                    //    paramaters.Add(new MySqlParameter("@todate", DBNull.Value));
                    //}

                    int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters.ToArray());

                    if (i == -1)
                    {
                        throw new ArgumentException("Error while inserting data in the database.");
                    }
                    //else
                    //{
                    //    DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT CODE FROM hr_employeebankdetails WHERE EMP_NO='" + txtempcode.Text.Trim() + "' and code <> '" + ID + "' ORDER BY CODE DESC LIMIT 1");
                    //    if (dt != null)
                    //    {
                    //        if (dt.Rows.Count > 0)
                    //        {
                    //            qry = "update hr_employeebankdetails set todate=@todate where CODE=@code";
                    //            MySqlParameter[] para1 = new MySqlParameter[]
                    //    {
                    //      new MySqlParameter("@code",dt.Rows[0][0].ToString()),
                    //      new MySqlParameter("@todate",_FromDate.SelectedDate.Value.AddDays(-1)),
                    //    };
                    //            DAL.ExecuteNonQuery(con, CommandType.Text, qry, para1);

                    //        }
                    //    }
                    //}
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

    private void CheckCurrentAsset(MySqlConnection con)
    {
        List<MySqlParameter> _params = new List<MySqlParameter>() {         
        new MySqlParameter("@Code",txtbranchid.Text.Trim()),
        new MySqlParameter("@asset_code",txtassetcode.Text.Trim())
        };

        var validations = LCS.Exists(new List<Tuple<string, string>>(){                   
                Tuple.Create<string,string>("hr_employeeassets","ToDate is null and code <> @Code and asset_code=@asset_code")            
        
        }, con, _params.ToArray());

        if (validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
        {

            throw new ArgumentException("You can not update this record. Employee currently owns this asset.");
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

                //** check null value which is not necessary in update **//
                //qry = "SELECT pd.NAME FROM hr_employeeassets ea  INNER JOIN hr_employeepersonaldetail pd ON ea.Emp_No=pd.EMP_NO WHERE todate IS NULL and ea.asset_code='" + txtassetcode.Text.Trim() + "' and CODE <> '" + txtbranchid.Text.Trim() + "'";

                //ds = DAL.ExecuteDataset(con, CommandType.Text, qry);
                //if (ds.Tables[0].Rows.Count > 0)
                //{
                //    throw new ArgumentException("Asset Already Assign to " + ds.Tables[0].Rows[0][0].ToString() + "");
                //}
                ds.Clear();
                qry = "SELECT 1 FROM hr_employeeassets WHERE asset_code='" + txtassetcode.Text.Trim() + "' AND @fromdate BETWEEN fromdate AND todate and CODE <> '" + txtbranchid.Text.Trim() + "';SELECT 1 FROM hr_employeeassets WHERE asset_code='" + txtassetcode.Text.Trim() + "' AND @todate BETWEEN fromdate AND todate and CODE <> '" + txtbranchid.Text.Trim() + "'";
                CheckCurrentAsset(con);

                List<MySqlParameter> _params = new List<MySqlParameter>()
                { 
                        new MySqlParameter("@fromdate",_FromDate.SelectedDate),
                        new MySqlParameter("@todate",_ToDate.SelectedDate)
                };

                ds = DAL.ExecuteDataset(con, CommandType.Text, qry, _params.ToArray());
                if (ds.Tables[0].Rows.Count > 0)
                {
                    throw new ArgumentException("From Date is already exist");
                }
                else if (ds.Tables[1].Rows.Count > 0)
                {
                    throw new ArgumentException("To Date is already exist");
                }
                ds.Clear();
                qry = "SELECT 1 FROM hr_employeeassets WHERE asset_code='" + txtassetcode.Text.Trim() + "' AND FromDate  between @fromdate and @todate and CODE <> '" + txtbranchid.Text.Trim() + "';SELECT 1 FROM hr_employeeassets WHERE asset_code='" + txtassetcode.Text.Trim() + "' and ToDate  between @fromdate and @todate and CODE <> '" + txtbranchid.Text.Trim() + "'";
                ds = DAL.ExecuteDataset(con, CommandType.Text, qry, _params.ToArray());
                if (ds.Tables[0].Rows.Count > 0)
                {
                    throw new ArgumentException("From Date already in range");
                }
                else if (ds.Tables[1].Rows.Count > 0)
                {
                    throw new ArgumentException("To Date already in range");
                }
                else
                {
                    qry = @"update hr_employeeassets set asset_code=@asset,Emp_No=@emp,FromDate=@fromdate,ToDate=@todate,comments=@comments,updatedby = @updatedby,updated_date=@updateddate where CODE = @CODE";
                    List<MySqlParameter> paramaters = new List<MySqlParameter>  
                        {
                          new MySqlParameter("@code",txtbranchid.Text.Trim()),
                          new MySqlParameter("@asset",txtassetcode.Text.Trim()),
                          new MySqlParameter("@emp",txtempcode.Text.Trim()),
                          new MySqlParameter("@fromdate",_FromDate.SelectedDate),
                          new MySqlParameter("@comments",txtcomments.Text.Trim()),
                          new MySqlParameter("@updatedby",Session["userid"]),
                          new MySqlParameter("@updateddate",DateTime.Now),
                        };
                    if (!string.IsNullOrEmpty(txtToDate.Text))
                    {
                        DateTime t;
                        if (DateTime.TryParse(txtToDate.Text, new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out t))
                        {

                            paramaters.Add(new MySqlParameter("@todate", t));
                        }
                        else
                        {
                            txtToDate.Focus();
                            throw new ArgumentException("Enter a valid date.");
                        }
                    }
                    else
                    {
                        paramaters.Add(new MySqlParameter("@todate", DBNull.Value));
                    }
                    int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters.ToArray());

                    if (i == -1)
                    {
                        throw new ArgumentException("Error while updating data in the database");
                    }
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
                if (LCS.CheckReferences("hr_employeeassets", new Dictionary<string, object> { { "CODE", txtbranchid.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from hr_employeeassets where CODE = @CODE";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@CODE",txtbranchid.Text.Trim()),
                        };
                int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                if (i == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                else
                {
                    DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT CODE FROM hr_employeebankdetails WHERE EMP_NO='" + txtempcode.Text.Trim() + "' and code <> '" + txtbranchid.Text.Trim() + "' ORDER BY CODE DESC LIMIT 1");
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            qry = "update hr_employeebankdetails set todate=@todate where CODE=@code";
                            MySqlParameter[] para1 = new MySqlParameter[]
                        {
                          new MySqlParameter("@code",dt.Rows[0][0].ToString()),
                          new MySqlParameter("@todate",StateHelper.EndDate),
                        };
                            DAL.ExecuteNonQuery(con, CommandType.Text, qry, para1);

                        }
                    }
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
    protected void txtassetdesc_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtassetdesc.Text.Trim());
            if (result != null)
            {
                if(result.Count()==2)
                {
                    if(LCS.CheckAssetExistence(result[0], result[1]))
                    {
                    txtassetdesc.Text = result[0];
                    txtassetcode.Text = result[1];
                    txtempdesc.Focus();
                    }
                    else
                    {
                        txtassetdesc.Clear();
                        txtassetcode.Clear();
                        txtassetdesc.Focus();
                    }
                }
                else
                {
                    txtassetdesc.Clear();
                    txtassetcode.Clear();
                    txtassetdesc.Focus();
                }

            }
            else
            {
                txtassetdesc.Clear();
                txtassetcode.Clear();
                txtassetdesc.Focus();
            }
        }
        catch
        {
            txtassetdesc.Clear();
            txtassetcode.Clear();
            txtassetdesc.Focus();
        }
    }

}