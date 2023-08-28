using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Flags for fetching Logs
/// </summary>
public enum LogsDataMode
{
    CityWise = 1,
    DepartmentWise = 2,
    EmployeeWise = 3
}