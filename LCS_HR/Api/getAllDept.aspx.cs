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

public partial class getAllDept : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            getAllDepartment();
        }
    }

    public async Task getAllDepartment()
    {
        DataTable dt = await getDept();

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

    public async Task<DataTable> getDept()
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                DataTable dt = getDeptall(con);
                return dt;
            }
        }
        catch (Exception ex)
        {
            // Log the exception
            throw;
        }
    }
    private string ConvertDataTableToJson(DataTable dt)
    {
        return JsonConvert.SerializeObject(dt, Formatting.Indented);
    }

    private static DataTable getDeptall(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT pd.PDID AS DeptId,pd.PDName AS DeptName,s.SDID AS SubDeptId,s.FullName AS SubDeptName FROM hr_parentdepartment pd
INNER JOIN hr_subdepartment s
ON s.ParentID = pd.PDID
WHERE s.FullName IN (
'Network Operations Control Room','Forwarding Operations','Fleet Operations - Line Haul','Workshop','Inquiry / Debriefing','Banking','Distribution','Talent Acquisition','Learning & Development','Software Development','Hardware & Equipment','Facility Management','Stationary','Stores','Vigilance','Costing','Special Projects','Contact Center','Brand & Creative','Communications','Key Accounts','Accounts','Administration','Audit','Line Haul','Claims','Customer Services','WareHouse&Distribution','Human Resource','Corporate','Information Technology','Giftwifts','Marketing','E-Com','Quality & Compliance','Operation','Retail','Procurement','Finance','International','Security','Transport/Fleet','Gateway/Airport Operations','Service Delivery','General Operations','E-Com Sales','Corporate Sales','Recovery','Billing','Taxation','Sports','Total Rewards','E-Com Customer Support','Commercial Office','Commercial Division','Executive Office','Corporate Legal','Printshop','MMS-Projects','Part Time Operations','Data Processing - General Operations','Giftwifts Operation','IH-Light Operations','General Heavy','Night Operations','Pickup & Collection - General Operations','FO - General Heavy','FO - General Operations','Operations Excellence','Banking Projects','E-Com General Operations','FO - Overland Operations','E-Com Operations','FO - E-Com Operations','Quality Assurance','Business Support','Overland Operations','Mail Management Solution','Fleet Operations - Transport','General Management','Complaint Resolution Desk','International Operation','Retail Admin'

);");
    }

    
}