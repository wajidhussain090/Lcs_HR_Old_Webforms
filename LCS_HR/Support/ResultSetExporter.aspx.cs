using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;




public partial class ResultSetExporter : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Excel Exporter";


        DataRow dr = LCS.checkrights("005", "001", "003"); page_id = "005001003";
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
        btnExport.Enabled = true;
        btnReset.Enabled = true;
        //if(StateHelper.Insert == "1")
        //{
        //    btnExport.Enabled = true;
        //}
        //if(StateHelper.View == "1")
        //{
        //    btnExport.Enabled = true;
        //}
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

    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {

            if (txtQuery.Text.ToLower().ContainsAny("delete", "update", "alter"))
            {
                throw new ArgumentException("Update and Delete Query not supported.");
            }

            StringBuilder sqlQuery = new StringBuilder();

            sqlQuery.Append(txtQuery.Text.Trim());


            DataTable _fetchedData =new DataTable();
            if (!cbConnectionString.Checked)
            {
                using (var _connection = DAL.GetConnection())
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.Connection = _connection;
                    cmd.CommandText = sqlQuery.ToString();
                    cmd.CommandTimeout = Convert.ToInt32(txtconnectiontime.Text.Trim());
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(_fetchedData);

                   // _fetchedData = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery.ToString());

                }
            }
            else
            {
                using (var _connection = new MySqlConnection(txtConnectionString.Text.Trim()))
                {
                    _connection.Open();

                    MySqlCommand cmd = new MySqlCommand();
                    cmd.Connection = _connection;
                    cmd.CommandText = sqlQuery.ToString();
                    cmd.CommandTimeout = Convert.ToInt32(txtconnectiontime.Text.Trim());
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(_fetchedData);
                    //                    _fetchedData = DAL.ExecuteDataTable(_connection,CommandType.Text,sqlQuery.ToString());
                    _connection.Close();

                }
            }
            if (_fetchedData.Rows.Count == 0)
            {
                throw new ArgumentException("No data found.");
            }


            //LCS.ExportToExcel(_fetchedData, Response, "Salary Summary", Context, "payment_mode","",100,6);
            ExcelExport _export = new ExcelExport();
            _export.IncludeHeader = cbIncludeHeader.Checked;
            _export.AddSummary = cbIncludeSummary.Checked;
            _export.EnableGrouping = cbEnableGrouping.Checked;
            _export.EnableFilter = cbFiltering.Checked;
            _export.GroupingColumnName = txtGroupingColumnName.Text.Trim();
            _export.GroupingColumnPrefix = txtGroupingColumnPrefix.Text.Trim();
            _export.HighlightNegatives = cbHightlightNegatives.Checked;
            _export.DateTimeFormate = txtDateTimeFormate.Text.Trim();
            if (!string.IsNullOrEmpty(txtMainSheetHeadingText.Text))
            {
                _export.MainSheetHeaderText = txtMainSheetHeadingText.Text.Trim();
            }
            if (!string.IsNullOrEmpty(txtMainSheetName.Text))
            {
                _export.MainSheetName = txtMainSheetName.Text.Trim();
            }
            int parseInt;
            if (cbFiltering.Checked)
            {
                if (int.TryParse(txtFilterIndex.Text, out parseInt))
                {
                    _export.FreezingColumnIndex = parseInt;
                }
            }

            float headingSize, contentSize;
            if (float.TryParse(txtHeadingFontSize.Text.Trim(), out headingSize))
            {
                _export.HeadingsFontSize = headingSize;
            }

            if (float.TryParse(txtContentFontSize.Text.Trim(), out contentSize))
            {
                _export.ContentFontSize = contentSize;
            }
            int zoomLevel;
            if (int.TryParse(txtZoom.Text.Trim(), out zoomLevel))
            {
                _export.ZoomLevel = zoomLevel;
            }

            if (ddlExport.SelectedValue == "0")
            {
                if (string.IsNullOrEmpty(txtExportFileName.Text))
                {
                    _export.ExportToHttpResponse(_fetchedData, Response, Context);
                }
                else
                {
                    _export.ExportToHttpResponse(_fetchedData, Response, Context, txtExportFileName.Text.Trim());
                }
            }
            else
                _export.ExportToZiplHttpResponse(_fetchedData, Response, Context);



        }
        catch (Exception ex)
        {
            message(ex.Message, true);
        }

    }



    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void cbConnectionString_CheckedChanged(object sender, EventArgs e)
    {
        if (cbConnectionString.Checked)
        {
            txtConnectionString.Enabled = true;
        }
        else
        {
            txtConnectionString.Enabled = false;
        }
    }
}
