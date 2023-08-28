using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.UI;



public partial class closing : Page
{


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee GL Code Generation";
        DataRow dr = LCS.checkrights("002", "003", "012");page_id = "002003012";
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
    protected void buttonscheck()
    {
      //  btnclosing.Enabled = false;

        if (StateHelper.Insert == "1")
        {
            btnclosing.Enabled = true;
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
                    if (StateHelper.QueryCondition != null)
                    {
                    }
                    else
                    {
                        //   Editmode.Value = "0";
                        reset();
                    }
                }
                else
                {

                }
                buttonscheck();
            }
            catch (ArgumentException ex)
            {
                message(ex.Message, true);
            }
            catch (MySqlException)
            {
                message("Database Error", true);
            }
            catch
            {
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

    protected void reset()
    {


    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        StateHelper.QueryCondition = null;
        Response.Redirect(Request.RawUrl,false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void btnclosing_Click(object sender, EventArgs e)
    {
        MySqlTransaction trans_personaldetail = null;
        MySqlTransaction trans_COA = null;
        try
        {
            string qry = "";
            string cond = "";
            string glcode = "";

            DataTable dt = new DataTable();
            using (var con = DAL.GetConnection())
            {
                trans_personaldetail = con.BeginTransaction();
                qry = @"SELECT he.EMP_NO,he.NAME FROM hr_employeepersonaldetail he WHERE (he.emp_glcode IS NULL OR LENGTH(he.emp_glcode)=0)";
                dt = DAL.ExecuteDataTable(con, CommandType.Text, qry);
                if (dt != null && dt.Rows.Count > 0)
                {
                    using (var con2 = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["Financial"].ConnectionString))
                    {
                        con2.Open();
                        trans_COA = con2.BeginTransaction();
                        int colLenght=0;
                        string sqlQuery = @"SELECT ifnull(MAX(GLSUBSIDARY_A_C),'0')+1 ID FROM gl_chart_of_acc where GLNATURE_OF_A_C = '5' and GLBROAD_CATEGORY = '02' and GLCONTROL_A_C = '01' and GLSUB_CONTROL_A_C = '0008'";
                        var ID = DAL.ExecuteScalar(con2, CommandType.Text, sqlQuery);
                        if (ID != null)
                        {
                            colLenght = Convert.ToInt32(ID);

                        }
                        foreach (DataRow dr in dt.Rows)
                        {
                            glcode = colLenght.ToString("00000");
                            sqlQuery = @"insert into gl_chart_of_acc values (@GLNATURE_OF_A_C,@GLBROAD_CATEGORY,@GLCONTROL_A_C,@GLSUB_CONTROL_A_C,@GLSUBSIDARY_A_C,@GLcode,@DESCRIPTION,@OLD_GL_CODE,@COST_TYPE,@REMARKS1,@REMARKS2,@createdby,@createddate,@updatedby,@updateddate)";
                            List<MySqlParameter> paramaters = new List<MySqlParameter>()
                                {
                                  new MySqlParameter("@GLNATURE_OF_A_C","5"),
                                  new MySqlParameter("@GLBROAD_CATEGORY","02"),
                                  new MySqlParameter("@GLCONTROL_A_C","01"),
                                  new MySqlParameter("@GLSUB_CONTROL_A_C","0008"),
                                  new MySqlParameter("@GLSUBSIDARY_A_C",glcode),
                                  new MySqlParameter("@GLcode","5"+"02"+"01"+"0008"+glcode),
                                  new MySqlParameter("@DESCRIPTION",dr["name"].ToString() +" - " + dr["emp_no"]),
                                  new MySqlParameter("@OLD_GL_CODE",DBNull.Value),
                                  new MySqlParameter("@COST_TYPE","P"),
                                  new MySqlParameter("@REMARKS1",dr["emp_no"]),
                                  new MySqlParameter("@REMARKS2",DBNull.Value),
                                  new MySqlParameter("@createdby",Session["userid"]),
                                  new MySqlParameter("@createddate",DateTime.Now),
                                  new MySqlParameter("@updatedby",Session["userid"]),
                                  new MySqlParameter("@updateddate",DateTime.Now),
                                };
                            int i = DAL.ExecuteNonQuery(con2, CommandType.Text, sqlQuery, paramaters.ToArray());
                            if (i == -1)
                            {
                                throw new ArgumentException("Error while inserting data in COA.");
                            }
                            glcode = "5" + "02" + "01" + "0008" + glcode;
                            DAL.ExecuteNonQuery(con, CommandType.Text, "UPDATE hr_employeepersonaldetail set emp_glcode='" + glcode + "' WHERE EMP_NO='" + dr["emp_no"] + "'");
                            
                            paramaters.Clear();
                            colLenght++;
                        }
                        trans_COA.Commit();
                        trans_personaldetail.Commit();
                        message("Record Inserted Successfully", false);


                    }

                }
                else
                {
                    message("No Employee found with GLCODE.", true);
                }
                
            }

        }
        catch (ArgumentException ex)
        {
            try
            {
                if(trans_personaldetail != null)
                    if(trans_personaldetail.Connection != null)
                        trans_personaldetail.Rollback();
                if(trans_COA != null)
                    if(trans_COA.Connection != null)
                        trans_COA.Rollback();
            }
            catch (Exception)
            {
                message("Error in Inserting Data.", true);
            }
            message(ex.Message, true);
        }
        catch (MySqlException)
        {
            try
            {
                if(trans_personaldetail != null)
                    if(trans_personaldetail.Connection != null)
                        trans_personaldetail.Rollback();
                if(trans_COA != null)
                    if(trans_COA.Connection != null)
                        trans_COA.Rollback();
            }
            catch (Exception)
            {
                message("Error in Inserting Data.", true);
            }
            message("Database Error", true);

        }
        catch (Exception)
        {
            try
            {
                if(trans_personaldetail != null)
                    if(trans_personaldetail.Connection != null)
                        trans_personaldetail.Rollback();
                if(trans_COA != null)
                    if(trans_COA.Connection != null)
                        trans_COA.Rollback();
            }
            catch (Exception)
            {
                message("Error in Inserting Data.", true);
            }
            message("Unknown Error", true);

        }

    }


}
