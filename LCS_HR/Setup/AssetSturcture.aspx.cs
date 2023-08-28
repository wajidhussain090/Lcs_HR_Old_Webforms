using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class AssetSturcture : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Asset Properties";
        DataRow dr = LCS.checkrights("002", "002", "010"); page_id = "002002010";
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
        if (Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {
                    Session[page_id] = null;
                    getdata();
                    SetColumns();
                    ResetPage();
                    buttonscheck();

                }

            }
            catch (ArgumentException ex)
            {
                ErrorLogger.LogError(ex);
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
            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT Code,Description FROM hr_assetstructure ORDER BY Code desc");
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
            LinkButton ls = sender as LinkButton;
            txtCode.Text = ls.Text;

            string sqlQuery = @"SELECT Code,
       Description,
       Prop1,
       Prop2,
       Prop3,
       Prop4,
       Prop5,
       Prop6,
       Prop7,
       Prop8,
       Prop9,
       Prop10
        FROM hr_assetstructure where code=@code limit 1";

            var resultSet = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, sqlQuery, new MySqlParameter("@code", txtCode.Text.Trim()));

            if (resultSet != null)
            {
                if (resultSet.Rows.Count > 0)
                {
                    txtAssetDescription.Text = resultSet.Rows[0]["Description"].ToString();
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
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                if (DAL.checkexist("hr_assetstructure", "Description='" + txtAssetDescription.Text.Trim() + "'") == "no")
                {
                    string ID = LCS.GetID("hr_assetstructure", "CODE");
                    string qry = @"
INSERT INTO hr_assetstructure 
VALUES
(
	@Code,
	@Description,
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
)
";
                    MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@Code",ID),
                          new MySqlParameter("@Description",txtAssetDescription.Text.Trim()),
                          new MySqlParameter("@Prop1",txtProp1.Text.Trim()),
                          new MySqlParameter("@Prop2",string.IsNullOrEmpty(txtProp2.Text)?DBNull.Value:(object)txtProp2.Text.Trim()),
                          new MySqlParameter("@Prop3",string.IsNullOrEmpty(txtProp3.Text)?DBNull.Value:(object)txtProp3.Text.Trim()),
                          new MySqlParameter("@Prop4",string.IsNullOrEmpty(txtProp4.Text)?DBNull.Value:(object)txtProp4.Text.Trim()),
                          new MySqlParameter("@Prop5",string.IsNullOrEmpty(txtProp5.Text)?DBNull.Value:(object)txtProp5.Text.Trim()),
                          new MySqlParameter("@Prop6",string.IsNullOrEmpty(txtProp6.Text)?DBNull.Value:(object)txtProp6.Text.Trim()),
                          new MySqlParameter("@Prop7",string.IsNullOrEmpty(txtProp7.Text)?DBNull.Value:(object)txtProp7.Text.Trim()),
                          new MySqlParameter("@Prop8",string.IsNullOrEmpty(txtProp8.Text)?DBNull.Value:(object)txtProp8.Text.Trim()),
                          new MySqlParameter("@Prop9",string.IsNullOrEmpty(txtProp9.Text)?DBNull.Value:(object)txtProp9.Text.Trim()),
                          new MySqlParameter("@Prop10",string.IsNullOrEmpty(txtProp10.Text)?DBNull.Value:(object)txtProp10.Text.Trim()),
                          new MySqlParameter("@CreatedBy",Session["userid"]),
                          new MySqlParameter("@Created_Date",DateTime.Now),
                          new MySqlParameter("@UpdatedBy",Session["userid"]),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };
                    int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                    if (i == -1)
                    {
                        throw new ArgumentException("Error while inserting data in the database.");
                    }

                    getdata();
                    ResetPage();
                    buttonscheck();
                    message("Record Saved Successfully", false);
                }
                else
                {
                    throw new ArgumentException("Asset already exists");
                }
            }
        }
        catch (ArgumentException ex)
        {
            ErrorLogger.LogError(ex);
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
                if (DAL.checkexist("hr_assetstructure", "Description='" + txtAssetDescription.Text.Trim() + "' and CODE <> '" + txtCode.Text.Trim() + "'") == "no")
                {
                    string qry = @"UPDATE 
hr_assetstructure Set	
	Description=@Description,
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
                    MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@Code",txtCode.Text.Trim()),
                          new MySqlParameter("@Description",txtAssetDescription.Text.Trim()),
                          new MySqlParameter("@Prop1",txtProp1.Text.Trim()),
                          new MySqlParameter("@Prop2",string.IsNullOrEmpty(txtProp2.Text)?DBNull.Value:(object)txtProp2.Text.Trim()),
                          new MySqlParameter("@Prop3",string.IsNullOrEmpty(txtProp3.Text)?DBNull.Value:(object)txtProp3.Text.Trim()),
                          new MySqlParameter("@Prop4",string.IsNullOrEmpty(txtProp4.Text)?DBNull.Value:(object)txtProp4.Text.Trim()),
                          new MySqlParameter("@Prop5",string.IsNullOrEmpty(txtProp5.Text)?DBNull.Value:(object)txtProp5.Text.Trim()),
                          new MySqlParameter("@Prop6",string.IsNullOrEmpty(txtProp6.Text)?DBNull.Value:(object)txtProp6.Text.Trim()),
                          new MySqlParameter("@Prop7",string.IsNullOrEmpty(txtProp7.Text)?DBNull.Value:(object)txtProp7.Text.Trim()),
                          new MySqlParameter("@Prop8",string.IsNullOrEmpty(txtProp8.Text)?DBNull.Value:(object)txtProp8.Text.Trim()),
                          new MySqlParameter("@Prop9",string.IsNullOrEmpty(txtProp9.Text)?DBNull.Value:(object)txtProp9.Text.Trim()),
                          new MySqlParameter("@Prop10",string.IsNullOrEmpty(txtProp10.Text)?DBNull.Value:(object)txtProp10.Text.Trim()),
                          new MySqlParameter("@UpdatedBy",Session["userid"]),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };
                    int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                    if (i == -1)
                    {
                        throw new ArgumentException("Error while updating data in the database");
                    }
                    getdata();
                    ResetPage();
                    buttonscheck();
                    message("Record updated successfully.", false);
                }
                else
                {
                    throw new ArgumentException("Asset already exists");
                }
            }
        }
        catch (ArgumentException ex)
        {
            ErrorLogger.LogError(ex);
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
    private void ResetPage()
    {
        txtCode.Text = "Auto Generated";
        txtAssetDescription.Text = "";
        txtProp1.Text = "";
        txtProp2.Text = "";
        txtProp3.Text = "";
        txtProp4.Text = "";
        txtProp5.Text = "";
        txtProp6.Text = "";
        txtProp7.Text = "";
        txtProp8.Text = "";
        txtProp9.Text = "";
        txtProp10.Text = "";

        txtAssetDescription.Focus();

    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {

                if (LCS.CheckReferences("hr_assetstructure", new Dictionary<string, object> { { "Code", txtCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }

                string qry = @"delete from hr_assetstructure where CODE = @CODE";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@CODE",txtCode.Text.Trim()),
                        };
                int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                if (i == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                getdata();
                ResetPage();
                buttonscheck();
                message("Record deleted Successfully", false);
            }
        }
        catch (ArgumentException ex)
        {
            ErrorLogger.LogError(ex);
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