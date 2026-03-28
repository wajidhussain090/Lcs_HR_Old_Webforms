using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data;
using MySql.Data.MySqlClient;
using AjaxControlToolkit;

public partial class MasterPage : System.Web.UI.MasterPage
{
    //protected void Page_Load(object sender, EventArgs e)
    //{
    //    Page.Header.DataBind();
    //    if (Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
    //    {

    //        getheader();
    //        getmenus();
    //        wrap.InnerHtml = "<h5>" + StateHelper.workingdate.ToString("dd-MMMM-yyyy") + "</h5>";

    //    }
    //    else
    //    {
    //        //Response.Redirect("~/login.aspx",false);
    //        //Context.ApplicationInstance.CompleteRequest();
    //        string redirectPath = LCS.GetRedirectUrl("~/login.aspx", Request);
    //        Session.Abandon();
    //        Session["userid"] = null;
    //        Response.Redirect(redirectPath, true);
    //        Context.ApplicationInstance.CompleteRequest();
    //    }
    //}
    protected void Page_Load(object sender, EventArgs e)
    {
        Page.Header.DataBind();
        if (Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {

            getheader();
            getmenus();
            //wrap.InnerHtml = "<h5>" + StateHelper.workingdate.ToString("dd-MMMM-yyyy") + "</h5>";
            var expiryDate = LCS.GetUserExpiry(int.Parse(Session["userid"].ToString()));

            if (expiryDate.HasValue)
            {
                Console.WriteLine("User Expiry Date: " + expiryDate.Value.ToString("MM-dd-yyyy"));
            }
            else
            {
                Console.WriteLine("No expiry date found for this user.");
            }

            ExpireDate.InnerHtml = "<h6>" + "Password Expiry on " + expiryDate.Value.AddDays(30).ToString("dd-MM-yyyy") + "</h6>";

        }
        else
        {
            //Response.Redirect("~/login.aspx",false);
            //Context.ApplicationInstance.CompleteRequest();
            string redirectPath = LCS.GetRedirectUrl("~/login.aspx", Request);
            Session.Abandon();
            Session["userid"] = null;
            Response.Redirect(redirectPath, true);
            Context.ApplicationInstance.CompleteRequest();
        }
    }




    protected void getheader()
    {
        try
        {
            if (StateHelper.header == null || string.IsNullOrEmpty(StateHelper.header))
            {
                var path = LCS.GetWebAppRoot();
                StateHelper.header = "";
                StateHelper.header = "<div class='logo'><a href='" + path + "/home.aspx' id='logo'></a></div><div class='right_links'><ul><li><img id='ctl00_UserImage' style='border-width: 0px; padding-top: 5px;' src='" + path + "/images/usericon.png'>&nbsp;</li><li class='link' style='color: white;'><b>Welcome </b><strong style='color:#49505a;'>" + StateHelper.username + "!</strong></li><li><div class='header'><div class='topbar'><ul class='loginbar'><li class='hoverSelector'><a><img id='ctl00_UserImag2e' style='border-width: 0px; padding-top: 5px;' src='" + path + "/images/conf.png'></a><ul class='languages'><li><a href='" + path + "/PasswordChange.aspx'>Change Password</a></li><li><a href='" + path + "/login.aspx?action=logout'>Logout</a></li></ul></li></ul></div></div></li></ul> </div>";
            }
            this.headlinks.InnerHtml = StateHelper.header;

            /*  TextBox txtSearch = new TextBox();
              txtSearch.ID = "txtSearch";
              txtSearch.AutoPostBack = true;
              txtSearch.CssClass = "txt";
              txtSearch.Width = new Unit(250,UnitType.Pixel);
              txtSearch.TextChanged += txtSearch_TextChanged;
              AutoCompleteExtender ac = new AutoCompleteExtender();
              ac.TargetControlID = "txtSearch";
              ac.ServiceMethod = "MenuSearch";
              ac.CompletionSetCount = 100;
              ac.MinimumPrefixLength = 1;
              ac.CompletionInterval = 100;
              ac.EnableCaching = false;
              ac.ServicePath = ResolveUrl("/WebServices/GLService.asmx");
              ac.CompletionListCssClass = "CompletionListCssClass";
              ac.CompletionListItemCssClass = "CompletionListItemCssClass";
              ac.CompletionListHighlightedItemCssClass = "CompletionListHighlightedItemCssClass";
              this.headlinks.Controls.Add(txtSearch);
              this.headlinks.Controls.Add(ac);
              */
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            throw;
        }

    }
    // By Murtaza
    void txtSearch_TextChanged(object sender, EventArgs e)
    {
        try
        {
            TextBox txt = (TextBox)sender;
            if (!string.IsNullOrEmpty(txt.Text))
            {
                var menuID = txt.Text.Split("|".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                if (menuID.Count() == 2)
                {
                    var id = menuID[1];
                    string sqlQuery = @"SELECT lsd.url FROM lcs_submenu_det lsd
WHERE CONCAT(lsd.MenuID,lsd.SubMenuID,lsd.SubMenuDetID)=@id limit 1";
                    using (var _connection = DAL.GetConnection())
                    {
                        var pageUrl = DAL.ExecuteScalar(_connection, CommandType.Text, sqlQuery, new MySqlParameter("@id", id));
                        if (pageUrl != null && pageUrl != DBNull.Value)
                        {
                            Response.Redirect(ResolveUrl(pageUrl.ToString()), true);
                            Context.ApplicationInstance.CompleteRequest();
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
        }
    }
    protected void getmenus()
    {
        try
        {
            if (StateHelper.Menus == null || string.IsNullOrEmpty(StateHelper.Menus))
            {
                var path = LCS.GetWebAppRoot();
                DataTable dtlvl1 = new DataTable();
                DataTable dtlvl2 = new DataTable();
                StateHelper.Menus = "";
                string qry = "";
                using (var con = DAL.GetConnection())
                {
                    dtlvl1 = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT * FROM lcs_menu where active = '1'  order by sort asc");
                    if (dtlvl1 != null)
                    {
                        if (dtlvl1.Rows.Count != 0)
                        {
                            foreach (DataRow dr in dtlvl1.Rows)
                            {
                                StateHelper.Menus += "<li class='dropdown'><a data-toggle='dropdown' class='dropdown-toggle' href=" + path + dr["url"] + ">" + dr["description"] + "</a>";

                                dtlvl2 = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT *  FROM lcs_submenu where MenuID='" + dr[0] + "' and active=1 order by sort asc");
                                if (dtlvl2 != null)
                                {
                                    if (dtlvl2.Rows.Count != 0)
                                    {
                                        StateHelper.Menus += "<ul class='dropdown-menu multilevel' role='menu'>";
                                        foreach (DataRow dr2 in dtlvl2.Rows)
                                        {
                                            StateHelper.Menus += "<li class='dropdown-submenu mul'><a href=" + path + dr2["url"] + ">" + dr2["description"] + "</a>";
                                            qry = @"SELECT sm.url, sm.Description FROM lcs_submenu_det sm INNER JOIN lcs_roles_privileges r ON sm.MenuID = r.MenuID AND sm.SubmenuID = r.SubMenuID and sm.submenudetid=r.submenudetid 
                                                    WHERE sm.MenuID = '" + dr2[0] + "' and sm.SubMenuID='" + dr2[1] + "' AND sm.active = '1' AND r.RoleID = '" + StateHelper.user_role + "' AND r.can_View = 1 ORDER BY sm.sort ASC";
                                            using (MySqlDataReader dread = DAL.ExecuteReader(con, CommandType.Text, qry))
                                            {
                                                if (dread.HasRows)
                                                {
                                                    StateHelper.Menus += "<ul class='dropdown-menu'>";

                                                    while (dread.Read())
                                                    {
                                                        StateHelper.Menus += "<li><a href=" + path + dread["url"] + ">" + dread["description"] + "</a></li>";
                                                    }
                                                    StateHelper.Menus += "</ul>";

                                                }

                                            }
                                            StateHelper.Menus += "</li>";

                                        }
                                        StateHelper.Menus += "</ul>";
                                    }

                                }
                                StateHelper.Menus += "</li>";
                            }


                        }
                    }
                }
            }
            this.dynamicmenu.InnerHtml = StateHelper.Menus;
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            throw;
        }

    }

}
