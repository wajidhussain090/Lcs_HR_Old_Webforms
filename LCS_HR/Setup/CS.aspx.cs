using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Configuration;
using System.Data.SqlClient;
using MySql.Data.MySqlClient;
using AjaxControlToolkit;

public partial class _Default : System.Web.UI.Page
{
    [WebMethod]
    public static List<object> GetChartData(string Cityid,string deptId)
    {
       // string query = "SELECT EmployeeId, Name, Designation, ReportingManager FROM EmployeesHierarchy";
        string query = @"SELECT 
EH.Emp_no AS EmployeeId
,epd.Name
 ,(SELECT fullname FROM hr_jobs j INNER JOIN hr_employeejobdetails ej ON ej.jobcode = j.code WHERE ej.emp_no = epd.Emp_no
 AND ej.effectiveto IS NULL LIMIT 1) AS Designation
, `ReportToEmpNo` AS ReportingManager
, epd1.`NAME` AS RMName
FROM `definehierarchy` EH
INNER JOIN `hr_employeepersonaldetail` epd ON epd.`EMP_NO` = Eh.`Emp_no`
INNER JOIN `hr_employeepersonaldetail` epd1 ON epd1.`EMP_NO` = Eh.`ReportToEmpNo`
INNER JOIN `hr_employeedepartmentdetails` dd ON epd.`EMP_NO` = dd.`Emp_No`
WHERE epd.`EMP_STATUS` = 'A' AND epd.`P_CITY_CODE` = '" + Cityid + "' AND dd.`DeptCode` = '"+ deptId + "'; ";


        using (var con = DAL.GetConnection())
        {
          //  DataTable dt = GetGridData(con);
            using (MySqlCommand  cmd = new MySqlCommand(query))
            {
                List<object> chartData = new List<object>();
                cmd.CommandType = CommandType.Text;
                cmd.Connection = con;
               // con.Open();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        chartData.Add(new object[]
                {
                    sdr["EmployeeId"], sdr["Name"], sdr["Designation"] , sdr["ReportingManager"],sdr["RMName"]
                });
                    }
                }
              //  con.Close();
                return chartData;
            }

        }


    }

    


    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city where Code in ({0})", StateHelper.usercities));
            while (reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _cities.ToArray();

    }
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetDepartments(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _departmentsList = new List<CascadingDropDownNameValue>();
        string sqlQuery = @"SELECT d.Code,d.FullName DeptName FROM hr_department d INNER JOIN hr_city c ON d.city_id = c.Code where d.city_id in (" + StateHelper.usercities + ") and d.city_id=@cityID ORDER BY d.FullName ";
        var cityCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@cityID", cityCode["city"]));
            while (reader.Read())
            {
                _departmentsList.Add(new CascadingDropDownNameValue(reader["DeptName"].ToString(), reader["Code"].ToString()));

            }
        }


        return _departmentsList.ToArray();

    }
}



