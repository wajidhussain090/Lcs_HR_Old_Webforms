using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.IO;
using AjaxControlToolkit;
using System.Drawing.Imaging;
using System.Web.Services;
using OfficeOpenXml;
using System.Globalization;

public partial class EmployeeDetail : Page
{

    #region DataMember
    string _empNo = "";
    string msg = "";
    private List<BulkHoldEmpSalries> EmpHoldSalryList = new List<BulkHoldEmpSalries>();
    private List<BulkBindEmpWalletNo> EmpWalletNoList = new List<BulkBindEmpWalletNo>();
    //static bool  IsChangeCity = false;
    //static bool  IsChangeLocation = false;
    static int EmpPCountryCodeInDB = 0;
    static int EmpPCompanyCodeInDB = 0;
    static int EmpDivIDInDB = 0;
    static int EmpBUIDInDB = 0;
    static string EmpDeptIDInDB = string.Empty;
    static string EmpDesigIDInDB = string.Empty;
    static string EmpPCityCodeInDB = string.Empty;
    static int EmpPLocCodeInDB = 0;

    string page_id = "";
    #endregion
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Detail";
        DataRow dr = LCS.checkrights("002", "002", "007"); page_id = "002002007";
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

        tab6.Visible = StateHelper.isAdmin != null && StateHelper.isAdmin == "1" ? true : false;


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
            if (msg.Length == 25 || msg.Length == 27)
            {
                color = "success";
                pnlmessage.InnerHtml = "<div class='" + color + "'><div class='message-box-wrap'><strong>Success! </strong>" + msg + "</div></div>";
            }
            else
            {
                color = "notice";
                pnlmessage.InnerHtml = "<div class='" + color + "'><div class='message-box-wrap'><strong>Notice! </strong>" + msg + "</div></div>";
            }
        }
        pnlmessage.Visible = true;
    }
    protected void buttonscheck()
    {
        tab1BtnSave.Enabled = false;
        tab1BtnUpdate.Enabled = false;
        tab1BtnDelete.Enabled = false;


        tb2BtnSave.Enabled = false;
        tb2BtnUpdate.Enabled = false;
        tb2BtnDelete.Enabled = false;

        tab3BtnSave.Enabled = false;
        tab3BtnUpdate.Enabled = false;
        tab3BtnDelete.Enabled = false;


        tab4BtnSave.Enabled = false;
        tab4BtnUpdate.Enabled = false;
        tab4BtnDelete.Enabled = false;

        TabSupDocsBtnSave.Enabled = false;
        TabSupDocsBtnUpdate.Enabled = false;
        TabSupDocsBtnDelete.Enabled = false;


        if (Editmode.Value == "0")
        {
            if (new List<string> { "135", "125", "163" }.Contains(StateHelper.userid))
            {
                if (StateHelper.Insert == "1")
                {
                    tab1BtnSave.Enabled = true;
                    tb2BtnSave.Enabled = true;
                    tab3BtnSave.Enabled = true;
                    tab4BtnSave.Enabled = true;
                    TabSupDocsBtnSave.Enabled = true;
                }

            }
        }
        else
        {
            if (StateHelper.Update == "1")
            {
                tab1BtnUpdate.Enabled = true;
                tb2BtnUpdate.Enabled = true;
                tab3BtnUpdate.Enabled = true;
                tab4BtnUpdate.Enabled = true;
                TabSupDocsBtnUpdate.Enabled = true;
            }
            if (StateHelper.Delete == "1")
            {
                tab1BtnDelete.Enabled = true;
                tb2BtnDelete.Enabled = true;
                tab3BtnDelete.Enabled = true;
                tab4BtnDelete.Enabled = true;
                TabSupDocsBtnDelete.Enabled = true;
            }
        }
    }

    #endregion
    #region Tab1 Region
    protected void tab1BtnReset_Click(object sender, EventArgs e)
    {
        ViewState["empNo"] = null;
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void tab1BtnDelete_Click(object sender, EventArgs e)
    {
        try
        {
            using (var _connection = DAL.GetConnection())
            {
                string deleteQuery = @"DELETE FROM hr_employeepersonaldetail WHERE EMP_NO = @EMP_NO ";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@EMP_NO",tab1TxtEmployeeNo.Text.Trim())
                        };

                if (LCS.CheckReferences("hr_employeepersonaldetail", new Dictionary<string, object> { { "EMP_NO", ViewState["empNo"].ToString() } }))
                {
                    throw new ArgumentException("Cannot delete selected record.");
                }

                int noOfRowsDeleted = DAL.ExecuteNonQuery(_connection, CommandType.Text, deleteQuery, paramaters);

                if (noOfRowsDeleted == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }

                Reset();
                buttonscheck();
                MainTabContainer.ActiveTabIndex = 0;
                message("Record deleted successfully", false);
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
    protected void tab1BtnSave_Click(object sender, EventArgs e)
    {
        string glcode = "";
        MySqlTransaction trans_personaldetail = null;
        // MySqlTransaction trans_COA = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                trans_personaldetail = con.BeginTransaction();

                //      ValidatePageForTab1InsertProcedure(con);
                string _empNo = "";
                string rawNIC = tab1TxtNIC.Text;

                if (ddlProbstatus.SelectedValue == "T")
                {
                    _empNo = new string(rawNIC.Where(char.IsDigit).ToArray());

                }
                else
                {
                    _empNo = LCS.EmployeeDetailGetID("hr_employeepersonaldetail", "EMP_NO");
                }
                string _empDepartmentDetailCode = LCS.GetID("hr_employeedepartmentdetails", "code");
                string _empdesignationCode = LCS.GetID("hr_employeejobdetails", "code");

                #region OldQuery

                string _insertQuery = @"INSERT INTO hr_employeepersonaldetail 
 
                                VALUES
                                  (
                                    @EMP_NO,
                                    @APPOINT_DATE,
                                    @LEFT_DATE,
                                    @NAME,
                                    @F_NAME,
                                    @MARITAL_STATUS,
                                    @GENDER,
                                    @P_ADDRESS_1,
                                @P_ADDRESS_2,
                                    @P_COUNTRY_CODE,
                                    @P_CITY_CODE,
                                    @P_PHONE,
                                    @T_ADDRESS_1,
                                    @T_ADDRESS_2,
                                    @T_CITY_CODE,
                                    @T_COUNTRY_CODE,
                                    @T_PHONE,
                                    @CELL_CONTACT_1,
                                    @CELL_CONTACT_2,
                                    @EMERG_CONTACT_1,
                                    @EMERG_CONTACT_2,
                                    @RELIGION,
                                    @NATIONALITY,
                                    @NIC_NO,
                                    @BLOOD_GRP,
                                    @NTN_NO,
                                    @EOBI_NO,
                                    @BIRTH_DATE,
                                    @BIRTH_COUNTRY_CODE,
                                    @BIRTH_CITY_CODE,
                                    @EMP_STATUS,
                                    @MOTHER_TONGUE,
                                    @MARRIAGE_DATE,
                                    @RETIREMENT_DATE,
                                    @EMAIL_ADD,
                                    @MARK_OF_ID,
                                    @PASSPORT_NO,
                                    @PAYROLL_START_DATE,
                                    @EMPLOYEE_TYPE,
                                    @Comments,
                                    @CreatedBy,
                                    @Created_Date,
                                    @UpdatedBy,
                                    @Updated_Date,
                                @photo,
                                @attandanceid,
                                @glcode,
                                @dual_job_approve,
                                @generate_salary,
                                @emp_replace,
                                @Emp_WalletNumber,
                                @IsConfirmed,
                                @IsAllowWFH,
                                @jobMode,                              
                                @ThirdPartyID,
                                @Is_Executive,
                                0,

0.0,
0.0,
0.0,
0.0,
0.0,
0.0,
@Is_Temperory
                                
                                );       
                INSERT INTO hr_employeedepartmentdetails
                                VALUES
                                  (
                                    @Code,
                                    @Emp_No,
                                    @DeptCode,
                                    @FromDate,
                                    @ToDate,
                                    @Comments_EmpDetails,
                                    @CreatedBy,
                                    @Created_Date,
                                    @UpdatedBy,
                                    @Updated_Date
                                  );
                              INSERT INTO hr_employeejobdetails
                                VALUES
                                  (
                                    @dCode,
                                    @Emp_No,
                                    @JobCode,
                                    @FromDate,
                                    @ToDate,
                                    @JobCode,
                                    @Current_Flag,
                                    @Comments_EmpDetails,
                                    @CreatedBy,
                                    @Created_Date,
                                    @UpdatedBy,
                                    @Updated_Date
                                  );
                INSERT INTO `hr_employeelocationdetails`
                                VALUES
                                  (
                                NULL,
                                    @Emp_No,
                                    @locationID,
                                    @FromDate,
                                   NULL,
                                    @Comments_EmpDetails,
                                    @CreatedBy,
                                    @Created_Date,
                                    NULL,
                                    NULL
                                  );
 REPLACE INTO definehierarchy(Emp_no, email, Cell, ReportToEmpNo, CreatedBy, CreatedDate)
                                                                    values(@EMP_NO, @EMAIL_ADD, @CELL_CONTACT_1, @reportTo, @CreatedBy, @Created_Date);";








                //INSERT INTO `hr_employeedivisiondetails`
                //                VALUES
                //                  (
                //                NULL,
                //                    @Emp_No,
                //                    @Divisionid,
                //                    @FromDate,
                //                    NULL,
                //                    @Comments_EmpDetails,
                //                    @CreatedBy,
                //                    @Created_Date,
                //                    NULL,
                //                    NULL
                //                  );


                //INSERT INTO `hr_empbunitdetails`
                //                VALUES
                //                  (
                //                NULL,
                //                    @Emp_No,
                //                    @BusinessUnitId,
                //                    @FromDate,
                //                    NULL,
                //                    @Comments_EmpDetails,
                //                    @CreatedBy,
                //                    @Created_Date,
                //                    NULL,
                //                    NULL
                //                  );
                //INSERT INTO `hr_empcompanydetails`
                //                VALUES
                //                  (
                //                NULL,
                //                    @Emp_No,
                //                    @CompanyId,
                //                    @FromDate,
                //                    NULL,
                //                    @Comments_EmpDetails,
                //                    @CreatedBy,
                //                    @Created_Date,
                //                    NULL,
                //                    NULL
                //                  );
                string[] bulkstring_query;
                bulkstring_query = _insertQuery.Split(';');

                #endregion

                //string BulkQuery[] = _insertQuery.Split(';');
                bool isExecutive = ddlPayrollType.SelectedValue == "b'1'";

                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@EMP_NO",_empNo),
    new MySqlParameter("@APPOINT_DATE",tab1AppointDate.SelectedDate.HasValue?tab1AppointDate.SelectedDate:null),
    new MySqlParameter("@LEFT_DATE",tab1LeftDate.SelectedDate.HasValue?tab1LeftDate.SelectedDate:null),
    new MySqlParameter("@NAME",tab1TxtName.Text.Trim()),
    new MySqlParameter("@F_NAME",tab1TxtFatherName.Text.Trim()),
    new MySqlParameter("@MARITAL_STATUS",tab1DropDownMaritalStatus.SelectedValue.Trim()),
    new MySqlParameter("@GENDER",tab1DropDownGender.SelectedValue.Trim()),
    new MySqlParameter("@P_ADDRESS_1",string.IsNullOrEmpty(tab1TxtPAddress1.Text)?DBNull.Value: (object)tab1TxtPAddress1.Text.Trim()),
    //new MySqlParameter("@P_ADDRESS_2",string.IsNullOrEmpty(tab1TxtPAddress2.Text)?DBNull.Value: (object)tab1TxtPAddress2.Text.Trim()),
    new MySqlParameter("@P_ADDRESS_2",DBNull.Value),
    new MySqlParameter("@P_COUNTRY_CODE",tab1DropDownpPcountry.SelectedValue.Trim()=="00"?DBNull.Value:(object)tab1DropDownpPcountry.SelectedValue),
    new MySqlParameter("@P_CITY_CODE",tab1DropDownPCity.SelectedValue.Trim()=="00"?DBNull.Value:(object)tab1DropDownPCity.SelectedValue.Trim()),
  //  new MySqlParameter("@P_PHONE",string.IsNullOrEmpty(tab1TxtPphoneNo.Text)?DBNull.Value:(object)tab1TxtPphoneNo.Text.Trim()),
   new MySqlParameter("@P_PHONE",DBNull.Value),
    new MySqlParameter("@T_ADDRESS_1",string.IsNullOrEmpty(tab1TxtTAddress1.Text)?DBNull.Value:(object)tab1TxtTAddress1.Text.Trim()),
    new MySqlParameter("@T_ADDRESS_2",string.IsNullOrEmpty(tab1TxtTAddress2.Text)?DBNull.Value:(object)tab1TxtTAddress2.Text.Trim()),
    new MySqlParameter("@T_CITY_CODE",DBNull.Value),
    new MySqlParameter("@T_COUNTRY_CODE",DBNull.Value),
    new MySqlParameter("@T_PHONE",DBNull.Value ),
                new MySqlParameter("@CELL_CONTACT_1", string.IsNullOrEmpty(tab1TxtCellContact1.Text)?DBNull.Value:(object)tab1TxtCellContact1.Text.Trim()),
    new MySqlParameter("@CELL_CONTACT_2", string.IsNullOrEmpty(tab1TxtCellContact2.Text)?DBNull.Value:(object)tab1TxtCellContact2.Text.Trim()),
    new MySqlParameter("@EMERG_CONTACT_1", string.IsNullOrEmpty(tab1TxtEmergencyContactNo1.Text)?DBNull.Value:(object)tab1TxtEmergencyContactNo1.Text.Trim()),
    new MySqlParameter("@EMERG_CONTACT_2",string.IsNullOrEmpty(tab1TxtEmergencyContactNo2.Text)?DBNull.Value:(object)tab1TxtEmergencyContactNo2.Text.Trim()),
    new MySqlParameter("@RELIGION",string.IsNullOrEmpty(tab1TxtRelegion.Text)?DBNull.Value:(object)tab1TxtRelegion.Text.Trim()),
    new MySqlParameter("@NATIONALITY",string.IsNullOrEmpty(tab1TxtNationality.Text)?DBNull.Value:(object)tab1TxtNationality.Text.Trim()),
    new MySqlParameter("@NIC_NO",string.IsNullOrEmpty(tab1TxtNIC.Text)?DBNull.Value:(object)tab1TxtNIC.Text.Trim()),
    new MySqlParameter("@BLOOD_GRP",string.IsNullOrEmpty(tab1TxtBloodGroup.Text)?DBNull.Value:(object)tab1TxtBloodGroup.Text.Trim().ToUpper()),
    new MySqlParameter("@NTN_NO",string.IsNullOrEmpty(tab1TxtNtnNo.Text)?DBNull.Value:(object)tab1TxtNtnNo.Text.Trim()),
    new MySqlParameter("@EOBI_NO",string.IsNullOrEmpty(tab1TxtEobiNo.Text)?DBNull.Value:(object)tab1TxtEobiNo.Text.Trim()),
    new MySqlParameter("@BIRTH_DATE",tab1BirthDate.SelectedDate.HasValue?tab1BirthDate.SelectedDate:null),
    new MySqlParameter("@BIRTH_COUNTRY_CODE",DBNull.Value),
    new MySqlParameter("@BIRTH_CITY_CODE",DBNull.Value),
    new MySqlParameter("@EMP_STATUS","A"),
    new MySqlParameter("@MOTHER_TONGUE",string.IsNullOrEmpty(tab1TxtMotherTongue.Text)?DBNull.Value:(object)tab1TxtMotherTongue.Text.Trim()),
    new MySqlParameter("@MARRIAGE_DATE",tab1DropDownMaritalStatus.SelectedValue=="M" && !string.IsNullOrEmpty(tab1TxtMarriageDate.Text)?tab1MarriageDate.SelectedDate:null),
    //new MySqlParameter("@RETIREMENT_DATE",tab1RetirementDate.SelectedDate.HasValue?tab1RetirementDate.SelectedDate:null),
    new MySqlParameter("@EMAIL_ADD",string.IsNullOrEmpty(tab1TxtEmailAddress.Text)?DBNull.Value:(object)tab1TxtEmailAddress.Text.Trim()),
    new MySqlParameter("@MARK_OF_ID",string.IsNullOrEmpty(tab1TxtmarkOfId.Text)?DBNull.Value:(object)tab1TxtmarkOfId.Text.Trim()),
    new MySqlParameter("@PASSPORT_NO",string.IsNullOrEmpty(tab1TxtPassportNo.Text)?DBNull.Value:(object)tab1TxtPassportNo.Text.Trim()),
  //  new MySqlParameter("@PAYROLL_START_DATE",tab1PayrollDate.SelectedDate.HasValue?tab1PayrollDate.SelectedDate:null),
    new MySqlParameter("@EMPLOYEE_TYPE",tab1DropDownEmployeeType.SelectedValue.Trim()=="00"?DBNull.Value:(object)tab1DropDownEmployeeType.SelectedValue),
    new MySqlParameter("@Comments",string.IsNullOrEmpty(tab1TxtComments.Text)?DBNull.Value:(object)tab1TxtComments.Text.Trim()),
    new MySqlParameter("@Emp_WalletNumber",string.IsNullOrEmpty(tab1txtWalletNumber.Text)?DBNull.Value:(object)tab1txtWalletNumber.Text.Trim()),
   // new MySqlParameter("@ManagerialStatus",ManagerialStatus.SelectedValue),
    new MySqlParameter("@IsConfirmed",ddlProbstatus.SelectedValue.Equals("Y") ? 1 : 0),
     new MySqlParameter("@IsAllowWFH",0),
                new MySqlParameter("@CreatedBy", StateHelper.userid),
    new MySqlParameter("@Created_Date", DateTime.Now),
    new MySqlParameter("@UpdatedBy", StateHelper.userid),
    new MySqlParameter("@Updated_Date", DateTime.Now),
    new MySqlParameter("@Code", _empDepartmentDetailCode),
    new MySqlParameter("@DeptCode", tab1DropDownDepartment.SelectedValue),
    new MySqlParameter("@FromDate", tab1AppointDate.SelectedDate.HasValue ? tab1AppointDate.SelectedDate : null),
    new MySqlParameter("@ToDate", DBNull.Value),
    new MySqlParameter("@Comments_EmpDetails", DBNull.Value),
    new MySqlParameter("@photo", DBNull.Value),
    new MySqlParameter("@attandanceid", !string.IsNullOrEmpty(tab1txtAttendenceCode.Text.Trim()) ? (object)tab1txtAttendenceCode.Text.Trim() : DBNull.Value),
    new MySqlParameter("@glcode", glcode),
    new MySqlParameter("@dual_job_approve", msg.Length <= 2 ? msg : "N"),
    new MySqlParameter("@generate_salary", tab1DropDowngeneratesalary.SelectedValue),
    new MySqlParameter("@emp_replace", tab1DropDownreplacement.SelectedValue.Trim() == "00" ? DBNull.Value : (object)tab1DropDownreplacement.SelectedValue),
    new MySqlParameter("@dCode", _empdesignationCode),
    new MySqlParameter("@JobCode", tab1DropDowndesignation.SelectedValue),
    new MySqlParameter("@Divisionid", tab1DropDownDivision.SelectedValue),
    new MySqlParameter("@locationID", tab1DropDownLocation.SelectedValue),
    new MySqlParameter("@Current_Flag", DBNull.Value),
    new MySqlParameter("@reportTo",string.IsNullOrEmpty(hfEmployeeCode.Value)?DBNull.Value:(object)hfEmployeeCode.Value.ToString().PadLeft(14,'0')),
     new MySqlParameter("@jobMode",tab1DDLjobMode.SelectedValue.Trim()=="0"?DBNull.Value:(object)tab1DDLjobMode.SelectedValue),
    // new MySqlParameter("@CompanyID",tab1DropDownpPCompany.SelectedValue.Trim()=="0"?DBNull.Value:(object)tab1DropDownpPCompany.SelectedValue),
     new MySqlParameter("@ThirdPartyID",tab1DropDownvendor.SelectedValue.Trim()==""?DBNull.Value:(object)tab1DropDownvendor.SelectedValue),
      new MySqlParameter("@Is_Executive", isExecutive),

     new MySqlParameter("@BusinessUnitId",tab1DropDownBU.SelectedValue.Trim()=="0"?DBNull.Value:(object)tab1DropDownBU.SelectedValue),
     new MySqlParameter("@CompanyId",tab1DropDownpPCompany.SelectedValue.Trim()=="0"?DBNull.Value:(object)tab1DropDownpPCompany.SelectedValue),
         new MySqlParameter("@Is_Temperory",ddlProbstatus.SelectedValue.Equals("T") ? 1 : 0),

                        };


                List<byte[]> imagesList = new List<byte[]>();
                bool haveSignature = false;


                if (tab1ImgUploadSignature.UploadedFiles.Count > 0)
                {

                    paramaters[49].Value = tab1ImgUploadSignature.UploadedFiles[0].InputStream.ReadAllBytes();
                }


                try
                {

                    int a = DAL.ExecuteNonQuery(trans_personaldetail, CommandType.Text, bulkstring_query, paramaters.ToArray());
                    if (a >= 1)
                    {
                        // trans_COA.Commit();
                        //trans_personaldetail.Commit();

                        StateHelper.QueryCondition = _empNo;
                        ResetPersonalDetailsTab();
                        buttonscheck();
                        MainTabContainer.ActiveTabIndex = 0;
                        message("Employee has been Saved Successfully... Emp No :(" + _empNo + ")", false);
                    }

                    else
                    {
                        throw new ArgumentException("Database Error.");
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception details
                    ErrorLogger.LogError(ex);
                    message("Error during saving data: " + ex.Message, true);
                }


                //int NoOfRowsInserted = DAL.ExecuteNonQuery_Test(con, trans_personaldetail, CommandType.Text, _insertQuery, paramaters.ToArray());

                //if (NoOfRowsInserted == -1)
                //{
                //    throw new ArgumentException("Error while inserting data in the database.");
                //}
            }
        }
        catch (ArgumentException ex)
        {
            try
            {
                if (trans_personaldetail != null)
                    if (trans_personaldetail.Connection != null)
                        if (trans_personaldetail.Connection.State == ConnectionState.Open)
                            trans_personaldetail.Rollback();
                //if(trans_COA != null)
                //    if(trans_COA.Connection != null)
                //        if(trans_COA.Connection.State == ConnectionState.Open)
                //            trans_COA.Rollback();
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
                if (trans_personaldetail != null)
                    if (trans_personaldetail.Connection != null)
                        if (trans_personaldetail.Connection.State == ConnectionState.Open)
                            trans_personaldetail.Rollback();

                //if(trans_COA != null)
                //    if(trans_COA.Connection != null)
                //        if(trans_COA.Connection.State == ConnectionState.Open)
                //            trans_COA.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Database Error", true);

        }
        catch (Exception ex)
        {
            try
            {
                if (trans_personaldetail != null)
                    if (trans_personaldetail.Connection != null)
                        if (trans_personaldetail.Connection.State == ConnectionState.Open)
                            trans_personaldetail.Rollback();
                //if(trans_COA != null)
                //    if(trans_COA.Connection != null)
                //        if(trans_COA.Connection.State == ConnectionState.Open)
                //            trans_COA.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }

    }
    private void ValidatePageForTab1UpdateProcedure(MySqlConnection _connection)
    {
        /* Applying General Validations */
        ValidatePageForTab1General();
        if (txtdualjobs.Text == "NOT Applicable") msg = "NA";
        else if (txtdualjobs.Text == "Not Approved") msg = "N";
        else msg = "Y";

        DataSet _dataSetResults;
        if (tab1TxtNIC.Text != lbloldnic.Text || tab1TxtPassportNo.Text != lblkhandan.Text)
        {
            // if (tab1TxtNIC.Text != lbloldnic.Text && tab1TxtPassportNo.Text == lblkhandan.Text) throw new ArgumentException("Kindly update Khandan No as per new NIC");
            // if (tab1TxtNIC.Text == lbloldnic.Text && tab1TxtPassportNo.Text != lblkhandan.Text) throw new ArgumentException("Kindly update Khandan No as per new NIC");
            string query = "SELECT he.EMP_NO,he.dual_job_approve FROM hr_employeepersonaldetail he WHERE";
            if (tab1TxtNIC.Text != lbloldnic.Text)
            {
                query += " he.NIC_NO='" + tab1TxtNIC.Text.Trim() + "'";
            }
            if (tab1TxtNIC.Text != lbloldnic.Text && tab1TxtPassportNo.Text != lblkhandan.Text)
            {
                query += " OR";
            }
            if (tab1TxtPassportNo.Text != lblkhandan.Text)
            {
                query += " he.PASSPORT_NO='" + tab1TxtPassportNo.Text.Replace("-", "").Trim() + "'";
            }




            _dataSetResults = DAL.ExecuteDataset(_connection, CommandType.Text, query);
            if (_dataSetResults != null)
            {
                //if(_dataSetResults.Tables[0].Rows.Count >= 2)
                //{
                //    throw new ArgumentException("CNIC or Khandan No already doing Dual Jobs.");
                //}
                if (_dataSetResults.Tables[0].Rows.Count >= 1)
                {
                    //var result_dualjob = DAL.ExecuteScalar(_connection,CommandType.Text,"SELECT 1 FROM hr_multiplejobs hm WHERE hm.emp_no='" + tab1TxtEmployeeNo.Text.Trim() + "'");
                    //if(result_dualjob != DBNull.Value && result_dualjob != null)
                    //{
                    //    msg = "Y";
                    //}
                    //else
                    //{
                    msg = " , Multiple NIC or Khandan No Found. Kindly Approve multiple jobs before Salary process.";


                }
                else
                {
                    msg = "NA";
                }
                // msg = " , Multiple NIC or Khandan No Found. Kindly Approve multiple jobs before Salary process.";

                _dataSetResults.Tables.Clear();
            }
            else
            {
                msg = "NA";
            }


        }

        /* Checking for Duplicate Record */
        List<MySqlParameter> _params = new List<MySqlParameter>();
        List<Tuple<string, string, string>> _condition = new List<Tuple<string, string, string>>();

        _params.Add(new MySqlParameter("@NAME", tab1TxtName.Text.Trim()));
        _params.Add(new MySqlParameter("@F_NAME", tab1TxtFatherName.Text.Trim()));
        _params.Add(new MySqlParameter("@EMP_NO", tab1TxtEmployeeNo.Text.Trim()));


        _condition.Add(Tuple.Create("hr_employeepersonaldetail", "NAME=@NAME and F_NAME=@F_NAME and EMP_NO<>@EMP_NO", "hr_employeepersonaldetail_1"));



        if (!string.IsNullOrEmpty(tab1TxtNIC.Text.Trim()))
        {
            _params.Add(new MySqlParameter("@NIC_NO", tab1TxtNIC.Text.Trim()));
            _condition.Add(Tuple.Create("hr_employeepersonaldetail", "NIC_NO=@NIC_NO and EMP_NO<>@EMP_NO", "hr_employeepersonaldetail_2"));
        }
        if (!string.IsNullOrEmpty(tab1TxtNtnNo.Text.Trim()))
        {
            _params.Add(new MySqlParameter("@NTN_NO", tab1TxtNtnNo.Text.Trim()));
            _condition.Add(Tuple.Create("hr_employeepersonaldetail", "NTN_NO=@NTN_NO and EMP_NO<>@EMP_NO", "hr_employeepersonaldetail_3"));

        }

        if (!string.IsNullOrEmpty(tab1TxtEobiNo.Text.Trim()))
        {
            _params.Add(new MySqlParameter("@EOBI_NO", tab1TxtEobiNo.Text.Trim()));
            _condition.Add(Tuple.Create("hr_employeepersonaldetail", "EOBI_NO=@EOBI_NO and EMP_NO<>@EMP_NO", "hr_employeepersonaldetail_4"));

        }
        if (!string.IsNullOrEmpty(tab1txtAttendenceCode.Text.Trim()))
        {
            _params.Add(new MySqlParameter("@attandanceid", tab1txtAttendenceCode.Text.Trim()));
            _params.Add(new MySqlParameter("@city", tab1DropDownPCity.SelectedValue));
            _condition.Add(Tuple.Create("hr_employeepersonaldetail", "attandanceid=@attandanceid and EMP_NO<>@EMP_NO AND Left_Date Is NULL and P_City_Code=@city", "hr_employeepersonaldetail_5"));

        }



        _dataSetResults = LCS.Exists(_condition, _connection, _params.ToArray());


        if (_dataSetResults != null)
        {

            //if (_dataSetResults.Tables["hr_employeepersonaldetail_1"].Rows[0][0].ToString() == "1")
            //{
            //    tab1TxtName.Focus();
            //    throw new ArgumentException("Name and Father Name already exists in database.");
            //}
            //if (!string.IsNullOrEmpty(tab1TxtNIC.Text.Trim()))
            //    if (_dataSetResults.Tables["hr_employeepersonaldetail_2"].Rows[0][0].ToString() == "1")
            //    {
            //        tab1TxtNIC.Focus();
            //        throw new ArgumentException("CNIC already exists in database.");
            //    }

            if (!string.IsNullOrEmpty(tab1TxtNtnNo.Text.Trim()))
                if (_dataSetResults.Tables["hr_employeepersonaldetail_3"].Rows[0][0].ToString() == "1")
                {
                    tab1TxtNtnNo.Focus();
                    throw new ArgumentException("NTN already exists in database.");
                }
            if (!string.IsNullOrEmpty(tab1TxtEobiNo.Text.Trim()))
                if (_dataSetResults.Tables["hr_employeepersonaldetail_4"].Rows[0][0].ToString() == "1")
                {
                    tab1TxtEobiNo.Focus();
                    throw new ArgumentException("EOBI already exists in database.");
                }
            if (!string.IsNullOrEmpty(tab1txtAttendenceCode.Text.Trim()))
                if (_dataSetResults.Tables["hr_employeepersonaldetail_5"].Rows[0][0].ToString() == "1")
                {
                    tab1txtAttendenceCode.Focus();
                    throw new ArgumentException("Attendance already exists in database.");
                }
        }
    }

    protected void tab1BtnUpdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction trans_personaldetail = null;
        // MySqlTransaction trans_COA = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                trans_personaldetail = con.BeginTransaction();

                ValidatePageForTab1UpdateProcedure(con);
                using (var con2 = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["Financial"].ConnectionString))
                {
                    //string _empNo = ViewState["empNo"].ToString();
                    string rawNIC = tab1TxtNIC.Text;

                    //if (ddlProbstatus.SelectedValue == "T")
                    //{
                    //   _empNo = new string(rawNIC.Where(char.IsDigit).ToArray());

                    //}
                    string oldEmpNo = ViewState["empNo"].ToString();
                    string _empNo = oldEmpNo;


                    //latest Comment

                    //if (ddlProbstatus.SelectedValue == "T")
                    //{
                    //    _empNo = new string(rawNIC.Where(char.IsDigit).ToArray());
                    //}


                    string Checking_old_EmployeeNumber = @"Select Emp_No from hr_employeepersonaldetail where Emp_No = @EmpNo limit 1";
                    List<MySqlParameter> param = new List<MySqlParameter> {

                     new MySqlParameter("@EmpNo",_empNo)

                    };
                    object Result1 = DAL.ExecuteScalar(con, CommandType.Text, Checking_old_EmployeeNumber, param.ToArray());

                    if (Result1 == null)
                    {
                        if (ddlProbstatus.SelectedValue == "Y" || ddlProbstatus.SelectedValue == "N")
                        {
                            _empNo = LCS.EmployeeDetailGetID("hr_employeepersonaldetail", "EMP_NO");
                        }
                    }


                    string _updateQuery = @"UPDATE 
  hr_employeepersonaldetail 
SET  
 Emp_No=@EMP_NO,
  APPOINT_DATE = @APPOINT_DATE,
  LEFT_DATE = @LEFT_DATE,
  NAME = @NAME,
  F_NAME = @F_NAME,
  MARITAL_STATUS = @MARITAL_STATUS,
  GENDER = @GENDER,
  P_ADDRESS_1 = @P_ADDRESS_1,
  P_COUNTRY_CODE = @P_COUNTRY_CODE,
  P_CITY_CODE = @P_CITY_CODE,
  P_PHONE = @P_PHONE,
  T_ADDRESS_1 = @T_ADDRESS_1,
  T_ADDRESS_2 = @T_ADDRESS_2,
  /*T_CITY_CODE = @T_CITY_CODE,
  T_COUNTRY_CODE = @T_COUNTRY_CODE,
  T_PHONE = @T_PHONE,*/
  CELL_CONTACT_1 = @CELL_CONTACT_1,
  CELL_CONTACT_2 = @CELL_CONTACT_2,
  EMERG_CONTACT_1 = @EMERG_CONTACT_1,
  EMERG_CONTACT_2 = @EMERG_CONTACT_2,
  RELIGION = @RELIGION,
  NATIONALITY = @NATIONALITY,
  NIC_NO = @NIC_NO,
  BLOOD_GRP = @BLOOD_GRP,
  NTN_NO = @NTN_NO,
  EOBI_NO = @EOBI_NO,
  BIRTH_DATE = @BIRTH_DATE,
 /* BIRTH_COUNTRY_CODE = @BIRTH_COUNTRY_CODE,
  BIRTH_CITY_CODE = @BIRTH_CITY_CODE,*/
  generate_salary = @generate_salary,
  MOTHER_TONGUE = @MOTHER_TONGUE,
  MARRIAGE_DATE = @MARRIAGE_DATE,
  RETIREMENT_DATE = @RETIREMENT_DATE,
  EMAIL_ADD = @EMAIL_ADD,
  MARK_OF_ID = @MARK_OF_ID,
  PASSPORT_NO = @PASSPORT_NO,
  PAYROLL_START_DATE = @PAYROLL_START_DATE,
  EMPLOYEE_TYPE = @EMPLOYEE_TYPE,
  Comments = @Comments,  
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date,
  dual_job_approve=@dual_job_approve,
emp_replace=@emp_replace,
Emp_WalletNumber=@Emp_WalletNumber,
IsConfirmed=@IsConfirmed, 
JobTypeId = @jobMode,
ThirdPartyID = @ThirdPartyID,
IsExecutive=@Is_Executive,
IsTemperory=@Is_Temperory
-- WHERE Emp_No = @Old_EMP_NO
";

                    bool isExecutive = ddlPayrollType.SelectedValue == "b'1'";
                    List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
    new MySqlParameter("@EMP_NO",_empNo),
    new MySqlParameter("@Old_EMP_NO", oldEmpNo),
    new MySqlParameter("@APPOINT_DATE",tab1AppointDate.SelectedDate ?? null),
    new MySqlParameter("@LEFT_DATE",tab1LeftDate.SelectedDate ?? null),
    new MySqlParameter("@NAME",tab1TxtName.Text.Trim()),
    new MySqlParameter("@F_NAME",tab1TxtFatherName.Text.Trim()),
    new MySqlParameter("@MARITAL_STATUS",tab1DropDownMaritalStatus.SelectedValue.Trim()),
    new MySqlParameter("@GENDER",tab1DropDownGender.SelectedValue.Trim()),
    new MySqlParameter("@P_ADDRESS_1",string.IsNullOrEmpty(tab1TxtPAddress1.Text)?DBNull.Value: (object)tab1TxtPAddress1.Text.Trim()),
    //new MySqlParameter("@P_ADDRESS_2",string.IsNullOrEmpty(tab1TxtPAddress2.Text)?DBNull.Value: (object)tab1TxtPAddress2.Text.Trim()),
    new MySqlParameter("@P_COUNTRY_CODE",tab1DropDownpPcountry.SelectedValue.Trim()=="00"?DBNull.Value:(object)tab1DropDownpPcountry.SelectedValue),
    new MySqlParameter("@P_CITY_CODE",tab1DropDownPCity.SelectedValue.Trim()=="00"?DBNull.Value:(object)tab1DropDownPCity.SelectedValue.Trim()),
   // new MySqlParameter("@P_PHONE",string.IsNullOrEmpty(tab1TxtPphoneNo.Text)?DBNull.Value:(object)tab1TxtPphoneNo.Text.Trim()),
       new MySqlParameter("@P_PHONE",DBNull.Value),
    new MySqlParameter("@T_ADDRESS_1",string.IsNullOrEmpty(tab1TxtTAddress1.Text)?DBNull.Value:(object)tab1TxtTAddress1.Text.Trim()),
    new MySqlParameter("@T_ADDRESS_2",string.IsNullOrEmpty(tab1TxtTAddress2.Text)?DBNull.Value:(object)tab1TxtTAddress2.Text.Trim()),
   
                    //new MySqlParameter("@T_CITY_CODE",tab1DropDownTCity.SelectedValue.Trim()=="00"?DBNull.Value:(object)tab1DropDownTCity.SelectedValue.Trim()),
                    //new MySqlParameter("@T_COUNTRY_CODE",tab1DropDownTempCountry.SelectedValue.Trim()=="00"?DBNull.Value:(object)tab1DropDownTempCountry.SelectedValue.Trim()),
                    //            new MySqlParameter("@T_PHONE",string.IsNullOrEmpty(tab1TxtTPhoneNo.Text)?DBNull.Value:(object)tab1TxtTPhoneNo.Text.Trim() ),
                    new MySqlParameter("@CELL_CONTACT_1", string.IsNullOrEmpty(tab1TxtCellContact1.Text)?DBNull.Value:(object)tab1TxtCellContact1.Text.Trim()),
    new MySqlParameter("@CELL_CONTACT_2", string.IsNullOrEmpty(tab1TxtCellContact2.Text)?DBNull.Value:(object)tab1TxtCellContact2.Text.Trim()),
    new MySqlParameter("@EMERG_CONTACT_1", string.IsNullOrEmpty(tab1TxtEmergencyContactNo1.Text)?DBNull.Value:(object)tab1TxtEmergencyContactNo1.Text.Trim()),
    new MySqlParameter("@EMERG_CONTACT_2",string.IsNullOrEmpty(tab1TxtEmergencyContactNo2.Text)?DBNull.Value:(object)tab1TxtEmergencyContactNo2.Text.Trim()),
    new MySqlParameter("@RELIGION",string.IsNullOrEmpty(tab1TxtRelegion.Text)?DBNull.Value:(object)tab1TxtRelegion.Text.Trim()),
    new MySqlParameter("@NATIONALITY",string.IsNullOrEmpty(tab1TxtNationality.Text)?DBNull.Value:(object)tab1TxtNationality.Text.Trim()),
    new MySqlParameter("@NIC_NO",string.IsNullOrEmpty(tab1TxtNIC.Text)?DBNull.Value:(object)tab1TxtNIC.Text.Trim()),
    new MySqlParameter("@BLOOD_GRP",string.IsNullOrEmpty(tab1TxtBloodGroup.Text)?DBNull.Value:(object)tab1TxtBloodGroup.Text.Trim().ToUpper()),
    new MySqlParameter("@NTN_NO",string.IsNullOrEmpty(tab1TxtNtnNo.Text)?DBNull.Value:(object)tab1TxtNtnNo.Text.Trim()),
    new MySqlParameter("@EOBI_NO",string.IsNullOrEmpty(tab1TxtEobiNo.Text)?DBNull.Value:(object)tab1TxtEobiNo.Text.Trim()),
    new MySqlParameter("@BIRTH_DATE",tab1BirthDate.SelectedDate ?? null),
    //new MySqlParameter("@BIRTH_COUNTRY_CODE",tab1DropDownBirthCountry.SelectedValue.Trim()=="00"?DBNull.Value:(object)tab1DropDownBirthCountry.SelectedValue),
    //new MySqlParameter("@BIRTH_CITY_CODE",tab1DropDownBirthCity.SelectedValue.Trim()=="00"?DBNull.Value:(object)tab1DropDownBirthCity.SelectedValue),
    new MySqlParameter("@generate_salary",tab1DropDowngeneratesalary.SelectedValue),
    new MySqlParameter("@MOTHER_TONGUE",string.IsNullOrEmpty(tab1TxtMotherTongue.Text)?DBNull.Value:(object)tab1TxtMotherTongue.Text.Trim()),
    new MySqlParameter("@MARRIAGE_DATE",tab1MarriageDate.SelectedDate ?? null),
    //new MySqlParameter("@RETIREMENT_DATE",tab1RetirementDate.SelectedDate ?? null),
    new MySqlParameter("@EMAIL_ADD",string.IsNullOrEmpty(tab1TxtEmailAddress.Text)?DBNull.Value:(object)tab1TxtEmailAddress.Text.Trim()),
    new MySqlParameter("@MARK_OF_ID",string.IsNullOrEmpty(tab1TxtmarkOfId.Text)?DBNull.Value:(object)tab1TxtmarkOfId.Text.Trim()),
    new MySqlParameter("@PASSPORT_NO",string.IsNullOrEmpty(tab1TxtPassportNo.Text)?DBNull.Value:(object)tab1TxtPassportNo.Text.Replace("-","").Trim()),

    //new MySqlParameter("@PAYROLL_START_DATE",tab1PayrollDate.SelectedDate ?? null),
    new MySqlParameter("@EMPLOYEE_TYPE",tab1DropDownEmployeeType.SelectedValue.Trim()=="00"?DBNull.Value:(object)tab1DropDownEmployeeType.SelectedValue),
    new MySqlParameter("@Comments",string.IsNullOrEmpty(tab1TxtComments.Text)?DBNull.Value:(object)tab1TxtComments.Text.Trim()),
    new MySqlParameter("@Emp_WalletNumber",string.IsNullOrEmpty(tab1txtWalletNumber.Text)?DBNull.Value:(object)tab1txtWalletNumber.Text.Trim()),
    //new MySqlParameter("@ManagerialStatus",ManagerialStatus.SelectedValue),
    new MySqlParameter("@IsConfirmed",ddlProbstatus.SelectedValue.Equals( "Y") ? 1 : 0),
    new MySqlParameter("@UpdatedBy",StateHelper.userid),
    new MySqlParameter("@Updated_Date",DateTime.Now),
    new MySqlParameter("@dual_job_approve",msg.Length <=2?msg:"N"),
   new MySqlParameter("@Divisionid", tab1DropDownDivision.SelectedValue),
    new MySqlParameter("@locationID", tab1DropDownLocation.SelectedValue),
    new MySqlParameter("@emp_replace",tab1DropDownreplacement.SelectedValue.Trim()=="00"?DBNull.Value:(object)tab1DropDownreplacement.SelectedValue.Trim()),
   new MySqlParameter("@reportTo",string.IsNullOrEmpty(hfEmployeeCode.Value)?DBNull.Value:(object)hfEmployeeCode.Value.ToString().PadLeft(14,'0')),
     new MySqlParameter("@jobMode",tab1DDLjobMode.SelectedValue.Trim()=="0"?DBNull.Value:(object)tab1DDLjobMode.SelectedValue),
      new MySqlParameter("@ThirdPartyID",tab1DropDownvendor.SelectedValue.Trim()==""?DBNull.Value:(object)tab1DropDownvendor.SelectedValue),
       new MySqlParameter("@Is_Executive", isExecutive),
      new MySqlParameter("@BusinessUnitId",tab1DropDownBU.SelectedValue.Trim()=="0"?DBNull.Value:(object)tab1DropDownBU.SelectedValue),
      new MySqlParameter("@CompanyId",tab1DropDownpPCompany.SelectedValue.Trim()=="0"?DBNull.Value:(object)tab1DropDownpPCompany.SelectedValue),
        new MySqlParameter("@Is_Temperory",ddlProbstatus.SelectedValue.Equals("T") ? 1 : 0),
                        };
                    Console.WriteLine($"Old EMP_NO: {oldEmpNo}, New EMP_NO: {_empNo}");

                    //byte array list for storing image bytes
                    List<byte[]> imagesList = new List<byte[]>();
                    //bool haveSignature = false;

                    if (tab1ImgUploadSignature.UploadedFiles.Count > 0)
                    {
                        paramaters.Add(new MySqlParameter("@photo", tab1ImgUploadSignature.UploadedFiles[0].InputStream.ReadAllBytes()));
                        _updateQuery = string.Concat(_updateQuery, @",photo=@photo ");
                    }

                    _updateQuery = string.Concat(_updateQuery, @" ,attandanceid=@attandanceid WHERE EMP_NO = @Old_EMP_NO;");

                    if (tab1DropDownDepartment.SelectedValue.ToString() != "0")
                    {
                        bool IsDeptRecordExist = Convert.ToInt32(DAL.ExecuteDataTable(con, CommandType.Text, "SELECT EXISTS(SELECT * FROM hr_employeedepartmentdetails WHERE Emp_no = '" + _empNo + "') AS IsExist").Rows[0][0]) > 0 ? true : false;
                        if (!IsDeptRecordExist)
                        {
                            _updateQuery = string.Concat(_updateQuery, @"SET @deptCode = (SELECT RIGHT(CONCAT('000000',MAX(CODE)+ 1),6) AS CODE FROM `hr_employeedepartmentdetails`);
INSERT INTO `hr_employeedepartmentdetails` (`CODE`,`Emp_No`,`DeptCode`,`FromDate`,`CreatedBy`,`Created_Date`,`UpdatedBy`,`Updated_Date`)
VALUES (@deptCode,@Emp_no,'" + tab1DropDownDepartment.SelectedValue.ToString() + "', @APPOINT_DATE,'" + StateHelper.userid + "',Now(), '" + StateHelper.userid + "',Now());");

                        }
                        else if ((IsDeptRecordExist && (EmpDeptIDInDB != tab1DropDownDepartment.SelectedValue.ToString())))
                        {
                            _updateQuery = string.Concat(_updateQuery, @"
Update hr_employeedepartmentdetails Set DeptCode = '" + tab1DropDownDepartment.SelectedValue + "',UpdatedBy =@UpdatedBy,Updated_Date=@Updated_Date  Where Emp_no =  @Emp_No And ToDate Is NUll;");

                        }

                        //                        else if ((IsDeptRecordExist && (EmpDeptIDInDB != tab1DropDownDepartment.SelectedValue.ToString())))
                        //                        {
                        //                            _updateQuery = string.Concat(_updateQuery, @"
                        //Update hr_employeedepartmentdetails Set ToDate =Now(),UpdatedBy =@UpdatedBy,Updated_Date=@Updated_Date  Where Emp_no =  @Emp_No And ToDate Is NUll;
                        //SET @deptCode = (SELECT RIGHT(CONCAT('000000',MAX(CODE)+ 1),6) AS CODE FROM `hr_employeedepartmentdetails`);
                        //INSERT INTO `hr_employeedepartmentdetails` (`CODE`,`Emp_No`,`DeptCode`,`FromDate`,`CreatedBy`,`Created_Date`,`UpdatedBy`,`Updated_Date`)
                        //VALUES (@deptCode,@Emp_no,'" + tab1DropDownDepartment.SelectedValue.ToString() + "', @APPOINT_DATE,'" + StateHelper.userid + "',Now(), '" + StateHelper.userid + "',Now());");
                        //                        }
                    }

                    if (tab1DropDowndesignation.SelectedValue.ToString() != "0")
                    {
                        bool IsDesigRecordExist = Convert.ToInt32(DAL.ExecuteDataTable(con, CommandType.Text, "SELECT EXISTS(SELECT * FROM hr_employeejobdetails WHERE Emp_no = '" + _empNo + "')  AS IsExist ").Rows[0][0]) > 0 ? true : false;
                        if (!IsDesigRecordExist)
                        {
                            _updateQuery = string.Concat(_updateQuery, @"SET @jobCode = (SELECT RIGHT(CONCAT('000000',MAX(CODE)+ 1),6) AS CODE FROM `hr_employeejobdetails`);
                    INSERT INTO `hr_employeejobdetails` (`CODE`,`Emp_No`,`JobCode`,`EffectiveFrom`,ChangeType,`CreatedBy`,`Created_Date`,`UpdatedBy`,`Updated_Date`)
                    VALUES (@jobCode,@Emp_no,'" + tab1DropDowndesignation.SelectedValue.ToString() + "',@APPOINT_DATE, '" + tab1DropDowndesignation.SelectedValue.ToString() + "','" + StateHelper.userid + "',Now(), '" + StateHelper.userid + "',Now());");


                        }
                        else if ((IsDesigRecordExist && (EmpDesigIDInDB != tab1DropDowndesignation.SelectedValue.ToString())))
                        {
                            _updateQuery = string.Concat(_updateQuery, @"
Update hr_employeejobdetails Set JobCode = '" + tab1DropDowndesignation.SelectedValue + "',UpdatedBy =@UpdatedBy,Updated_Date=@Updated_Date  Where Emp_no =  @Emp_No And EffectiveTo Is NUll;");

                        }
                        //                        else if ((IsDesigRecordExist && (EmpDesigIDInDB != tab1DropDowndesignation.SelectedValue.ToString())))
                        //                        {
                        //                            _updateQuery = string.Concat(_updateQuery, @"
                        //Update hr_employeejobdetails Set EffectiveTo =Now(),UpdatedBy =@UpdatedBy,Updated_Date=@Updated_Date  Where Emp_no =  @Emp_No And EffectiveTo Is NUll;
                        //SET @jobCode = (SELECT RIGHT(CONCAT('000000',MAX(CODE)+ 1),6) AS CODE FROM `hr_employeejobdetails`);
                        //                    INSERT INTO `hr_employeejobdetails` (`CODE`,`Emp_No`,`JobCode`,`EffectiveFrom`,ChangeType,`CreatedBy`,`Created_Date`,`UpdatedBy`,`Updated_Date`)
                        //                    VALUES (@jobCode,@Emp_no,'" + tab1DropDowndesignation.SelectedValue.ToString() + "',@APPOINT_DATE, '" + tab1DropDowndesignation.SelectedValue.ToString() + "','" + StateHelper.userid + "',Now(), '" + StateHelper.userid + "',Now());");
                        //                        }
                    }

                    //Location
                    if (tab1DropDownLocation.SelectedValue.ToString() != "0")
                    {
                        bool IsLocaRecordExist = Convert.ToInt32(DAL.ExecuteDataTable(con, CommandType.Text, "SELECT EXISTS(SELECT * FROM hr_employeelocationdetails WHERE Emp_no = '" + _empNo + "')  AS IsExist ").Rows[0][0]) > 0 ? true : false;
                        if (!IsLocaRecordExist)
                        {
                            _updateQuery = string.Concat(_updateQuery, @"
INSERT INTO `hr_employeelocationdetails`
VALUES
  (
NULL,
    @Emp_No,
    @locationID,
   Now(),
    NULL,
    @Comments,
    @UpdatedBy,
    @Updated_Date,
    NULL,
    NULL
  ) ;");


                        }
                        else if ((IsLocaRecordExist && EmpPLocCodeInDB != Convert.ToInt32(tab1DropDownLocation.SelectedValue)))
                        {
                            _updateQuery = string.Concat(_updateQuery, @"
Update hr_employeelocationdetails Set ToDate =Now(),UpdatedBy =@UpdatedBy,Updated_Date=@Updated_Date  Where Emp_no =  @Emp_No AND ToDate IS NULL;
INSERT INTO `hr_employeelocationdetails`
VALUES
  (
NULL,
    @Emp_No,
    @locationID,
   Now(),
    NULL,
    @Comments,
    @UpdatedBy,
    @Updated_Date,
    NULL,
    NULL
  ) ;");
                        }


                    }

                    //Division
                    if (tab1DropDownDivision.SelectedValue.ToString() != "0")
                    {
                        bool IsDivisionaRecordExist = Convert.ToInt32(DAL.ExecuteDataTable(con, CommandType.Text, "SELECT EXISTS(SELECT * FROM hr_employeedivisiondetails WHERE Emp_no = '" + _empNo + "')  AS IsExist ").Rows[0][0]) > 0 ? true : false;
                        if (!IsDivisionaRecordExist)
                        {
                            _updateQuery = string.Concat(_updateQuery, @"
INSERT INTO `hr_employeedivisiondetails`
VALUES
  (
NULL,
    @Emp_No,
    @Divisionid,
    Now(),
    NULL,
    @Comments,
    @UpdatedBy,
    @Updated_Date,
    NULL,
    NULL
  );");
                        }

                        else if (IsDivisionaRecordExist && EmpDivIDInDB != Convert.ToInt32(tab1DropDownDivision.SelectedValue))
                        {
                            _updateQuery = string.Concat(_updateQuery, @"
Update hr_employeedivisiondetails Set ToDate =Now(),UpdatedBy =@UpdatedBy,Updated_Date=@Updated_Date  Where Emp_no =  @Emp_No AND ToDate IS NULL;
INSERT INTO `hr_employeedivisiondetails`
VALUES
  (
NULL,
    @Emp_No,
    @Divisionid,
   Now(),
    NULL,
    @Comments,
    @UpdatedBy,
    @Updated_Date,
    NULL,
    NULL
  );");
                        }


                    }

                    //BusinessUnit
                    //                    if (tab1DropDownBU.SelectedValue.ToString() != "0")
                    //                    {
                    //                        bool IsBURecordExist = Convert.ToInt32(DAL.ExecuteDataTable(con, CommandType.Text, "SELECT EXISTS(SELECT * FROM hr_empbunitdetails WHERE Emp_no = '" + _empNo + "')  AS IsExist ").Rows[0][0]) > 0 ? true : false;
                    //                        if (!IsBURecordExist)
                    //                        {
                    //                            _updateQuery = string.Concat(_updateQuery, @"
                    //INSERT INTO `hr_empbunitdetails`
                    //VALUES
                    //  (
                    //NULL,
                    //    @Emp_No,
                    //    @BusinessUnitId,
                    //    @FromDate,
                    //    NULL,
                    //    @Comments_EmpDetails,
                    //    @CreatedBy,
                    //    @Created_Date,
                    //    NULL,
                    //    NULL
                    //  );");
                    //                        }

                    //                        else if (IsBURecordExist && EmpBUIDInDB != Convert.ToInt32(tab1DropDownBU.SelectedValue))
                    //                        {
                    //                            _updateQuery = string.Concat(_updateQuery, @"
                    //Update hr_empbunitdetails Set ToDate =Now(),UpdatedBy =@UpdatedBy,Updated_Date=@Updated_Date  Where Emp_no =  @Emp_No AND ToDate IS NULL;
                    //INSERT INTO `hr_empbunitdetails`
                    //VALUES
                    //  (
                    //NULL,
                    //    @Emp_No,
                    //    @BusinessUnitId,
                    //    @FromDate,
                    //    NULL,
                    //    @Comments_EmpDetails,
                    //    @CreatedBy,
                    //    @Created_Date,
                    //    NULL,
                    //    NULL
                    //  );");
                    //                        }


                    //                    }

                    //Company
                    if (tab1DropDownpPCompany.SelectedValue.ToString() != "0")
                    {
                        bool IsCompanyRecordExist = Convert.ToInt32(DAL.ExecuteDataTable(con, CommandType.Text, "SELECT EXISTS(SELECT * FROM hr_empcompanydetails WHERE Emp_no = '" + _empNo + "')  AS IsExist ").Rows[0][0]) > 0 ? true : false;
                        if (!IsCompanyRecordExist)
                        {
                            _updateQuery = string.Concat(_updateQuery, @"
INSERT INTO `hr_empcompanydetails`
VALUES
  (
NULL,
    @Emp_No,
    @CompanyId,
    @FromDate,
    NULL,
    @Comments_EmpDetails,
    @CreatedBy,
    @Created_Date,
    NULL,
    NULL
  );");
                        }

                        else if (IsCompanyRecordExist && EmpPCompanyCodeInDB != Convert.ToInt32(tab1DropDownpPCompany.SelectedValue))
                        {
                            _updateQuery = string.Concat(_updateQuery, @"
Update hr_empcompanydetails Set ToDate =Now(),UpdatedBy =@UpdatedBy,Updated_Date=@Updated_Date  Where Emp_no =  @Emp_No AND ToDate IS NULL;
INSERT INTO `hr_empcompanydetails`
VALUES
  (
NULL,
    @Emp_No,
    @CompanyId,
    @FromDate,
    NULL,
    @Comments_EmpDetails,
    @CreatedBy,
    @Created_Date,
    NULL,
    NULL
  );");
                        }


                    }

                    //Update Hierarchy

                    if (!string.IsNullOrEmpty(hfEmployeeCode.Value))
                    {
                        bool IsHierarchyExist = Convert.ToInt32(DAL.ExecuteDataTable(con, CommandType.Text, "SELECT EXISTS(SELECT * FROM definehierarchy WHERE Emp_no = '" + _empNo + "')  AS IsExist ").Rows[0][0]) > 0 ? true : false;
                        if (IsHierarchyExist)
                        {
                            _updateQuery = string.Concat(_updateQuery, @"UPDATE definehierarchy Set email = @EMAIL_ADD, Cell = @CELL_CONTACT_1, ReportToEmpNo = @reportTo, ModifiedBy = @UpdatedBy,ModifiedDate = @Updated_Date Where Emp_no =@Old_EMP_NO;");
                        }
                        else
                        {
                            _updateQuery = string.Concat(_updateQuery, @"INSERT INTO definehierarchy(Emp_no, email, Cell, ReportToEmpNo, CreatedBy, CreatedDate)  values(@EMP_NO, @EMAIL_ADD, @CELL_CONTACT_1, @reportTo,@UpdatedBy,@Updated_Date); ");
                        }

                    }

                    paramaters.Add(new MySqlParameter("@attandanceid", !string.IsNullOrEmpty(tab1txtAttendenceCode.Text.Trim()) ? (object)tab1txtAttendenceCode.Text.Trim() : DBNull.Value));

                    int NoOfRowsUpdated = DAL.ExecuteNonQuery(con, CommandType.Text, _updateQuery, paramaters.ToArray());

                    if (NoOfRowsUpdated == -1)
                    {
                        throw new ArgumentException("Error while updating data in the database.");
                    }
                    // trans_COA.Commit();
                    trans_personaldetail.Commit();
                    ResetPersonalDetailsTab();
                    GetData();
                    buttonscheck();
                    MainTabContainer.ActiveTabIndex = 0;
                    var msgtext = msg.Length <= 2 ? "Record Updated Successfully" : "Record Updated Successfully" + msg;
                    message(msgtext, false);

                    if (tab1DropDowngeneratesalary.SelectedValue == "N")
                    {
                        //var today = DateTime.Today;
                        //var month = new DateTime(today.Year, today.Month, 1);
                        //var first = month.AddMonths(-1);
                        //var last = month.AddDays(-1);
                        //var previousDate = DateTime.Now.mo.AddMonth(-1);

                        //var date = new DateTime(previousDate.Year, previousDate.Month, DateTime.Now.Day);
                    }

                }
            }
        }
        catch (ArgumentException ex)
        {
            try
            {
                if (trans_personaldetail != null)
                    if (trans_personaldetail.Connection != null)
                        if (trans_personaldetail.Connection.State == ConnectionState.Open)
                            trans_personaldetail.Rollback();
                //if(trans_COA != null)
                //    if(trans_COA.Connection != null)
                //        if(trans_COA.Connection.State == ConnectionState.Open)
                //            trans_COA.Rollback();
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
                if (trans_personaldetail != null)
                    if (trans_personaldetail.Connection != null)
                        if (trans_personaldetail.Connection.State == ConnectionState.Open)
                            trans_personaldetail.Rollback();
                //if(trans_COA != null)
                //    if(trans_COA.Connection != null)
                //        if(trans_COA.Connection.State == ConnectionState.Open)
                //            trans_COA.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Database Error", true);

        }
        catch (Exception ex)
        {
            try
            {
                if (trans_personaldetail != null)
                    if (trans_personaldetail.Connection != null)
                        if (trans_personaldetail.Connection.State == ConnectionState.Open)
                            trans_personaldetail.Rollback();
                //if(trans_COA != null)
                //    if(trans_COA.Connection != null)
                //        if(trans_COA.Connection.State == ConnectionState.Open)
                //            trans_COA.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }
    }

    #endregion

    #region Tab2 Region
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
    private void EmptyTempDirectory()
    {
        if (Session["temDir"] != null)
        {
            try
            {
                if (!string.IsNullOrEmpty(Session["temDir"].ToString()))
                {
                    LCS.DeleteDirectory(Session["temDir"].ToString());
                }
            }
            catch
            {
            }
        }
    }
    protected void tb2BtnBack_Click(object sender, EventArgs e)
    {
        ViewState["empNo"] = null;
        Response.Redirect("EmployeeHead.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void tb2BtnReset_Click(object sender, EventArgs e)
    {
        ViewState["empNo"] = null;
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void tb2BtnDelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var _connection = DAL.GetConnection())
            {

                string deleteQuery = @"DELETE FROM hr_docs
WHERE Emp_no=@Emp_no and DocFlag='EX';DELETE FROM hr_employeeexperience WHERE `Emp_No` = @Emp_No;";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@Emp_No",tab2TxtEmployeeNo.Text.Trim())
                        };

                if (LCS.CheckReferences("hr_employeeexperience", new Dictionary<string, object> { { "Emp_No", ViewState["empNo"].ToString() } }))
                {
                    throw new ArgumentException("Cannot delete selected record.");
                }

                _transaction = _connection.BeginTransaction();
                int noOfRowsDeleted = DAL.ExecuteNonQuery(_connection, CommandType.Text, deleteQuery, paramaters);


                if (noOfRowsDeleted == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                _transaction.Commit();

                ResetExperienceTab();
                SetTab2GridColumns();
                GetData();
                MainTabContainer.ActiveTabIndex = 1;
                buttonscheck();
                message("Record deleted successfully", false);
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
            message("Database Error", true);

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
    protected void tb2BtnUpdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                _transaction = con.BeginTransaction();
                var _empNo = ViewState["empNo"].ToString();

                StringBuilder sqlQuery = new StringBuilder();

                List<MySqlParameter> _params = new List<MySqlParameter>();

                int NoOfRowsInserted = 0;

                var viewStateDAta = (DataTable)Session[page_id];

                var filteredDta = viewStateDAta.AsEnumerable().Where(a => a.RowState == DataRowState.Deleted);
                string snos = "";
                if (filteredDta != null)
                {
                    if (filteredDta.Count() > 0)
                    {
                        snos = string.Join(",", filteredDta.Select(a => a.Field<string>("sno", DataRowVersion.Original).ToSQuote()));
                        string deleteQuery = string.Format(@"DELETE FROM  hr_employeeexperience WHERE `Emp_No` = @Emp_No and sno in ({0});DELETE FROM  hr_docs WHERE `Emp_No` = @Emp_No and DocFlag='EX' and sno in ({0})", snos);
                        var rowsDeleted = DAL.ExecuteNonQuery(con, CommandType.Text, deleteQuery, new MySqlParameter("@Emp_No", _empNo));
                    }
                }


                sqlQuery.Append(@"INSERT INTO hr_employeeexperience(
  `Emp_No`,
  `sno`,
  `OrganizationName`,
  `Designation`,
  `FromDate`,
  `ToDate`,
  `ReasonForLeaving`,
  `Comments`,
  `CreatedBy`,
  `Created_Date`,
  `UpdatedBy`,
  `Updated_Date`
) 
VALUES ");
                viewStateDAta.DefaultView.RowStateFilter = DataViewRowState.Added;

                var GridData = viewStateDAta.DefaultView.ToTable();

                foreach (DataRow row in GridData.Rows)
                {
                    sqlQuery.Append("(");
                    int paramCount = _params.Count;

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, _empNo));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, row["sno"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, row["OrganizationName"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, row["Designation"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, DateTime.Parse(row["FromDate"].ToString())));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, DateTime.Parse(row["ToDate"].ToString())));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, row["ReasonForLeaving"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, row["Comments"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, StateHelper.userid));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, DateTime.Now));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, StateHelper.userid));

                    sqlQuery.Append("@" + ++paramCount);
                    _params.Add(new MySqlParameter("@" + paramCount, DateTime.Now));
                    sqlQuery.Append("),");

                }


                if (sqlQuery != null)
                    if (sqlQuery.Length > 0)
                        sqlQuery.Remove(sqlQuery.Length - 1, 1);
                sqlQuery.Append(";");

                if (viewStateDAta.Rows.CountAddedRows() > 0)
                {

                    NoOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, sqlQuery.ToString(), _params.ToArray());

                }


                if (NoOfRowsInserted < 0)
                    throw new ArgumentException("Error while updating data in the database.");
                _transaction.Commit();


            }
            ResetExperienceTab();
            SetTab2GridColumns();
            GetData();
            MainTabContainer.ActiveTabIndex = 1;
            buttonscheck();
            message("Record Updated Successfully", false);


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
            message("Database Error", true);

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
    protected void tb2BtnSave_Click(object sender, EventArgs e)
    {
        try
        {

            if (ViewState["empNo"] != null)
            {
                if (string.IsNullOrEmpty(ViewState["empNo"].ToString()))
                {
                    MainTabContainer.ActiveTabIndex = 0;
                    throw new ArgumentException("Please enter Personal Details first.");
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
    private void SetTab2GridColumns()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("OrganizationName", typeof(string)));
        dt.Columns.Add(new DataColumn("Designation", typeof(string)));
        dt.Columns.Add(new DataColumn("FromDate", typeof(string)));
        dt.Columns.Add(new DataColumn("ToDate", typeof(string)));
        dt.Columns.Add(new DataColumn("ReasonForLeaving", typeof(string)));
        dt.Columns.Add(new DataColumn("Comments", typeof(string)));
        dt.Columns.Add(new DataColumn("hasFile", typeof(int))
        {
            DefaultValue = 0
        });
        dt.Columns.Add(new DataColumn("picFlag", typeof(string))
        {
            DefaultValue = "N"
        });//D=From dataBase and N=New Uploaded
        dt.Columns.Add(new DataColumn("sno", typeof(string))
        {
            DefaultValue = ""
        });


        dt.AcceptChanges();
        //Store the DataTable in ViewState
        Session[page_id] = dt;
        tab2Dg1.DataSource = dt;
        tab2Dg1.DataBind();
    }
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (StateHelper.userid != null)
        {
            pnlmessage.Visible = false;
            try
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ddd",
                    @"$('#tab1TxtNIC').mask('99999-9999999-9');
                    $('#tab1TxtCellContact1').mask('9999-9999999');
                    $('#tab1TxtCellContact2').mask('9999-9999999');
                    $('#tab1TxtNtnNo').mask('9999999-9');
                    $('#tab1TxtEobiNo').mask('9999-a-999999');", true);
                //if (StateHelper.roleDesc != "Developers")
                if (StateHelper.isAdmin != "1")
                {
                    tab1AppointDate.StartDate = StateHelper.workingdate.AddMonths(-2);
                }
                var test = StateHelper.roleDesc;
                if (!IsPostBack)
                {
                    if (Session["UploadSuccessMessage"] != null)
                    {
                        lblMessage.Text = Session["UploadSuccessMessage"].ToString();
                        lblMessage.Visible = true;

                        Session.Remove("UploadSuccessMessage");
                    }
                    BindCombos();
                    if (StateHelper.QueryCondition != null)
                    {
                        ViewState["empNo"] = StateHelper.QueryCondition;
                        StateHelper.QueryCondition = null;
                        SetInitialExperienceColumns();
                        SetInitialEducationColumns();
                        SetInitialMedicalColumns();

                        ResetPersonalDetailsTab();
                        ResetExperienceTab();
                        ResetEducationTab();
                        ResetMedicalTab();

                        Editmode.Value = "1";
                        SetTab2GridColumns();
                        GetData();
                    }
                    else
                    {
                        Editmode.Value = "0";
                        Reset();
                        buttonscheck();
                        trUploaderWalletNo.Visible = StateHelper.isAdmin != null && StateHelper.isAdmin == "1" ? true : false;
                        btnBulkUploadWalletNo.Visible = StateHelper.isAdmin != null && StateHelper.isAdmin == "1" ? true : false;
                    }

                }
                else
                {
                    /* Appoint Date */
                    if (Request[tab1TxtAppointDate.UniqueID].Length > 0)
                    {
                        tab1TxtAppointDate.Text = Request[tab1TxtAppointDate.UniqueID];


                        if (!string.IsNullOrEmpty(tab1TxtAppointDate.Text))
                        {

                            tab1AppointDate.SelectedDate = DateTime.Parse(Request[tab1TxtAppointDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                    }

                    /* Left Date */
                    if (Request[tab1txtLeftDate.UniqueID] != null && Request[tab1txtLeftDate.UniqueID].Length > 0)
                    {
                        tab1txtLeftDate.Text = Request[tab1txtLeftDate.UniqueID];


                        if (!string.IsNullOrEmpty(tab1txtLeftDate.Text))
                        {

                            tab1LeftDate.SelectedDate = DateTime.Parse(Request[tab1txtLeftDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                    }

                    /* Birth Date */
                    if (Request[tab1TxtBirthDate.UniqueID] != null && Request[tab1TxtBirthDate.UniqueID].Length > 0)
                    {
                        tab1TxtBirthDate.Text = Request[tab1TxtBirthDate.UniqueID];


                        if (!string.IsNullOrEmpty(tab1TxtBirthDate.Text))
                        {

                            tab1BirthDate.SelectedDate = DateTime.Parse(Request[tab1TxtBirthDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                    }

                    /* Marriage Date */
                    if (Request[tab1TxtMarriageDate.UniqueID] != null && Request[tab1TxtMarriageDate.UniqueID].Length > 0)
                    {
                        tab1TxtMarriageDate.Text = Request[tab1TxtMarriageDate.UniqueID];


                        if (!string.IsNullOrEmpty(tab1TxtMarriageDate.Text))
                        {

                            tab1MarriageDate.SelectedDate = DateTime.Parse(Request[tab1TxtMarriageDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                    }

                    /* Retirement Date */
                    //if (Request[tab1TxtRetirementDate.UniqueID] != null && Request[tab1TxtRetirementDate.UniqueID].Length > 0)
                    //{
                    //    tab1TxtRetirementDate.Text = Request[tab1TxtRetirementDate.UniqueID];


                    //    if (!string.IsNullOrEmpty(tab1TxtRetirementDate.Text))
                    //    {

                    //        tab1RetirementDate.SelectedDate = DateTime.Parse(Request[tab1TxtRetirementDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                    //    }
                    //}


                    /* Payroll Date */
                    //if (Request[tab1TxtPayrollStartDate.UniqueID] != null && Request[tab1TxtPayrollStartDate.UniqueID].Length > 0)
                    //{
                    //    tab1TxtPayrollStartDate.Text = Request[tab1TxtPayrollStartDate.UniqueID];


                    //    if (!string.IsNullOrEmpty(tab1TxtPayrollStartDate.Text))
                    //    {

                    //        tab1PayrollDate.SelectedDate = DateTime.Parse(Request[tab1TxtPayrollStartDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                    //    }
                    //}



                    /* From Date */
                    if (Request[tab2TxtFromDate.UniqueID] != null && Request[tab2TxtFromDate.UniqueID].Length > 0)
                    {
                        tab2TxtFromDate.Text = Request[tab2TxtFromDate.UniqueID];


                        if (!string.IsNullOrEmpty(tab2TxtFromDate.Text))
                        {

                            tab2FromDate.SelectedDate = DateTime.Parse(Request[tab2TxtFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                    }


                    /* To Date */
                    if (Request[tab2TxtToDate.UniqueID] != null && Request[tab2TxtToDate.UniqueID].Length > 0)
                    {
                        tab2TxtToDate.Text = Request[tab2TxtToDate.UniqueID];


                        if (!string.IsNullOrEmpty(tab2TxtToDate.Text))
                        {

                            tab2ToDate.SelectedDate = DateTime.Parse(Request[tab2TxtToDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                    }



                    /* Tab3 from date */
                    /* To Date */
                    if (Request[tab3TxtFromDate.UniqueID] != null && Request[tab3TxtFromDate.UniqueID].Length > 0)
                    {
                        tab3TxtFromDate.Text = Request[tab3TxtFromDate.UniqueID];


                        if (!string.IsNullOrEmpty(tab3TxtFromDate.Text))
                        {

                            tab3FromDate.SelectedDate = DateTime.Parse(Request[tab3TxtFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                    }

                    /* Tab3 ToDate */
                    if (Request[tab3TxtToDate.UniqueID] != null && Request[tab3TxtToDate.UniqueID].Length > 0)
                    {
                        tab3TxtToDate.Text = Request[tab3TxtToDate.UniqueID];


                        if (!string.IsNullOrEmpty(tab3TxtToDate.Text))
                        {

                            tab3ToDate.SelectedDate = DateTime.Parse(Request[tab3TxtToDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                    }


                    /* tab4 FromDate */

                    if (Request[tab4TxtFromDate.UniqueID] != null && Request[tab4TxtFromDate.UniqueID].Length > 0)
                    {
                        tab4TxtFromDate.Text = Request[tab4TxtFromDate.UniqueID];


                        if (!string.IsNullOrEmpty(tab4TxtFromDate.Text))
                        {

                            tab4FromDate.SelectedDate = DateTime.Parse(Request[tab4TxtFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                    }

                    /* Tab4 ToDate */
                    if (Request[tab4TxtToDate.UniqueID] != null && Request[tab4TxtToDate.UniqueID].Length > 0)
                    {
                        tab4TxtToDate.Text = Request[tab4TxtToDate.UniqueID];


                        if (!string.IsNullOrEmpty(tab4TxtToDate.Text))
                        {

                            tab4ToDate.SelectedDate = DateTime.Parse(Request[tab4TxtToDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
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
        else
        {
            string redirectPath = LCS.GetRedirectUrl("~/login.aspx", Request);
            Session.Abandon();
            Response.Redirect(redirectPath, true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }


    protected void Reset()
    {
        Session[page_id] = null;
        ViewState["empNo"] = null;
        Editmode.Value = "0";

        SetInitialExperienceColumns();
        SetInitialEducationColumns();
        SetInitialMedicalColumns();

        ResetPersonalDetailsTab();
        ResetExperienceTab();
        ResetEducationTab();
        ResetMedicalTab();
    }
    private void BindCombos()
    {
        using (var con = DAL.GetConnection())
        {
            var countryiesList = LCS.GetCountries(con, true);


            //tab1DropDownBirthCountry.DataTextField = "FullName";
            //tab1DropDownBirthCountry.DataValueField = "Code";
            //tab1DropDownBirthCountry.DataSource = countryiesList.Copy();
            //tab1DropDownBirthCountry.DataBind();

            //var departmentList = LCS.GetDepartments(con, true);
            //tab1DropDownDepartment.DataTextField = "FullName";
            //tab1DropDownDepartment.DataValueField = "Code";
            //tab1DropDownDepartment.DataSource = departmentList.Copy();
            //tab1DropDownDepartment.DataBind();





            tab1DropDownpPcountry.DataTextField = "FullName";
            tab1DropDownpPcountry.DataValueField = "code";
            tab1DropDownpPcountry.DataSource = countryiesList.Copy();
            tab1DropDownpPcountry.DataBind();


            //tab1DropDownTempCountry.DataTextField = "FullName";
            //tab1DropDownTempCountry.DataValueField = "Code";
            //tab1DropDownTempCountry.DataSource = countryiesList.Copy();
            //tab1DropDownTempCountry.DataBind();


            tab3DdlCountry.DataTextField = "FullName";
            tab3DdlCountry.DataValueField = "code";
            tab3DdlCountry.DataSource = countryiesList.Copy();
            tab3DdlCountry.DataBind();


            var employeeTypes = LCS.GetEmployeeTypes(true);

            tab1DropDownEmployeeType.DataTextField = "FullName";
            tab1DropDownEmployeeType.DataValueField = "Code";
            tab1DropDownEmployeeType.DataSource = employeeTypes;
            tab1DropDownEmployeeType.DataBind();

            var employeeJobType = LCS.GetEmployeeJobTypes(con, true);

            tab1DDLjobMode.DataTextField = "Name";
            tab1DDLjobMode.DataValueField = "ID";
            tab1DDLjobMode.DataSource = employeeJobType;
            tab1DDLjobMode.DataBind();


            var divlist = LCS.GetDivision(con, Convert.ToInt32(tab1DropDownpPCompany.SelectedValue.Trim()), true);
            tab1DropDownDivision.DataTextField = "Name";
            tab1DropDownDivision.DataValueField = "Divisionid";
            tab1DropDownDivision.DataSource = divlist.Copy();
            tab1DropDownDivision.DataBind();

            var BUlist = LCS.GetBussinessUnit(con, true);
            tab1DropDownBU.DataTextField = "Name";
            tab1DropDownBU.DataValueField = "BUID";
            tab1DropDownBU.DataSource = BUlist.Copy();
            tab1DropDownBU.DataBind();




        }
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
            //  DataTable employeeDesignationData = new DataTable();
            //   DataTable employeeLocationData = new DataTable();
            //  DataTable employeeDivisionData = new DataTable();
            //   DataTable employeeBUData = new DataTable();
            //    DataTable employeeCompanyData = new DataTable();

            _empNo = ViewState["empNo"].ToString();


            using (var con = DAL.GetConnection())
            {
                ///#### Set Head Values
                string sqlQueryPersonalDetail = @"SELECT 
p.EMP_NO,
APPOINT_DATE,
LEFT_DATE,
NAME,
F_NAME,
MARITAL_STATUS,
GENDER,
P_ADDRESS_1,
(SELECT CompanyID FROM  `hr_empcompanydetails` cd WHERE cd.Emp_no =EMP_NO ORDER BY cd.Created_Date DESC LIMIT 1) AS CompanyID,
P_COUNTRY_CODE,
(SELECT c.RZoneCode FROM  `hr_city` c WHERE c.Code = P_CITY_CODE  ) AS ZoneID,
P_CITY_CODE,
(SELECT `LocationId` FROM  `hr_employeelocationdetails` ld WHERE ld.Emp_no =@Emp_No ORDER BY ld.Created_Date DESC LIMIT 1) AS LocationId,
(SELECT he.JobCode FROM hr_employeejobdetails he WHERE he.Emp_No=@Emp_No ORDER BY he.Created_Date DESC LIMIT 1) AS JobCode,
(SELECT el.`Divisionid` AS DivisionId FROM  `hr_employeedivisiondetails` el WHERE el.Emp_No=@Emp_No ORDER BY el.`Created_Date` DESC LIMIT 1) AS DivisionId,
P_PHONE,
T_ADDRESS_1,
T_ADDRESS_2,
T_CITY_CODE,
T_COUNTRY_CODE,
T_PHONE,
CELL_CONTACT_1,
CELL_CONTACT_2,
EMERG_CONTACT_1,
EMERG_CONTACT_2,
RELIGION,
NATIONALITY,
NIC_NO,
BLOOD_GRP,
NTN_NO,
EOBI_NO,
BIRTH_DATE,
BIRTH_COUNTRY_CODE,
BIRTH_CITY_CODE,
generate_salary,
EMP_STATUS,
MOTHER_TONGUE,
MARRIAGE_DATE,
RETIREMENT_DATE,
EMAIL_ADD,
MARK_OF_ID,
PASSPORT_NO,  
PAYROLL_START_DATE,
EMPLOYEE_TYPE,
p.Comments,
photo  ,
attandanceid,
emp_glcode,
CASE dual_job_approve
WHEN 'NA'  THEN 
'NOT Applicable' 
WHEN 'N' THEN 'Not Approved' 
ELSE 'Approved' 
END dual_job,
emp_replace,
Emp_WalletNumber,
`IsConfirmed`,
JobTypeId,
(SELECT `ReportToEmpNo` FROM `definehierarchy` WHERE Emp_no =p.EMP_NO ) AS ReportToEmpNo,
(SELECT NAME FROM hr_employeepersonaldetail WHERE Emp_no =(SELECT `ReportToEmpNo` FROM `definehierarchy` WHERE Emp_no =p.EMP_NO ) ) AS ReportToEmpName,
ThirdPartyID,
IsExecutive,
IsTemperory
FROM
hr_employeepersonaldetail p  
WHERE p.EMP_NO=@EMP_NO";

                employeePersonalData = DAL.ExecuteDataTable(con, CommandType.Text, sqlQueryPersonalDetail, new MySqlParameter("@EMP_NO", _empNo));
                if (employeePersonalData.Rows.Count > 0 && employeePersonalData != null)
                {
                    if (employeePersonalData.Rows[0]["EMP_NO"] != DBNull.Value)
                    {

                        tab1TxtEmployeeNo.Text = employeePersonalData.Rows[0]["EMP_NO"].ToString();
                    }



                    if (employeePersonalData.Rows[0]["APPOINT_DATE"] != DBNull.Value)
                    {

                        tab1AppointDate.SelectedDate = Convert.ToDateTime(employeePersonalData.Rows[0]["APPOINT_DATE"]);

                    }
                    else
                    {
                        tab1AppointDate.SelectedDate = null;
                    }
                    if (employeePersonalData.Rows[0]["LEFT_DATE"] != DBNull.Value)
                    {
                        tab1LeftDate.SelectedDate = Convert.ToDateTime(employeePersonalData.Rows[0]["LEFT_DATE"]);
                    }
                    else
                    {
                        tab1LeftDate.SelectedDate = null;
                    }
                    if (employeePersonalData.Rows[0]["NAME"] != DBNull.Value)
                    {
                        tab1TxtName.Text = employeePersonalData.Rows[0]["NAME"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["F_NAME"] != DBNull.Value)
                    {
                        tab1TxtFatherName.Text = employeePersonalData.Rows[0]["F_NAME"].ToString(); ;
                    }
                    if (employeePersonalData.Rows[0]["MARITAL_STATUS"] != DBNull.Value)
                    {
                        tab1DropDownMaritalStatus.SelectedValue = employeePersonalData.Rows[0]["MARITAL_STATUS"].ToString();
                        if (employeePersonalData.Rows[0]["MARITAL_STATUS"].ToString() == "S")
                        {
                            tab1TxtMarriageDate.Enabled = false;
                            tab1TxtMarriageDate.Text = "";
                        }
                        else
                        {
                            tab1TxtMarriageDate.Enabled = true;
                            tab1TxtMarriageDate.Text = "";
                        }

                    }
                    if (employeePersonalData.Rows[0]["GENDER"] != DBNull.Value)
                    {
                        tab1DropDownGender.SelectedValue = employeePersonalData.Rows[0]["GENDER"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["P_ADDRESS_1"] != DBNull.Value)
                    {
                        tab1TxtPAddress1.Text = employeePersonalData.Rows[0]["P_ADDRESS_1"].ToString();
                    }

                    if (employeePersonalData.Rows[0]["P_COUNTRY_CODE"] != DBNull.Value)
                    {

                        tab1DropDownpPcountry.SelectedValue = (employeePersonalData.Rows[0]["P_COUNTRY_CODE"]).ToString();
                        EmpPCountryCodeInDB = Convert.ToInt32(tab1DropDownpPcountry.SelectedValue);
                        tab1DropDownpPcountry_SelectedIndexChanged(null, EventArgs.Empty);

                    }
                    if (employeePersonalData.Rows[0]["CompanyID"] != DBNull.Value)
                    {

                        tab1DropDownpPCompany.SelectedValue = employeePersonalData.Rows[0]["CompanyID"].ToString();
                        EmpPCompanyCodeInDB = Convert.ToInt32(tab1DropDownpPCompany.SelectedValue);
                        tab1DropDownpPCompany_SelectedIndexChanged(null, EventArgs.Empty);
                    }

                    if (employeePersonalData.Rows[0]["ZoneID"] != DBNull.Value)
                    {


                        tab1DropDownZone.SelectedValue = employeePersonalData.Rows[0]["ZoneID"].ToString();

                        tab1DropDownZone_SelectedIndexChanged(null, EventArgs.Empty);
                        // Faheem Department tab1DropDownPCity_SelectedIndexChanged(null, null);
                    }
                    if (employeePersonalData.Rows[0]["P_CITY_CODE"] != DBNull.Value)
                    {

                        //tab1DropDownPCity.DataTextField = "FullName";
                        //tab1DropDownPCity.DataValueField = "Code";
                        //tab1DropDownPCity.DataSource = LCS.GetCities(con, employeePersonalData.Rows[0]["P_COUNTRY_CODE"].ToString(), "0", true);
                        //tab1DropDownPCity.DataBind();
                        tab1DropDownPCity.SelectedValue = employeePersonalData.Rows[0]["P_CITY_CODE"].ToString();
                        EmpPCityCodeInDB = tab1DropDownPCity.SelectedValue.Trim();
                        tab1DropDownPCity_SelectedIndexChanged(null, EventArgs.Empty);

                        //  tab1DropDownPCity_SelectedIndexChanged(null, EventArgs.Empty);
                        // Faheem Department tab1DropDownPCity_SelectedIndexChanged(null, null);
                    }
                    if (employeePersonalData.Rows[0]["LocationId"] != DBNull.Value)
                    {

                        tab1DropDownLocation.SelectedValue = employeePersonalData.Rows[0]["LocationId"].ToString();
                        tab1DropDownLocation_SelectedIndexChanged(null, EventArgs.Empty);
                        EmpPLocCodeInDB = Convert.ToInt32(tab1DropDownLocation.SelectedValue);
                    }

                    if (employeePersonalData.Rows[0]["DivisionId"] != DBNull.Value)
                    {

                        tab1DropDownDivision.SelectedValue = Convert.ToInt32(employeePersonalData.Rows[0]["DivisionId"]).ToString();
                        EmpDivIDInDB = Convert.ToInt32(tab1DropDownDivision.SelectedValue);
                    }



                    if (employeePersonalData.Rows[0]["P_PHONE"] != DBNull.Value)
                    {
                        //  tab1TxtPphoneNo.Text = employeePersonalData.Rows[0]["P_PHONE"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["T_ADDRESS_1"] != DBNull.Value)
                    {
                        tab1TxtTAddress1.Text = employeePersonalData.Rows[0]["T_ADDRESS_1"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["T_ADDRESS_2"] != DBNull.Value)
                    {
                        tab1TxtTAddress2.Text = employeePersonalData.Rows[0]["T_ADDRESS_2"].ToString();
                    }

                    /* if (employeePersonalData.Rows[0]["T_COUNTRY_CODE"] != DBNull.Value)
                     {
                         tab1DropDownTempCountry.SelectedValue = employeePersonalData.Rows[0]["T_COUNTRY_CODE"].ToString();
                     }
                     if (employeePersonalData.Rows[0]["T_CITY_CODE"] != DBNull.Value)
                     {
                         tab1DropDownTCity.DataTextField = "FullName";
                         tab1DropDownTCity.DataValueField = "Code";
                         tab1DropDownTCity.DataSource = LCS.GetCities(con, employeePersonalData.Rows[0]["T_COUNTRY_CODE"].ToString(), "0", true);
                         tab1DropDownTCity.DataBind();
                         tab1DropDownTCity.SelectedValue = employeePersonalData.Rows[0]["T_CITY_CODE"].ToString();
                     }
                     if (employeePersonalData.Rows[0]["T_PHONE"] != DBNull.Value)
                     {
                         tab1TxtTPhoneNo.Text = employeePersonalData.Rows[0]["T_PHONE"].ToString();
                     }*/
                    if (employeePersonalData.Rows[0]["CELL_CONTACT_1"] != DBNull.Value)
                    {
                        tab1TxtCellContact1.Text = employeePersonalData.Rows[0]["CELL_CONTACT_1"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["CELL_CONTACT_2"] != DBNull.Value)
                    {
                        tab1TxtCellContact2.Text = employeePersonalData.Rows[0]["CELL_CONTACT_2"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["EMERG_CONTACT_1"] != DBNull.Value)
                    {
                        tab1TxtEmergencyContactNo1.Text = employeePersonalData.Rows[0]["EMERG_CONTACT_1"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["EMERG_CONTACT_2"] != DBNull.Value)
                    {
                        tab1TxtEmergencyContactNo2.Text = employeePersonalData.Rows[0]["EMERG_CONTACT_2"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["RELIGION"] != DBNull.Value)
                    {
                        tab1TxtRelegion.Text = employeePersonalData.Rows[0]["RELIGION"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["NATIONALITY"] != DBNull.Value)
                    {
                        tab1TxtNationality.Text = employeePersonalData.Rows[0]["NATIONALITY"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["NIC_NO"] != DBNull.Value)
                    {
                        tab1TxtNIC.Text = employeePersonalData.Rows[0]["NIC_NO"].ToString();
                        lbloldnic.Text = employeePersonalData.Rows[0]["NIC_NO"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["BLOOD_GRP"] != DBNull.Value)
                    {
                        tab1TxtBloodGroup.Text = employeePersonalData.Rows[0]["BLOOD_GRP"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["NTN_NO"] != DBNull.Value)
                    {
                        tab1TxtNtnNo.Text = employeePersonalData.Rows[0]["NTN_NO"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["EOBI_NO"] != DBNull.Value)
                    {
                        tab1TxtEobiNo.Text = employeePersonalData.Rows[0]["EOBI_NO"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["BIRTH_DATE"] != DBNull.Value)
                    {
                        tab1BirthDate.SelectedDate = Convert.ToDateTime(employeePersonalData.Rows[0]["BIRTH_DATE"]);
                    }
                    else
                    {
                        tab1BirthDate.SelectedDate = null;
                    }
                    /*  if (employeePersonalData.Rows[0]["BIRTH_COUNTRY_CODE"] != DBNull.Value)
                      {
                          tab1DropDownBirthCountry.SelectedValue = employeePersonalData.Rows[0]["BIRTH_COUNTRY_CODE"].ToString();
                      }
                      if (employeePersonalData.Rows[0]["BIRTH_CITY_CODE"] != DBNull.Value)
                      {
                          tab1DropDownBirthCity.DataTextField = "FullName";
                          tab1DropDownBirthCity.DataValueField = "Code";
                          tab1DropDownBirthCity.DataSource = LCS.GetCities(con, employeePersonalData.Rows[0]["BIRTH_COUNTRY_CODE"].ToString(), "0", true);
                          tab1DropDownBirthCity.DataBind();
                          tab1DropDownBirthCity.SelectedValue = employeePersonalData.Rows[0]["BIRTH_CITY_CODE"].ToString();
                      }*/
                    if (employeePersonalData.Rows[0]["generate_salary"] != DBNull.Value)
                    {
                        tab1DropDowngeneratesalary.SelectedValue = employeePersonalData.Rows[0]["generate_salary"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["EMP_STATUS"] != DBNull.Value)
                    {
                        if (employeePersonalData.Rows[0]["EMP_STATUS"].ToString() == "A")
                        {
                            txtemployeestatus.Text = "Active";
                        }
                        else if (employeePersonalData.Rows[0]["EMP_STATUS"].ToString() == "S")
                        {
                            txtemployeestatus.Text = "Settlement";
                        }
                        else
                        {
                            txtemployeestatus.Text = "Inactive";
                        }
                    }
                    if (employeePersonalData.Rows[0]["MOTHER_TONGUE"] != DBNull.Value)
                    {
                        tab1TxtMotherTongue.Text = employeePersonalData.Rows[0]["MOTHER_TONGUE"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["MARRIAGE_DATE"] != DBNull.Value)
                    {
                        tab1MarriageDate.SelectedDate = Convert.ToDateTime(employeePersonalData.Rows[0]["MARRIAGE_DATE"]);
                    }
                    else
                    {
                        tab1MarriageDate.SelectedDate = null;
                    }
                    //if (employeePersonalData.Rows[0]["RETIREMENT_DATE"] != DBNull.Value)
                    //{
                    //    tab1RetirementDate.SelectedDate = Convert.ToDateTime(employeePersonalData.Rows[0]["RETIREMENT_DATE"]);
                    //}
                    //else
                    //{
                    //    tab1RetirementDate.SelectedDate = null;
                    //}
                    if (employeePersonalData.Rows[0]["EMAIL_ADD"] != DBNull.Value)
                    {
                        tab1TxtEmailAddress.Text = employeePersonalData.Rows[0]["EMAIL_ADD"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["MARK_OF_ID"] != DBNull.Value)
                    {
                        tab1TxtmarkOfId.Text = employeePersonalData.Rows[0]["MARK_OF_ID"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["PASSPORT_NO"] != DBNull.Value)
                    {
                        tab1TxtPassportNo.Text = employeePersonalData.Rows[0]["PASSPORT_NO"].ToString();
                        lblkhandan.Text = employeePersonalData.Rows[0]["PASSPORT_NO"].ToString();
                    }

                    //if (employeePersonalData.Rows[0]["PAYROLL_START_DATE"] != DBNull.Value)
                    //{
                    //    tab1PayrollDate.SelectedDate = Convert.ToDateTime(employeePersonalData.Rows[0]["PAYROLL_START_DATE"]);
                    //}
                    //else
                    //{
                    //    tab1PayrollDate.SelectedDate = null;
                    //}
                    if (employeePersonalData.Rows[0]["EMPLOYEE_TYPE"] != DBNull.Value)
                    {
                        tab1DropDownEmployeeType.SelectedValue = employeePersonalData.Rows[0]["EMPLOYEE_TYPE"].ToString();
                        tab1DropDownEmployeeType_SelectedIndexChanged(null, EventArgs.Empty);
                        if (employeePersonalData.Rows[0]["ThirdPartyID"] != DBNull.Value)
                        {
                            tab1DropDownvendor.SelectedValue = employeePersonalData.Rows[0]["ThirdPartyID"].ToString();
                        }
                    }
                    if (employeePersonalData.Rows[0]["Comments"] != DBNull.Value)
                    {
                        tab1TxtComments.Text = employeePersonalData.Rows[0]["Comments"].ToString();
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
                        tab1txtAttendenceCode.Text = employeePersonalData.Rows[0]["attandanceid"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["emp_glcode"] != DBNull.Value)
                    {
                        lblglcode.Text = employeePersonalData.Rows[0]["emp_glcode"].ToString();
                    }

                    txtdualjobs.Text = employeePersonalData.Rows[0]["dual_job"].ToString();

                    if (employeePersonalData.Rows[0]["Emp_WalletNumber"] != DBNull.Value)
                    {
                        tab1txtWalletNumber.Text = employeePersonalData.Rows[0]["Emp_WalletNumber"].ToString();
                    }

                    //if (employeePersonalData.Rows[0]["ManagerialStatus"] != DBNull.Value)
                    //{
                    //    ManagerialStatus.SelectedValue = employeePersonalData.Rows[0]["ManagerialStatus"].ToString();
                    //}

                    //if (employeePersonalData.Rows[0]["IsConfirmed"] != DBNull.Value)
                    //{
                    //    ddlProbstatus.SelectedValue = (employeePersonalData.Rows[0]["IsConfirmed"]).ToString() == "1" ? "Y" : "N";

                    //}
                    if (employeePersonalData.Rows[0]["IsConfirmed"] != DBNull.Value &&
    employeePersonalData.Rows[0]["IsTemperory"] != DBNull.Value)
                    {
                        string isConfirmed = employeePersonalData.Rows[0]["IsConfirmed"].ToString();
                        string isTemporary = employeePersonalData.Rows[0]["IsTemperory"].ToString();

                        if (isConfirmed == "1")
                            ddlProbstatus.SelectedValue = "Y";
                        else if (isTemporary == "1")
                            ddlProbstatus.SelectedValue = "T";
                        else
                            ddlProbstatus.SelectedValue = "N";
                    }

                    if (employeePersonalData.Rows[0]["ReportToEmpNo"] != DBNull.Value)
                    {

                        txtEmployeeCode.Text = employeePersonalData.Rows[0]["ReportToEmpNo"].ToString().TrimStart(new Char[] { '0' });
                        hfEmployeeCode.Value = employeePersonalData.Rows[0]["ReportToEmpNo"].ToString().TrimStart(new Char[] { '0' });
                        txtEmployeeDescription.Text = employeePersonalData.Rows[0]["ReportToEmpName"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["JobTypeId"] != DBNull.Value)
                    {
                        tab1DDLjobMode.SelectedValue = employeePersonalData.Rows[0]["JobTypeId"].ToString();
                    }
                    if (employeePersonalData.Rows[0]["IsExecutive"] != DBNull.Value)
                    {
                        string IsExecutive = employeePersonalData.Rows[0]["IsExecutive"].ToString();

                        if (IsExecutive == "1" || IsExecutive == "b'1'")
                        {
                            ddlPayrollType.SelectedValue = "b'1'";
                        }
                        else
                        {
                            ddlPayrollType.SelectedValue = "b'00000000'";
                        }
                    }





                    /* Getting Employee Experience Records */
                    string sqlQueryEmployeeExperience = @"SELECT   
 ex.sno,  
ex.OrganizationName,
  ex.Designation,
  ex.FromDate,
  ex.ToDate,
  ex.ReasonForLeaving,
  ex.Comments,
(ifnull((SELECT count(*) FROM hr_docs where emp_no=ex.emp_no and trim(SNo)=trim(ex.sno) and DocFlag='EX'),0))hasFile,
'D' as picFlag
FROM
  hr_employeeexperience ex
                    WHERE 	ex.emp_no='" + _empNo + "'";
                    tab2TxtEmployeeNo.Text = _empNo;
                    employeeExperienceData = DAL.ExecuteDataTable(con, CommandType.Text, sqlQueryEmployeeExperience);
                    tab2TxtEmployeeNo.Text = _empNo;


                    employeeExperienceData.PrimaryKey = new DataColumn[] { employeeExperienceData.Columns["sno"] };
                    employeeExperienceData.DefaultView.RowStateFilter = DataViewRowState.OriginalRows;
                    employeeExperienceData.AcceptChanges();
                    tab2Dg1.DataSource = employeeExperienceData;
                    tab2Dg1.DataBind();
                    Session[page_id] = employeeExperienceData;


                    /* Getting Employee Education Details */


                    string sqlQueryEmployeeEducation = @"SELECT   
  ED.sno,
  ED.DegreeTitle,
  ED.Area,
  ED.InstitutionName,
  ED.InstitutionType,
  ED.CountryCode,
  ED.CityCode,
  ED.FromDate,
  ED.ToDate,
  ED.Grade,
  ED.Status,
  ED.Comments,
  (ifnull((SELECT count(*) FROM hr_docs where emp_no=ED.emp_no and trim(SNo)=trim(ED.sno) and DocFlag='ED'),0))hasFile,
'D' as picFlag
FROM
  hr_employeeeducation ED
where Emp_No=@Emp_No
";
                    employeeEducationData = DAL.ExecuteDataTable(con, CommandType.Text, sqlQueryEmployeeEducation, new MySqlParameter("@Emp_No", _empNo));

                    tab3TxtEmployeeNo.Text = _empNo;
                    if (employeeEducationData != null)
                    {
                        employeeEducationData.PrimaryKey = new DataColumn[] { employeeEducationData.Columns["sno"] };
                        employeeEducationData.DefaultView.RowStateFilter = DataViewRowState.OriginalRows;
                        employeeEducationData.AcceptChanges();
                        ViewState["educationGridData"] = employeeEducationData;
                        tab3EducationGrid.DataSource = employeeEducationData;
                        tab3EducationGrid.DataBind();
                    }


                    /* Getting Employee Medical Records */

                    string sqlQueryEmployeeMedical = @"SELECT   
ED.sno,  
ED.DiseaseName,
  ED.DiagnosticDetail,
  ED.FromDate,
  ED.ToDate,
  ED.Checkup_HospitalName,
  ED.Checkup_DoctorName,
  ED.TreatmentDetail,
  ED.CurrentSituation,
  ED.Comments,
    (ifnull((SELECT count(*) FROM hr_docs where emp_no=ED.emp_no and trim(SNo)=trim(ED.sno) and DocFlag='ME'),0))hasFile,
'D' as picFlag
FROM
  hr_employeemedical ED
where Emp_No=@Emp_No
";
                    employeeMedicalData = DAL.ExecuteDataTable(con, CommandType.Text, sqlQueryEmployeeMedical, new MySqlParameter("@Emp_No", _empNo));

                    tab4TxtEmployeeNo.Text = _empNo;
                    if (employeeMedicalData != null)
                    {
                        employeeMedicalData.PrimaryKey = new DataColumn[] { employeeMedicalData.Columns["sno"] };
                        employeeMedicalData.DefaultView.RowStateFilter = DataViewRowState.OriginalRows;
                        employeeMedicalData.AcceptChanges();
                        ViewState["MedicalData"] = employeeMedicalData;
                        tab4MedicalGrid.DataSource = employeeMedicalData;
                        tab4MedicalGrid.DataBind();
                    }

                    /* Getting Employee Department */

                    string departmentQuery = @"SELECT s.`ParentID`,p.`BUID` ,DeptCode, s.`FullName` AS SubDept
FROM hr_employeedepartmentdetails d 
INNER JOIN `hr_subdepartment` s ON s.`SDID` = d.`DeptCode`
INNER JOIN hr_parentdepartment p ON p.pdid =  s.`ParentID`
WHERE Emp_No=@Emp_No
ORDER BY d.Created_Date DESC LIMIT 1;
";
                    employeeDepartmentData = DAL.ExecuteDataTable(con, CommandType.Text, departmentQuery, new MySqlParameter("@Emp_No", _empNo));

                    if (employeeDepartmentData != null && employeeDepartmentData.Rows.Count > 0)
                    {
                        if (employeeDepartmentData.Rows[0]["BUID"] != DBNull.Value)
                        {

                            tab1DropDownBU.SelectedValue = employeeDepartmentData.Rows[0]["BUId"].ToString();
                            EmpBUIDInDB = Convert.ToInt32(tab1DropDownBU.SelectedValue);
                            tab1DropDownBU_SelectedIndexChanged(null, EventArgs.Empty);
                        }

                        if (employeeDepartmentData.Rows[0]["ParentID"] != DBNull.Value)
                        {
                            tab1DropDownParentDepartment.SelectedValue = employeeDepartmentData.Rows[0]["ParentID"].ToString();
                            tab1DropDownParentDepartment_SelectedIndexChanged(null, null);

                            if (employeeDepartmentData.Rows[0]["DeptCode"] != DBNull.Value)
                            {
                                tab1DropDownDepartment.SelectedValue = employeeDepartmentData.Rows[0]["DeptCode"].ToString();
                                EmpDeptIDInDB = tab1DropDownDepartment.SelectedValue.ToString().Trim();
                                tab1DropDownDepartment_SelectedIndexChanged(null, null);

                            }
                            if (employeePersonalData.Rows[0]["JobCode"] != DBNull.Value)
                            {
                                tab1DropDowndesignation.SelectedValue = employeePersonalData.Rows[0]["JobCode"].ToString();
                                EmpDesigIDInDB = tab1DropDowndesignation.SelectedValue.ToString().Trim();
                                // tab1DropDowndesignation.Enabled = false;
                            }


                        }

                        //if (employeeDepartmentData.Rows.Count > 0)
                        //{
                        //    tab1DropDownDepartment.DataTextField = "FullName";
                        //    tab1DropDownDepartment.DataValueField = "Code";
                        //    tab1DropDownDepartment.DataSource = employeeDepartmentData;
                        //    tab1DropDownDepartment.DataBind();
                        //    tab1DropDownDepartment.SelectedIndex = 0;
                        //    tab1DropDownDepartment.Enabled = false;

                        //}
                        //else
                        //{
                        //    departmentQuery = string.Empty;
                        //    departmentQuery = "SELECT CODE, FullName FROM hr_department WHERE city_id = @cityId ORDER BY FullName ASC";
                        //    employeeDepartmentData = DAL.ExecuteDataTable(con, CommandType.Text, departmentQuery, new MySqlParameter("@cityId", tab1DropDownPCity.SelectedValue.ToString()));

                        //    DataRow ddlDeptRow = employeeDepartmentData.NewRow();
                        //    ddlDeptRow["Code"] = "0";
                        //    ddlDeptRow["FullName"] = "-- Please Select --";
                        //    employeeDepartmentData.Rows.InsertAt(ddlDeptRow, 0);
                        //    tab1DropDownDepartment.DataTextField = "FullName";
                        //    tab1DropDownDepartment.DataValueField = "Code";
                        //    tab1DropDownDepartment.DataSource = employeeDepartmentData;
                        //    tab1DropDownDepartment.DataBind();
                        //    tab1DropDownDepartment.SelectedIndex = 0;
                        //    tab1DropDownDepartment.Enabled = true;
                        //}
                    }
                    tab1DropDownDepartment_SelectedIndexChanged(null, null);
                    if (!string.IsNullOrEmpty(employeePersonalData.Rows[0]["emp_replace"].ToString()))
                    {
                        tab1DropDownreplacement.SelectedValue = employeePersonalData.Rows[0]["emp_replace"].ToString();
                    }

                    /* Getting Employee Designation 

                    string designationQuery = @"SELECT he.JobCode FROM hr_employeejobdetails he where he.Emp_No=@Emp_No order by he.code desc limit 1;";
                    employeeDesignationData = DAL.ExecuteDataTable(con, CommandType.Text, designationQuery, new MySqlParameter("@Emp_No", _empNo));
                    if (employeeDesignationData != null)
                    {
                        if (employeeDesignationData.Rows.Count > 0)
                        {
                            if (employeeDesignationData.Rows[0]["JobCode"] != DBNull.Value)
                            {
                                tab1DropDowndesignation.SelectedValue = employeeDesignationData.Rows[0]["JobCode"].ToString();
                                tab1DropDowndesignation.Enabled = false;
                            }
                        }
                        else
                        {
                            tab1DropDowndesignation.Enabled = true;
                        }
                    }

                    tab1DropDownPCity_SelectedIndexChanged(null, null);
                    string locationQuery = @"SELECT el.`LocationId` FROM  `hr_employeelocationdetails` el WHERE el.Emp_No=@Emp_No  ORDER BY el.Created_Date DESC LIMIT 1;";
                    employeeLocationData = DAL.ExecuteDataTable(con, CommandType.Text, locationQuery, new MySqlParameter("@Emp_No", _empNo));
                    if (employeeLocationData != null)
                    {
                        if (employeeLocationData.Rows.Count > 0)
                        {
                            if (employeeLocationData.Rows[0]["LocationId"] != DBNull.Value)
                            {
                                tab1DropDownLocation.SelectedValue = employeeLocationData.Rows[0]["LocationId"].ToString();
                                tab1DropDownLocation.Enabled = false;
                                EmpPLocCodeInDB = Convert.ToInt32(tab1DropDownLocation.SelectedValue);
                            }
                        }
                        else
                        {
                            tab1DropDownLocation.Enabled = true;
                        }
                    }

                    string DivisionQuery = @"SELECT el.`Divisionid` AS DivisionId FROM  `hr_employeedivisiondetails` el WHERE el.Emp_No=@Emp_No ORDER BY el.`Created_Date` DESC LIMIT 1;";
                    employeeDivisionData = DAL.ExecuteDataTable(con, CommandType.Text, DivisionQuery, new MySqlParameter("@Emp_No", _empNo));
                    if (employeeDivisionData != null)
                    {
                        if (employeeDivisionData.Rows.Count > 0)
                        {
                            if (employeeDivisionData.Rows[0]["DivisionId"] != DBNull.Value)
                            {
                                tab1DropDownDivision.SelectedValue = employeeDivisionData.Rows[0]["DivisionId"].ToString();
                                EmpDivIDInDB = Convert.ToInt32(tab1DropDownDivision.SelectedValue);
                               // tab1DropDownDivision.Enabled = false;
                            }
                        }
                        else
                        {
                            tab1DropDownDivision.Enabled = true;
                        }
                    }
*/

                    tabSupDocsTxtEmployeeNo.Text = _empNo;

                    if (employeePersonalData.Rows[0]["EMP_STATUS"].ToString() == "A")
                    {
                        buttonscheck();
                    }
                    else
                    {
                        tab1BtnSave.Enabled = false;
                        tab1BtnUpdate.Enabled = true;
                        tab1BtnDelete.Enabled = false;
                    }


                    // tab1DropDownreplacement.Enabled = false;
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
        dt.Columns.Add(new DataColumn("CountryCode", typeof(string)));
        dt.Columns.Add(new DataColumn("CityCode", typeof(string)));
        dt.Columns.Add(new DataColumn("FromDate", typeof(string)));
        dt.Columns.Add(new DataColumn("ToDate", typeof(string)));
        dt.Columns.Add(new DataColumn("Grade", typeof(string)));
        dt.Columns.Add(new DataColumn("Status", typeof(string)));
        dt.Columns.Add(new DataColumn("Comments", typeof(string)));
        dt.Columns.Add(new DataColumn("hasFile", typeof(int))
        {
            DefaultValue = 0
        });
        dt.Columns.Add(new DataColumn("picFlag", typeof(string))
        {
            DefaultValue = "N"
        });
        dt.Columns.Add(new DataColumn("sno", typeof(string))
        {
            DefaultValue = ""
        });
        dt.PrimaryKey = new DataColumn[] { dt.Columns["sno"] };

        dt.AcceptChanges();

        //Store the DataTable in ViewState
        ViewState["educationGridData"] = dt;
        tab3EducationGrid.DataSource = dt;
        tab3EducationGrid.DataBind();

    }
    protected void SetInitialExperienceColumns()
    {

        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("OrganizationName", typeof(string)));
        dt.Columns.Add(new DataColumn("Designation", typeof(string)));
        dt.Columns.Add(new DataColumn("FromDate", typeof(string)));
        dt.Columns.Add(new DataColumn("ToDate", typeof(string)));
        dt.Columns.Add(new DataColumn("ReasonForLeaving", typeof(string)));
        dt.Columns.Add(new DataColumn("Comments", typeof(string)));
        dt.Columns.Add(new DataColumn("hasFile", typeof(int))
        {
            DefaultValue = 0
        });
        dt.Columns.Add(new DataColumn("picFlag", typeof(string))
        {
            DefaultValue = "N"
        });
        dt.Columns.Add(new DataColumn("sno", typeof(string))
        {
            DefaultValue = ""
        });

        dt.PrimaryKey = new DataColumn[] { dt.Columns["sno"] };
        dt.AcceptChanges();

        //Store the DataTable in ViewState
        Session[page_id] = dt;
        tab2Dg1.DataSource = dt;
        tab2Dg1.DataBind();


    }

    private void SetInitialMedicalColumns()
    {


        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("DiseaseName", typeof(string)));
        dt.Columns.Add(new DataColumn("DiagnosticDetail", typeof(string)));
        dt.Columns.Add(new DataColumn("FromDate", typeof(string)));
        dt.Columns.Add(new DataColumn("ToDate", typeof(string)));
        dt.Columns.Add(new DataColumn("Checkup_HospitalName", typeof(string)));
        dt.Columns.Add(new DataColumn("Checkup_DoctorName", typeof(string)));
        dt.Columns.Add(new DataColumn("TreatmentDetail", typeof(string)));
        dt.Columns.Add(new DataColumn("CurrentSituation", typeof(string)));
        dt.Columns.Add(new DataColumn("Comments", typeof(string)));
        dt.Columns.Add(new DataColumn("hasFile", typeof(int))
        {
            DefaultValue = 0
        });
        dt.Columns.Add(new DataColumn("picFlag", typeof(string))
        {
            DefaultValue = "N"
        });
        dt.Columns.Add(new DataColumn("sno", typeof(string))
        {
            DefaultValue = ""
        });
        dt.PrimaryKey = new DataColumn[] { dt.Columns["sno"] };

        dt.AcceptChanges();

        //Store the DataTable in ViewState
        ViewState["MedicalData"] = dt;
        tab4MedicalGrid.DataSource = dt;
        tab4MedicalGrid.DataBind();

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

    protected void btndeletrow_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btn = (ImageButton)sender;
            Label _sno = (Label)btn.FindControl("lblSno");

            if (Session[page_id] != null)
            {
                DataTable dtCurrentTable = ((DataTable)(Session[page_id])).Copy();
                if (dtCurrentTable.Rows.CountUndeletedRows() > 0)
                {
                    dtCurrentTable.Rows.Find(_sno.Text.Trim()).Delete();
                    Session[page_id] = dtCurrentTable;
                    tab2Dg1.DataSource = dtCurrentTable;
                    tab2Dg1.DataBind();
                }

            }
            else
            {
                message("Error Loading Grid Data.Please refresh page.", true);

            }


        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown error occurred.", true);
        }
    }
    private void ValidatePageForTab1General()
    {
        if (!string.IsNullOrEmpty(tab1TxtAppointDate.Text) && !string.IsNullOrEmpty(tab1txtLeftDate.Text))
        {
            if (tab1AppointDate.SelectedDate >= tab1LeftDate.SelectedDate)
            {
                tab1TxtAppointDate.Focus();
                throw new ArgumentException("Appoint Date should be smaller than Left Date.");
            }
        }
        //if (!string.IsNullOrEmpty(tab1TxtRetirementDate.Text))
        //{
        //    if (tab1RetirementDate.SelectedDate <= tab1AppointDate.SelectedDate)
        //    {
        //        tab1TxtRetirementDate.Focus();
        //        throw new ArgumentException("Appoint Date should be smaller than Retirement Date.");
        //    }
        //}
        //if (!string.IsNullOrEmpty(tab1TxtPayrollStartDate.Text))
        //{
        //    if (!string.IsNullOrEmpty(tab1txtLeftDate.Text))
        //    {
        //        if (tab1PayrollDate.SelectedDate >= tab1LeftDate.SelectedDate)
        //        {
        //            tab1TxtPayrollStartDate.Focus();
        //            throw new ArgumentException("PayRoll Date should be smaller than Left Date.");
        //        }

        //        //if (!string.IsNullOrEmpty(tab1TxtRetirementDate.Text))
        //        //{
        //        //    if (tab1PayrollDate.SelectedDate >= tab1RetirementDate.SelectedDate)
        //        //    {
        //        //        tab1TxtPayrollStartDate.Focus();
        //        //        throw new ArgumentException("PayRoll Date should be smaller than Retirement Date.");
        //        //    }
        //        //}
        //    }
        //}
    }
    private void ValidatePageForTab1InsertProcedure(MySqlConnection _connection)
    {
        /* Applying General Validations */
        ValidatePageForTab1General();
        msg = "NA";
        DataSet _dataSetResults = new DataSet();

        // *** Check Department Strength ***//
        // LCS.GetDepartmentStrength(_connection, tab1DropDownDepartment.SelectedValue);
        _dataSetResults.Tables.Add(LCS.GetDepartmentStrength(_connection, tab1DropDownParentDepartment.SelectedValue, tab1DropDownDepartment.SelectedValue, tab1DropDownPCity.SelectedValue));
        if (Convert.ToInt32(_dataSetResults.Tables[0].Rows[0][0]) >= Convert.ToInt32(_dataSetResults.Tables[0].Rows[0][1]))
        {
            throw new ArgumentException("Selected Department Strength is exceed, Department strength set to " + Convert.ToInt16(_dataSetResults.Tables[0].Rows[0][1]));
        }


        _dataSetResults = DAL.ExecuteDataset(_connection, CommandType.Text, "SELECT COUNT(he.EMP_NO) result FROM hr_employeepersonaldetail he WHERE he.NIC_NO='" + tab1TxtNIC.Text.Trim() + "' OR he.PASSPORT_NO='" + tab1TxtPassportNo.Text.Trim() + "'");
        if (_dataSetResults != null)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "asd", "return confirm('Employee already Exist, Do you want to Continue?');", true);
            //if (Convert.ToInt32(_dataSetResults.Tables[0].Rows[0][0].ToString()) >= 2)
            //{
            //    throw new ArgumentException("CNIC or Khandan No already exists in database.");
            //}
            if (Convert.ToInt32(_dataSetResults.Tables[0].Rows[0][0].ToString()) >= 1)
            {
                msg = " , Multiple NIC or Khandan No Found. Kindly Approve multiple jobs before Salary process.";
            }
        }
        _dataSetResults.Tables.Clear();

        //_dataSetResults = DAL.ExecuteDataset(_connection, CommandType.Text, " SELECT ds.`CityID` FROM `hr_department_strength` ds WHERE ds.`SubDeptID`="+ tab1DropDownDepartment.SelectedValue + "  AND ds.`CityID`='"+tab1DropDownPCity.SelectedValue+"' ");
        //if (_dataSetResults != null && _dataSetResults.Tables[0].Rows.Count > 0)
        //{
        //    if (_dataSetResults.Tables[0].Rows[0][0].ToString() != tab1DropDownPCity.SelectedValue)
        //    {
        //        throw new ArgumentException("Department and Posting City is not matched.");
        //    }
        //}
        // _dataSetResults.Tables.Clear();



        /* Checking for Duplicate Record */
        List<MySqlParameter> _params = new List<MySqlParameter>();
        List<Tuple<string, string, string>> _condition = new List<Tuple<string, string, string>>();

        _params.Add(new MySqlParameter("@NAME", tab1TxtName.Text.Trim()));
        _params.Add(new MySqlParameter("@F_NAME", tab1TxtFatherName.Text.Trim()));


        _condition.Add(Tuple.Create("hr_employeepersonaldetail", "NAME=@NAME and F_NAME=@F_NAME", "hr_employeepersonaldetail_1"));


        if (!string.IsNullOrEmpty(tab1TxtNIC.Text.Trim()))
        {
            _params.Add(new MySqlParameter("@NIC_NO", tab1TxtNIC.Text.Trim()));
            _condition.Add(Tuple.Create("hr_employeepersonaldetail", "NIC_NO=@NIC_NO", "hr_employeepersonaldetail_2"));
        }
        if (!string.IsNullOrEmpty(tab1TxtNtnNo.Text.Trim()))
        {
            _params.Add(new MySqlParameter("@NTN_NO", tab1TxtNtnNo.Text.Trim()));
            _condition.Add(Tuple.Create("hr_employeepersonaldetail", "NTN_NO=@NTN_NO", "hr_employeepersonaldetail_3"));

        }

        if (!string.IsNullOrEmpty(tab1TxtEobiNo.Text.Trim()))
        {
            _params.Add(new MySqlParameter("@EOBI_NO", tab1TxtEobiNo.Text.Trim()));
            _condition.Add(Tuple.Create("hr_employeepersonaldetail", "EOBI_NO=@EOBI_NO", "hr_employeepersonaldetail_4"));

        }
        if (!string.IsNullOrEmpty(tab1txtAttendenceCode.Text.Trim()))
        {
            _params.Add(new MySqlParameter("@attandanceid", tab1txtAttendenceCode.Text.Trim()));
            _params.Add(new MySqlParameter("@city_code", tab1DropDownPCity.SelectedValue));
            _condition.Add(Tuple.Create("hr_employeepersonaldetail", "attandanceid=@attandanceid and P_CITY_CODE=@city_code", "hr_employeepersonaldetail_5"));

        }



        _dataSetResults = LCS.Exists(_condition, _connection, _params.ToArray());


        if (_dataSetResults != null)
        {
            //** Remove by Faheem on request of Razzaq
            //if (_dataSetResults.Tables["hr_employeepersonaldetail_1"].Rows[0][0].ToString() == "1")
            //{
            //    tab1TxtName.Focus();
            //    throw new ArgumentException("Name and Father Name already exists in database.");
            //}

            //if (!string.IsNullOrEmpty(tab1TxtNIC.Text.Trim()))
            //    if (_dataSetResults.Tables["hr_employeepersonaldetail_2"].Rows[0][0].ToString() == "1")
            //    {
            //        tab1TxtNIC.Focus();
            //        throw new ArgumentException("CNIC already exists in database.");
            //    }

            if (!string.IsNullOrEmpty(tab1TxtNtnNo.Text.Trim()))
                if (_dataSetResults.Tables["hr_employeepersonaldetail_3"].Rows[0][0].ToString() == "1")
                {
                    tab1TxtNtnNo.Focus();
                    throw new ArgumentException("NTN already exists in database.");
                }

            if (!string.IsNullOrEmpty(tab1TxtEobiNo.Text.Trim()))
                if (_dataSetResults.Tables["hr_employeepersonaldetail_4"].Rows[0][0].ToString() == "1")
                {
                    tab1TxtEobiNo.Focus();
                    throw new ArgumentException("EOBI No already exists in database.");
                }
            if (!string.IsNullOrEmpty(tab1txtAttendenceCode.Text.Trim()))
                if (_dataSetResults.Tables["hr_employeepersonaldetail_5"].Rows[0][0].ToString() == "1")
                {
                    tab1txtAttendenceCode.Focus();
                    throw new ArgumentException("Duplicate Attendance ID in selected city.");
                }


        }

    }
    protected void tabBtnBAck_Click(object sender, EventArgs e)
    {

        ViewState["empNo"] = null;
        Response.Redirect("EmployeeHead.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void ResetPersonalDetailsTab()
    {

        //if (StateHelper.QueryCondition != null)
        //{
        //    tab1TxtEmployeeNo.Text = StateHelper.QueryCondition.Trim();
        //}
        //else
        //{
        tab1TxtEmployeeNo.Text = "Auto Generated";

        //   }


        tab1AppointDate.SelectedDate = null;
        tab1TxtAppointDate.Text = "";
        tab1LeftDate.SelectedDate = null;
        tab1txtLeftDate.Text = "";

        tab1TxtName.Text = "";
        tab1TxtFatherName.Text = "";
        tab1DropDownMaritalStatus.SelectedIndex = 0;

        tab1DropDownGender.SelectedIndex = 0;
        tab1TxtPAddress1.Text = "";

        tab1DropDownpPcountry.SelectedIndex = 0;
        tab1DropDownpPcountry_SelectedIndexChanged(null, null);
        // tab1DropDownPCity.SelectedIndex = 0;
        //tab1TxtPphoneNo.Text = "";

        tab1TxtTAddress1.Text = "";
        tab1TxtTAddress2.Text = "";
        //  tab1DropDownTCity.SelectedIndex = 0;

        tab1TxtNIC.Text = "";
        // tab1TxtTPhoneNo.Text = "";
        tab1TxtCellContact1.Text = "";
        tab1TxtCellContact2.Text = "";

        tab1TxtEmergencyContactNo1.Text = "";
        tab1TxtEmergencyContactNo2.Text = "";
        tab1TxtRelegion.Text = "";


        tab1TxtNationality.Text = "";
        tab1TxtEobiNo.Text = "";
        tab1TxtBloodGroup.Text = "";

        tab1TxtNtnNo.Text = "";
        tab1TxtEobiNo.Text = "";
        tab1BirthDate.SelectedDate = null;
        tab1TxtBirthDate.Text = "";

        //tab1DropDownBirthCountry.SelectedIndex = 0;
        //tab1DropDownBirthCity.SelectedIndex = 0;
        tab1DropDowngeneratesalary.SelectedIndex = 0;

        tab1TxtMotherTongue.Text = "";
        tab1MarriageDate.SelectedDate = null;
        tab1TxtMarriageDate.Text = "";
        // tab1RetirementDate.SelectedDate = null;
        // tab1TxtRetirementDate.Text = "";

        tab1TxtEmailAddress.Text = "";
        tab1TxtmarkOfId.Text = "";
        tab1TxtPassportNo.Text = "";

        //tab1PayrollDate.SelectedDate = null;
        tab1DropDownEmployeeType.SelectedIndex = 0;
        tab1TxtComments.Text = "";
        tab1DropDownDepartment.SelectedIndex = 0;
        tab1DropDowndesignation.SelectedIndex = 0;
        imgSignature.Src = "";
        tab1txtAttendenceCode.Text = "";
        tab1DropDownreplacement.SelectedIndex = 0;

    }
    protected void ResetExperienceTab()
    {
        if (ViewState["empNo"] != null)
        {
            tab2TxtEmployeeNo.Text = ViewState["empNo"].ToString();
        }
        else
        {
            tab2TxtEmployeeNo.Text = "Auto Generated";

        }


        tab2TxtOrganizationName.Text = "";
        tab2TxtDesignation.Text = "";
        tab2FromDate.SelectedDate = null;
        tab2TxtFromDate.Text = "";
        tab2ToDate.SelectedDate = null;
        tab2TxtToDate.Text = "";
        tab2TxtReasonForLeaving.Text = "";
        tab2TxtComments.Text = "";
    }
    private void ResetEducationTab()
    {
        if (ViewState["empNo"] != null)
        {
            tab3TxtEmployeeNo.Text = ViewState["empNo"].ToString();
        }
        else
        {
            tab3TxtEmployeeNo.Text = "Auto Generated";

        }
        tab3TxtArea.Text = "";
        tab3TxtComments.Text = "";
        tab3TxtDegreeTitile.Text = "";

        tab3TxtFromDate.Text = "";
        tab3TxtGrade.Text = "";
        tab3TxtInstitutionName.Text = "";
        tab3TxtInstitutionType.Text = "";
        tab3TxtStatus.Text = "";
        tab3TxtToDate.Text = "";
        tab3FromDate.SelectedDate = null;
        tab3ToDate.SelectedDate = null;
        tab3DdlCountry.SelectedIndex = 0;
        tab3DdlCity.SelectedIndex = 0;


    }
    private void ResetMedicalTab()
    {
        if (ViewState["empNo"] != null)
        {
            tab4TxtEmployeeNo.Text = ViewState["empNo"].ToString();
        }
        else
        {
            tab4TxtEmployeeNo.Text = "Auto Generated";

        }
        tab4TxtComments.Text = "";
        tab4TxtCurrentSituation.Text = "";
        tab4TxtDiseaseName.Text = "";
        tab4TxtDiagnosticDetail.Text = "";
        tab4TxtDoctorName.Text = "";
        tab4TxtFromDate.Text = "";
        tab4TxtHospitalName.Text = "";
        tab4TxtToDate.Text = "";
        tab4TxtTreatmentDetail.Text = "";
        tab4ToDate.SelectedDate = null;
        tab4FromDate.SelectedDate = null;

    }


    private void ValidatePageForTab2()
    {
        var orginalGridData = Session[page_id];
        var enumerableList = ((DataTable)orginalGridData).Copy().DefaultView.ToTable().AsEnumerable();

        var result = enumerableList
                    .Where(a => a.Field<string>("OrganizationName").Equals(tab2TxtOrganizationName.Text.Trim(), StringComparison.InvariantCultureIgnoreCase) && a.Field<string>("Designation").Equals(tab2TxtDesignation.Text.Trim(), StringComparison.InvariantCultureIgnoreCase));
        if (result != null)
        {
            if (result.Count() > 0)
            {
                throw new ArgumentException("You've mentioned this experience before.");
            }
        }

        if (tab2FromDate.SelectedDate >= tab2ToDate.SelectedDate)
        {
            tab2TxtFromDate.Focus();
            throw new ArgumentException("From Date should be smaller than To Date.");

        }

    }
    private void ValidatePageForTab3()
    {
        var orginalGridData = (DataTable)ViewState["educationGridData"];
        EnumerableRowCollection<DataRow> enumerableList = null;

        enumerableList = orginalGridData.Copy().DefaultView.ToTable().AsEnumerable();

        var result = enumerableList
                    .Where(a => a.Field<string>("DegreeTitle").Equals(tab2TxtOrganizationName.Text.Trim(), StringComparison.InvariantCultureIgnoreCase) && a.Field<string>("InstitutionName").Equals(tab2TxtDesignation.Text.Trim(), StringComparison.InvariantCultureIgnoreCase));
        if (result != null)
        {
            if (result.Count() > 0)
            {
                throw new ArgumentException("You've mentioned this degree in the list before.");

            }
        }

        if (tab2FromDate.SelectedDate >= tab2ToDate.SelectedDate)
        {
            tab2TxtFromDate.Focus();
            throw new ArgumentException("From Date should be smaller than To Date.");

        }

    }
    private void ValidatePageForTab4()
    {
        var orginalGridData = (DataTable)ViewState["MedicalData"];
        EnumerableRowCollection<DataRow> enumerableList = null;

        enumerableList = orginalGridData.Copy().DefaultView.ToTable().AsEnumerable();

        var result = enumerableList
                    .Where(a => a.Field<string>("DiseaseName").Equals(tab4TxtDiseaseName.Text.Trim(), StringComparison.InvariantCultureIgnoreCase) && a.Field<DateTime>("FromDate").Equals(tab4FromDate.SelectedDate.Value)
                    && a.Field<DateTime>("ToDate").Equals(tab4ToDate.SelectedDate.Value));
        if (result != null)
        {
            if (result.Count() > 0)
            {
                throw new ArgumentException("You've mentioned medical record in the list before.");

            }
        }

        if (tab4FromDate.SelectedDate >= tab4ToDate.SelectedDate)
        {
            tab4TxtFromDate.Focus();
            throw new ArgumentException("From Date should be smaller than To Date.");

        }
    }
    protected void btnAddValuesToGrid_Click(object sender, EventArgs e)
    {
        try
        {
            if (ViewState["empNo"] != null)
            {
                if (string.IsNullOrEmpty(ViewState["empNo"].ToString()))
                {
                    MainTabContainer.ActiveTabIndex = 0;
                    throw new ArgumentException("Please enter Personal Details first.");
                }
            }

            ValidatePageForTab2();
            var orginalGridData = Session[page_id];

            if (Session[page_id] != null)
            {
                DataTable dtCurrentTable = ((DataTable)orginalGridData).Copy();

                DataRow dr = dtCurrentTable.NewRow();
                dr["sno"] = dtCurrentTable.Rows.Count + 1;
                dr["OrganizationName"] = tab2TxtOrganizationName.Text.Trim();
                dr["Designation"] = tab2TxtDesignation.Text.Trim();
                dr["FromDate"] = tab2FromDate.SelectedDate;
                dr["ToDate"] = tab2ToDate.SelectedDate;
                dr["ReasonForLeaving"] = tab2TxtReasonForLeaving.Text.Trim();
                dr["Comments"] = tab2TxtComments.Text.Trim();
                dr["hasFile"] = 0;
                dr["picFlag"] = "N";
                dtCurrentTable.Rows.Add(dr);

                Session[page_id] = dtCurrentTable;
                tab2Dg1.DataSource = dtCurrentTable;
                tab2Dg1.DataBind();
                orginalGridData = dtCurrentTable.Copy();
                ResetExperienceTab();
                tab2TxtOrganizationName.Focus();

            }
            else
            {
                message("Error Loading Grid Data.Please refresh page.", true);

            }
        }
        catch (ArgumentException ex)
        {
            message(ex.Message, true);
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown error occurred.", true);
        }
    }
    protected void tab1DropDownMaritalStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (tab1DropDownMaritalStatus.SelectedValue == "S")
            {
                tab1TxtMarriageDate.Enabled = false;
                tab1TxtMarriageDate.Text = "";
                tab1MarriageDate.SelectedDate = null;
            }
            else
            {
                tab1TxtMarriageDate.Enabled = true;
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
    protected void tab1DropDownBirthCountry_SelectedIndexChanged(object sender, EventArgs e)
    {/*
        try
        {
            using (var con = DAL.GetConnection())
            {

                var citiesList = LCS.GetCities(con, tab1DropDownBirthCountry.SelectedValue.Trim(), "0", true);
                tab1DropDownBirthCity.DataTextField = "FullName";
                tab1DropDownBirthCity.DataValueField = "Code";
                tab1DropDownBirthCity.DataSource = citiesList;
                tab1DropDownBirthCity.DataBind();
            }
        }
        catch (ArgumentException ex)
        {
            message(ex.Message, true);
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown error occurred.", true);
        }*/
    }

    protected void tab1DropDownpPcountry_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                if (tab1DropDownpPcountry.SelectedValue.Trim() != "0")
                {
                    var ZoneList = LCS.GetZone(con, Convert.ToInt32(tab1DropDownpPcountry.SelectedValue.Trim()), true);

                    tab1DropDownZone.DataTextField = "FullName";
                    tab1DropDownZone.DataValueField = "Code";
                    tab1DropDownZone.DataSource = ZoneList;
                    tab1DropDownZone.DataBind();


                    var companiesList = LCS.GetCompanies(con, Convert.ToInt32(tab1DropDownpPcountry.SelectedValue.Trim()), true);

                    tab1DropDownpPCompany.DataTextField = "Name";
                    tab1DropDownpPCompany.DataValueField = "CompanyID";
                    tab1DropDownpPCompany.DataSource = companiesList.Copy();
                    tab1DropDownpPCompany.DataBind();
                }


            }
        }
        catch (ArgumentException ex)
        {
            message(ex.Message, true);
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown error occurred.", true);
        }

    }
    /* protected void tab1DropDownTempCountry_SelectedIndexChanged(object sender, EventArgs e)
     {
         try
         {
             using (var con = DAL.GetConnection())
             {

                 var citiesList = LCS.GetCities(con, tab1DropDownTempCountry.SelectedValue.Trim(), "0", true);

                 tab1DropDownTCity.DataTextField = "FullName";
                 tab1DropDownTCity.DataValueField = "Code";
                 tab1DropDownTCity.DataSource = citiesList;
                 tab1DropDownTCity.DataBind();
             }
         }
         catch (ArgumentException ex)
         {
             message(ex.Message, true);
         }
         catch (Exception ex)
         {
             ErrorLogger.LogError(ex);
             message("Unknown error occurred.", true);
         }

     }*/
    protected void tab3DdlCountry_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {

                var citiesList = LCS.GetCities(con, tab3DdlCountry.SelectedValue.Trim(), "0", true);

                tab3DdlCity.DataTextField = "FullName";
                tab3DdlCity.DataValueField = "Code";
                tab3DdlCity.DataSource = citiesList;
                tab3DdlCity.DataBind();
            }
        }
        catch (ArgumentException ex)
        {
            message(ex.Message, true);
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown error occurred.", true);
        }
    }
    protected void tab3BtnAddValuesToGrid_Click(object sender, EventArgs e)
    {
        try
        {
            if (ViewState["empNo"] != null)
            {
                if (string.IsNullOrEmpty(ViewState["empNo"].ToString()))
                {
                    MainTabContainer.ActiveTabIndex = 0;
                    throw new ArgumentException("Please enter Personal Details first.");
                }
            }

            ValidatePageForTab3();
            var orginalGridData = (DataTable)ViewState["educationGridData"];

            if (ViewState["educationGridData"] != null)
            {
                if (tab3BtnAddValuesToGrid.Text == "Add To Grid")
                {
                    DataTable dtCurrentTable = orginalGridData.Copy();

                    DataRow dr = dtCurrentTable.NewRow();

                    int counter = 1;
                    foreach (DataRow item in dtCurrentTable.Rows)
                    {
                        DataRow[] data = dtCurrentTable.Select("sno = '" + counter + "'");
                        if (data != null && data.Count() > 0)
                        {
                            counter++;
                        }
                        else
                        {
                            break;
                        }
                    }

                    //deleRows = dtCurrentTable.Rows.CountUpdatedRows();
                    dr["sno"] = counter;
                    dr["DegreeTitle"] = tab3TxtDegreeTitile.Text.Trim();
                    dr["Area"] = tab3TxtArea.Text.Trim();
                    dr["InstitutionName"] = tab3TxtInstitutionName.Text.Trim();
                    dr["InstitutionType"] = tab3TxtInstitutionType.Text.Trim();
                    dr["CountryCode"] = tab3DdlCountry.SelectedValue.Trim();
                    dr["CityCode"] = tab3DdlCity.SelectedValue.Trim();
                    dr["FromDate"] = tab3FromDate.SelectedDate.Value;
                    dr["ToDate"] = tab3ToDate.SelectedDate.Value;
                    dr["Grade"] = tab3TxtGrade.Text.Trim();
                    dr["Status"] = tab3TxtStatus.Text.Trim();
                    dr["Comments"] = tab3TxtComments.Text.Trim();
                    dr["hasFile"] = 0;
                    dr["picFlag"] = "N";
                    dtCurrentTable.Rows.Add(dr);
                    ViewState["educationGridData"] = dtCurrentTable;

                    tab3EducationGrid.DataSource = dtCurrentTable;
                    tab3EducationGrid.DataBind();
                    orginalGridData = dtCurrentTable.Copy();
                    ResetEducationTab();
                    tab3TxtDegreeTitile.Focus();
                }
                else
                {
                    DataTable dtCurrentTable = orginalGridData.Copy();
                    DataRow[] dr = dtCurrentTable.Select("sno = '" + indexno.Value + "'");
                    // dr[0]["sno"] = (dtCurrentTable.Rows.Count + 1);
                    dr[0]["DegreeTitle"] = tab3TxtDegreeTitile.Text.Trim();
                    dr[0]["Area"] = tab3TxtArea.Text.Trim();
                    dr[0]["InstitutionName"] = tab3TxtInstitutionName.Text.Trim();
                    dr[0]["InstitutionType"] = tab3TxtInstitutionType.Text.Trim();
                    dr[0]["CountryCode"] = tab3DdlCountry.SelectedValue.Trim();
                    dr[0]["CityCode"] = tab3DdlCity.SelectedValue.Trim();
                    dr[0]["FromDate"] = tab3FromDate.SelectedDate.Value;
                    dr[0]["ToDate"] = tab3ToDate.SelectedDate.Value;
                    dr[0]["Grade"] = tab3TxtGrade.Text.Trim();
                    dr[0]["Status"] = tab3TxtStatus.Text.Trim();
                    dr[0]["Comments"] = tab3TxtComments.Text.Trim();
                    //dr[0]["hasFile"] = 0;
                    //dr[0]["picFlag"] = "N";
                    ViewState["educationGridData"] = dtCurrentTable;
                    tab3EducationGrid.DataSource = dtCurrentTable;
                    tab3EducationGrid.DataBind();
                    ResetEducationTab();

                }
                tab3BtnAddValuesToGrid.Text = "Add To Grid";
                indexno.Value = "0";
            }
            else
            {
                message("Error Loading Grid Data.Please refresh page.", true);

            }

        }
        catch (ArgumentException ex)
        {
            message(ex.Message, true);
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown error occurred.", true);
        }
    }
    protected void tab3BtnSave_Click(object sender, EventArgs e)
    {
        try
        {

            if (ViewState["empNo"] != null)
            {
                if (string.IsNullOrEmpty(ViewState["empNo"].ToString()))
                {
                    MainTabContainer.ActiveTabIndex = 0;
                    throw new ArgumentException("Please enter Personal Details first.");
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
    protected void tab3BtnUpdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {

                _transaction = con.BeginTransaction();
                var _empNo = ViewState["empNo"].ToString();

                StringBuilder sqlQuery = new StringBuilder();
                List<MySqlParameter> _params = new List<MySqlParameter>();

                int NoOfRowsInserted = 0;


                var viewStateData = (DataTable)ViewState["educationGridData"];

                var filteredDta = viewStateData.AsEnumerable().Where(a => a.RowState == DataRowState.Deleted);
                string snos = "";
                if (filteredDta != null)
                {
                    if (filteredDta.Count() > 0)
                    {
                        snos = string.Join(",", filteredDta.Select(a => a.Field<string>("sno", DataRowVersion.Original).ToSQuote()));
                        string deleteQuery = string.Format(@"DELETE FROM  hr_docs WHERE `Emp_No` = @Emp_No and DocFlag='ED' and sno in ({0})", snos);
                        var rowsDeleted = DAL.ExecuteNonQuery(con, CommandType.Text, deleteQuery, new MySqlParameter("@Emp_No", _empNo));
                    }
                }
                DAL.ExecuteNonQuery(con, CommandType.Text, "DELETE FROM  hr_employeeeducation WHERE `Emp_No` = '" + _empNo + "'");



                sqlQuery.Append(@"INSERT INTO hr_employeeeducation (
  Emp_No,
  sno,
  DegreeTitle,
  Area,
  InstitutionName,
  InstitutionType,
  CountryCode,
  CityCode,
  FromDate,
  ToDate,
  Grade,
  Status,
  Comments,
  CreatedBy,
  Created_Date,
  UpdatedBy,
  Updated_Date
) 
VALUES ");


                viewStateData.DefaultView.RowStateFilter = DataViewRowState.CurrentRows;

                var GridData = viewStateData.DefaultView.ToTable();

                // var GridData=  (DataTable)ViewState["educationGridData"];

                foreach (DataRow row in GridData.Rows)
                {
                    sqlQuery.Append("(");
                    int paramCount = _params.Count;

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, _empNo));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, row["sno"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, row["DegreeTitle"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, row["Area"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, row["InstitutionName"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, row["InstitutionType"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, string.IsNullOrEmpty(row["CountryCode"].ToString()) || row["CountryCode"].ToString() == "00" ? DBNull.Value : (object)row["CountryCode"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, string.IsNullOrEmpty(row["CityCode"].ToString()) || row["CityCode"].ToString() == "00" ? DBNull.Value : (object)row["CityCode"].ToString()));


                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, DateTime.Parse(row["FromDate"].ToString())));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, DateTime.Parse(row["ToDate"].ToString())));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, row["Grade"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, row["Status"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, row["Comments"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, StateHelper.userid));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, DateTime.Now));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, StateHelper.userid));

                    sqlQuery.Append("@" + ++paramCount);
                    _params.Add(new MySqlParameter("@" + paramCount, DateTime.Now));

                    sqlQuery.Append("),");
                }


                if (sqlQuery != null)
                    if (sqlQuery.Length > 0)
                        sqlQuery.Remove(sqlQuery.Length - 1, 1);
                sqlQuery.Append(";");


                if (GridData != null)
                {
                    if (GridData.Rows.Count > 0)
                    {

                        NoOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, sqlQuery.ToString(), _params.ToArray());

                    }
                }

                if (NoOfRowsInserted < 0)
                    throw new ArgumentException("No rows updated.");
                _transaction.Commit();
            }
            ResetEducationTab();
            SetInitialEducationColumns();
            GetData();
            MainTabContainer.ActiveTabIndex = 2;
            buttonscheck();
            message("Record Updated Successfully", false);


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
            message("Database Error", true);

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
    protected void tab3BtnDelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var _connection = DAL.GetConnection())
            {
                string deleteQuery = @"DELETE FROM hr_docs
WHERE Emp_no=@Emp_no and DocFlag='ED';DELETE FROM hr_employeeeducation WHERE `Emp_No` = @Emp_No";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@Emp_No",tab2TxtEmployeeNo.Text.Trim())
                        };

                if (LCS.CheckReferences("hr_employeeeducation", new Dictionary<string, object> { { "Emp_No", ViewState["empNo"].ToString() } }))
                {
                    throw new ArgumentException("Cannot delete selected record.");
                }

                _transaction = _connection.BeginTransaction();
                int noOfRowsDeleted = DAL.ExecuteNonQuery(_connection, CommandType.Text, deleteQuery, paramaters);

                if (noOfRowsDeleted == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                _transaction.Commit();
                ResetEducationTab();
                SetInitialEducationColumns();
                GetData();
                MainTabContainer.ActiveTabIndex = 2;
                buttonscheck();
                message("Record deleted successfully", false);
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
            message("Database Error", true);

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
    protected void tab3BtnReset_Click(object sender, EventArgs e)
    {
        ViewState["empNo"] = null;
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void tab3BtnBack_Click(object sender, EventArgs e)
    {
        ViewState["empNo"] = null;
        Response.Redirect("EmployeeHead.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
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
    protected void tab3EducationGridbtndeletrow_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btn = (ImageButton)sender;
            Label _sno = (Label)btn.FindControl("lblSno");

            if (ViewState["educationGridData"] != null)
            {
                DataTable dtCurrentTable = ((DataTable)ViewState["educationGridData"]).Copy();
                if (dtCurrentTable.Rows.CountUndeletedRows() > 0)
                {
                    dtCurrentTable.Rows.Find(_sno.Text.Trim()).Delete();
                    //dtCurrentTable.AcceptChanges();
                    //var counter = 1;
                    //foreach (DataRow dr in dtCurrentTable.Rows)
                    //{
                    //    dr[0] = counter;
                    //    counter++;
                    //}
                    ViewState["educationGridData"] = dtCurrentTable;
                    tab3EducationGrid.DataSource = dtCurrentTable;
                    tab3EducationGrid.DataBind();
                }

            }
            else
            {
                message("Error Loading Grid Data.Please refresh page.", true);

            }


        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown error occurred.", true);
        }
    }
    protected void tab3EducationGridbtneditrow_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btn = (ImageButton)sender;
            Label _sno = (Label)btn.FindControl("lblSno");

            if (ViewState["educationGridData"] != null)
            {
                DataTable dtCurrentTable = ((DataTable)ViewState["educationGridData"]).Copy();
                if (dtCurrentTable.Rows.CountUndeletedRows() > 0)
                {
                    DataRow[] updaterow = dtCurrentTable.Select("sno = '" + _sno.Text.Trim() + "'");

                    tab3TxtDegreeTitile.Text = updaterow[0]["DegreeTitle"].ToString();
                    tab3TxtArea.Text = updaterow[0]["Area"].ToString();
                    tab3TxtInstitutionName.Text = updaterow[0]["InstitutionName"].ToString();
                    tab3TxtInstitutionType.Text = updaterow[0]["InstitutionType"].ToString();
                    tab3DdlCountry.SelectedValue = string.IsNullOrEmpty(updaterow[0]["CountryCode"].ToString()) ? "00" : updaterow[0]["CountryCode"].ToString();
                    tab3DdlCity.SelectedValue = string.IsNullOrEmpty(updaterow[0]["CityCode"].ToString()) ? "00" : updaterow[0]["CityCode"].ToString();
                    tab3FromDate.SelectedDate = Convert.ToDateTime(updaterow[0]["FromDate"]);
                    tab3ToDate.SelectedDate = Convert.ToDateTime(updaterow[0]["ToDate"]);
                    tab3TxtGrade.Text = updaterow[0]["Grade"].ToString();
                    tab3TxtStatus.Text = updaterow[0]["Status"].ToString();
                    tab3TxtComments.Text = updaterow[0]["Comments"].ToString();
                    //updaterow["hasFile"] = 0;
                    //updaterow["picFlag"] = "N";

                    // dtCurrentTable.Rows.Find(_sno.Text.Trim()).Delete();
                    //dtCurrentTable.AcceptChanges();
                    //var counter = 1;
                    //foreach (DataRow dr in dtCurrentTable.Rows)
                    //{
                    //    dr[0] = counter;
                    //    counter++;
                    //}
                    // ViewState["educationGridData"] = dtCurrentTable;
                    // tab3EducationGrid.DataSource = dtCurrentTable;
                    // tab3EducationGrid.DataBind();
                    tab3BtnAddValuesToGrid.Text = "Update To Grid";
                    indexno.Value = _sno.Text.Trim();
                }

            }
            else
            {
                message("Error Loading Grid Data.Please refresh page.", true);

            }


        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown error occurred.", true);
        }
    }
    protected void tab4BtnAddValuesToGrid_Click(object sender, EventArgs e)
    {
        try
        {
            if (ViewState["empNo"] != null)
            {
                if (string.IsNullOrEmpty(ViewState["empNo"].ToString()))
                {
                    MainTabContainer.ActiveTabIndex = 0;
                    throw new ArgumentException("Please enter Personal Details first.");
                }
            }

            ValidatePageForTab4();
            var orginalGridData = (DataTable)ViewState["MedicalData"];

            if (ViewState["MedicalData"] != null)
            {
                DataTable dtCurrentTable = orginalGridData.Copy();

                DataRow dr = dtCurrentTable.NewRow();

                dr["DiseaseName"] = tab4TxtDiseaseName.Text.Trim();
                dr["DiagnosticDetail"] = tab4TxtDiagnosticDetail.Text.Trim();
                dr["FromDate"] = tab4FromDate.SelectedDate.Value;
                dr["ToDate"] = tab4ToDate.SelectedDate.Value;
                dr["Checkup_HospitalName"] = tab4TxtHospitalName.Text.Trim();
                dr["Checkup_DoctorName"] = tab4TxtDoctorName.Text.Trim();
                dr["TreatmentDetail"] = tab4TxtTreatmentDetail.Text.Trim();
                dr["CurrentSituation"] = tab4TxtCurrentSituation.Text.Trim();
                dr["Comments"] = tab4TxtComments.Text.Trim();
                dr["hasFile"] = 0;
                dr["picFlag"] = "N";
                dr["sno"] = dtCurrentTable.Rows.Count + 1;
                dtCurrentTable.Rows.Add(dr);
                ViewState["MedicalData"] = dtCurrentTable;

                tab4MedicalGrid.DataSource = dtCurrentTable;
                tab4MedicalGrid.DataBind();
                orginalGridData = dtCurrentTable.Copy();
                ResetMedicalTab();
                tab4TxtDiseaseName.Focus();

            }
            else
            {
                message("Error Loading Grid Data.Please refresh page.", true);

            }
        }
        catch (ArgumentException ex)
        {
            message(ex.Message, true);
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown error occurred.", true);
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


    protected void tab4MedicalGridbtndeletrow_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btn = (ImageButton)sender;
            Label _sno = (Label)btn.FindControl("lblSno");

            if (ViewState["MedicalData"] != null)
            {
                DataTable dtCurrentTable = ((DataTable)ViewState["MedicalData"]).Copy();
                if (dtCurrentTable.Rows.CountUndeletedRows() > 0)
                {
                    dtCurrentTable.Rows.Find(_sno.Text.Trim()).Delete();
                    ViewState["MedicalData"] = dtCurrentTable;
                    tab4MedicalGrid.DataSource = dtCurrentTable;
                    tab4MedicalGrid.DataBind();
                }

            }
            else
            {
                message("Error Loading Grid Data.Please refresh page.", true);

            }

        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown error occurred.", true);
        }
    }
    protected void tab4BtnSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (ViewState["empNo"] != null)
            {
                if (string.IsNullOrEmpty(ViewState["empNo"].ToString()))
                {
                    MainTabContainer.ActiveTabIndex = 0;
                    throw new ArgumentException("Please enter Personal Details first.");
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


    protected void tab4BtnUpdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {

                _transaction = con.BeginTransaction();
                var _empNo = ViewState["empNo"].ToString();

                StringBuilder sqlQuery = new StringBuilder();
                List<MySqlParameter> _params = new List<MySqlParameter>();
                int NoOfRowsInserted = 0;

                var viewStateDAta = (DataTable)ViewState["MedicalData"];

                var filteredDta = viewStateDAta.AsEnumerable().Where(a => a.RowState == DataRowState.Deleted);
                string snos = "";
                if (filteredDta != null)
                {
                    if (filteredDta.Count() > 0)
                    {
                        snos = string.Join(",", filteredDta.Select(a => a.Field<string>("sno", DataRowVersion.Original).ToSQuote()));
                        string deleteQuery = string.Format(@"DELETE FROM  hr_employeemedical WHERE `Emp_No` = @Emp_No and sno in ({0});DELETE FROM  hr_docs WHERE `Emp_No` = @Emp_No and DocFlag='ME' and sno in ({0})", snos);
                        var rowsDeleted = DAL.ExecuteNonQuery(con, CommandType.Text, deleteQuery, new MySqlParameter("@Emp_No", _empNo));
                    }
                }

                sqlQuery.Append(@"INSERT INTO `hr_employeemedical` (
  `Emp_No`,
  `sno`,
  `DiseaseName`,
  `DiagnosticDetail`,
  `FromDate`,
  `ToDate`,
  `Checkup_HospitalName`,
  `Checkup_DoctorName`,
  `TreatmentDetail`,
  `CurrentSituation`,
  `Comments`,
  `CreatedBy`,
  `Created_Date`,
  `UpdatedBy`,
  `Updated_Date`
)  
VALUES ");


                viewStateDAta.DefaultView.RowStateFilter = DataViewRowState.Added;
                var GridData = viewStateDAta.DefaultView.ToTable();

                foreach (DataRow row in GridData.Rows)
                {
                    sqlQuery.Append("(");
                    int paramCount = _params.Count;

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, _empNo));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, row["sno"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, row["DiseaseName"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, string.IsNullOrEmpty(row["DiagnosticDetail"].ToString()) ? DBNull.Value : (object)row["DiagnosticDetail"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, DateTime.Parse(row["FromDate"].ToString())));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, DateTime.Parse(row["ToDate"].ToString())));


                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, row["Checkup_HospitalName"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, string.IsNullOrEmpty(row["Checkup_DoctorName"].ToString()) ? DBNull.Value : (object)row["Checkup_DoctorName"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, string.IsNullOrEmpty(row["TreatmentDetail"].ToString()) ? DBNull.Value : (object)row["TreatmentDetail"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, string.IsNullOrEmpty(row["CurrentSituation"].ToString()) ? DBNull.Value : (object)row["CurrentSituation"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, string.IsNullOrEmpty(row["Comments"].ToString()) ? DBNull.Value : (object)row["Comments"].ToString()));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, StateHelper.userid));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, DateTime.Now));

                    sqlQuery.Append("@" + ++paramCount + ",");
                    _params.Add(new MySqlParameter("@" + paramCount, StateHelper.userid));

                    sqlQuery.Append("@" + ++paramCount);
                    _params.Add(new MySqlParameter("@" + paramCount, DateTime.Now));

                    sqlQuery.Append("),");

                }


                if (sqlQuery != null)
                    if (sqlQuery.Length > 0)
                        sqlQuery.Remove(sqlQuery.Length - 1, 1);
                sqlQuery.Append(";");

                if (viewStateDAta.Rows.CountAddedRows() > 0)
                {

                    NoOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, sqlQuery.ToString(), _params.ToArray());

                }


                if (NoOfRowsInserted < 0)
                    throw new ArgumentException("Error while updating data in the database.");
                _transaction.Commit();
            }
            ResetMedicalTab();
            SetInitialMedicalColumns();
            GetData();
            MainTabContainer.ActiveTabIndex = 3;
            buttonscheck();
            message("Record Updated Successfully", false);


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
            message("Database Error", true);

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
    protected void tab4BtnDelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var _connection = DAL.GetConnection())
            {
                string deleteQuery = @"DELETE FROM hr_docs 
WHERE Emp_no=@Emp_no and DocFlag='ME';DELETE FROM hr_employeemedical WHERE `Emp_No` = @Emp_No";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@Emp_No",tab4TxtEmployeeNo.Text.Trim())
                        };

                if (LCS.CheckReferences("hr_employeemedical", new Dictionary<string, object> { { "Emp_No", ViewState["empNo"].ToString() } }))
                {
                    throw new ArgumentException("Cannot delete selected record.");
                }

                _transaction = _connection.BeginTransaction();
                int noOfRowsDeleted = DAL.ExecuteNonQuery(_connection, CommandType.Text, deleteQuery, paramaters);

                if (noOfRowsDeleted == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                _transaction.Commit();
                ResetMedicalTab();
                SetInitialMedicalColumns();
                GetData();
                MainTabContainer.ActiveTabIndex = 3;
                buttonscheck();
                message("Record deleted successfully", false);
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
            message("Database Error", true);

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

    protected void tabExperiencelnkDownload_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton img = (ImageButton)sender;
            Label sno = (Label)(img.FindControl("lblSno"));
            Label lblOrganizationName = (Label)(img.FindControl("lblOrganizationName"));
            string employeeNo = ViewState["empNo"].ToString();
            if (img.Visible)
            {


                var queryString = LCS.GetEmptyQueryString();

                queryString.Add("Emp_no", employeeNo);
                queryString.Add("DocFlag", "EX");
                queryString.Add("Sno", sno.Text.Trim());
                queryString.Add("fileName", employeeNo + "_" + lblOrganizationName.Text.Trim().GetCustomFileName() + "_Experience");

                string redirectPath = string.Format("../DownloadHandler.ashx?{0}", queryString);

                Response.Redirect(redirectPath, false);
                Context.ApplicationInstance.CompleteRequest();


            }

        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error.", true);
        }
    }

    private void ResetSupportingDocsTab()
    {
        if (ViewState["empNo"] != null)
        {
            tabSupDocsTxtEmployeeNo.Text = ViewState["empNo"].ToString();
        }
        else
        {
            tabSupDocsTxtEmployeeNo.Text = "Auto Generated";

        }
        tabSupDocsddlDocumentType.SelectedIndex = 0;
        tabSupDocsDdlDocument.Items.Clear();
        TabSupDocsImg.Src = null;
        imgDiv.Visible = false;
    }
    protected void TabSupDocsBtnUpdate_Click(object sender, EventArgs e)
    {

        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {

                TabSupDocsUpdateValidations();

                _transaction = con.BeginTransaction();
                var _empNo = ViewState["empNo"].ToString();

                StringBuilder sqlQuery = new StringBuilder();
                List<MySqlParameter> _params = new List<MySqlParameter>() {

                new MySqlParameter("@Emp_no",_empNo),
                new MySqlParameter("@DocFlag",tabSupDocsddlDocumentType.SelectedValue.Trim()),
                new MySqlParameter("@SNo",int.Parse(tabSupDocsDdlDocument.SelectedValue)),
                new MySqlParameter("@SNo2",int.Parse(tabSupDocsDdlDocument.SelectedValue)),
                new MySqlParameter("@Doc",TabSupDocsRadAsyncUpload.UploadedFiles[0].InputStream.ReadAllBytes()),
                new MySqlParameter("@Ext",TabSupDocsRadAsyncUpload.UploadedFiles[0].GetExtension())
                };

                int noOfRowsInserted = 0;

                sqlQuery.Append(@"DELETE FROM hr_docs WHERE Emp_no = @Emp_no   AND DocFlag = @DocFlag   AND SNo = @SNo2 ;");
                sqlQuery.Append(@"INSERT INTO hr_docs VALUES(@Emp_no,@DocFlag,@SNo,@Doc,@Ext)");

                noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, sqlQuery.ToString(), _params.ToArray());

                if (noOfRowsInserted < 0)
                    throw new ArgumentException("Error while updating data in the database.");
                _transaction.Commit();
            }
            ResetSupportingDocsTab();
            GetData();
            MainTabContainer.ActiveTabIndex = 4;
            buttonscheck();
            message("Record Updated Successfully", false);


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
            message("Database Error", true);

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
    private void TabSupDocsUpdateValidations()
    {
        if (tabSupDocsDdlDocument.Items.Count == 0)
        {
            tabSupDocsDdlDocument.Focus();
            throw new ArgumentException("Please mention a Document First from drop down list.");
        }
        if (TabSupDocsRadAsyncUpload.UploadedFiles.Count == 0)
        {
            throw new ArgumentException("Please select at least one file for uploading.");
        }

    }
    protected void TabSupDocsBtnDelete_Click(object sender, EventArgs e)
    {

        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {

                _transaction = con.BeginTransaction();
                var _empNo = ViewState["empNo"].ToString();

                StringBuilder sqlQuery = new StringBuilder();
                List<MySqlParameter> _params = new List<MySqlParameter>() {

                new MySqlParameter("@Emp_no",_empNo),
                new MySqlParameter("@DocFlag",tabSupDocsddlDocumentType.SelectedValue.Trim()),
                new MySqlParameter("@SNo",int.Parse(tabSupDocsDdlDocument.SelectedValue))

                };

                int noOfRowsDeleted = 0;

                sqlQuery.Append(@"DELETE FROM hr_docs WHERE Emp_no = @Emp_no   AND DocFlag = @DocFlag   AND SNo = @SNo ;");


                noOfRowsDeleted = DAL.ExecuteNonQuery(con, CommandType.Text, sqlQuery.ToString(), _params.ToArray());

                if (noOfRowsDeleted < 0)
                    throw new ArgumentException("Error while deleting data in the database.");
                _transaction.Commit();
            }
            ResetSupportingDocsTab();
            GetData();
            MainTabContainer.ActiveTabIndex = 4;
            buttonscheck();
            message("Record Deleted Successfully", false);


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
            message("Database Error", true);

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
    protected void TabSupDocsBtnReset_Click(object sender, EventArgs e)
    {
        tb2BtnReset_Click(null, null);
    }
    protected void TabSupDocsBtnBack_Click(object sender, EventArgs e)
    {
        ViewState["empNo"] = null;
        Response.Redirect("EmployeeHead.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void TabSupDocsBtnSave_Click(object sender, EventArgs e)
    {

        try
        {
            if (ViewState["empNo"] != null)
            {
                if (string.IsNullOrEmpty(ViewState["empNo"].ToString()))
                {
                    MainTabContainer.ActiveTabIndex = 0;
                    throw new ArgumentException("Please enter Employee Personal Details first.");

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
    protected void tabSupDocsddlDocumentType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ViewState["empNo"] != null)
            {
                if (!string.IsNullOrEmpty(ViewState["empNo"].ToString()))
                {

                    tabSupDocsDdlDocument.Items.Clear();
                    TabSupDocsImg.Src = null;
                    imgDiv.Visible = false;

                    if (tabSupDocsddlDocumentType.SelectedIndex == 0)
                    {
                        return;
                    }
                    string sqlQuery = @"";
                    if (tabSupDocsddlDocumentType.SelectedValue.Equals("ED", StringComparison.InvariantCultureIgnoreCase))
                    {
                        sqlQuery = @"SELECT sno,DegreeTitle FROM hr_employeeeducation where Emp_No=@Emp_No;";

                    }
                    else if (tabSupDocsddlDocumentType.SelectedValue.Equals("ME", StringComparison.InvariantCultureIgnoreCase))
                    {
                        sqlQuery = @" SELECT sno,DiseaseName FROM hr_employeemedical where Emp_No=@Emp_No;";
                    }
                    else if (tabSupDocsddlDocumentType.SelectedValue.Equals("EX", StringComparison.InvariantCultureIgnoreCase))
                    {
                        sqlQuery = @"SELECT sno,OrganizationName FROM hr_employeeexperience where Emp_No=@Emp_No;";
                    }
                    else if (tabSupDocsddlDocumentType.SelectedValue.Equals("GD", StringComparison.InvariantCultureIgnoreCase))
                    {
                        sqlQuery = @"SELECT '1','NIC' limit 1 ";
                    }
                    using (var con = DAL.GetConnection())
                    {
                        var document = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, new MySqlParameter[] {

                    new MySqlParameter("@Emp_No",ViewState["empNo"].ToString())
                    });
                        if (document != null)
                        {
                            if (document.Rows.Count > 0)
                            {
                                var dataSource = document.AsEnumerable().Select(a => new
                                {
                                    Value = a[0].ToString(),
                                    Text = a[1].ToString().Trim()
                                });

                                tabSupDocsDdlDocument.DataTextField = "Text";
                                tabSupDocsDdlDocument.DataValueField = "Value";
                                tabSupDocsDdlDocument.DataSource = dataSource;
                                tabSupDocsDdlDocument.DataBind();
                                tabSubDocsSetImage(con);

                            }
                        }
                    }
                }
                else
                {
                    return;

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

    protected void tabSupDocsDdlDocument_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {

                tabSubDocsSetImage(con);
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
    private void tabSubDocsSetImage(MySqlConnection con)
    {

        string sqlQuery = @"select docs.Doc, docs.Ext,mime.Type from hr_docs docs
                inner join hr_mimetypes mime on trim(docs.Ext)=trim(mime.Extension)
                where docs.Emp_no=@Emp_no and docs.DocFlag=@DocFlag and docs.SNo=@SNo
                ;";
        List<MySqlParameter> _params = new List<MySqlParameter>();
        _params.Add(new MySqlParameter("@Emp_no", ViewState["empNo"].ToString()));
        _params.Add(new MySqlParameter("@DocFlag", tabSupDocsddlDocumentType.SelectedValue.Trim()));
        _params.Add(new MySqlParameter("@SNo", tabSupDocsDdlDocument.SelectedValue.Trim()));


        var dt = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());


        if (dt.Rows.Count > 0)
        {
            imgDiv.Visible = true;
            if (dt.Rows[0]["Doc"] != DBNull.Value)
            {
                string[] mimeTypes ={
                    "image/bmp",
                    "image/gif",
                    "image/jpeg",
                    "image/png",
                    "image/x-icon"
                };
                if (mimeTypes.Contains(dt.Rows[0]["Type"].ToString().Trim(), StringComparer.InvariantCultureIgnoreCase))
                {



                    TabSupDocsImg.Src = string.Format("data:{0};base64,{1}", dt.Rows[0]["Type"].ToString().Trim(), Convert.ToBase64String(LCS.MakeThumbnailFromBytes((byte[])dt.Rows[0]["Doc"], ImageFormat.Jpeg, 100, 100)));

                }
                else
                {
                    var extension = dt.Rows[0]["Ext"].ToString().Trim();
                    if (extension.Equals(".pdf", StringComparison.InvariantCultureIgnoreCase))
                    {
                        TabSupDocsImg.Src = "data:image/png;base64," + Convert.ToBase64String(File.ReadAllBytes(Server.MapPath("~/images/File_Pdf.png")));
                    }
                    if (extension.Equals(".doc", StringComparison.InvariantCultureIgnoreCase)
                        ||
                        extension.Equals(".docx", StringComparison.InvariantCultureIgnoreCase)
                        )
                    {
                        TabSupDocsImg.Src = "data:image/png;base64," + Convert.ToBase64String(File.ReadAllBytes(Server.MapPath("~/images/Word.png")));
                    }
                }


            }
        }
        else
        {
            TabSupDocsImg.Src = null;
            imgDiv.Visible = false;
        }



    }
    protected void tabSupDocsImgLink_ServerClick(object sender, EventArgs e)
    {
        try
        {

            string sno = tabSupDocsDdlDocument.SelectedValue.Trim();
            string lblOrganizationName = tabSupDocsDdlDocument.SelectedItem.Text.Trim().GetCustomFileName();
            string employeeNo = ViewState["empNo"].ToString();
            string docType = "";

            if (tabSupDocsddlDocumentType.SelectedIndex == 1)
            {
                docType = "_Experience";
            }
            else if (tabSupDocsddlDocumentType.SelectedIndex == 2)
            {
                docType = "_Education";
            }
            else if (tabSupDocsddlDocumentType.SelectedIndex == 3)
            {
                docType = "_Medical";
            }


            var queryString = LCS.GetEmptyQueryString();

            queryString.Add("Emp_no", employeeNo);
            queryString.Add("DocFlag", tabSupDocsddlDocumentType.SelectedValue.Trim());
            queryString.Add("Sno", sno);
            queryString.Add("fileName", ViewState["empNo"].ToString() + "_" + lblOrganizationName + docType);

            string redirectPath = string.Format("../DownloadHandler.ashx?{0}", queryString);

            Response.Redirect(redirectPath, false);
            Context.ApplicationInstance.CompleteRequest();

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
    protected void tabEducationlnkDownload_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton img = (ImageButton)sender;
            Label sno = (Label)(img.FindControl("lblSno"));
            Label lblDegreeTitle = (Label)(img.FindControl("lblDegreeTitle"));
            string employeeNo = ViewState["empNo"].ToString();
            if (img.Visible)
            {
                var queryString = LCS.GetEmptyQueryString();

                queryString.Add("Emp_no", employeeNo);
                queryString.Add("DocFlag", "ED");
                queryString.Add("Sno", sno.Text.Trim());
                queryString.Add("fileName", employeeNo + "_" + lblDegreeTitle.Text.Trim().GetCustomFileName() + "_Education");

                string redirectPath = string.Format("../DownloadHandler.ashx?{0}", queryString);

                Response.Redirect(redirectPath, false);
                Context.ApplicationInstance.CompleteRequest();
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
    protected void tabMedicallnkDownload_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton img = (ImageButton)sender;
            Label sno = (Label)(img.FindControl("lblSno"));
            Label lblDiseaseName = (Label)(img.FindControl("lblDiseaseName"));
            string employeeNo = ViewState["empNo"].ToString();
            if (img.Visible)
            {
                var queryString = LCS.GetEmptyQueryString();

                queryString.Add("Emp_no", employeeNo);
                queryString.Add("DocFlag", "ME");
                queryString.Add("Sno", sno.Text.Trim());
                queryString.Add("fileName", employeeNo + "_" + lblDiseaseName.Text.Trim().GetCustomFileName() + "_Medical");

                string redirectPath = string.Format("../DownloadHandler.ashx?{0}", queryString);

                Response.Redirect(redirectPath, false);
                Context.ApplicationInstance.CompleteRequest();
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
    protected void tab1DropDownPCity_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {

            //if (Editmode.Value == "1" && EmpPCityCodeInDB != tab1DropDownPCity.SelectedValue.Trim())
            //{

            //    IsChangeCity = true;
            //}
            //else
            //{
            //    IsChangeCity = false;
            //}



            using (var con = DAL.GetConnection())
            {


                var LocList = LCS.GetLocationscitywise(con, tab1DropDownPCity.SelectedValue.Trim(), true);

                tab1DropDownLocation.DataTextField = "LocationName";
                tab1DropDownLocation.DataValueField = "LocationID";
                tab1DropDownLocation.DataSource = LocList;
                tab1DropDownLocation.DataBind();
                if (Editmode.Value == "1")
                {
                    tab1DropDownLocation.Enabled = true;
                }

            }

        }
        catch (ArgumentException ex)
        {
            message(ex.Message, true);
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown error occurred.", true);
        }

    }
    protected void tab1DropDownDepartment_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {

            using (var con = DAL.GetConnection())
            {
                DataTable citiesList = new DataTable();
                string emp_no = "";
                if (ViewState["empNo"] != null)
                {
                    emp_no = ViewState["empNo"].ToString();
                }
                else
                {
                    emp_no = "";
                }
                citiesList = LCS.Getterminatedemployeesforreplacement(con, emp_no, tab1DropDownDepartment.SelectedValue.ToString().Trim(), true);
                DAL.RemoveEmptyRow(citiesList);


                //   DataTable dtReportToEmpList = LCS.GetReportToEmployeeList(con, tab1DropDownDepartment.SelectedValue.Trim(), true);
                //if (StateHelper.QueryCondition != null)
                //{
                //    citiesList = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT he.emp_replace EMP_NO, (SELECT he1.NAME  FROM hr_employeepersonaldetail he1 WHERE he1.EMP_NO=he.emp_replace LIMIT 1) Name  FROM hr_employeepersonaldetail he WHERE he.EMP_NO='" + StateHelper.QueryCondition + "'");
                //    if (citiesList.Rows[0][0] != DBNull.Value)
                //    {

                //    }
                //    else
                //    {
                //        DataRow row = citiesList.NewRow();
                //        row[1] = "New Joining";
                //        row[0] = "00";
                //        citiesList.Rows.InsertAt(row, 0);
                //    }
                //}
                //else
                //{

                //}

                tab1DropDownreplacement.SelectedValue = null;
                tab1DropDownreplacement.DataTextField = "Name";
                tab1DropDownreplacement.DataValueField = "Emp_No";
                tab1DropDownreplacement.DataSource = citiesList;
                //tab1DropDownreplacement.SelectedIndex = 0;

                tab1DropDownreplacement.DataBind();


                //tab1DDLLineManager.DataTextField = "EmpName";
                //tab1DDLLineManager.DataValueField = "Emp_no";
                //tab1DDLLineManager.DataSource = dtReportToEmpList;
                //tab1DDLLineManager.DataBind();
                //tab1DDLLineManager.SelectedIndex = 0;
            }
        }
        catch (ArgumentException ex)
        {
            message(ex.Message, true);
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown error occurred.", true);
        }

    }





    protected void btnUploadHoldSalaries_Click(object sender, EventArgs e)
    {
        string ext = Path.GetExtension(FileUploadHoldSalaries.FileName);
        if (new List<string> { ".csv" }.Contains(ext))
        {
            int row = 0;
            bool isFormatCorrect = true;
            using (var reader = new StreamReader(FileUploadHoldSalaries.FileContent))
            {

                while (!reader.EndOfStream)
                {
                    BulkHoldEmpSalries objModel = new BulkHoldEmpSalries();
                    var line = reader.ReadLine();
                    var values = line.Split(',');
                    if (values.Length != 2)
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
                        objModel.EmpNO = (values[0] == string.Empty) ? null : values[0].ToString().PadLeft(14, '0');
                        objModel.Comments = (values[1] == string.Empty) ? null : values[1];

                        EmpHoldSalryList.Add(objModel);
                    }
                    catch (Exception exc)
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
                        StringBuilder sb = new StringBuilder();
                        // ValidateInuptsForInsertion(con);
                        for (int i = 0; i < EmpHoldSalryList.Count; i++)
                        {
                            // string _penaltyID = LCS.GetID("hr_penalty_fine", "ID");
                            string _sqlQuery = @"UPDATE hr_employeepersonaldetail SET  generate_salary = 'N',Comments = '" + EmpHoldSalryList[i].Comments + "' " +
                                ",UpdatedBy =  '" + StateHelper.userid + "' , Updated_Date ='" + DateTime.Now.ToString("yyyy-MM-dd HH:MM:ss") + "'  " +
                                 " Where Emp_No  = '" + EmpHoldSalryList[i].EmpNO + "' ;";


                            sb.Append(_sqlQuery);

                        }
                        int noOfRowsUpdated = DAL.ExecuteNonQuery(_transaction, CommandType.Text, sb.ToString());

                        if (noOfRowsUpdated == -1)
                        {
                            throw new ArgumentException("Error while inserting data in the database.");
                        }
                        _transaction.Commit();

                        buttonscheck();
                        message(noOfRowsUpdated + " Employes Salaries Hold Successfully", false);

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
                    message("Database Error", true);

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




    protected void btnBulkUploadWalletNo_Click(object sender, EventArgs e)
    {
        string ext = Path.GetExtension(bulkBindWalletNoFile.FileName);
        if (new List<string> { ".csv" }.Contains(ext))
        {
            int row = 0;
            bool isFormatCorrect = true;
            using (var reader = new StreamReader(bulkBindWalletNoFile.FileContent))
            {

                while (!reader.EndOfStream)
                {
                    BulkBindEmpWalletNo objModel = new BulkBindEmpWalletNo();
                    var line = reader.ReadLine();
                    var values = line.Split(',');
                    if (values.Length != 2)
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
                        objModel.EmpNO = (values[0] == string.Empty) ? null : values[0];
                        objModel.WalletNo = (values[1] == string.Empty) ? null : values[1];

                        EmpWalletNoList.Add(objModel);
                    }
                    catch (Exception exc)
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
                        StringBuilder sb = new StringBuilder();
                        // ValidateInuptsForInsertion(con);
                        for (int i = 0; i < EmpWalletNoList.Count; i++)
                        {
                            // string _penaltyID = LCS.GetID("hr_penalty_fine", "ID");
                            string _sqlQuery = @"UPDATE hr_employeepersonaldetail SET  Emp_WalletNumber =  '" + EmpWalletNoList[i].WalletNo + "' " +
                                ",UpdatedBy =  '" + StateHelper.userid + "' , Updated_Date ='" + DateTime.Now.ToString("yyyy-MM-dd HH:MM:ss") + "'  " +
                                 " Where Emp_No  = '" + EmpWalletNoList[i].EmpNO + "' ;";


                            sb.Append(_sqlQuery);

                        }
                        int noOfRowsUpdated = DAL.ExecuteNonQuery(_transaction, CommandType.Text, sb.ToString());

                        if (noOfRowsUpdated == -1)
                        {
                            throw new ArgumentException("Error while inserting data in the database.");
                        }
                        _transaction.Commit();

                        buttonscheck();
                        message(noOfRowsUpdated + " Employes Salaries Hold Successfully", false);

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
                    message("Database Error", true);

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

    protected void tab1DropDownLocation_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void tab1DropDownpPCompany_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (tab1DropDownpPcountry.SelectedValue.Trim() != "0")
        {

            using (var con = DAL.GetConnection())
            {
                var divlist = LCS.GetDivision(con, Convert.ToInt32(tab1DropDownpPCompany.SelectedValue.Trim()), true);
                tab1DropDownDivision.DataTextField = "Name";
                tab1DropDownDivision.DataValueField = "Divisionid";
                tab1DropDownDivision.DataSource = divlist.Copy();
                tab1DropDownDivision.DataBind();

                var BUlist = LCS.GetBussinessUnit(con, true);
                tab1DropDownBU.DataTextField = "Name";
                tab1DropDownBU.DataValueField = "BUID";
                tab1DropDownBU.DataSource = BUlist.Copy();
                tab1DropDownBU.DataBind();

            }
        }
    }

    protected void tab1DropDownBU_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (tab1DropDownBU.SelectedValue.Trim() != "0")
        {
            using (var con = DAL.GetConnection())
            {

                var ParentDeptList = LCS.GetParentDepartmentsByID(con, Convert.ToInt32(tab1DropDownpPCompany.SelectedValue.Trim()), Convert.ToInt32(tab1DropDownBU.SelectedValue.Trim()), true);


                tab1DropDownParentDepartment.DataTextField = "PDName";
                tab1DropDownParentDepartment.DataValueField = "PDID";
                tab1DropDownParentDepartment.DataSource = ParentDeptList;
                tab1DropDownParentDepartment.DataBind();


            }
        }
    }

    protected void tab1DropDownParentDepartment_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (tab1DropDownParentDepartment.SelectedValue.Trim() != "0")
        {
            using (var con = DAL.GetConnection())
            {

                var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(tab1DropDownParentDepartment.SelectedValue.Trim()), true);


                tab1DropDownDepartment.DataTextField = "FullName";
                tab1DropDownDepartment.DataValueField = "SDID";
                tab1DropDownDepartment.DataSource = SubDeptList;
                tab1DropDownDepartment.DataBind();

                var designationlist = LCS.GetDesignations(con, Convert.ToInt32(tab1DropDownParentDepartment.SelectedValue.Trim()), true);
                tab1DropDowndesignation.DataTextField = "FullName";
                tab1DropDowndesignation.DataValueField = "Code";
                tab1DropDowndesignation.DataSource = designationlist.Copy();
                tab1DropDowndesignation.DataBind();


            }
        }
    }

    protected void tab1DropDownZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(tab1DropDownZone.SelectedValue))
        {
            using (var con = DAL.GetConnection())
            {
                var citiesList = LCS.GetCitiesByZoneID(con, Convert.ToInt32(tab1DropDownZone.SelectedValue.Trim()), true);

                tab1DropDownPCity.DataTextField = "FullName";
                tab1DropDownPCity.DataValueField = "Code";
                tab1DropDownPCity.DataSource = citiesList;
                tab1DropDownPCity.DataBind();


            }
        }


    }

    protected void tab1DropDownEmployeeType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(tab1DropDownEmployeeType.SelectedValue))
        {
            DataTable vendorList = new DataTable();
            using (var con = DAL.GetConnection())
            {
                if (Convert.ToInt32(tab1DropDownEmployeeType.SelectedValue) == 4 || Convert.ToInt32(tab1DropDownEmployeeType.SelectedValue) == 2)
                {
                    vendorList = LCS.Get3rdParties(con, true);

                }
                tab1DropDownvendor.DataTextField = "TPName";
                tab1DropDownvendor.DataValueField = "TPId";
                tab1DropDownvendor.DataSource = vendorList;
                tab1DropDownvendor.DataBind();

            }
        }
    }



    protected void tab1DropDownreplacement_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void ddlPayrollType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlPayrollType.SelectedValue == "b'1'")
        {

            ViewState["IsExecutive"] = true;
        }
        else
        {
            ViewState["IsExecutive"] = false;
        }
        ddlPayrollType.DataBind();
    }








    protected void btnBulkUpload_Click(object sender, EventArgs e)
    {
        string glcode = "";
        if (!bulkEmployeedetailFile.HasFile)
        {
            message("Please select an Excel file to upload.", true);
            return;
        }

        try
        {
            using (var con = DAL.GetConnection())
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage(bulkEmployeedetailFile.FileContent))
                {
                    if (package.Workbook.Worksheets.Count == 0)
                        throw new Exception("The uploaded Excel file does not contain any worksheets.");

                    ExcelWorksheet worksheet = package.Workbook.Worksheets.First();
                    DataTable dt = new DataTable();

                    for (int col = 1; col <= worksheet.Dimension.Columns; col++)
                        dt.Columns.Add(worksheet.Cells[1, col].Text.Trim());

                    for (int row = 2; row <= worksheet.Dimension.Rows; row++)
                    {
                        DataRow dataRow = dt.NewRow();
                        for (int col = 1; col <= dt.Columns.Count; col++)
                            dataRow[col - 1] = worksheet.Cells[row, col].Text.Trim();
                        dt.Rows.Add(dataRow);
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        try
                        {
                            string empCode = row["EmpCode"].ToString().Trim();

                            string IsPermanent = row["IsPermanent"].ToString().Trim().ToUpper();
                            bool isTempBool = false;
                            if (IsPermanent == "TEMPORARY")
                            {
                                isTempBool = true;
                            }
                            if (isTempBool == true)
                            {
                                empCode = empCode.PadLeft(14, '0');
                            }

                            if (isTempBool == false)
                            {


                                if (!string.IsNullOrEmpty(empCode) && empCode.Length < 14)
                                    empCode = empCode.PadLeft(14, '0');
                                else if (string.IsNullOrEmpty(empCode))
                                    empCode = LCS.EmployeeDetailGetID("hr_employeepersonaldetail", "EMP_NO");
                            }
                            DateTime AppointedDate = DateTime.Parse(row["AppointDate"].ToString());
                            DateTime? LeftDate = string.IsNullOrEmpty(row["LeftDate"].ToString()) ? (DateTime?)null : DateTime.Parse(row["LeftDate"].ToString());
                            DateTime? BirthDate = string.IsNullOrEmpty(row["BirthDate"].ToString()) ? (DateTime?)null : DateTime.Parse(row["BirthDate"].ToString());

                            string appointedDateStr = AppointedDate.ToString("yyyy-MM-dd");
                            string leftDateStr = LeftDate?.ToString("yyyy-MM-dd") ?? null;
                            string birthDateStr = BirthDate?.ToString("yyyy-MM-dd") ?? null;

                            // DateTime AppointedDate = DateTime.Parse(row["AppointDate"].ToString());
                            // DateTime? LeftDate = string.IsNullOrEmpty(row["LeftDate"].ToString()) ? (DateTime?)null : DateTime.Parse(row["LeftDate"].ToString());
                            string EmpName = row["EmpName"].ToString().Trim();
                            string FatherName = row["FatherOrHusbandName"].ToString().Trim();
                            // DateTime BirthDate = DateTime.Parse(row["BirthDate"].ToString());
                            string Gender = row["Gender"].ToString().Trim();
                            string Relegion = row["Relegion"].ToString().Trim();
                            string MaritalStatus = row["MaritalStatus"].ToString().Trim();
                            string BloodGroup = row["BloodGroup"].ToString().Trim();
                            string CurrentAddress = row["CurrentAddress"].ToString().Trim();
                            string EmailAddress = row["PersonalEmailAddress"].ToString().Trim();
                            string PostingCity = row["PostingCity"].ToString().Trim();
                            string PermanentAddress1 = row["PermanentAddress1"].ToString().Trim();
                            string PermanentAddress2 = row["PermanentAddress2"].ToString().Trim();
                            string CellContact1 = row["CellContact1"].ToString().Trim();
                            string EContactNo1 = row["EContactNo1"].ToString().Trim();
                            string EContactNo2 = row["EContactNo2"].ToString().Trim();
                            string Nationality = row["Nationality"].ToString().Trim();
                            string CNICNo = row["CNICNo"].ToString().Trim();
                            string MarkOfID = row["MarkOfID"].ToString().Trim();
                            string KhandanNo = row["KhandanNo"].ToString().Trim();
                            string NTNNo = row["NTNNo"].ToString().Trim();
                            string EOBINo = row["EOBINo"].ToString().Trim();
                            string ReplaceEmpCodeOrNew = row["ReplaceEmpCodeOrNew"].ToString().Trim();
                            string Company = row["Company"].ToString().Trim();
                            string BussinessUnit = row["BusinnessUnit"].ToString().Trim();
                            string Zone = row["Zone"].ToString().Trim();
                            string Location = row["Location"].ToString().Trim();
                            string Division = row["Division"].ToString().Trim();
                            string Department = row["Department"].ToString().Trim();
                            string SubDepartment = row["SubDepartment"].ToString().Trim();
                            string Designation = row["Designation"].ToString().Trim();
                            string PayrollType = row["PayrollType"].ToString().Trim().ToUpper();
                            byte Payroll = PayrollType == "EXECUTIVE" ? (byte)1 : (byte)0;

                            string JobMode = row["JobMode"].ToString().Trim();
                            string EmployementType = row["EmployementType"].ToString().Trim();
                            string Vendor = row["Vendor"].ToString().Trim();
                            //string IsPermanent = row["IsPermanent"].ToString().Trim().ToUpper();
                            string LineMgrEmpCode = row["LineMgrEmpCode"].ToString().Trim();
                            string GenerateSalary = row["GenerateSalary"].ToString().Trim();
                            string Comments = row["Comments"].ToString().Trim();

                            string msg = IsPermanent == "Not Approved" ? "N" : IsPermanent == "NOT Applicable" ? "NA" : "Y";
                            byte isConfirmed = IsPermanent == "PERMENANT" ? (byte)1 : (byte)0;

                            //bool isTempBool = false;
                            //if (IsPermanent == "TEMPERORY")
                            //{
                            //    isTempBool = true;
                            //}

                            //string IstemperoryRaw = row["Temperory"].ToString().Trim().ToUpper();



                            object ParentCodeObj = DAL.ExecuteScalar(con, CommandType.Text, "SELECT Pdid FROM hr_parentdepartment p WHERE p.PDName LIKE @ParentDepartment Limit 1", new MySqlParameter("@ParentDepartment", Department));
                            object subdeptCodeObj = DAL.ExecuteScalar(con, CommandType.Text, "SELECT SDID FROM hr_subdepartment WHERE FullName= @SubDeptName AND ParentID=@ParentDepartment LIMIT 1",

                                new MySqlParameter("@SubDeptName", SubDepartment),
                                new MySqlParameter("@ParentDepartment", ParentCodeObj)
                                );
                            object divcodeobj = DAL.ExecuteScalar(con, CommandType.Text, "SELECT b.`BUID` FROM lcs_setup.`businessunit` b WHERE b.`Name` LIKE @Divisions LIMIT 1", new MySqlParameter("@Divisions", Division));
                            object desicodeobj = DAL.ExecuteScalar(con, CommandType.Text, "SELECT j.`Code` FROM `hr_jobs` j WHERE j.`FullName` LIKE @Desigination LIMIT 1", new MySqlParameter("@Desigination", Designation));
                            object jobscodeobj = DAL.ExecuteScalar(con, CommandType.Text, "SELECT hj.`ID` FROM `hr_jobtype` hj WHERE hj.`Name` LIKE @jobs LIMIT 1", new MySqlParameter("@jobs", JobMode));
                            object cityobj = DAL.ExecuteScalar(con, CommandType.Text, "SELECT c.`Code` FROM `hr_city` c WHERE c.`FullName` LIKE @city limit 1", new MySqlParameter("@city", PostingCity));
                            object Companyobj = DAL.ExecuteScalar(con, CommandType.Text, "SELECT l.`ID` FROM `lcs_company` l WHERE l.`name` LIKE @company LIMIT 1", new MySqlParameter("@company", Company));
                            object Employeetypeobj = DAL.ExecuteScalar(con, CommandType.Text, "SELECT t.`Code` FROM `hr_employeetype` t WHERE t.`FullName` LIKE @EmployeeType LIMIT 1", new MySqlParameter("@EmployeeType", EmployementType));
                            object locationObj = DAL.ExecuteScalar(con, CommandType.Text,
    @"SELECT loc.LocationID
FROM `lcs_Setup`.locations loc
INNER JOIN `lcs_Setup`.citytest city ON loc.CityID = city.CityID AND city.IsActive = 1
INNER JOIN `lcs_Setup`.zone zone ON zone.ZoneID = city.ZoneID AND zone.IsActive = 1
INNER JOIN `lcs_Setup`.country coun ON city.CountryID = coun.CountryID AND coun.IsActive = 1
INNER JOIN `lcs_setup`.`location_type` lt ON lt.ID = loc.LocationTypeID AND lt.IsDeleted = 0
WHERE loc.LocationTypeID NOT IN (1, 2)
AND loc.LocationName LIKE @LocationName
LIMIT 1;", new MySqlParameter("@LocationName", Location));

                            string _empDepartmentDetailCode = LCS.BulkUploadGetID("hr_employeedepartmentdetails", "code");
                            string _empdesignationCode = LCS.BulkUploadGetID("hr_employeejobdetails", "code");
                            string DepatmentCode = "";
                            string DesiginationCode = "";
                            string LocationCode = "";

                            List<MySqlParameter> parameters = new List<MySqlParameter>
                        {
                            new MySqlParameter("@EMP_NO", empCode),
                            new MySqlParameter("@APPOINT_DATE", appointedDateStr),
                            new MySqlParameter("@LEFT_DATE", leftDateStr),
                            new MySqlParameter("@NAME", EmpName),
                            new MySqlParameter("@F_NAME", FatherName),
                            new MySqlParameter("@MARITAL_STATUS", MaritalStatus),
                            new MySqlParameter("@GENDER", Gender),
                            new MySqlParameter("@P_ADDRESS_1", CurrentAddress),
                            new MySqlParameter("@P_ADDRESS_2", PermanentAddress1),
                            new MySqlParameter("@P_COUNTRY_CODE", "001"),
                            new MySqlParameter("@P_CITY_CODE", cityobj),
                            new MySqlParameter("@P_PHONE", DBNull.Value),
                            new MySqlParameter("@T_ADDRESS_1", PermanentAddress1),
                            new MySqlParameter("@T_ADDRESS_2", PermanentAddress2),
                            new MySqlParameter("@T_CITY_CODE", DBNull.Value),
                            new MySqlParameter("@T_COUNTRY_CODE", DBNull.Value),
                            new MySqlParameter("@T_PHONE", DBNull.Value),
                            new MySqlParameter("@CELL_CONTACT_1", CellContact1),
                            new MySqlParameter("@CELL_CONTACT_2", DBNull.Value),
                            new MySqlParameter("@EMERG_CONTACT_1", EContactNo1),
                            new MySqlParameter("@EMERG_CONTACT_2", EContactNo2),
                            new MySqlParameter("@RELIGION", Relegion),
                            new MySqlParameter("@NATIONALITY", Nationality),
                            new MySqlParameter("@NIC_NO", CNICNo),
                            new MySqlParameter("@BLOOD_GRP", BloodGroup),
                            new MySqlParameter("@NTN_NO", NTNNo),
                            new MySqlParameter("@EOBI_NO", EOBINo),
                            new MySqlParameter("@BIRTH_DATE", birthDateStr),
                            new MySqlParameter("@EMAIL_ADD", EmailAddress),
                            new MySqlParameter("@EMPLOYEE_TYPE", Employeetypeobj),
                            new MySqlParameter("@Comments", Comments),
                            new MySqlParameter("@CreatedBy", StateHelper.userid),
                            new MySqlParameter("@Created_Date", DateTime.Now),
                            new MySqlParameter("@UpdatedBy", StateHelper.userid),
                            new MySqlParameter("@Updated_Date", DateTime.Now),
                            new MySqlParameter("@glcode", glcode),
                            new MySqlParameter("@dual_job_approve", "NA"),
                            new MySqlParameter("@generate_salary", GenerateSalary),
                            new MySqlParameter("@emp_replace", ReplaceEmpCodeOrNew),
                            new MySqlParameter("@IsConfirmed", isConfirmed),
                            new MySqlParameter("@jobMode", jobscodeobj),
                            new MySqlParameter("@ThirdPartyID", DBNull.Value),
                             new MySqlParameter("@Is_Executive", Payroll),
                            new MySqlParameter("@Code", _empDepartmentDetailCode),
                            new MySqlParameter("@DeptCode", subdeptCodeObj),
                            new MySqlParameter("@FromDate", appointedDateStr),
                            new MySqlParameter("@ToDate", DBNull.Value),
                            new MySqlParameter("@Comments_EmpDetails", DBNull.Value),
                            new MySqlParameter("@dCode", _empdesignationCode),
                            new MySqlParameter("@JobCode", desicodeobj),
                            new MySqlParameter("@Current_Flag", 1),
                            new MySqlParameter("@locationID", locationObj),
                            new MySqlParameter("@reportTo", LineMgrEmpCode),
                            new MySqlParameter("@IsFiler", 0),
                             new MySqlParameter("@EMP_STATUS","A"),
                             new MySqlParameter("@Istemperory", isTempBool ? 1 : 0)
                            // new MySqlParameter("@DesiginationCode",DesiginationCode),
                             //new MySqlParameter("@LocationCode",LocationCode)
                               
                        };
                            string old_EmployeeNumber = @"Select Emp_No from hr_employeepersonaldetail where Emp_No = @EmpNo limit 1";
                            List<MySqlParameter> parame = new List<MySqlParameter> {

     new MySqlParameter("@EmpNo",empCode)

       };
                            object Res = DAL.ExecuteScalar(con, CommandType.Text, old_EmployeeNumber, parame.ToArray());

                            if (Res == null)
                            {
                                DAL.ExecuteNonQuery(con, CommandType.Text, @"
insert INTO `hr_employeepersonaldetail` (`EMP_NO`, `APPOINT_DATE`, `LEFT_DATE`, `NAME`, `F_NAME`, `MARITAL_STATUS`, `GENDER`, `P_ADDRESS_1`, `P_ADDRESS_2`, `P_COUNTRY_CODE`, `P_CITY_CODE`, `P_PHONE`, `T_ADDRESS_1`, `T_ADDRESS_2`, `T_CITY_CODE`, `T_COUNTRY_CODE`, `T_PHONE`, `CELL_CONTACT_1`, `CELL_CONTACT_2`, `EMERG_CONTACT_1`, `EMERG_CONTACT_2`, `RELIGION`, `NATIONALITY`, `NIC_NO`, `BLOOD_GRP`, `NTN_NO`, `EOBI_NO`, `BIRTH_DATE`, `BIRTH_COUNTRY_CODE`, `BIRTH_CITY_CODE`, `EMP_STATUS`, `MOTHER_TONGUE`, `MARRIAGE_DATE`, `RETIREMENT_DATE`, `EMAIL_ADD`, `MARK_OF_ID`, `PASSPORT_NO`, `PAYROLL_START_DATE`, `EMPLOYEE_TYPE`, `Comments`, `CreatedBy`, `Created_Date`, `UpdatedBy`, `Updated_Date`, `photo`, `attandanceid`, `emp_glcode`, `dual_job_approve`, `generate_salary`, `emp_replace`, `Emp_WalletNumber`, `IsConfirmed`, `IsAllowWFH`, `JobTypeId`, `ThirdPartyID`, `IsExecutive`, `IsFiler`, `OtherExtraFixed`, `SalaryAdjustmentExtraFixed`, `TotalFixedGross`, `NewBasicSalary`, `FixGrossSalary`, `BasicSalary`, `IsTemperory`) 
VALUES
(
  @EMP_NO, @APPOINT_DATE, @LEFT_DATE, @NAME, @F_NAME, @MARITAL_STATUS, @GENDER,
  @P_ADDRESS_1, @P_ADDRESS_2, @P_COUNTRY_CODE, @P_CITY_CODE, @P_PHONE,
  @T_ADDRESS_1, @T_ADDRESS_2, @T_CITY_CODE, @T_COUNTRY_CODE, @T_PHONE,
  @CELL_CONTACT_1, @CELL_CONTACT_2, @EMERG_CONTACT_1, @EMERG_CONTACT_2,
  @RELIGION, @NATIONALITY, @NIC_NO, @BLOOD_GRP, @NTN_NO, @EOBI_NO, @BIRTH_DATE,
  NULL, NULL, @EMP_STATUS, NULL, NULL, NULL, @EMAIL_ADD, NULL, NULL,
  NULL, @EMPLOYEE_TYPE, @Comments, @CreatedBy, @Created_Date,
  @UpdatedBy, @Updated_Date, @photo, @attandanceid, @glcode, @dual_job_approve,
  @generate_salary, @emp_replace, @Emp_WalletNumber, @IsConfirmed,
  @IsAllowWFH, @jobMode, @ThirdPartyID, @Is_Executive,@IsFiler ,0.0,
  0.0, 0.0, 0.0,
  0.0, 0.0, @Istemperory
);
", parameters.ToArray());
                            }
                            else
                            {

                                DAL.ExecuteNonQuery(con, CommandType.Text, @"
   UPDATE hr_employeepersonaldetail
SET
    Appoint_Date = @APPOINT_DATE,
    Left_Date = @LEFT_DATE,
    Name = @NAME,
    F_Name = @F_NAME,
    Marital_Status = @MARITAL_STATUS,
    Gender = @GENDER,
    P_Address_1 = @P_ADDRESS_1,
    P_Address_2 = @P_ADDRESS_2,
    P_Country_Code = @P_COUNTRY_CODE,
    P_City_Code = @P_CITY_CODE,
    P_Phone = @P_PHONE,
    T_Address_1 = @T_ADDRESS_1,
    T_Address_2 = @T_ADDRESS_2,
    T_City_Code = @T_CITY_CODE,
    T_Country_Code = @T_COUNTRY_CODE,
    T_Phone = @T_PHONE,
    Cell_Contact_1 = @CELL_CONTACT_1,
    Cell_Contact_2 = @CELL_CONTACT_2,
    Emerg_Contact_1 = @EMERG_CONTACT_1,
    Emerg_Contact_2 = @EMERG_CONTACT_2,
    Religion = @RELIGION,
    Nationality = @NATIONALITY,
    NIC_No = @NIC_NO,
    Blood_Grp = @BLOOD_GRP,
    NTN_No = @NTN_NO,
    EOBI_No = @EOBI_NO,
    Birth_Date = @BIRTH_DATE,
    Birth_Country_Code = @BIRTH_COUNTRY_CODE,
    Birth_City_Code = @BIRTH_CITY_CODE,
    Emp_Status = @EMP_STATUS,
    Mother_Tongue = @MOTHER_TONGUE,
    Marriage_Date = @MARRIAGE_DATE,
    Retirement_Date = @RETIREMENT_DATE,
    Email_Add = @EMAIL_ADD,
    Mark_Of_ID = @MARK_OF_ID,
    Passport_No = @PASSPORT_NO,
    Payroll_Start_Date = @PAYROLL_START_DATE,
    Employee_Type = @EMPLOYEE_TYPE,
    Comments = @Comments,
    UpdatedBy = @UpdatedBy,
    Updated_Date = @Updated_Date,
    Photo = @photo,
    AttandanceId = @attandanceid,
    Emp_GlCode = @glcode,
    Dual_Job_Approve = @dual_job_approve,
    Generate_Salary = @generate_salary,
    Emp_Replace = @emp_replace,
    Emp_WalletNumber = @Emp_WalletNumber,
    IsConfirmed = @IsConfirmed,
    IsAllowWFH = @IsAllowWFH,
    JobTypeId = @jobMode,
    ThirdPartyID = @ThirdPartyID,
    IsExecutive = @Is_Executive,
    IsFiler = @IsFiler,
    OtherExtraFixed = 0.0,
    SalaryAdjustmentExtraFixed = 0.0,
    TotalFixedGross = 0.0,
    NewBasicSalary = 0.0,
    FixGrossSalary = 0.0,
    BasicSalary = 0.0,
    IsTemperory = @Istemperory
WHERE
    Emp_No = @EMP_NO

  ", parameters.ToArray());

                            }

                            string Checking_old_EmployeeNumber = @"Select Emp_No from hr_employeedepartmentdetails where Emp_No = @EmpNo limit 1";
                            List<MySqlParameter> param = new List<MySqlParameter> {

     new MySqlParameter("@EmpNo",empCode)

       };
                            object Result1 = DAL.ExecuteScalar(con, CommandType.Text, Checking_old_EmployeeNumber, param.ToArray());
                            if (Result1 == null)
                            {

                                DAL.ExecuteNonQuery(con, CommandType.Text, @"
INSERT INTO hr_employeedepartmentdetails
(
  Code, Emp_No, DeptCode, FromDate, ToDate,
  Comments, CreatedBy, Created_Date, UpdatedBy, Updated_Date
)
VALUES
(
  @Code, @EMP_NO, @DeptCode, @FromDate, @ToDate,
  @Comments_EmpDetails, @CreatedBy, @Created_Date, @UpdatedBy, @Updated_Date
);
", parameters.ToArray());
                            }
                            else
                            {

                                string FetchingCodeOFDepatment = @"Select Code from hr_employeedepartmentdetails Where Emp_No = @EmpNo order by 1 desc limit 1";
                                List<MySqlParameter> UpdateParam = new List<MySqlParameter> {
                                 new MySqlParameter("@EmpNo",empCode),

                                };
                                DataTable dta = DAL.ExecuteDataTable(con, CommandType.Text, FetchingCodeOFDepatment, UpdateParam.ToArray());

                                if (dta.Rows.Count > 0)
                                {
                                    DepatmentCode = dta.Rows[0]["Code"].ToString();
                                }
                                parameters.Add(new MySqlParameter("@DepartmentCode", DepatmentCode));

                                DAL.ExecuteNonQuery(con, CommandType.Text, @"
                          Update hr_employeedepartmentdetails
                             Set
                             DeptCode=@DeptCode,
                             UpdatedBy=@UpdatedBy,
                             Updated_Date=@Updated_Date
                              Where Code=@DepartmentCode;

                                   ", parameters.ToArray());


                            }


                            string Checking_old_EmployeeNumber1 = @"Select Emp_No from hr_employeejobdetails where Emp_No = @EmpNo limit 1";
                            List<MySqlParameter> paramS = new List<MySqlParameter> {

     new MySqlParameter("@EmpNo",empCode)

       };
                            object Result2 = DAL.ExecuteScalar(con, CommandType.Text, Checking_old_EmployeeNumber1, paramS.ToArray());
                            if (Result2 == null)
                            {


                                DAL.ExecuteNonQuery(con, CommandType.Text, @"
REPLACE INTO `hr_employeejobdetails` (`Code`, `Emp_No`, `JobCode`, `EffectiveFrom`, `EffectiveTo`, `ChangeType`, `Current_Flag`, `Comments`, `CreatedBy`, `Created_Date`, `UpdatedBy`, `Updated_Date`) VALUES

(

  @dCode, @EMP_NO, @JobCode, @FromDate, @ToDate,
  @JobCode, @Current_Flag, @Comments_EmpDetails, @CreatedBy, @Created_Date, @UpdatedBy, @Updated_Date
);
", parameters.ToArray());
                            }
                            else
                            {
                                string FetchingCodeOFDesigination = @"Select Code from  hr_employeejobdetails Where Emp_No = @EmpNo order by 1 desc limit 1";
                                List<MySqlParameter> UpdateParam = new List<MySqlParameter> {
                                 new MySqlParameter("@EmpNo",empCode),

                                };
                                DataTable dta = DAL.ExecuteDataTable(con, CommandType.Text, FetchingCodeOFDesigination, UpdateParam.ToArray());

                                if (dta.Rows.Count > 0)
                                {
                                    DesiginationCode = dta.Rows[0]["Code"].ToString();
                                }
                                parameters.Add(new MySqlParameter("@DesiginationCode", DesiginationCode));

                                DAL.ExecuteNonQuery(con, CommandType.Text, @"
                          Update  hr_employeejobdetails
                             Set 
                             JobCode=@JobCode,
                             ChangeType= @JobCode,
                             Comments=@Comments_EmpDetails,
                             UpdatedBy=@UpdatedBy,
                             Updated_Date=@Updated_Date
                             Where Code=@DesiginationCode;

                                   ", parameters.ToArray());



                            }

                            string Checking_old_EmployeeNumber2 = @"Select Emp_No from hr_employeelocationdetails where Emp_No = @EmpNo limit 1";
                            List<MySqlParameter> paramser = new List<MySqlParameter> {

     new MySqlParameter("@EmpNo",empCode)

       };
                            object Result3 = DAL.ExecuteScalar(con, CommandType.Text, Checking_old_EmployeeNumber2, paramser.ToArray());

                            if (Result3 == null)
                            {

                                DAL.ExecuteNonQuery(con, CommandType.Text, @"

Insert INTO `hr_employeelocationdetails` (`Code`, `Emp_No`, `LocationId`, `FromDate`, 
`ToDate`, `Comments`,
`CreatedBy`, `Created_Date`, `UpdatedBy`, `Updated_Date`) VALUES
(
  NULL, @EMP_NO, @locationID, @FromDate, NULL,
  @Comments_EmpDetails, @CreatedBy, @Created_Date, NULL, NULL
);
", parameters.ToArray());
                            }
                            else
                            {
                                string FetchinLocationCode = @"Select Code from  hr_employeelocationdetails Where Emp_No = @EmpNo order by 1 desc limit 1";
                                List<MySqlParameter> UpdateParam = new List<MySqlParameter> {
                                 new MySqlParameter("@EmpNo",empCode),

                                };
                                DataTable dta = DAL.ExecuteDataTable(con, CommandType.Text, FetchinLocationCode, UpdateParam.ToArray());

                                if (dta.Rows.Count > 0)
                                {
                                    LocationCode = dta.Rows[0]["Code"].ToString();
                                }
                                parameters.Add(new MySqlParameter("@LocationCode", LocationCode));

                                DAL.ExecuteNonQuery(con, CommandType.Text, @"
                          Update  hr_employeelocationdetails
                             Set 
                             
                             LocationId=@locationID,
                             UpdatedBy=@UpdatedBy,
                             Updated_Date=@Updated_Date
                             Where Code=@LocationCode;

                                   ", parameters.ToArray());

                            }






                            DAL.ExecuteNonQuery(con, CommandType.Text, @"
Replace INTO definehierarchy
(
  Emp_no, email, Cell, ReportToEmpNo, CreatedBy, CreatedDate
)
VALUES
(
  @EMP_NO, @EMAIL_ADD, @CELL_CONTACT_1, @reportTo, @CreatedBy, @Created_Date
);
", parameters.ToArray());
                        }






                        catch (Exception ex)
                        {
                            ErrorLogger.LogError(ex);
                            message("Bulk upload failed: " + ex.Message, true);
                        }
                    }
                }

                Session["UploadSuccessMessage"] = "Bulk upload completed successfully.";
                Response.Redirect(Request.RawUrl);
            }
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Bulk upload failed: " + ex.Message, true);
        }
    }






    class BulkHoldEmpSalries
    {
        public int RowNumber { get; set; }
        public string EmpNO { get; set; }
        public string Comments { get; set; }
    }
    class BulkBindEmpWalletNo
    {
        public int RowNumber { get; set; }
        public string EmpNO { get; set; }
        public string WalletNo { get; set; }
    }
}