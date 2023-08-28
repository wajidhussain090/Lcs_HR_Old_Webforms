using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class Departments : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (new List<string> { "126", "159", "135", "125", "147", "163", "166" }.Contains(StateHelper.userid))
        {
            Label title = (Label)Master.FindControl("_pageTitle");
            title.Text = "Departments";
            DataRow dr = LCS.checkrights("002", "002", "001"); page_id = "002002001";
            if (dr != null)
            {
                StateHelper.Insert = dr[0].ToString();
                StateHelper.Update = dr[1].ToString();
                StateHelper.Delete = dr[2].ToString();
            }
            else
            {
                Response.Redirect("~/home.aspx", false); Context.ApplicationInstance.CompleteRequest();
            }
        }
        else
        {
            Response.Redirect("~/home.aspx", false); Context.ApplicationInstance.CompleteRequest();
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

    protected void BindParentDepart(MySqlConnection con)
    {
        DataTable dtParentDept = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT PDID,PDName FROM `hr_parentdepartment` WHERE `IsDeleted` = 0;");
        if (dtParentDept != null)
        {
            ddlParentDept.DataTextField = "PDName";
            ddlParentDept.DataValueField = "PDID";
            ddlParentDept.DataSource = dtParentDept;
            ddlParentDept.DataBind();
            ddlParentDept.Items.Insert(0, new ListItem("Select Parent Department", "00"));
        }
    }
    protected void getdata()
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT 
                                                                                    sd.`SDID` AS  SDID,
                                                                                    pd.`PDID` AS  PDID,
                                                                                    pd.`PDName` AS  PdeptName,
                                                                                    sd.`FullName` AS  SdeptName,
                                                                                    sd.`Courier_Dept` AS CourierDept,
                                                                                    sd.`ShortName` AS  ShortSDname,
                                                                                    c.`CompanyID` CID,
                                                                                    c.`Name` AS  Company,
                                                                                    b.`BUID` AS  BUID,
                                                                                    b.`Name` AS Bunit 
                                                                                    FROM hr_parentdepartment pd
                                                                                    INNER JOIN hr_subdepartment sd ON sd.`ParentID`= pd.`PDID`
                                                                                    INNER JOIN lcs_setup.`company` c ON c.`CompanyID` = pd.`CompanyId`
                                                                                    INNER JOIN lcs_setup.`businessunit` b ON b.`BUID` = pd.`BUID`
                                                                                    Where sd.Isdeleted = 0");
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

                BindParentDepart(con);
                BindCountry(con);

                Session[page_id] = dt;
                Editmode.Value = "0";
            }

            txtcfname.Text = "";
            txtcsname.Text = "";
            txtbid.Text = "Auto Generated";
            //txtLocationDescription.Text = "";
            //txtLocationID.Text = "";
            chkcourdept.Checked = false;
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
            chkcourdept.Checked = false;
            LinkButton depID = sender as LinkButton;
            string _SdepID = depID.Text.ToString();
            Label _lbl_PDID = (Label)depID.FindControl("lbl_PDID");
            Label _lblPDepName = (Label)depID.FindControl("lblPDepName");
            Label _lblSDname = (Label)depID.FindControl("lblSDname");
            Label _lblShortSDname = (Label)depID.FindControl("lbl_ShortSDname");
            Label _lbl_CID = (Label)depID.FindControl("lbl_CID");
            Label _lbl_Company = (Label)depID.FindControl("lbl_Company");
            Label _lbl_BUID = (Label)depID.FindControl("lbl_BUID");
            Label _lbl_Bunit = (Label)depID.FindControl("lbl_Bunit");
            Label _CourierDept = (Label)depID.FindControl("lbl_Courier_dep");

            using (var con = DAL.GetConnection())
            {
                BindCountry(con);
                BindBusinessUnit(con);
                BindParentDepart(con);
                hf_PDID.Value = _lbl_PDID.Text.ToString();
                txtbid.Text = _SdepID.ToString();
                txtcfname.Text = _lblSDname.Text.ToString();
                txtcsname.Text = _lblShortSDname.Text.ToString();
                ddlParentDept.SelectedValue = _lbl_PDID.Text.ToString();
                tab1DropDownpPCompany.SelectedValue = _lbl_CID.Text.ToString();
                tab1DropDownDivision.SelectedValue = _lbl_BUID.Text.ToString();

                ckb_IsPDept.Checked = false;
                if (_CourierDept.Text.ToString() == "Y")
                {
                    chkcourdept.Checked = true;
                }
                else
                {
                    chkcourdept.Checked = false;
                }
                buttonscheck();
                if (_lblSDname.Text.ToString() == _lblPDepName.Text.ToString())
                {
                    txtcfname.Enabled = false;
                    txtcsname.Enabled = false;
                    ddlParentDept.Enabled = false;
                    tab1DropDownpPCompany.Enabled = false;
                    tab1DropDownDivision.Enabled = false;
                    btndelete.Enabled = false;
                    btnupdate.Enabled = false;
                    message("Selected Record can not Update...!!!", false);
                }
                else
                {
                    txtcfname.Enabled = true;
                    txtcsname.Enabled = true;
                    ddlParentDept.Enabled = true;
                    tab1DropDownpPCompany.Enabled = true;
                    tab1DropDownDivision.Enabled = true;
                }
            }

        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.");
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
            MySqlTransaction trans_personaldetail = null;
            using (var con = DAL.GetConnection())
            {
                trans_personaldetail = con.BeginTransaction();
                if (ckb_IsPDept.Checked == true)
                {
                    //Insert into Parent Department and Detail Department with same Name
                    if (DAL.checkexist("hr_parentdepartment", string.Format("(PDName='{0}' OR ShortName = '{1}') AND CompanyID='{2}' and BUID ='{3}'", txtcfname.Text.Trim(), txtcsname.Text.Trim(), tab1DropDownpPCompany.SelectedValue, tab1DropDownDivision.SelectedValue.ToString())) == "no")
                    {
                        string PDID = LCS.GetID("hr_parentdepartment", "PDID");
                        string SDID = LCS.GetID("hr_subdepartment", "SDID");

                        string _insertQuery = @"INSERT INTO hr_parentdepartment VALUES(@PDID,@FullNAME, @ShortName, @CompanyID,@BUID, @IsDeleted, @CreatedBy, @Created_Date, @UpdatedBy, @Updated_Date);
                                                INSERT INTO hr_subdepartment VALUES(@SDID,@FullNAME,@ShortName,@PDID, @CreatedBy, @Created_Date, @UpdatedBy, @Updated_Date, @Courier_Dept, @IsDeleted)";
                        MySqlParameter[] paramaters = new MySqlParameter[]
                       {
                          new MySqlParameter("@PDID",PDID),
                          new MySqlParameter("@SDID",SDID),
                          new MySqlParameter("@FullNAME",txtcfname.Text.Trim()),
                          new MySqlParameter("@ShortName",txtcsname.Text.Trim()),
                          new MySqlParameter("@CompanyID",tab1DropDownpPCompany.SelectedValue.ToString()),
                          new MySqlParameter("@BUID",tab1DropDownDivision.SelectedValue.ToString()),
                          new MySqlParameter("@IsDeleted",false),
                          new MySqlParameter("@CreatedBy",Session["userid"]),
                          new MySqlParameter("@Created_Date",DateTime.Now),
                          new MySqlParameter("@UpdatedBy",DBNull.Value),
                          new MySqlParameter("@Updated_Date", DBNull.Value),
                          new MySqlParameter("@Courier_Dept",chkcourdept.Checked?"Y":"N")
                       };
                        string[] bulkstring_query = new string[] { "" };
                        bulkstring_query = _insertQuery.Split(';');


                        if (DAL.ExecuteNonQuery(trans_personaldetail, CommandType.Text, bulkstring_query, paramaters.ToArray()) == 1)
                        {
                            getdata();
                            buttonscheck();
                            message("Record Saved Successfully", false);
                        }
                        else
                        {
                            throw new ArgumentException("Database Error");
                        }
                    }
                    else
                    { throw new ArgumentException("Department already exists"); }
                }
                else
                {
                    if (ddlParentDept.SelectedValue.ToString() == "00")
                        throw new Exception("Select Parent Department");
                    //Insert into Parent Department and Detail Department with same Name
                    if (DAL.checkexist("hr_subdepartment", string.Format("(FullName='{0}' OR ShortName = '{1}') AND ParentID='{2}'", txtcfname.Text.Trim(), txtcsname.Text.Trim(), ddlParentDept.SelectedValue.ToString())) == "no")
                    {
                        string PDID = ddlParentDept.SelectedValue.ToString(); //LCS.GetID("hr_parentdepartment", "PDID");
                        string SDID = LCS.GetID("hr_subdepartment", "SDID");

                        string _insertQuery = @"INSERT INTO hr_subdepartment VALUES(@SDID,@FullNAME,@ShortName,@PDID, @CreatedBy, @Created_Date, @UpdatedBy, @Updated_Date, @Courier_Dept, @IsDeleted)";
                        MySqlParameter[] paramaters = new MySqlParameter[]
                       {
                          new MySqlParameter("@PDID",PDID),
                          new MySqlParameter("@SDID",SDID),
                          new MySqlParameter("@FullNAME",txtcfname.Text.Trim()),
                          new MySqlParameter("@ShortName",txtcsname.Text.Trim()),
                          new MySqlParameter("@CompanyID",tab1DropDownpPCompany.SelectedValue.ToString()),
                          new MySqlParameter("@BUID",tab1DropDownDivision.SelectedValue.ToString()),
                          new MySqlParameter("@IsDeleted",false),
                          new MySqlParameter("@CreatedBy",Session["userid"]),
                          new MySqlParameter("@Created_Date",DateTime.Now),
                          new MySqlParameter("@UpdatedBy",DBNull.Value),
                          new MySqlParameter("@Updated_Date", DBNull.Value),
                          new MySqlParameter("@Courier_Dept",chkcourdept.Checked?"Y":"N")
                       };
                        string[] bulkstring_query = new string[] { "" };
                        bulkstring_query = _insertQuery.Split(';');
                        if (DAL.ExecuteNonQuery(trans_personaldetail, CommandType.Text, bulkstring_query, paramaters.ToArray()) == 1)
                        {
                            getdata();
                            buttonscheck();
                            message("Record Saved Successfully", false);
                        }
                        else
                        {
                            throw new ArgumentException("Database Error");
                        }
                    }
                    else
                    { throw new ArgumentException("Department already exists"); }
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

    protected void btnupdate_Click(object sender, EventArgs e)
    {
        #region Old Work
        /*try
        {
            using (var con = DAL.GetConnection())
            {
                if (DAL.checkexist("hr_department", string.Format("(FullName='{0}' or ShortName = '{1}') and city_id='{3}' and CODE <> '{2}'", txtcfname.Text.Trim(), txtcsname.Text.Trim(), txtbid.Text.Trim(), "")) == "no")
                {
                    string qry = @"update hr_department set FullName = @fname,ShortName=@sname,city_id=@city_id,ParentID=@pID ,updatedby = @updatedby,updated_date=@updateddate, Courier_Dept=@cour_dept where CODE = @CODE";
                    MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@CODE",txtbid.Text.Trim()),
                          new MySqlParameter("@fname",txtcfname.Text.Trim()),
                          new MySqlParameter("@sname",txtcsname.Text.Trim()),
                          //new MySqlParameter("@city_id",txtLocationID.Text.Trim()),
                          new MySqlParameter("@pID",ddlParentDept.SelectedValue),
                          new MySqlParameter("@updatedby",Session["userid"]),
                          new MySqlParameter("@updateddate",DateTime.Now),
                          new MySqlParameter("@cour_dept",chkcourdept.Checked?"Y":"N"),
                        };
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
                    throw new ArgumentException("Department already exists");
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
        }*/
        #endregion

        try
        {
            MySqlTransaction trans_personaldetail = null;
            using (var con = DAL.GetConnection())
            {
                trans_personaldetail = con.BeginTransaction();
                if (ckb_IsPDept.Checked == true)
                {
                    //Update into Parent Department and Detail Department with same Name
                    ValidateInputsForUpdate(con);

                    string PDID = ddlParentDept.SelectedValue.ToString() == "00" ? hf_PDID.Value.ToString() : ddlParentDept.SelectedValue.ToString();
                    string SDID = txtbid.Text.ToString();

                    string _updateQuery = @"UPDATE hr_parentdepartment 
                                                                        SET PDName =  @FullNAME, ShortName = @ShortName, 
                                                                        CompanyID = @CompanyID,
                                                                        BUID = @BUID, 
                                                                        IsDeleted = @IsDeleted, 
                                                                        UpdatedBy = @UpdatedBy,
                                                                        Updated_Date = @Updated_Date
                                                                        WHERE PDID = @PDID;
                                                UPDATE hr_subdepartment 
                                                                        SET FullName =@FullNAME,
                                                                        ShortName =@ShortName,
                                                                        ParentID =@PDID,
                                                                        UpdatedBy =@UpdatedBy, 
                                                                        Updated_Date =@Updated_Date, 
                                                                        Courier_Dept= @Courier_Dept, 
                                                                        IsDeleted = @IsDeleted
                                                                        WHERE SDID =  @SDID";
                    MySqlParameter[] paramaters = new MySqlParameter[]
                   {
                          new MySqlParameter("@PDID",PDID),
                          new MySqlParameter("@SDID",SDID),
                          new MySqlParameter("@FullNAME",txtcfname.Text.Trim()),
                          new MySqlParameter("@ShortName",txtcsname.Text.Trim()),
                          new MySqlParameter("@CompanyID",tab1DropDownpPCompany.SelectedValue.ToString()),
                          new MySqlParameter("@BUID",tab1DropDownDivision.SelectedValue.ToString()),
                          new MySqlParameter("@IsDeleted",false),
                          new MySqlParameter("@UpdatedBy",Session["userid"]),
                          new MySqlParameter("@Updated_Date", DateTime.Now),
                          new MySqlParameter("@Courier_Dept",chkcourdept.Checked?"Y":"N")
                   };
                    string[] bulkstring_query = new string[] { "" };
                    bulkstring_query = _updateQuery.Split(';');


                    if (DAL.ExecuteNonQuery(trans_personaldetail, CommandType.Text, bulkstring_query, paramaters.ToArray()) == 1)
                    {
                        getdata();
                        buttonscheck();
                        message("Record Saved Successfully", false);
                    }
                    else
                    {
                        throw new ArgumentException("Database Error");
                    }
                }
                else
                {
                    if (ddlParentDept.SelectedValue.ToString() == "00")
                        throw new Exception("Select Parent Department");
                    //Update into Parent Department and Detail Department with same Name
                    ValidateInputsForUpdate(con);
                    string PDID = ddlParentDept.SelectedValue.ToString(); //LCS.GetID("hr_parentdepartment", "PDID");
                    string SDID = txtbid.Text.ToString();//LCS.GetID("hr_subdepartment", "SDID");

                    string _updateQuery = @"UPDATE hr_subdepartment
                                                                   SET FullName =@FullNAME,
                                                                   ShortName =@ShortName,
                                                                   ParentID =@PDID,
                                                                   UpdatedBy =@UpdatedBy, 
                                                                   Updated_Date =@Updated_Date, 
                                                                   Courier_Dept= @Courier_Dept, 
                                                                   IsDeleted = @IsDeleted
                                                                   WHERE SDID =  @SDID";
                    MySqlParameter[] paramaters = new MySqlParameter[]
                   {
                          new MySqlParameter("@PDID",PDID),
                          new MySqlParameter("@SDID",SDID),
                          new MySqlParameter("@FullNAME",txtcfname.Text.Trim()),
                          new MySqlParameter("@ShortName",txtcsname.Text.Trim()),
                          new MySqlParameter("@CompanyID",tab1DropDownpPCompany.SelectedValue.ToString()),
                          new MySqlParameter("@BUID",tab1DropDownDivision.SelectedValue.ToString()),
                          new MySqlParameter("@IsDeleted",false),
                          new MySqlParameter("@UpdatedBy",Session["userid"]),
                          new MySqlParameter("@Updated_Date", DateTime.Now),
                          new MySqlParameter("@Courier_Dept",chkcourdept.Checked?"Y":"N")
                   };
                    string[] bulkstring_query = new string[] { "" };
                    bulkstring_query = _updateQuery.Split(';');
                    if (DAL.ExecuteNonQuery(trans_personaldetail, CommandType.Text, bulkstring_query, paramaters.ToArray()) == 1)
                    {
                        getdata();
                        buttonscheck();
                        message("Record Update Successfully", false);
                    }
                    else
                    {
                        throw new ArgumentException("Database Error");
                    }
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
    protected void btndelete_Click(object sender, EventArgs e)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {

                if (LCS.CheckReferences("hr_subdepartment", new Dictionary<string, object> { { "SDID", txtbid.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }

                if (LCS.CheckReferences("hr_parentdepartment", new Dictionary<string, object> { { "PDID", ddlParentDept.SelectedValue.ToString() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }

                string qry = "";
                qry = @"Update hr_subdepartment Set IsDeleted= @IsDelete where SDID = @CODE and ParentID = @PDID";
                //if (ValidateSubDepartandparentDetart(con, txtbid.Text.Trim(), ddlParentDept.SelectedValue.ToString() == "00" ? hf_PDID.Value.ToString() : ddlParentDept.SelectedValue.ToString()))
                //{
                //    qry = @"delete from hr_subdepartment where SDID = @CODE";
                //}

                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@CODE",txtbid.Text.Trim()),
                          new MySqlParameter("@IsDelete",true),
                          new MySqlParameter("@PDID",ddlParentDept.SelectedValue.ToString() == "00" ? hf_PDID.Value.ToString() : ddlParentDept.SelectedValue.ToString()),
                        };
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

    //protected void txtLocationDescription_TextChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        string[] result = LCS.SplitString(txtLocationDescription.Text.Trim());
    //        if (result != null)
    //        {
    //            if (result.Length == 2)
    //            {
    //                txtLocationDescription.Text = result[0];
    //                txtLocationID.Text = result[1];
    //                txtcfname.Focus();
    //            }
    //            else
    //            {
    //                txtLocationDescription.Clear();
    //                txtLocationID.Clear();
    //                txtLocationDescription.Focus();
    //            }

    //        }
    //    }
    //    catch (Exception ex)
    //    {

    //        ErrorLogger.LogError(ex);
    //        message("Unknown Error", true);
    //    }
    //}
    protected void ckb_IsPDept_CheckedChanged(object sender, EventArgs e)
    {
        if (ckb_IsPDept.Checked == true)
        {
            using (var con = DAL.GetConnection())
            {
                BindParentDepart(con);
                ddlParentDept.SelectedValue = "00";
                ddlParentDept.Enabled = false;
                txtcfname.Focus();

            }
        }
        else
        {
            ddlParentDept.Enabled = true;
            ddlParentDept.Focus();
        }
    }

    protected void tab1DropDownpPCompany_SelectedIndexChanged(object sender, EventArgs e)
    {
        //if (tab1DropDownpPcountry.SelectedValue.Trim() != "0")
        //{
        using (var con = DAL.GetConnection())
        {
            var divlist = LCS.GetDivision(con, Convert.ToInt32("1"), true);
            tab1DropDownDivision.DataTextField = "Name";
            tab1DropDownDivision.DataValueField = "Divisionid";
            tab1DropDownDivision.DataSource = divlist.Copy();
            tab1DropDownDivision.DataBind();
        }
        //}
    }

    protected void BindCountry(MySqlConnection con)
    {
        var companiesList = LCS.GetCompanies(con, Convert.ToInt32("1"), true);
        tab1DropDownpPCompany.DataTextField = "Name";
        tab1DropDownpPCompany.DataValueField = "CompanyID";
        tab1DropDownpPCompany.DataSource = companiesList.Copy();
        tab1DropDownpPCompany.DataBind();
    }

    protected void BindBusinessUnit(MySqlConnection con)
    {
        var divlist = LCS.GetDivision(con, Convert.ToInt32("1"), true);
        tab1DropDownDivision.DataTextField = "Name";
        tab1DropDownDivision.DataValueField = "Divisionid";
        tab1DropDownDivision.DataSource = divlist.Copy();
        tab1DropDownDivision.DataBind();
    }

    private void ValidateInputsForUpdate(MySqlConnection _connection)
    {

        MySqlParameter[] _parameters ={
        new MySqlParameter("@code",txtbid.Text.Trim()),
        new MySqlParameter("@FullName",txtcfname.Text.Trim()),
        new MySqlParameter("@ShortName",txtcsname.Text.Trim())
        };


        var _dataSetResults = LCS.Exists(
            new List<Tuple<string, string>>{
                Tuple.Create("hr_subdepartment","FullName=@FullName and SDID<>@code"),
                Tuple.Create("hr_subdepartment","ShortName=@ShortName and SDID<>@code")
            }
        , _connection, _parameters);

        if (_dataSetResults != null)
        {

            if (_dataSetResults.Tables[0].Rows[0][0].ToString() == "1")
            {
                txtcfname.Focus();
                throw new ArgumentException("Full Name already exists in database.");
            }
            if (_dataSetResults.Tables[1].Rows[0][0].ToString() == "1")
            {
                txtcsname.Focus();
                throw new ArgumentException("Short Name already exists in database.");
            }

        }
    }

    private void ValidateSubDepartandparentDetart(MySqlConnection _connection, string SDID, string PDID)
    {
        //MySqlParameter[] _parameters ={
        //new MySqlParameter("@code",PDID.Text.Trim()),
        //new MySqlParameter("@FullName",txtcfname.Text.Trim()),
        //new MySqlParameter("@ShortName",txtcsname.Text.Trim())
        //};


        //var _dataSetResults = LCS.Exists(
        //    new List<Tuple<string, string>>{
        //        Tuple.Create("hr_subdepartment","FullName=@FullName and SDID<>@code"),
        //        Tuple.Create("hr_subdepartment","ShortName=@ShortName and SDID<>@code")
        //    }
        //, _connection, _parameters);

        //if (_dataSetResults != null)
        //{

        //    if (_dataSetResults.Tables[0].Rows[0][0].ToString() == "1")
        //    {
        //        txtcfname.Focus();
        //        throw new ArgumentException("Full Name already exists in database.");
        //    }
        //    if (_dataSetResults.Tables[1].Rows[0][0].ToString() == "1")
        //    {
        //        txtcsname.Focus();
        //        throw new ArgumentException("Short Name already exists in database.");
        //    }

        //}
    }
}