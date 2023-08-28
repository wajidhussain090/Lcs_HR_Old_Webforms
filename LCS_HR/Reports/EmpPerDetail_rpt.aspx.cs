using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;

public partial class EmpPerDetail_rpt : Page
{
    string _empNo = "";
    int _export = 0;
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Detail";
        DataRow dr = LCS.checkrights("004", "001", "005");page_id = "004001005";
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
        //tab1BtnSave.Enabled = false;
        //tab1BtnUpdate.Enabled = false;
        //tab1BtnDelete.Enabled = false;



        //if (Editmode.Value == "0")
        //{
        //    if (StateHelper.Insert == "1")
        //    {
        //        tab1BtnSave.Enabled = true;

        //    }
        //}
        //else
        //{
        //    if (StateHelper.Update == "1")
        //    {
        //        tab1BtnUpdate.Enabled = true;
        //        tb2BtnUpdate.Enabled = true;
        //        tab3BtnUpdate.Enabled = true;
        //        tab4BtnUpdate.Enabled = true;
        //    }
        //    if (StateHelper.Delete == "1")
        //    {
        //        tab1BtnDelete.Enabled = true;
        //        tb2BtnDelete.Enabled = true;
        //        tab3BtnDelete.Enabled = true;
        //        tab4BtnDelete.Enabled = true;
        //    }
        //}
    }

    #endregion

    protected void tab1BtnReset_Click(object sender, EventArgs e)
    {
        StateHelper.QueryCondition = null;
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void tab1BtnSave_Click(object sender, EventArgs e)
    {
        try
        {
            string criteria = "''";
            StringBuilder sqlQuery = new StringBuilder();
            sqlQuery.Append(@"

    SELECT 
    empDet.EMP_NO,
    empDet.APPOINT_DATE,
    empDet.LEFT_DATE,
    empDet.NAME,
    empDet.F_NAME,
    (CASE empDet.MARITAL_STATUS
        WHEN 'S' THEN 'Single'
        ELSE 'Married'
    END) MARITAL_STATUS,
    (CASE empDet.GENDER
        WHEN 'M' THEN 'Male'
        ELSE 'Female'
    END) GENDER,
    empDet.P_ADDRESS_1,
    (SELECT 
            c.FullName
        FROM
            hr_country c
        WHERE
            c.Code = empDet.P_COUNTRY_CODE
        LIMIT 0 , 1) P_COUNTRY_CODE,
    (SELECT 
            c.FullName
        FROM
            hr_city c
        WHERE
            c.Code = empDet.P_CITY_CODE
        LIMIT 0 , 1) P_CITY_CODE,
    (SELECT 
            dep.FullName
        FROM
            hr_employeedepartmentdetails depDet
                INNER JOIN
            hr_department dep ON depDet.DeptCode = dep.Code
        WHERE
            depDet.ToDate IS NULL
                AND emp_no = empDet.emp_no
        LIMIT 0 , 1) department,
    empDet.P_PHONE,
    empDet.T_ADDRESS_1,
    empDet.T_ADDRESS_2,
    (SELECT 
            c.FullName
        FROM
            hr_city c
        WHERE
            c.Code = empDet.T_CITY_CODE
        LIMIT 0 , 1) T_CITY_CODE,
    (SELECT 
            c.FullName
        FROM
            hr_country c
        WHERE
            c.Code = empDet.T_COUNTRY_CODE
        LIMIT 0 , 1) T_COUNTRY_CODE,
    empDet.T_PHONE,
    empDet.CELL_CONTACT_1,
    empDet.CELL_CONTACT_2,
    empDet.EMERG_CONTACT_1,
    empDet.EMERG_CONTACT_2,
    empDet.RELIGION,
    empDet.NATIONALITY,
    empDet.NIC_NO,
    empDet.BLOOD_GRP,
    empDet.NTN_NO,
    empDet.EOBI_NO,
    empDet.BIRTH_DATE,
    (SELECT 
            c.FullName
        FROM
            hr_country c
        WHERE
            c.Code = empDet.BIRTH_COUNTRY_CODE
        LIMIT 0 , 1) BIRTH_COUNTRY_CODE,
    (SELECT 
            c.FullName
        FROM
            hr_city c
        WHERE
            c.Code = empDet.BIRTH_CITY_CODE
        LIMIT 0 , 1) BIRTH_CITY_CODE,
    (CASE empDet.EMP_STATUS
        WHEN 'A' THEN 'Active'
        ELSE 'Inactive'
    END) EMP_STATUS,
    empDet.MOTHER_TONGUE,
    empDet.MARRIAGE_DATE,
    empDet.RETIREMENT_DATE,
    empDet.EMAIL_ADD,
    empDet.MARK_OF_ID,
    empDet.PASSPORT_NO,
    empDet.PAYROLL_START_DATE,
    (SELECT 
            empTyp.FullName
        FROM
            hr_employeetype empTyp
        WHERE
            empTyp.code = empDet.EMPLOYEE_TYPE) EMPLOYEE_TYPE,
    empDet.Comments,
    empDet.photo,
    empDet.attandanceid
FROM
    hr_employeepersonaldetail empDet where empDet.emp_no=@emp_no
    ");
            List<MySqlParameter> _parameters = new List<MySqlParameter>();
            _parameters.Add(new MySqlParameter("@emp_no", _empNo));



            sqlQuery.Append(@";SELECT 
    Emp_No,
    sno,
    DiseaseName,
    DiagnosticDetail,
    Checkup_HospitalName,
    FromDate,
    ToDate
FROM
    hr_employeemedical where emp_no=@emp_no ");


            sqlQuery.Append(@";SELECT 
    Emp_No,
    sno, 
    DegreeTitle,
    Area,
    InstitutionName,
    InstitutionType,
    FromDate,
    ToDate,
    Grade,
    Status
FROM
    hr_employeeeducation where emp_no=@emp_no ");

            sqlQuery.Append(@";SELECT 
    Emp_No, sno, OrganizationName, Designation, FromDate, ToDate
FROM
    hr_employeeexperience where emp_no=@emp_no ");

            sqlQuery.Append(";");


            DataSet _fetchedData = DAL.ExecuteDataset(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());




            ReportsClass rptClass = new ReportsClass(
                _fetchedData.Tables[0].Copy(),
                @"Rpts\empDet_rpt.rpt",
                "Employee Details",
                "Leopards Courier Service Pvt. Ltd",
                (Export)_export,
                Response
                );
            _fetchedData.Tables.RemoveAt(0);

            /* Setting Sub Reports DataSources */
            _fetchedData.Tables[0].TableName = "empMedicals";
            _fetchedData.Tables[1].TableName = "empEducations";
            _fetchedData.Tables[2].TableName = "ExperienceSubReport";
            rptClass.SubReports = _fetchedData;
            rptClass.Criteria = criteria;

            /* Supressing controls */
            rptClass.SuppressedControls.Add("lblReportCriteria");
            rptClass.SuppressedControls.Add("txtCriterial");
            rptClass.SuppressedControls.Add("lblCriterialColon");

            rptClass.PrintReport();


        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred ", true);
        }

    }


    protected void tab2Dg1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            Label fromDate = (Label)e.Row.FindControl("lblFromDate");
            Label toDate = (Label)e.Row.FindControl("lblToDate");


            if (fromDate != null && toDate != null)
            {
                if (!string.IsNullOrEmpty(fromDate.Text) && !string.IsNullOrEmpty(toDate.Text))
                {
                    fromDate.Text = DateTime.Parse(fromDate.Text.Trim()).ToString("dd/MM/yyyy");
                    toDate.Text = DateTime.Parse(toDate.Text.Trim()).ToString("dd/MM/yyyy");
                }
            }

        }

    }


    private void SetTab2GridColumns()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("OrganizationName", typeof(string)));
        dt.Columns.Add(new DataColumn("Designation", typeof(string)));
        dt.Columns.Add(new DataColumn("FromDate", typeof(string)));
        dt.Columns.Add(new DataColumn("ToDate", typeof(string)));
        dt.Columns.Add(new DataColumn("ReasonForLeaving", typeof(string)));
        dt.Columns.Add(new DataColumn("Comments", typeof(string)));
        dt.Rows.Add(dt.NewRow());

        //Store the DataTable in ViewState
        Session[page_id] = dt;
        tab2Dg1.DataSource = dt;
        tab2Dg1.DataBind();
        tab2Dg1.Rows[0].Visible = false;
        tab2Dg1.Rows[0].Controls.Clear();
    }

    protected void Page_Load(object sender, EventArgs e)
    {

        if (StateHelper.userid != null)
        {
            pnlmessage.Visible = false;
            try
            {
                var queryCollection = Request.QueryString;

                if (queryCollection.HasKeys())
                {

                    if (queryCollection.GetKey(0).Equals("empID", StringComparison.InvariantCultureIgnoreCase))
                    {
                        _empNo = queryCollection.Get(0);

                        int tempInt;
                        if (queryCollection.GetKey(1).Equals("export", StringComparison.InvariantCultureIgnoreCase))
                        {

                            if (int.TryParse(queryCollection.Get(1), out tempInt))
                            {
                                _export = tempInt;
                            }

                        }
                    }
                }
                if (!IsPostBack)
                {
                    SetTab2GridColumns();
                    GetData();
                    tab1BtnSave.Enabled = true;
                    tab1BtnUpdate.Enabled = true;
                }





            }
            catch
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "abc", "alert('Closing current Windows.')", true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Close", "window.close();", true);

            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "abc", "alert('Closing current Windows.')", true);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Close", "window.close();", true);

        }



    }
    protected void Reset()
    {
        Session[page_id] = null;
        StateHelper.QueryCondition = null;


        SetInitialExperienceColumns();
        SetInitialEducationColumns();
        SetInitialMedicalColumns();
        ResetPersonalDetailsTab();
    }

    internal void GetData()
    {
        try
        {

            DataTable employeePersonalData = new DataTable();
            DataTable employeeExperienceData = new DataTable();
            DataTable employeeEducationData = new DataTable();
            DataTable employeeMedicalData = new DataTable();
            DataTable employeeDepartmentData = new DataTable();

            //_empNo = StateHelper.QueryCondition;
            using (var con = DAL.GetConnection())
            {
                ///#### Set Head Values
                string sqlQueryPersonalDetail = @"SELECT 
  empDet.EMP_NO,
  empDet.APPOINT_DATE,
  empDet.LEFT_DATE,
  empDet.NAME,
  empDet.F_NAME,
  empDet.MARITAL_STATUS,
  empDet.GENDER,
  empDet.P_ADDRESS_1,  
  (select c.FullName from hr_country c where c.Code=empDet.P_COUNTRY_CODE limit 0,1)P_COUNTRY_CODE,
  (select c.FullName  from hr_city c where c.Code=empDet.P_CITY_CODE limit 0,1)P_CITY_CODE,
  empDet.P_PHONE,
  empDet.T_ADDRESS_1,
  empDet.T_ADDRESS_2,
  (select c.FullName  from hr_city c where c.Code=empDet.T_CITY_CODE limit 0,1)T_CITY_CODE,
  (select c.FullName from hr_country c where c.Code=empDet.T_COUNTRY_CODE limit 0,1)T_COUNTRY_CODE,
  empDet.T_PHONE,
  empDet.CELL_CONTACT_1,
  empDet.CELL_CONTACT_2,
  empDet.EMERG_CONTACT_1,
  empDet.EMERG_CONTACT_2,
  empDet.RELIGION,
  empDet.NATIONALITY,
  empDet.NIC_NO,
  empDet.BLOOD_GRP,
  empDet.NTN_NO,
  empDet.EOBI_NO,
  empDet.BIRTH_DATE,
  (select c.FullName from hr_country c where c.Code=empDet.BIRTH_COUNTRY_CODE limit 0,1)BIRTH_COUNTRY_CODE,
  (select c.FullName  from hr_city c where c.Code=empDet.BIRTH_CITY_CODE limit 0,1)BIRTH_CITY_CODE,
  empDet.EMP_STATUS,
  empDet.MOTHER_TONGUE,
  empDet.MARRIAGE_DATE,
  empDet.RETIREMENT_DATE,
  empDet.EMAIL_ADD,
  empDet.MARK_OF_ID,
  empDet.PASSPORT_NO,
  empDet.PAYROLL_START_DATE,
  (select empTyp.FullName from hr_employeetype empTyp where empTyp.code=empDet.EMPLOYEE_TYPE)EMPLOYEE_TYPE,
  empDet.Comments,
empDet.photo  ,
empDet.attandanceid
FROM
  hr_employeepersonaldetail empDet
where EMP_NO=@EMP_NO

";

                employeePersonalData = DAL.ExecuteDataTable(con, CommandType.Text, sqlQueryPersonalDetail, new MySqlParameter("@EMP_NO", _empNo));
                if (employeePersonalData.Rows.Count > 0 && employeePersonalData != null)
                {
                    if (employeePersonalData.Rows[0]["EMP_NO"] != DBNull.Value)
                    {

                        tab1TxtEmployeeNo.Text = employeePersonalData.Rows[0]["EMP_NO"].ToString();
                    }



                    if (employeePersonalData.Rows[0]["APPOINT_DATE"] != DBNull.Value)
                    {

                        lblAppointDate.Text = Convert.ToDateTime(employeePersonalData.Rows[0]["APPOINT_DATE"]).ToString("dd/MM/yyyy");

                    }

                    if (employeePersonalData.Rows[0]["LEFT_DATE"] != DBNull.Value)
                    {
                        lblLeftDate.Text = Convert.ToDateTime(employeePersonalData.Rows[0]["LEFT_DATE"]).ToString("dd/MM/yyyy");
                    }

                    if (employeePersonalData.Rows[0]["NAME"] != DBNull.Value)
                    {
                        lblName.Text = employeePersonalData.Rows[0]["NAME"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["F_NAME"] != DBNull.Value)
                    {
                        lblFatherName.Text = employeePersonalData.Rows[0]["F_NAME"].ToString(); ;
                    }
                    if (employeePersonalData.Rows[0]["MARITAL_STATUS"] != DBNull.Value)
                    {
                        lblMaritalStatus.Text = employeePersonalData.Rows[0]["MARITAL_STATUS"].ToString().Equals("S", StringComparison.InvariantCultureIgnoreCase) ? "Single" : "Married";
                        if (employeePersonalData.Rows[0]["MARITAL_STATUS"].ToString() == "S")
                        {
                            lblMarriageDate.Text = string.Empty;
                        }
                        else
                        {
                            if (employeePersonalData.Rows[0]["MARRIAGE_DATE"] != DBNull.Value)
                            {
                                lblMarriageDate.Text = Convert.ToDateTime(employeePersonalData.Rows[0]["MARRIAGE_DATE"]).ToString("dd/MM/yyyy");
                            }


                        }

                    }
                    if (employeePersonalData.Rows[0]["GENDER"] != DBNull.Value)
                    {
                        lblGender.Text = employeePersonalData.Rows[0]["GENDER"].ToString() == "M" ? "Male" : "Female";
                    }
                    if (employeePersonalData.Rows[0]["P_ADDRESS_1"] != DBNull.Value)
                    {
                        lblPAddress1.Text = employeePersonalData.Rows[0]["P_ADDRESS_1"].ToString();
                    }
                    //if (employeePersonalData.Rows[0]["P_ADDRESS_2"] != DBNull.Value)
                    //{
                    //    tab1TxtPAddress2.Text = employeePersonalData.Rows[0]["P_ADDRESS_2"].ToString();
                    //}
                    if (employeePersonalData.Rows[0]["P_COUNTRY_CODE"] != DBNull.Value)
                    {
                        lblPcountry.Text = employeePersonalData.Rows[0]["P_COUNTRY_CODE"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["P_CITY_CODE"] != DBNull.Value)
                    {
                        lblPCity.Text = employeePersonalData.Rows[0]["P_CITY_CODE"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["P_PHONE"] != DBNull.Value)
                    {
                        lblPphoneNo.Text = employeePersonalData.Rows[0]["P_PHONE"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["T_ADDRESS_1"] != DBNull.Value)
                    {
                        //lblTAddress1.Text = employeePersonalData.Rows[0]["T_ADDRESS_1"].ToString();

                    }
                    if (employeePersonalData.Rows[0]["T_ADDRESS_2"] != DBNull.Value)
                    {
                        lblTAddress2.Text = employeePersonalData.Rows[0]["T_ADDRESS_2"].ToString();
                    }

                    if (employeePersonalData.Rows[0]["T_COUNTRY_CODE"] != DBNull.Value)
                    {
                        lblTempCountry.Text = employeePersonalData.Rows[0]["T_COUNTRY_CODE"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["T_CITY_CODE"] != DBNull.Value)
                    {

                        lblTCity.Text = employeePersonalData.Rows[0]["T_CITY_CODE"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["T_PHONE"] != DBNull.Value)
                    {
                        lblTPhoneNo.Text = employeePersonalData.Rows[0]["T_PHONE"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["CELL_CONTACT_1"] != DBNull.Value)
                    {
                        lblCellContact1.Text = employeePersonalData.Rows[0]["CELL_CONTACT_1"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["CELL_CONTACT_2"] != DBNull.Value)
                    {
                        lblCellContact2.Text = employeePersonalData.Rows[0]["CELL_CONTACT_2"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["EMERG_CONTACT_1"] != DBNull.Value)
                    {
                        lblEmergencyContactNo1.Text = employeePersonalData.Rows[0]["EMERG_CONTACT_1"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["EMERG_CONTACT_2"] != DBNull.Value)
                    {
                        lblEmergencyContactNo2.Text = employeePersonalData.Rows[0]["EMERG_CONTACT_2"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["RELIGION"] != DBNull.Value)
                    {
                        lblRelegion.Text = employeePersonalData.Rows[0]["RELIGION"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["NATIONALITY"] != DBNull.Value)
                    {
                        lblNationality.Text = employeePersonalData.Rows[0]["NATIONALITY"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["NIC_NO"] != DBNull.Value)
                    {
                        lblNIC.Text = employeePersonalData.Rows[0]["NIC_NO"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["BLOOD_GRP"] != DBNull.Value)
                    {
                        lblBloodGroup.Text = employeePersonalData.Rows[0]["BLOOD_GRP"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["NTN_NO"] != DBNull.Value)
                    {
                        lblNtnNo.Text = employeePersonalData.Rows[0]["NTN_NO"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["EOBI_NO"] != DBNull.Value)
                    {
                        lblEobiNo.Text = employeePersonalData.Rows[0]["EOBI_NO"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["BIRTH_DATE"] != DBNull.Value)
                    {
                        lblBirthDate.Text = Convert.ToDateTime(employeePersonalData.Rows[0]["BIRTH_DATE"]).ToString("dd/MM/yyyy");
                    }

                    if (employeePersonalData.Rows[0]["BIRTH_COUNTRY_CODE"] != DBNull.Value)
                    {
                        lblBirthCountry.Text = employeePersonalData.Rows[0]["BIRTH_COUNTRY_CODE"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["BIRTH_CITY_CODE"] != DBNull.Value)
                    {

                        lblBirthCity.Text = employeePersonalData.Rows[0]["BIRTH_CITY_CODE"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["EMP_STATUS"] != DBNull.Value)
                    {
                        lblEmployeeStatus.Text = employeePersonalData.Rows[0]["EMP_STATUS"].ToString().Equals("A", StringComparison.InvariantCultureIgnoreCase) ? "Active" : "Inactive";
                    }
                    if (employeePersonalData.Rows[0]["MOTHER_TONGUE"] != DBNull.Value)
                    {
                        lblMotherTongue.Text = employeePersonalData.Rows[0]["MOTHER_TONGUE"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["MARRIAGE_DATE"] != DBNull.Value)
                    {
                        lblMarriageDate.Text = Convert.ToDateTime(employeePersonalData.Rows[0]["MARRIAGE_DATE"]).ToString("dd/MM/yyyy");
                    }

                    if (employeePersonalData.Rows[0]["RETIREMENT_DATE"] != DBNull.Value)
                    {
                        lblRetirementDate.Text = Convert.ToDateTime(employeePersonalData.Rows[0]["RETIREMENT_DATE"]).ToString("dd/MM/yyyy");

                    }

                    if (employeePersonalData.Rows[0]["EMAIL_ADD"] != DBNull.Value)
                    {
                        lblEmailAddress.Text = employeePersonalData.Rows[0]["EMAIL_ADD"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["MARK_OF_ID"] != DBNull.Value)
                    {
                        lblMarkOfId.Text = employeePersonalData.Rows[0]["MARK_OF_ID"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["PASSPORT_NO"] != DBNull.Value)
                    {
                        lblPassportNo.Text = employeePersonalData.Rows[0]["PASSPORT_NO"].ToString();
                    }

                    if (employeePersonalData.Rows[0]["PAYROLL_START_DATE"] != DBNull.Value)
                    {
                        lblPayrollStartDate.Text = Convert.ToDateTime(employeePersonalData.Rows[0]["PAYROLL_START_DATE"]).ToString("dd/MM/yyyy");
                    }

                    if (employeePersonalData.Rows[0]["EMPLOYEE_TYPE"] != DBNull.Value)
                    {
                        lblEmployeeType.Text = employeePersonalData.Rows[0]["EMPLOYEE_TYPE"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["Comments"] != DBNull.Value)
                    {
                        lblComments.Text = employeePersonalData.Rows[0]["Comments"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["photo"] != DBNull.Value)
                    {

                        imgSignature.Src = "data:image/jpeg;base64," + Convert.ToBase64String((byte[])employeePersonalData.Rows[0]["photo"]);


                    }
                    else
                    {
                        imgSignature.Src = "";
                    }
                    if (employeePersonalData.Rows[0]["attandanceid"] != DBNull.Value)
                    {
                        lblAttendenceCode.Text = employeePersonalData.Rows[0]["attandanceid"].ToString();
                    }



                    /* Getting Employee Experience Records */
                    string sqlQueryEmployeeExperience = @"SELECT   
  OrganizationName,
  Designation,
  FromDate,
  ToDate,
  ReasonForLeaving  
FROM
  hr_employeeexperience 
                    WHERE 	Emp_No='" + _empNo + "'";

                    employeeExperienceData = DAL.ExecuteDataTable(con, CommandType.Text, sqlQueryEmployeeExperience, new MySqlParameter("@Emp_No", _empNo));
                    if (employeeExperienceData.Rows.Count > 0)
                    {
                        tab2Dg1.DataSource = employeeExperienceData;
                        tab2Dg1.DataBind();

                    }
                    Session[page_id] = employeeExperienceData;


                    /* Getting Employee Education Details */


                    string sqlQueryEmployeeEducation = @"SELECT   
  empEdu.DegreeTitle,
  empEdu.Area,
  empEdu.InstitutionName,
  empEdu.InstitutionType,
  empCount.FullName countryName,
  empCit.FullName cityName,
  FromDate,
  empEdu.ToDate,
  empEdu.Grade,
  empEdu.Status 
FROM
  hr_employeeeducation empEdu left join hr_country  empCount on empEdu.CountryCode=empCount.Code
  left join hr_city empCit on empEdu.CityCode=empCit.Code

where empEdu.Emp_No=@Emp_No
";
                    employeeEducationData = DAL.ExecuteDataTable(con, CommandType.Text, sqlQueryEmployeeEducation, new MySqlParameter("@Emp_No", _empNo));


                    if (employeeEducationData != null)
                    {
                        if (employeeEducationData.Rows.Count == 0)
                        {
                            SetInitialEducationColumns();
                        }
                        else
                        {

                            ViewState["educationGridData"] = employeeEducationData;
                        }
                        tab3EducationGrid.DataSource = employeeEducationData;
                        tab3EducationGrid.DataBind();
                    }


                    /* Getting Employee Medical Records */

                    string sqlQueryEmployeeMedical = @"SELECT   
  DiseaseName,  
  FromDate,
  ToDate,
  Checkup_HospitalName,
  Checkup_DoctorName 
FROM
  hr_employeemedical 
where Emp_No=@Emp_No
";
                    employeeMedicalData = DAL.ExecuteDataTable(con, CommandType.Text, sqlQueryEmployeeMedical, new MySqlParameter("@Emp_No", _empNo));


                    if (employeeMedicalData != null)
                    {
                        if (employeeMedicalData.Rows.Count == 0)
                        {
                            SetInitialMedicalColumns();
                        }
                        else
                        {

                            ViewState["MedicalData"] = employeeMedicalData;
                        }
                        tab4MedicalGrid.DataSource = employeeMedicalData;
                        tab4MedicalGrid.DataBind();
                    }

                    /* Getting Employee Department */

                    string departmentQuery = @"SELECT 
  empDep.FullName  
FROM
    hr_employeedepartmentdetails empDepDet
        INNER JOIN
    hr_department empDep ON empDepDet.DeptCode = empDep.Code
where empDepDet.Emp_No=@Emp_No
order by empDepDet.code desc limit 1;
";
                    employeeDepartmentData = DAL.ExecuteDataTable(con, CommandType.Text, departmentQuery, new MySqlParameter("@Emp_No", _empNo));

                    if (employeeDepartmentData != null)
                    {
                        if (employeeDepartmentData.Rows.Count > 0)
                        {
                            if (employeeDepartmentData.Rows[0]["FullName"] != DBNull.Value)
                            {
                                lblDepartment.Text = employeeDepartmentData.Rows[0]["FullName"].ToString();
                            }
                        }
                    }
                    buttonscheck();
                }
            }
        }

        catch (Exception ex)
        {
            throw new ArgumentException("Error while fetching data.", ex);

        }

    }
    private void SetInitialEducationColumns()
    {


        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("DegreeTitle", typeof(string)));
        dt.Columns.Add(new DataColumn("Area", typeof(string)));
        dt.Columns.Add(new DataColumn("InstitutionName", typeof(string)));
        dt.Columns.Add(new DataColumn("InstitutionType", typeof(string)));
        dt.Columns.Add(new DataColumn("countryName", typeof(string)));
        dt.Columns.Add(new DataColumn("cityName", typeof(string)));
        dt.Columns.Add(new DataColumn("FromDate", typeof(string)));
        dt.Columns.Add(new DataColumn("ToDate", typeof(string)));
        dt.Columns.Add(new DataColumn("Grade", typeof(string)));
        dt.Columns.Add(new DataColumn("Status", typeof(string)));

        dt.Rows.Add(dt.NewRow());

        //Store the DataTable in ViewState
        ViewState["educationGridData"] = dt;
        tab3EducationGrid.DataSource = dt;
        tab3EducationGrid.DataBind();
        tab3EducationGrid.Rows[0].Visible = false;
        tab3EducationGrid.Rows[0].Controls.Clear();
    }
    protected void SetInitialExperienceColumns()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("OrganizationName", typeof(string)));
        dt.Columns.Add(new DataColumn("Designation", typeof(string)));
        dt.Columns.Add(new DataColumn("FromDate", typeof(string)));
        dt.Columns.Add(new DataColumn("ToDate", typeof(string)));
        dt.Columns.Add(new DataColumn("ReasonForLeaving", typeof(string)));

        dt.Rows.Add(dt.NewRow());

        //Store the DataTable in ViewState
        Session[page_id] = dt;
        tab2Dg1.DataSource = dt;
        tab2Dg1.DataBind();
        tab2Dg1.Rows[0].Visible = false;
        tab2Dg1.Rows[0].Controls.Clear();

    }

    private void SetInitialMedicalColumns()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("DiseaseName", typeof(string)));
        dt.Columns.Add(new DataColumn("FromDate", typeof(string)));
        dt.Columns.Add(new DataColumn("ToDate", typeof(string)));
        dt.Columns.Add(new DataColumn("Checkup_HospitalName", typeof(string)));
        dt.Columns.Add(new DataColumn("Checkup_DoctorName", typeof(string)));
        dt.Rows.Add(dt.NewRow());

        //Store the DataTable in ViewState
        ViewState["MedicalData"] = dt;
        tab4MedicalGrid.DataSource = dt;
        tab4MedicalGrid.DataBind();
        tab4MedicalGrid.Rows[0].Visible = false;
        tab4MedicalGrid.Rows[0].Controls.Clear();
    }
    protected void dg1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if (Session[page_id] != null)
            {
                DataTable _dataTable = (DataTable)Session[page_id];
                if (_dataTable != null)
                {
                    if (_dataTable.Rows.Count > 0)
                    {
                        tab2Dg1.PageIndex = e.NewPageIndex;
                        tab2Dg1.DataSource = _dataTable;
                        tab2Dg1.DataBind();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error.", true);
        }

    }

    protected void tabBtnBAck_Click(object sender, EventArgs e)
    {

        StateHelper.QueryCondition = null;
        Response.Redirect("EmployeeHead.aspx", false); Context.ApplicationInstance.CompleteRequest();
    }

    protected void ResetPersonalDetailsTab()
    {

        if (StateHelper.QueryCondition != null)
        {
            tab1TxtEmployeeNo.Text = _empNo;
        }
        else
        {
            tab1TxtEmployeeNo.Text = "Auto Generated";

        }
        imgSignature.Src = "";
    }


    protected void tab3EducationGrid_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label fromDate = (Label)e.Row.FindControl("lblFromDate");
            Label toDate = (Label)e.Row.FindControl("lblToDate");


            if (fromDate != null && toDate != null)
            {
                if (!string.IsNullOrEmpty(fromDate.Text) && !string.IsNullOrEmpty(toDate.Text))
                {
                    fromDate.Text = DateTime.Parse(fromDate.Text.Trim()).ToString("dd/MM/yyyy");
                    toDate.Text = DateTime.Parse(toDate.Text.Trim()).ToString("dd/MM/yyyy");
                }
            }
        }
    }
    protected void tab4MedicalGrid_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label fromDate = (Label)e.Row.FindControl("lblFromDate");
            Label toDate = (Label)e.Row.FindControl("lblToDate");


            if (fromDate != null && toDate != null)
            {
                if (!string.IsNullOrEmpty(fromDate.Text) && !string.IsNullOrEmpty(toDate.Text))
                {
                    fromDate.Text = DateTime.Parse(fromDate.Text.Trim()).ToString("dd/MM/yyyy");
                    toDate.Text = DateTime.Parse(toDate.Text.Trim()).ToString("dd/MM/yyyy");
                }
            }
        }
    }



    protected void tab3EducationGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if (ViewState["educationGridData"] != null)
            {
                DataTable _dataTable = ((DataTable)ViewState["educationGridData"]).Copy();
                if (_dataTable != null)
                {
                    if (_dataTable.Rows.Count > 0)
                    {
                        tab3EducationGrid.PageIndex = e.NewPageIndex;
                        tab3EducationGrid.DataSource = _dataTable;
                        tab3EducationGrid.DataBind();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.", true);
        }

    }
    protected void tab2Dg1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if (Session[page_id] != null)
            {
                DataTable _dataTable = ((DataTable)(Session[page_id])).Copy();
                if (_dataTable != null)
                {
                    if (_dataTable.Rows.Count > 0)
                    {
                        tab2Dg1.PageIndex = e.NewPageIndex;
                        tab2Dg1.DataSource = _dataTable;
                        tab2Dg1.DataBind();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.", true);
        }
    }
    protected void tab4MedicalGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if (ViewState["MedicalData"] != null)
            {
                DataTable _dataTable = ((DataTable)ViewState["MedicalData"]).Copy();
                if (_dataTable != null)
                {
                    if (_dataTable.Rows.Count > 0)
                    {
                        tab4MedicalGrid.PageIndex = e.NewPageIndex;
                        tab4MedicalGrid.DataSource = _dataTable;
                        tab4MedicalGrid.DataBind();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.", true);
        }
    }
    protected void tab1BtnUpdate_Click(object sender, EventArgs e)
    {
        //this.ClientScript.RegisterClientScriptBlock(this.GetType(), "Close", "window.close();", true);
    }
}
