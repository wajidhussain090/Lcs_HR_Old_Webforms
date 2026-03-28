using AjaxControlToolkit;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Dapper;
using OfficeOpenXml;

public partial class Setup_DefineHRHierarchy : System.Web.UI.Page
{
    static string StationId = string.Empty;
    static string DeptId = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            //  pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {
                    if (Session["UploadSuccessMessage"] != null)
                    {
                        lblMessage.Text = Session["UploadSuccessMessage"].ToString();
                        lblMessage.Visible = true;

                        Session.Remove("UploadSuccessMessage");
                    }


                    // BindCityCombo();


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





    //    public static List<string> getemployeecityAndDeptwise(string prefixText, int count)
    //    {

    //        using (var con = DAL.GetConnection())
    //        {
    //            using (MySqlCommand cmd = new MySqlCommand())
    //            {
    //                //cmd.CommandText = "SELECT concat(Name,'|',emp_no) Result FROM hr_employeepersonaldetail " +
    //                //"WHERE Name LIKE '" + prefixText + "%' OR emp_no LIKE '" + prefixText + "%' limit " + count + "";

    //                //** Employee City wise by dept city id **//
    //                cmd.CommandText = @"SELECT
    //  CONCAT(Hc.ShortName,'#',dept.ShortName,'~',name, '|', e.emp_no) Result
    //FROM hr_employeepersonaldetail e INNER JOIN hr_employeedepartmentdetails deptDet ON e.EMP_NO = deptDet.Emp_No 
    //INNER JOIN hr_department dept ON deptDet.DeptCode = dept.Code INNER JOIN hr_city hc ON dept.city_id=hc.Code  where deptDet.ToDate IS NULL and e.EMP_STATUS <> 'I' AND e.P_CITY_CODE = '" + StationId + "' AND deptDet.DeptCode = '"+ DeptId + "' " +
    //                "AND (e.Name LIKE '" + prefixText + "%' OR e.emp_no LIKE '" + prefixText + "%') limit " + count + "";
    //                //cmd.Parameters.AddWithValue("@SearchText", prefixText);
    //                cmd.Connection = con;

    //                List<string> banks = new List<string>();
    //                using (MySqlDataReader sdr = cmd.ExecuteReader())
    //                {
    //                    while (sdr.Read())
    //                    {
    //                        banks.Add(sdr["Result"].ToString());
    //                    }
    //                }
    //                con.Close();
    //                return banks;
    //            }
    //        }
    //    }





    //private void BindDepartmentCombo(string cityId)
    //{

    //    using (var _connection = DAL.GetConnection())
    //    {
    //        DataTable dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, "SELECT CODE, FullName FROM hr_department where city_id = '" + cityId + "' order by FullName asc");
    //        if (dt != null && dt.Rows.Count > 0)
    //        {
    //            DataRow dr = dt.NewRow();
    //            dr["FullName"] = "Please Select Department";
    //            dr["CODE"] = "00";
    //            dt.Rows.InsertAt(dr, 0);
    //            ddlDepartment.DataTextField = "FullName";
    //            ddlDepartment.DataValueField = "CODE";
    //            ddlDepartment.DataSource = dt;
    //            ddlDepartment.DataBind();

    //           // rowDept.Visible = true;
    //        }
    //        else
    //        {
    //           // rowDept.Visible = false;
    //        }
    //    }
    //}
    //private void BindCityCombo()
    //{

    //    using (var _connection = DAL.GetConnection())
    //    {
    //        var cities = LCS.GetCities(_connection, "001", StateHelper.userid, true);
    //        if (cities != null)
    //        {
    //            dropDownCity.DataTextField = "FullName";
    //            dropDownCity.DataValueField = "Code";
    //            dropDownCity.DataSource = cities;
    //            dropDownCity.DataBind();
    //            dropDownCity.SelectedValue = StateHelper.LocationID;
    //           // dropDownCity.Enabled = false;
    //            BindDepartmentCombo(dropDownCity.SelectedValue);

    //        }
    //    }
    //}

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

    [WebMethod]
    public static async Task<int> InsertEmpHierarchy(List<EmpHierarchyInfo> empHierarchyInfo)
    {
        string query = string.Empty;
        string Deletequery = string.Empty;
        string empString = string.Empty;
        int affectedRows = 0;
        try
        {


            using (var con = DAL.GetConnection())
            {
                var trans = await con.BeginTransactionAsync();
                if (empHierarchyInfo != null && empHierarchyInfo.Count > 0)
                {
                    string deleteEmpIDS = empHierarchyInfo[0].DeleteHirerchyEmpIDS.ToString();
                    if (!string.IsNullOrEmpty(deleteEmpIDS))
                    {
                        deleteEmpIDS = deleteEmpIDS.TrimEnd(',');

                        Deletequery = @"DELETE FROM definehierarchy WHERE FIND_IN_SET (`Emp_no`, '" + deleteEmpIDS + "') AND `ReportToEmpNo` = '" + empHierarchyInfo[0].ReportTo + "'";
                        await con.ExecuteScalarAsync(Deletequery, transaction: trans);
                    }
                }




                query = string.Format(@"



                                  Insert Into definehierarchy(Emp_no,email,Cell,ReportToEmpNo,CreatedBy,CreatedDate)  
                                    values(@empNO, @email, @cell, @reportTo, @createby, @createdDate) ON DUPLICATE KEY UPDATE email=@email,Cell=@cell,ReportToEmpNo=@reportTo,ModifiedBy=@createby,ModifiedDate=@createdDate; 
                                  Update hr_employeepersonaldetail Set CELL_CONTACT_1 = @cell,EMAIL_ADD=@email Where Emp_no = @empNO;");



                affectedRows = await con.ExecuteAsync(query, empHierarchyInfo.Select(x => new
                {
                    empNO = x.EmpNo,
                    email = x.Email,
                    cell = x.CellNo,
                    reportTo = x.ReportTo,
                    createby = StateHelper.userid,
                    createdDate = DateTime.Now,

                }).ToList(), transaction: trans);




                trans.Commit();
                await con.CloseAsync();
            }
            return affectedRows;

        }
        catch (Exception ex)
        {
            return 0;
        }
    }



    //protected void dropDownCity_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (dropDownCity.SelectedValue.ToString()!="00")
    //    {
    //        BindDepartmentCombo(dropDownCity.SelectedValue.ToString());
    //    }
    //}

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetBU()
    {

        List<CascadingDropDownNameValue> _bussinessUnit = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT bu.`BUID`,bu.`Name` FROM `lcs_setup`.`BusinessUnit` bu WHERE bu.`IsDeleted` =0 ORDER BY bu.`SOrder` ASC;"));
            while (reader.Read())
            {
                _bussinessUnit.Add(new CascadingDropDownNameValue(reader["Name"].ToString(), reader["BUID"].ToString()));
            }
        }


        return _bussinessUnit.ToArray();

    }
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetDepartments(string knownCategoryValues)
    {

        List<CascadingDropDownNameValue> _departmentsList = new List<CascadingDropDownNameValue>();
        var bUnit = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        string sqlQuery = $@"SELECT pd.`PDID`,pd.`PDName` FROM `hr_parentdepartment` pd
WHERE pd.`CompanyId` = 1 AND pd.`BUID` = {bUnit["BUnit"]} AND pd.`IsDeleted` =0
ORDER BY pd.`PDName` ASC";

        using (var con = DAL.GetConnection())
        {

            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery);
            while (reader.Read())
            {
                _departmentsList.Add(new CascadingDropDownNameValue(reader["PDName"].ToString(), reader["PDID"].ToString()));

            }
        }


        return _departmentsList.ToArray();

    }
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetSubDepartments(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _SubdepartmentsList = new List<CascadingDropDownNameValue>();
        string sqlQuery = @"SELECT sd.`SDID`,sd.`FullName` AS SubDept FROM `hr_subdepartment` sd WHERE sd.`ParentID` = @pDeptID AND sd.`IsDeleted` =0 ORDER BY sd.`FullName`;";
        var PDID = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@pDeptID", PDID["Department"]));
            while (reader.Read())
            {
                _SubdepartmentsList.Add(new CascadingDropDownNameValue(reader["SubDept"].ToString(), reader["SDID"].ToString()));

            }
        }


        return _SubdepartmentsList.ToArray();

    }

    protected void btnBulkUpload_Click(object sender, EventArgs e)
    {

        if (!bulkEmployeeHierarchy.HasFile)
        {
            message("Please select an Excel file to upload.", true);
            return;
        }

        MySqlTransaction _transaction = null;

        try
        {
            using (var con = DAL.GetConnection())
            {

                _transaction = con.BeginTransaction();
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage(bulkEmployeeHierarchy.FileContent))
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
                        string empCode = row["EmpCode"].ToString().Trim();
                        string managerCode = row["MgrEmpCode"].ToString().Trim();
                        string CellNo = row["Cell_No"].ToString().Trim();
                        string Email = row["Email"].ToString().ToLower().Trim();

                        if (empCode.Length == 13)
                        {
                            empCode = empCode.PadLeft(14, '0');
                        }

                        if (!string.IsNullOrEmpty(empCode))
                        {
                            if (empCode.Length <= 5)
                            {
                                empCode = empCode.PadLeft(14, '0');
                            }
                        }

                        string insertquery = string.Empty;
                        insertquery = @"
    INSERT INTO definehierarchy (Emp_no, email, Cell, ReportToEmpNo, CreatedBy, CreatedDate)
    VALUES (@empNO, @email, @cell, @reportTo, @createby, @createdDate)
    ON DUPLICATE KEY UPDATE 
        email = @email, 
        Cell = @cell, 
        ReportToEmpNo = @reportTo, 
        ModifiedBy = @createby, 
        ModifiedDate = @createdDate;

    UPDATE hr_employeepersonaldetail 
    SET CELL_CONTACT_1 = @cell, EMAIL_ADD = @email 
    WHERE Emp_no = @empNO;";


                        List<MySqlParameter> insertParams = new List<MySqlParameter>
{
    new MySqlParameter("@empNO", empCode),
    new MySqlParameter("@email", Email),
    new MySqlParameter("@cell", CellNo),
    new MySqlParameter("@reportTo", managerCode),
    new MySqlParameter("@createby", Session["userid"]),
    new MySqlParameter("@createdDate", DateTime.Now)
};

                        try
                        {
                            int insertResult = DAL.ExecuteNonQuery(con, CommandType.Text, insertquery, insertParams.ToArray());
                            if (insertResult <= 0)
                                throw new Exception($"Insert failed for EmpCode: {empCode}");

                        }
                        catch (MySqlException ex)
                        {
                            ErrorLogger.LogError(ex);
                            message("Database Error", true);
                        }
                    }
                }

                _transaction.Commit();
                Session["UploadSuccessMessage"] = "Bulk Upload Complated Sucessfully";
                Response.Redirect(Request.RawUrl);
                //  message("Bulk upload completed successfully.", false);

            }
        }
        catch (Exception ex)
        {
            if (_transaction != null && _transaction.Connection?.State == ConnectionState.Open)
                _transaction.Rollback();

            ErrorLogger.LogError(ex);
            message("Bulk upload failed: " + ex.Message, true);
        }
    }
}

public class EmpHierarchyInfo
{
    public string EmpNo { get; set; }
    public string Email { get; set; }
    public string CellNo { get; set; }
    public string ReportTo { get; set; }
    public string DeleteHirerchyEmpIDS { get; set; }


}