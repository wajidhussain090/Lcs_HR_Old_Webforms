using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.IO;
using System.Text;
using Telerik.Web.UI;
using System.Globalization;


public partial class TrainingRpt: Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Training Detail Report";
        DataRow dr = LCS.checkrights("004", "001", "007"); page_id = "004001007";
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
        btnUpload.Enabled = false;
        //btnupdate.Enabled = false;
        //btndelete.Enabled = false;
        if(ModeUpdate.Value == "0")
        {
            btnUpload.Enabled = true;
        }
        //else
        //{
        //    btnupdate.Enabled = true;
        //    btndelete.Enabled = true;
        //}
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

                    GetData();
                    buttonscheck();
                    BindParentDept();
                 //   bindCombo(ddldept);
                    dept_CheckedChanged(null, null);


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




    private void GetData()
    {
        //_requestDateFrom.SelectedDate = StateHelper.workingdate;
        //_requestDateTo.SelectedDate = StateHelper.workingdate;

    }


    protected void btnsave_Click(object sender, EventArgs e)
    {

        try
        {
            string sqlQuery = null;
            List<MySqlParameter> _params = new List<MySqlParameter>();
            string criteria = "''";
            using(var con = DAL.GetConnection())
            {
                if(rbDepartmetWise.Checked)
                {
                    sqlQuery = @"
SELECT
trainDet.emp_no AS 'Emp/Dep',
depart.FullName 'Emp/DeptName',
trainDet.Name AS 'TrainingName',
trainDet.InstitutionName,
trainDet.FromDate,
trainDet.flag,
trainDet.Amount
FROM hr_employeetrainingdetails trainDet
INNER JOIN hr_employeedepartmentdetails deptDet
ON TRIM(trainDet.emp_no) = deptDet.DeptCode
INNER JOIN hr_subdepartment depart
ON TRIM(trainDet.emp_no) = depart.`SDID`
WHERE TRIM(trainDet.emp_no) = @_param1 AND trainDet.flag = 'D'
GROUP BY trainDet.emp_no ,
depart.FullName ,
trainDet.Name ,
trainDet.InstitutionName,
trainDet.FromDate,
trainDet.flag,
trainDet.Amount
UNION ALL
SELECT
trainDet.emp_no AS 'Emp/Dep',
perDet.NAME 'Emp/DeptName',
trainDet.Name AS 'TrainingName',
trainDet.InstitutionName,
trainDet.FromDate,
trainDet.flag,
trainDet.Amount
FROM hr_employeetrainingdetails trainDet
INNER JOIN hr_employeepersonaldetail perDet
ON trainDet.Emp_No=perDet.EMP_NO
INNER JOIN hr_employeedepartmentdetails he
ON TRIM(trainDet.emp_no) = he.emp_no
WHERE trainDet.flag = 'E'
AND trainDet.FromDate BETWEEN he.FromDate AND IFNULL(he.ToDate, NOW())
AND he.DeptCode = @_param1";
                    _params.Add(new MySqlParameter("@_param1", ddldept.SelectedValue.Trim()));
                    criteria += string.Format("Mode : \"{0}\"", "DepartmentWise").ToNewLine();

                }
                else
                {
                    sqlQuery = @"
SELECT
trainDet.emp_no AS 'Emp/Dep',
per.Name AS 'Emp/DeptName',
trainDet.Name AS 'TrainingName',
trainDet.InstitutionName,
trainDet.FromDate,
flag,
trainDet.Amount
FROM hr_employeetrainingdetails trainDet
INNER JOIN hr_employeepersonaldetail per
ON trainDet.emp_no = per.emp_no
WHERE trainDet.emp_no = @_param1 AND trainDet.flag = 'E'
UNION ALL
SELECT
trainDet.emp_no AS 'Emp/Dep',
depart.FullName AS 'Emp/DeptName',
trainDet.Name AS 'TrainingName',
trainDet.InstitutionName,
trainDet.FromDate,
flag,
IFNULL( trainDet.Amount/TotalEmployeesTillDate(trainDet.FromDate,TRIM(trainDet.Emp_No)),0)Amount

FROM hr_employeetrainingdetails trainDet
INNER JOIN hr_employeedepartmentdetails he
ON TRIM(trainDet.emp_no) = he.DeptCode
INNER JOIN hr_subdepartment depart
ON he.DeptCode = depart.sdid
WHERE EmployeeExitsTillDate(trainDet.FromDate, TRIM(trainDet.emp_no), he.emp_no) = 1 AND trainDet.flag = 'D'
AND trainDet.FromDate BETWEEN he.FromDate AND IFNULL(he.ToDate, NOW())
AND he.emp_no = @_param1";
                    _params.Add(new MySqlParameter("@_param1", txtempcode.Text.Trim()));
                    criteria += string.Format("Mode : \"{0}\"", "EmployeeWise").ToNewLine();

                }
                var reportSource = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());
                if(reportSource.Rows.Count == 0)
                {
                    throw new ArgumentException("No records found.");
                }

                ReportsClass rptClass = new ReportsClass(
                reportSource,
                @"Rpts\TrainingDetailRpt.rpt",
                "Employee Training Detail Report",
                "Leopards Courier Service Pvt. Ltd",
                (Export)ddlExport.SelectedIndex,
                Response
                );
                rptClass.Criteria = criteria;
                rptClass.PrintReport();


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
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();


    }
    public void bindCombo(DropDownList ddl)
    {
        ddl.Items.Clear();
        DataTable dt = null;
        if(ddl.ID == ddldept.ID)
        {
            dt = LCS.GetDepartments(DAL.GetConnection(), true);
        }


        ddl.DataSource = dt;
        ddl.DataTextField = dt.Columns[1].ToString();
        ddl.DataValueField = dt.Columns[0].ToString();
        ddl.DataBind();
    }

    protected void dept_CheckedChanged(object sender, EventArgs e)
    {
        lblvouchertype.InnerText = "Department";
        ddldept.SelectedValue = "00";
        ddldept.Visible = true;
        txtempdesc.Visible = false;
        txtempcode.Visible = false;
        rfvdept.Enabled = true;
        rfvemp.Enabled = false;
        rowPdept.Visible = true;
    }
    protected void emp_CheckedChanged(object sender, EventArgs e)
    {
        lblvouchertype.InnerText = "Employee";
        txtempdesc.Text = "";
        txtempcode.Text = "";
        ddldept.Visible = false;
        txtempdesc.Visible = true;
        txtempcode.Visible = true;
       rfvdept.Enabled = false;
        rfvemp.Enabled = true;
        rowPdept.Visible = false;
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtempdesc.Enabled = StateHelper.user_role == "021" ? false : true;
    }
    protected void txtempdesc_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtempdesc.Text.Trim());
            if(result != null)
            {
                if(result.Length == 2)
                {


                    if(result[0].Split('~').Count()==2)
                    {
                        if(LCS.CheckEmployeeExistence(result[0].Split('~')[1], result[1]))
                    {
                            txtempdesc.Text = result[0].Split('~')[1];
                        txtempcode.Text = result[1];
                        ddlExport.Focus();
                    }
                    else
                    {
                            CleanUp();
                        }
                    }
                    else
                    {
                        CleanUp();
                    }
                }
                else
                {
                    CleanUp();
                }
            }
            else
            {
                CleanUp();
            }
            btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
            txtempdesc.Enabled = StateHelper.user_role == "021" ? false : true;
        }
        catch
        {
            CleanUp();
        }
    }

    private void CleanUp()
    {
        txtempdesc.Clear();
        txtempcode.Clear();
        txtempdesc.Focus();
    }
    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            var ParentDeptList = DAL.ExecuteDataTable(con, CommandType.Text, " SELECT PDID, PDName FROM hr_parentdepartment ");

            DataRow row = ParentDeptList.NewRow();

            row[1] = "Please Select";
            row[0] = "0";
            ParentDeptList.Rows.InsertAt(row, 0);

            ddlPDept.DataTextField = "PDName";
            ddlPDept.DataValueField = "PDID";
            ddlPDept.DataSource = ParentDeptList;
            ddlPDept.DataBind();


        }
    }
    private void BindSubDept()
    {
        using (var con = DAL.GetConnection())
        {

            var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(ddlPDept.SelectedValue.Trim()), true);


            ddldept.DataTextField = "FullName";
            ddldept.DataValueField = "SDID";
            ddldept.DataSource = SubDeptList;
            ddldept.DataBind();


        }
    }
    protected void ddlPDept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}