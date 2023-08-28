using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Dapper;
using System.Threading.Tasks;

public partial class Transaction_EmployeeMedicalSurvey : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static async Task<EmpInfo> GetEmployeeInfo(string empCode)
    {   
        EmpInfo empInfo = null;
        using (var con = DAL.GetConnection())
        {
            string query = @"SELECT e.`EMP_NO`,e.`NAME` AS EmpName,d.`FullName` AS DeptName,e.`NIC_NO`,DATE_FORMAT(e.`APPOINT_DATE`, '%d/%m/%Y') AS AppointDate,e.`CELL_CONTACT_1` AS Cell
                             ,(SELECT fullname FROM hr_jobs j
                              INNER JOIN hr_employeejobdetails ej ON ej.jobcode = j.code WHERE ej.emp_no = e.Emp_no 
                             AND ej.effectiveto IS NULL LIMIT 1) AS Designation ,c.`FullName` AS City,e.`MARITAL_STATUS` AS MartialStatus
                            FROM hr_employeepersonaldetail e 
                            INNER JOIN hr_employeedepartmentdetails ed ON e.EMP_NO=ed.Emp_No AND ToDate IS NULL
                            INNER JOIN hr_department d ON ed.DeptCode=d.Code 
                            INNER JOIN `hr_city` c ON e.`P_CITY_CODE` =c.`Code`
                            WHERE e.EMP_STATUS <> 'I' 
                            AND e.emp_no =  RIGHT(CONCAT('00000000000000'," + empCode + "),14) ";

            empInfo = await con.QueryFirstOrDefaultAsync<EmpInfo>(query);
            query = string.Empty;
            query = "SELECT `Name`,Relation,NIC,Gender,DATE_FORMAT(DOB,'%d/%m/%Y') AS DOB,PolicyRequiredFor AS RequiredPolicyFor FROM `hr_employeemedicalsurvey` WHERE Emp_no =  RIGHT(CONCAT('00000000000000'," + empCode + "),14)";
            var rss = await con.QueryAsync<EmpAndFamilyInfo>(query);
            empInfo.objEmpFamilyInfoList = rss.ToList();
            await con.CloseAsync();
        }
        return empInfo;
    }


    [WebMethod]
    public static async Task<int> InsertEmployeeAndFamilyInfo(EmpInfo empAndFamilyInfo)
    {
        string query = string.Empty;
        int affectedRows = 0;
        try
        {


            using (var con = DAL.GetConnection())
            {
                var trans = await con.BeginTransactionAsync();
                query = string.Format("Delete From hr_employeemedicalsurvey Where Emp_No = @empNO;");

                affectedRows = await con.ExecuteAsync(query, new { @empNO = empAndFamilyInfo.EMP_NO }, transaction: trans);

                query = string.Format("Insert Into hr_employeemedicalsurvey  values(@empNO, @PRF, @name, @relation, @nic, @gender,@dob,@createdby,@createdDate);");



                affectedRows = await con.ExecuteAsync(query, empAndFamilyInfo.objEmpFamilyInfoList.Select(x => new
                {
                    empNO = empAndFamilyInfo.EMP_NO,
                    PRF = empAndFamilyInfo.RequiredPolicyFor,
                    name = x.Name,
                    relation = empAndFamilyInfo.objEmpFamilyInfoList.ToList().Count()>0 && !string.IsNullOrEmpty(x.Name)? x.Relation:string.Empty,
                    nic = x.NIC,
                    gender = empAndFamilyInfo.objEmpFamilyInfoList.ToList().Count() > 0&&!string.IsNullOrEmpty(x.Name) ? x.Gender : string.Empty,
                    dob = empAndFamilyInfo.objEmpFamilyInfoList.ToList().Count() > 0 && !string.IsNullOrEmpty(x.Name) ? DateTime.ParseExact(x.DOB, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture) : (DateTime?)null,
                    createdby = 0,
                    createdDate = DateTime.Now,
                }).ToList(), transaction: trans);


                query = "Update hr_employeepersonaldetail Set MARITAL_STATUS = @martialStatus Where Emp_no = @empNo;";

                int updatedRow = await con.ExecuteAsync(query, new
                {
                    martialStatus = empAndFamilyInfo.MartialStatus
                       ,
                    @empNo = empAndFamilyInfo.EMP_NO

                }, transaction: trans);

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



}

public class EmpInfo
{

    public string EMP_NO { get; set; }
    public string EmpName { get; set; }
    public string DeptName { get; set; }
    public string NIC_NO { get; set; }
    public string AppointDate { get; set; }
    public string Cell { get; set; }
    public string Designation { get; set; }
    public string City { get; set; }
    public string MartialStatus { get; set; }
    public string RequiredPolicyFor { get; set; }
    public List<EmpAndFamilyInfo> objEmpFamilyInfoList { get; set; }
}
public class EmpAndFamilyInfo
{


    public string Name { get; set; }
    public string Relation { get; set; }
    public string NIC { get; set; }
    public string Gender { get; set; }
    public string DOB { get; set; }
    public string RequiredPolicyFor { get; set; }

}