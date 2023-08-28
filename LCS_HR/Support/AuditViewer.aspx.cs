using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using Telerik.Web.UI;



public partial class AuditViewer: Page
{

    protected void Page_PreInit(object sender,EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Audit Viewer for Developers";

        //if(StateHelper.roleDesc != "Developers")
        //{

        //    Response.Redirect("~/home.aspx",false);
        //    Context.ApplicationInstance.CompleteRequest();
        //}


        DataRow dr = LCS.checkrights("005","001","005");
        if(dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();
        }
        else
        {

            Response.Redirect("~/home.aspx",false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
    #region Common Function


    protected void message(string msg,bool error)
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

    #endregion
    protected void Page_Load(object sender,EventArgs e)
    {



        if(Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            pnlmessage.Visible = false;
            try
            {
                if(!IsPostBack)
                {
                    GetData();
                    SetColumns();
                }


            }
            catch(Exception ex)
            {
                message(ex.Message,true);
            }
        }
        else
        {
            string redirectPath = LCS.GetRedirectUrl("~/login.aspx",Request);
            Session.Abandon();
            Response.Redirect(redirectPath,true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }


    protected void GetData()
    {
        try
        {
            SettingGridInitialData();
            SettingAuditsDetailGrid();


        }
        catch(Exception ex)
        {
            message(ex.Message,true);
        }

    }

    protected void btnreset_Click(object sender,EventArgs e)
    {
        Response.Redirect(Request.RawUrl,false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void SettingGridInitialData()
    {

        using(var con = DAL.GetConnection())
        {
            DataTable dt = GetGridData(con);

            if(dt != null)
            {
                if(dt.Rows.Count == 0)
                {
                    dt.Rows.Add(dt.NewRow());
                }
                dg1.PageIndex = 0;
                dg1.DataSource = dt;
                dg1.DataBind();
                if(dt.Rows[0][0].ToString() == "")
                {
                    dg1.Rows[0].Visible = false;
                }

            }
            Session["auditPage"] = dt;
        }



    }
    protected void SettingAuditsDetailGrid()
    {

        DataTable _dataTable = new DataTable();


        _dataTable.Columns.Add(new DataColumn("col",typeof(string)));
        _dataTable.Columns.Add(new DataColumn("value",typeof(string)));


        _dataTable.PrimaryKey = new DataColumn[] { _dataTable.Columns["col"],_dataTable.Columns["value"] };

        _dataTable.Columns["col"].AllowDBNull = true;
        _dataTable.Columns["value"].AllowDBNull = true;

        _dataTable.Rows.Add(DBNull.Value,DBNull.Value);

        dgWareHouses.DataSource = _dataTable;
        dgWareHouses.DataBind();
        dgWareHouses.Rows[0].Visible = false;
        dgWareHouses.Rows[0].Controls.Clear();



    }

    protected void lblTableName_Click(object sender,EventArgs e)
    {
        try
        {
            LinkButton lbl = (LinkButton)sender;
            var lblTableName = (LinkButton)lbl.FindControl("lblTableName");
            var lblDate = (Label)lbl.FindControl("lblDate");
            var lblOptType = (Label)lbl.FindControl("lblOptType");
            var lblTblPk = (Label)lbl.FindControl("lblTblPk");
            var lblUserID = (Label)lbl.FindControl("lblUserID");

            using(var con = DAL.GetConnection())
            {
                string sqlQuery = @"SELECT 
       audit.`Values`FROM audittrail audit
WHERE audit.TableName=@TableName
  AND audit.Date=@Date
  AND audit.OptType=@OptType
  AND audit.UserID=@UserID
  AND audit.TblPk=@TblPk";

                List<MySqlParameter> _prams = new List<MySqlParameter>();
                _prams.Add(new MySqlParameter("@TableName",lblTableName.Text.Trim()));
                _prams.Add(new MySqlParameter("@Date",Convert.ToDateTime(lblDate.Text.Trim())));
                _prams.Add(new MySqlParameter("@OptType",lblOptType.Text.Trim().FirstOrDefault()));
                _prams.Add(new MySqlParameter("@UserID",lblUserID.Text.Trim()));
                _prams.Add(new MySqlParameter("@TblPk",lblTblPk.Text.Trim()));

                var result = DAL.ExecuteScalar(con,CommandType.Text,sqlQuery,_prams.ToArray());
                if(result != null && result != DBNull.Value)
                {
                    var strRows = result.ToString().Split(new string[] { "####" },StringSplitOptions.RemoveEmptyEntries);
                    var tblScheme = LCS.GetDataTableSchema(con,lblTableName.Text.Trim()).Tables[0];
                    var trimChars = "'".ToCharArray();
                    if(strRows.LongLength > 0)
                    {
                        foreach(string strRow in strRows)
                        {
                            var newRow = tblScheme.NewRow();
                            foreach(var strCol in strRow.Split(new string[] { "$$" },StringSplitOptions.RemoveEmptyEntries))
                            {
                                string key = strCol.Split('=')[0].Replace("[","").Replace("]","");

                                string value = strCol.Split('=')[1].TrimStart(trimChars).TrimEnd(trimChars);

                                if(string.IsNullOrEmpty(value) || value == "null" || string.IsNullOrWhiteSpace(value))
                    {
                                    newRow[key] = DBNull.Value;
                                }
                                else
                                {
                                    if(tblScheme.Columns[key].DataType == typeof(DateTime))
                                    {
                                        newRow[key] = DateTime.Parse(value);
                                    }
                                    else if(tblScheme.Columns[key].DataType == typeof(TimeSpan))
                                    {
                                        newRow[key] = TimeSpan.Parse(value);
                                    }
                                    else
                                    {
                                        newRow[key] = value;
                                    }
                                }


                            }
                            tblScheme.Rows.Add(newRow);
                        }
                    }
                    dgWareHouses.DataSource = tblScheme;
                    dgWareHouses.DataBind();
                    List<DataColumn> cols = new List<DataColumn>();
                    foreach(DataColumn col in tblScheme.Columns)
                    {
                        if(col.DataType == typeof(decimal)
                            ||
                            col.DataType == typeof(int)
                            )
                        {
                            cols.Add(col);
                        }
                    }
                    try
                    {
                        foreach(DataColumn col in cols)
                        {
                            dgWareHouses.FooterRow.Cells[col.Ordinal].Text = tblScheme.Compute(string.Format("SUM({0})",col.ColumnName),null).ToString().ToCurrencyString();
                            dgWareHouses.FooterRow.Cells[col.Ordinal].Font.Bold = true;
                        }
                        dgWareHouses.FooterRow.Cells[0].Text=string.Format("{0} Row(s)",tblScheme.Rows.Count);
                        dgWareHouses.FooterRow.Cells[0].Font.Bold=true;
                        dgWareHouses.FooterRow.Cells[0].Font.Underline=true;
                    }
                    catch
                    {
                    }


                }
                else
                {
                    SettingAuditsDetailGrid();
                }
            }

        }
        catch(Exception ex)
        {

            message(ex.Message,true);
        }
    }

    private static DataTable GetGridData(MySqlConnection con)
    {
        DataTable dt = DAL.ExecuteDataTable(con,CommandType.Text,@"
                  SELECT a.TableName,       
       a.Date,
       a.OptType,
       a.TblPk,
       a.UserID,
       a.UserName FROM audittrail a
ORDER BY date DESC");
        return dt;
    }

    protected void btnSearch_click(object sender,EventArgs e)
    {
        try
        {
            DataTable dt = GetGridData(DAL.GetConnection());
            DataView dv = new DataView(dt);
            StringBuilder sb = new StringBuilder();
            if(ddlsearch.SelectedItem.Text != "Customer Query")
            {

                if(dv.Table.Columns[ddlsearch.SelectedValue].DataType != typeof(String))
                {
                    sb.Append(string.Concat("CONVERT(",dv.Table.Columns[ddlsearch.SelectedValue],", System.String)"));
                    sb.Append(string.Concat(" LIKE '%",txtsearch.Text.Trim(),"%'"));
                    dv.RowFilter = sb.ToString();
                }
                else
                {
                    dv.RowFilter = ddlsearch.SelectedValue + "  like '%" + txtsearch.Text.Trim() + "%'";
                }
            }
            else
            {
                sb.Append(txtsearch.Text.Trim());
                dv.RowFilter = sb.ToString();
            }
            if(dv.Count == 0)
            {
                dv = dt.DefaultView;
                message("Record not found.",true);
            }
            dg1.DataSource = dv;
            dg1.DataBind();
            Session["auditPage"] = dv.ToTable();
        }
        catch(Exception ex)
        {
            message(ex.Message,true);
        }

    }
    protected void btnClearSearch_Click(object sender,EventArgs e)
    {
        try
        {
            GetData();
            txtsearch.Text = "";
            ddlsearch.SelectedIndex = 0;

        }
        catch(Exception ex)
        {

            message(ex.Message,true);

        }
    }
    public void SetColumns()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("text",typeof(string));
        dt.Columns.Add("value",typeof(string));

        int coulm = dg1.Columns.Count;
        for(int i = 0;i < coulm;i++)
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
    protected void dg1_PageIndexChanging(object sender,GridViewPageEventArgs e)
    {
        try
        {
            if(Session["auditPage"] != null)
            {
                DataTable _dataTable = (DataTable)Session["auditPage"];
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
            message(ex.Message,true);
        }
    }



    private string GetSplittedPk(string str)
    {
        return string.Concat(" AND ",string.Join(" AND ",str.Split(new string[] { "$$" },StringSplitOptions.RemoveEmptyEntries)));
    }

    private string GetSplittedValuesForUpdate(string p,DataTable dt)
    {

        List<string> strs = new List<string>();
        var splitedStr = p.Split(new string[] { "####" },StringSplitOptions.RemoveEmptyEntries);
        var primaryKeys = dt.PrimaryKey.Select(a => a.ColumnName.ToLower());
        foreach(var str in splitedStr)
        {
            List<string> strTemps = new List<string>();
            List<string> whereClause = new List<string>();
            foreach(string item in str.Split(new string[] { "$$" },StringSplitOptions.RemoveEmptyEntries))
        {
                string key = item.Split('=')[0];
                string value = item.Split('=')[1];
                strTemps.Add(string.Format(" {0}={1}",key,value));
                if(primaryKeys.Contains(key.ToLower().Replace("[","").Replace("]","")))
                {
                    whereClause.Add(string.Format(" {0}={1} ",key,value));
                }
            }
            strs.Add(string.Join(",",strTemps.ToArray()));
            if(whereClause.Count > 0)
            {
                strs.Add(" WHERE ");
                strs.Add(string.Join(" and ",whereClause.ToArray()));
            }
            strs.Add(";");
        }

        return string.Concat(strs.ToArray());
    }

    private string GetSplittedValuesForDelete(string p)
    {

        List<string> strs = new List<string>();

        //string piece = LCS.SubString(p,"[","]");
        var strRows = p.Split(new string[] { "####" },StringSplitOptions.RemoveEmptyEntries);
        foreach(var rowStr in strRows)
        {
            var strRowCols = rowStr.Split(new string[] { "$$" },StringSplitOptions.RemoveEmptyEntries);
            //splited.Dump((++i).ToString());
            if(strRowCols != null)
            {
                if(strRowCols.Count() == 1)
                {
                    //strs.Add(splited[0].Split('=')[1] == "null" ? splited[0].Split('=')[1] : splited[0].Split('=')[1].ToSQuote());
                    strs.Add(strRowCols[0].Split('=')[1]);
                }
                else
                {
                    var subStr = "\n ({0})";
                    List<string> _strList = new List<string>();
                    foreach(var str in strRowCols)
                    {
                        //_strList.Add(str.Split('=')[1] == "null" ? str.Split('=')[1] : str.Split('=')[1].ToSQuote());
                        _strList.Add(str.Split('=')[1]);
                    }
                    strs.Add(string.Format(subStr,string.Join(",",_strList.ToArray())));
                }
            }
        }

        return string.Join(",",strs.ToArray());



    }


    protected void btnShowPopUp_Click(object sender,EventArgs e)
    {
        try
        {

            RadButton btnQuery = (RadButton)sender;
            var lblTableName = (LinkButton)btnQuery.Parent.FindControl("lblTableName");
            var lblDate = (Label)btnQuery.Parent.FindControl("lblDate");
            var lblOptType = (Label)btnQuery.Parent.FindControl("lblOptType");
            var lblTblPk = (Label)btnQuery.Parent.FindControl("lblTblPk");
            var lblUserID = (Label)btnQuery.Parent.FindControl("lblUserID");

            using(var con = DAL.GetConnection())
            {
                string sqlQuery = @"SELECT 
       audit.`Values`FROM audittrail audit
WHERE audit.TableName=@TableName
  AND audit.Date=@Date
  AND audit.OptType=@OptType
  AND audit.UserID=@UserID
  AND audit.TblPk=@TblPk";

                var tblSch = LCS.GetDataTableSchemaWithConstraint(con,lblTableName.Text.Trim());
                List<MySqlParameter> _prams = new List<MySqlParameter>();
                _prams.Add(new MySqlParameter("@TableName",lblTableName.Text.Trim()));
                _prams.Add(new MySqlParameter("@Date",Convert.ToDateTime(lblDate.Text.Trim())));
                _prams.Add(new MySqlParameter("@OptType",lblOptType.Text.Trim().FirstOrDefault()));
                _prams.Add(new MySqlParameter("@UserID",lblUserID.Text.Trim()));
                _prams.Add(new MySqlParameter("@TblPk",lblTblPk.Text.Trim()));

                StringBuilder finalQuery = new StringBuilder();

                var result = DAL.ExecuteScalar(con,CommandType.Text,sqlQuery,_prams.ToArray());
                if(result != null && result != DBNull.Value)
                {
                    if(lblOptType.Text.FirstOrDefault().ToString() == "D")
                    {
                        finalQuery.Append("INSERT INTO {0} VALUES {1};");
                        var _Values = GetSplittedValuesForDelete(result.ToString());
                        txtCategoryID.Text = string.Format(finalQuery.ToString(),lblTableName.Text.Trim(),_Values);

                    }
                    else
                    {
                        //finalQuery.Append(string.Format("UPDATE {0} \n SET ",lblTableName.Text.Trim()));
                        string _Values = GetSplittedValuesForUpdate(result.ToString(),tblSch);

                        _Values = _Values.Replace("[","").Replace("]","");
                        foreach(string str in _Values.Split(";".ToCharArray(),StringSplitOptions.RemoveEmptyEntries))
                        {
                            finalQuery.Append(string.Format("UPDATE {0} SET {1};\n",lblTableName.Text.Trim(),str));
                        }
                        //finalQuery.Append(" where 1=1 ");
                        //string pkValues = GetSplittedPk(lblTblPk.Text.Trim());

                        txtCategoryID.Text = finalQuery.ToString();

                    }

                }

            }
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred",true);

        }


        string script = "function f(){$find(\"" + modalPopup.ClientID + "\").show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
        ScriptManager.RegisterStartupScript(Page,Page.GetType(),"key",script,true);


    }
    protected string GetOpInfo(object obj)
    {
        string opType="";
        if(obj.ToString()=="D")
        {
            opType="Delete";
        }
        else if(obj.ToString()=="U")
        {
            opType="Update";
        }
        return opType;
    }
}