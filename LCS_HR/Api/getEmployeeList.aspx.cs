using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class getEmployeeList : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
             GetAndReturnEmployeeData();
        }
    }

    public async Task<DataTable> getAllEmployee()
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                DataTable dt =  GetGridData(con);

                if (dt == null || dt.Rows.Count == 0)
                {
                    return null; // Handle no data case in the controller or calling code
                }

                return dt;
            }
        }
        catch (Exception ex)
        {
            // Log the exception
            throw;
        }
    }

    private static DataTable GetGridData(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con, CommandType.Text, @"
SELECT DISTINCT a.EMP_NO,a.NAME,a.APPOINT_DATE,a.LEFT_DATE,a.CELL_CONTACT_1 ContactNumber, a.NIC_NO,
city.Code AS CityId,city.FullName AS CtiyName,city.station_id,zone.Code AS ZoneId,zone.FullName AS Zone, 
bu.Name AS Division,
bu.BUID as DivisionID,
pd.PDID AS DeptId,
pd.PDName AS Department,
ell.LocationId as BranchId,
d.SDID AS SubDeptId,
d.FullName AS Sub_Department,
j.FullName Designation,
j.code JobID,
 s.ShiftCode,
 a.EMAIL_ADD AS Email
-- dd.ReportToEmpNo,
   -- dd.email 
FROM hr_employeepersonaldetail a
INNER JOIN definehierarchy dd
ON   a.EMP_NO =dd.Emp_no

LEFT JOIN hr_city city
ON city.Code = a.P_CITY_CODE
INNER JOIN hr_regionalzones zone
ON  zone.Code = city.RZoneCode
INNER JOIN lcs_hr.hr_employeelocationdetails ell ON a.EMP_NO=ell.Emp_No  AND ell.ToDate IS NULL
INNER JOIN lcs_hr.hr_employeedepartmentdetails ed ON a.EMP_NO=ed.Emp_No  AND ed.ToDate IS NULL
INNER JOIN hr_subdepartment d ON ed.DeptCode=d.SDID
INNER JOIN hr_parentdepartment pd ON d.ParentID=pd.PDID
INNER JOIN lcs_setup.businessunit bu ON pd.BUID=bu.BUID
INNER JOIN lcs_hr.hr_jobtype jt ON a.JobTypeId=jt.ID AND jt.IsDeleted=0
INNER JOIN lcs_hr.hr_employeejobdetails jd ON a.EMP_NO=jd.Emp_No AND jd.EffectiveTo IS NULL
INNER JOIN lcs_hr.hr_jobs j ON jd.JobCode=j.Code
 INNER JOIN hr_employeeshifttimings s
 ON a.EMP_NO = s.Emp_No
 WHERE a.LEFT_DATE IS NULL GROUP BY a.EMP_NO
");
    }

    private async Task GetAndReturnEmployeeData()
    {
      //  var service = new YourServiceClass();
        DataTable dt = await getAllEmployee();

        if (dt == null || dt.Rows.Count == 0)
        {
            Response.StatusCode = 404;
            Response.Write("No data found.");
            return;
        }

        string jsonResult = ConvertDataTableToJson(dt);
        Response.ContentType = "application/json";
        Response.Write(jsonResult);
    }

    private string ConvertDataTableToJson(DataTable dt)
    {
        return JsonConvert.SerializeObject(dt, Formatting.Indented);
    }
}