<%@ Application Language="C#" %>
<%@ Import Namespace="System.IO" %>

<script runat="server">

    void Application_Start(object sender, EventArgs e) 
    {
        // Code that runs on application startup

    }
    
    void Application_End(object sender, EventArgs e) 
    {
        //  Code that runs on application shutdown

    }
        
    void Application_Error(object sender, EventArgs e) 
    { 
        // Code that runs when an unhandled error occurs

    }

    void Session_Start(object sender, EventArgs e) 
    {
        // Code that runs when a new session is started
    }

    void Session_End(object sender, EventArgs e) 
    {

        object currentuser = Session["userid"];
        if (currentuser != null)
        {
            Application.Remove("usr_" + currentuser);
            Session.Abandon();
        }

    }
    protected void Application_PreRequestHandlerExecute(object sender,EventArgs e)
    {
        if(this.Context.Handler is System.Web.UI.Page)
        {
            try
            {
                if(Session["userid"] != null)
                {
                    if(HttpContext.Current.Request.HttpMethod == "GET")
                    {
                        string dir = Server.MapPath(string.Format(@"~\AccessLogs\{0}",Session["userid"]));
                        System.IO.Directory.CreateDirectory(dir);
                        using(var st = File.AppendText(Path.Combine(dir,DateTime.Now.Date.ToString("dd-MM-yyyy") + ".txt")))
                        {
                            try
                            {
                                st.WriteLine(string.Format("{0}   :Accessing page --> {1}",DateTime.Now,this.Context.Request.AppRelativeCurrentExecutionFilePath));
                            }
                            finally
                            {
                                st.Close();
                            }
                        }
                    }
                }
            }
            catch
            {
            }
        }
    }
       
</script>
