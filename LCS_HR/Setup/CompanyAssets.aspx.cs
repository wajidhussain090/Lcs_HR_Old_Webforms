using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;


public partial class CompanyAssets: Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Compnay Assets";
        DataRow dr = LCS.checkrights("002", "002", "005");
        page_id = "002002005";
        if(dr != null)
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
            if(ddlsearch.SelectedItem.Text != "All")
            {

                if(dv.Table.Columns[ddlsearch.SelectedValue].DataType != typeof(String))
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
            if(dv.Count == 0)
            {
                dv = dt.DefaultView;
                message("Record not found.", true);
            }
            dg1.DataSource = dv;
            dg1.DataBind();
            Session[page_id] = dt;
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.", true);
        }

    }
    protected void message(string msg, bool error)
    {
        string color = "";
        if(error)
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
        if(ModeUpdate.Value == "0")
        {
            if(StateHelper.Insert == "1")
            {
                btnsave.Enabled = true;
            }
        }
        else
        {
            if(StateHelper.Update == "1")
            {
                btnupdate.Enabled = true;
            }
            if(StateHelper.Delete == "1")
            {
                btndelete.Enabled = true;
            }
        }
    }

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {

        if(Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {
                if(!IsPostBack)
                {
                    Session[page_id] = null;
                    getdata();
                    BindCombo();
                    SetColumns();
                    buttonscheck();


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

    private void BindGridData(MySqlConnection con)
    {
        var sqlQuery = @"SELECT
  comAsset.Code, comAsset.Name, ass_Stru.Description
FROM hr_companyassets comAsset
  INNER JOIN hr_assetstructure ass_Stru ON comAsset.Type = ass_Stru.Code
order by comAsset.Code desc
";

        /* Binding Grid */
        DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
        if(dt != null)
        {
            if(dt.Rows.Count == 0)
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


    protected void getdata()
    {


        txtAssetCode.Text = "Auto Generated";
        txtAssetName.Text = "";

        dropDownType.SelectedIndex = 0;


        ModeUpdate.Value = "0";

        try
        {
            using(var con = DAL.GetConnection())
            {
                BindGridData(con);
            }
        }
        catch(Exception)
        {
            throw new ArgumentException("Error while fetching data from database.");
        }
        finally
        {
            MakeControlsHide();
        }

    }

    protected void lnkCode_Click(object sender, EventArgs e)
    {
        try
        {

            LinkButton lnkbtnBankBookID = (LinkButton)sender;

            string _assetCode = lnkbtnBankBookID.Text.Trim();

            DataTable resultSet = new DataTable();
            using(var con = DAL.GetConnection())
            {
                string sqlQuery = @"SELECT
  assets.Code,
  assets.Name,
  assets.Type,
  assetStruc.Description,
  assets.Prop1,
  assets.Prop2,
  assets.Prop3,
  assets.Prop4,
  assets.Prop5,
  assets.Prop6,
  assets.Prop7,
  assets.Prop8,
  assets.Prop9,
  assets.Prop10
FROM hr_companyassets assets
  INNER JOIN hr_assetstructure assetStruc
    ON assets.Type = assetStruc.Code
WHERE assets.Code = @code";
                resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, new MySqlParameter("@Code", _assetCode));
            }


            if(resultSet != null)
            {
                if(resultSet.Rows.Count > 0)
                {
                    txtAssetCode.Text = _assetCode;
                    txtAssetName.Text = resultSet.Rows[0]["Name"].ToString();
                    txtProp1.Text = resultSet.Rows[0]["Prop1"].ToString();
                    txtProp2.Text = resultSet.Rows[0]["Prop2"].ToString();
                    txtProp3.Text = resultSet.Rows[0]["Prop3"].ToString();
                    txtProp4.Text = resultSet.Rows[0]["Prop4"].ToString();
                    txtProp5.Text = resultSet.Rows[0]["Prop5"].ToString();
                    txtProp6.Text = resultSet.Rows[0]["Prop6"].ToString();
                    txtProp7.Text = resultSet.Rows[0]["Prop7"].ToString();
                    txtProp8.Text = resultSet.Rows[0]["Prop8"].ToString();
                    txtProp9.Text = resultSet.Rows[0]["Prop9"].ToString();
                    txtProp10.Text = resultSet.Rows[0]["Prop10"].ToString();
                    dropDownType.SelectedValue = resultSet.Rows[0]["Type"].ToString();
                    ModeUpdate.Value = "1";
                    MakeControlsVisible(resultSet.Rows[0]["Type"].ToString());
                }

            }

            buttonscheck();
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error while fetching data from database.", true);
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
            using(var con = DAL.GetConnection())
            {

                ValidateInuptsInsert(con);
                string _assetCode = LCS.GetID("hr_companyassets", "Code");
                string _insertQuery = @"
INSERT INTO hr_companyassets 
VALUES
(
	@Code,
	@Name,
	@Type,
	@Prop1,
	@Prop2,
	@Prop3,
	@Prop4,
	@Prop5,
	@Prop6,
	@Prop7,
	@Prop8,
	@Prop9,
	@Prop10,
	@CreatedBy,
	@Created_Date,
	@UpdatedBy,
	@Updated_Date
)";

                MySqlParameter[] paramaters = new MySqlParameter[]
						{
						new MySqlParameter("@Code",_assetCode),                             
                             new MySqlParameter("@Name",txtAssetName.Text.Trim()),                           
                             new MySqlParameter("@Type",dropDownType.SelectedValue.Trim()),                             
                             new MySqlParameter("@Prop1",string.IsNullOrEmpty(txtProp1.Text.Trim())?DBNull.Value:(object)txtProp1.Text.Trim()),
                             new MySqlParameter("@Prop2",string.IsNullOrEmpty(txtProp2.Text.Trim())?DBNull.Value:(object)txtProp2.Text.Trim()),
                             new MySqlParameter("@Prop3",string.IsNullOrEmpty(txtProp3.Text.Trim())?DBNull.Value:(object)txtProp3.Text.Trim()),
                             new MySqlParameter("@Prop4",string.IsNullOrEmpty(txtProp4.Text.Trim())?DBNull.Value:(object)txtProp4.Text.Trim()),
                             new MySqlParameter("@Prop5",string.IsNullOrEmpty(txtProp5.Text.Trim())?DBNull.Value:(object)txtProp5.Text.Trim()),
                             new MySqlParameter("@Prop6",string.IsNullOrEmpty(txtProp6.Text.Trim())?DBNull.Value:(object)txtProp6.Text.Trim()),
                             new MySqlParameter("@Prop7",string.IsNullOrEmpty(txtProp7.Text.Trim())?DBNull.Value:(object)txtProp7.Text.Trim()),
                             new MySqlParameter("@Prop8",string.IsNullOrEmpty(txtProp8.Text.Trim())?DBNull.Value:(object)txtProp8.Text.Trim()),
                             new MySqlParameter("@Prop9",string.IsNullOrEmpty(txtProp9.Text.Trim())?DBNull.Value:(object)txtProp9.Text.Trim()),
                             new MySqlParameter("@Prop10",string.IsNullOrEmpty(txtProp10.Text.Trim())?DBNull.Value:(object)txtProp10.Text.Trim()),
                             new MySqlParameter("@createdby",StateHelper.userid),
                          new MySqlParameter("@Created_Date",DateTime.Now),
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now),
                             
						 
						};




                int NoOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, _insertQuery, paramaters);

                if(NoOfRowsInserted == -1)
                {
                    throw new ArgumentException("Error while inserting data in the database.");
                }
                getdata();
                buttonscheck();
                message("Record Saved Successfully", false);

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
    #region Custom Functions

    private void ValidateInuptsInsert(MySqlConnection con)
    {
        MySqlParameter[] _parameters ={        
        new MySqlParameter("@Name",txtAssetName.Text.Trim())
        };

        var _dataSet = LCS.Exists(
            new List<Tuple<string, string>>
            {
                Tuple.Create("hr_companyassets","Name=@Name")               
                
            }, con, _parameters
            );

        if(_dataSet != null)
        {

            if(_dataSet.Tables[0].Rows[0][0].ToString() == "1")
            {
                txtAssetName.Focus();
                throw new ArgumentException("Asset name already exists in database.");
            }


        }

    }
    private void ValidateInputsForUpdate(MySqlConnection con)
    {


        MySqlParameter[] _parameters ={        
        new MySqlParameter("@Name",txtAssetName.Text.Trim()),
        new MySqlParameter("@Code",txtAssetCode.Text.Trim())
        };

        

        var _dataSet = LCS.Exists(
            new List<Tuple<string, string>>
            {
                Tuple.Create("hr_companyassets","Name=@Name and Code<>@Code")               
                
            }, con, _parameters
            );

        if(_dataSet != null)
        {

            if(_dataSet.Tables[0].Rows[0][0].ToString() == "1")
            {
                txtAssetName.Focus();
                throw new ArgumentException("Asset name already exists in database.");
            }


        }
    }
    #endregion
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {

            string _sqlQuery = @"
UPDATE 
hr_companyassets Set	
	Name=@Name,
	Type=@Type,
	Prop1=@Prop1,
	Prop2=@Prop2,
	Prop3=@Prop3,
	Prop4=@Prop4,
	Prop5=@Prop5,
	Prop6=@Prop6,
	Prop7=@Prop7,
	Prop8=@Prop8,
	Prop9=@Prop9,
	Prop10=@Prop10,
    UpdatedBy=@UpdatedBy,
	Updated_Date=@Updated_Date
WHERE
	Code=@Code";


            using(var _connection = DAL.GetConnection())
            {

                ValidateInputsForUpdate(_connection);
                MySqlParameter[] paramaters = new MySqlParameter[]
						{					
                            new MySqlParameter("@Code",txtAssetCode.Text.Trim()),                             
                             new MySqlParameter("@Name",txtAssetName.Text.Trim()),                           
                             new MySqlParameter("@Type",dropDownType.SelectedValue.Trim()),                             
                             new MySqlParameter("@Prop1",string.IsNullOrEmpty(txtProp1.Text.Trim())?DBNull.Value:(object)txtProp1.Text.Trim()),
                             new MySqlParameter("@Prop2",string.IsNullOrEmpty(txtProp2.Text.Trim())?DBNull.Value:(object)txtProp2.Text.Trim()),
                             new MySqlParameter("@Prop3",string.IsNullOrEmpty(txtProp3.Text.Trim())?DBNull.Value:(object)txtProp3.Text.Trim()),
                             new MySqlParameter("@Prop4",string.IsNullOrEmpty(txtProp4.Text.Trim())?DBNull.Value:(object)txtProp4.Text.Trim()),
                             new MySqlParameter("@Prop5",string.IsNullOrEmpty(txtProp5.Text.Trim())?DBNull.Value:(object)txtProp5.Text.Trim()),
                             new MySqlParameter("@Prop6",string.IsNullOrEmpty(txtProp6.Text.Trim())?DBNull.Value:(object)txtProp6.Text.Trim()),
                             new MySqlParameter("@Prop7",string.IsNullOrEmpty(txtProp7.Text.Trim())?DBNull.Value:(object)txtProp7.Text.Trim()),
                             new MySqlParameter("@Prop8",string.IsNullOrEmpty(txtProp8.Text.Trim())?DBNull.Value:(object)txtProp8.Text.Trim()),
                             new MySqlParameter("@Prop9",string.IsNullOrEmpty(txtProp9.Text.Trim())?DBNull.Value:(object)txtProp9.Text.Trim()),
                             new MySqlParameter("@Prop10",string.IsNullOrEmpty(txtProp10.Text.Trim())?DBNull.Value:(object)txtProp10.Text.Trim()),
                             new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now),
                             
						 
						};

                int noOfRowsUpdated = DAL.ExecuteNonQuery(_connection, CommandType.Text, _sqlQuery, paramaters);

                if(noOfRowsUpdated == -1)
                {
                    throw new ArgumentException("Error while updating data in the database");
                }
                getdata();
                buttonscheck();
                message("Record updated Successfully", false);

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


    protected void btndelete_Click(object sender, EventArgs e)
    {
        try
        {
            using(var _connection = DAL.GetConnection())
            {
                string deleteQuery = @"DELETE FROM hr_companyassets WHERE Code = @Code";
                MySqlParameter[] paramaters = new MySqlParameter[]
						{
						  new MySqlParameter("@Code",txtAssetCode.Text.Trim())
						};

                if(LCS.CheckReferences("hr_companyassets", new Dictionary<string, object> { { "Code", txtAssetCode.Text.Trim() } }))
                {
                    throw new ArgumentException("Cannot delete selected record.");
                }

                int noOfRowsDeleted = DAL.ExecuteNonQuery(_connection, CommandType.Text, deleteQuery, paramaters);

                if(noOfRowsDeleted == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                getdata();
                buttonscheck();
                message("Record deleted successfully", false);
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

    protected void dg1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if(Session[page_id] != null)
            {
                DataTable _dataTable = (DataTable)Session[page_id];
                if(_dataTable != null)
                {
                    if(_dataTable.Rows.Count > 0)
                    {
                        dg1.PageIndex = e.NewPageIndex;
                        dg1.DataSource = _dataTable;
                        dg1.DataBind();
                    }
                }
            }
        }

        catch(Exception ex)
        {

            ErrorLogger.LogError(ex);
            message("Unknown Error", true);
        }

    }
    private void BindCombo()
    {
        try
        {

            
            var resultSet = LCS.GetAssetAttributesList(DAL.GetConnection(), true);
            dropDownType.DataTextField = "Description";
            dropDownType.DataValueField = "Code";
            if(resultSet != null)
            {
                if(resultSet.Rows.Count > 0)
                {
                    dropDownType.DataSource = resultSet;
                }
            }
            dropDownType.DataBind();
        }
        catch
        {


        }
    }


    protected void dropDownType_SelectedIndexChanged(object sender, EventArgs e)
    {

        try
        {
            string sqlQuery = @"SELECT assStr.Code,
       assStr.Description,
       assStr.Prop1,
       assStr.Prop2,
       assStr.Prop3,
       assStr.Prop4,
       assStr.Prop5,
       assStr.Prop6,
       assStr.Prop7,
       assStr.Prop8,
       assStr.Prop9,
       assStr.Prop10
       FROM hr_assetstructure assStr
  WHERE assStr.Code=@code limit 1";
            var resultSet = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, sqlQuery, new MySqlParameter("@code", dropDownType.SelectedValue.Trim()));
            if(resultSet != null)
            {
                List<string> labelsname = new List<string>();
                if(resultSet.Rows.Count > 0)
                {
                    for(int i = 2; i < resultSet.Columns.Count; i++)
                    {
                        if(resultSet.Rows[0][i] != null)
                        {
                            if(!string.IsNullOrEmpty(resultSet.Rows[0][i].ToString()))
                            {
                                labelsname.Add(resultSet.Rows[0][i].ToString());
                            }
                        }
                    }
                    MakeControlsVisible(resultSet.Rows.Count, labelsname);
                }
                else
                {
                    MakeControlsHide();

                }
            }
            else
            {
                MakeControlsHide();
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
    private void MakeControlsVisible(int controlsCount, List<string> controlsNameList)
    {

        for(int i = 1; i <= controlsNameList.Count; i++)
        {
            var textBox = (TextBox)txtAssetCode.FindControl("txtProp" + i);
            var label = (Label)txtAssetCode.FindControl("lblProp" + i);
            textBox.Visible = true;
            label.Visible = true;
            label.Text = controlsNameList[i - 1];
        }

        for(int i = controlsNameList.Count + 1; i <= 10; i++)
        {
            var textBox = (TextBox)txtAssetCode.FindControl("txtProp" + i);
            var label = (Label)txtAssetCode.FindControl("lblProp" + i);
            textBox.Visible = false;
            textBox.Text = "";
            label.Visible = false;
            label.Text = "";
        }

    }
    private void MakeControlsHide()
    {
        for(int i = 1; i <= 10; i++)
        {
            var textBox = (TextBox)txtAssetCode.FindControl("txtProp" + i);
            var label = (Label)txtAssetCode.FindControl("lblProp" + i);
            textBox.Visible = false;
            textBox.Text = "";
            label.Visible = false;
            label.Text = "";
        }
    }
    private void MakeControlsVisible(string AssetCode)
    {

        try
        {
            string sqlQuery = @"SELECT assStr.Code,
       assStr.Description,
       assStr.Prop1,
       assStr.Prop2,
       assStr.Prop3,
       assStr.Prop4,
       assStr.Prop5,
       assStr.Prop6,
       assStr.Prop7,
       assStr.Prop8,
       assStr.Prop9,
       assStr.Prop10
       FROM hr_assetstructure assStr
  WHERE assStr.Code=@code limit 1";
            var resultSet = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, sqlQuery, new MySqlParameter("@code", AssetCode));
            if(resultSet != null)
            {
                List<string> controlsNameList = new List<string>();
                if(resultSet.Rows.Count > 0)
                {
                    for(int i = 2; i < resultSet.Columns.Count; i++)
                    {
                        if(resultSet.Rows[0][i] != null)
                        {
                            if(!string.IsNullOrEmpty(resultSet.Rows[0][i].ToString()))
                            {
                                controlsNameList.Add(resultSet.Rows[0][i].ToString());
                            }
                        }
                    }



                    for(int i = 1; i <= controlsNameList.Count; i++)
                    {
                        var textBox = (TextBox)txtAssetCode.FindControl("txtProp" + i);
                        var label = (Label)txtAssetCode.FindControl("lblProp" + i);
                        textBox.Visible = true;
                        label.Visible = true;
                        label.Text = controlsNameList[i - 1];
                    }

                    for(int i = controlsNameList.Count + 1; i <= 10; i++)
                    {
                        var textBox = (TextBox)txtAssetCode.FindControl("txtProp" + i);
                        var label = (Label)txtAssetCode.FindControl("lblProp" + i);
                        textBox.Visible = false;
                        textBox.Text = "";
                        label.Visible = false;
                        label.Text = "";
                    }


                }
                else
                {
                    MakeControlsHide();

                }
            }
            else
            {
                MakeControlsHide();
            }

        }
        catch
        {
            MakeControlsHide();
        }
    }
    protected void btnadd_Click(object sender, EventArgs e)
    {
            
        Response.Redirect("AssetSturcture.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }
}