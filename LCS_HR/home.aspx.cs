using System;
using System.Data;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;

public partial class _Default : System.Web.UI.Page
{
   public static string extrasChartData = string.Empty;
   public static string deductionChartData = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            if (new List<string> { "006", "002" }.Contains(StateHelper.user_role))
            {
                using (var conn = DAL.GetConnection())
                {

                    DataSet dsCharts = DAL.ExecuteDataset(conn, CommandType.Text, @"SELECT 
DATE_FORMAT(DATE(CONCAT(s.`SalaryYear`,'-',s.`SalaryMonth`,'-01')), '%b') AS MM
, SUM( (s.`extra_days_amt`+s.`extra_fuel_amt`+s.`extra_hours_amt`+s.`Extra_amount`)) AS Extras
 FROM `hr_salaryprocessed_hdr` s
WHERE
DATE(CONCAT(s.`SalaryYear`, '-', s.`SalaryMonth`, '-01')) < NOW() AND
DATE(CONCAT(s.`SalaryYear`, '-', s.`SalaryMonth`, '-01')) >
DATE_ADD(NOW(), INTERVAL - 7 MONTH)
GROUP BY MM ORDER BY MONTH(DATE(CONCAT(s.`SalaryYear`,'-',s.`SalaryMonth`,'-01'))) ASC;
SELECT 
DATE_FORMAT(DATE(CONCAT(s.`SalaryYear`,'-',s.`SalaryMonth`,'-01')), '%b') AS MM
, SUM( (s.`Total_Deduction`)) AS Deduction
 FROM `hr_salaryprocessed_hdr` s
WHERE
DATE(CONCAT(s.`SalaryYear`, '-', s.`SalaryMonth`, '-01')) < NOW() AND
DATE(CONCAT(s.`SalaryYear`, '-', s.`SalaryMonth`, '-01')) >
DATE_ADD(NOW(), INTERVAL - 7 MONTH)
GROUP BY MM ORDER BY MONTH(DATE(CONCAT(s.`SalaryYear`,'-',s.`SalaryMonth`,'-01'))) ASC;
");

                    dsCharts.Tables[0].TableName = "Extras";
                    dsCharts.Tables[1].TableName = "Deduction";
                    extrasChartData = DataTableToJSONWithJSONNet(dsCharts.Tables[0]);
                    deductionChartData = DataTableToJSONWithJSONNet(dsCharts.Tables[1]);
                }
                imgLeopard.Visible = false;
                divDashboard.Visible = true;
            }

            else
            {
                divDashboard.Visible = false;
                imgLeopard.Visible = true;
            }
            
        }        
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            
        }

    }
 
    public string fiscalrange()
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                var fiscalyear = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT DATE_FORMAT(date_start, '%e %b %Y') date_start, DATE_FORMAT(date_end, '%e %b %Y') date_end FROM lcs_company ").Rows;
                return fiscalyear[0][0].ToString() + " - " + fiscalyear[0][1].ToString();
            }
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }
    public string DataTableToJSONWithJSONNet(DataTable table)
    {
        string JSONString = string.Empty;
        JSONString = JsonConvert.SerializeObject(table);
        return JSONString;
    }
}