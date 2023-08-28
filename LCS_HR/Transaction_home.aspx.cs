using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;



public partial class transaction_home : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Transaction";
        try
        {
            if (StateHelper.roleDesc == "Administrator")
            {
                Response.Redirect("~/admin/home.aspx",false);
                Context.ApplicationInstance.CompleteRequest();
            }
            var path = LCS.GetWebAppRoot();
            string qry = "";
            string html = "";
            int count = 1;
            using (var con = DAL.GetConnection())
            {

                qry = @"SELECT sm.url, sm.Description FROM lcs_submenu_det sm INNER JOIN lcs_roles_privileges r ON sm.MenuID = r.MenuID AND sm.SubmenuID = r.SubMenuID and sm.submenudetid=r.submenudetid 
                                                    WHERE sm.MenuID = '" + Request.QueryString["Menu"] + "' and sm.SubMenuID='" + Request.QueryString["Submenu"] + "' AND sm.active = '1' AND r.RoleID = '" + StateHelper.user_role + "' AND r.can_View = 1 ORDER BY sm.sort ASC";
                List<int> ints = new List<int>();

                for (int i = 0; i < 32; i++)
                {

                    int temp = RandomCustomClass.rnd.Next(1, 32);
                    if (ints.Contains(temp))
                    {
                        continue;

                    }
                    else
                        ints.Add(temp);


                }

                using (MySqlDataReader dread = DAL.ExecuteReader(con, CommandType.Text, qry))
                {
                    if (dread.HasRows)
                    {

                        while (dread.Read())
                        {
                            html += @"<li class='cbp-item'><div class='cbp-caption'><div class='cbp-caption-defaultWrap'><img src='Css/homecss/images/" + ints[count] + @".png' /></div>
                                         <div class='cbp-caption-activeWrap'><div class='cbp-l-caption-alignCenter'><div class='cbp-l-caption-body'><a href='" + path + dread["url"] + @"' class='cbp-l-caption-buttonLeft'>View</a>
                                         </div></div></div></div><div class='threeborder'><div class='cbp-l-grid-projects-title'>" + dread["description"] + "</div></div></li>";
                            count++;
                        }
                    }

                }

                this.dynamicmenu.InnerHtml = html;


            }
        }


        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
        }


    }
}