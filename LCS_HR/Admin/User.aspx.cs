using System;
using System.Data;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data;
using MySql.Data.MySqlClient;
using System.Web.UI.HtmlControls;
using System.Text;
using System.IO;
using AjaxControlToolkit;



public partial class User: Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "User";
        page_id = "user";
    }
    #region Common Function
    public void SetColumns()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("text", typeof(string));
        dt.Columns.Add("value", typeof(string));

        int coulm = dg1.Columns.Count;
        for(int i = 0; i < coulm; i++)
        {           
            if(dg1.Columns[i].HeaderText != "")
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
                string srch = "";
                
                if (dv.Table.Columns[ddlsearch.SelectedValue].DataType != typeof(String))
                {
                    sb.Append(string.Concat("CONVERT(", srch, ", System.String)"));
                    sb.Append(string.Concat(" LIKE '%", txtsearch.Text, "%'"));
                    dv.RowFilter = sb.ToString();
                }
                else
                {
                    dv.RowFilter = ddlsearch.SelectedValue + "  like '%" + txtsearch.Text.Trim() + "%'";
                }
            }
            if(dv.Count == 0)
            {
                dv = dt.DefaultView;
                message("Record not found.", true);
            }
            dg1.DataSource = dv;
            dg1.DataBind();
        }
        catch (Exception ex)
        {
            message(ex.Message, true);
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
        if (ModeUpdate.Value == "0")
        {
            btnsave.Enabled = true;
        }
        else
        {
            btnupdate.Enabled = true;
            btndelete.Enabled = true;
        }
    }

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["userid"] != null && StateHelper.roleDesc == "Administrator")
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {

                    StateHelper.SignatureFilePath = null;
                    //IEnumerable<string> dirPaths = new List<string>() { @"Uploads\sig", @"Uploads\pic" };
                    //foreach (string dirPath in dirPaths)
                    //{
                    //    foreach (string __file in Directory.GetFiles(Server.MapPath(dirPath)))
                    //    {
                    //        File.Delete(__file);
                    //    }
                    //}


                    Session[page_id] = null;
                    getdata();
                    SetColumns();
                    buttonscheck();


                }
                else
                {
                    if(Request[txtVoucherDate.UniqueID].Length > 0)
                    {
                        txtVoucherDate.Text = Request[txtVoucherDate.UniqueID];
                        _expiryDate.SelectedDate = DateTime.Parse(Request[txtVoucherDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);

                    }
                }
            }
            catch(ArgumentException ex)
            {
                message(ex.Message, true);
            }
            catch(MySqlException ex)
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

        txtUserID.Text = "Auto Generated";

        txtLocationID.Text = "";
        txtLocationDescription.Text = "";
        txtPassword.Text = "";

        _expiryDate.SelectedDate = StateHelper.workingdate;

        checkBoxActive.Text = "Active";
        checkBoxActive.Checked = true;

        txtFullName.Text = "";
        txtUserName.Text = "";
        txtJobDescription.Text = "";
        txtamtlimit.Text = "";
        imgSignature.Src = "";

        ModeUpdate.Value = "0";

        using (var con = DAL.GetConnection())
        {
            var sqlQuery = @"
SELECT
	userID,
    username,    
    Name,
    job_desc,        
    roleDescription    
FROM v_getusers order by userID asc

";
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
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
            string roleFetchingQuery = "select RoleID,Description from lcs_users_roles";

            DataTable _dtRoleID = DAL.ExecuteDataTable(con, CommandType.Text, roleFetchingQuery);
            if (_dtRoleID != null)
            {

                DataRow row = _dtRoleID.NewRow();
                row[1] = "<- Please Select ->";
                row[0] = "00";
                _dtRoleID.Rows.InsertAt(row, 0);

                ddlUserRole.DataSource = _dtRoleID;
                ddlUserRole.DataValueField = "RoleID";
                ddlUserRole.DataTextField = "Description";
                ddlUserRole.DataBind();

            }
        }

    }
    protected void lnkCode_Click(object sender, EventArgs e)
    {
        try
        {

            LinkButton lnkUserID = (LinkButton)sender;


            string __userID = lnkUserID.Text.Trim();

            ModeUpdate.Value = "1";
            string _sqlQuery = @"
 SELECT 
userID,
password,
 username,
  Name,
  job_desc,
  signature,  
  active,
  Expiry_date,
  user_role,
  roleDescription,
  Loc_Code,
  locDescription,
amt_limit
FROM v_getusers  
where userID=@userID
 limit 1;";



            using (var _connection = DAL.GetConnection())
            {
                MySqlDataReader dataReader = DAL.ExecuteReader(_connection, CommandType.Text, _sqlQuery, new MySqlParameter[] { new MySqlParameter("@userID", __userID) });

                using (dataReader)
                {
                    if (dataReader != null)
                    {

                        while (dataReader.Read())
                        {

                            txtUserID.Text = __userID;
                            txtPassword.Text = LCS.Decrypt(dataReader.GetString("password").Trim());
                            txtLocationID.Text = dataReader.GetString("Loc_Code");
                            txtLocationDescription.Text = dataReader.GetString("locDescription");
                            _expiryDate.SelectedDate = dataReader.GetDateTime("Expiry_date");
                            txtUserName.Text = dataReader.GetString("username");
                            txtFullName.Text = dataReader.GetString("Name");
                            txtJobDescription.Text = dataReader.GetString("job_desc");
                            checkBoxActive.Checked = dataReader.GetString("active") == "1" ? true : false;
                            checkBoxActive.Text = dataReader.GetString("active") == "1" ? "Active" : "Inactive";
                            ddlUserRole.SelectedValue = dataReader.GetString("user_role");
                            txtamtlimit.Text = dataReader.GetString("amt_limit");

                            if (dataReader["signature"].GetType() != typeof(DBNull))
                            {
                                imgSignature.Src = "data:image/jpeg;base64," + Convert.ToBase64String((byte[])dataReader["signature"]);
                            }
                            else
                            {
                                imgSignature.Src = "";
                            }
                        }

                    }


                }
            }


            buttonscheck();
        }
        catch (Exception ex)
        {
            message(ex.Message, true);
        }
    }

    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl,false);
Context.ApplicationInstance.CompleteRequest();
        ModeUpdate.Value = "0";
    }

    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {

                ValidateInuptsInsert(con);
                InsertData(con);
                getdata();
                buttonscheck();
                message("Record Saved Successfully", false);

            }
        }
        catch (Exception ex)
        {
            message(ex.Message, true);
        }
    }
    protected void InsertData(MySqlConnection con)
    {
        string _userID = LCS.GetID("lcs_users", "userid ");

        string _insertQuery = @"
                INSERT INTO lcs_users
VALUES
(
@userID,
@username,
@password,
@Name,
@job_desc,
@signature,
@photo,
@active,
@createdby,
@createddate,
@updatedby,
@updateddate,
@Expiry_date,
@user_role,
@Loc_Code,
@amt_limit)

                ";

        //byte array list for storing image bytes
        List<byte[]> imagesList = new List<byte[]>();
        bool haveSignature = false;
        /* 
         * 0 index for Signature
         * 1 index for Picture
         */

        if (imagesList.Count == 0)
        {

            using (MemoryStream signatureStream = new MemoryStream())
            {
                if (!string.IsNullOrEmpty(StateHelper.SignatureFilePath))
                {
                    using (System.Drawing.Image employeeSignature = System.Drawing.Image.FromFile(StateHelper.SignatureFilePath))
                    {
                        employeeSignature.GetThumbnailImage(200, 100, null, IntPtr.Zero).Save(signatureStream, System.Drawing.Imaging.ImageFormat.Jpeg);

                        imagesList.Add(signatureStream.ToArray());
                        haveSignature = true;

                    }
                }
            }

            if (File.Exists(StateHelper.SignatureFilePath))
            {
                File.Delete(StateHelper.SignatureFilePath);
                StateHelper.SignatureFilePath = null;
            }



        }
        if (string.IsNullOrEmpty(txtamtlimit.Text)) txtamtlimit.Text = "0";
        List<MySqlParameter> paramaters = new List<MySqlParameter>
                						{
                    new MySqlParameter("@userID",_userID),
                    new MySqlParameter("@username",txtUserName.Text.Trim()),
                    new MySqlParameter("@password",LCS.Encrypt(txtPassword.Text.Trim())),
                    new MySqlParameter("@Name",txtFullName.Text.Trim()),
                    new MySqlParameter("@job_desc",txtJobDescription.Text.Trim()),
                    new MySqlParameter("@signature",DBNull.Value),
                    new MySqlParameter("@photo",DBNull.Value),
                    new MySqlParameter("@active",checkBoxActive.Checked?"1":"0"),
                    new MySqlParameter("@createdby",StateHelper.userid),
                    new MySqlParameter("@createddate",DateTime.Now),
                    new MySqlParameter("@updatedby",StateHelper.userid),
                    new MySqlParameter("@updateddate",DateTime.Now),
                    new MySqlParameter("@Expiry_date",_expiryDate.SelectedDate),
                    new MySqlParameter("@user_role",ddlUserRole.SelectedValue),
                    new MySqlParameter("@amt_limit",txtamtlimit.Text.Trim()),
                    new MySqlParameter("@Loc_Code",txtLocationID.Text.Trim())

                						 
                						};

        if (haveSignature)
        {
            paramaters[5].Value = imagesList[0];
        }



        int i = DAL.ExecuteNonQuery(con, CommandType.Text, _insertQuery, paramaters.ToArray());

        if (i == -1)
        {
            throw new Exception("Error occurs");
        }
        else
        {
            //*** allow default location to user
            int j = DAL.ExecuteNonQuery(con, CommandType.Text, "INSERT INTO lcs_user_location VALUES(@userID,@Loc_Code)", paramaters.ToArray());

            if (j == -1)
            {
                throw new Exception("Error occurs");
            }


        }

    }
    #region Custom Functions

    private void ValidateInuptsInsert(MySqlConnection con)
    {

        if (_expiryDate.SelectedDate < StateHelper.workingdate)
        {
            txtVoucherDate.Focus();
            throw new ArgumentException("Expiry date should be less than current date.");
        }
        MySqlParameter[] _parameters ={                
                new MySqlParameter("@loc_code",txtLocationID.Text.Trim()) ,
                new MySqlParameter("@locDescription",txtLocationDescription.Text.Trim()),
                new MySqlParameter("@username",txtUserName.Text.Trim()),                
                new MySqlParameter("@userID",txtUserID.Text.Trim())

                };

        StringBuilder _sqlQuery = new StringBuilder();


        _sqlQuery.Append(@"
        SELECT 
        	IF(EXISTS( SELECT code FROM hr_city WHERE code = @loc_code AND fullname = @locDescription LIMIT 1), 1, 0); ");

        if (ModeUpdate.Value == "0")
        {
            _sqlQuery.Append(@"  SELECT IF(EXISTS( SELECT username FROM lcs_users WHERE username = @username AND Loc_Code = @loc_code LIMIT 1), 1, 0);       ");
        }
        else
        {
            _sqlQuery.Append(@"SELECT IF(EXISTS( SELECT username FROM lcs_users WHERE username = @username AND Loc_Code = @loc_code and userID<>@userID LIMIT 1), 1, 0);       ");
        }


        if (!string.IsNullOrEmpty(txtLocationID.Text.Trim()))
        {

            var dataReader = DAL.ExecuteReader(con, CommandType.Text, _sqlQuery.ToString(), _parameters.ToArray());

            if (dataReader != null)
            {
                using (dataReader)
                {
                    dataReader.Read();

                    if (dataReader.GetInt32(0) == 0)
                    {

                        txtLocationDescription.Focus();
                        throw new ArgumentException("Location ID or Account description does not exist in database.");

                    }
                    dataReader.NextResult();
                    dataReader.Read();

                    if (dataReader.GetInt32(0) == 1)
                    {

                        txtUserName.Focus();
                        throw new ArgumentException("User Name already exists in database.");

                    }


                }
            }

        }

    }
    private void ValidateInputsForUpdate(MySqlConnection _connection)
    {
        decimal __debitAmount, __creditAmount, __quantity;

        if (!decimal.TryParse(txtUserName.Text, out __debitAmount))
        {
            txtUserName.Focus();
            throw new ArgumentException("Enter a Valid Decimal Value");
        }

        if (!decimal.TryParse(txtFullName.Text, out __creditAmount))
        {
            txtFullName.Focus();
            throw new ArgumentException("Enter a Valid Decimal Value");
        }

        if (!decimal.TryParse(txtJobDescription.Text, out __quantity))
        {
            txtJobDescription.Focus();
            throw new ArgumentException("Enter a Valid Decimal Value");
        }




    }
    #endregion
    private void UpdateData()
    {
        StringBuilder _sqlQuery = new StringBuilder();

        _sqlQuery.Append(@" 
UPDATE lcs_users
SET
username =@username,
password =@password,
Name =@Name,
job_desc =@job_desc,
active =@active,
updatedby =@updatedby,
updateddate =@updateddate,
Expiry_date =@Expiry_date,
user_role =@user_role,
Loc_Code =@Loc_Code,
amt_limit=@amt_limit
");
        if (StateHelper.SignatureFilePath != null)
        {
            //todo
            _sqlQuery.Append(",signature =@signature ");
        }

        _sqlQuery.Append(" WHERE userID = @userID;");
        //            "
        //WHERE userID = @userID;

        //");

        using (var con = DAL.GetConnection())
        {

            ValidateInuptsInsert(con);
            if (string.IsNullOrEmpty(txtamtlimit.Text)) txtamtlimit.Text = "0";
            List<MySqlParameter> paramaters = new List<MySqlParameter>()
						{
						 new MySqlParameter("@userID",txtUserID.Text.Trim()),
                            new MySqlParameter("@username",txtUserName.Text.Trim()),
                        new MySqlParameter("@password",LCS.Encrypt(txtPassword.Text.Trim())),
                        new MySqlParameter("@Name",txtFullName.Text.Trim()),
                        new MySqlParameter("@job_desc",txtJobDescription.Text.Trim()),                        
                        new MySqlParameter("@active",checkBoxActive.Checked?"1":"0"),
                        new MySqlParameter("@updatedby",StateHelper.userid),
                        new MySqlParameter("@updateddate",DateTime.Now),
                        new MySqlParameter("@Expiry_date",_expiryDate.SelectedDate),
                        new MySqlParameter("@user_role",ddlUserRole.SelectedValue),
                        new MySqlParameter("@Loc_Code",txtLocationID.Text.Trim()),
                        new MySqlParameter("@amt_limit",txtamtlimit.Text.Trim())
                      
						};


            //byte array list for storing image bytes
            List<byte[]> imagesList = new List<byte[]>();
            bool haveSignature = false;
            /* 
             * 0 index for Signature
             * 1 index for Picture
             */

            if (imagesList.Count == 0)
            {

                using (MemoryStream signatureStream = new MemoryStream())
                {
                    if (!string.IsNullOrEmpty(StateHelper.SignatureFilePath))
                    {
                        using (System.Drawing.Image employeeSignature = System.Drawing.Image.FromFile(StateHelper.SignatureFilePath))
                        {
                            employeeSignature.GetThumbnailImage(200, 100, null, IntPtr.Zero).Save(signatureStream, System.Drawing.Imaging.ImageFormat.Jpeg);

                            imagesList.Add(signatureStream.ToArray());
                            haveSignature = true;

                        }
                    }
                }
                if (File.Exists(StateHelper.SignatureFilePath))
                {
                    File.Delete(StateHelper.SignatureFilePath);
                    StateHelper.SignatureFilePath = null;
                }
            }
            if (haveSignature)
            {
                paramaters.Add(new MySqlParameter("signature", imagesList[0]));
                //paramaters[6].Value = imagesList[0];
            }

            int i = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery.ToString(), paramaters.ToArray());

            if (i == -1)
            {
                throw new Exception("Error occured");
            }
           
        }
    }
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {
            UpdateData();
            getdata();
            buttonscheck();
            message("Record updated Successfully", false);


        }
        catch (Exception ex)
        {
            message(ex.Message, true);

        }

    }


    protected void btndelete_Click(object sender, EventArgs e)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {


                if (LCS.ChkReferences2("lcs_users", "userID", txtUserID.Text.Trim()))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from lcs_users  where userID= @userID";
                MySqlParameter[] paramaters = new MySqlParameter[]
						{
						  new MySqlParameter("@userID",txtUserID.Text.Trim()),
						};

                int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                if (i == -1)
                {
                    throw new Exception("No Record deleted.Error occured");
                }
                getdata();
                buttonscheck();
                message("Record deleted Successfully", false);
            }
        }
        catch (Exception ex)
        {
            message(ex.Message, true);
        }

    }

    protected void dg1_PageIndexChanging(object sender, GridViewPageEventArgs e)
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



    protected void txtLocationDescription_TextChanged(object sender, EventArgs e)
    {
        string[] result = LCS.SplitString(txtLocationDescription.Text.Trim());
        if (result != null)
        {
            if (result.Length == 2)
            {
                txtLocationDescription.Text = result[0];
                txtLocationID.Text = result[1];
                ddlUserRole.Focus();
            }

        }
    }
    //protected void anyUploader_UploadComplete(object sender, AjaxFileUploadEventArgs e)
    //{
    //    //call the correct upload complete handler if possible
    //    /* 
    //     * sig=79107797-9AB0-044B-B0A2-00CF8A8F0A57
    //     *    D85C027C-D9ED-9144-9161-29E8179EA5CB
    //     * 
    //     */
    //    if (Request.QueryString["uplCtrlID"] != null)
    //    {
    //        //uplCtrlID (the query string param we injected with the overriden JS function)
    //        //contains the ID of the uploader.
    //        //We'll use that to fire the appropriate event handler...
    //        if (Request.QueryString["uplCtrlID"] == imgUploadPhoto.ClientID)
    //            imgUploadPhoto_UploadComplete(imgUploadPhoto, e);
    //        else if (Request.QueryString["uplCtrlID"] == imgUploadSignature.ClientID)
    //            imgUploadSignature_UploadComplete(imgUploadSignature, e);
    //        //etc (or use a switch block - whatever suits you)
    //    }
    //}
    //protected void imgUploadPhoto_UploadComplete(object sender, AjaxControlToolkit.AjaxFileUploadEventArgs e)
    //{

    //    StateHelper.PhotoFilePath = Server.MapPath("Uploads\\pic\\" + e.FileName);
    //    try
    //    {
    //        if (File.Exists(StateHelper.PhotoFilePath))
    //        {
    //            File.Delete(StateHelper.PhotoFilePath);
    //        }
    //        imgUploadPhoto.SaveAs(StateHelper.PhotoFilePath);
    //    }
    //    catch (Exception ex)
    //    {
    //        //todo
    //    }
    //}
    protected void imgUploadSignature_UploadComplete(object sender, AjaxFileUploadEventArgs e)
    {
        StateHelper.SignatureFilePath = Server.MapPath("Uploads\\sig\\" + e.FileName);


        try
        {
            if (e.FileSize > (3000000))
            {
                File.Delete(StateHelper.SignatureFilePath);
                StateHelper.SignatureFilePath = null;
                //throw new ArgumentException("File Size should be less than 3 MB");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Wolla", "alert('File Size should be less than 3 MB.');", true);
            }

            if (File.Exists(StateHelper.SignatureFilePath))
            {
                File.Delete(StateHelper.SignatureFilePath);
            }
            imgUploadSignature.SaveAs(StateHelper.SignatureFilePath);


        }        
        catch(ArgumentException ex)
        {
            message(ex.Message, true);
        }
        catch(MySqlException ex)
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
    protected void checkBoxActive_CheckedChanged(object sender, EventArgs e)
    {
        if (!checkBoxActive.Checked)
        {
            checkBoxActive.Text = "Inactive";
        }
        else
        {
            checkBoxActive.Text = "Active";
        }
    }

}