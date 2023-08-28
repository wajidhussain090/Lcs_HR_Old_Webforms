using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Data.OleDb;




public partial class AttLogViewer: Page
{
    string page_id = "";
    protected void Page_PreInit(object sender,EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Attendance Log Viewer (For Karachi)";


        DataRow dr = LCS.checkrights("005","001","003"); page_id = "005001003";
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
    protected void Page_Load(object sender,EventArgs e)
    {

        if(Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {
                if(!IsPostBack)
                {
                    buttonscheck();
                    GetData();
                }


            }
            catch(ArgumentException ex)
            {

                message(ex.Message,true);
            }
            catch(MySqlException ex)
            {
                ErrorLogger.LogError(ex);
                message("Database Error",true);
            }
            catch(Exception ex)
            {
                ErrorLogger.LogError(ex);
                message("Unknown Error",true);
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

    protected void btnsave_Click(object sender,EventArgs e)
    {
        try
        {
            string conString = string.Format(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};
Persist Security Info=True",Server.MapPath("att2000.mdb"));

            string empID = GetEmpID();
            DataTable logs_Dt = new DataTable("CHECKINOUT");
            using(var _connection = new OleDbConnection(conString))
            {
                _connection.Open();

                

                //USERID	CHECKTIME	CHECKTYPE	VERIFYCODE	SENSORID	Memoinfo	WorkCode	sn	UserExtFmt

                string sqlQuery = @"
select CHECKTIME from CHECKINOUT where DateValue(CHECKTIME)>=@dateFrom and DateValue(CHECKTIME)<=@toDate
 and USERID=@USERID
";

                using(OleDbCommand _cmd = _connection.CreateCommand())
                {
                    int year = int.Parse(ddlYear.Text.Trim());                   

                    int month = int.Parse(ddlMonth.SelectedValue);
                    _cmd.Connection = _connection;
                    _cmd.CommandText = sqlQuery;
                    _cmd.CommandType = CommandType.Text;

                    DateTime fromDate = new DateTime(year,month,1).AddDays(-1);
                    DateTime toDate = new DateTime(year,month,DateTime.DaysInMonth(year,month));
                    _cmd.Parameters.AddWithValue("@dateFrom",fromDate);
                    _cmd.Parameters.AddWithValue("@USERID",empID);
                    _cmd.Parameters.AddWithValue("@toDate",toDate);
                    _cmd.Parameters["@dateFrom"].OleDbType = OleDbType.Date;
                    _cmd.Parameters["@toDate"].OleDbType = OleDbType.Date;
                    _cmd.Parameters["@USERID"].OleDbType = OleDbType.BigInt;
                    OleDbDataAdapter adapter = new OleDbDataAdapter(_cmd);
                    adapter.Fill(logs_Dt);

                    var reader=_cmd.ExecuteReader();
                    while(reader.Read())
                    {
                        var date=reader[0];
                    }
                }

            }




        }
        catch(Exception ex)
        {
            message(ex.Message,true);
        }

    }



    private string GetEmpID()
    {
        string userAttID = "";
        using(var con = DAL.GetConnection())
        {
            string sqlQuery = @"SELECT perDet.attandanceid FROM hr_employeepersonaldetail perDet
WHERE perDet.EMP_NO=@EMP_NO LIMIT 1";

            var result = DAL.ExecuteScalar(con,CommandType.Text,sqlQuery,new MySqlParameter("@EMP_NO",txtEmployeeCode.Text.Trim()));
            if(result != null && result != DBNull.Value)
            {
                userAttID = result.ToString();
            }
        }

        return userAttID;
    }
    protected void btnreset_Click(object sender,EventArgs e)
    {
        Response.Redirect(Request.RawUrl,false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void txtEmployeeDescription_TextChanged(object sender,EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtEmployeeDescription.Text.Trim());
            if(result != null)
            {
                if(result.Length == 2)
                {


                    if(result[0].Split('~').Count() == 2)
                    {
                        if(LCS.CheckEmployeeExistence(result[0].Split('~')[1],result[1]))
                        {
                            txtEmployeeDescription.Text = result[0].Split('~')[1];
                            txtEmployeeCode.Text = result[1];

                        }
                        else
                        {
                            txtEmployeeDescription.Clear();
                            txtEmployeeCode.Clear();
                            txtEmployeeDescription.Focus();
                        }
                    }
                    else
                    {
                        txtEmployeeDescription.Clear();
                        txtEmployeeCode.Clear();
                        txtEmployeeDescription.Focus();
                    }
                }
                else
                {
                    txtEmployeeDescription.Clear();
                    txtEmployeeCode.Clear();
                    txtEmployeeDescription.Focus();
                }
            }
            else
            {
                txtEmployeeDescription.Clear();
                txtEmployeeCode.Clear();
                txtEmployeeDescription.Focus();
            }
        }
        catch
        {
            txtEmployeeDescription.Clear();
            txtEmployeeCode.Clear();
            txtEmployeeDescription.Focus();
        }
    }
    protected void ddlYear_SelectedIndexChanged(object sender,EventArgs e)
    {
        if(int.Parse(ddlYear.SelectedValue.Trim()) < StateHelper.workingdate.Year)
        {
            LCS.BindMonthDropDown(ddlMonth);
        }
        else
        {
            LCS.BindMonthDropDown(ddlMonth,StateHelper.workingdate.Month);
        }
    }
     private void GetData()
    {
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);

    }
}
