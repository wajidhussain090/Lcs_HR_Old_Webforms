using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class Employees : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee";
        DataRow dr = LCS.checkrights("002", "002", "008");
        page_id = "002002008";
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
            DataTable dt = FetchGridData(DAL.GetConnection());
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
            else
            {
                sb.Append(" 1=1 and( ");
                int counter = 1;
                foreach(DataColumn col in dv.Table.Columns)
                {
                    if(counter > 1)
                    {
                        sb.Append(" or ");
                    }
                    sb.Append(string.Concat(" CONVERT(",col.ColumnName,", System.String)"));
                    sb.Append(string.Concat(" LIKE '%",txtsearch.Text.Trim(),"%'"));
                    counter++;
                }
                sb.Append(" )");
                dv.RowFilter = sb.ToString();
            }

            if (dv.Count == 0)
            {
                dv = dt.DefaultView;
                message("Record not found.", true);
            }
            dg1.DataSource = dv;
            dg1.DataBind();
            Session[page_id] = dv.ToTable();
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
                    StateHelper.QueryCondition = null;
                    getdata();
                    SetColumns();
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
    private static DataTable FetchGridData(MySqlConnection con)
    {
        string qry = @"SELECT
                        empDet.EMP_NO,
                        empDet.attandanceid as AttendanceID,
                        DATE_FORMAT(empDet.APPOINT_DATE, '%d/%m/%Y') APPOINT_DATE,
                        empDet.NAME,
                        empDet.F_NAME,
                        empDet.NIC_NO,
                        c.FullName city,
                    IFNULL((SELECT CONCAT(p.`ShortName`,'-',s.FullName) AS Dept 
FROM hr_employeedepartmentdetails deptDet  
INNER JOIN `hr_subdepartment` s ON s.`SDID` = deptDet.`DeptCode`
INNER JOIN `hr_parentdepartment` p ON p.`PDID` = s.`ParentID`
WHERE empDet.EMP_NO=deptDet.EMP_NO 
ORDER BY deptDet.Created_Date DESC
LIMIT 1),'NILL') Department
                    FROM
                        hr_employeepersonaldetail empDet
                        INNER JOIN hr_city c ON empDet.P_CITY_CODE= c.Code
                      INNER JOIN lcs_user_location lul ON empDet.P_CITY_CODE=lul.city_code where lul.userid='" + StateHelper.userid + "' ORDER BY empDet.Created_date DESC";
        DataTable dt = DAL.ExecuteDataTable(con,CommandType.Text,qry);
        return dt;
    }
    protected void getdata()
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
//                string qry = @"SELECT 
//    empDet.EMP_NO,
//    empDet.attandanceid as AttendanceID,
//    DATE_FORMAT(empDet.APPOINT_DATE, '%d/%m/%Y') APPOINT_DATE,
//    empDet.NAME,
//    empDet.F_NAME,
//    empDet.NIC_NO,
//    c.FullName city,
//CONCAT(c.shortname,'-',hd.FullName) department
//FROM
//    hr_employeepersonaldetail empDet
//        INNER JOIN hr_employeedepartmentdetails he ON empDet.EMP_NO = he.Emp_No
//INNER JOIN hr_department hd ON he.DeptCode = hd.Code
//    INNER JOIN hr_city c ON hd.city_id = c.Code
//  INNER JOIN lcs_user_location lul ON empDet.P_CITY_CODE=lul.city_code
//  WHERE lul.userid='" + StateHelper.userid + "' and he.ToDate IS NULL ORDER BY empDet.EMP_NO DESC";

                DataTable dt = FetchGridData(con);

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
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            throw new ArgumentException("Error while fetching data.", ex);
        }

    }


    protected void bid_Click(object sender, EventArgs e)
    {
        LinkButton _employeeCode = sender as LinkButton;
        StateHelper.QueryCondition = _employeeCode.Text.Trim();
        Response.Redirect("EmployeeDetail.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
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
            message("Error Occurred", true);
        }

    }

    protected void btnCreateEmployee_Click(object sender, EventArgs e)
    {
        Response.Redirect("EmployeeDetail.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void btnAdvanceSearch_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("EmpSearch.aspx", false);
            Context.ApplicationInstance.CompleteRequest();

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
    protected void btnReset_Click(object sender,EventArgs e)
    {
        try
        {
            getdata();
            txtsearch.Clear();
            ddlsearch.SelectedIndex = 0;           
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
        }
    }
}