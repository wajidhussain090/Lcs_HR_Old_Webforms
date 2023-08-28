using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;

public partial class EmpSearch: Page
{


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Advanced Search";
        DataRow dr = LCS.checkrights("002", "003", "010"); page_id = "002003010";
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

    protected void Page_Load(object sender, EventArgs e)
    {


        if(StateHelper.userid != null)
        {
            pnlmessage.Visible = false;
            try
            {
                if(!IsPostBack)
                {


                    SetInitialSearchGridColumns();
                    ResetSearchGrid();
                    bindCombo(PdepartDD);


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


    protected void Reset()
    {
        Session[page_id] = null;
        StateHelper.QueryCondition = null;
        SetInitialSearchGridColumns();
        ResetSearchGrid();
    }

    public void bindCombo(DropDownList ddl)
    {
        ddl.Items.Clear();
        DataTable dt = null;


       
            dt = LCS.GetParentDepartments(DAL.GetConnection(), true);
        


        PdepartDD.DataSource = dt;
        PdepartDD.DataTextField = dt.Columns[1].ToString();
        PdepartDD.DataValueField = dt.Columns[0].ToString();
        PdepartDD.DataBind();
    }


    private void SetInitialSearchGridColumns()
    {


        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("emp_no", typeof(string)));
        dt.Columns.Add(new DataColumn("Name", typeof(string)));
        dt.Columns.Add(new DataColumn("FatherName", typeof(string)));
        dt.Columns.Add(new DataColumn("Department", typeof(string)));
        dt.Columns.Add(new DataColumn("Address", typeof(string)));
        dt.Columns.Add(new DataColumn("CNIC", typeof(string)));
        dt.Columns.Add(new DataColumn("CellNo", typeof(string)));

        dt.PrimaryKey = new DataColumn[] { dt.Columns["emp_no"] };

        dt.AcceptChanges();


        Session[page_id] = dt;
        gridViewSearch.DataSource = dt;
        gridViewSearch.DataBind();

    }


    private void ResetSearchGrid()
    {

        txtEmpName.Text = "";
        txtFatherName.Text = "";
        txtAddress.Text = "";
        txtCellNo.Text = "";
        txtCNIC.Text = "";

    }


    protected void tab4MedicalGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if(Session[page_id] != null)
            {
                DataTable _dataTable =((DataTable) (Session[page_id])).Copy();
                if(_dataTable != null)
                {
                    if(_dataTable.Rows.Count > 0)
                    {
                        gridViewSearch.PageIndex = e.NewPageIndex;
                        gridViewSearch.DataSource = _dataTable;
                        gridViewSearch.DataBind();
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


   

    void lnkButton_Click(object sender, EventArgs e)
    {
        try
        {
            var linkbutton = (LinkButton)sender;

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
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {

            StringBuilder sqlQuery = new StringBuilder(@"SELECT
  he.Emp_No,
  he.NAME,
  he.F_NAME FatherName, 
  hd.FullName Department ,
  he.P_ADDRESS_1 Address,  
  he.NIC_NO CNIC,
  he.CELL_CONTACT_1 CellNo,
  he.EMP_STATUS STATUS,
  he.generate_salary Salary
FROM hr_employeepersonaldetail he
  INNER JOIN hr_employeedepartmentdetails depDet ON he.EMP_NO = depDet.Emp_No 
  INNER JOIN `hr_subdepartment` hd ON depDet.DeptCode = hd.`SDID`
  INNER JOIN `hr_parentdepartment` pd ON pd.`PDID`=hd.`ParentID`
INNER JOIN lcs_user_location lul ON he.`P_CITY_CODE`=lul.city_code
LEFT JOIN hr_employeeroutecode he1 ON lul.city_code=he1.citycode AND he.EMP_NO = he1.Emp_No
  WHERE  
lul.userid='" + StateHelper.userid + "' ");

            List<MySqlParameter> _params = new List<MySqlParameter>();
            DataSet resultSet = null;

            if(!string.IsNullOrEmpty(txtEmpName.Text))
            {
                sqlQuery.Append(" AND he.NAME like @NAME");

                _params.Add(new MySqlParameter("@NAME", "%" + txtEmpName.Text.Trim() + "%"));
            }
            if(!string.IsNullOrEmpty(txtFatherName.Text))
            {
                sqlQuery.Append(" AND he.F_NAME like @F_NAME");

                _params.Add(new MySqlParameter("@F_NAME", "%" + txtFatherName.Text.Trim() + "%"));
            }
            if(!string.IsNullOrEmpty(txtAddress.Text))
            {
                sqlQuery.Append(" AND he.P_ADDRESS_1 like @P_ADDRESS_1");

                _params.Add(new MySqlParameter("@P_ADDRESS_1", "%" + txtAddress.Text.Trim() + "%"));
            }
            if(!string.IsNullOrEmpty(txtCNIC.Text))
            {
                sqlQuery.Append(" AND he.NIC_NO like @NIC_NO");

                _params.Add(new MySqlParameter("@NIC_NO", "%" + txtCNIC.Text.Trim() + "%"));
            }
            if(!string.IsNullOrEmpty(txtCellNo.Text))
            {
                sqlQuery.Append(" AND REPLACE(he.CELL_CONTACT_1,'-','') like @CELL_CONTACT_1");
                
                _params.Add(new MySqlParameter("@CELL_CONTACT_1","%" + txtCellNo.Text.Trim().Replace("-","") + "%"));
            }
            if(PdepartDD.SelectedValue!="0")
            {
                sqlQuery.Append(" AND pd.`PDID`=@Pdept");

                _params.Add(new MySqlParameter("@Pdept", PdepartDD.SelectedValue.Trim()));
            }
            if(!string.IsNullOrEmpty(ddldept.SelectedValue) && ddldept.SelectedValue != "0")
            {
                sqlQuery.Append(" AND hd.SDID=@DeptCode");

                _params.Add(new MySqlParameter("@DeptCode", ddldept.SelectedValue.Trim()));
            }

            if (!string.IsNullOrEmpty(txtkhandan.Text))
            {
                sqlQuery.Append(" AND he.PASSPORT_NO like @Khandan");

                _params.Add(new MySqlParameter("@Khandan", "%" + txtkhandan.Text.Trim() + "%"));
            }

            if(!string.IsNullOrEmpty(txtReplacementNo.Text))
            {
                sqlQuery.Append(" AND he.emp_replace =@emp_replace");
                _params.Add(new MySqlParameter("@emp_replace",txtReplacementNo.Text.Trim()));
            }
            if (!string.IsNullOrEmpty(txtroute.Text))
            {
                sqlQuery.Append(" AND he1.RouteCode  = @route");
                _params.Add(new MySqlParameter("@route", txtroute.Text.Trim()));
            }
            sqlQuery.Append(" order by he.Emp_No");
            sqlQuery.Append(string.Format(" limit {0},{1};", 0, 100));


            
            using(var con = DAL.GetConnection())
            {
                resultSet = DAL.ExecuteDataset(con, CommandType.Text, sqlQuery.ToString(), _params.ToArray());
            }
            if(resultSet != null)
            {
                if(resultSet.Tables[0].Rows.Count > 0)
                {

                    gridViewSearch.DataSource = resultSet.Tables[0].Copy();
                    gridViewSearch.DataBind();
                    Session[page_id] = resultSet.Tables[0].Copy();
                    ///AddButtonsToGrid(gridViewSearch, resultSet.Tables[1]);

                }
                else
                {

                    gridViewSearch.DataSource = resultSet.Tables[0].Copy();
                    gridViewSearch.DataBind();
                    Session[page_id] = resultSet.Tables[0].Copy();
                }
            }
            else
            {
                gridViewSearch.DataSource = resultSet.Tables[0].Copy();
                gridViewSearch.DataBind();
                Session[page_id] = resultSet.Tables[0].Copy();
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
    protected void btnReset_Click(object sender, EventArgs e)
    {

    }

    protected void lnkEmpNo_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton _employeeCode = sender as LinkButton;
            StateHelper.QueryCondition = _employeeCode.Text.Trim();
            Response.Redirect("~/Setup/EmployeeDetail.aspx", false);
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

    protected void PdepartDD_SelectedIndexChanged(object sender, EventArgs e)
    {
        
        DataTable dt = null;


        
         dt = LCS.GetDepartments(DAL.GetConnection(), true, "All Department", int.Parse(PdepartDD.SelectedValue));
        
        ddldept.DataSource = dt;
        ddldept.DataTextField = dt.Columns[1].ToString();
        ddldept.DataValueField = dt.Columns[0].ToString();
        ddldept.DataBind();
    }
}
