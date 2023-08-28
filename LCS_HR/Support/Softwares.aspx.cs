using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;




public partial class Softwares: Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Download Softwares";


    }
    
    protected void Page_Load(object sender, EventArgs e)
    {

        if(Session["userid"] == null)
        {
            string redirectPath = LCS.GetRedirectUrl("~/login.aspx", Request);
            Session.Abandon();
            Response.Redirect(redirectPath, true);
            Context.ApplicationInstance.CompleteRequest();
        }
        else
        {
            if ((FileExplorer1.VisibleControls & Telerik.Web.UI.FileExplorer.FileExplorerControls.Grid) == 0) 
                FileExplorer1.ExplorerMode = Telerik.Web.UI.FileExplorer.FileExplorerMode.Thumbnails;
            if ((FileExplorer1.VisibleControls & Telerik.Web.UI.FileExplorer.FileExplorerControls.ListView) == 0)
                FileExplorer1.ExplorerMode = Telerik.Web.UI.FileExplorer.FileExplorerMode.Default;
 

            if (!IsPostBack)
            {
                //Set initial folder to open. Note that the path is case sensitive!
                FileExplorer1.InitialPath = Page.ResolveUrl("~/!DO_NOT_DELETE/Softwares");
            }
        }}
        protected Telerik.Web.UI.FileExplorer.FileExplorerControls GetVisibleControls()
        {
            Telerik.Web.UI.FileExplorer.FileExplorerControls explorerControls = 0;
            explorerControls |= Telerik.Web.UI.FileExplorer.FileExplorerControls.Grid;

            return explorerControls;
        }


    }

