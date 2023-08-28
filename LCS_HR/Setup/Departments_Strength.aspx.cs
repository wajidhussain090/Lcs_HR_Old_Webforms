using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class Departments_Strength
 : Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (new List<string> { "126", "159", "135", "125", "147","163", "166" }.Contains(StateHelper.userid))
        {
            Label title = (Label)Master.FindControl("_pageTitle");
            title.Text = "Departments Strength";
            DataRow dr = LCS.checkrights("002", "002", "011"); page_id = "002002011";
            if (dr != null)
            {
                StateHelper.Insert = dr[0].ToString();
                StateHelper.Update = dr[1].ToString();
                StateHelper.Delete = dr[2].ToString();
            }
            else
            {
                Response.Redirect("~/home.aspx", false); Context.ApplicationInstance.CompleteRequest();
            }
        }
        else
        {
            Response.Redirect("~/home.aspx", false); Context.ApplicationInstance.CompleteRequest();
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
        btnsave.Enabled = false;
        btnupdate.Enabled = false;
        btndelete.Enabled = false;
        if (ModeUpdate.Value == "0")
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
        if (Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            var test = StateHelper.userid;
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {
                    Session[page_id] = null;
                    BindCityCombo();
                   // getdata();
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
            Response.Redirect(redirectPath,true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }

    protected void getdata()
    {
        // dropDownCity.SelectedIndex = 0;
        // BindCityCombo();
        using (var _connection = DAL.GetConnection())
        {
            //var cities = LCS.GetCities(_connection, "001", StateHelper.userid, true);
            //if (cities != null)
            //{
            //    dropDownCity.DataTextField = "FullName";
            //    dropDownCity.DataValueField = "Code";
            //    dropDownCity.DataSource = cities;
            //    dropDownCity.DataBind();
            //}


            DataTable dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, $@"SELECT hds.CityID, hd.`PDID` ,hd.`PDName`  AS PDept,sb.SDID ,sb.FullName AS SubDept , IFNULL(hds.value,0) Strength  
FROM hr_department_strength  hds  
INNER JOIN hr_parentdepartment hd  ON hd.`PDID`= hds.DeptID
INNER JOIN hr_subdepartment sb ON sb.SDID = hds.SubDeptID
WHERE hds.CityID = '{dropDownCity.SelectedValue.ToString()}' 
ORDER BY hd.PDName,sb.FullName ASC;");
            Session[page_id] = dt;
            /* if (dt != null)
             {
                 if (dt.Rows.Count > 0)
                 {
                     int x = dt.Rows.Count;
                     Table table = new Table();
                     table.CellPadding = 3;
                     table.CellSpacing = 3;
                     table.Width = new Unit("100%");
                     table.ID = "tblinstallment";
                     DepartmentData.Controls.Add(table);
                     foreach (DataRow dr in dt.Rows)
                     {
                         TableRow row = new TableRow();
                         for (int j = 0; j < 2; j++)
                         {
                             TableCell cell = new TableCell();
                             if (j == 0)
                             {
                                 Label lb = new Label();
                                 lb.ID = "lbl_" + dr[0].ToString();
                                 lb.Text = dr[1].ToString();
                                 cell.Controls.Add(lb);
                             }
                             else
                             {
                                 TextBox tb = new TextBox();
                                 tb.ID = "tb_" + dr[0].ToString();
                                 tb.ClientIDMode = System.Web.UI.ClientIDMode.Static;
                                 tb.Text = dr[2].ToString();
                                 //$('#').numeric({ decimalPlaces: 2 });
                                 //$('#').numeric();
                                 tb.Attributes.Add("onkeypress", string.Format("$('#{0}').numeric({{ decimal: false}});", tb.ClientID));
                                 tb.MaxLength = 8;
                                 cell.Controls.Add(tb);

                             }
                             row.Cells.Add(cell);
                         }
                         table.Rows.Add(row);
                     }
                 }

             }*/

            ViewState["dt"] = dt;
            this.BindGrid();
        }

        ModeUpdate.Value = "0";
    }
    protected void lnkCode_Click(object sender, EventArgs e)
    {
        //try
        //{

        //    LinkButton lnkbtnBankBookID = (LinkButton)sender;

        //    string _cityCode = lnkbtnBankBookID.Text.Trim();
        //    Label _countryCode = (Label)lnkbtnBankBookID.FindControl("lblCountryCode");
        //    Label _provinceCode = (Label)lnkbtnBankBookID.FindControl("lblProvinceCode");
        //    Label _zoneCode = (Label)lnkbtnBankBookID.FindControl("lblZoneCode");
        //    Label _FullName = (Label)lnkbtnBankBookID.FindControl("lblFullName");
        //    Label _ShortName = (Label)lnkbtnBankBookID.FindControl("lblShortName");
        //    Label _stationid = (Label)lnkbtnBankBookID.FindControl("lblstation");

        //    ModeUpdate.Value = "1";
        //    var sqlQuery = "SELECT CODE ,FullName FROM hr_provinces WHERE CountryCode=@CountryCode";



        //    using (var _connection = DAL.GetConnection())
        //    {
        //        var provinceList = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@CountryCode", _countryCode.Text.Trim()) });
        //        if (provinceList != null)
        //        {
        //            dropDownProvince.DataSource = provinceList;
        //            dropDownProvince.DataTextField = "FullName";
        //            dropDownProvince.DataValueField = "CODE";
        //            DataRow row = provinceList.NewRow();
        //            row[1] = "Please select a province";
        //            row[0] = "00";
        //            provinceList.Rows.InsertAt(row, 0);
        //        }
        //        dropDownProvince.DataBind();
        //    }

        //    txtCityCode.Text = _cityCode;
        //    txtFullName.Text = _FullName.Text.Trim();
        //    txtShortName.Text = _ShortName.Text.Trim();
        //    txtstation.Text = _stationid.Text.Trim();
        //    dropDownCountry.SelectedValue = _countryCode.Text.Trim();
        //    dropDownProvince.SelectedValue = _provinceCode.Text.Trim();
        //    dropDownZone.SelectedValue = _zoneCode.Text.Trim();

        //    buttonscheck();
        //}
        //catch (Exception ex)
        //{
        //    ErrorLogger.LogError(ex);
        //    message("Error while fetching data from database.", true);
        //}
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void btnsave_Click(object sender, EventArgs e)
    {
       MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                 _transaction = con.BeginTransaction();

                StringBuilder sqlQuery = new StringBuilder();
                List<MySqlParameter> _params = new List<MySqlParameter>();
                string value = "";

               // LCS.AuditChanges(con,"hr_department_strength","U",new MySqlParameter("@City",dropDownCity.SelectedValue.Trim()));
                DAL.ExecuteNonQuery(con, CommandType.Text, "DELETE FROM hr_department_strength ;");

                sqlQuery.Append(@"INSERT INTO hr_department_strength
(

Department
 ,value
 ,UpdatedBy
 ,Updated_Date
)
VALUES ");

                DataTable dt = (DataTable)Session[page_id];

                foreach (DataRow dataRow in dt.Rows)
                {
                    value = Request["ctl00$ContentPlaceHolder1$tb_" + dataRow[0].ToString()];
                    sqlQuery.Append("(");
                    int paramCount = _params.Count;

                    //sqlQuery.Append("@" + ++paramCount + ",");
                    //_params.Add(new MySqlParameter("@" + paramCount, dropDownCity.SelectedValue));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, dataRow[0].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, value));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, StateHelper.userid));

                    sqlQuery.Append("@" + ++paramCount);
                    _params.Add(new MySqlParameter("@" + paramCount, DateTime.Now));

                    sqlQuery.Append("),");

                }
                sqlQuery.Remove(sqlQuery.Length - 1, 1);
                sqlQuery.Append(";");
                var result = DAL.ExecuteNonQuery(con, CommandType.Text, sqlQuery.ToString(), _params.ToArray());
                _transaction.Commit();

               // getdata();
                buttonscheck();
                message("Record Saved Successfully", false);

            }
        }
        catch (ArgumentException ex)
        {

            try
            {
                if (_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
                message("Error in Inserting Data.", true);
            }

            message(ex.Message, true);
        }
        catch (MySqlException ex)
        {
            try
            {
                if (_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
                message("Error in Inserting Data.", true);
            }
            ErrorLogger.LogError(ex);
            message("Database Error", true);

        }
        catch (Exception ex)
        {
            try
            {
                if (_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
                message("Error in Inserting Data.", true);
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }
    }
    protected void btnupdate_Click(object sender, EventArgs e)
    {

        try
        {

            string _sqlQuery = @" UPDATE 
  hr_city
  SET
  ProvCode = @ProvCode,
  CountryCode = @CountryCode,
  RZoneCode = @RZoneCode,
  FullName = @FullName,
  ShortName = @ShortName,
  station_id = @station_id,    
  UpdatedBy = @UpdatedBy,
  Updated_Date= @Updated_Date 
WHERE Code = @Code ";


            using (var _connection = DAL.GetConnection())
            {


                MySqlParameter[] paramaters = new MySqlParameter[]
						{
                        //new MySqlParameter("@Code",txtCityCode.Text.Trim()),
                        //new MySqlParameter("@ProvCode",dropDownProvince.SelectedValue.Trim()),
                        //new MySqlParameter("@CountryCode",dropDownCountry.SelectedValue.Trim()),
                        //new MySqlParameter("@RZoneCode",dropDownZone.SelectedValue.Trim()),
                        //new MySqlParameter("@FullName",txtFullName.Text.Trim()),
                        //new MySqlParameter("@ShortName",  txtShortName.Text.Trim()),
                        //new MySqlParameter("@station_id",  txtstation.Text.Trim()),
                        //new MySqlParameter("@UpdatedBy",StateHelper.userid),
                        //new MySqlParameter("@Updated_Date",DateTime.Now)                          
						};

                paramaters[8].MySqlDbType = MySqlDbType.DateTime;

                int noOfRowsUpdated = DAL.ExecuteNonQuery(_connection, CommandType.Text, _sqlQuery, paramaters);

                if (noOfRowsUpdated == -1)
                {
                    throw new ArgumentException("Error while updating data in the database");
                }
                getdata();
                buttonscheck();
                message("Record updated Successfully", false);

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





    private void BindCityCombo()
    {

        using (var _connection = DAL.GetConnection())
        {
            var cities = LCS.GetCities(_connection, "001", StateHelper.userid, true);
            if (cities != null)
            {
                dropDownCity.DataTextField = "FullName";
                dropDownCity.DataValueField = "Code";
                dropDownCity.DataSource = cities;
                dropDownCity.DataBind();
            }
        }
    }


 


    protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow && e.Row.RowState == DataControlRowState.Edit)
        //{
        //    TextBox txtStrength = e.Row.FindControl("txtStrength") as TextBox;
        //    txtStrength.Enabled = true;
        //}
    }
    protected void BindGrid()
    {
        GridView1.DataSource = ViewState["dt"] as DataTable;
        GridView1.DataBind();
    }
    protected void OnRowEditing(object sender, GridViewEditEventArgs e)
    {
       // GridView1.EditIndex = e.NewEditIndex;
      //  this.BindGrid();
    }

    protected void OnUpdate(object sender, EventArgs e)
    {
        GridViewRow row = (sender as LinkButton).NamingContainer as GridViewRow;


        string CityID = row.Cells[0].Text;
        string PDID = row.Cells[1].Text;
        string SDID = row.Cells[3].Text;
        string strength =((TextBox)GridView1.Rows[row.RowIndex].Cells[5].FindControl("txtStrength")).Text;
       // TextBox tb = (TextBox)GridView1.FindControl("txtStrength");
        //string strength = tb.Text;
       // int strength = Convert.ToInt32((TextBox) row.Cells[5].Controls[0]);
        DataTable dt = ViewState["dt"] as DataTable;
        dt.Rows[row.RowIndex]["CityID"] = CityID;
        dt.Rows[row.RowIndex]["PDID"] = PDID;
        dt.Rows[row.RowIndex]["SDID"] = SDID;
        dt.Rows[row.RowIndex]["Strength"] = strength;
        ViewState["dt"] = dt;
        GridView1.EditIndex = -1;

        using (var con = DAL.GetConnection())
        {
            string execQuery = string.Empty;
            execQuery = $@"DELETE FROM hr_department_strength Where CityID = '{CityID}' AND DeptID = {PDID} And SubDeptID = {SDID}  ;
INSERT INTO hr_department_strength
 VALUES('{CityID}',{PDID},{SDID},{strength},'{StateHelper.userid}',Now())";
            DAL.ExecuteNonQuery(con, CommandType.Text, execQuery);
        }


            this.BindGrid();
        message("Record Saved Successfully", false);
    }

    protected void OnCancel(object sender, EventArgs e)
    {
        //GridView1.EditIndex = -1;
        //this.BindGrid();
    }

    protected void dropDownCity_SelectedIndexChanged(object sender, EventArgs e)
    {
        getdata();
    }
}
