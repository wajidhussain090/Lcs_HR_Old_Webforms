using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;

/// <summary>
/// Summary description for Employee
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
// [System.Web.Script.Services.ScriptService]
public class Employee : System.Web.Services.WebService
{

    public Employee()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string HelloWorld()
    {
        return "Hello World";
    }


    [WebMethod]
    [ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
    public async Task GetAllEmployees()
    {
        try
        {
            DataTable dt = await getAllEmployee();

            if (dt == null || dt.Rows.Count == 0)
            {
                Context.Response.StatusCode = 404;
                Context.Response.Write("No data found.");
                Context.Response.End();
                return;
            }

            string jsonResult = ConvertDataTableToJson(dt);

            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            Context.Response.Write(jsonResult);
            Context.Response.End();
        }
        catch (Exception ex)
        {
            Context.Response.StatusCode = 500;
            Context.Response.Write("Error: " + ex.Message);
            Context.Response.End();
        }
    }

    public async Task<DataTable> getAllEmployee()
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                DataTable dt =  GetGridData(con);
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
        return DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT DISTINCT a.EMP_NO, a.NAME, a.APPOINT_DATE, a.LEFT_DATE, a.EMERG_CONTACT_1 ContactNumber, a.NIC_NO,
            city.FullName AS CtiyName, zone.FullName AS Zone, bu.Name AS Division, pd.PDName AS Department, d.FullName AS Sub_Department, j.FullName Designation
            FROM hr_employeepersonaldetail a
            INNER JOIN definehierarchy dd ON a.EMP_NO = dd.Emp_no
            LEFT JOIN hr_city city ON city.Code = a.P_CITY_CODE
            INNER JOIN hr_regionalzones zone ON zone.Code = city.RZoneCode
            INNER JOIN lcs_hr.hr_employeedepartmentdetails ed ON a.EMP_NO = ed.Emp_No AND ed.ToDate IS NULL
            INNER JOIN hr_subdepartment d ON ed.DeptCode = d.SDID
            INNER JOIN hr_parentdepartment pd ON d.ParentID = pd.PDID
            INNER JOIN lcs_setup.businessunit bu ON pd.BUID = bu.BUID
            INNER JOIN lcs_hr.hr_jobtype jt ON a.JobTypeId = jt.ID AND jt.IsDeleted = 0
            INNER JOIN lcs_hr.hr_employeejobdetails jd ON a.EMP_NO = jd.Emp_No AND jd.EffectiveTo IS NULL
            INNER JOIN lcs_hr.hr_jobs j ON jd.JobCode = j.Code");
    }

    private static DataTable getAllDept(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT pd.PDID AS DeptId,pd.PDName AS DeptName,s.SDID AS SubDeptId,s.FullName AS SubDeptName FROM hr_parentdepartment pd
INNER JOIN hr_subdepartment s
ON s.ParentID = pd.PDID");
    }

    private static DataTable getAllSubDept(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT * FROM hr_shiftdetails a ");
    }

    private static DataTable getAlluser(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con, CommandType.Text, @"
SELECT a.username,c.FullName AS CityName,r.Description FROM lcs_users a
INNER JOIN hr_city c
ON c.Code = a.Loc_Code
INNER JOIN lcs_users_roles r
ON r.RoleID = a.user_role");
    }

    private static DataTable getZoneName(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con, CommandType.Text, @"
            SELECT a.Code AS ZoneId, a.FullName AS ZoneName, a.ShortName FROM hr_regionalzones a;");
    }

    private static DataTable getLoginCredational(MySqlConnection con,string uname , string pwd)
    {
        string password = LCS.Encrypt(pwd);
        return DAL.ExecuteDataTable(con, CommandType.Text, @"
            SELECT userid,name,user_role,Loc_Code FROM lcs_users WHERE username = '"+uname+"' and password = '"+ password + "'  and active='1'");
    }

    private static DataTable getCityName(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con, CommandType.Text, @"
            SELECT a.Code AS CityId, a.FullName AS CityName,a.ShortName, a.RZoneCode AS ZoneId ,l.LocationID , l.LocationName    FROM lcs_hr.hr_city a
            INNER JOIN lcs_setup.locations l
            ON a.BranchLocation = l.LocationID;");
    }

    private string ConvertDataTableToJson(DataTable dt)
    {
        return JsonConvert.SerializeObject(dt, Formatting.Indented);
    }

    [WebMethod]
    [ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
    public async Task getAllDepartment()
    {
        try
        {
            DataTable dt = await getDept();

            if (dt == null || dt.Rows.Count == 0)
            {
                Context.Response.StatusCode = 404;
                Context.Response.Write("No data found.");
                Context.Response.End();
                return;
            }

            string jsonResult = ConvertDataTableToJson(dt);

            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            Context.Response.Write(jsonResult);
            Context.Response.End();
        }
        catch (Exception ex)
        {
            Context.Response.StatusCode = 500;
            Context.Response.Write("Error: " + ex.Message);
            Context.Response.End();
        }


        //DataTable dt = await getDept();

        //if (dt == null || dt.Rows.Count == 0)
        //{
        //    Context.Response.StatusCode = 404;
        //    return "No data found.";
        //}

        //string jsonResult = ConvertDataTableToJson(dt);
        //Context.Response.ContentType = "application/json";
        //return jsonResult;
    }

    public async Task<DataTable> getDept()
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                DataTable dt = getAllDept(con);
                return dt;
            }
        }
        catch (Exception ex)
        {
            // Log the exception
            throw;
        }
    }

    [WebMethod]
    [ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
    public async Task getShiftDetail()
    {
        try
        {
            DataTable dt = await geSubtDept();

            if (dt == null || dt.Rows.Count == 0)
            {
                Context.Response.StatusCode = 404;
                Context.Response.Write("No data found.");
                Context.Response.End();
                return;
            }

            string jsonResult = ConvertDataTableToJson(dt);

            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            Context.Response.Write(jsonResult);
            Context.Response.End();
        }
        catch (Exception ex)
        {
            Context.Response.StatusCode = 500;
            Context.Response.Write("Error: " + ex.Message);
            Context.Response.End();
        }


        //DataTable dt = await geSubtDept();

        //if (dt == null || dt.Rows.Count == 0)
        //{
        //    Context.Response.StatusCode = 404;
        //    return "No data found.";
        //}

        //string jsonResult = ConvertDataTableToJson(dt);
        //Context.Response.ContentType = "application/json";
        //return jsonResult;
    }

    public async Task<DataTable> geSubtDept()
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                DataTable dt = getAllSubDept(con);
                return dt;
            }
        }
        catch (Exception ex)
        {
            // Log the exception
            throw;
        }
    }

    [WebMethod]
    [ScriptMethod(UseHttpGet=true ,ResponseFormat = ResponseFormat.Json)]
    public async Task getAllUser()
    {
        try
        {
            DataTable dt = await geuser();

            if (dt == null || dt.Rows.Count == 0)
            {
                Context.Response.StatusCode = 404;
                Context.Response.Write("No data found.");
                Context.Response.End();
                return;
            }

            string jsonResult = ConvertDataTableToJson(dt);

            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            Context.Response.Write(jsonResult);
            Context.Response.End();
        }
        catch (Exception ex)
        {
            Context.Response.StatusCode = 500;
            Context.Response.Write("Error: " + ex.Message);
            Context.Response.End();
        }


        //DataTable dt = await geuser();

        //if (dt == null || dt.Rows.Count == 0)
        //{
        //    Context.Response.StatusCode = 404;
        //    return "No data found.";
        //}

        //string jsonResult = ConvertDataTableToJson(dt);
        //Context.Response.ContentType = "application/json";
        //return jsonResult;
    }

    public async Task<DataTable> geuser()
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                DataTable dt = getAlluser(con);
                return dt;
            }
        }
        catch (Exception ex)
        {
            // Log the exception
            throw;
        }
    }


    [WebMethod]
    [ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
    public async Task getAllCity()
    {
        try
        {
            DataTable dt = await getCity();

            if (dt == null || dt.Rows.Count == 0)
            {
                Context.Response.StatusCode = 404;
                Context.Response.Write("No data found.");
                Context.Response.End();
                return;
            }

            string jsonResult = ConvertDataTableToJson(dt);

            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            Context.Response.Write(jsonResult);
            Context.Response.End();
        }
        catch (Exception ex)
        {
            Context.Response.StatusCode = 500;
            Context.Response.Write("Error: " + ex.Message);
            Context.Response.End();
        }


        //DataTable dt = await geuser();

        //if (dt == null || dt.Rows.Count == 0)
        //{
        //    Context.Response.StatusCode = 404;
        //    return "No data found.";
        //}

        //string jsonResult = ConvertDataTableToJson(dt);
        //Context.Response.ContentType = "application/json";
        //return jsonResult;
    }

    public async Task<DataTable> getCity()
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                DataTable dt = getCityName(con);
                return dt;
            }
        }
        catch (Exception ex)
        {
            // Log the exception
            throw;
        }
    }

    [WebMethod]
    [ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
    public async Task getAllZone()
    {
        try
        {
            DataTable dt = await getZone();

            if (dt == null || dt.Rows.Count == 0)
            {
                Context.Response.StatusCode = 404;
                Context.Response.Write("No data found.");
                Context.Response.End();
                return;
            }

            string jsonResult = ConvertDataTableToJson(dt);

            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            Context.Response.Write(jsonResult);
            Context.Response.End();
        }
        catch (Exception ex)
        {
            Context.Response.StatusCode = 500;
            Context.Response.Write("Error: " + ex.Message);
            Context.Response.End();
        }


        //DataTable dt = await geuser();

        //if (dt == null || dt.Rows.Count == 0)
        //{
        //    Context.Response.StatusCode = 404;
        //    return "No data found.";
        //}

        //string jsonResult = ConvertDataTableToJson(dt);
        //Context.Response.ContentType = "application/json";
        //return jsonResult;
    }

    public async Task<DataTable> getZone()
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                DataTable dt = getZoneName(con);
                return dt;
            }
        }
        catch (Exception ex)
        {
            // Log the exception
            throw;
        }
    }


    [WebMethod]
    [ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
    public async Task Islogin(string username,string password)
    {
        try
        {
            DataTable dt = await getLogin(username,password);

            if (dt == null || dt.Rows.Count == 0)
            {
                Context.Response.StatusCode = 404;
                Context.Response.Write("No data found.");
                Context.Response.End();
                return;
            }

            string jsonResult = ConvertDataTableToJson(dt);

            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            Context.Response.Write("Success");
            Context.Response.End();
        }
        catch (Exception)
        {
            //Context.Response.StatusCode = 500;
            //Context.Response.Write("Error: " + ex.Message);
            //Context.Response.End();
        }


        //DataTable dt = await geuser();

        //if (dt == null || dt.Rows.Count == 0)
        //{
        //    Context.Response.StatusCode = 404;
        //    return "No data found.";
        //}

        //string jsonResult = ConvertDataTableToJson(dt);
        //Context.Response.ContentType = "application/json";
        //return jsonResult;
    }

    public async Task<DataTable> getLogin(string uname, string pwd)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                DataTable dt = getLoginCredational(con, uname, pwd);
                return dt;
            }
        }
        catch (Exception ex)
        {
            // Log the exception
            throw;
        }
    }
}

