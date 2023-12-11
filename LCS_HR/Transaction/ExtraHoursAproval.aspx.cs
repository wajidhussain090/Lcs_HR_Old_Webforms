using AjaxControlToolkit;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Transaction_ExtraHoursAproval : System.Web.UI.Page
{
    string page_id = "";
    static DataTable dtIncrementStatus;
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Extra Hours And Day Aproval";
        DataRow dr = LCS.checkrights("003", "006", "013"); page_id = "003006013";
        if (dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();
            StateHelper.isAdmin = dr[3].ToString();
        }
        else
        {
            Response.Redirect("~/home.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
       
        btnsave.Visible = StateHelper.userid == "147" || StateHelper.userid == "126" || StateHelper.userid == "163" || StateHelper.userid== "135" ? true : false;
        dtIncrementStatus = BindDDLIncrementStatus(DAL.GetConnection());
    }
    private static DataTable BindDDLIncrementStatus(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT  StatusID,StatusName FROM `hr_incrementstatus` WHERE `IsActive` = 1;");
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = GetGridData(DAL.GetConnection());

            dg1.DataSource = dt;
            dg1.DataBind();
          /*  decimal total = 0;
            dg1.FooterRow.Cells[0].Text = "Total";
            dg1.FooterRow.Cells[1].Font.Bold = true;
            dg1.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
            total = dt.AsEnumerable().Sum(row => row.Field<decimal>(dt.Columns[6].ToString()));
            dg1.FooterRow.Cells[6].Text = total.ToString();
            dg1.FooterRow.Cells[6].Font.Bold = true;
            dg1.FooterRow.BackColor = System.Drawing.Color.Beige; */
            Session[page_id] = dt;
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            //  message("Error Occurred.", true);
        }
    }
   
    private DataTable GetGridData(MySqlConnection con)
    {
        string sqlQuery = $@"SELECT 
                            e.Code,                            
                            p.EMP_NO,
                            p.NAME,
                            et.ExtraType , 
                            e.Month,
                            e.Year,
                            e.Value,
                            e.Comments,
                            st.StatusName 
                            FROM hr_employeeextras e
                            INNER JOIN hr_employeepersonaldetail p ON p.EMP_NO =  e.emp_no
                            INNER JOIN hr_employeedepartmentdetails d ON d.Emp_No = e.emp_no AND d.ToDate IS NULL
                            INNER JOIN hr_extratype et ON et.ETId = e.Extra_type
                            INNER JOIN hr_subdepartment s ON s.SDID = d.DeptCode
                            INNER JOIN hr_incrementstatus st ON st.StatusID=e.Status
                            WHERE  e.Status=1 AND p.P_CITY_CODE IN (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "') ";

        if (ddlCity.SelectedValue != string.Empty)
        {
            sqlQuery += " AND s.`ParentID` = '" + ddlCity.SelectedValue + "' ";
        }

        if (ddlDepartments.SelectedValue != string.Empty)
        {
            sqlQuery += " AND  s.`SDID` = '" + ddlDepartments.SelectedValue + "' ";
        }
        sqlQuery += " AND p.`LEFT_DATE` IS NULL   ORDER BY  e.Code DESC";

        return DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
    }


    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT PDID,PDName FROM `hr_parentdepartment` "));
            while (reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["PDName"].ToString(), reader["PDID"].ToString()));
            }
        }


        return _cities.ToArray();

    }

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetDepartments(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _departmentsList = new List<CascadingDropDownNameValue>();
        string sqlQuery = @"SELECT SDID,FullName FROM `hr_subdepartment` d WHERE ParentID=@cityID ORDER BY d.FullName ";
        var cityCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@cityID", cityCode["city"]));
            while (reader.Read())
            {
                _departmentsList.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["SDID"].ToString()));

            }
        }


        return _departmentsList.ToArray();

    }

    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        string query = "";
        try
        {
            using (var con = DAL.GetConnection())
            {
                _transaction = con.BeginTransaction();
                foreach (GridViewRow row in dg1.Rows)
                {
                    Label EmpNO = (Label)row.FindControl("lblEmp_No");
                    DropDownList incStatus = (DropDownList)row.FindControl("ddlIncrementStatus");
                    Label code = (Label)row.FindControl("lnkgbrid");

                    query += string.Format("Update hr_employeeextras Set `Status` = {0}   where Code='"+ code.Text + "' and  emp_no = {1} and `Status` = 1;",incStatus.SelectedValue.ToString(), EmpNO.Text);

                }

                int noOfRowsAffected = DAL.ExecuteNonQuery(con, CommandType.Text, query);
                if (noOfRowsAffected == -1)
                {
                    throw new ArgumentException("Error while inserting data in the database.");
                }
                _transaction.Commit();
                btnSearch_Click(null, null);
                //   buttonscheck();
                message(noOfRowsAffected + " Record Update Successfully", false);
            }
            

        }
        catch (MySqlException ex)
        {
            try
            {
                if (_transaction != null)
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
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
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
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

    protected void dg1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //Find the DropDownList in the Row
            DropDownList ddlIncrementStatus = (e.Row.FindControl("ddlIncrementStatus") as DropDownList);
            ddlIncrementStatus.DataSource = dtIncrementStatus;
            ddlIncrementStatus.DataTextField = "StatusName";
            ddlIncrementStatus.DataValueField = "StatusID";
            ddlIncrementStatus.DataBind();

            ////Add Default Item in the DropDownList
            //ddlIncrementStatus.Items.Insert(0, new ListItem("Please select"));

            ////Select the Country of Customer in DropDownList
            //string country = (e.Row.FindControl("lblCountry") as Label).Text;
            //ddlIncrementStatus.Items.FindByValue(country).Selected = true;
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
                      /*  decimal total = 0; ;
                        dg1.FooterRow.Cells[0].Text = "Total";
                        dg1.FooterRow.Cells[1].Font.Bold = true;
                        dg1.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                        total = _dataTable.AsEnumerable().Sum(row => row.Field<decimal>(_dataTable.Columns[6].ToString()));
                        dg1.FooterRow.Cells[6].Text = total.ToString();
                        dg1.FooterRow.Cells[6].Font.Bold = true;
                        dg1.FooterRow.BackColor = System.Drawing.Color.Beige; */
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

    protected void StatusDD_SelectedIndexChanged(object sender, EventArgs e)
    {
        foreach (GridViewRow row in dg1.Rows)
        {

            DropDownList incStatus = (DropDownList)row.FindControl("ddlIncrementStatus");
            if (StatusDD.SelectedValue == "1")
            {
                incStatus.SelectedIndex = 0;
            }
            else if (StatusDD.SelectedValue == "2")
            {
                incStatus.SelectedIndex = 1;
            }
            else if (StatusDD.SelectedValue == "3")
            {
                incStatus.SelectedIndex = 2;
            }

        }
    }
}