<%@ WebHandler Language="C#" Class="DownloadHandler" %>

using System;
using System.Web;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;

public class DownloadHandler : IHttpHandler
{
    
    public void ProcessRequest(HttpContext context)
    {

        
        // get the file name from the querystring
        if (context.Request.QueryString["Emp_no"] == null || context.Request.QueryString["DocFlag"] == null || context.Request.QueryString["Sno"] == null)
        {
            throw new ArgumentException("Unknown Error Occurred");

        }




        try
        {

            string PaAwardId = context.Request.QueryString["Sno"].Trim();
            string _empNo = context.Request.QueryString["Emp_no"].Trim();
            string docFlag = context.Request.QueryString["DocFlag"].Trim();
            string _fileName = context.Request.QueryString["fileName"].Trim();
            string fetchingFlag = context.Request.QueryString["fetchFlag"];
            string filePath = context.Request.QueryString["filePath"];
            string mimeType = context.Request.QueryString["mimeType"];

            string sqlquery = @"
SELECT 
    docs.Doc,mime.Type,docs.Ext
FROM
    hr_docs docs
    left join 
    hr_mimetypes mime
    
on trim(docs.Ext)=trim(mime.Extension)
where Emp_no=@Emp_no and DocFlag=@DocFlag and SNo=@Sno
 limit 1   ";
            List<MySqlParameter> _params = new List<MySqlParameter>() { 
            
            new MySqlParameter("@Emp_no",_empNo),
            new MySqlParameter("@Sno",PaAwardId),
            new MySqlParameter("@DocFlag",docFlag),
            };
            DataTable result = null;

            using (var con = DAL.GetConnection())
            {
                result = DAL.ExecuteDataTable(con, CommandType.Text, sqlquery, _params.ToArray());
            }
            if (fetchingFlag != "N")
            {
                if (result != null)
                {

                    if (result.Rows.Count > 0)
                    {
                        byte[] doc = (byte[])result.Rows[0][0];
                        string mime = result.Rows[0][1].ToString().Trim();
                        string extension = result.Rows[0][2].ToString();
                        string _heading = _fileName;
                        if (doc != null)
                        {

                            context.Response.Clear();
                            context.Response.AddHeader("content-disposition", string.Format("attachment; filename={0}{1}", _heading, extension));
                            context.Response.ContentType = mime;
                            context.Response.BinaryWrite(doc);
                            context.Response.Flush();


                        }
                    }
                }
            }
            else
            {
                if (System.IO.File.Exists(filePath))
                {
                    byte[] doc = (byte[])System.IO.File.ReadAllBytes(filePath);

                    string extension = System.IO.Path.GetExtension(filePath);
                    string _heading = _fileName;
                    if (doc != null)
                    {

                        context.Response.Clear();
                        context.Response.AddHeader("content-disposition", string.Format("attachment; filename={0}{1}", _heading, extension));
                        context.Response.ContentType = mimeType;
                        context.Response.BinaryWrite(doc);
                        context.Response.Flush();


                    }
                }
            }
        }
        catch
        {
            
            
        }
        finally
        {
            context.Response.End();
        }
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }


}