using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.IO;
using Dapper;
using System.Threading.Tasks;
using System.Configuration;
using System.Globalization;
using System.Text.RegularExpressions;

public partial class COD_Commission : Page
{

    string page_id = "";
    int _year;
    int _month;

    DateTime todate = new DateTime();
    DateTime fromdate = new DateTime();
    List<string> stationsIDS = new List<string>();
    int startday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDay"].ToString());
    int endday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionEndDay"].ToString());
    int monthDiff = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDiff"].ToString());
    DateTime tmpstartdt = new DateTime(); // _year, _month + monthDiff, _dayStart
    DateTime tmpenddt = new DateTime(); // _year, _month, _dayEnd
    string stations;
    List<CODReturnShipmentModel> listCODRTN = null;

    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "COD Commission";
        DataRow dr = LCS.checkrights("003", "003", "006"); page_id = "003003006";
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
    protected void buttonscheck()
    {
        btnUpload.Enabled = false;
        //btnupdate.Enabled = false;
        //btndelete.Enabled = false;
        if (ModeUpdate.Value == "0")
        {
            if (StateHelper.Insert == "1")
            {
                btnUpload.Enabled = true;
            }

        }
        //else
        //{
        //    btnupdate.Enabled = true;
        //    btndelete.Enabled = true;
        //}
    }

    protected void getZone()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, string.Format(@"SELECT CODE, FullName  FROM `hr_regionalzones` WHERE CODE IN (SELECT `RZoneCode` FROM `hr_city` WHERE CODE IN  ({0}))", StateHelper.usercities));
            DataRow row = dt.NewRow();
            row[1] = "Please Select";
            row[0] = "00";
            dt.Rows.InsertAt(row, 0);
            ddlZone.DataTextField = "FullName";
            ddlZone.DataValueField = "CODE";
            ddlZone.DataSource = dt;
            ddlZone.DataBind();
            getCity();
        }
    }

    protected void getCity()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city c
                        INNER JOIN `lcs_user_location` ul ON ul.`city_code`=c.`Code`
                       where `RZoneCode`  =  {0} AND ul.`userid` = '{1}' ;", ddlZone.SelectedValue, StateHelper.userid));
            DataRow row = dt.NewRow();
            row[1] = "Please Select";
            row[0] = "00";
            dt.Rows.InsertAt(row, 0);
            ddlcity.DataTextField = "FullName";
            ddlcity.DataValueField = "Code";
            ddlcity.DataSource = dt;
            ddlcity.DataBind();
        }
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

                    StateHelper.SignatureFilePath = null;
                    LCS.BindYearDropDown(ddlYear);
                    LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
                    //  bindCombo(ddlcity);
                    buttonscheck();
                    getZone();

                }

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
        else
        {
            string redirectPath = LCS.GetRedirectUrl("~/login.aspx", Request);
            Session.Abandon();
            Response.Redirect(redirectPath, true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }


    //protected void imgUploadSignature_UploadComplete(object sender, AjaxControlToolkit.AjaxFileUploadEventArgs e)
    //{

    //    try
    //    {
    //        StateHelper.SignatureFilePath = Server.MapPath("ExcelFiles\\" + e.FileName);
    //        if (!Directory.Exists(Server.MapPath(@"ExcelFiles")))
    //        {
    //            Directory.CreateDirectory(Server.MapPath(@"ExcelFiles"));
    //        }

    //        if (!Path.GetExtension(StateHelper.SignatureFilePath).Equals(".xlsx", StringComparison.InvariantCultureIgnoreCase) && !Path.GetExtension(StateHelper.SignatureFilePath).Equals(".xls", StringComparison.InvariantCultureIgnoreCase))
    //        {
    //            File.Delete(StateHelper.SignatureFilePath);
    //            StateHelper.SignatureFilePath = null;
    //            throw new ArgumentException("File should have .xlsx Or .xls extension.");
    //        }
    //        if (e.FileSize > (10000000))
    //        {
    //            File.Delete(StateHelper.SignatureFilePath);
    //            StateHelper.SignatureFilePath = null;

    //            ScriptManager.RegisterStartupScript(this, this.GetType(), "Wolla", "alert('File Size should be less than 10 MB.');", true);
    //        }

    //        if (File.Exists(StateHelper.SignatureFilePath))
    //        {
    //            File.Delete(StateHelper.SignatureFilePath);
    //        }
    //        imgUploadSignature.SaveAs(StateHelper.SignatureFilePath);




    //    }
    //    catch (ArgumentException ex)
    //    {

    //        message(ex.Message, true);
    //    }
    //    catch (MySqlException ex)
    //    {
    //        ErrorLogger.LogError(ex);
    //        message("Database Error", true);

    //    }
    //    catch (Exception ex)
    //    {
    //        ErrorLogger.LogError(ex);
    //        message("Unknown Error", true);
    //    }

    //}

    //    private async Task<int> MasterDetailEntry(DataSet ds, MySqlConnection con)
    //    {
    //        int result = 0;
    //        var trans = con.BeginTransactionAsync().Result;
    //        List<CODModel> listCOD = new List<CODModel>();
    //        listCOD = (from DataRow dr in ds.Tables["hr_codcommission"].Rows
    //                   select new CODModel()
    //                   {
    //                       Year = Convert.ToInt32(dr["year"]),
    //                       Month = Convert.ToInt32(dr["month"]),
    //                       CourierID = dr["Cour_id"].ToString(),
    //                       City = dr["City"].ToString(),
    //                       CommAmt = Convert.ToDecimal(dr["Commission"]),
    //                       CreatedDate = DateTime.Now,
    //                   }).ToList();
    //        string query = string.Empty;


    //        query = string.Format(@"
    //  INSERT INTO `lcs_hr`.`hr_codcommission`


    //VALUES(@year, @month,@Cour_id,@city,@Comm,@createdDate)"
    //);
    //        result = await con.ExecuteAsync(query, listCOD.Select(x => new
    //        {
    //            @year = x.Year,
    //            @month = x.Month,
    //            @Cour_id =x.CourierID,
    //            @city =x.City,
    //            @Comm=x.CommAmt,
    //            @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),


    //        }), transaction: trans, commandTimeout: int.MaxValue);





    //       /* List<string> csvFiles = new List<string>();
    //        int result = 1;
    //        try
    //        {

    //            foreach (DataTable _dataTable in ds.Tables)
    //            {


    //                string csvFileName = _dataTable.ConvertDtToCsv();
    //                csvFiles.Add(csvFileName);
    //                MySqlBulkLoader bcp1 = new MySqlBulkLoader(con);
    //                bcp1.TableName = _dataTable.TableName;
    //                bcp1.FieldTerminator = "\t";
    //                bcp1.LineTerminator = "\n";
    //                bcp1.FileName = csvFileName;
    //                bcp1.NumberOfLinesToSkip = 0;
    //                result = bcp1.Load();
    //            }
    //        }
    //        catch(MySqlException exx)
    //        {
    //            throw;
    //        }
    //        finally
    //        {

    //            try
    //            {
    //                foreach (string fileName in csvFiles)
    //                {
    //                    File.Delete(fileName);
    //                }
    //            }
    //            catch
    //            {

    //            }


    //        }*/
    //        return result;

    //    }
    //private void DeleteRecords(MySqlConnection con)
    //{
    //    string query = @"delete from hr_codcommission where month=@month and year=@year and city=@city";
    //    DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", _month), new MySqlParameter("@year", _year), new MySqlParameter("@city", ddlcity.SelectedItem.Text.Trim()));
    //}
    //protected void btnsave_Click(object sender, EventArgs e)
    //{
    //    MySqlTransaction _transaction = null;
    //    try
    //    {
    //        int result = 0;
    //        DateTime curdate = new DateTime();
    //        _year=int.Parse(ddlYear.SelectedValue);
    //        _month = int.Parse(ddlMonth.SelectedValue);
    //        DateTime CreatedDate = DateTime.Now;
    //        if (StateHelper.SignatureFilePath != null)
    //        {
    //            using (var con = DAL.GetConnection())
    //            {
    //                ValidatePage(con);                    
    //                _transaction = con.BeginTransaction();
    //                var excelDataSet = DAL.GetDataTableFromExcel(StateHelper.SignatureFilePath);
    //                DAL.RemoveEmptyRow(excelDataSet);
    //                foreach (DataRow dr in excelDataSet.Tables[0].Rows)
    //                {
    //                    curdate = Convert.ToDateTime(dr["DeliveryDate"]);

    //                    if (!dr["Destination"].ToString().Trim().Equals(ddlcity.SelectedItem.Text.Trim(), StringComparison.InvariantCultureIgnoreCase))
    //                    {
    //                        throw new ArgumentException("City Not Matched");
    //                    }
    //                    if (curdate.Year != _year)
    //                    {
    //                        throw new ArgumentException("Year is Changed");
    //                    }
    //                    if (curdate.Month != _month && curdate.Month != (_month - 1))
    //                    {
    //                        throw new ArgumentException("Month is Changed");
    //                    }


    //                }

    //                DataTable data = LCS.GetDataTableSchema(con, "hr_codcommission").Tables[0];
    //                var list_userid = excelDataSet.Tables[0].AsEnumerable()
    //                            .GroupBy(a => a[1])
    //                            .Select(a => new { courierID = a.Key, City = a.FirstOrDefault()["Destination"], comission = a.Sum(b => Convert.ToDecimal(b["Commission"] ?? 0)) });

    //                if (list_userid != null)
    //                {
    //                    if (list_userid.Count() > 0)
    //                    {
    //                        foreach (var item in list_userid)
    //                        {
    //                            DataRow dr = data.NewRow();
    //                            dr["year"] = _year;
    //                            dr["month"] = _month;
    //                            try
    //                            {
    //                                dr["Cour_id"] = string.Format("{0:00000}", Convert.ToInt32(item.courierID));
    //                            }
    //                            catch (Exception)
    //                            {

    //                                throw new ArgumentException("Invalid Courier ID");
    //                            }
    //                            dr["City"] = item.City;
    //                            dr["Commission"] = item.comission;
    //                            dr["CreatedDate"] = CreatedDate;
    //                            data.Rows.Add(dr);
    //                        }
    //                        excelDataSet.Tables.RemoveAt(0);
    //                        excelDataSet.Tables.Add(data.Copy());

    //                    }
    //                    }
    //                }

    //                if (excelDataSet.Tables[0] != null)
    //                {
    //                    if (excelDataSet.Tables[0].Rows.Count > 0)
    //                    {
    //                        DAL.RemoveEmptyRow(excelDataSet);
    //                        DeleteRecords(con);
    //                        DAL.ValidateDataSource(excelDataSet, con);
    //                        result = MasterDetailEntry(excelDataSet, con).Result;

    //                    }
    //                }

    //                if (result == 0)
    //                {
    //                    throw new ArgumentException("No Record(s) inserted");

    //                }
    //                _transaction.Commit();
    //                message(result + " Record(s) inserted.", false);

    //            }

    //        }
    //        else
    //        {
    //            throw new ArgumentException("No file uploaded yet.");
    //        }
    //    }
    //    catch (ArgumentException ex)
    //    {

    //        try
    //        {
    //            if (_transaction != null)
    //                if(_transaction.Connection!=null)
    //                    if(_transaction.Connection.State == ConnectionState.Open)
    //                _transaction.Rollback();
    //        }
    //        catch (Exception exx)
    //        {
    //            ErrorLogger.LogError(exx);
    //        }

    //        message(ex.Message, true);
    //    }
    //    catch (MySqlException ex)
    //    {
    //        try
    //        {
    //            if (_transaction != null)
    //                if(_transaction.Connection!=null)
    //                    if(_transaction.Connection.State == ConnectionState.Open)
    //                _transaction.Rollback();
    //        }
    //        catch (Exception exx)
    //        {
    //            ErrorLogger.LogError(exx);
    //        }
    //        ErrorLogger.LogError(ex);
    //        message("Database Error", true);

    //    }
    //    catch (Exception ex)
    //    {
    //        try
    //        {
    //            if (_transaction != null)
    //                if(_transaction.Connection!=null)
    //                    if(_transaction.Connection.State == ConnectionState.Open)
    //                _transaction.Rollback();
    //        }
    //        catch (Exception exx)
    //        {
    //            ErrorLogger.LogError(exx);
    //        }
    //        ErrorLogger.LogError(ex);
    //        message("Unknown Error", true);

    //    }
    //    finally
    //    {
    //        if (StateHelper.SignatureFilePath != null)
    //        {
    //            if (File.Exists(StateHelper.SignatureFilePath))
    //            {
    //                File.Delete(StateHelper.SignatureFilePath);
    //            }
    //            StateHelper.SignatureFilePath = null;
    //        }
    //    }
    //}

    protected void btnsave_Click(object sender, EventArgs e)
    {
        _year = int.Parse(ddlYear.SelectedValue);
        _month = int.Parse(ddlMonth.SelectedValue);
        DateTime CreatedDate = DateTime.Now;
        //change here
        tmpstartdt = new DateTime(_year, _month, startday).AddMonths(monthDiff);
        tmpenddt = new DateTime(_year, _month, endday);

        //todate = new DateTime(_year,_month,1); //change here
        todate = tmpenddt;
        //Code for New Month Order
        //fromdate = new DateTime(_year, _month, DateTime.DaysInMonth(_year, _month)); //change here
        fromdate = tmpstartdt;


        try
        {
            List<CODModel> listCOD = null;
            //  List<CODReturnShipmentModel> listCODRTN = null;
            List<CodAllCnModel> CNList = null;
            using (var con = DAL.GetConnection())
            {
                /*ValidatePage(con);
                if (LCS.Checkprocessesstatus(ddlcity.SelectedValue, ddlYear.SelectedValue, ddlMonth.SelectedValue))
                {
                    throw new ArgumentException("Commission Process is closed.");
                }
                */
                // Code for NEW MONTH ORDER
                //change here
                //DateTime salarydate = new DateTime(_year,_month,DateTime.DaysInMonth(_year,_month));
                DateTime salarydate = new DateTime(_year, _month, endday);
                DateTime currentdate = DateTime.Now;
                // stations = LCS.GetStationIDs(con, ddlcity.SelectedValue);
                if (!(salarydate <= currentdate))
                {
                    throw new ArgumentException("Process Can not run on current working Month");
                }


                // int resultCredit = 0;

                var rs = con.QueryAsync<string>(@"SELECT DISTINCT `BStationId` FROM lcs_hr.`hr_locationmapping` lm 
WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @citycode)) AND BStationId IS NOT NULL; ", new { @citycode = ddlcity.SelectedValue.ToString() }, commandTimeout: int.MaxValue).Result;


                foreach (var item in rs.ToList())
                {
                    stationsIDS.Add(item);
                }
                if (stationsIDS.Count == 0)
                {
                    throw new ArgumentException("Station ID is not define for the selected city");
                }

                CNList = Process_Cod_All_Cn().Result;
                listCOD = ProcessRecords().Result;
                //listCODRTN = Process_Return_Records().Result;



            }

            using (var con = DAL.GetConnection())
            {
                int result = 1;
                result = DataEntry(listCOD, CNList, con).Result;

                if (result > 0)
                {
                    int totalRowsAffected = DataEntryInCODCommAfterProcess(con).Result;
                    message(totalRowsAffected + " Record(s) inserted.", false);
                }
                else
                {
                    message("No record found for cod commission", true);
                }

            }
        }
        catch (ArgumentException ex)
        {

            message(ex.Message, true);
        }
        catch (MySqlException ex)
        {

            message(ex.Message, true);

        }
        catch (Exception ex)
        {

            ErrorLogger.LogError(ex);
            message(ex.Message, true);

        }
    }

    private void ValidatePage(MySqlConnection con)
    {
        if (LCS.IsProcessesClosed(con, _year, _month, ddlcity.SelectedValue.Trim()))
        {
            throw new ArgumentException("You cannot upload data for the selected month. All processes for selected month have been locked!");
        }
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();

    }
    public void bindCombo(DropDownList ddl)
    {
        ddl.Items.Clear();
        DataTable dt = null;
        if (ddl.ID == ddlcity.ID)
        {
            dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, "SELECT CODE, FullName FROM hr_city  ");
        }
        if (dt == null)
        {
            dt = new DataTable();
            dt.Columns.Add("col1");
            dt.Columns.Add("col2");
        }
        if (dt.Rows.Count != 0)
        {
            dt.DefaultView.Sort = dt.Columns[1].ToString() + " asc";
        }
        DataRow row = dt.NewRow();
        row[1] = "<- Please Select ->";
        row[0] = "00";
        dt.Rows.InsertAt(row, 0);

        ddl.DataSource = dt;
        ddl.DataTextField = dt.Columns[1].ToString();
        ddl.DataValueField = dt.Columns[0].ToString();
        ddl.DataBind();
    }
    protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (int.Parse(ddlYear.SelectedValue.Trim()) < StateHelper.workingdate.Year)
        {
            LCS.BindMonthDropDown(ddlMonth);
        }
        else
        {
            LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        }
    }

    private async Task<List<CODModel>> ProcessRecords()
    {
        string GetDataquery = string.Empty;
        GetDataquery = $@"
  
WITH arrival(CN_NUMBER,COURIER_ID,ARVL_DEST,COUR_DATE,Cour_Time,DELIVERY_DATE,DELIVERY_TIME,PCS,WEIGHT,REASON,RECEIVER_NAME,BH_REMARKS,cnic_no,CN_TYPE,STATUS,arvl_date,arvl_time,shart_CN)
AS (SELECT CN_NUMBER,COURIER_ID,ARVL_DEST,COUR_DATE,Cour_Time,DELIVERY_DATE,DELIVERY_TIME,PCS,WEIGHT,REASON,RECEIVER_NAME,BH_REMARKS,cnic_no,CN_TYPE,STATUS,arvl_date,arvl_time,shart_CN FROM lcs_db.arival 
WHERE ARVL_DEST IN @cityID
AND COUR_DATE BETWEEN @fromdate AND @todate
)

SELECT xb1.*
,IF(IsPrepaid1 = 'YES' OR IsPrepaid2 = 'YES',DATEDIFF(DATE(xb1.Delivery_date),DATE(xb1.COUR_DATE)),DATEDIFF(DATE(xb1.cr_entry_date),DATE(xb1.Delivery_date)) )   AS DateDif
FROM (
SELECT DISTINCT
a.CN_NUMBER,
a.COURIER_ID,
a.ARVL_DEST,
a.COUR_DATE AS COUR_DATE,
a.DELIVERY_DATE AS DELIVERY_DATE,
a.DELIVERY_TIME,
a.PCS,
a.WEIGHT,
a.REASON,
a.RECEIVER_NAME,
a.BH_REMARKS,
a.cnic_no,
a.CN_TYPE,
a.STATUS,
cr.amount AS cr_Amt,
cr.entry_date AS cr_entry_date,
cr.depositslip AS cr_depositslip,
cr.Mode AS cr_Mode,
IF(cd.cn_number IS NULL,'NO','YES') AS IsPrepaid1,
IF(oc.cn_number IS NULL,'NO','YES') AS IsPrepaid2
FROM arrival a
INNER JOIN lcs_db.cod_ranges b ON a.SHART_CN BETWEEN b.start_range AND b.end_range
LEFT JOIN cod_payment_receive.cod_receive cr ON a.CN_NUMBER=cr.cn_number  
LEFT JOIN lcs_db.cod_download cd ON a.CN_NUMBER=cd.cn_number  AND cd.collect_amount = 0
LEFT JOIN lcs_db.oms_cod_download oc ON oc.cn_number = a.CN_NUMBER  AND oc.collect_amount = 0


INNER JOIN 
(
SELECT DISTINCT
a.CN_NUMBER,
MAX(CONCAT (a.COUR_DATE,' ',a.Cour_Time)) maxdate
FROM arrival a
INNER JOIN lcs_db.cod_ranges b ON a.SHART_CN BETWEEN b.start_range AND b.end_range
LEFT JOIN cod_payment_receive.cod_receive cr ON a.CN_NUMBER = cr.cn_number  
LEFT JOIN lcs_db.cod_download cd ON a.CN_NUMBER = cd.cn_number  AND cd.collect_amount = 0 
-- AND cd.client_id NOT IN (560251,545237, 558932, 101103,100880,101101,101102)
LEFT JOIN lcs_db.oms_cod_download oc ON oc.cn_number = a.CN_NUMBER  AND oc.collect_amount = 0
WHERE
a.ARVL_DEST IN @cityID
AND a.COUR_DATE BETWEEN @fromdate AND @todate
AND a.STATUS IN ('DV')
GROUP BY a.CN_NUMBER
) t ON t.CN_NUMBER = a.CN_NUMBER AND CONCAT(a.COUR_DATE,' ',a.Cour_Time)= t.maxdate


WHERE
a.ARVL_DEST IN @cityID
AND a.COUR_DATE BETWEEN @fromdate AND @todate
AND a.STATUS IN('DV')
-- 204-10-29 exclude client
-- AND cd.client_id NOT IN (560251,545237, 558932, 101103,100880,101101,101102)
GROUP BY a.CN_NUMBER) AS xb1

UNION ALL

SELECT ud.CN_NUMBER
,ud.COURIER_ID
,ud.ARVL_DEST
,ud.COUR_DATE
,ud.DELIVERY_DATE
,ud.DELIVERY_TIME
,ud.PCS
,ud.WEIGHT
,ud.REASON
,ud.RECEIVER_NAME
,ud.BH_REMARKS
,ud.cnic_no
,ud.CN_TYPE
,ud.STATUS
,NULL
,NULL
,NULL
,NULL
,NULL
,NULL
,NULL
,NULL
FROM arrival ud
INNER JOIN lcs_db.cod_ranges b1 ON ud.SHART_CN BETWEEN b1.start_range AND b1.end_range
LEFT JOIN(
SELECT cn_number, arvl_date, arvl_time FROM arrival  WHERE  STATUS IN(
'DV', 'DS', 'AR', 'AT', 'CB', 'DL', 'IT', 'LD'
, 'PN', 'OD', 'RN', 'RT', 'RS', 'SR', 'BI', 'BL', 'NR'
, 'PB', 'RC', 'DP', 'RF', 'DT', 'DR', 'DW'
)
GROUP BY cn_number)   AS b   USING(cn_number)
WHERE b.cn_number IS NULL; ";

        using (var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["Central_OPS"].ConnectionString))
        {
            await con.OpenAsync();
            // List<CODModel> objCODComm1 = (List<CODModel>)(await con.QueryAsync<OLECommissionList>(query, new { @fromDate = fromdate.ToString("yyyy-MM-dd"), @toDate = todate.ToString("yyyy-MM-dd"), @cityID = stationsIDS, @hrcity = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue));
            var objCODComm = await con.QueryAsync<CODModel>(GetDataquery, new { @todate = todate, @fromdate = fromdate, @cityID = stationsIDS }, commandTimeout: int.MaxValue);
            await con.CloseAsync();

            List<CODModel> objCODComm_New = objCODComm.GroupBy(x => new { x.CN_NUMBER }).Select(y => y.First()).ToList();
            List<string> listCNsWithoutEntryDate = objCODComm_New.Where(x => x.cr_entry_date == null && x.STATUS == "DV").Select(x => x.CN_NUMBER.Remove(0, 2)).ToList();
            List<CODCashDepositeDateModel> CNWithDepositeDates = await AssignCashDepositeDate(listCNsWithoutEntryDate);

            foreach (var items in objCODComm_New.Where(w => w.cr_entry_date == null))
            {
                var cndetail = CNWithDepositeDates.Where(x => x.cn_short == items.CN_NUMBER.Remove(0, 2)).FirstOrDefault();
                if (cndetail != null)
                {
                    try
                    {
                        // List of possible date formats
                        string[] possibleFormats = { "yyyy-MM-dd", "dd-MM-yyyy", "MM/dd/yyyy", "dd/MM/yyyy", "d/MM/yyyy", "M/dd/yyyy" };

                        // Initialize the DateTime variable
                        DateTime parsedDate;

                        // Try to parse the date using the array of possible formats
                        bool isValidDate = DateTime.TryParseExact(
                            cndetail.date_credit,
                            possibleFormats,
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out parsedDate
                        );

                        if (isValidDate)
                        {
                            // Convert the parsed date to yyyy-MM-dd format and update the cndetail.date_credit field
                            cndetail.date_credit = parsedDate.ToString("yyyy-MM-dd");

                            // Set the parsed date to cr_entry_date
                            items.cr_entry_date = parsedDate;

                            items.cr_depositslip = cndetail.deposit_slip_no;
                            items.cr_Amt = cndetail.amount;
                            items.cr_Mode = "B";
                        }
                        else
                        {
                            throw new FormatException("Invalid date format for cndetail.date_credit.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        // throw;
                    }

                }

            }


            return objCODComm_New;
        }


    }

    private async Task<List<CodAllCnModel>> Process_Cod_All_Cn()
    {
        string query = string.Empty;
        //        query = $@"
        //SELECT 
        //cn.cn_number AS CN_Number,
        //cn.arvl_dest AS Arivl_Dest,
        //cn.courier_id AS Cour_id,
        //cn.maxdate AS Activity_Date,
        //cn.STATUS AS STATUS,
        //oc.company_id AS Company_Id,
        //oc.order_id AS Order_Id,
        //oc.client_id AS Client_Id
        //FROM
        //(
        //SELECT 
        //xb.cn_number,xb.arvl_dest,xb.courier_id, xb.STATUS
        //,MAX(xb.maxdate) AS maxdate
        //FROM
        //(SELECT  a.cn_number,a.arvl_dest,a.cour_date,a.courier_id,a.ACTIVITY_DATE,a.Activity_time,a.STATUS

        // , MAX(TIMESTAMP(activity_date, activity_time))AS maxdate 
        //      FROM lcs_db.arival a
        // INNER JOIN lcs_db.cod_ranges b ON a.SHART_CN BETWEEN b.start_range AND b.end_range
        // WHERE a.ARVL_DEST IN @stationIds 
        // AND a.COUR_DATE BETWEEN  @fromdate AND @todate
        // GROUP BY a.cn_number,a.courier_id, a.STATUS 
        // ORDER BY maxdate DESC
        //) AS xb GROUP BY xb.cn_number,xb.courier_id ) AS cn
        //LEFT JOIN lcs_db.cod_download oc ON oc.cn_number = cn.cn_number ;";
        query = $@"SELECT 
cn.cn_number AS CN_Number,
cn.arvl_dest AS Arivl_Dest,
cn.courier_id AS Cour_id,
DATE_FORMAT(cn.cour_date,'%Y-%m-%d') AS Cour_Date,
cn.Cour_Time AS  Cour_Time,
cn.maxdate AS Activity_Date,
cn.STATUS AS STATUS,
oc.company_id AS Company_Id,
oc.order_id AS Order_Id,
oc.client_id AS Client_Id,
cn.BH_REMARKS
FROM
(
SELECT 
xb.cn_number,xb.arvl_dest,xb.courier_id,xb.cour_date,xb.Cour_Time, xb.STATUS
,MAX(xb.maxdate) AS maxdate,xb.BH_REMARKS
FROM
(SELECT  a.cn_number,a.arvl_dest,a.cour_date,a.Cour_Time,a.courier_id,a.ACTIVITY_DATE,a.Activity_time,a.STATUS,a.BH_REMARKS
 , MAX(TIMESTAMP(activity_date, activity_time)) AS maxdate
      FROM lcs_db.arival a
INNER JOIN lcs_db.cod_ranges b ON a.SHART_CN BETWEEN b.start_range AND b.end_range
WHERE a.ARVL_DEST IN @stationIds
AND a.COUR_DATE BETWEEN  @fromdate AND @todate
AND a.STATUS  NOT IN ('DS','DW','DR','IT','DL') AND a.`BH_REMARKS` NOT IN ( 'RT','RV','RW','RS')
GROUP BY a.cn_number,a.courier_id, a.STATUS 
 ORDER BY maxdate DESC
) AS xb GROUP BY xb.cn_number,xb.courier_id ) AS cn
LEFT JOIN lcs_db.cod_download oc ON oc.cn_number = cn.cn_number -- and oc.client_id NOT IN (560251,545237, 558932, 101103,100880,101101,101102,102419,545238,554908,049676,567515,021298,021314,090883,229699)

WHERE 
-- 204-10-29 exclude client
oc.client_id NOT IN (560251,545237, 558932, 101103,100880,101101,101102,102419,545238,554908,049676,567515,021298,021314,090883,229699)
; ";
        using (var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["Central_OPS"].ConnectionString))
        {
            await con.OpenAsync();
            //  var objCODCN = await con.QueryAsync<CodAllCnModel>(query, new { @todate = todate, @fromdate = fromdate, @stationIds = stationsIDS }, commandTimeout: int.MaxValue);
            var objCODCN = await con.QueryAsync<CodAllCnModel>(query, new { @todate = todate, @fromdate = fromdate, @stationIds = stationsIDS }, commandTimeout: 1200);
            await con.CloseAsync();
            return objCODCN.ToList();
        }

    }



    //    private async Task<List<CODReturnShipmentModel>> Process_Return_Records()
    //    {
    //        string RNquery = string.Empty;
    //        RNquery = $@"
    //SELECT tbl.Arivl_Dest AS ARVL_DEST, tbl.Cour_id AS COURIER_ID
    //,SUM(IF(tbl.STATUS ='PN',1,0)) AS PN
    //,SUM(IF(tbl.STATUS ='RN',1,0)) AS RN
    //,SUM(IF(tbl.STATUS ='NR',1,0)) AS NR
    //,SUM(IF(tbl.STATUS ='IT',1,0)) AS IT
    //,SUM(IF(tbl.STATUS ='DW',1,0)) AS DW
    //,SUM(IF(tbl.STATUS ='DR',1,0)) AS DR
    //,SUM(IF(tbl.STATUS ='DS',1,0)) AS DS
    //,SUM(IF(tbl.STATUS ='AC',1,0)) AS AC
    //,SUM(IF(tbl.STATUS ='DV',1,0)) AS DV
    //FROM 
    //lcs_hr.hr_all_cod_consignment AS tbl
    //WHERE tbl.Arivl_Dest IN @stationIds
    //AND  tbl.year=@year AND tbl.month=@month and tbl.STATUS <> 'X'  and tbl.Remarks is null
    //GROUP BY  tbl.Cour_id; ";

    //        using (var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString))
    //        {
    //            await con.OpenAsync();
    //            // List<CODModel> objCODComm1 = (List<CODModel>)(await con.QueryAsync<OLECommissionList>(query, new { @fromDate = fromdate.ToString("yyyy-MM-dd"), @toDate = todate.ToString("yyyy-MM-dd"), @cityID = stationsIDS, @hrcity = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue));
    //            var objRNCOD = await con.QueryAsync<CODReturnShipmentModel>(RNquery, new { @year = _year, @month = _month, @stationIds = stationsIDS }, commandTimeout: int.MaxValue);
    //            await con.CloseAsync();
    //            return objRNCOD.ToList();
    //        }


    //    }


    private async Task<List<CODReturnShipmentModel>> Process_Return_Records()
    {
        string RNquery = @"
    SELECT tbl.Arivl_Dest AS ARVL_DEST, tbl.Cour_id AS COURIER_ID
    ,SUM(IF(tbl.STATUS = 'PN', 1, 0)) AS PN
    ,SUM(IF(tbl.STATUS = 'RN', 1, 0)) AS RN
    ,SUM(IF(tbl.STATUS = 'NR', 1, 0)) AS NR
    ,SUM(IF(tbl.STATUS = 'IT', 1, 0)) AS IT
    ,SUM(IF(tbl.STATUS = 'DW', 1, 0)) AS DW
    ,SUM(IF(tbl.STATUS = 'DR', 1, 0)) AS DR
    ,SUM(IF(tbl.STATUS = 'DS', 1, 0)) AS DS
    ,SUM(IF(tbl.STATUS = 'AC', 1, 0)) AS AC
    ,SUM(IF(tbl.STATUS = 'DV', 1, 0)) AS DV
    FROM lcs_hr.hr_all_cod_consignment AS tbl
    WHERE tbl.Arivl_Dest IN @stationIds
    AND tbl.year = @year AND tbl.month = @month 
    AND tbl.STATUS <> 'X' AND tbl.Remarks IS NULL
    GROUP BY tbl.Cour_id;";

        var resultList = new List<CODReturnShipmentModel>();

        // Adjust batch size based on performance testing
        var batchSize = 1000;
        for (int i = 0; i < stationsIDS.Count; i += batchSize)
        {
            var batchStationIds = stationsIDS.Skip(i).Take(batchSize).ToList();

            using (var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString))
            {
                await con.OpenAsync();

                var batchResult = await con.QueryAsync<CODReturnShipmentModel>(
                    RNquery,
                    new { @year = _year, @month = _month, @stationIds = batchStationIds },
                    commandTimeout: int.MaxValue);

                resultList.AddRange(batchResult);

                await con.CloseAsync();
            }
        }

        return resultList;
    }



    private async Task<List<CODCashDepositeDateModel>> AssignCashDepositeDate1(List<string> listCNs)
    {
        string CODWithDatequery = string.Empty;
        string CODWithDatequeryNew = string.Empty;

        CODWithDatequery = $@"
        SELECT b.cn_short,b.deposit_slip_no,b.amount,b.date_credit,b.payment_mode
        FROM tbl_lcs_bank_transaction  b WHERE b.cn_short IN @CNs";

        CODWithDatequeryNew = $@"SELECT b.cn_short,b.deposit_slip_no,b.amount,b.date_credit,b.payment_mode
        FROM ecom_bank_transaction_detail_01_31  b WHERE b.cn_short IN @CNs;";

        //        CODWithDatequeryNew = $@"
        //SELECT b.cn_short,b.deposit_slip_no,b.amount,b.date_credit,b.payment_mode
        // FROM ecom_bank_transaction_detail_01_31  b WHERE b.cn_short IN @CNs; ";

        using (var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["Amazon"].ConnectionString))
        {
            await con.OpenAsync();
            // List<CODModel> objCODComm1 = (List<CODModel>)(await con.QueryAsync<OLECommissionList>(query, new { @fromDate = fromdate.ToString("yyyy-MM-dd"), @toDate = todate.ToString("yyyy-MM-dd"), @cityID = stationsIDS, @hrcity = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue));

            // below query comment
            var objCODWithDate = await con.QueryAsync<CODCashDepositeDateModel>(CODWithDatequery, new { @CNs = listCNs }, commandTimeout: int.MaxValue);



            await con.CloseAsync();
            return objCODWithDate.ToList();
        }
    }


    private async Task<List<CODCashDepositeDateModel>> AssignCashDepositeDate(List<string> listCNs)
    {
        string CODWithDatequeryNew = @"
    SELECT b.cn_short, b.deposit_slip_no, b.amount, b.date_credit, b.payment_mode
    FROM ecom_bank_transaction_detail_01_31 b WHERE b.cn_short IN @CNs;";

        List<CODCashDepositeDateModel> combinedList = new List<CODCashDepositeDateModel>();

        // Define chunk size
        const int chunkSize = 1000;

        // Using MySQL connection
        using (var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["Central_OPSNew"].ConnectionString))
        {
            await con.OpenAsync();

            for (int i = 0; i < listCNs.Count; i += chunkSize)
            {
                // Get the current chunk
                var currentChunk = listCNs.Skip(i).Take(chunkSize).ToList();

                // Execute query for the current chunk
                var objCODWithDate = await con.QueryAsync<CODCashDepositeDateModel>(CODWithDatequeryNew, new { CNs = currentChunk }, commandTimeout: int.MaxValue);

                combinedList.AddRange(objCODWithDate);
            }

            await con.CloseAsync();
        }

        return combinedList;
    }


    //private async Task<int> DataEntry(List<CODModel> dtCOD, List<CodAllCnModel> AllCNList, MySqlConnection con)
    //{
    //    int noOfRowsDeleted = 0;
    //    int batchSize = 500; // Adjust batch size based on your requirement and memory constraints
    //    var tasks = new List<Task>();

    //    using (var trans = await con.BeginTransactionAsync())
    //    {
    //        try
    //        {
    //            // Get the CN Numbers
    //            List<string> onlyCNS = dtCOD.Select(x => x.CN_NUMBER).ToList();

    //            // Deleting existing data in parallel
    //            await con.ExecuteAsync(@"DELETE FROM `lcs_hr`.hr_all_cod_consignment WHERE Arivl_Dest IN @city AND `year`=@year AND `month`=@month;
    //                                 DELETE FROM `lcs_hr`.`hr_cod_consignments` WHERE Arivl_Dest IN @city AND Cyear =  @year AND CMonth =  @month;
    //                                 DELETE FROM `lcs_hr`.`cod_returnshipments` WHERE Arvl_Dest IN @city AND `Year` =  @year AND `Month` =  @month;",
    //                new { @year = _year, @month = _month, @city = stationsIDS }, transaction: trans, commandTimeout: int.MaxValue);

    //            // Get existing CN numbers
    //            var existCNS = await con.QueryAsync<string>(@"SELECT CN_Number FROM `lcs_hr`.`hr_cod_consignments` WHERE CN_Number IN @ocn;",
    //                new { @ocn = onlyCNS }, transaction: trans, commandTimeout: int.MaxValue);

    //            dtCOD = dtCOD.Where(item => !existCNS.Contains(item.CN_NUMBER)).ToList();

    //            // Insert data in batches
    //            var dtCODBatches = BatchData(dtCOD, batchSize);
    //            foreach (var batch in dtCODBatches)
    //            {
    //                tasks.Add(con.ExecuteAsync(
    //                    @"INSERT INTO `lcs_hr`.`hr_cod_consignments` 
    //                    (year, month, cn, arivalDest, courierId, courierDate, deliveryDate, deliveryTime, NoOfPieces, weight, reason, receiver, BH_RMK, cnType, cnStatus, cr_Amount, cr_EntryDate, cr_DepositSlip, cr_Mode, dateDif, isPrepaid, createdDate, createdBy) 
    //                  VALUES 
    //                    (@year, @month, @cn, @arivalDest, @courierId, @courierDate, @deliveryDate, @deliveryTime, @NoOfPieces, @weight, @reason, @receiver, @BH_RMK, @cnType, @cnStatus, @cr_Amount, @cr_EntryDate, @cr_DepositSlip, @cr_Mode, @dateDif, @isPrepaid, @createdDate, @createdBy);",
    //                    batch.Select(x => new
    //                    {
    //                        @year = _year,
    //                        @month = _month,
    //                        @cn = x.CN_NUMBER,
    //                        @arivalDest = x.ARVL_DEST,
    //                        @courierId = x.COURIER_ID,
    //                        @courierDate = x.COUR_DATE.ToString("yyyy-MM-dd"),
    //                        @deliveryDate = x.DELIVERY_DATE.ToString("yyyy-MM-dd"),
    //                        @deliveryTime = x.DELIVERY_TIME,
    //                        @NoOfPieces = x.PCS,
    //                        @weight = x.WEIGHT,
    //                        @reason = x.REASON,
    //                        @receiver = x.RECEIVER_NAME,
    //                        @BH_RMK = x.BH_REMARKS,
    //                        @cnType = x.CN_TYPE,
    //                        @cnStatus = x.STATUS,
    //                        @cr_Amount = x.cr_Amt,
    //                        @cr_EntryDate = x.cr_entry_date,
    //                        @cr_DepositSlip = x.cr_depositslip,
    //                        @cr_Mode = x.cr_Mode,
    //                        @dateDif = x.DateDif,
    //                        @isPrepaid = (x.IsPrepaid1 == "YES" || x.IsPrepaid2 == "YES") ? true : false,
    //                        @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
    //                        @createdBy = StateHelper.userid
    //                    }), transaction: trans, commandTimeout: int.MaxValue)
    //                );
    //            }

    //            // Insert hr_all_cod_consignment in batches
    //            var allCNBatches = BatchData(AllCNList, batchSize);
    //            foreach (var batch in allCNBatches)
    //            {
    //                tasks.Add(con.ExecuteAsync(
    //                    @"INSERT INTO lcs_hr.hr_all_cod_consignment (CN_Number, Arivl_Dest, Cour_id, Cour_Date, Cour_Time, Activity_Date, STATUS, Company_Id, Order_Id, Client_Id, YEAR, MONTH, createdBy) 
    //                  VALUES (@CN_Number, @Arivl_Dest, @Cour_id, @Cour_Date, @Cour_Time, @Activity_Date, @STATUS, @Company_Id, @Order_Id, @Client_Id, @YEAR, @MONTH, @createdBy);",
    //                    batch.Select(x => new
    //                    {
    //                        @CN_Number = x.CN_Number,
    //                        @Arivl_Dest = x.Arivl_Dest,
    //                        @Cour_id = x.Cour_id,
    //                        @Cour_Date = x.Cour_Date,
    //                        @Cour_Time = x.Cour_Time,
    //                        @Activity_Date = x.Activity_Date,
    //                        @STATUS = x.STATUS,
    //                        @Company_Id = x.Company_Id,
    //                        @Order_Id = x.Order_Id,
    //                        @Client_Id = x.Client_Id,
    //                        @YEAR = _year,
    //                        @MONTH = _month,
    //                        @createdBy = StateHelper.userid
    //                    }), transaction: trans, commandTimeout: int.MaxValue)
    //                );
    //            }

    //            // Execute stored procedures in parallel
    //            tasks.Add(con.ExecuteAsync($@"CALL lcs_hr.SP_UpdateDuplicateDVStatus({ddlYear.SelectedValue}, {ddlMonth.SelectedValue}, '{string.Join(",", stationsIDS)}', '{fromdate.ToString("yyyy-MM-dd")}', '{todate.ToString("yyyy-MM-dd")}');",
    //                CommandType.StoredProcedure, transaction: trans, commandTimeout: int.MaxValue));

    //            tasks.Add(con.ExecuteAsync($@"CALL lcs_hr.UpdateCodCommissionRemarks('{fromdate.ToString("yyyy-MM-dd")}', '{todate.ToString("yyyy-MM-dd")}', '{string.Join(",", stationsIDS)}');",
    //                CommandType.StoredProcedure, transaction: trans, commandTimeout: int.MaxValue));

    //            // Wait for all tasks to complete
    //            await Task.WhenAll(tasks);
    //            trans.Commit();

    //            // Handle cod_returnshipments similarly in parallel
    //            using (var trans2 = await con.BeginTransactionAsync())
    //            {
    //                listCODRTN = await Process_Return_Records();

    //                var codRTNBatches = BatchData(listCODRTN, batchSize);
    //                tasks.Clear();
    //                foreach (var batch in codRTNBatches)
    //                {
    //                    tasks.Add(con.ExecuteAsync(
    //                        @"INSERT INTO `lcs_hr`.`cod_returnshipments` 
    //                      (year, month, arivalDest, courierId, ac, pn, rn, nr, it, dw, dr, ds, dv, rtPKT, createdBy, createdDate) 
    //                      VALUES 
    //                      (@year, @month, @arivalDest, @courierId, @ac, @pn, @rn, @nr, @it, @dw, @dr, @ds, @dv, @rtPKT, @createdBy, @createdDate);",
    //                        batch.Select(x => new
    //                        {
    //                            @year = _year,
    //                            @month = _month,
    //                            @arivalDest = x.Arvl_Dest,
    //                            @courierId = x.courier_id,
    //                            @ac = x.AC,
    //                            @pn = x.PN,
    //                            @rn = x.RN,
    //                            @nr = x.NR,
    //                            @it = 0,
    //                            @dw = 0,
    //                            @dr = 0,
    //                            @ds = 0,
    //                            @dv = x.DV,
    //                            @rtPKT = 0,
    //                            @createdBy = StateHelper.userid,
    //                            @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
    //                        }), transaction: trans2, commandTimeout: int.MaxValue)
    //                    );
    //                }

    //                // Wait for all tasks to complete
    //                await Task.WhenAll(tasks);
    //                trans2.Commit();
    //            }
    //        }
    //        catch (MySqlException ex)
    //        {
    //            trans.Rollback();
    //            ErrorLogger.LogError(ex);
    //            throw;
    //        }

    //        return noOfRowsDeleted;
    //    }
    //}

    //// Utility method for batching data
    //private List<List<T>> BatchData<T>(List<T> source, int batchSize)
    //{
    //    return source
    //        .Select((x, i) => new { Index = i, Value = x })
    //        .GroupBy(x => x.Index / batchSize)
    //        .Select(x => x.Select(v => v.Value).ToList())
    //        .ToList();
    //}

    //private async Task<int> DataEntry(List<CODModel> dtCOD, List<CodAllCnModel> AllCNList, MySqlConnection con)
    //{
    //    int noOfRowsDeleted = 0;
    //    int batchSize = 500; // Adjust batch size based on your requirement
    //    var tasks = new List<Task<int>>(); // Collect tasks that return int

    //    using (var trans = await con.BeginTransactionAsync())
    //    {
    //        try
    //        {
    //            // Get the CN Numbers
    //            List<string> onlyCNS = dtCOD.Select(x => x.CN_NUMBER).ToList();

    //            // Step 1: Perform batched deletion to avoid long running operations
    //            for (int i = 0; i < stationsIDS.Count; i += batchSize)
    //            {
    //                var batchStations = stationsIDS.Skip(i).Take(batchSize).ToList();

    //                // Deleting existing data in batches
    //                await con.ExecuteAsync(
    //                    @"DELETE FROM `lcs_hr`.hr_all_cod_consignment 
    //                  WHERE Arivl_Dest IN @city AND `year` = @year AND `month` = @month;
    //                  DELETE FROM `lcs_hr`.`hr_cod_consignments` 
    //                  WHERE Arivl_Dest IN @city AND Cyear = @year AND CMonth = @month;
    //                  DELETE FROM `lcs_hr`.`cod_returnshipments` 
    //                  WHERE Arvl_Dest IN @city AND `Year` = @year AND `Month` = @month;",
    //                    new { @year = _year, @month = _month, @city = batchStations },
    //                    transaction: trans,
    //                    commandTimeout: int.MaxValue
    //                );
    //            }

    //            // Step 2: Batch CN Number Query to avoid large 'IN' queries
    //            List<string> existCNS = new List<string>();

    //            for (int i = 0; i < onlyCNS.Count; i += batchSize)
    //            {
    //                var batchCNs = onlyCNS.Skip(i).Take(batchSize).ToList();

    //                var batchResult = await con.QueryAsync<string>(
    //                    @"SELECT CN_Number FROM `lcs_hr`.`hr_cod_consignments` WHERE CN_Number IN @ocn;",
    //                    new { @ocn = batchCNs },
    //                    transaction: trans,
    //                    commandTimeout: int.MaxValue
    //                );

    //                existCNS.AddRange(batchResult);
    //            }
    //            // 'existingCNs' now holds all the CN Numbers retrieved in batches

    //            dtCOD = dtCOD.Where(item => !existCNS.Contains(item.CN_NUMBER)).ToList();

    //            // Insert hr_cod_consignments in batches
    //            var dtCODBatches = BatchData(dtCOD, batchSize);
    //            foreach (var batch in dtCODBatches)
    //            {
    //                tasks.Add(con.ExecuteAsync(
    //                    @"INSERT INTO `lcs_hr`.`hr_cod_consignments` 
    //                (Cyear, CMonth, CN_Number, arivl_Dest, cour_Id, cour_Date, delivery_Date, delivery_Time, Peices, weight, reason, receiver_name, BH_Remarks, cn_Type, cn_Status, cr_Amount, cr_Entry_Date, cr_DepositSlip, cr_Mode, dateDif, isPrepaid, createdDate, createdBy) 
    //                VALUES 
    //                (@year, @month, @cn, @arivalDest, @courierId, @courierDate, @deliveryDate, @deliveryTime, @NoOfPieces, @weight, @reason, @receiver, @BH_RMK, @cnType, @cnStatus, @cr_Amount, @cr_EntryDate, @cr_DepositSlip, @cr_Mode, @dateDif, @isPrepaid, @createdDate, @createdBy);",
    //                    batch.Select(x => new
    //                    {
    //                        @year = _year,
    //                        @month = _month,
    //                        @cn = x.CN_NUMBER,
    //                        @arivalDest = x.ARVL_DEST,
    //                        @courierId = x.COURIER_ID,
    //                        @courierDate = x.COUR_DATE.ToString("yyyy-MM-dd"),
    //                        @deliveryDate = x.DELIVERY_DATE.ToString("yyyy-MM-dd"),
    //                        @deliveryTime = x.DELIVERY_TIME,
    //                        @NoOfPieces = x.PCS,
    //                        @weight = x.WEIGHT,
    //                        @reason = x.REASON,
    //                        @receiver = x.RECEIVER_NAME,
    //                        @BH_RMK = x.BH_REMARKS,
    //                        @cnType = x.CN_TYPE,
    //                        @cnStatus = x.STATUS,
    //                        @cr_Amount = x.cr_Amt,
    //                        @cr_EntryDate = x.cr_entry_date,
    //                        @cr_DepositSlip = x.cr_depositslip,
    //                        @cr_Mode = x.cr_Mode,
    //                        @dateDif = x.DateDif,
    //                        @isPrepaid = (x.IsPrepaid1 == "YES" || x.IsPrepaid2 == "YES"),
    //                        @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
    //                        @createdBy = StateHelper.userid
    //                    }),
    //                    transaction: trans,
    //                    commandTimeout: int.MaxValue
    //                ));
    //            }

    //            // Wait for all tasks to complete and sum the results
    //            var results = await Task.WhenAll(tasks);
    //            noOfRowsDeleted += results.Sum();

    //            // Clear tasks for the next batch operation
    //            tasks.Clear();

    //            // Insert hr_all_cod_consignment in batches
    //            var allCNBatches = BatchData(AllCNList, batchSize);
    //            foreach (var batch in allCNBatches)
    //            {
    //                tasks.Add(con.ExecuteAsync(
    //                    @"INSERT INTO lcs_hr.hr_all_cod_consignment 
    //                (CN_Number, Arivl_Dest, Cour_id, Cour_Date, Cour_Time, Activity_Date, STATUS, Company_Id, Order_Id, Client_Id, YEAR, MONTH, createdBy) 
    //                VALUES 
    //                (@CN_Number, @Arivl_Dest, @Cour_id, @Cour_Date, @Cour_Time, @Activity_Date, @STATUS, @Company_Id, @Order_Id, @Client_Id, @YEAR, @MONTH, @createdBy);",
    //                    batch.Select(x => new
    //                    {
    //                        @CN_Number = x.CN_Number,
    //                        @Arivl_Dest = x.Arivl_Dest,
    //                        @Cour_id = x.Cour_id,
    //                        @Cour_Date = x.Cour_Date,
    //                        @Cour_Time = x.Cour_Time,
    //                        @Activity_Date = x.Activity_Date,
    //                        @STATUS = x.STATUS,
    //                        @Company_Id = x.Company_Id,
    //                        @Order_Id = x.Order_Id,
    //                        @Client_Id = x.Client_Id,
    //                        @YEAR = _year,
    //                        @MONTH = _month,
    //                        @createdBy = StateHelper.userid
    //                    }),
    //                    transaction: trans,
    //                    commandTimeout: int.MaxValue
    //                ));
    //            }

    //            // Wait for all tasks to complete
    //            await Task.WhenAll(tasks);

    //            // Clear tasks for the next operation
    //            tasks.Clear();

    //            // Inline query for SP_UpdateDuplicateDVStatus
    //            string spUpdateDuplicateDVStatusQuery = $@"
    //        UPDATE hr_all_cod_consignment c 
    //        INNER JOIN cod_prepaid_commission p ON p.CN = c.CN_Number 
    //        AND p.CourierID = c.Cour_id 
    //        AND p.StationID = c.Arivl_Dest 
    //        AND p.Courier_Date = c.Cour_Date 
    //        AND p.Courier_Date BETWEEN '{fromdate:yyyy-MM-dd}' AND '{todate:yyyy-MM-dd}' 
    //        AND FIND_IN_SET(p.StationID, '{string.Join(",", stationsIDS)}')
    //        SET c.Remarks = 'Exclude From KPI'
    //        WHERE c.`MONTH` = {_month} AND c.`YEAR` = {_year};";

    //            tasks.Add(con.ExecuteAsync(spUpdateDuplicateDVStatusQuery, transaction: trans, commandTimeout: int.MaxValue));

    //            // Inline query for UpdateCodCommissionRemarks
    //            string updateCodCommissionRemarksQuery = $@"
    //        UPDATE hr_cod_consignments c 
    //        INNER JOIN cod_prepaid_commission p ON p.CN = c.CN_Number 
    //        AND p.CourierID = c.Cour_id 
    //        AND p.StationID = c.Arivl_Dest 
    //        AND p.Courier_Date = c.Cour_date 
    //        AND p.Courier_Date BETWEEN '{fromdate:yyyy-MM-dd}' AND '{todate:yyyy-MM-dd}' 
    //        AND FIND_IN_SET(p.StationID, '{string.Join(",", stationsIDS)}')
    //        SET c.Remarks = 'CN Commission Paid', p.IsMatch = TRUE, p.IncentiveProcessDate = NOW()
    //        WHERE FIND_IN_SET(c.Arivl_Dest, '{string.Join(",", stationsIDS)}') 
    //        AND c.Cour_date BETWEEN '{fromdate:yyyy-MM-dd}' AND '{todate:yyyy-MM-dd}';";

    //            tasks.Add(con.ExecuteAsync(updateCodCommissionRemarksQuery, transaction: trans, commandTimeout: int.MaxValue));

    //            // Wait for all tasks to complete
    //            await Task.WhenAll(tasks);

    //            // Commit the transaction
    //            trans.Commit();

    //            // Handle cod_returnshipments similarly
    //            using (var trans2 = await con.BeginTransactionAsync())
    //            {
    //                var listCODRTN = await Process_Return_Records();
    //                var codRTNBatches = BatchData(listCODRTN, batchSize);

    //                tasks.Clear();

    //                foreach (var batch in codRTNBatches)
    //                {
    //                    tasks.Add(con.ExecuteAsync(
    //                        @"INSERT INTO `lcs_hr`.`cod_returnshipments` 
    //                    (year, month, arvl_Dest, courierId, ac, pn, rn, nr, it, dw, dr, ds, dv, rt_Packet, createdBy, createdDate) 
    //                    VALUES 
    //                    (@year, @month, @arivalDest, @courierId, @ac, @pn, @rn, @nr, @it, @dw, @dr, @ds, @dv, @rtPKT, @createdBy, @createdDate);",
    //                        batch.Select(x => new
    //                        {
    //                            @year = _year,
    //                            @month = _month,
    //                            @arivalDest = x.Arvl_Dest,
    //                            @courierId = x.courier_id,
    //                            @ac = x.AC,
    //                            @pn = x.PN,
    //                            @rn = x.RN,
    //                            @nr = x.NR,
    //                            @it = 0,
    //                            @dw = 0,
    //                            @dr = 0,
    //                            @ds = 0,
    //                            @dv = x.DV,
    //                            @rtPKT = 0,
    //                            @createdBy = StateHelper.userid,
    //                            @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
    //                        }),
    //                        transaction: trans2,
    //                        commandTimeout: int.MaxValue
    //                    ));
    //                }

    //                // Wait for all tasks to complete and sum the results
    //                results = await Task.WhenAll(tasks);
    //                noOfRowsDeleted += results.Sum();

    //                // Commit the transaction
    //                trans2.Commit();
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            trans.Rollback();
    //            throw;
    //        }
    //    }

    //    return noOfRowsDeleted;
    //}



    //private async Task<int> DataEntry(List<CODModel> dtCOD, List<CodAllCnModel> AllCNList, MySqlConnection con)
    //{
    //    int noOfRowsDeleted = 0;
    //    int batchSize = 500; // Adjust batch size based on your requirement and memory constraints
    //    var tasks = new List<Task>();

    //    using (var trans = await con.BeginTransactionAsync())
    //    {
    //        try
    //        {
    //            // Get the CN Numbers
    //            List<string> onlyCNS = dtCOD.Select(x => x.CN_NUMBER).ToList();

    //            // Deleting existing data in parallel
    //            await con.ExecuteAsync(@"DELETE FROM `lcs_hr`.hr_all_cod_consignment WHERE Arivl_Dest IN @city AND `year`=@year AND `month`=@month;
    //                                 DELETE FROM `lcs_hr`.`hr_cod_consignments` WHERE Arivl_Dest IN @city AND Cyear =  @year AND CMonth =  @month;
    //                                 DELETE FROM `lcs_hr`.`cod_returnshipments` WHERE Arvl_Dest IN @city AND `Year` =  @year AND `Month` =  @month;",
    //                new { @year = _year, @month = _month, @city = stationsIDS }, transaction: trans, commandTimeout: int.MaxValue);

    //            // Get existing CN numbers
    //            var existCNS = await con.QueryAsync<string>(@"SELECT CN_Number FROM `lcs_hr`.`hr_cod_consignments` WHERE CN_Number IN @ocn;",
    //                new { @ocn = onlyCNS }, transaction: trans, commandTimeout: int.MaxValue);

    //            dtCOD = dtCOD.Where(item => !existCNS.Contains(item.CN_NUMBER)).ToList();

    //            // Insert data in batches
    //            var dtCODBatches = BatchData(dtCOD, batchSize);
    //            foreach (var batch in dtCODBatches)
    //            {
    //                tasks.Add(con.ExecuteAsync(
    //                    @"INSERT INTO `lcs_hr`.`hr_cod_consignments` 
    //                    (Cyear, CMonth, CN_Number, arivl_Dest, cour_Id, cour_Date, delivery_Date, delivery_Time, Peices, weight, reason, receiver_name, BH_Remarks, cn_Type, cn_Status, cr_Amount, cr_Entry_Date, cr_DepositSlip, cr_Mode, dateDif, isPrepaid, createdDate, createdBy) 
    //                  VALUES 
    //                    (@year, @month, @cn, @arivalDest, @courierId, @courierDate, @deliveryDate, @deliveryTime, @NoOfPieces, @weight, @reason, @receiver, @BH_RMK, @cnType, @cnStatus, @cr_Amount, @cr_EntryDate, @cr_DepositSlip, @cr_Mode, @dateDif, @isPrepaid, @createdDate, @createdBy);",
    //                    batch.Select(x => new
    //                    {
    //                        @year = _year,
    //                        @month = _month,
    //                        @cn = x.CN_NUMBER,
    //                        @arivalDest = x.ARVL_DEST,
    //                        @courierId = x.COURIER_ID,
    //                        @courierDate = x.COUR_DATE.ToString("yyyy-MM-dd"),
    //                        @deliveryDate = x.DELIVERY_DATE.ToString("yyyy-MM-dd"),
    //                        @deliveryTime = x.DELIVERY_TIME,
    //                        @NoOfPieces = x.PCS,
    //                        @weight = x.WEIGHT,
    //                        @reason = x.REASON,
    //                        @receiver = x.RECEIVER_NAME,
    //                        @BH_RMK = x.BH_REMARKS,
    //                        @cnType = x.CN_TYPE,
    //                        @cnStatus = x.STATUS,
    //                        @cr_Amount = x.cr_Amt,
    //                        @cr_EntryDate = x.cr_entry_date,
    //                        @cr_DepositSlip = x.cr_depositslip,
    //                        @cr_Mode = x.cr_Mode,
    //                        @dateDif = x.DateDif,
    //                        @isPrepaid = (x.IsPrepaid1 == "YES" || x.IsPrepaid2 == "YES") ? true : false,
    //                        @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
    //                        @createdBy = StateHelper.userid
    //                    }), transaction: trans, commandTimeout: int.MaxValue)
    //                );
    //            }

    //            // Insert hr_all_cod_consignment in batches
    //            var allCNBatches = BatchData(AllCNList, batchSize);
    //            foreach (var batch in allCNBatches)
    //            {
    //                tasks.Add(con.ExecuteAsync(
    //                    @"INSERT INTO lcs_hr.hr_all_cod_consignment (CN_Number, Arivl_Dest, Cour_id, Cour_Date, Cour_Time, Activity_Date, STATUS, Company_Id, Order_Id, Client_Id, YEAR, MONTH, createdBy) 
    //                  VALUES (@CN_Number, @Arivl_Dest, @Cour_id, @Cour_Date, @Cour_Time, @Activity_Date, @STATUS, @Company_Id, @Order_Id, @Client_Id, @YEAR, @MONTH, @createdBy);",
    //                    batch.Select(x => new
    //                    {
    //                        @CN_Number = x.CN_Number,
    //                        @Arivl_Dest = x.Arivl_Dest,
    //                        @Cour_id = x.Cour_id,
    //                        @Cour_Date = x.Cour_Date,
    //                        @Cour_Time = x.Cour_Time,
    //                        @Activity_Date = x.Activity_Date,
    //                        @STATUS = x.STATUS,
    //                        @Company_Id = x.Company_Id,
    //                        @Order_Id = x.Order_Id,
    //                        @Client_Id = x.Client_Id,
    //                        @YEAR = _year,
    //                        @MONTH = _month,
    //                        @createdBy = StateHelper.userid
    //                    }), transaction: trans, commandTimeout: int.MaxValue)
    //                );
    //            }

    //            // Inline query for SP_UpdateDuplicateDVStatus
    //            string spUpdateDuplicateDVStatusQuery = $@"
    //            UPDATE hr_all_cod_consignment c 
    //            INNER JOIN cod_prepaid_commission p ON p.CN = c.CN_Number 
    //            AND p.CourierID = c.Cour_id 
    //            AND p.StationID = c.Arivl_Dest 
    //            AND p.Courier_Date = c.Cour_Date 
    //            AND p.Courier_Date BETWEEN '{fromdate:yyyy-MM-dd}' AND '{todate:yyyy-MM-dd}' 
    //            AND FIND_IN_SET(p.StationID, '{string.Join(",", stationsIDS)}')
    //            SET c.Remarks = 'Exclude From KPI'
    //            WHERE c.`MONTH` = {_month} AND c.`YEAR` = {_year};";

    //            tasks.Add(con.ExecuteAsync(spUpdateDuplicateDVStatusQuery, transaction: trans, commandTimeout: int.MaxValue));

    //            // Inline query for UpdateCodCommissionRemarks
    //            string updateCodCommissionRemarksQuery = $@"
    //            UPDATE hr_cod_consignments c 
    //            INNER JOIN cod_prepaid_commission p ON p.CN = c.CN_Number 
    //            AND p.CourierID = c.Cour_id 
    //            AND p.StationID = c.Arivl_Dest 
    //            AND p.Courier_Date = c.Cour_date 
    //            AND p.Courier_Date BETWEEN '{fromdate:yyyy-MM-dd}' AND '{todate:yyyy-MM-dd}' 
    //            AND FIND_IN_SET(p.StationID, '{string.Join(",", stationsIDS)}')
    //            SET c.Remarks = 'CN Commission Paid', p.IsMatch = TRUE, p.IncentiveProcessDate = NOW()
    //            WHERE FIND_IN_SET(c.Arivl_Dest, '{string.Join(",", stationsIDS)}') 
    //            AND c.Cour_date BETWEEN '{fromdate:yyyy-MM-dd}' AND '{todate:yyyy-MM-dd}';";

    //            tasks.Add(con.ExecuteAsync(updateCodCommissionRemarksQuery, transaction: trans, commandTimeout: int.MaxValue));

    //            // Wait for all tasks to complete
    //            await Task.WhenAll(tasks);
    //            trans.Commit();

    //            // Handle cod_returnshipments similarly in parallel
    //            using (var trans2 = await con.BeginTransactionAsync())
    //            {
    //                listCODRTN = await Process_Return_Records();

    //                var codRTNBatches = BatchData(listCODRTN, batchSize);
    //                tasks.Clear();
    //                foreach (var batch in codRTNBatches)
    //                {
    //                    tasks.Add(con.ExecuteAsync(
    //                        @"INSERT INTO `lcs_hr`.`cod_returnshipments` 
    //                      (year, month, arvl_Dest, courierId, ac, pn, rn, nr, it, dw, dr, ds, dv, rt_Packet, createdBy, createdDate) 
    //                      VALUES 
    //                      (@year, @month, @arivalDest, @courierId, @ac, @pn, @rn, @nr, @it, @dw, @dr, @ds, @dv, @rtPKT, @createdBy, @createdDate);",
    //                        batch.Select(x => new
    //                        {
    //                            @year = _year,
    //                            @month = _month,
    //                            @arivalDest = x.Arvl_Dest,
    //                            @courierId = x.courier_id,
    //                            @ac = x.AC,
    //                            @pn = x.PN,
    //                            @rn = x.RN,
    //                            @nr = x.NR,
    //                            @it = 0,
    //                            @dw = 0,
    //                            @dr = 0,
    //                            @ds = 0,
    //                            @dv = x.DV,
    //                            @rtPKT = 0,
    //                            @createdBy = StateHelper.userid,
    //                            @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
    //                        }), transaction: trans2, commandTimeout: int.MaxValue)
    //                    );
    //                }

    //                await Task.WhenAll(tasks);
    //                trans2.Commit();
    //            }

    //            return noOfRowsDeleted;
    //        }
    //        catch (Exception ex)
    //        {
    //            trans.Rollback();
    //            throw;
    //        }
    //    }
    //}

    private IEnumerable<List<T>> BatchData<T>(List<T> items, int batchSize)
    {
        for (int i = 0; i < items.Count; i += batchSize)
        {
            yield return items.Skip(i).Take(batchSize).ToList();
        }
    }




    private async Task<int> DataEntry(List<CODModel> dtCOD, List<CodAllCnModel> AllCNList, MySqlConnection con)
    {

        int noOfRowsDeleted = 0;
        var trans = await con.BeginTransactionAsync();
        try
        {
            const int chunkSize = 1000;
            List<string> onlyCNS = dtCOD.Select(x => x.CN_NUMBER).ToList();

            await con.ExecuteAsync(@" 
                                         DELETE FROM `lcs_hr`.`cod_returnshipments` WHERE  `Arvl_Dest` IN @city AND `Year` =  @year And `Month` =  @month ;
                                         ",
            new { @year = _year, @month = _month, @city = stationsIDS }, transaction: trans, commandTimeout: int.MaxValue);

            List<string> existCNS = new List<string>();

            //const int chunkSize = 1000;

            //  // Process in chunks of 1000
            for (int i = 0; i < onlyCNS.Count; i += chunkSize)
            {
                var currentChunk = onlyCNS.Skip(i).Take(chunkSize).ToList();

                var chunkResult = await con.QueryAsync<string>(
                    @"SELECT CN_Number 
            FROM `lcs_hr`.`hr_cod_consignments` 
            WHERE CN_Number IN @ocn ;",
                    new { @ocn = currentChunk },
                    transaction: trans,
                    commandTimeout: int.MaxValue);

                existCNS.AddRange(chunkResult);
            }





            dtCOD = dtCOD.Where(item => !existCNS.Contains(item.CN_NUMBER)).ToList();



            string query = string.Empty;
            string RTN_Query = string.Empty;
            string AllCnQuery = string.Empty;


            query = string.Format(@"
                  INSERT INTO `lcs_hr`.`hr_cod_consignments` 
                VALUES(
                @year,
                @month,
                @cn,
                @arivalDest,
                @courierId,
                @courierDate ,
                @deliveryDate,
                @deliveryTime,
                @NoOfPieces ,
                @weight,
                @reason,
                @receiver,
                @BH_RMK ,
                @cnType ,
                @cnStatus,
                @cr_Amount,
                @cr_EntryDate ,
                @cr_DepositSlip,
                @cr_Mode ,
                @dateDif,
                @isPrepaid,
                0,
                null,
                @createdDate ,
                @createdBy 
                )"
);
            noOfRowsDeleted = await con.ExecuteAsync(query, dtCOD.Select(x => new
            {
                @year = _year,
                @month = _month,
                @cn = x.CN_NUMBER,
                @arivalDest = x.ARVL_DEST,
                @courierId = x.COURIER_ID,
                @courierDate = x.COUR_DATE.ToString("yyyy-MM-dd"),
                @deliveryDate = x.DELIVERY_DATE.ToString("yyyy-MM-dd"),
                @deliveryTime = x.DELIVERY_TIME,
                @NoOfPieces = x.PCS,
                @weight = x.WEIGHT,
                @reason = x.REASON,
                @receiver = x.RECEIVER_NAME,
                @BH_RMK = x.BH_REMARKS,
                @cnType = x.CN_TYPE,
                @cnStatus = x.STATUS,
                @cr_Amount = x.cr_Amt,
                @cr_EntryDate = x.cr_entry_date,
                @cr_DepositSlip = x.cr_depositslip,
                @cr_Mode = x.cr_Mode,
                @dateDif = x.DateDif,
                @isPrepaid = (x.IsPrepaid1 == "YES" || x.IsPrepaid2 == "YES") ? true : false,
                @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                @createdBy = StateHelper.userid,


            }), transaction: trans, commandTimeout: int.MaxValue);
            trans.Commit();
            var trans1 = await con.BeginTransactionAsync();



            AllCnQuery = string.Format(
                @"
                        INSERT INTO lcs_hr.hr_all_cod_consignment (
                          CN_Number,
                          Arivl_Dest,
                          Cour_id,
                          Cour_Date,
                          Cour_Time,
                          Activity_Date,
                          STATUS,
                          Company_Id,
                          Order_Id,
                          Client_Id,
                          YEAR,
                          MONTH,
                          createdBy
                        )
                        VALUES
                          (
                          @CN_Number,
                          @Arivl_Dest,
                          @Cour_id,
                          @Cour_Date,
                          @Cour_Time,
                          @Activity_Date,
                          @STATUS,
                          @Company_Id,
                          @Order_Id,
                          @Client_Id,
                          @YEAR,
                          @MONTH,
                          @createdBy
                          );");

            var cnResult = await con.ExecuteAsync(AllCnQuery, AllCNList.Select(x => new
            {
                @CN_Number = x.CN_Number,
                @Arivl_Dest = x.Arivl_Dest,
                @Cour_id = x.Cour_id,
                @Cour_Date = x.Cour_Date,
                Cour_Time = x.Cour_Time,
                @Activity_Date = x.Activity_Date,
                @STATUS = x.STATUS,
                @Company_Id = x.Company_Id,
                @Order_Id = x.Order_Id,
                @Client_Id = x.Client_Id,
                @YEAR = _year,
                @MONTH = _month,
                @createdBy = StateHelper.userid
            }), transaction: trans1, commandTimeout: int.MaxValue);
            trans1.Commit();
            var trans2 = await con.BeginTransactionAsync();


            var rs = await con.ExecuteAsync($@"CALL lcs_hr.SP_UpdateDuplicateDVStatus({ddlYear.SelectedValue},{ddlMonth.SelectedValue},'{string.Join(",", stationsIDS)}','{fromdate.ToString("yyyy-MM-dd")}','{todate.ToString("yyyy-MM-dd")}');",
            CommandType.StoredProcedure, transaction: trans2, commandTimeout: int.MaxValue);

            var r = await con.ExecuteAsync($@"call `lcs_hr`.`UpdateCodCommissionRemarks`('{fromdate.ToString("yyyy-MM-dd")}','{todate.ToString("yyyy-MM-dd")}','{string.Join(",", stationsIDS)}');"
              , CommandType.StoredProcedure, transaction: trans2, commandTimeout: int.MaxValue);

            trans2.Commit();


            listCODRTN = Process_Return_Records().Result;


            const int chunkSize1 = 1; // Define the chunk size
            var totalRecords = listCODRTN.Count;
            var chunks = listCODRTN.Select((x, index) => new { x, index })
                                   .GroupBy(y => y.index / chunkSize1, z => z.x); // Split into chunks

            foreach (var chunk in chunks)
            {
                var trans3 = await con.BeginTransactionAsync();

                try
                {
                    RTN_Query = string.Format(@"
            INSERT INTO `lcs_hr`.`cod_returnshipments`(`Year`,`Month`,Arvl_Dest,CourierID,AC,PN,RN,NR,IT,DW,DR,DS,DV,RT_Packet,CreatedBy,CreatedDate)
            VALUES(
            @year,
            @month,
            @arivalDest,
            @courierId,
            @ac,
            @pn,
            @rn,
            @nr,
            @it,
            @dw,
            @dr,
            @ds,
            @dv,
            @rtPKT,
            @createdBy,
            @createdDate 
            )"
                    );

                    noOfRowsDeleted += await con.ExecuteAsync(RTN_Query, chunk.Select(x => new
                    {
                        @year = _year,
                        @month = _month,
                        @arivalDest = x.Arvl_Dest,
                        @courierId = x.courier_id,
                        @ac = x.AC,
                        @pn = x.PN,
                        @rn = x.RN,
                        @nr = x.NR,
                        @it = 0,
                        @dw = 0,
                        @dr = 0,
                        @ds = 0,
                        @dv = x.DV,
                        @rtPKT = 0,
                        @createdBy = StateHelper.userid,
                        @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    }), transaction: trans3, commandTimeout: int.MaxValue);

                    trans3.Commit();
                }
                catch (Exception ex)
                {

                    trans3.Rollback();
                    throw; // Re-throw the exception to handle it elsewhere
                }
            }


        }
        catch (MySqlException ex)
        {
            Console.WriteLine("Cn" + ex.Message);
            Console.WriteLine(ex.Message);
            //  trans.Rollback();
            ErrorLogger.LogError(ex);
            throw;
        }


        return noOfRowsDeleted;

    }


    //    private async Task<int> DataEntry(List<CODModel> dtCOD,List<CodAllCnModel> AllCNList, MySqlConnection con)
    //   {

    //        int noOfRowsDeleted = 0;
    //        con.OpenAsync();
    //        var trans = await con.BeginTransactionAsync();
    //        try
    //        {
    //            List<string> onlyCNS = dtCOD.Select(x => x.CN_NUMBER).ToList();

    //            await con.ExecuteAsync(@"DELETE FROM `lcs_hr`.hr_all_cod_consignment where Arivl_Dest IN @city AND `year`=@year AND `month`=@month ;
    //                                     DELETE FROM `lcs_hr`.`hr_cod_consignments` WHERE  `Arivl_Dest` IN @city AND Cyear =  @year And CMonth =  @month ;
    //                                     DELETE FROM `lcs_hr`.`cod_returnshipments` WHERE  `Arvl_Dest` IN @city AND `Year` =  @year And `Month` =  @month ;
    //                                     ",
    //            new { @year = _year, @month = _month, @city = stationsIDS }, transaction: trans, commandTimeout: int.MaxValue);

    //            var existCNS = await con.QueryAsync<string>(@"Select CN_NUmber FROM `lcs_hr`.`hr_cod_consignments` WHERE  CN_NUmber IN @ocn;",
    //            new { @ocn = onlyCNS }, transaction: trans, commandTimeout: int.MaxValue);

    //           dtCOD = dtCOD.Where(item => !existCNS.Contains(item.CN_NUMBER)).ToList();

    //            string query = string.Empty;
    //            string RTN_Query = string.Empty;
    //            string AllCnQuery = string.Empty;


    //            query = string.Format(@"
    //  INSERT IGNORE INTO `lcs_hr`.`hr_cod_consignments` 
    //VALUES(
    //@year,
    //@month,
    //@cn,
    //@arivalDest,
    //@courierId,
    //@courierDate ,
    //@deliveryDate,
    //@deliveryTime,
    //@NoOfPieces ,
    //@weight,
    //@reason,
    //@receiver,
    //@BH_RMK ,
    //@cnType ,
    //@cnStatus,
    //@cr_Amount,
    //@cr_EntryDate ,
    //@cr_DepositSlip,
    //@cr_Mode ,
    //@dateDif,
    //@isPrepaid,
    //0,
    //null,
    //@createdDate ,
    //@createdBy 
    //)"
    //);

    //            noOfRowsDeleted = await con.ExecuteAsync(query, dtCOD.Select(x => new
    //            {
    //                @year = _year,
    //                @month = _month,
    //                @cn = x.CN_NUMBER,
    //                @arivalDest = x.ARVL_DEST,
    //                @courierId = x.COURIER_ID,
    //                @courierDate = x.COUR_DATE.ToString("yyyy-MM-dd"),
    //                @deliveryDate = x.DELIVERY_DATE.ToString("yyyy-MM-dd"),
    //                @deliveryTime = x.DELIVERY_TIME,
    //                @NoOfPieces = x.PCS,
    //                @weight = x.WEIGHT,
    //                @reason = x.REASON,
    //                @receiver = x.RECEIVER_NAME,
    //                @BH_RMK = x.BH_REMARKS,
    //                @cnType = x.CN_TYPE,
    //                @cnStatus = x.STATUS,
    //                @cr_Amount = x.cr_Amt,
    //                @cr_EntryDate = x.cr_entry_date,
    //                @cr_DepositSlip = x.cr_depositslip,
    //                @cr_Mode = x.cr_Mode,
    //                @dateDif = x.DateDif,
    //                @isPrepaid = (x.IsPrepaid1 == "YES" || x.IsPrepaid2 == "YES") ? true : false,
    //                @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
    //                @createdBy = StateHelper.userid,


    //            }), transaction: trans, commandTimeout: int.MaxValue);


    //            trans.Commit();

    //            AllCnQuery = string.Format(
    //                @"
    //        INSERT INTO lcs_hr.hr_all_cod_consignment (
    //          CN_Number,
    //          Arivl_Dest,
    //          Cour_id,
    //          Cour_Date,
    //          Cour_Time,
    //          Activity_Date,
    //          STATUS,
    //          Company_Id,
    //          Order_Id,
    //          Client_Id,
    //          YEAR,
    //          MONTH,
    //          createdBy
    //        )
    //        VALUES
    //          (
    //          @CN_Number,
    //          @Arivl_Dest,
    //          @Cour_id,
    //          @Cour_Date,
    //          @Cour_Time,
    //          @Activity_Date,
    //          @STATUS,
    //          @Company_Id,
    //          @Order_Id,
    //          @Client_Id,
    //          @YEAR,
    //          @MONTH,
    //          @createdBy
    //          );");
    //            MySqlTransaction Inserttrans = null;
    //            con.OpenAsync();
    //            //var partionList = LCS.partition(AllCNList, 1000);
    //            //foreach (var item in partionList)
    //            //{

    //               Inserttrans = null;
    //                Inserttrans = await con.BeginTransactionAsync();
    //                var cnResult = await con.ExecuteAsync(AllCnQuery, AllCNList.Select(x => new
    //                {
    //                    @CN_Number = x.CN_Number,
    //                    @Arivl_Dest = x.Arivl_Dest,
    //                    @Cour_id = x.Cour_id,
    //                    @Cour_Date = x.Cour_Date,
    //                    Cour_Time = x.Cour_Time,
    //                    @Activity_Date = x.Activity_Date,
    //                    @STATUS = x.STATUS,
    //                    @Company_Id = x.Company_Id,
    //                    @Order_Id = x.Order_Id,
    //                    @Client_Id = x.Client_Id,
    //                    @YEAR = _year,
    //                    @MONTH = _month,
    //                    @createdBy = StateHelper.userid
    //                }), transaction: Inserttrans, commandTimeout: int.MaxValue);

    //                Inserttrans.Commit();

    //            //}

    //            trans = await con.BeginTransactionAsync();
    //            var rs = await con.ExecuteAsync($@"CALL lcs_hr.SP_UpdateDuplicateDVStatus({ddlYear.SelectedValue},{ddlMonth.SelectedValue},'{string.Join(",", stationsIDS)}','{fromdate.ToString("yyyy-MM-dd")}','{todate.ToString("yyyy-MM-dd")}');",
    //            CommandType.StoredProcedure, transaction: trans, commandTimeout: int.MaxValue);

    //            var r = await con.ExecuteAsync($@"call `lcs_hr`.`UpdateCodCommissionRemarks`('{fromdate.ToString("yyyy-MM-dd")}','{todate.ToString("yyyy-MM-dd")}','{string.Join(",", stationsIDS)}');"
    //              , CommandType.StoredProcedure, transaction: trans, commandTimeout: int.MaxValue);

    //            trans.Commit();

    //            var trans2 = await con.BeginTransactionAsync();
    //            listCODRTN = Process_Return_Records().Result;

    //            RTN_Query = string.Format(@"
    //INSERT INTO `lcs_hr`.`cod_returnshipments` 
    //VALUES(
    //@year,
    //@month,
    //@arivalDest,
    //@courierId,
    //@ac,
    //@pn,
    //@rn,
    //@nr,
    //@it,
    //@dw,
    //@dr,
    //@ds,
    //@dv,
    //@rtPKT,
    //@createdBy,
    //@createdDate 
    //)"
    //);
    //            noOfRowsDeleted += await con.ExecuteAsync(RTN_Query, listCODRTN.Select(x => new
    //            {
    //                @year = _year,
    //                @month = _month,
    //                @arivalDest = x.Arvl_Dest,
    //                @courierId = x.courier_id,
    //                @ac = x.AC,
    //                @pn = x.PN,
    //                @rn = x.RN,
    //                @nr = x.NR,
    //                @it = 0,
    //                @dw = 0,
    //                @dr = 0,
    //                @ds = 0,
    //                @dv = x.DV,
    //                @rtPKT =0,
    //                @createdBy = StateHelper.userid,
    //                @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),


    //            }), transaction: trans2,commandTimeout: int.MaxValue);
    //            trans2.Commit();


    //        }
    //        catch (MySqlException ex)
    //        {
    //            trans.Rollback();
    //            ErrorLogger.LogError(ex);
    //            throw;
    //        }


    //        return noOfRowsDeleted;

    //    }




    private async Task<int> DataEntryInCODCommAfterProcess(MySqlConnection con)
    {

        int noOfRowsaffected = 0;
        var trans = await con.BeginTransactionAsync();
        try
        {
            /*SELECT  xb.Cour_id
,COUNT(xb.CN_Number) AS CnCount
,CASE WHEN COUNT(xb.CN_Number) <= 500 THEN COUNT(xb.CN_Number) * 10 
WHEN COUNT(xb.CN_Number) > 500 AND COUNT(xb.CN_Number) <= 750 THEN COUNT(xb.CN_Number) * 15
WHEN COUNT(xb.CN_Number) > 750   THEN COUNT(xb.CN_Number) * 20
ELSE 0 END AS CODAmt 

 FROM (


SELECT c.Cn_Number, c.Arivl_Dest, c.Cour_id

,CASE WHEN c.DateDif > 1 THEN 

IF((SELECT lcs_hr.count_Holiday(DATE(IF(c.IsPrepaid = 1,c.Cour_date,c.Delivery_date)),DATE_SUB(DATE(IF(c.IsPrepaid = 1,c.Delivery_date,c.Cr_Entry_Date))  , INTERVAL 1 DAY) ,0,1)) > 0
,c.DateDif - (SELECT lcs_hr.count_Holiday(DATE(IF(c.IsPrepaid = 1,c.Cour_date,c.Delivery_date)),DATE_SUB(DATE(IF(c.IsPrepaid = 1,c.Delivery_date,c.Cr_Entry_Date))  , INTERVAL 1 DAY) ,0,1)),
IF((SELECT lcs_hr.count_Holiday(DATE(IF(c.IsPrepaid = 1,c.Cour_date,c.Delivery_date)),DATE_SUB(DATE(IF(c.IsPrepaid = 1,c.Delivery_date,c.Cr_Entry_Date))  , INTERVAL 1 DAY) ,6,0)) > 0
,c.DateDif - (SELECT lcs_hr.count_Holiday(DATE(IF(c.IsPrepaid = 1,c.Cour_date,c.Delivery_date)),DATE_SUB(DATE(IF(c.IsPrepaid = 1,c.Delivery_date,c.Cr_Entry_Date))  , INTERVAL 1 DAY) ,6,0))
,IF((SELECT lcs_hr.count_Holiday(DATE(IF(c.IsPrepaid = 1,c.Cour_date,c.Delivery_date)),DATE_SUB(DATE(IF(c.IsPrepaid = 1,c.Delivery_date,c.Cr_Entry_Date))  , INTERVAL 1 DAY) ,5,0)) > 0 AND c.cr_mode = 'B'
,c.DateDif - (SELECT lcs_hr.count_Holiday(DATE(IF(c.IsPrepaid = 1,c.Cour_date,c.Delivery_date)),DATE_SUB(DATE(IF(c.IsPrepaid = 1,c.Delivery_date,c.Cr_Entry_Date))  , INTERVAL 1 DAY) ,5,0))
,c.DateDif
)
)
)
ELSE
c.DateDif
END AS Diff
FROM hr_cod_consignments c 
WHERE 
c.Cyear = @year
AND c.CMonth = @month
AND c.Arivl_Dest IN @stations
 -- c.Cour_id = '26786'   AND 
AND (c.Cr_Entry_Date IS NOT NULL OR c.isprepaid = 1)
) AS xb  
 WHERE xb.Diff <= 1
 GROUP BY xb.Cour_id;*/


            string processQuery = $@"

WITH xb (Cn_Number, Arivl_Dest, Cour_id, Diff) AS 
(SELECT c.Cn_Number, c.Arivl_Dest, c.Cour_id,CASE WHEN c.DateDif > 1 THEN
IF(
(SELECT lcs_hr.count_Holiday(DATE(IF(c.IsPrepaid = 1,c.Cour_date,c.Delivery_date)),DATE_SUB(DATE(IF(c.IsPrepaid = 1,c.Delivery_date,c.Cr_Entry_Date))  , INTERVAL 1 DAY) ,0,1)) > 0
,c.DateDif - (SELECT lcs_hr.count_Holiday(DATE(IF(c.IsPrepaid = 1,c.Cour_date,c.Delivery_date)),DATE_SUB(DATE(IF(c.IsPrepaid = 1,c.Delivery_date,c.Cr_Entry_Date))  , INTERVAL 1 DAY) ,0,1)),

IF(

(SELECT lcs_hr.count_Holiday(DATE(IF(c.IsPrepaid = 1,c.Cour_date,c.Delivery_date)),DATE_SUB(DATE(IF(c.IsPrepaid = 1,c.Delivery_date,c.Cr_Entry_Date))  , INTERVAL 1 DAY) ,0,2)) > 0
,c.DateDif - (SELECT lcs_hr.count_Holiday(DATE(IF(c.IsPrepaid = 1,c.Cour_date,c.Delivery_date)),DATE_SUB(DATE(IF(c.IsPrepaid = 1,c.Delivery_date,c.Cr_Entry_Date))  , INTERVAL 1 DAY) ,0,2)),


IF((SELECT lcs_hr.count_Holiday(DATE(IF(c.IsPrepaid = 1,c.Cour_date,c.Delivery_date)),DATE_SUB(DATE(IF(c.IsPrepaid = 1,c.Delivery_date,c.Cr_Entry_Date))  , INTERVAL 1 DAY) ,6,0)) > 0
,c.DateDif - (SELECT lcs_hr.count_Holiday(DATE(IF(c.IsPrepaid = 1,c.Cour_date,c.Delivery_date)),DATE_SUB(DATE(IF(c.IsPrepaid = 1,c.Delivery_date,c.Cr_Entry_Date))  , INTERVAL 1 DAY) ,6,0))
,IF((SELECT lcs_hr.count_Holiday(DATE(IF(c.IsPrepaid = 1,c.Cour_date,c.Delivery_date)),DATE_SUB(DATE(IF(c.IsPrepaid = 1,c.Delivery_date,c.Cr_Entry_Date))  , INTERVAL 1 DAY) ,5,0)) > 0 AND c.cr_mode = 'B'
,c.DateDif - (SELECT lcs_hr.count_Holiday(DATE(IF(c.IsPrepaid = 1,c.Cour_date,c.Delivery_date)),DATE_SUB(DATE(IF(c.IsPrepaid = 1,c.Delivery_date,c.Cr_Entry_Date))  , INTERVAL 1 DAY) ,5,0))
,c.DateDif))))
ELSE
c.DateDif
END AS Diff
FROM hr_cod_consignments c
WHERE c.Cyear = @year AND c.CMonth = @month AND c.Arivl_Dest IN  @stations
AND (c.Cr_Entry_Date IS NOT NULL OR c.isprepaid = 1) AND c.Remarks is null ),

Dvtab(dvcount,cour_id)AS(SELECT COUNT(cd.CN_Number)dvcount,cd.Cour_id FROM hr_cod_consignments cd
WHERE cd.Arivl_Dest IN  @stations AND cd.COUR_DATE BETWEEN @fromdate AND @todate  AND cd.Remarks is null 
AND cd.CN_STATUS = 'DV' GROUP BY cd.Cour_id),

TotalTab(tcount,cour_id,RT_Packet)AS(SELECT (cd.AC+cd.PN+cd.RN+cd.NR+cd.IT+cd.DW+cd.DR+cd.DS+cd.DV)tcount,cd.CourierID AS Cour_id,cd.RT_Packet FROM cod_returnshipments cd
WHERE cd.Arvl_Dest IN  @stations AND  cd.Month = MONTH(@todate) AND cd.year = YEAR(@todate)
GROUP BY cd.CourierID)


SELECT InnerTbl.*,CASE WHEN (SELECT ((SELECT dvcount FROM dvtab cd WHERE 
 cd.COUR_ID =  InnerTbl.Cour_id) / (SELECT (tcount - RT_Packet )
FROM totaltab cd
WHERE cd.COUR_ID =  InnerTbl.Cour_id)) * 100 AS DeliveryPercent) >= (IF ((@hrCity ='001' OR @hrCity = '002' OR @hrCity = '003' OR @hrCity = '080'),85,80) )
THEN (CODAmt/100) * 0 
ELSE 0 END AS Bonus

,CASE WHEN (SELECT ((SELECT dvcount FROM dvtab cd WHERE 
 cd.COUR_ID =  InnerTbl.Cour_id) / (SELECT (tcount - RT_Packet)

FROM totaltab cd
WHERE cd.COUR_ID =  InnerTbl.Cour_id)) * 100 AS DeliveryPercent) < (IF ((@hrCity ='001' OR @hrCity = '002' OR @hrCity = '003' OR @hrCity = '080'),85,80) )
THEN (CODAmt/100) * 0 
ELSE 0 END AS Deduction

FROM (
SELECT  xb.Cour_id
,COUNT(xb.CN_Number) AS CnCount
,CASE WHEN COUNT(xb.CN_Number) <= 500 THEN COUNT(xb.CN_Number) * 10 
WHEN COUNT(xb.CN_Number) > 500 AND COUNT(xb.CN_Number) <= 750 THEN COUNT(xb.CN_Number) * 15
WHEN COUNT(xb.CN_Number) > 750   THEN COUNT(xb.CN_Number) * 20
ELSE 0 END AS CODAmt 
FROM  xb  
WHERE xb.Diff <= 1
GROUP BY xb.Cour_id ) innerTbl;";


            var afterProcessingData = await con.QueryAsync<CODProcessModel>(processQuery,
            new { @todate = todate.ToString("yyyy-MM-dd"), @fromdate = fromdate.ToString("yyyy-MM-dd"), @year = _year, @month = _month, @stations = stationsIDS, @hrCity = ddlcity.SelectedValue.ToString() }, transaction: trans, commandTimeout: int.MaxValue);

            await con.ExecuteAsync(@"DELETE FROM `lcs_hr`.`hr_codcommission` WHERE  City = @hrCity AND Year =  @year And Month =  @month ;",
            new { @year = _year, @month = _month, @hrCity = ddlcity.SelectedValue.ToString() }, transaction: trans, commandTimeout: int.MaxValue);


            string query = string.Empty;

            query = string.Format(@"
  INSERT INTO `lcs_hr`.`hr_codcommission`
VALUES(
@year,
@month,
@courierId,
@city ,
@cnCount,
@codAmt,
@codBonus,
@codDeduct,
@createdBy ,
@createdDate)"
);
            noOfRowsaffected = await con.ExecuteAsync(query, afterProcessingData.Select(x => new
            {
                @year = _year,
                @month = _month,
                @courierId = x.Cour_id,
                @city = ddlcity.SelectedValue.ToString(),
                @cnCount = x.CnCount,
                @codAmt = x.CODAmt,
                @codBonus = x.Bonus,
                @codDeduct = x.Deduction,
                @createdBy = StateHelper.userid,
                @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")



            }), transaction: trans, commandTimeout: int.MaxValue);

            //   var rs = await con.ExecuteAsync($@"CALL lcs_hr.sp_GetCodConsignmentDetailWithCom({ddlYear.SelectedValue},{ddlMonth.SelectedValue},'{string.Join(",", stationsIDS)}','{ddlcity.SelectedValue}','{fromdate.ToString("yyyy-MM-dd")}','{todate.ToString("yyyy-MM-dd")}');",
            // CommandType.StoredProcedure, transaction: trans,commandTimeout:int.MaxValue);


            trans.Commit();
            await con.CloseAsync();

        }
        catch (MySqlException ex)
        {
            trans.Rollback();
            ErrorLogger.LogError(ex);
            throw;
        }


        return noOfRowsaffected;

    }

    protected void ddlZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        getCity();
    }
}

public class CODModel
{
    public int Year { get; set; }
    public int Month { get; set; }
    /* public string CourierID { get; set; }
     public string City { get; set; }
     public decimal CommAmt { get; set; }
     public DateTime CreatedDate { get; set; }*/

    public string CN_NUMBER { get; set; }
    public string COURIER_ID { get; set; }
    public string ARVL_DEST { get; set; }
    public DateTime COUR_DATE { get; set; }
    public DateTime DELIVERY_DATE { get; set; }
    public string DELIVERY_TIME { get; set; }
    public int PCS { get; set; }
    public decimal WEIGHT { get; set; }
    public string REASON { get; set; }
    public string RECEIVER_NAME { get; set; }
    public string BH_REMARKS { get; set; }
    public string cnic_no { get; set; }
    public string CN_TYPE { get; set; }
    public string STATUS { get; set; }
    public string SHART_CN { get; set; }
    public string cr_CN { get; set; }
    public decimal cr_Amt { get; set; }
    public DateTime? cr_entry_date { get; set; }
    public string cr_depositslip { get; set; }
    public string cr_Mode { get; set; }
    public int DateDif { get; set; }
    public string IsPrepaid1 { get; set; }
    public string IsPrepaid2 { get; set; }
}

public class CODReturnShipmentModel
{
    public string Arvl_Dest { get; set; }
    public string courier_id { get; set; }
    public int AC { get; set; }
    public int PN { get; set; }
    public int RN { get; set; }
    public int NR { get; set; }
    public int IT { get; set; }
    public int DW { get; set; }
    public int DR { get; set; }
    public int DS { get; set; }
    public int DV { get; set; }
    public int RT_Packet { get; set; }


}



public class CodAllCnModel
{
    public string CN_Number { get; set; }
    public string Arivl_Dest { get; set; }
    public string Cour_id { get; set; }
    public string Cour_Date { get; set; }
    public string Cour_Time { get; set; }
    public string Activity_Date { get; set; }
    public string STATUS { get; set; }
    public string Company_Id { get; set; }
    public string Order_Id { get; set; }
    public string Client_Id { get; set; }

}


public class CODCashDepositeDateModel
{
    public string cn_short { get; set; }
    public string deposit_slip_no { get; set; }
    public decimal amount { get; set; }
    public string date_credit { get; set; }
    public string payment_mode { get; set; }


}
public class CODProcessModel
{
    public string Cour_id { get; set; }
    public int CnCount { get; set; }
    public decimal CODAmt { get; set; }
    public decimal Bonus { get; set; }
    public decimal Deduction { get; set; }

}










































