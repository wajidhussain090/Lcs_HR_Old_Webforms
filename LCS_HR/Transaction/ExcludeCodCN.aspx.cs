using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;
using System.IO;
using Dapper;
using OfficeOpenXml;

public partial class Transaction_ExcludeCodCN : System.Web.UI.Page
{

    string page_id;
    private List<COD_CN_Exclude> COD_CN = new List<COD_CN_Exclude>();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (StateHelper.userid != "163")
        { return; }
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Exclude Cod CN Number";
        DataRow dr = LCS.checkrights("003", "003", "023"); page_id = "003003023";
        if (dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();
            StateHelper.isAdmin = dr[3].ToString();
        }
        else
        {
            Response.Redirect("~/home.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {


        if (Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {
                    Session[page_id] = null;

                   // getdata();
                   // SetColumns();
                  //  buttonscheck();
                    //trUploader.Visible = (StateHelper.isAdmin != null && StateHelper.isAdmin == "1") || StateHelper.userid == "135" || StateHelper.userid == "044" || StateHelper.userid == "127" || StateHelper.userid == "137" ? true : false;
                    //btnBulkUpload.Visible = (StateHelper.isAdmin != null && StateHelper.isAdmin == "1") || StateHelper.userid == "135" || StateHelper.userid == "044" || StateHelper.userid == "127" || StateHelper.userid == "137" ? true : false;
                   
                }
                else
                {

                    


                }


            }
            catch (ArgumentException ex)
            {
                message(ex.Message, true);
            }
            catch (MySqlException ex)
            {
                ErrorLogger.LogError(ex);
                message("Databas", true);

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
            Response.Redirect(redirectPath, true);
            Context.ApplicationInstance.CompleteRequest();
        }

    }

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
    protected void bulkExtraFile_UploadComplete(object sender, AjaxControlToolkit.AjaxFileUploadEventArgs e)
    {
        try
        {
            StateHelper.SignatureFilePath = Server.MapPath("ExcelFiles\\" + e.FileName);
            if (!Directory.Exists(Server.MapPath(@"ExcelFiles")))
            {
                Directory.CreateDirectory(Server.MapPath(@"ExcelFiles"));
            }
            if (!Path.GetExtension(StateHelper.SignatureFilePath).Equals(".csv", StringComparison.InvariantCultureIgnoreCase))
            {
                File.Delete(StateHelper.SignatureFilePath);
                StateHelper.SignatureFilePath = null;
                throw new ArgumentException("File should have  .csv extension.");
            }
            if (e.FileSize > (10000000))
            {
                File.Delete(StateHelper.SignatureFilePath);
                StateHelper.SignatureFilePath = null;

                ScriptManager.RegisterStartupScript(this, this.GetType(), "Wolla", "alert('File Size should be less than 10 MB.');", true);
            }
            if (File.Exists(StateHelper.SignatureFilePath))
            {
                File.Delete(StateHelper.SignatureFilePath);
            }
            bulkExtraFile.SaveAs(StateHelper.SignatureFilePath);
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
    protected void btnBulkUpload_Click(object sender, EventArgs e)
    {
        try
        {
            if (StateHelper.SignatureFilePath != null)
            {
                int row = 0;
                bool isFormatCorrect = true;
                using (var reader = new StreamReader(StateHelper.SignatureFilePath))
                {

                    while (!reader.EndOfStream)
                    {
                        COD_CN_Exclude objModel = new COD_CN_Exclude();
                        var line = reader.ReadLine();
                        var values = line.Split(',');
                        if (values.Length != 3)
                        {
                            isFormatCorrect = false;
                            break;
                        }

                        if (row == 0)
                        {
                            row++;
                            continue;
                        }

                        row++;
                        try
                        {
                          

                            objModel.RowNumber = row;
                            objModel.CN_Number = (values[0] == string.Empty) ? string.Empty : values[0];
                            objModel.Courier_Id = (string.IsNullOrEmpty(values[1])) ? string.Empty : values[1].PadLeft(5, '0').ToString();
                           // objModel.CourierDate = (values[2] == string.Empty) ? string.Empty : Convert.ToDateTime(values[2]).ToString("yyyy-MM-dd");
                            objModel.Arival_Dest = (string.IsNullOrEmpty(values[2])) ? string.Empty : values[2].PadLeft(5, '0').ToString();

                            COD_CN.Add(objModel);
                        }
                        catch (Exception ex)
                        {
                            isFormatCorrect = false;
                            break;
                        }



                    }
                }
                if (isFormatCorrect)
                {
                    MySqlTransaction _transaction = null;
                    try
                    {
                        using (var con = DAL.GetConnection())
                        {
                            _transaction = con.BeginTransaction();
                            //if (ValidateInuptsInsertForBulk())
                            //{

                            //}
                            var cns = COD_CN.Select(x => x.CN_Number).ToList();


                            //DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, $@"SELECT c.`CN` AS CN_Number, c.`CourierID` AS Courier_Id, c.`StationID` AS Arival_Dest, c.`Courier_Date` AS CourierDate
                            //                                             FROM cod_prepaid_commission c WHERE FIND_IN_SET(c.`CN`,'{string.Join(",", cns)}');");

                            // Step 1: Create a temporary table
                            con.Execute(@"
    CREATE TEMPORARY TABLE TempCNs (
        CN VARCHAR(50)
    );
");

                            // Step 2: Insert the data into the temporary table
                            foreach (var cn in cns)
                            {
                                con.Execute("INSERT INTO TempCNs (CN) VALUES (@CN);", new { CN = cn });
                            }

                            // Step 3: Query using the temporary table
                            var DuplicateCNs = con.Query<COD_CN_Exclude>(@"
    SELECT 
        c.`CN` AS CN_Number, 
        c.`CourierID` AS Courier_Id, 
        c.`StationID` AS Arival_Dest, 
        c.`Courier_Date` AS CourierDate
    FROM 
        cod_prepaid_commission c
    INNER JOIN 
        TempCNs t ON c.`CN` = t.`CN`;",
                                commandTimeout: int.MaxValue).ToList();

                            // Step 4: Drop the temporary table (optional since it drops automatically at the end of the session)
                            con.Execute("DROP TEMPORARY TABLE IF EXISTS TempCNs;");

                            foreach (var dt in DuplicateCNs)
                            {
                                COD_CN.RemoveAll(x=>x.CN_Number == dt.CN_Number);
                            }
                            //if (DuplicateCNs.Count > 0)
                            //{
                                //COD_CN.RemoveAll(DuplicateCNs.Where(x=>x.CN_Number = cod);
                               // throw new ArgumentException("Uploading Faild. There are some CN which are already Exists");
                                //          string errorMessage = @"CN Uploading  failed.There are some duplicate CN. \n
                                //Check exported excel file for errors.";
                                //          ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "script",
                                //          string.Format("alert('{0}')", errorMessage), true);
                                //          ExcelExport export = new ExcelExport(true,
                                //              "Duplicate CN",
                                //              100,
                                //              10f,
                                //              14f,
                                //              false,
                                //              "",
                                //              "",
                                //(false
                                //              );
                                //          export.DataSource = dt;
                                //          ExcelPackage excelPackage = export.GetExcelPackageFromDataTable(dt);
                                //          ReformatExcelSheet(excelPackage);
                                //          message(errorMessage, true);
                                //          export.ExportToHttpResponse(excelPackage, Response, Context, "Duplicate_CN".GetCustomFileName());
                            //}


                            //string query = $@"INSERT INTO `cod_prepaid_commission` 
                            //    SELECT @cn, @courierID, @StationID, @CourierDate, b'0', NOW(), NULL, @createBy
                            //    FROM cod_prepaid_commission
                            //    WHERE NOT EXISTS (SELECT 1 FROM `cod_prepaid_commission` WHERE CN = @cn);
                            //     ";

                            string query = $@"INSERT INTO `cod_prepaid_commission` SELECT @cn,@courierID,@StationID,NOW(),b'0',NOW(),NULL,@createBy
                                WHERE NOT EXISTS (SELECT 1 FROM `cod_prepaid_commission` WHERE CN = @cn); ";
                         //   string query = $@"INSERT IGNORE INTO  `cod_prepaid_commission` VALUES (@cn,@courierID,@StationID,@CourierDate,b'0',NOW(),NULL,@createBy); ";

                            var rs = con.Execute(query, COD_CN.Select(x => new
                                {
                                    @cn = x.CN_Number,
                                    @courierID = x.Courier_Id,
                                    @StationID = x.Arival_Dest,
                                   // @CourierDate = x.CourierDate,
                                    @createBy = StateHelper.userid

                                }), transaction: _transaction, commandTimeout:int.MaxValue);


                                if (rs <= 0)
                                {
                                    throw new ArgumentException("Error while inserting data in the database.");
                                }
                                _transaction.Commit();

                                message("Record Saved Successfully", false);
                            
                        }
                    }
                    catch (ArgumentException ex)
                    {

                        try
                        {
                            if (_transaction != null)
                                if (_transaction.Connection != null)
                                    if (_transaction.Connection.State == ConnectionState.Open)
                                        _transaction.Rollback();
                        }
                        catch (Exception exx)
                        {
                            ErrorLogger.LogError(exx);
                        }

                        message(ex.Message, true);
                    }
                    catch (MySqlException ex)
                    {
                        try
                        {
                            if (_transaction != null)
                                if (_transaction.Connection != null)
                                    if (_transaction.Connection.State == ConnectionState.Open)
                                        _transaction.Rollback();
                        }
                        catch (Exception exx)
                        {
                            ErrorLogger.LogError(exx);
                        }
                        ErrorLogger.LogError(ex);
                        message(ex.Message, true);

                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            if (_transaction != null)
                                if (_transaction.Connection != null)
                                    if (_transaction.Connection.State == ConnectionState.Open)
                                        _transaction.Rollback();
                        }
                        catch (Exception exx)
                        {
                            ErrorLogger.LogError(exx);
                        }
                        ErrorLogger.LogError(ex);
                        message("Unknown Error", true);

                    }
                }
                else
                {
                    message("File is not in correct format! Please review sample file.", true);
                    // throw new ArgumentException("File is not in correct format! Please review sample file.");
                }
            }
            else
            {
                message("Please Upload File In CSV Formate.", true);
                // throw new ArgumentException("File is not in correct format! Please review sample file.");
            }


        }
        catch (Exception ex)
        {

            throw;
        }
        
    }

    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
        
    }

    
}

class COD_CN_Exclude
{
    public int RowNumber { get; set; }
    public string CN_Number { get; set; }
    public string Courier_Id { get; set; }
    public string Arival_Dest { get; set; }
    public string CourierDate { get; set; }
    
}