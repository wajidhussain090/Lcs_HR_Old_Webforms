using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ReportParams
/// </summary>
public class ReportParams
{
    public int ReportID { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public int ExtraTypeId { get; set; }
    public string ZoneID { get; set; }
    public string CityID { get; set; }
    public int DivisionID { get; set; }
    public int BUID { get; set; }
    public int DeptID { get; set; }
    public int SubDeptID { get; set; }
    public string fromDate { get; set; }
    public string ToDate { get; set; }
    public string empNO { get; set; }
    public string hidAdvanceSalaryCode { get; set; }
    public string EmpInfoMode { get; set; }
    public int EmpMode { get; set; }
    public int ViaProcedure { get; set; }
    public int ReportType { get; set; }
    public int PaymentMode { get; set; }
    public string RouteCode { get; set; }

    public int locationID { get; set; }

}