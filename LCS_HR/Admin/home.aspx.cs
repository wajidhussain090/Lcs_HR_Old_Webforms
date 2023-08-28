using System;
using System.Data;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data;
using MySql.Data.MySqlClient;



public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (StateHelper.roleDesc != "Administrator")
            {
                Response.Redirect("~/home.aspx",false);Context.ApplicationInstance.CompleteRequest();
            }
          //  using (var conn = DAL.GetConnection())
          //  {
          //      var res = DAL.ExecuteDataTable(conn, CommandType.Text, "select name from lcs_users where userid = '01'");
          //      lblname.Text = res.Rows[0][0].ToString();
          //   //   var test1 = LCS.GetID("emp", "id");


          //  }
          //  lblMsg.Text = Session["user_name"].ToString();

          //  // heading.InnerText = "Faheem Qamar";
          //  string constr = ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString;
          //  MySqlConnection con = new MySqlConnection(constr);
          //  con.Open();
          //  MySqlCommand cmd = new MySqlCommand("select * from cour_receive_khi", con);
          //  MySqlDataReader rd = cmd.ExecuteReader();
            
          //  if (rd.HasRows)
          //  {
          //      while (rd.Read())
          //      {
          //          //heading.InnerText += rd["userid"].ToString() + rd["username"].ToString();
          //          heading.InnerText += rd.GetString(0);
          //      }
          //  }
          //  rd.Close();
          //// DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "select * from emp");          
        }
        catch (MySqlException err)
        {

            Console.WriteLine("Error: " + err.ToString());
        }
        finally
        {
            //if (rd != null)
            //{
            //     rd.Close();
            //}
            //if (con != null)
            //{
            //     con.Close(); //close the connection
            //}

        }


    }
    protected void btnShowMsg_Click(object sender, EventArgs e)
    {
        //this.ShowSuccessfulNotification("Thanks Faheem");
        //this.ShowWarningNotification("Warning message", 10000);
        //using (var conn = DAL.GetConnection())
        //{


        //    // heading.InnerText = "Faheem Qamar";
        //    MySqlCommand cmd = new MySqlCommand("SELECT * FROM lcs.cour_receive_khi limit 5000", conn);
        //    MySqlDataReader rd = cmd.ExecuteReader();

        //    if (rd.HasRows)
        //    {
        //        while (rd.Read())
        //        {
        //            //heading.InnerText += rd["userid"].ToString() + rd["username"].ToString();
        //            heading.InnerText += rd.GetString(0);
        //        }
        //    }
        //    rd.Close();
        //}
    }
}