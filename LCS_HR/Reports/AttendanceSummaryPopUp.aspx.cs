using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;

public partial class AttendanceSummaryPopUp: Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Attendance Summary Of " + Request.QueryString["Dept"] + " Department";
        DataRow dr = LCS.checkrights("004", "001", "013"); page_id = "004001013";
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

    }

    #endregion

    protected void tab1BtnReset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void tab1BtnSave_Click(object sender, EventArgs e)
    {

    }

    protected void Page_Load(object sender, EventArgs e)
    {

        if(StateHelper.userid != null)
        {
            pnlmessage.Visible = false;
            try
            {

                if(!IsPostBack)
                {
                    SetInitialAttandenceColumns();
                    BindGridData();                    
                    tab1BtnUpdate.Enabled = true;
                }

            }
            catch
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "abc", "alert('Closing current Windows.')", true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Close", "window.close();", true);

            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "abc", "alert('Closing current Windows.')", true);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Close", "window.close();", true);

        }



    }

    private void BindGridData()
    {
        var queryCollection = Request.QueryString;

        lblDepartment.Text = queryCollection["Dept"];
        lblLocation.Text = queryCollection["Loc"];
        lblPresentEmployees.Text = queryCollection["PresentEmps"];
        lblTotalEmployees.Text = queryCollection["EmpTotal"];

        using(var con = DAL.GetConnection())
        {

            string _year = queryCollection["Date"].Substring(0, 4);
            string _month = queryCollection["Date"].Substring(4, 2);
            string _day = queryCollection["Date"].Substring(6, 2);

            /* 04-Aug-2016 (B/C Status Column)     
             * string sqlQuery = @"SELECT
     DISTINCT
       perDet.emp_no,
       perDet.Name,
       (SELECT     IF(EXISTS (SELECT
               1
             FROM hr_employeeattendance attDta
             WHERE MONTH(attDta.CHECKTIME) = @month
             AND YEAR(attDta.CHECKTIME) = @year
             AND DAY(attDta.CHECKTIME) = @day AND attDta.emp_no = perDet.emp_no LIMIT 1), '1','0')) AS Status
     FROM hr_employeedepartmentdetails deptDet
       INNER JOIN hr_department Dept
         ON deptDet.DeptCode = Dept.Code
       INNER JOIN hr_employeepersonaldetail perDet
         ON deptDet.emp_no = perDet.emp_no
     WHERE Dept.city_id = @cityCdoe
     AND deptDet.DeptCode =@deptID
     AND deptDet.ToDate IS NULL
     AND deptDet.FromDate <= '" + string.Format("{0}/{1}/{2}", _year, _month, _day) + @"'
     ORDER BY deptDet.emp_no ASC;"; */



                 string sqlQuery = @"SELECT
DISTINCT
  perDet.emp_no,
  perDet.Name,
  (SELECT
      IF(EXISTS (SELECT
          1
        FROM hr_employeeattendance attDta
        WHERE attDta.Status <> 'D'
        AND attDta.Month = @month
        AND attDta.Year = @year
        AND attDta.Day = @day AND attDta.emp_no = perDet.emp_no LIMIT 1), '1', '0')) AS Status
FROM hr_employeedepartmentdetails deptDet
  INNER JOIN hr_department Dept
    ON deptDet.DeptCode = Dept.Code
  INNER JOIN hr_employeepersonaldetail perDet
    ON deptDet.emp_no = perDet.emp_no
WHERE Dept.city_id = @cityCdoe
AND deptDet.DeptCode = @deptID
AND deptDet.ToDate IS NULL
AND deptDet.FromDate <= '" + string.Format("{0}/{1}/{2}", _year, _month, _day) + @"'
ORDER BY deptDet.emp_no ASC;";
            List<MySqlParameter> _params = new List<MySqlParameter>() { 
            
            new MySqlParameter("@year",int.Parse(_year)),
            new MySqlParameter("@month",int.Parse(_month)),            
            new MySqlParameter("@day",int.Parse(_day)),
            new MySqlParameter("@cityCdoe",queryCollection["LocID"]),
            new MySqlParameter("@deptID",queryCollection["DeptID"])           
            
            };

            var gridDataSource = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());
            if(gridDataSource != null)
            {
                if(gridDataSource.Rows.Count > 0)
                {
                    gridAttendanceSummary.DataSource = gridDataSource;
                    gridAttendanceSummary.DataBind();
                }
            }

        }
    }
    protected void Reset()
    {
        Session[page_id] = null;
        StateHelper.QueryCondition = null;
        SetInitialAttandenceColumns();
    }


    private void SetInitialAttandenceColumns()
    {


        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("Emp_no", typeof(string)));
        dt.Columns.Add(new DataColumn("Name", typeof(string)));
        dt.Columns.Add(new DataColumn("Status", typeof(string)));
        dt.Rows.Add(dt.NewRow());

        //Store the DataTable in ViewState
        ViewState["AttendanceData"] = dt;
        gridAttendanceSummary.DataSource = dt;
        gridAttendanceSummary.DataBind();
        gridAttendanceSummary.Rows[0].Visible = false;
        gridAttendanceSummary.Rows[0].Controls.Clear();
    }


    protected void tabBtnBAck_Click(object sender, EventArgs e)
    {

        StateHelper.QueryCondition = null;
        Response.Redirect("EmployeeHead.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void gridAttendanceSummarys_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if(ViewState["AttendanceData"] != null)
            {
                DataTable _dataTable = ((DataTable)ViewState["AttendanceData"]).Copy();
                if(_dataTable != null)
                {
                    if(_dataTable.Rows.Count > 0)
                    {
                        gridAttendanceSummary.PageIndex = e.NewPageIndex;
                        gridAttendanceSummary.DataSource = _dataTable;
                        gridAttendanceSummary.DataBind();
                    }
                }
            }
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.", true);
        }

    }

    protected void tab1BtnUpdate_Click(object sender, EventArgs e)
    {
        //this.ClientScript.RegisterClientScriptBlock(this.GetType(), "Close", "window.close();", true);
    }
}
