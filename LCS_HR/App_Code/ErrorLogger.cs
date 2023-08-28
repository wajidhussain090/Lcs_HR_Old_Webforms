
using System;
using System.Data;
using System.Web;
using MySql.Data.MySqlClient;
using System.Text;
using System.Web.Configuration;
using System.Net.Mail;
using System.IO;


public class ErrorLogger
{
    public ErrorLogger()
    {
        //
        // TODO: Add constructor logic here
        //
    }



    private static void CreateFolder(HttpContext ctxObject)
    {
        if(!Directory.Exists(ctxObject.Server.MapPath(string.Format(@"~\ErrorLogs"))))
        {
            Directory.CreateDirectory(ctxObject.Server.MapPath(string.Format(@"~\ErrorLogs")));
        }
    }
    public static void LogError(Exception oEx)
    {
        try

        {
            HttpContext ctxObject = HttpContext.Current;

            CreateFolder(ctxObject);
            bool blLogCheck = Convert.ToBoolean(WebConfigurationManager.AppSettings["EnableLog"]);
            //bool blLogEmailCheck = Convert.ToBoolean(WebConfigurationManager.AppSettings["EnableLogEmail"]);

            if (blLogCheck)
            {
                LogException(oEx);
            }
            //if (blLogEmailCheck)
            //{
            //    SendExceptionMail(oEx);
            //}
            
            var _formatedError = FormateExceptionToText(oEx);

            var filePath = ctxObject.Server.MapPath(string.Format(@"~\ErrorLogs\{0}.txt", DateTime.Now.Ticks));
            File.WriteAllText(filePath, _formatedError);

        }
        catch
        {
            try
            {

                HttpContext ctxObject = HttpContext.Current;
                CreateFolder(ctxObject);
                var _formatedError = FormateExceptionToText(oEx);
                var filePath = ctxObject.Server.MapPath(string.Format(@"~\ErrorLogs\{0}.txt", DateTime.Now.Ticks));
                File.WriteAllText(filePath, _formatedError);
            }
            catch
            {
                //Worst case scenario if Something wrong happened !!!
                //You're just bad luck as ........
            }
        }
    }

    /// <summary>
    /// Logs Exception Occurred in the database
    /// </summary>
    /// <param name="ex"> Exception Object</param>
    private static void LogException(Exception ex)
    {
        HttpContext ctxObject = HttpContext.Current;

        string strReqURL = (ctxObject.Request.Url != null) ? ctxObject.Request.Url.ToString() : string.Empty;

        string strServerName = string.Empty;
        if (ctxObject.Request.ServerVariables["HTTP_REFERER"] != null)
        {
            strServerName = ctxObject.Request.ServerVariables["HTTP_REFERER"];
        }
        string strUserAgent = (ctxObject.Request.UserAgent != null) ? ctxObject.Request.UserAgent : string.Empty;
        string strUserIP = (ctxObject.Request.UserHostAddress != null) ? ctxObject.Request.UserHostAddress : string.Empty;
        string strUserAuthen = (ctxObject.User.Identity.IsAuthenticated.ToString() != null) ? ctxObject.User.Identity.IsAuthenticated.ToString() : string.Empty;

        string strMessage = string.Empty, strSource = string.Empty, strTargetSite = string.Empty, strStackTrace = string.Empty;
        while (ex != null)
        {

            strMessage = ex.Message;
            strSource = ex.Source;
            strTargetSite = ex.TargetSite.ToString();
            strStackTrace = ex.StackTrace;
            ex = ex.InnerException;
        }

        using (var _connection = DAL.GetConnection())
        {


            using (var sqlCommand = _connection.CreateCommand())
            {

                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.CommandText = "LogWriter";

                MySqlParameter[] _params ={                       
                                                  
                new MySqlParameter("@LogDateTime",DateTime.Now),
                new MySqlParameter("@_Source",strSource),
                new MySqlParameter("@Message",strMessage),
                new MySqlParameter("@TargetSite",strMessage),
                new MySqlParameter("@StackTrace",strStackTrace),
                new MySqlParameter("@RequestURL",strReqURL),
                new MySqlParameter("@UserAgent",strUserAgent),
                new MySqlParameter("@UserIP",strUserIP),
                new MySqlParameter("@UserAuthentication",strUserAuthen),
                new MySqlParameter("@UserName",StateHelper.username),
                new MySqlParameter("@UserLocation",StateHelper.LocationID)
                                                  };
                _params[0].MySqlDbType = MySqlDbType.DateTime;
                DAL.ExecuteNonQuery(_connection, CommandType.StoredProcedure, sqlCommand.CommandText, _params);

            }

        }

    }

    private static string FormatExceptionDescription(Exception e)
    {
        StringBuilder sb = new StringBuilder();
        HttpContext context = HttpContext.Current;

        sb.AppendFormat("<b>Time of Error: </b>{0:dddd dd-MMM-yyyy HH:mm:ss}<br />", DateTime.Now);
        sb.AppendFormat("<b>UserName: </b>{0}<br />", StateHelper.username);
        sb.AppendFormat("<b>UserRole: </b>{0}<br />", StateHelper.roleDesc);
        sb.AppendFormat("<b>LocationID: </b>{0}<br />", StateHelper.LocationID);
        sb.AppendFormat("<b>URL:</b> {0}<br />", context.Request.Url);
        sb.AppendFormat("<b>Server Name: </b> {0}<br />", context.Request.ServerVariables["SERVER_NAME"]);
        sb.AppendFormat("<b>User Agent: </b>{0}<br />", context.Request.UserAgent);
        sb.AppendFormat("<b>User IP: </b>{0}<br />", context.Request.UserHostAddress);
        sb.AppendFormat("<b>User Host Name: </b>{0}<br />", context.Request.UserHostName);

        while (e != null)
        {
            sb.AppendFormat("<b>Message: </b>{0}<br />", e.Message);
            sb.AppendFormat("<b> Source: </b>{0}<br />", e.Source);
            sb.AppendFormat("<b>TargetSite: </b>{0}<br />", e.TargetSite);
            sb.AppendFormat("<b>StackTrace: </b>{0}<br />", e.StackTrace);
            sb.Append(Environment.NewLine + "<br />");

            e = e.InnerException;
        }

        sb.Append("--------------------------------------------------------" + "<br />");
        sb.Append("Regards," + "<br />");
        sb.Append("Admin (Software Department (Leopards Courier Services.))");
        return sb.ToString();
    }

    private static string FormateExceptionToText(Exception ex)
    {
        StringBuilder sb = new StringBuilder();
        HttpContext context = HttpContext.Current;

        sb.AppendLine("Time of Error: " + DateTime.Now.ToString("dddd dd-MMM-yyyy HH:mm:ss"));
        sb.AppendLine("UserName: " + StateHelper.username);
        sb.AppendLine("LocationID: " + StateHelper.LocationID);
        sb.AppendLine("UserRole: " + StateHelper.roleDesc);
        sb.AppendLine("URL:" + context.Request.Url);
        sb.AppendLine("Server Name: " + context.Request.ServerVariables["SERVER_NAME"]);
        sb.AppendLine("User Agent: " + context.Request.UserAgent);
        sb.AppendLine("User IP: " + context.Request.UserHostAddress);
        sb.AppendLine("User Host Name: " + context.Request.UserHostName);

        while (ex != null)
        {
            sb.AppendLine("Message: " + ex.Message);
            sb.AppendLine(" Source:" + ex.Source);
            sb.AppendLine("TargetSite:" + ex.TargetSite);
            sb.AppendLine("StackTrace:" + ex.StackTrace);
            ex = ex.InnerException;
        }

        sb.AppendLine("--------------------------------------------------------");
        sb.AppendLine("Regards,");
        sb.AppendLine("Admin (Software Department (Leopards Courier Services.))");
        sb.AppendLine("--------------------------------------------------------");
        sb.AppendLine("--------------------------------------------------------");
        return sb.ToString();

    }

    private static async void SendExceptionMail(Exception e)
    {
        string strEmails = WebConfigurationManager.AppSettings["LogToEmail"];
        if (strEmails.Length > 0)
        {

            string sExceptionDescription = FormatExceptionDescription(e);
            try
            {


                MailMessage mailMessage = new MailMessage();
                foreach (string _email in strEmails.Split(Convert.ToChar("|")))
                {
                    mailMessage.To.Add(_email);
                }

                mailMessage.IsBodyHtml = true;
                mailMessage.From = new MailAddress("faheem.qamar@leopardscourier.com");
                mailMessage.Subject = string.Format("LCS: Exception dated {0:dddd dd-MMM-yyyy HH:mm:ss} !", DateTime.Now);
                mailMessage.Body = sExceptionDescription;
                using (SmtpClient smtpClient = new SmtpClient("smtp.leopardscourier.com"))
                {

                    smtpClient.Credentials = new System.Net.NetworkCredential("faheem.qamar@leopardscourier.com", "TvRZCbZwK");
                    smtpClient.Port = 25;
                    await smtpClient.SendMailAsync(mailMessage);

                }


            }
            catch (Exception excm)
            {
                throw excm;
            }
        }
        else
        {
            return;
        }
    }

}

