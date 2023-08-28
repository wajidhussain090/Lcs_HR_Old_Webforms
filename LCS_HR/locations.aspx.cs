using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class locations : Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        //Label title = (Label)Master.FindControl("_pageTitle");
        //title.Text = "Locations";
        //DataRow dr = LCS.checkrights("002", "001", "003");
        //if (dr != null)
        //{
        //    StateHelper.Insert = dr[0].ToString();
        //    StateHelper.Update = dr[1].ToString();
        //    StateHelper.Delete = dr[2].ToString();
        //}
        //else
        //{
        //    Response.Redirect("~/home.aspx", false);
        //Context.ApplicationInstance.CompleteRequest();
        //}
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
                    dv.RowFilter = ddlsearch.SelectedValue + "  like '%" + txtsearch.Text + "%'";
                }
            }
            if (dv.Count == 0)
            {
                dv = dt.DefaultView;
                message("Record not found.", true);
            }
            dg1.DataSource = dv;
            dg1.DataBind();
            // //Session[page_id] = dv.ToTable();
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
        Session.Abandon();
        //    string script = @"var searchDiv = $('#<%=faheem.ClientID%>');" +
        //        @"var textBoxs = $(this).find(""input[type='text']"");" +
        //        @"var sum = 0;" +
        //        @"textBoxs.each(function (e) {" +
        //            @"$(this).keydown(DoSum);" +
        //        @"});" +
        //        @"$('#<%=txtldesc.ClientID%>').keydown(function () {" +
        //            @"alert($(this).val());});";
        //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "asd", script, true);
        chart();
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
                    /// buttonscheck();


                }
                int numOfRows = 5;
                int numOfColumns = 3;
                faheem2(numOfColumns, numOfRows);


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
        Editmode.Value = "0";
        try
        {
            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT * FROM gl_location order by loc_code asc");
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
            }
        }
        catch (Exception ex)
        {
            throw new ArgumentException("Error while fetching data.", ex);



        }

    }
    protected void lid_Click(object sender, EventArgs e)
    {
        try
        {
            Editmode.Value = "1";
            LinkButton ls = sender as LinkButton;
            Label txtdesc = (Label)ls.FindControl("txtgldesc");
            txtSubTotal.Text = ls.Text;
            txtTotal.Text = txtdesc.Text;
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
            string test = Request["ctl00$ContentPlaceHolder1$TextBoxRow_0Col_0"];
            using (var con = DAL.GetConnection())
            {
                //if (DAL.checkexist("gl_location", "DESCR ='" + txtTotal.Text.Trim() + "'") == "no")
                //{
                //    string ID = LCS.GetID("gl_location", "loc_code");
                //    string qry = @"insert into gl_location values (@LOC_CODE,@DESCR,@createdby,@createddate,@updatedby,@updateddate)";
                //    MySqlParameter[] paramaters = new MySqlParameter[]
                //        {
                //          new MySqlParameter("@LOC_CODE",ID),
                //          new MySqlParameter("@DESCR",txtTotal.Text.Trim()),
                //          new MySqlParameter("@createdby",Session["userid"]),
                //          new MySqlParameter("@createddate",DateTime.Now),
                //          new MySqlParameter("@updatedby",Session["userid"]),
                //          new MySqlParameter("@updateddate",DateTime.Now),
                //        };
                //    int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                //    if (i == -1)
                //    {
                //        throw new ArgumentException("Error while inserting data in the database.");

                //    }
                //    getdata();
                //    txtTotal.Text = "";
                //    txtSubTotal.Text = "Auto Generated";
                //    buttonscheck();
                //    message("Record Saved Successfully", false);

                //}
                //else
                //{
                //    throw new ArgumentException("Location already exists");
                //}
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
                if (DAL.checkexist("gl_location", "DESCR='" + txtTotal.Text.Trim() + "' and loc_code <> '" + txtSubTotal.Text.Trim() + "'") == "no")
                {
                    string qry = @"update gl_location set DESCR = @Descr,updatedby = @updatedby,updateddate=@updateddate where loc_code = @LOC_CODE";
                    MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@LOC_CODE",txtSubTotal.Text.Trim()),
                          new MySqlParameter("@Descr",txtTotal.Text.Trim()),
                          new MySqlParameter("@updatedby",Session["userid"]),
                          new MySqlParameter("@updateddate",DateTime.Now),
                        };
                    int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                    if (i == -1)
                    {
                        throw new ArgumentException("Error while updating data in the database");

                    }
                    getdata();
                    txtTotal.Text = "";
                    txtSubTotal.Text = "Auto Generated";
                    buttonscheck();
                    message("Record updated Successfully", false);

                }
                else
                {
                    throw new ArgumentException("Location already exists");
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
                var hasref = LCS.ChkReferences("gl_location", "LOC_CODE", txtSubTotal.Text.Trim());
                if (hasref)
                {
                    throw new Exception("This Record has been referenced in another table");
                }
                string qry = @"delete from gl_location where LOC_CODE = @LOC_CODE";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@LOC_CODE",txtSubTotal.Text.Trim()),
                        };
                int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                if (i == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");

                }
                getdata();
                txtTotal.Text = "";
                txtSubTotal.Text = "Auto Generated";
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
            message("Unknown Error!", true);

        }

    }
    protected void tot_TextChanged(object sender, EventArgs e)
    {
        //Int64 cal = 0;
        //for (int i = 0; i < 6; i++)
        //{
        //    var name = "TextBoxRow_" + i + "Col_1";
        //    TextBox txt = (TextBox)faheem.FindControl(name);
        //    var tt = Request.Form["TextBoxRow_" + i + "Col_1"];
        //    cal += Convert.ToInt64(tt);
        //}
        //total.Text = cal.ToString();

    }
    //protected void faheem2()
    //{

    //     x= 1;
    //    for (int i = 0; i < 10; i++)
    //    {
    //        TextBox txt = new TextBox();
    //        txt.ID = "txt" + x;
    //        txt.Text = x.ToString();
    //        faheem.Controls.Add(txt);
    //        x++;
    //    }
    //}
    private void faheem2(int colsCount, int rowsCount)
    {

        //Creat the Table and Add it to the Page
        Table table = new Table();
        table.ID = "Table99";
        faheem.Controls.Add(table);

        // Now iterate through the table and add your controls 
        for (int i = 0; i < rowsCount; i++)
        {
            TableRow row = new TableRow();
            int rowCounter = 1;
            for (int j = 0; j < colsCount; j++)
            {
                TableCell cell = new TableCell();
                if (j == 0)
                {
                    TextBox tb = new TextBox();
                    tb.ID = "TextBoxRow_" + i + "Col_" + j;
                    tb.ClientIDMode = System.Web.UI.ClientIDMode.Static;
                    tb.Text = (rowCounter + rowsCount).ToString();
                    tb.Style.Add("border", "none");
                    tb.Style.Add("background-color", "Transparent");
                    tb.Style.Add("box-shadow", "none");
                    tb.Font.Bold = true;
                    cell.Controls.Add(tb);
                }
                else
                {
                    TextBox tb = new TextBox();
                    tb.ID = "TextBoxRow_" + i + "Col_" + j;
                    tb.ClientIDMode = System.Web.UI.ClientIDMode.Static;
                    tb.Text = (rowCounter + rowsCount).ToString();
                    cell.Controls.Add(tb);
                }


                //tb.ID = "TextBoxRow_" + i + "Col_" + j;
                //tb.ClientIDMode = System.Web.UI.ClientIDMode.Static;
                //tb.Text = (rowCounter + rowsCount).ToString();
                //if (j == 1)
                //{
                //      tb.Style.Add("Visibility", "hidden");
                //}
                //cell.Controls.Add(tb);
                row.Cells.Add(cell);
                rowCounter++;
            }


            // Add the TableRow to the Table
            table.Rows.Add(row);
        }

    }
    protected void chart()
    {
        Telerik.Web.UI.BarSeries b1 = new Telerik.Web.UI.BarSeries();
        b1.Name = "2015";
        b1.DataFieldY = "year1";
        b1.LabelsAppearance.Visible = true;
        b1.Gap = 1.5;
        b1.Spacing = 0.4;
       // b1.LabelsAppearance.Position = Telerik.Web.UI.HtmlChart.BarColumnLabelsPosition.Center;
        RadHtmlChart1.PlotArea.Series.Add(b1);
        b1 = new Telerik.Web.UI.BarSeries();
        b1.Name = "2014";
        b1.DataFieldY = "year2";
        RadHtmlChart1.PlotArea.Series.Add(b1);
        DataSet ds = new DataSet("Bookstore");
        DataTable dt = new DataTable("Products");
        dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, @"SELECT 
 -- hsh.Emp_No,he.NAME,
  hd.FullName,SUM(hsh.GrossPay + hsh.CashPayment) 'year1',
(SELECT IFNULL(SUM(h.GrossPay + h.CashPayment),0) '2014' FROM hr_salaryprocessed_hdr h WHERE h.Salaryyear=2014 AND h.dept=hsh.dept) 'year2'
  
  FROM hr_salaryprocessed_hdr hsh INNER JOIN hr_employeepersonaldetail he ON hsh.Emp_No = he.EMP_NO INNER JOIN 
  hr_department hd ON hd.Code=hsh.Dept 
  WHERE hsh.SalaryYear=2015
  -- AND hsh.Dept='012'
  -- GROUP BY hsh.Emp_No
 GROUP BY hsh.Dept");
        ds.Tables.Add(dt);

        RadHtmlChart1.DataSource = ds;
        RadHtmlChart1.DataBind();
    }





}
public class Manufacturer
{
    public Manufacturer(string name, int sales, int turnover)
    {
        this.Name = name;
        this.Sales = sales;
        this.Turnover = turnover;
    }
    public string Name
    {
        get;
        set;
    }
    public int Sales
    {
        get;
        set;
    }
    public int Turnover
    {
        get;
        set;
    }
}