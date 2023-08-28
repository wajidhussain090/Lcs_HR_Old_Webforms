using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.IO;
using System.Text;
using Telerik.Web.UI;


public partial class Attendance_Sheet : Page
{


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Attendance Sheet Sample Download";
        DataRow dr = LCS.checkrights("003","006","006"); 
        page_id = "003006006";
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
            btnUpload.Enabled = true;
        }
        //else
        //{
        //    btnupdate.Enabled = true;
        //    btndelete.Enabled = true;
        //}
    }

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {

                    GetData();
                    buttonscheck();
                    bindCombo(ddlcity);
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




    private void GetData()
    {
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);

    }

    private DataTable FetchLocWiseData(MySqlConnection con)
    {
        //        string sqlQuery = @"SELECT 
        //    emp.emp_no,
        //    per.name EmployeeName,
        //    dep.FullName AS Department,
        //    dep.city_id,
        //    city.FullName as City,
        //  hs.Start_Time,
        //  hs.End_Time
        //FROM
        //    hr_employeedepartmentdetails emp
        //        INNER JOIN
        //    hr_department dep ON emp.DeptCode = dep.Code
        //        INNER JOIN
        //    hr_city city ON dep.city_id = city.Code
        //        INNER JOIN
        //    hr_employeepersonaldetail per ON emp.emp_no = per.EMP_NO
        //  LEFT JOIN 
        //  hr_employeeshifttimings he ON per.EMP_NO = he.Emp_No INNER JOIN hr_shiftdetails hs ON he.ShiftCode = hs.Code
        //WHERE
        //    @date BETWEEN emp.fromdate AND IFNULL(emp.ToDate,'2099-08-28')  and dep.city_id=@cityCode AND per.EMP_STATUS='A'
        //  AND @date BETWEEN he.FromDate AND IFNULL(he.ToDate,'2099-08-28')
        //order by  emp.emp_no
        string sqlQuery = @"
        SELECT
          t.emp_no,
          -- perDet.EMP_NO EMP_NO2,
          perDet.NAME EmployeeName, 
          GetEmpDepartmentNameAll(perDet.EMP_NO,@currntDate) AS Department,
          perDet.P_CITY_CODE city_id,
          City.FullName AS City,
          shiftDet.Start_Time,
          shiftDet.End_Time,
          shiftDet.NightShift
        FROM hr_shiftdetails shiftDet,
         (SELECT
          perDet.emp_no emp_no,
             (SELECT
            empShifts.ShiftCode
           FROM hr_employeeshifttimings empShifts
           WHERE empShifts.FromDate <= @currntDate
           AND empShifts.emp_no = perDet.emp_no
           ORDER BY empShifts.ID DESC LIMIT 1) ShiftCode
           FROM hr_employeepersonaldetail perDet
           WHERE perDet.EMP_STATUS = 'A'
           AND perDet.P_CITY_CODE = @city
           AND perDet.APPOINT_DATE <= @currntDate
           ORDER BY perDet.emp_no) t,
           hr_employeepersonaldetail perDet,hr_city city
           WHERE t.ShiftCode = shiftDet.Code
           AND perDet.EMP_NO=t.emp_no
           AND perDet.P_CITY_CODE=city.Code
           ORDER BY perDet.EMP_NO;
         ";

        return DAL.ExecuteDataTable(con,CommandType.Text,sqlQuery,new MySqlParameter[] { new MySqlParameter("@city", ddlcity.SelectedValue.Trim())
        
        , new MySqlParameter("@currntDate",new DateTime(int.Parse(ddlYear.SelectedValue),
                                                    int.Parse(ddlMonth.SelectedValue),            
                                                DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue),int.Parse(ddlMonth.SelectedValue))))            
        });
    }
    private void ProcessData(MySqlConnection _connection,DataTable fetchedDataLocWise,DataTable customDataTable)
    {

        int year = int.Parse(ddlYear.SelectedValue);
        int month = int.Parse(ddlMonth.SelectedValue);
        var totalDays = Enumerable.Range(1,DateTime.DaysInMonth(year,month))
            .Except(LCS.GetListOfDays(year,month,DayOfWeek.Sunday))
            .Except(LCS.GetHolidaysCityWise(_connection,year,month,ddlcity.SelectedValue.Trim(),true));
            ;
        foreach (DataRow fetchedDataRow in fetchedDataLocWise.Rows)
        {
            foreach (int day in totalDays)
            {
                var _dataRow = customDataTable.NewRow();
                _dataRow["emp_no"] = fetchedDataRow.Field<string>("emp_no");
                _dataRow["Name"] = fetchedDataRow.Field<string>("EmployeeName");
                _dataRow["Department"] = fetchedDataRow.Field<string>("Department");

                DateTime inTime = new DateTime(year,month,day);
                if(fetchedDataRow.Field<string>("NightShift") == "Y")
                {
                    inTime = new DateTime(year,month,day);
                    inTime = inTime.AddDays(-1);
                }
                inTime=inTime.Add(fetchedDataRow.Field<TimeSpan>("Start_Time"));

                _dataRow["CHECKTIME"] = inTime;
                _dataRow["CHECKTYPE"] = "I";
                _dataRow["City"] = fetchedDataRow.Field<string>("City");
                _dataRow["USERID"] = DBNull.Value;
                customDataTable.Rows.Add(_dataRow);

                _dataRow = customDataTable.NewRow();
                _dataRow["emp_no"] = fetchedDataRow.Field<string>("emp_no");
                _dataRow["Name"] = fetchedDataRow.Field<string>("EmployeeName");
                _dataRow["Department"] = fetchedDataRow.Field<string>("Department");
                var outTime = new DateTime(year, month, day);
                outTime=outTime.Add(fetchedDataRow.Field<TimeSpan>("End_Time"));
                _dataRow["CHECKTIME"] = outTime;
                _dataRow["CHECKTYPE"] = "O";
                _dataRow["City"] = fetchedDataRow.Field<string>("City");
                _dataRow["USERID"] = DBNull.Value;
                customDataTable.Rows.Add(_dataRow);

            }
        }


    }
    protected void btnsave_Click(object sender, EventArgs e)
    {

        try
        {

            using(var _connection = DAL.GetConnection())
            {
                var fetchedDataLocWise = FetchLocWiseData(_connection);
                if (fetchedDataLocWise != null)
                {
                    if (fetchedDataLocWise.Rows.Count > 0)
                    {
                        var customDataTable = GetCustomDataTable();
                        ProcessData(_connection,fetchedDataLocWise,customDataTable);
                        string desiredFileName = string.Format("{0}--{1}-{2}", ddlcity.SelectedItem.Text, ddlYear.SelectedItem.Text, ddlMonth.SelectedItem.Text).GetCustomFileName();

                        Response.ClearHeaders();
                        Response.Buffer = true;
                        Response.Charset = "";
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        Response.AddHeader("content-disposition", "attachment;filename=" + desiredFileName + ".xlsx");
                        Response.ContentEncoding = Encoding.UTF8;
                        using (MemoryStream _memoryStream = new MemoryStream())
                        {
                            LCS.CreateExcel(customDataTable, desiredFileName, _memoryStream);
                            Response.BinaryWrite(_memoryStream.ToArray());
                            // ExcelData.FileName = string.Format("{0}.{1}", desiredFileName,"xlsx");
                            // ExcelData.Memory = _memoryStream;
                            // Response.Redirect(@"..\ExcelDownloader.ashx", false);
                            Context.ApplicationInstance.CompleteRequest();
                            Response.Flush();
                            //Response.End();
                            Response.SuppressContent = true;
                        }
                    }
                    else
                    {
                        throw new ArgumentException(string.Format("No data found in the {0} month", ddlMonth.SelectedItem.Text));
                    }
                }
                else
                {
                    throw new ArgumentException(string.Format("No data found in the {0} month", ddlMonth.SelectedItem.Text));
                }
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

    public override void VerifyRenderingInServerForm(Control control)
    {
        base.VerifyRenderingInServerForm(control);
    }

    private DataTable GetCustomDataTable()
    {
        DataTable _customDt = new DataTable();
        DataColumn _col = new DataColumn("emp_no", typeof(string));
        _col.AllowDBNull = true;
        _col.DefaultValue = DBNull.Value;
        _customDt.Columns.Add(_col);

        _col = new DataColumn("Name", typeof(string));
        _col.AllowDBNull = true;
        _col.DefaultValue = DBNull.Value;
        _customDt.Columns.Add(_col);

        _col = new DataColumn("Department", typeof(string));
        _col.AllowDBNull = true;
        _col.DefaultValue = DBNull.Value;
        _customDt.Columns.Add(_col);

        _col = new DataColumn("CHECKTIME", typeof(DateTime));
        _col.AllowDBNull = true;
        _col.DefaultValue = default(DateTime);
        _customDt.Columns.Add(_col);

        _col = new DataColumn("CHECKTYPE", typeof(string));
        _col.AllowDBNull = true;
        _col.DefaultValue = "I";
        _customDt.Columns.Add(_col);


        _col = new DataColumn("City", typeof(string));
        _col.AllowDBNull = true;
        _col.DefaultValue = DBNull.Value;
        _customDt.Columns.Add(_col);


        _col = new DataColumn("USERID", typeof(UInt64));
        _col.AllowDBNull = true;
        _col.DefaultValue = DBNull.Value;
        _customDt.Columns.Add(_col);

        return _customDt;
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
            dt = LCS.GetCities(DAL.GetConnection(), "001", StateHelper.userid, true);
        }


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

}