using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Services;
using MySql.Data.MySqlClient;
using Telerik.Web.UI;
using System.Data;
using AjaxControlToolkit;
using System.Web;
using System.Net;
using Dapper;
using System.Threading.Tasks;
using System.Text;

/// <summary>
/// Summary description for GLService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class GLService : System.Web.Services.WebService
{

    public GLService()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 

        if (string.IsNullOrEmpty(StateHelper.userid))
        {
            Context.Response.Write("Unauthorized Access.");
            Context.ApplicationInstance.CompleteRequest();
        }

    }
    [WebMethod(true)]
    public List<string> GetCountry(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                cmd.CommandText = "SELECT concat(FullName,'|',CODE) Result FROM hr_country " +
                "WHERE FullName LIKE '" + prefixText + "%' OR CODE LIKE '" + prefixText + "%' limit " + count + "";
                //cmd.Parameters.AddWithValue("@SearchText", prefixText);
                cmd.Connection = con;

                List<string> banks = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        banks.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return banks;
            }
        }
    }
    [WebMethod(true)]
    public List<string> getemployee(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                /*cmd.CommandText = "SELECT concat(Name,'|',emp_no) Result FROM hr_employeepersonaldetail " +
                "WHERE Name LIKE '" + prefixText + "%' OR emp_no LIKE '" + prefixText + "%' limit " + count + "";*/

                //** Employee City wise by dept city id **//
                cmd.CommandText = "SELECT CONCAT(NAME,'|',e.emp_no) Result FROM hr_employeepersonaldetail e INNER JOIN hr_employeedepartmentdetails ed ON e.EMP_NO=ed.Emp_No INNER JOIN `hr_subdepartment` d ON ed.DeptCode=d.SDID  WHERE CURDATE() BETWEEN DATE_FORMAT(ed.FromDate,'%Y-%m-%e') AND IFNULL(DATE_FORMAT(ed.todate,'%Y-%m-%e'),'2099-12-30') AND e.EMP_STATUS <> 'I' AND  e.P_CITY_CODE IN (" + StateHelper.usercities + ")" +
                "AND (e.Name LIKE '" + prefixText + "%' OR e.emp_no LIKE '" + prefixText + "%') limit " + count + "";
                //cmd.Parameters.AddWithValue("@SearchText", prefixText);
                cmd.Connection = con;

                List<string> banks = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        banks.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return banks;
            }
        }
    }
    [WebMethod(true)]
    public List<string> getemployeecitywise(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                //cmd.CommandText = "SELECT concat(Name,'|',emp_no) Result FROM hr_employeepersonaldetail " +
                //"WHERE Name LIKE '" + prefixText + "%' OR emp_no LIKE '" + prefixText + "%' limit " + count + "";

                //** Employee City wise by dept city id **//
                /* cmd.CommandText = @"SELECT
   CONCAT(Hc.ShortName,'#',dept.ShortName,'~',name, '|', e.emp_no) Result
 FROM hr_employeepersonaldetail e INNER JOIN hr_employeedepartmentdetails deptDet ON e.EMP_NO = deptDet.Emp_No 
 INNER JOIN hr_department dept ON deptDet.DeptCode = dept.Code INNER JOIN hr_city hc ON dept.city_id=hc.Code  where deptDet.ToDate IS NULL and e.EMP_STATUS <> 'I' AND e.P_CITY_CODE IN (" + StateHelper.usercities + ")" +
                 "AND (e.Name LIKE '" + prefixText + "%' OR e.emp_no LIKE '" + prefixText + "%') limit " + count + "";*/
                cmd.CommandText = @"SELECT
  CONCAT(dept.ShortName,'~',NAME, '|', e.emp_no) Result
FROM hr_employeepersonaldetail e 
INNER JOIN hr_employeedepartmentdetails deptDet ON e.EMP_NO = deptDet.Emp_No 
INNER JOIN `hr_subdepartment` dept ON deptDet.DeptCode = dept.SDID 
WHERE deptDet.ToDate IS NULL AND e.EMP_STATUS <> 'I' 
AND e.P_CITY_CODE IN (" + StateHelper.usercities + ")" +
"AND (e.Name LIKE '" + prefixText + "%' OR e.emp_no LIKE '" + prefixText + "%') limit " + count + "";
                //cmd.Parameters.AddWithValue("@SearchText", prefixText);
                cmd.Connection = con;

                List<string> banks = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        banks.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return banks;
            }
        }
    }
    [WebMethod(true)]
    //** Webservice for Pay slip view and salary tracking for all active and in active amployees.
    public List<string> getemployeecitywisewithInactives(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                //cmd.CommandText = "SELECT concat(Name,'|',emp_no) Result FROM hr_employeepersonaldetail " +
                //"WHERE Name LIKE '" + prefixText + "%' OR emp_no LIKE '" + prefixText + "%' limit " + count + "";
                string Query = $@"SELECT DISTINCT * FROM ( (SELECT
   CONCAT(dept.ShortName,'~',NAME, '|', e.emp_no) Result
FROM hr_employeepersonaldetail e 
INNER JOIN hr_employeedepartmentdetails deptDet ON e.EMP_NO = deptDet.Emp_No AND deptDet.ToDate IS NULL
INNER JOIN `hr_subdepartment` dept ON deptDet.DeptCode = dept.sdid   
where e.Left_date IS NULL AND e.P_CITY_CODE IN ({StateHelper.usercities})
 AND (e.Name LIKE '{prefixText}%' OR e.emp_no LIKE '{prefixText}%') limit {count}) union 
(SELECT
  CONCAT(dept.ShortName,'~',NAME, '|', e.emp_no) Result
FROM hr_employeepersonaldetail e 
INNER JOIN hr_employeedepartmentdetails deptDet ON e.EMP_NO = deptDet.Emp_No 
INNER JOIN `hr_subdepartment` dept ON deptDet.DeptCode = dept.sdid 
where e.Left_date IS NOT NULL AND e.P_CITY_CODE IN ({StateHelper.usercities})
 AND (e.Name LIKE '{prefixText}%' OR e.emp_no LIKE '{prefixText}%') limit {count} )
) AS xb ";
                //* Employee City wise by dept city id *//
                cmd.CommandText = Query;
                //cmd.Parameters.AddWithValue("@SearchText", prefixText);
                cmd.Connection = con;

                List<string> banks = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        banks.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return banks;
            }
        }
    }
    [WebMethod(true)]
    //** Webservice for view only settlements employee for process. 
    public List<string> getSettlementemployees(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                cmd.CommandText = @"SELECT
  CONCAT(Hc.ShortName,'#',dept.ShortName,'~',NAME, '|', e.emp_no) Result
FROM hr_employeepersonaldetail e 
INNER JOIN hr_employeedepartmentdetails deptDet ON e.EMP_NO = deptDet.Emp_No 
INNER JOIN `hr_subdepartment` dept ON deptDet.DeptCode = dept.sdid
 INNER JOIN hr_city hc ON e.`P_CITY_CODE`=hc.Code 
  INNER JOIN lcs_user_location lul ON lul.city_code=hc.Code
where lul.userid='" + StateHelper.userid + "' AND deptDet.ToDate IS NULL and e.EMP_STATUS='S' " +
                "AND (e.Name LIKE '" + prefixText + "%' OR e.emp_no LIKE '" + prefixText + "%') limit " + count + "";

                cmd.Connection = con;

                List<string> banks = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        banks.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return banks;
            }
        }
    }
    [WebMethod(true)]
    public List<string> getemployeecitywisewithroutes(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                //cmd.CommandText = "SELECT concat(Name,'|',emp_no) Result FROM hr_employeepersonaldetail " +
                //"WHERE Name LIKE '" + prefixText + "%' OR emp_no LIKE '" + prefixText + "%' limit " + count + "";

                //** Employee City wise by dept city id **//
                cmd.CommandText = @"SELECT
  CONCAT(Hc.ShortName,'#',dept.ShortName,'~',GetRouteCodeWithName(e.emp_no), '|', e.emp_no) Result
FROM hr_employeepersonaldetail e INNER JOIN hr_employeedepartmentdetails deptDet ON e.EMP_NO = deptDet.Emp_No 
INNER JOIN `hr_subdepartment` dept ON deptDet.DeptCode = dept.sdid INNER JOIN hr_city hc ON e.P_CIty_Code=hc.Code 
where deptDet.ToDate IS NULL and e.EMP_STATUS <> 'I' AND e.P_CITY_CODE IN (" + StateHelper.usercities + ")" +
                "AND (e.Name LIKE '" + prefixText + "%' OR e.emp_no LIKE '" + prefixText + "%') limit " + count + "";
                //cmd.Parameters.AddWithValue("@SearchText", prefixText);
                cmd.Connection = con;

                List<string> banks = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        banks.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return banks;
            }
        }
    }
    [WebMethod(true)]
    public List<string> getInactiveemployeecitywise(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                //cmd.CommandText = "SELECT concat(Name,'|',emp_no) Result FROM hr_employeepersonaldetail " +
                //"WHERE Name LIKE '" + prefixText + "%' OR emp_no LIKE '" + prefixText + "%' limit " + count + "";

                //** Employee City wise by dept city id **//
                //  cmd.CommandText = "SELECT CONCAT(NAME,'|',e.emp_no) Result FROM hr_employeepersonaldetail e where dual_job_approve='N' AND e.P_CITY_CODE IN (" + StateHelper.usercities + ")" +
                //                "AND (e.Name LIKE '" + prefixText + "%' OR e.emp_no LIKE '" + prefixText + "%') limit " + count + "";

                // Murtaza
                cmd.CommandText = @"SELECT
CONCAT(dept.ShortName,'~',NAME, '|', e.emp_no) Result
FROM hr_employeepersonaldetail e INNER JOIN hr_employeedepartmentdetails deptDet ON e.EMP_NO = deptDet.Emp_No 
INNER JOIN `hr_subdepartment` dept ON deptDet.DeptCode = dept.SDID where deptDet.ToDate IS NULL and e.LEFT_DATE IS NULL AND e.dual_job_approve='N' AND e.P_CITY_CODE IN (" + StateHelper.usercities + ")" +
                "AND (e.Name LIKE '" + prefixText + "%' OR e.emp_no LIKE '" + prefixText + "%') limit " + count + "";


                //cmd.Parameters.AddWithValue("@SearchText", prefixText);
                cmd.Connection = con;

                List<string> banks = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        banks.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return banks;
            }
        }
    }
    [WebMethod(true)]

    public List<string> GetActiveEmps(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                cmd.CommandText = "SELECT concat(Name,'|',emp_no) Result FROM hr_employeepersonaldetail " +
                "WHERE EMP_STATUS <> 'I' and( Name LIKE '" + prefixText + "%' OR emp_no LIKE '" + prefixText + "%')limit " + count + "";
                //cmd.Parameters.AddWithValue("@SearchText", prefixText);
                cmd.Connection = con;

                List<string> banks = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        banks.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return banks;
            }
        }
    }

    [WebMethod(true)]
    public List<string> GetAttandanceRule(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {

                cmd.CommandText = "SELECT   CONCAT(LeaveName,'|',RuleCode) Result FROM `hr_attendancerules`" +
                " where RuleCode LIKE '" + prefixText + "%' OR LeaveName LIKE '" + prefixText + "%' limit " + count + "";

                cmd.Connection = con;
                List<string> leaveTypes = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        leaveTypes.Add(sdr["Result"].ToString());
                    }
                }
                return leaveTypes;
            }
        }
    }

    [WebMethod(true)]
    public string AttandanceRuleCodeExists(string description, string id)
    {
        string sqlQuery = @"select if(exists(select 1 from hr_attendancerules where RuleCode=@RuleCode and LeaveName=@LeaveName limit 1),1,0);";
        using (var con = DAL.GetConnection())
        {
            var isCommissionExists = DAL.ExecuteScalar(con, System.Data.CommandType.Text, sqlQuery
                 , new MySqlParameter("@RuleCode", id.Trim())
                , new MySqlParameter("@LeaveName", description.Trim())
                );
            if (isCommissionExists != null || !Convert.IsDBNull(isCommissionExists))
            {
                return isCommissionExists.ToString();
            }
        }

        return "0";
    }

    [WebMethod(true)]
    public List<string> getcompanyassets(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                cmd.CommandText = "SELECT concat(Name,'|',CODE) Result FROM hr_companyassets " +
                "WHERE Name LIKE '" + prefixText + "%' OR CODE LIKE '" + prefixText + "%' limit " + count + "";
                //cmd.Parameters.AddWithValue("@SearchText", prefixText);
                cmd.Connection = con;

                List<string> banks = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        banks.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return banks;
            }
        }
    }
    [WebMethod(enableSession: true)]
    public List<string> GetBranch(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {

            using (MySqlCommand cmd = new MySqlCommand())
            {
                cmd.CommandText = "SELECT concat(Description ,'|',branchid) Result FROM gl_bank_branches where bankid='" + StateHelper.BankID + "'" +
                "AND( Description LIKE '" + prefixText + "%' OR bankid LIKE '" + prefixText + "%') limit " + count + "";

                cmd.Connection = con;

                List<string> banks = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        banks.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return banks;
            }
        }
    }

    [WebMethod(enableSession: true)]
    public List<string> GetLocation(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {

            using (MySqlCommand cmd = new MySqlCommand())
            {

                cmd.CommandText = "SELECT concat(DESCR,'|',LOC_CODE)  Result FROM gl_location" +
                " WHERE  DESCR LIKE '" + prefixText + "%' OR LOC_CODE LIKE '" + prefixText + "%' limit " + count + "";

                cmd.Connection = con;
                List<string> banks = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        banks.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return banks;
            }
        }
    }
    [WebMethod(enableSession: true)]
    public List<string> Getcity(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {

            using (MySqlCommand cmd = new MySqlCommand())
            {

                cmd.CommandText = "SELECT concat(fullname,'|',CODE)  Result FROM hr_city" +
                " WHERE  fullname LIKE '" + prefixText + "%' OR CODE LIKE '" + prefixText + "%' limit " + count + "";

                cmd.Connection = con;
                List<string> banks = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        banks.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return banks;
            }
        }
    }
    [WebMethod(enableSession: true)]
    public List<string> Getcityuserwise(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {

            using (MySqlCommand cmd = new MySqlCommand())
            {

                cmd.CommandText = "SELECT concat(fullname,'|',CODE)  Result FROM hr_city c INNER JOIN lcs_user_location lul ON c.Code=lul.city_code" +
                " WHERE lul.userid='" + StateHelper.userid + "' AND  (fullname LIKE '" + prefixText + "%' OR CODE LIKE '" + prefixText + "%') limit " + count + "";

                cmd.Connection = con;
                List<string> banks = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        banks.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return banks;
            }
        }
    }

    [WebMethod(true)]
    public List<string> get_Nature_of_account(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                cmd.CommandText = "SELECT concat(description,' | ',GLNATURE_OF_A_C) Result FROM gl_chart_of_acc " +
                "WHERE (description LIKE '" + prefixText + "%' OR GLNATURE_OF_A_C LIKE '" + prefixText + "%') and GLBROAD_CATEGORY = '00' limit " + count + "";
                //cmd.Parameters.AddWithValue("@SearchText", prefixText);
                cmd.Connection = con;

                List<string> banks = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        banks.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return banks;
            }
        }
    }
    [WebMethod(true)]
    public List<string> get_broad_category(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                cmd.CommandText = "SELECT concat(description,' | ',GLBROAD_CATEGORY) Result FROM gl_chart_of_acc " +
                "WHERE (description LIKE '" + prefixText + "%' OR GLBROAD_CATEGORY LIKE '" + prefixText + "%') AND GLBROAD_CATEGORY <> '00' AND GLCONTROL_A_C = '00' AND GLSUB_CONTROL_A_C = '0000' and GLNATURE_OF_A_C = '" + StateHelper.COALVL1 + "' limit " + count + "";
                //cmd.Parameters.AddWithValue("@SearchText", prefixText);
                cmd.Connection = con;

                List<string> banks = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        banks.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return banks;
            }
        }
    }
    [WebMethod(true)]
    public List<string> get_control_account(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                cmd.CommandText = "SELECT concat(description,' | ',GLCONTROL_A_C) Result FROM gl_chart_of_acc " +
                "WHERE (description LIKE '" + prefixText + "%' OR GLCONTROL_A_C LIKE '" + prefixText + "%') AND GLCONTROL_A_C <> '00' AND GLSUB_CONTROL_A_C = '0000' and GLNATURE_OF_A_C = '" + StateHelper.COALVL1 + "' and GLBROAD_CATEGORY ='" + StateHelper.COALVL2 + "'  limit " + count + "";
                //cmd.Parameters.AddWithValue("@SearchText", prefixText);
                cmd.Connection = con;

                List<string> banks = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        banks.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return banks;
            }
        }
    }
    [WebMethod(true)]
    public List<string> get_subcontrol_account(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                cmd.CommandText = "SELECT concat(description,' | ',GLSUB_CONTROL_A_C) Result FROM gl_chart_of_acc " +
                "WHERE (description LIKE '" + prefixText + "%' OR GLSUB_CONTROL_A_C LIKE '" + prefixText + "%') AND GLSUB_CONTROL_A_C <> '0000' AND GLSUBSIDARY_A_C = '00000' and GLNATURE_OF_A_C = '" + StateHelper.COALVL1 + "' and GLBROAD_CATEGORY='" + StateHelper.COALVL2 + "' and GLCONTROL_A_C='" + StateHelper.COALVL3 + "' limit " + count + "";
                //cmd.Parameters.AddWithValue("@SearchText", prefixText);
                cmd.Connection = con;

                List<string> banks = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        banks.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return banks;
            }
        }
    }
    [WebMethod()]
    public List<string> GetGlCode(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                cmd.CommandText = "select concat(description,'|',glcode) result from  gl_chart_of_acc " +
                "WHERE (description LIKE '" + prefixText + "%' OR glcode LIKE '" + prefixText + "%') and HasChild(glCode)=0 and FindLevel(GLcode)>1 limit " + count + "";
                //cmd.Parameters.AddWithValue("@SearchText", prefixText);
                cmd.Connection = con;

                List<string> glCodes = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        glCodes.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return glCodes;
            }
        }
    }
    [WebMethod(true)]
    public List<string> GetCostCenterRegions(string prefixText, int count)
    {

        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                cmd.CommandText = @"select concat(CCREGION,'|',Description) Result from gl_cost_center
where CCSUB_LOCATION='00' and (CCREGION like '" + prefixText + "%' OR Description like '" + prefixText + "%') limit " + count;

                cmd.Connection = con;

                List<string> RegionsList = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        RegionsList.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return RegionsList;
            }
        }
    }
    //    select concat( CCSUB_LOCATION,'|',Description) Result  from gl_cost_center
    //where CCSUBSIDARY='00000' and CCSUB_LOCATION and  (CCREGION like '"+prefixText+"%' OR  Description like '" + prefixText + "%') limit " + count)

    [WebMethod(true)]
    public List<string> GetCostCenterSubLocations(string prefixText, int count)
    {

        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                cmd.CommandText = @"select concat(CCSUB_LOCATION,'|',Description) Result from gl_cost_center
where  CCSUB_LOCATION <>'00' and CCSUBSIDARY='00000' and CCREGION='" + StateHelper.CostCenterRegionID + "'and (CCSUB_LOCATION like '" + prefixText + "%' OR Description like '" + prefixText + "%') limit " + count; ;

                cmd.Connection = con;

                List<string> subRegions = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        subRegions.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return subRegions;
            }
        }
    }

    [WebMethod(true)]
    public List<string> GetCostCenterCode(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                cmd.CommandText = "select concat(description,'|',Code) Result from gl_cost_center" +
                " WHERE CCSUBSIDARY<>'00000' and (description LIKE '" + prefixText + "%' OR Code LIKE '" + prefixText + "%') limit " + count + "";
                //cmd.Parameters.AddWithValue("@SearchText", prefixText);
                cmd.Connection = con;

                List<string> costCenterCodes = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        costCenterCodes.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return costCenterCodes;
            }
        }
    }
    [WebMethod(true)]
    public List<string> Getcoabankaccounts(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                cmd.CommandText = "select concat(description,'|',GLcode) Result from gl_chart_of_acc" +
                " where GLNATURE_OF_A_C='1' and GLBROAD_CATEGORY='01' and GLCONTROL_A_C='01'and GLSUBSIDARY_A_C<>'00000' and (description LIKE '" + prefixText + "%' OR GLcode LIKE '" + prefixText + "%') limit " + count + "";
                //cmd.Parameters.AddWithValue("@SearchText", prefixText);
                cmd.Connection = con;

                List<string> bankaccounts = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        bankaccounts.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return bankaccounts;
            }
        }
    }
    [WebMethod(true)]
    public List<string> GetUsers(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                cmd.CommandText = "select concat(username,'|',userid) Result from lcs_users" +
                " where active=1 and user_role<> (select RoleID from lcs_users_roles where Description='Administrator') and ( username  LIKE '" + prefixText + "%' OR userid LIKE '" + prefixText + "%') limit " + count + "";

                cmd.Connection = con;

                List<string> usersList = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        usersList.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return usersList;
            }
        }
    }

    [WebMethod(true)]
    public List<string> GetFixedAssets(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {

                cmd.CommandText = "select concat(Description,'|',GLcode) Result from gl_chart_of_acc" +
                " where GLNATURE_OF_A_C = '1'        AND GLBROAD_CATEGORY = '02'        AND HASCHILD(glCode) = 0 and ( GLcode LIKE '" + prefixText + "%' OR Description LIKE '" + prefixText + "%') limit " + count + "";

                cmd.Connection = con;

                List<string> usersList = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        usersList.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return usersList;
            }
        }
    }

    [WebMethod(true)]
    public List<string> GetDepartments(string prefixText, int count, string contextKey)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {

                // cmd.CommandText = "select concat(FullName,'|',Code) Result from hr_department" +
                // " where city_id in (" + StateHelper.usercities + ") AND (Code LIKE '" + prefixText + "%' OR FullName LIKE '" + prefixText + "%') limit " + count + "";
                if (contextKey == null)
                {
                    cmd.CommandText = "SELECT CONCAT(c.shortname,'-',d.FullName,'|',d.Code) Result FROM hr_department d INNER JOIN hr_city c ON d.city_id=c.code" +
                                   " where d.city_id in (" + StateHelper.usercities + ") AND (d.Code LIKE '" + prefixText + "%' OR d.FullName LIKE '" + prefixText + "%') limit " + count + "";
                }
                else
                {
                    cmd.CommandText = "SELECT CONCAT(c.shortname,'-',d.FullName,'|',d.Code) Result FROM hr_department d INNER JOIN hr_city c ON d.city_id=c.code" +
                                   " where d.city_id in (select P_CITY_CODE from hr_employeepersonaldetail where EMP_NO = '" + contextKey + "') AND (d.Code LIKE '" + prefixText + "%' OR d.FullName LIKE '" + prefixText + "%') limit " + count + "";
                }
                cmd.Connection = con;

                List<string> usersList = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        usersList.Add(sdr["Result"].ToString());
                    }
                }

                return usersList;
            }
        }
    }


    [WebMethod(true)]
    public List<string> GetFuelTypes(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {

                cmd.CommandText = "select concat(Type,'|',Code) Result from hr_fuelType" +
                " where Code LIKE '" + prefixText + "%' OR Type LIKE '" + prefixText + "%' limit " + count + "";

                cmd.Connection = con;
                List<string> fuleTypeList = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        fuleTypeList.Add(sdr["Result"].ToString());
                    }
                }
                return fuleTypeList;
            }
        }
    }

    [WebMethod(true)]
    public List<string> GetAllowDeductions(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {

                cmd.CommandText = "select concat(FullName,'|',Code) Result from hr_allow_ded_details" +
                " where EmpWise_Flag='NIL' AND (Code LIKE '" + prefixText + "%' OR FullName LIKE '" + prefixText + "%') limit " + count + "";

                cmd.Connection = con;
                List<string> allowDeducation = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        allowDeducation.Add(sdr["Result"].ToString());
                    }
                }
                return allowDeducation;
            }
        }
    }
    [WebMethod(true)]
    public List<string> GetJobs(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {

                cmd.CommandText = "select concat(FullName,'|',Code) Result from hr_jobs" +
                " where Code LIKE '" + prefixText + "%' OR FullName LIKE '" + prefixText + "%' limit " + count + "";

                cmd.Connection = con;
                List<string> jobsList = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        jobsList.Add(sdr["Result"].ToString());
                    }
                }
                return jobsList;
            }
        }
    }


    [WebMethod(true)]
    public List<string> GetLoans(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {

                cmd.CommandText = "select concat(FullName,'|',Code) Result from hr_loantypes" +
                " where Code LIKE '" + prefixText + "%' OR FullName LIKE '" + prefixText + "%' limit " + count + "";

                cmd.Connection = con;
                List<string> loansList = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        loansList.Add(sdr["Result"].ToString());
                    }
                }
                return loansList;
            }
        }
    }


    [WebMethod(true)]
    public List<string> GetAllRoutes(string prefixText, int count, string contextKey)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {

                cmd.CommandText = "select concat(Description,'|',RouteCode) Result from hr_routecodes_hdr INNER JOIN lcs_user_location lul ON lul.city_code=hr_routecodes_hdr.CityCode " +
                " where lul.userid='" + StateHelper.userid + "' AND citycode = '" + contextKey + "' AND (RouteCode LIKE '" + prefixText + "%' OR Description LIKE '" + prefixText + "%') limit " + count + "";

                cmd.Connection = con;
                List<string> routesList = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        routesList.Add(sdr["Result"].ToString());
                    }
                }
                return routesList;
            }
        }
    }
    [WebMethod(true)]
    public List<string> GetRoutesByEmpno(string prefixText, int count, string contextKey)
    {
        // This fuction get all routes link with selected employee city wise By Faheem Qamar
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {

                cmd.CommandText = "select concat(Description,'|',RouteCode) Result from hr_routecodes_hdr r INNER JOIN hr_employeepersonaldetail he ON r.CityCode=he.P_CITY_CODE " +
                " WHERE he.EMP_NO='" + contextKey + "' AND (RouteCode LIKE '" + prefixText + "%' OR Description LIKE '" + prefixText + "%') limit " + count + "";

                cmd.Connection = con;
                List<string> routesList = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        routesList.Add(sdr["Result"].ToString());
                    }
                }
                return routesList;
            }
        }
    }

    /* 
     * WebServices For Existence Checking     
     */

    [WebMethod(true)]
    public List<string> GetCommissions(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {

                cmd.CommandText = "select concat(FullName,'|',Code) Result from hr_commtypes" +
                " where Code LIKE '" + prefixText + "%' OR FullName LIKE '" + prefixText + "%' limit " + count + "";

                cmd.Connection = con;
                List<string> routesList = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        routesList.Add(sdr["Result"].ToString());
                    }
                }
                return routesList;
            }
        }
    }
    [WebMethod(true)]
    public List<string> GetLoanRequestsApproved(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {

                cmd.CommandText = "SELECT CONCAT(empDet.Name,'|',hr.LR_No) Result FROM hr_employeeloanrequest hr INNER JOIN `hr_employeepersonaldetail` empDet ON hr.`Emp_No`=empDet.`EMP_NO`  INNER JOIN lcs_user_location lul ON lul.city_code= empDet.P_CITY_CODE " +
                " WHERE hr.Status='A' AND  lul.userid='" + StateHelper.userid + "' and hr.LR_No not in (select dis.LR_No from hr_employeeloandisbursed dis) and  ( hr.LR_No LIKE '" + prefixText + "%' OR empDet.Name LIKE '" + prefixText + "%') limit " + count + "";

                cmd.Connection = con;
                List<string> loanRequestApproved = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        loanRequestApproved.Add(sdr["Result"].ToString());
                    }
                }
                return loanRequestApproved;
            }
        }
    }
    [WebMethod(true)]
    public List<string> GetLoanDisbursed(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {

                cmd.CommandText = "SELECT  CONCAT(empDet.Name, '|', hr.`LD_No`) Result FROM  `hr_employeeloandisbursed` hr   INNER JOIN `hr_employeepersonaldetail` empDet     ON hr.`Emp_No` = empDet.`EMP_NO` INNER JOIN lcs_user_location lul ON lul.city_code= empDet.P_CITY_CODE " +
                " WHERE lul.userid='" + StateHelper.userid + "' AND hr.DisbursedAmount> (select ifnull(sum(DeductionAmount),0) from hr_employeeloandeduction where LD_No=hr.LD_No) and( hr.LD_No LIKE '" + prefixText + "%' OR empDet.Name LIKE '" + prefixText + "%' ) limit " + count + "";

                cmd.Connection = con;
                List<string> loanDisbursed = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        loanDisbursed.Add(sdr["Result"].ToString());
                    }
                }
                return loanDisbursed;
            }
        }
    }


    [WebMethod(true)]
    public List<string> GetLeaveTypes(string prefixText, int count)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {

                cmd.CommandText = "select concat(FullName,'|',Code) Result from hr_leavestructure" +
                " where Code LIKE '" + prefixText + "%' OR FullName LIKE '" + prefixText + "%' limit " + count + "";

                cmd.Connection = con;
                List<string> leaveTypes = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        leaveTypes.Add(sdr["Result"].ToString());
                    }
                }
                return leaveTypes;
            }
        }
    }

    //Below Method Added By MQasimBajwa
    [WebMethod(true)]
    public List<string> GetLeaveTypes(string prefixText, int count, string contextKey)
    {
        using (var con = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                //GetGender By EmpNo 
                if (contextKey != null && contextKey != string.Empty && contextKey != "")
                {
                    if (GetEmployeeGender(contextKey) == 1)
                    {
                        cmd.CommandText = @"SELECT CONCAT(FullName,'|',CODE) Result FROM hr_leavestructure
                                            WHERE (CODE LIKE '" + prefixText + "%' OR FullName LIKE '" + prefixText + "%') " +
                                            "AND CODE NOT IN ('004','009') LIMIT " + count + "";
                    }
                    else
                    {
                        cmd.CommandText = "select concat(FullName,'|',Code) Result from hr_leavestructure" +
                        " where (Code LIKE '" + prefixText + "%' OR FullName LIKE '" + prefixText + "%') AND CODE NOT IN ('003') limit " + count + "";
                    }
                }
                else
                {
                    cmd.CommandText = "select concat(FullName,'|',Code) Result from hr_leavestructure" +
                    " where Code LIKE '" + prefixText + "%' OR FullName LIKE '" + prefixText + "%' limit " + count + "";
                }




                cmd.Connection = con;
                List<string> leaveTypes = new List<string>();
                using (MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        leaveTypes.Add(sdr["Result"].ToString());
                    }
                }
                return leaveTypes;
            }
        }
    }

    //Below Method Added By MQasimBajwa
    [WebMethod(true)]
    public int GetEmployeeGender(string Emp_No)
    {
        string sqlQuery = @"SELECT 
                            CASE WHEN e.Gender = 'F' THEN 0 ELSE 1 END AS Gender
                             FROM hr_employeepersonaldetail e WHERE e.Emp_No = @EMP_NO;";
        using (var con = DAL.GetConnection())
        {
            var EmployeeGender = DAL.ExecuteScalar(con, System.Data.CommandType.Text, sqlQuery
                 , new MySqlParameter("@EMP_NO", Emp_No.Trim())
                );
            if (EmployeeGender != null || !Convert.IsDBNull(EmployeeGender))
            {
                return int.Parse(EmployeeGender.ToString());
            }
        }

        return 0;
    }

    [WebMethod(true)]
    public bool IsDualJobEmpNIC(string nicNo)
    {
        string sqlQuery = @"SELECT COUNT(p.`NIC_NO`) nicCount FROM `hr_employeepersonaldetail` p
                     WHERE p.NIC_NO = @NIC_NO  AND p.`LEFT_DATE` IS NULL AND p.`EMP_STATUS` = 'A';";
        using (var con = DAL.GetConnection())
        {
            var nic_No = DAL.ExecuteScalar(con, System.Data.CommandType.Text, sqlQuery
                 , new MySqlParameter("@NIC_NO", nicNo.Trim())

                );
            if (nic_No != null || !Convert.IsDBNull(nic_No))
            {
                return Convert.ToInt32(nic_No) > 1 ? true : false;
            }
        }

        return false;
    }

    [WebMethod(true)]
    public string GetEmpNIC(string empNo)
    {
        string sqlQuery = @"SELECT `NIC_NO` FROM `hr_employeepersonaldetail` WHERE EMp_no = @EMP_NO;";
        using (var con = DAL.GetConnection())
        {
            var nicNo = DAL.ExecuteScalar(con, System.Data.CommandType.Text, sqlQuery
                 , new MySqlParameter("@EMP_NO", empNo.Trim())

                );
            if (nicNo != null || !Convert.IsDBNull(nicNo))
            {
                return nicNo.ToString();
            }
        }

        return "0";
    }

    /* ******************************************************************************************************************************
     ******************************************* WebServices For Existence Checking ******************************************    
     *******************************************************************************************************************************/

    [WebMethod(true)]
    public string EmployeeExists(string description, string id)
    {
        string sqlQuery = @"select if(exists(select 1 from hr_employeepersonaldetail where EMP_STATUS <> 'I' AND EMP_NO=@EMP_NO and NAME=@NAME limit 1),1,0);";
        using (var con = DAL.GetConnection())
        {
            var isEmployeeExists = DAL.ExecuteScalar(con, System.Data.CommandType.Text, sqlQuery
                 , new MySqlParameter("@EMP_NO", id.Trim())
                , new MySqlParameter("@NAME", description.Trim())
                );
            if (isEmployeeExists != null || !Convert.IsDBNull(isEmployeeExists))
            {
                return isEmployeeExists.ToString();
            }
        }

        return "0";
    }
    [WebMethod(true)]
    //**** check exist active or inactive both for salary track and salary view
    public string EmployeeExistsInactive(string description, string id)
    {
        string sqlQuery = @"select if(exists(select 1 from hr_employeepersonaldetail where EMP_NO=@EMP_NO and NAME=@NAME limit 1),1,0);";
        using (var con = DAL.GetConnection())
        {
            var isEmployeeExists = DAL.ExecuteScalar(con, System.Data.CommandType.Text, sqlQuery
                 , new MySqlParameter("@EMP_NO", id.Trim())
                , new MySqlParameter("@NAME", description.Trim())
                );
            if (isEmployeeExists != null || !Convert.IsDBNull(isEmployeeExists))
            {
                return isEmployeeExists.ToString();
            }
        }

        return "0";
    }


    [WebMethod(true)]
    public List<string> getemployeecitywiseactiveandleft(string prefixText, int count)
    {
        var results = new List<string>();

        using (var con = DAL.GetConnection())
        using (var cmd = new MySqlCommand())
        {
            // Query: includes both current & left employees
            // Adds "(Left)" to name if EMP_STATUS = 'I'
            cmd.CommandText = @"
            SELECT 
                CONCAT(
                    dept.ShortName, '~',
                    e.Name,
                    CASE WHEN e.EMP_STATUS = 'I' THEN ' (Left)' ELSE '' END,
                    '|',
                    e.emp_no
                ) AS Result
            FROM hr_employeepersonaldetail e
            INNER JOIN hr_employeedepartmentdetails deptDet ON e.EMP_NO = deptDet.Emp_No
            INNER JOIN hr_subdepartment dept ON deptDet.DeptCode = dept.SDID
            WHERE e.P_CITY_CODE IN (" + StateHelper.usercities + @")
              AND (e.Name LIKE @SearchText OR e.emp_no LIKE @SearchText)
            ORDER BY e.Name
            LIMIT @Count;";

            cmd.Connection = con;
            cmd.Parameters.AddWithValue("@SearchText", prefixText + "%");
            cmd.Parameters.AddWithValue("@Count", count);

            using (MySqlDataReader sdr = cmd.ExecuteReader())
            {
                while (sdr.Read())
                {
                    results.Add(sdr["Result"].ToString());
                }
            }
        }

        return results;
    }






    [WebMethod(true)]
    public string EmployeeBasicAndNetSalary(string description, string id, string date)
    {
        DateTime curdate = DateTime.Parse(date);
        curdate = new DateTime(curdate.Year, curdate.Month, DateTime.DaysInMonth(curdate.Year, curdate.Month));
        decimal cursalary = 0; ;
        decimal netsalary = 0; ;
        string sqlQuery = @"select if(exists(select 1 from hr_employeepersonaldetail where EMP_STATUS <> 'I' AND EMP_NO=@EMP_NO and NAME=@NAME limit 1),1,0);";
        using (var con = DAL.GetConnection())
        {
            var isEmployeeExists = DAL.ExecuteScalar(con, System.Data.CommandType.Text, sqlQuery
                 , new MySqlParameter("@EMP_NO", id.Trim())
                , new MySqlParameter("@NAME", description.Trim())
                );
            if (isEmployeeExists != null || !Convert.IsDBNull(isEmployeeExists))
            {
                decimal test;
                cursalary = LCS.GetCurrentSalary(con, id.Trim(), curdate, out test);
                //var salary = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT SalaryAmount, EffectiveFrom, IncrementAmount FROM hr_employeesalarydetails where emp_no = '" + id + "'   ORDER BY CODE DESC LIMIT 1");
                //if (salary != null)
                //{
                //    if (salary.Rows.Count > 0)
                //    {
                //        if (Convert.ToDateTime(salary.Rows[0][1]) > StateHelper.workingdate)
                //        {
                //            cursalary = decimal.Parse(salary.Rows[0][0].ToString());
                //        }
                //        else
                //        {
                //            cursalary = decimal.Parse(salary.Rows[0][2].ToString());
                //        }
                //    }
                //}

                // var salary = DAL.ExecuteDataTable(con, CommandType.Text, " SELECT `GetGrossSalary`('" + id + "') AS result;");// SELECT hsh.NetPay result FROM hr_salaryprocessed_hdr hsh WHERE hsh.Emp_No='" + id + "' ORDER BY hsh.SalaryYear desc,hsh.SalaryMonth DESC LIMIT 1");
                var salary = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT `TotalFixedGross`('" + id + "') AS result;");
                if (salary != null)
                {
                    if (salary.Rows.Count > 0)
                    {
                        netsalary = decimal.Parse(salary.Rows[0][0].ToString());
                    }
                }
                return cursalary + "~" + netsalary;
            }
        }

        return "0";
    }

    [WebMethod(true)]
    public string DepartmentExists(string description, string id)
    {
        string sqlQuery = @"select if(exists(select 1 from hr_subdepartment where sdid=@Code and FullName=@FullName limit 1),1,0);";
        using (var con = DAL.GetConnection())
        {
            var isEmployeeExists = DAL.ExecuteScalar(con, System.Data.CommandType.Text, sqlQuery
                 , new MySqlParameter("@Code", id.Trim())
                , new MySqlParameter("@FullName", description.Trim())
                );
            if (isEmployeeExists != null || !Convert.IsDBNull(isEmployeeExists))
            {
                return isEmployeeExists.ToString();
            }
        }

        return "0";
    }

    [WebMethod(true)]
    public string DepartmentExistsWithPrefix(string description, string id)
    {
        using (var con = DAL.GetConnection())
        {



            string sqlQuery = @"select if(exists(
SELECT 1
  FROM `hr_subdepartment` d 
  where 
  CONCAT(d.FullName)=@depName AND d.Code=@depCode limit 1),1,0);";


            var isDepartmentExists = DAL.ExecuteScalar(con, System.Data.CommandType.Text, sqlQuery
                 , new MySqlParameter("@depCode", id.Trim())
                , new MySqlParameter("@depName", description.Trim())
                );
            if (isDepartmentExists != null || !Convert.IsDBNull(isDepartmentExists))
            {
                return isDepartmentExists.ToString();
            }




        }
        return "0";
    }

    [WebMethod(true)]
    public string FuelTypeExists(string description, string id)
    {
        string sqlQuery = @"select if(exists(select 1 from hr_fueltype where Code=@Code and Type=@Type limit 1),1,0);";
        using (var con = DAL.GetConnection())
        {
            var isFuelTypeExists = DAL.ExecuteScalar(con, System.Data.CommandType.Text, sqlQuery
                 , new MySqlParameter("@Code", id.Trim())
                , new MySqlParameter("@Type", description.Trim())
                );
            if (isFuelTypeExists != null || !Convert.IsDBNull(isFuelTypeExists))
            {
                return isFuelTypeExists.ToString();
            }
        }

        return "0";
    }
    [WebMethod(true)]
    public string AdExists(string description, string id)
    {
        string sqlQuery = @"select if(exists(select 1 from hr_allow_ded_details where Code=@Code and FullName=@FullName limit 1),1,0);";
        using (var con = DAL.GetConnection())
        {
            var isAllownceDeduction = DAL.ExecuteScalar(con, System.Data.CommandType.Text, sqlQuery
                 , new MySqlParameter("@Code", id.Trim())
                , new MySqlParameter("@FullName", description.Trim())
                );
            if (isAllownceDeduction != null || !Convert.IsDBNull(isAllownceDeduction))
            {
                return isAllownceDeduction.ToString();
            }
        }

        return "0";
    }

    [WebMethod(true)]
    public string JobExists(string description, string id)
    {
        string sqlQuery = @"select if(exists(select 1 from hr_jobs where Code=@Code and FullName=@FullName limit 1),1,0);";
        using (var con = DAL.GetConnection())
        {
            var isJobExists = DAL.ExecuteScalar(con, System.Data.CommandType.Text, sqlQuery
                 , new MySqlParameter("@Code", id.Trim())
                , new MySqlParameter("@FullName", description.Trim())
                );
            if (isJobExists != null || !Convert.IsDBNull(isJobExists))
            {
                return isJobExists.ToString();
            }
        }

        return "0";
    }


    [WebMethod(true)]
    public string LoanExists(string description, string id)
    {
        string sqlQuery = @"select if(exists(select 1 from hr_loantypes where Code=@Code and FullName=@FullName limit 1),1,0);";
        using (var con = DAL.GetConnection())
        {
            var isLoanExists = DAL.ExecuteScalar(con, System.Data.CommandType.Text, sqlQuery
                 , new MySqlParameter("@Code", id.Trim())
                , new MySqlParameter("@FullName", description.Trim())
                );
            if (isLoanExists != null || !Convert.IsDBNull(isLoanExists))
            {
                return isLoanExists.ToString();
            }
        }

        return "0";
    }


    [WebMethod(true)]
    public string RouteExists(string description, string id)
    {
        string sqlQuery = @"select if(exists(select 1 from hr_routecodes_hdr where RouteCode=@RouteCode and Description=@Description limit 1),1,0);";
        using (var con = DAL.GetConnection())
        {
            var isRouteExists = DAL.ExecuteScalar(con, System.Data.CommandType.Text, sqlQuery
                 , new MySqlParameter("@RouteCode", id.Trim())
                , new MySqlParameter("@Description", description.Trim())
                );
            if (isRouteExists != null || !Convert.IsDBNull(isRouteExists))
            {
                return isRouteExists.ToString();
            }
        }

        return "0";
    }

    [WebMethod(true)]
    public string CommissinExists(string description, string id)
    {
        string sqlQuery = @"select if(exists(select 1 from hr_commtypes where Code=@Code and FullName=@FullName limit 1),1,0);";
        using (var con = DAL.GetConnection())
        {
            var isCommissionExists = DAL.ExecuteScalar(con, System.Data.CommandType.Text, sqlQuery
                 , new MySqlParameter("@Code", id.Trim())
                , new MySqlParameter("@FullName", description.Trim())
                );
            if (isCommissionExists != null || !Convert.IsDBNull(isCommissionExists))
            {
                return isCommissionExists.ToString();
            }
        }

        return "0";
    }


    [WebMethod(true)]
    public string EmployeeLoanDisbursedExists(string description, string id)
    {
        string sqlQuery = @"SELECT IF(EXISTS(select 1 from hr_employeeloanrequest hr INNER JOIN hr_employeepersonaldetail empDet ON hr.Emp_No=empDet.Emp_No  WHERE hr.LR_No=@LR_No AND empDet.NAME=@Name LIMIT 1),1,0);";
        using (var con = DAL.GetConnection())
        {
            var isLoanDisbursedExists = DAL.ExecuteScalar(con, System.Data.CommandType.Text, sqlQuery
                 , new MySqlParameter("@LR_No", id.Trim())
                , new MySqlParameter("@NAME", description.Trim())
                );
            if (isLoanDisbursedExists != null || !Convert.IsDBNull(isLoanDisbursedExists))
            {
                return isLoanDisbursedExists.ToString();
            }
        }

        return "0";
    }
    [WebMethod(true)]
    public List<string> MenuSearch(string prefixText, int count)
    {
        string sqlQuery = @"SELECT  
  CONCAT(CONCAT((SELECT
      Description
    FROM lcs_menu
    WHERE MenuID = menDet.MenuID), '>>', (SELECT
      Description
    FROM lcs_submenu
    WHERE MenuID = menDet.MenuID
    AND SubMenuID = menDet.SubMenuID), '>>', menDet.Description),'|',
  CONCAT(menDet.MenuID, menDet.SubMenuID, menDet.SubMenuDetID))menu
FROM lcs_submenu_det menDet
  INNER JOIN lcs_roles_privileges privl
    ON menDet.MenuID = privl.MenuID
    AND menDet.SubMenuID = privl.SubMenuID
    AND menDet.SubmenudetID = privl.SubmenudetID
WHERE privl.RoleID=@RoleID AND privl.can_View=1 and menDet.active='1'
AND menDet.Description like '%{0}%' limit {1}
";
        if (StateHelper.userid == null)
        {
            HttpContext.Current.Response.Write("Invalid request");
            HttpContext.Current.Response.StatusCode = (int)HttpStatusCode.NotFound;
        }
        sqlQuery = string.Format(sqlQuery, prefixText, count);
        List<string> menuStrs = new List<string>();
        List<MySqlParameter> _params = new List<MySqlParameter>();
        _params.Add(new MySqlParameter("@RoleID", StateHelper.user_role));
        using (var _connection = DAL.GetConnection())
        {
            using (MySqlCommand cmd = new MySqlCommand())
            {
                cmd.CommandText = sqlQuery;
                cmd.Connection = _connection;
                cmd.Parameters.AddRange(_params.ToArray());
                MySqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    menuStrs.Add(sdr["menu"].ToString());
                }
                sdr.Close();
            }
        }
        return menuStrs;
    }
    [WebMethod(true)]
    public string LeaveCodeExists(string description, string id)
    {
        string sqlQuery = @"select if(exists(select 1 from hr_leavestructure where Code=@Code and FullName=@FullName limit 1),1,0);";
        using (var con = DAL.GetConnection())
        {
            var isCommissionExists = DAL.ExecuteScalar(con, System.Data.CommandType.Text, sqlQuery
                 , new MySqlParameter("@Code", id.Trim())
                , new MySqlParameter("@FullName", description.Trim())
                );
            if (isCommissionExists != null || !Convert.IsDBNull(isCommissionExists))
            {
                return isCommissionExists.ToString();
            }
        }

        return "0";
    }

    [WebMethod(true)]
    public AutoCompleteBoxData GetCompanyNames(RadAutoCompleteContext context)
    {
        //Accesses the additional data sent from the client.
        string clientData = context["ClientData"].ToString();

        //string sql = "SELECT  * from Customers WHERE CompanyName LIKE '" + context.Text + "%'";

        string sql = @"SELECT NAME,e.emp_no FROM hr_employeepersonaldetail e where e.P_CITY_CODE IN (" + StateHelper.usercities + ")" +
                "AND (e.Name LIKE '" + context.Text + "%' OR e.emp_no LIKE '" + context.Text + "%') limit 10";


        using (var con = DAL.GetConnection())
        {


            var dataReader = DAL.ExecuteReader(con, CommandType.Text, sql);


            List<AutoCompleteBoxItemData> result = new List<AutoCompleteBoxItemData>();
            AutoCompleteBoxData dropDownData = new AutoCompleteBoxData();

            result = new List<AutoCompleteBoxItemData>();

            while (dataReader.Read())
            {
                AutoCompleteBoxItemData itemData = new AutoCompleteBoxItemData();
                itemData.Text = dataReader["NAME"].ToString();
                itemData.Value = dataReader["emp_no"].ToString();

                result.Add(itemData);
            }



            dropDownData.Items = result.ToArray();
            return dropDownData;
        }
    }

    [WebMethod(true)]
    public int IsOnProbation(string empcode, int year)
    {
        int isprob = 0;
        using (var _connection = DAL.GetConnection())
        {
            string query = @"select IsActive from TotalLeaves where Emp_no ='" + empcode + "' and Year = " + year;
            isprob = Convert.ToInt32(DAL.ExecuteScalar(DAL.GetConnection(), CommandType.Text, query));
        }

        return isprob;
    }
    [WebMethod(true)]
    public CascadingDropDownNameValue[] CDDgetCities(string knownCategoryValues, string category)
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
    [WebMethod(true)]
    public CascadingDropDownNameValue[] CDDgetDepartments(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _departmentsList = new List<CascadingDropDownNameValue>();
        string sqlQuery = @"SELECT d.SDID,UPPER(d.fullname) DeptName FROM `hr_subdepartment` d order by d.fullname";
        var cityCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery);
            while (reader.Read())
            {
                _departmentsList.Add(new CascadingDropDownNameValue(reader["DeptName"].ToString(), reader["SDID"].ToString()));

            }
        }


        return _departmentsList.ToArray();

    }

    /*Hierarchy*/

    [WebMethod(true)]
    public async Task<string> ReportedToEmployee(string id, int deptId, int subDeptID)
    {

        string sqlQuery1 = string.Format(@"SELECT e.Emp_no,e.Name AS EmpName,dh.email,dh.cell  FROM hr_employeepersonaldetail e
INNER JOIN lcs_hr.`hr_employeedepartmentdetails` ed ON e.`EMP_NO`=ed.`Emp_No` AND ed.`ToDate` IS NULL
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = ed.`DeptCode`
INNER JOIN lcs_hr.definehierarchy dh ON e.Emp_no = dh.`Emp_no`
WHERE e.`LEFT_DATE` IS NULL AND dh.ReportToEmpNo='{0}' ", id);
        if (deptId != 0)
        {

            sqlQuery1 += " AND sd.`ParentID` =  " + deptId + " ";
        }
        if (subDeptID != 0)
        {

            sqlQuery1 += " And sd.`SDID` =  " + subDeptID + " ";
        }


;


        string sqlQuery2 = string.Format(@"
                                SELECT e.`EMP_NO`,e.`NAME` AS EmpName,e.`EMAIL_ADD` AS email,e.`CELL_CONTACT_1` AS cell,j.`FullName` AS Designation
                                FROM lcs_hr.hr_employeepersonaldetail e
                                INNER JOIN lcs_hr.`hr_employeedepartmentdetails` ed ON e.`EMP_NO`=ed.`Emp_No` AND ed.`ToDate`  IS NULL
                                INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = ed.`DeptCode`
                                LEFT JOIN hr_employeejobdetails jd ON e.EMP_NO=jd.Emp_No AND jd.EffectiveTo IS NULL 
                                LEFT JOIN hr_jobs j ON jd.JobCode=j.Code 
                                WHERE 
                                e.`LEFT_DATE` IS NULL 
                                AND e.`EMP_NO`!='{0}'
                                AND e.`EMP_NO` NOT IN 
                                (SELECT h.`ReportToEmpNo` FROM lcs_hr.definehierarchy h WHERE h.`Emp_no`='{0}')
                                AND e.`EMP_NO` NOT IN 
                                (SELECT h.`ReportToEmpNo` FROM lcs_hr.definehierarchy h WHERE h.`Emp_no`IN  (SELECT h.ReportToEmpNo FROM
                                lcs_hr.definehierarchy h WHERE h.`Emp_no`='{0}')) ", id);
        if (deptId != 0)
        {

            sqlQuery2 += " AND sd.`ParentID` =  " + deptId + " ";
        }
        if (subDeptID != 0)
        {

            sqlQuery2 += " And sd.`SDID` =  " + subDeptID + " ";
        }




        using (MySqlConnection con = DAL.GetConnection())
        {
            var rs1 = await con.QueryAsync(sqlQuery1);
            rs1 = rs1.ToList().Select(x => new
            {
                EmpNo = x.Emp_no,
                Email = x.email,
                Cell = x.cell,
                empName = x.EmpName
            });

            var rs2 = await con.QueryAsync(sqlQuery2);
            rs2 = rs2.ToList().Select(x => new
            {
                EmpNo = x.EMP_NO,
                Email = x.email,
                Cell = x.cell,
                empName = x.EmpName,
                designation = x.Designation
            });
            await con.CloseAsync();
            var jsonStr = Newtonsoft.Json.JsonConvert.SerializeObject(new { obj1 = rs1, obj2 = rs2 });
            return jsonStr;
        }
    }



}
