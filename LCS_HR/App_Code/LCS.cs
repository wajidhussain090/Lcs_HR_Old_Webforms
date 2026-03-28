using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MySql.Data;
using MySql.Data.MySqlClient;
using System.Xml;
using System.Collections;
using System.Text;
using System.Security.Cryptography;
using System.IO;
using System.Web.Configuration;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Collections.Specialized;
using Excel.Core.OpenXmlFormat;
using ClosedXML.Excel;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using Dapper;
using System.Threading.Tasks;
 //using System.Net.Http;
using System.Net;
/// <summary>
/// Custom Helper Class for Custom CRUD operation and other tasks
/// </summary>
public static class LCS
{


    public  enum EExtraType
    {
        Day = 1,
        Hour = 2,
        Fuel = 3,
        Amount = 4,
        TeaAllowance = 5,
        CODPickupCommission = 7,
        ExtraDayAmount = 8,
        ExtraFuelAmount = 9,
        ExtraHoursAmount = 10,
        LoadingunloadingCharges = 11,
        WardrobeAllowance = 12,
        ConvenceCharges = 13,
        EntertainmentCharges = 14,
        ReatilCommission = 15,
        SaleCommission = 16,
        RecoveryCommission = 17,
        MiscellaneousAllowance = 18,
        TargetIncentive_CorporateSales=19,
       TargetIncentive_CorporateRec=20,
       TargetIncentive_Retailsales=6,
    }

    public static EmployeeType GetEmployeeType(string emp_no, MySqlConnection con)
    {

        try
        {
            var rs = con.QueryFirstOrDefault<EmployeeType>("SELECT p.`EMPLOYEE_TYPE` as EmpType,p.`IsFiler` FROM `hr_employeepersonaldetail` p WHERE p.`EMP_NO`=@emp", new { emp = emp_no });
            return rs;
        }
        catch (Exception ex)
        {

            throw;
        }

    }

    public static string Encrypt(string clearText)
    {
        string EncryptionKey = "LCSPK92KHI02115";
        byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
        using (Aes encryptor = Aes.Create())
        {
            Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
            encryptor.Key = pdb.GetBytes(32);
            encryptor.IV = pdb.GetBytes(16);
            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(clearBytes, 0, clearBytes.Length);
                    cs.Close();
                }
                clearText = Convert.ToBase64String(ms.ToArray());
            }
        }
        return clearText;
    }

    /// <summary>
    /// Decrypts Encrypted Text
    /// </summary>
    /// <param name="cipherText">Encrypted Text</param>
    /// <returns>Decrypted Text</returns>
    public static string Decrypt(string cipherText)
    {
        string EncryptionKey = "LCSPK92KHI02115";
        byte[] cipherBytes = Convert.FromBase64String(cipherText);
        using (Aes encryptor = Aes.Create())
        {
            Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
            encryptor.Key = pdb.GetBytes(32);
            encryptor.IV = pdb.GetBytes(16);
            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(cipherBytes, 0, cipherBytes.Length);
                    cs.Close();
                }
                cipherText = Encoding.Unicode.GetString(ms.ToArray());
            }
        }
        return cipherText;
    }
    /// <summary>
    /// Changes connection timeout .If it's not defined ,it'll be set to 180 seconds
    /// and if it fails again , it'll be set twice the old value
    /// </summary>
    /// 

    public static void BindFiscalYearDropDown(DropDownList ddl, int previousYears = 5)
    {
        var _years = Enumerable.Range(StateHelper.workingdate.Year - previousYears, previousYears + 1);
        //var _StartYear = Enumerable.Range(StateHelper.workingdate.Year - previousYears);
        string FiscalYearDatatable = "";
        foreach (var _sy in _years.ToList())
        {
            if (!string.IsNullOrEmpty(FiscalYearDatatable))
            {
                FiscalYearDatatable += "," + (_sy.ToString() + "-" + (_sy + 1).ToString()).ToString();
            }
            else
            {
                FiscalYearDatatable = (_sy.ToString() + "-" + (_sy + 1).ToString()).ToString();
            }

        }
        string[] _fiscalYear = FiscalYearDatatable.Split(',');
        ddl.DataSource = _fiscalYear;
        ddl.DataBind();
        string d = int.Parse(StateHelper.workingdate.Year.ToString()) - 1 + "-" + StateHelper.workingdate.Year.ToString();
        ddl.SelectedValue = d;
    }

    public static void ChangeConnectionTimeout()
    {

        var configueration = WebConfigurationManager.OpenWebConfiguration("~");
        int CommandTimeOut = Convert.ToInt32(ConfigurationManager.AppSettings["CommandTimeOut"] ?? "180");//180 seconds in case of null
        configueration.AppSettings.Settings.Remove("CommandTimeOut");
        configueration.AppSettings.Settings.Add("CommandTimeOut", (CommandTimeOut * 2).ToString());
        configueration.Save();

    }
    /// <summary>
    /// Will Return CommandTimeOut Value of SqlCommand Property from AppSetting Section of Web.config
    /// </summary>
    /// <returns>Command Timeout</returns>
    public static int GetCommandTimeout()
    {
        return Convert.ToInt32(ConfigurationManager.AppSettings["CommandTimeOut"] ?? "60");
    }

    public static decimal GetFuelAvrfPrice(MySqlConnection con, DateTime fromDate, DateTime toDate, int year, int month)
    {
        decimal totalPrice = 0;
        int[] daysInMonth = LCS.GetListOfDayss(toDate, fromDate);

        // Adjust month and year for days >= 26
        var adjustedMonth = month;
        var adjustedYear = year;

        if (daysInMonth.Any(d => d >= 26))
        {
            adjustedMonth = month - 1;
            if (adjustedMonth == 0)
            {
                adjustedMonth = 12;
                adjustedYear = year - 1;
            }
        }

        // Prepare a list of dates to check
        var datesToCheck = daysInMonth
            .Select(day => new DateTime(adjustedYear, adjustedMonth, day))
            .Select(date => date.ToString("yyyy-MM-dd"))
            .ToList();

        // Combine all dates into a single query using IN clause
        string dateConditions = string.Join(", ", datesToCheck.Select(d => $"'{d}'"));
        string fuelQuery = $@"
        SELECT DATE(`FromDate`) AS FromDate, 
               IF(`ToDate` IS NULL, '{toDate:yyyy-MM-dd}', DATE(`ToDate`)) AS ToDate,
               Price 
        FROM hr_fuelprices  
        WHERE (`FromDate` <= '{toDate:yyyy-MM-dd}' AND (`ToDate` >= '{fromDate:yyyy-MM-dd}' OR `ToDate` IS NULL))
          AND `TYPE` = '002'
        AND DATE(`FromDate`) IN ({dateConditions})
        ORDER BY CODE;";

        // Execute query with a timeout set to int.MaxValue
        using (var cmd = new MySqlCommand(fuelQuery, con))
        {
            cmd.CommandTimeout = int.MaxValue;
            using (var adapter = new MySqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    // Calculate total price
                    foreach (DataRow row in dt.Rows)
                    {
                        totalPrice += Convert.ToDecimal(row["Price"]);
                    }
                }
            }
        }

        // Calculate the average price
        decimal averagePrice = Math.Round(totalPrice / daysInMonth.Length, 2);
        return averagePrice;
    }

    public static decimal GetFuelAvrfPrice1(MySqlConnection con, DateTime fromDate, DateTime toDate, int year, int month)
    {
        decimal totalPrice = 0;
        int[] daysInMonth = LCS.GetListOfDayss(toDate, fromDate);

        // Adjust month and year for days >= 26
        var adjustedMonth = month;
        var adjustedYear = year;

        if (daysInMonth.Any(d => d >= 26))
        {
            adjustedMonth = month - 1;
            if (adjustedMonth == 0)
            {
                adjustedMonth = 12;
                adjustedYear = year - 1;
            }
        }

        // Prepare a list of dates to check
        var datesToCheck = daysInMonth
            .Select(day => new DateTime(adjustedYear, adjustedMonth, day))
            .Select(date => date.ToString("yyyy-MM-dd"))
            .ToList();

        // Combine all dates into a single query using IN clause
        string dateConditions = string.Join(", ", datesToCheck.Select(d => $"'{d}'"));
        string fuelQuery = $@"
        SELECT DATE(`FromDate`) AS FromDate, 
               IF(`ToDate` IS NULL, '{toDate:yyyy-MM-dd}', DATE(`ToDate`)) AS ToDate,
               Price 
        FROM hr_fuelprices  
        WHERE (`FromDate` <= '{toDate:yyyy-MM-dd}' AND (`ToDate` >= '{fromDate:yyyy-MM-dd}' OR `ToDate` IS NULL))
          AND `TYPE` = '002'
        AND DATE(`FromDate`) IN ({dateConditions})
        ORDER BY CODE;";

        // Execute query with a timeout set to int.MaxValue
        using (var cmd = new MySqlCommand(fuelQuery, con))
        {
            cmd.CommandTimeout = int.MaxValue;
            using (var adapter = new MySqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    // Calculate total price
                    foreach (DataRow row in dt.Rows)
                    {
                        totalPrice += Convert.ToDecimal(row["Price"]);
                    }
                }
            }
        }

        // Calculate the average price
        decimal averagePrice = Math.Round(totalPrice, 2);
        return averagePrice;
    }


    //public static decimal GetFuelAvrfPrice(MySqlConnection con, DateTime fromDate, DateTime ToDate, int year, int month)
    //{// By Uzair
    //    decimal price = 0;
    //    int[] _DaysInMonth;
    //    _DaysInMonth = LCS.GetListOfDayss(ToDate, fromDate);
    //    var tempMonth = month;
    //    var tempYear = year;
    //    string fuelQuery = "";
    //    for (int i = 0; i < _DaysInMonth.Count(); i++)
    //    {
    //        if (_DaysInMonth[i] == 26 || _DaysInMonth[i] == 27 || _DaysInMonth[i] == 28 || _DaysInMonth[i] == 29 || _DaysInMonth[i] == 30 || _DaysInMonth[i] == 31)
    //        {
    //            tempMonth = month - 1;
    //            tempMonth = tempMonth == 0 ? 12 : tempMonth;
    //            tempYear = tempMonth == 0 ? year - 1 : year;
    //        }
    //        else { tempMonth = month; }
    //        var __day = new DateTime(tempYear, tempMonth, _DaysInMonth[i]);
    //        fuelQuery = $@"SELECT DATE(`FromDate`)AS FromDate, IF(`ToDate` IS NULL,'{ToDate.ToString("yyyy-MM-dd")}',DATE(ToDate)) AS ToDate,Price FROM hr_fuelprices  
    //                                         WHERE  fromdate <= '{__day.ToString("yyyy-MM-dd")}' AND Todate >=  '{__day.ToString("yyyy-MM-dd")}' OR ToDate IS NULL AND `TYPE`='002' ORDER BY CODE;";
    //        var dtt = DAL.ExecuteDataTable(con, CommandType.Text, fuelQuery);

    //        price += Convert.ToDecimal(dtt.Rows[0][2].ToString());


    //    }
    //    price = Math.Round(price / _DaysInMonth.Count(), 2);
    //    return price;
    //}



    public static List<int> GetListOfLeavesEmployeeWise(MySqlConnection con, int year, int month, string emp_no = "")
    {
        List<int> _LeavesList = new List<int>();

        var from = month - 1 == 0 ? new DateTime(year - 1, 12, 26) : new DateTime(year, month - 1, 26);
        var to = new DateTime(year, month, 25);

        string sqlQuery = @"SELECT Emp_no,`LeaveFromDate`,`LeaveToDate`
 FROM `hr_employeeleaverequest` lr
 WHERE DATE(`LeaveFromDate`) BETWEEN @from AND @To AND  Emp_no = @emp_no;";
        List<MySqlParameter> _params = new List<MySqlParameter>() {

        new MySqlParameter("@from",from),
        new MySqlParameter("@To",to),
        new MySqlParameter("@emp_no",emp_no.Trim())
        };

        var fetchedLeaves = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());



        if (fetchedLeaves != null)
        {
            foreach (DataRow row in fetchedLeaves.Rows)
            {
                _LeavesList.AddRange(GetListOfDays(row.Field<DateTime>("LeaveToDate"), row.Field<DateTime>("LeaveFromDate")));

            }

        }

        return _LeavesList;
    }

    public static string[] GetCostCenter(string _costCenter)
    {
        string[] cccode = { "00", "00", "00000" };
        if (_costCenter.Length != 9)
        {
            throw new ArgumentException("Cost Center length should be 9");
        }
        string __CCCode = _costCenter;

        if (__CCCode.Length >= 2)
        {
            cccode[0] = __CCCode.Substring(0, 2);
        }

        if (__CCCode.Length >= 4)
        {
            cccode[1] = __CCCode.Substring(2, 2);
        }


        if (__CCCode.Length >= 9)
        {
            cccode[2] = __CCCode.Substring(4, 5);
        }
        return cccode;

    }

    /// <summary>
    /// Getting Table Primary Key
    /// </summary>
    /// <param name="tableName">Table Name</param>
    /// <param name="columnName">Primary key Column (Should be varchar (i-e String))</param>
    /// <returns>Primary key of table</returns>
    public static string GetID(string tableName, string columnName)
    {
        string sqlQuery = @"SELECT IFNULL(MAX(CAST(" + columnName + " AS UNSIGNED)),0)+1  ID FROM " + tableName + "";

        Int32 colLenght = 0;
        string ID = "";
        using (var con = DAL.GetConnection())
        {
            string columnLenghtQuery = @"SELECT CHARACTER_MAXIMUM_LENGTH
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_NAME = '" + tableName + "'AND TABLE_SCHEMA ='" + con.Database + "' AND COLUMN_NAME='" + columnName + "'";
            var Result = DAL.ExecuteScalar(con, CommandType.Text, columnLenghtQuery);
            if (!string.IsNullOrEmpty(Result.ToString()))
            {
                colLenght = Convert.ToInt32(Result);
            }
            var meterID = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery);
            if (meterID != null)
            {
                UInt32 localInt = Convert.ToUInt32(meterID);
                string format = "";
                var length = colLenght - Convert.ToString(localInt).Length;
                for (int i = 0; i < length; i++)
                {
                    format += "0";
                }
                ID = format + localInt;

                return ID;
            }
        }
        return "";
    }


    public static string EmployeeDetailGetID(string tableName, string columnName)
    {
        string ID = "";

        string sqlQuery = $@"
        SELECT LPAD(
            IFNULL(MAX(CAST({columnName} AS UNSIGNED)), 0) + 1,
            14,
            '0'
        ) AS NewID
        FROM {tableName}
        WHERE LENGTH({columnName}) = 14 AND IsTemperory in (0,2) ";

        using (var con = DAL.GetConnection())
        {
            var result = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery);
            if (result != null && !string.IsNullOrEmpty(result.ToString()))
            {
                ID = result.ToString();  // Already padded to 14 digits
            }
        }

        return ID;
    }

    public static DataTable SetColumnsOrder(DataTable table, params String[] columnNames)
    {
        int columnIndex = 0;
        foreach (var columnName in columnNames)
        {
            table.Columns[columnName].SetOrdinal(columnIndex);
            columnIndex++;
        }

        return table;
    }
    public static string GetID(string tableName, string columnName, string cond)
    {
        string sqlQuery = @"SELECT ifnull(MAX(" + columnName + "),'0')+1 ID FROM " + tableName + " where " + cond;

        Int32 colLenght = 0;
        string ID = "";
        using (var con = DAL.GetConnection())
        {
            string columnLenghtQuery = @"SELECT CHARACTER_MAXIMUM_LENGTH
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_NAME = '" + tableName + "'AND TABLE_SCHEMA ='" + con.Database + "' AND COLUMN_NAME='" + columnName + "'";
            var Result = DAL.ExecuteScalar(con, CommandType.Text, columnLenghtQuery);
            if (Result != null)
            {
                colLenght = Convert.ToInt32(Result);
            }
            var meterID = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery);
            if (meterID != null)
            {
                UInt64 localInt = Convert.ToUInt64(meterID);
                string format = "";
                var length = colLenght - Convert.ToString(localInt).Length;
                for (int i = 0; i < length; i++)
                {
                    format += "0";
                }
                ID = format + localInt;

                return ID;
            }
        }
        return "001";
    }
    public static string GetID(string tableName, string columnName, string cond, MySqlConnection con)
    {
        string sqlQuery = @"SELECT ifnull(MAX(" + columnName + "),'0')+1 ID FROM " + tableName + " where " + cond;

        Int32 colLenght = 0;
        string ID = "";

        string columnLenghtQuery = @"SELECT CHARACTER_MAXIMUM_LENGTH
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_NAME = '" + tableName + "'AND TABLE_SCHEMA ='" + con.Database + "' AND COLUMN_NAME='" + columnName + "'";
        var Result = DAL.ExecuteScalar(con, CommandType.Text, columnLenghtQuery);
        if (Result != null)
        {
            colLenght = Convert.ToInt32(Result);
        }
        var meterID = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery);
        if (meterID != null)
        {
            UInt64 localInt = Convert.ToUInt64(meterID);
            string format = "";
            var length = colLenght - Convert.ToString(localInt).Length;
            for (int i = 0; i < length; i++)
            {
                format += "0";
            }
            ID = format + localInt;

            return ID;
        }

        return "001";
    }
    public static string GetID(string tableName, string columnName, MySqlConnection con)
    {
        string sqlQuery = @"SELECT ifnull(MAX(" + columnName + "),'0')+1 ID FROM " + tableName + "";

        Int32 colLenght = 0;
        string ID = "";

        string columnLenghtQuery = @"SELECT CHARACTER_MAXIMUM_LENGTH
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_NAME = '" + tableName + "'AND TABLE_SCHEMA ='" + con.Database + "' AND COLUMN_NAME='" + columnName + "'";
        var Result = DAL.ExecuteScalar(con, CommandType.Text, columnLenghtQuery);
        if (Result != null)
        {
            colLenght = Convert.ToInt32(Result);
        }
        var meterID = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery);
        if (meterID != null)
        {
            UInt16 localInt = Convert.ToUInt16(meterID);
            string format = "";
            var length = colLenght - Convert.ToString(localInt).Length;
            for (int i = 0; i < length; i++)
            {
                format += "0";
            }
            ID = format + localInt;

            return ID;
        }

        return "";
    }
    /// <summary>
    /// Total of Number Of days of the day of week mentioned
    /// </summary>
    /// <param name="year">Year</param>
    /// <param name="month">Month</param>
    /// /// <param name="dayOfWeek">Day Of Week e.g Saturday,Sunday etc</param>
    /// <returns>Total of Number Of days of the day of week mentioned</returns>
    public static int GetNoOfDays(int year, int month, DayOfWeek dayOfWeek)
    {

        int noOfDays = (new DateTime(year, month, DateTime.DaysInMonth(year, month)) - new DateTime(year, month, 1)).Days + 1;
        DateTime _date = new DateTime(year, month, 1);
        int NumberOfDays = 0;
        for (int i = 0; i < noOfDays; i++)
        {
            if (_date.AddDays(i).DayOfWeek == dayOfWeek)
            {

                NumberOfDays++;
            }
        }
        return NumberOfDays;
    }
    /// <summary>
    /// /// Total Number Of days excluding of the day of week mentioned
    /// </summary>
    /// <param name="toDate">End Date</param>
    /// <param name="fromDate">Start Date</param>
    /// <param name="dayOfWeek">Day Of Week e.g Saturday,Sunday etc</param>
    /// <returns>Total of Number Of days of the day of week mentioned</returns>
    public static int GetExcludingWeekDay(DateTime toDate, DateTime fromDate, DayOfWeek dayOfWeek)
    {

        int noOfDays = (toDate - fromDate).Days + 1;
        int NumberOfDays = 0;
        for (int i = 0; i < noOfDays; i++)
        {
            if (fromDate.AddDays(i).DayOfWeek != dayOfWeek)
            {

                NumberOfDays++;
            }
        }
        return NumberOfDays;
    }

    /// <summary>
    /// /// List of days excluding of the day of week mentioned
    /// </summary>
    /// <param name="toDate">End Date</param>
    /// <param name="fromDate">Start Date</param>
    /// <param name="dayOfWeek">Day Of Week e.g Saturday,Sunday etc</param>
    /// <returns>List of days excluding of the day of week mentioned</returns>
    public static int[] GetListOfDaysExcludingWeekDay(DateTime toDate, DateTime fromDate, DayOfWeek dayOfWeek)
    {
        List<int> holidaysList = new List<int>();

        int noOfDays = (toDate - fromDate).Days + 1;
        for (int i = 0; i < noOfDays; i++)
        {
            if (fromDate.AddDays(i).DayOfWeek != dayOfWeek)
            {
                holidaysList.Add((fromDate.AddDays(i)).Day);
            }
        }
        return holidaysList.ToArray();
    }
    public static List<DateTime> GetListOfDaysExcludingWeekDay(int year, int month, DayOfWeek dayOfWeek)
    {
        List<DateTime> holidaysList = new List<DateTime>();
        int[] _DaysInMonth;

        var tempYear = year;
        var tempMonth = month - 1;
        if(month-1==0)
        {
            tempYear = year - 1;
            tempMonth = 12;
        }
    

        var from = month - 1 == 0 ? new DateTime(year - 1, 12, 26) : new DateTime(year, month - 1, 26);
        var to = new DateTime(year, month, 25);
        _DaysInMonth = LCS.GetListOfDayss(to, from);

        int noOfDays = _DaysInMonth.Count();
        var day=0;
        for (int i = 0; i < noOfDays; i++)
        {
             day = new DateTime(tempYear, tempMonth, ((int[])_DaysInMonth)[i]).Day;
            if ((new DateTime(tempYear, tempMonth, day)).DayOfWeek != dayOfWeek)
            {
                holidaysList.Add(new DateTime(tempYear, tempMonth, day));
            }

            if (day >= DateTime.DaysInMonth(tempYear, tempMonth))
            {
                tempMonth = month;
                tempYear = year;
            }
        }
        return holidaysList;
    }

    /// <summary>
    /// List of the days which matches the dayofweek e.g sundays,mondays etc
    /// </summary>
    /// <param name="year">year</param>
    /// <param name="month">year</param>
    /// <param name="dayOfWeek">Day of week Enumeration</param>
    /// <returns>List of the days which matches the dayofweek e.g sundays,mondays etc</returns>
    public static int[] GetListOfDays(int year, int month, DayOfWeek dayOfWeek)
    {
        var _to = new DateTime(year, month, DateTime.DaysInMonth(year, month));
        var _from = new DateTime(year, month, 1);

        return GetListOfDays(_to, _from, dayOfWeek);
    }


    public static int[] GetListOfDayss(DateTime _to, DateTime _from)
    {
        List<int> __days = new List<int>();

        foreach (DateTime _time in Range.DateTime(_from, _to))
        {

            __days.Add(_time.Day);

        }


        return __days.ToArray();
    }


    /// <summary>
    /// List of the days which matches the dayofweek e.g sundays,mondays etc
    /// </summary>
    /// <param name="_to">ToDate</param>
    /// <param name="_from">FromDate</param>    
    /// <param name="dayOfWeek">Day of week Enumeration</param>
    /// <returns>List of the days which matches the dayofweek e.g sundays,mondays etc</returns>
    public static int[] GetListOfDays(DateTime _to, DateTime _from, DayOfWeek dayOfWeek)
    {
        List<int> __days = new List<int>();

        foreach (DateTime _time in Range.DateTime(_from, _to))
        {
            if (_time.DayOfWeek == dayOfWeek)
            {
                __days.Add(_time.Day);
            }
        }


        return __days.ToArray();
    }

    /// <summary>
    /// Get list of days lies betwween FromDate and ToDate
    /// </summary>
    /// <param name="toDate">ToDate</param>
    /// <param name="fromDate">FromDate</param>
    /// <returns>Get list of days lies betwween FromDate and ToDate</returns>
    public static int[] GetListOfDays(DateTime toDate, DateTime fromDate)
    {
        List<int> holidaysList = new List<int>();

        int noOfDays = (toDate - fromDate).Days + 1;
        for (int i = 0; i < noOfDays; i++)
        {

            holidaysList.Add((fromDate.AddDays(i)).Day);

        }
        return holidaysList.ToArray();
    }



    /// <summary>
    /// Total of Number Of days of the day of week mentioned
    /// </summary>
    /// <param name="startDate">Start Date</param>
    /// <param name="endDate">End Date</param>
    /// <param name="dayOfWeek">Day Of Week e.g Saturday,Sunday etc</param>
    /// <returns>Total of Number Of days of the day of week mentioned</returns>
    public static int GetNoOfDays(DateTime startDate, DateTime endDate, DayOfWeek dayOfWeek)
    {

        if (startDate > endDate)
        {
            throw new ArgumentException("Start Date should be smaller than End Date");
        }
        int noOfDays = endDate.DayOfYear - startDate.DayOfYear + 1;

        int NumberOfDays = 0;
        for (int i = 0; i < noOfDays; i++)
        {
            if (startDate.AddDays(i).DayOfWeek == dayOfWeek)
            {

                NumberOfDays++;
            }
        }
        return NumberOfDays;
    }
    public static string[] SplitString(string _string)
    {

        if ((!string.IsNullOrEmpty(_string)))
        {
            char[] delimiterChars = { '|', '\t' };
            string[] result = _string.Split(delimiterChars);
            return result;
        }
        return null;

    }

    public static bool CheckReferences(string _tableName, Dictionary<string, object> valuePairs)
    {
        //var fullqry = "USE information_schema;SELECT distinct * FROM KEY_COLUMN_USAGE WHERE REFERENCED_TABLE_NAME = 'gl_bank_branches'";

        bool hasReferenced = false;
        using (var con = DAL.GetConnection())
        {


            string sqlQuery = "select TABLE_NAME,COLUMN_NAME,REFERENCED_COLUMN_NAME from information_schema.KEY_COLUMN_USAGE where  table_schema='" + con.Database + "'  and referenced_table_name = '" + _tableName + "'";



            var Result = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);


            StringBuilder queryString = new StringBuilder();
            HashSet<MySqlParameter> _params = new HashSet<MySqlParameter>();

            if (Result != null)
            {
                var referencesListOfTables = Result.AsEnumerable();

                if (referencesListOfTables != null)
                    foreach (var _referenceTable in referencesListOfTables)
                    {
                        queryString.Append("select 1 from " + _referenceTable.Field<string>("TABLE_NAME"));
                        queryString.Append(" where 1=1 ");

                        foreach (var objects in valuePairs)
                        {
                            queryString.Append(" and " + _referenceTable.Field<string>("COLUMN_NAME"));
                            queryString.Append("=@" + objects.Key);
                            //queryString.Append(" and " + t.Field<string>("REFERENCED_COLUMN_NAME"));
                            //queryString.Append("=" + objects.Key);

                            _params.Add(new MySqlParameter("@" + objects.Key, objects.Value));
                        }
                        var _result = DAL.ExecuteScalar(con, CommandType.Text, queryString.ToString(), _params.ToArray());
                        if (Convert.ToInt32(_result) > 0)
                        {
                            hasReferenced = true;
                            break;
                        }
                        queryString.Clear();
                        _params.Clear();
                    }
            }
        }
        return hasReferenced;
    }
    public static bool ChkReferences(string _tableName, Dictionary<string, object> valuePairs)
    {
        //var fullqry = "USE information_schema;SELECT distinct * FROM KEY_COLUMN_USAGE WHERE REFERENCED_TABLE_NAME = 'gl_bank_branches'";


        bool hasReferenced = false;

        using (var con = DAL.GetConnection())
        {


            string sqlQuery = "select TABLE_NAME,COLUMN_NAME,REFERENCED_COLUMN_NAME from information_schema.KEY_COLUMN_USAGE where  table_schema='" + con.Database + "'  and referenced_table_name = '" + _tableName + "'";




            var Result = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);


            StringBuilder queryString = new StringBuilder();
            HashSet<MySqlParameter> _params = new HashSet<MySqlParameter>();

            if (Result != null)
            {
                var list = new HashSet<DataRow>(Result.AsEnumerable(), DataRowComparer.Default);

                if (list != null)
                    foreach (var t in list)
                    {
                        queryString.Append("select 1 from " + t.Field<string>("table_name"));
                        queryString.Append(" where 1=1 ");

                        foreach (var objects in valuePairs)
                        {
                            queryString.Append(" and " + t.Field<string>("COLUMN_NAME"));
                            queryString.Append("=@" + objects.Key);
                            _params.Add(new MySqlParameter("@" + objects.Key, objects.Value));
                        }
                        var _result = DAL.ExecuteScalar(con, CommandType.Text, queryString.ToString(), _params.ToArray());
                        if (Convert.ToInt32(_result) > 0)
                        {
                            hasReferenced = true;
                            break;
                        }
                        queryString.Clear();
                        _params.Clear();
                    }
            }
        }
        return hasReferenced;
    }
    public static bool ChkReferences(string _tableName, params string[] values)
    {
        Dictionary<string, object> valuePairs = new Dictionary<string, object>();
        for (int i = 0; i < values.Length; i += 2)
        {
            valuePairs.Add(values[i], values[i + 1]);

        }
        //var fullqry = "USE information_schema;SELECT distinct * FROM KEY_COLUMN_USAGE WHERE REFERENCED_TABLE_NAME = 'gl_bank_branches'";
        string sqlQuery = "select distinct table_name from information_schema.KEY_COLUMN_USAGE where referenced_table_name = '" + _tableName + "'";
        bool hasReferenced = false;

        using (var con = DAL.GetConnection())
        {
            var Result = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);

            if (_tableName == "gl_chart_of_acc")
            {
                Result.Clear();
                Result.Rows.Add(Result.NewRow());
                Result.Rows.Add(Result.NewRow());
                Result.Rows[0]["table_name"] = "gl_voucher_det";
                Result.Rows[1]["table_name"] = "gl_ledger_det";
            }
            StringBuilder queryString = new StringBuilder();
            HashSet<MySqlParameter> _params = new HashSet<MySqlParameter>();

            if (Result != null)
            {
                var list = new HashSet<DataRow>(Result.AsEnumerable(), DataRowComparer.Default);

                if (list != null)
                    foreach (var t in list)
                    {
                        queryString.Append("select 1 from " + t.Field<string>("table_name"));
                        queryString.Append(" where 1=1 ");

                        foreach (var objects in valuePairs)
                        {
                            queryString.Append(" and " + objects.Key);
                            queryString.Append("=@" + objects.Key);
                            _params.Add(new MySqlParameter("@" + objects.Key, objects.Value));
                        }
                        var _result = DAL.ExecuteScalar(con, CommandType.Text, queryString.ToString(), _params.ToArray());
                        if (Convert.ToInt32(_result) > 0)
                        {
                            hasReferenced = true;
                            break;
                        }
                        queryString.Clear();
                        _params.Clear();
                    }
            }
        }
        return hasReferenced;
    }
    public static bool ChkReferences2(string _tableName, params string[] values)
    {
        Dictionary<string, object> valuePairs = new Dictionary<string, object>();
        for (int i = 0; i < values.Length; i += 2)
        {
            valuePairs.Add(values[i], values[i + 1]);

        }
        //var fullqry = "USE information_schema;SELECT distinct * FROM KEY_COLUMN_USAGE WHERE REFERENCED_TABLE_NAME = 'gl_bank_branches'";

        string sqlQuery = "select REFERENCED_TABLE_NAME,REFERENCED_COLUMN_NAME,COLUMN_NAME from information_schema.KEY_COLUMN_USAGE where referenced_table_name = '" + _tableName + "'";

        bool hasReferenced = false;

        using (var con = DAL.GetConnection())
        {
            var Result = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery).AsEnumerable();



            StringBuilder queryString = new StringBuilder();
            HashSet<MySqlParameter> _params = new HashSet<MySqlParameter>();

            if (Result != null)
            {
                var tableWiseList = Result.GroupBy(a => a.Field<string>("REFERENCED_TABLE_NAME"));

                foreach (var table in tableWiseList)
                {

                    queryString.Append("select 1 from " + table.Key);
                    queryString.Append(" where 1=1 ");
                    foreach (var subtable in table)
                    {
                        queryString.Append(" and " + subtable.Field<string>("COLUMN_NAME"));
                        queryString.Append("=@" + subtable.Field<string>("COLUMN_NAME"));
                        _params.Add(new MySqlParameter("@" + subtable.Field<string>("COLUMN_NAME"), valuePairs[subtable.Field<string>("REFERENCED_COLUMN_NAME")]));



                    }
                    var _result = DAL.ExecuteScalar(con, CommandType.Text, queryString.ToString(), _params.ToArray());
                    if (Convert.ToInt32(_result) > 0)
                    {
                        hasReferenced = true;
                        break;
                    }
                    queryString.Clear();
                    _params.Clear();


                }

            }
        }
        return hasReferenced;
    }
    public static DataRow checkrights(string menuid, string submenuid, string submenudetid)
    {
        using (var con = DAL.GetConnection())
        {
            string sqlQuery = @"select can_insert,can_update,can_delete, is_Admin from lcs_roles_privileges where RoleID='" + StateHelper.user_role + "' and MenuID='" + menuid + "' and SubMenuID='" + submenuid + "' and submenudetID = '" + submenudetid + "' and can_view = '1'";
            var Result = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
            if (Result.Rows.Count > 0)
            {
                return Result.Rows[0];
            }
            else
            {
                return null;
            }
        }
    }
    public static string GetPostBackControlId(Page page)
    {
        if (!page.IsPostBack)
            return string.Empty;

        Control control = null;
        // first we will check the "__EVENTTARGET" because if post back made by the controls
        // which used "_doPostBack" function also available in Request.Form collection.
        string controlName = page.Request.Params["__EVENTTARGET"];
        if (!String.IsNullOrEmpty(controlName))
        {
            control = page.FindControl(controlName);
        }
        else
        {
            // if __EVENTTARGET is null, the control is a button type and we need to
            // iterate over the form collection to find it

            // ReSharper disable TooWideLocalVariableScope
            string controlId;
            Control foundControl;
            // ReSharper restore TooWideLocalVariableScope

            foreach (string ctl in page.Request.Form)
            {
                // handle ImageButton they having an additional "quasi-property" 
                // in their Id which identifies mouse x and y coordinates
                if (ctl.EndsWith(".x") || ctl.EndsWith(".y"))
                {
                    controlId = ctl.Substring(0, ctl.Length - 2);
                    foundControl = page.FindControl(controlId);
                }
                else
                {
                    foundControl = page.FindControl(ctl);
                }

                if (!(foundControl is Button || foundControl is ImageButton)) continue;

                control = foundControl;
                break;
            }
        }

        return control == null ? String.Empty : control.ID;
    }
    /// <summary>
    /// List User Privileges on each form
    /// </summary>
    /// <param name="_RoleID">User Role ID</param>
    /// <returns></returns>
    public static DataTable GetPrivileges(string _RoleID)
    {
        const string _sqlQuery = @"
SELECT 
     (SELECT 
            IF(EXISTS( SELECT 
                            ID
                        FROM
                            lcs_roles_privileges
                        WHERE
                            RoleID = @RoleID AND MenuID = d.MenuID
                                AND SubMenuID = d.SubMenuID
                                AND SubmenudetID = d.SubmenudetID),
                     (SELECT 
                            ID
                        FROM
                            lcs_roles_privileges
                        WHERE
                            RoleID = @RoleID AND MenuID = d.MenuID
                                AND SubMenuID = d.SubMenuID
                                AND SubmenudetID = d.SubmenudetID)
                    ,'NILL')
        ) privilegesID  ,
    
    d.Description,
    d.menuid,
    d.SubMenuID,
    d.SubmenudetID,
    (select description from lcs_menu where menuid=d.menuid ) as menu,
    (select description from lcs_submenu where menuid=d.menuid and SubMenuID=d.SubMenuID) as subMenu,
    concat((select description from lcs_menu where menuid=d.menuid),'>>',(select description from lcs_submenu where menuid=d.menuid and SubMenuID=d.SubMenuID),'>>',d.Description) menuLocation,
    (SELECT 
            IF(EXISTS( SELECT 
                            can_View
                        FROM
                            lcs_roles_privileges
                        WHERE
                            RoleID = @RoleID AND MenuID = d.MenuID
                                AND SubMenuID = d.SubMenuID
                                AND SubmenudetID = d.SubmenudetID),
                    bin(( SELECT 
                            bin(can_View)
                        FROM
                            lcs_roles_privileges
                        WHERE
                            RoleID = @RoleID AND MenuID = d.MenuID
                                AND SubMenuID = d.SubMenuID
                                AND SubmenudetID = d.SubmenudetID)),
                    bin(0))
        ) can_View,
    (SELECT 
            IF(EXISTS( SELECT 
                            BIN(can_Insert)
                        FROM
                            lcs_roles_privileges
                        WHERE
                            RoleID = @RoleID AND MenuID = d.MenuID
                                AND SubMenuID = d.SubMenuID
                                AND SubmenudetID = d.SubmenudetID),
                    (SELECT 
                            BIN(can_Insert)
                        FROM
                            lcs_roles_privileges
                        WHERE
                            RoleID = @RoleID AND MenuID = d.MenuID
                                AND SubMenuID = d.SubMenuID
                                AND SubmenudetID = d.SubmenudetID),
                    bin(0))
        ) can_Insert,
    (SELECT 
            IF(EXISTS( SELECT 
                            BIN(can_Update)
                        FROM
                            lcs_roles_privileges
                        WHERE
                            RoleID = @RoleID AND MenuID = d.MenuID
                                AND SubMenuID = d.SubMenuID
                                AND SubmenudetID = d.SubmenudetID),
                    (SELECT 
                            BIN(can_Update)
                        FROM
                            lcs_roles_privileges
                        WHERE
                            RoleID = @RoleID AND MenuID = d.MenuID
                                AND SubMenuID = d.SubMenuID
                                AND SubmenudetID = d.SubmenudetID),
                    bin(0))
        ) can_Update,
    (SELECT 
            IF(EXISTS( SELECT 
                            BIN(can_Delete)
                        FROM
                            lcs_roles_privileges
                        WHERE
                            RoleID = @RoleID AND MenuID = d.MenuID
                                AND SubMenuID = d.SubMenuID
                                AND SubmenudetID = d.SubmenudetID),
                    (SELECT 
                            BIN(can_Delete)
                        FROM
                            lcs_roles_privileges
                        WHERE
                            RoleID = @RoleID AND MenuID = d.MenuID
                                AND SubMenuID = d.SubMenuID
                                AND SubmenudetID = d.SubmenudetID),
                    bin(0))
        ) can_Delete,
 (SELECT 
            IF(EXISTS( SELECT 
                            BIN(can_Delete)
                        FROM
                            lcs_roles_privileges
                        WHERE
                            RoleID = @RoleID AND MenuID = d.MenuID
                                AND SubMenuID = d.SubMenuID
                                AND SubmenudetID = d.SubmenudetID),
                    0,1)
        ) ShouldInsert        
FROM
    lcs_submenu_det d
";
        using (var con = DAL.GetConnection())
        {

            var Result = DAL.ExecuteDataTable(con, CommandType.Text, _sqlQuery, new MySqlParameter("@RoleID", _RoleID));
            return Result;

        }
    }
    public static DataTable GetUserRoles()
    {


        const string roleFetchingQuery = "select RoleID,Description from lcs_users_roles";

        using (var con = DAL.GetConnection())
        {
            DataTable _roleList = DAL.ExecuteDataTable(con, CommandType.Text, roleFetchingQuery);
            return _roleList;
        }
    }
    public static DataTable getuserlocations(string userid)
    {


        string locFetchingQuery = "SELECT l.loc_code,descr FROM lcs_user_location ul inner join gl_location l on ul.loc_code = l.loc_code where ul.userid='" + userid + "'";

        using (var con = DAL.GetConnection())
        {
            DataTable _loclist = DAL.ExecuteDataTable(con, CommandType.Text, locFetchingQuery);
            if (_loclist != null)
            {
                if (_loclist.Rows.Count > 0)
                {
                    return _loclist;
                }
                else
                {
                    throw new Exception("No Location assigned to user.");
                }
            }
            else
            {
                throw new Exception("No Location assigned to user.");
            }
        }
    }
    public static string getuserlocationslist(string userid)
    {


        string locFetchingQuery = "SELECT l.loc_code FROM lcs_user_location ul inner join gl_location l on ul.loc_code = l.loc_code where ul.userid='" + userid + "'";

        using (var con = DAL.GetConnection())
        {
            DataTable _loclist = DAL.ExecuteDataTable(con, CommandType.Text, locFetchingQuery);
            var result = "";
            if (_loclist != null)
            {
                if (_loclist.Rows.Count > 0)
                {

                    foreach (DataRow dr in _loclist.Rows)
                    {
                        result += dr[0].ToString() + ",";
                    }
                    result = result.Substring(0, result.Length - 1);
                }
                else
                {
                    throw new Exception("No Location assigned to user.");
                }
            }
            else
            {
                throw new Exception("No Location assigned to user.");
            }
            return result;
        }
    }
    /// <summary>
    /// Checks Whether anythings found a/c condition.
    /// </summary>
    /// <param name="_TableName"></param>
    /// <param name="valueList"></param>
    /// <returns>True OR False </returns>
    public static bool Exists(string _TableName, params KeyValuePair<string, object>[] valueList)
    {
        bool elementExists = false;
        using (var con = DAL.GetConnection())
        {
            StringBuilder _sqlQuery = new StringBuilder();
            _sqlQuery.Append("Select count(1) from " + _TableName + " where 1=1 ");
            List<MySqlParameter> _params = new List<MySqlParameter>();
            foreach (KeyValuePair<string, object> keyValue in valueList)
            {
                _sqlQuery.Append(" and " + keyValue.Key + "=@" + keyValue.Key);
                _params.Add(new MySqlParameter("@" + keyValue.Key, keyValue.Value));
            }
            var Result = DAL.ExecuteScalar(con, CommandType.Text, _sqlQuery.ToString(), _params.ToArray());
            if (Result != DBNull.Value)
            {
                int checkInt;
                if (int.TryParse(Result.ToString(), out checkInt))
                {
                    if (checkInt == 0)
                    {
                        elementExists = false;
                    }
                    else
                    {
                        elementExists = true;
                    }
                }
            }

        }
        return elementExists;
    }


    /// <summary>
    /// Returns a DataSet With Number of Tables each containing only flags for the given conditions.
    /// </summary>
    /// <param name="_tableNamesAndConditions">KeyValue Pair list of Tables And Conditions</param>
    /// <param name="_connection"> An open Connection</param>
    /// <param name="_params">List of MySql Prameters.</param>
    /// <returns> Returns a DataSet With Number of Tables each containing only flags for the given conditions.</returns>
    public static DataSet Exists(IEnumerable<Tuple<string, string>> _tableNamesAndConditions, MySqlConnection _connection, MySqlParameter[] _params)
    {
        StringBuilder sqlQuery = new StringBuilder();

        foreach (Tuple<string, string> table in _tableNamesAndConditions)
        {
            sqlQuery.Append("select if(exists(select 1 from " + table.Item1);
            sqlQuery.Append(" where " + table.Item2);
            sqlQuery.Append("  limit 1),1,0);");
        }


        return DAL.ExecuteDataset(_connection, CommandType.Text, sqlQuery.ToString(), _params);
    }
    /// <summary>
    /// Returns a DataSet with resultset for the given conditions.
    /// </summary>
    /// <param name="_tableNamesAndConditions">1)tableName 2)Array of columns 3)Where Clause</param>
    /// <param name="_connection"> An open Connection</param>
    /// <param name="_params">List of MySql Prameters.</param>
    /// <returns> Returns a DataSet with resultset for the given conditions.</returns>
    public static DataSet GetResultSets(IEnumerable<Tuple<string, string[], string>> _tableNamesAndConditions, MySqlConnection _connection, MySqlParameter[] _params)
    {
        StringBuilder sqlQuery = new StringBuilder();

        foreach (Tuple<string, string[], string> table in _tableNamesAndConditions)
        {
            sqlQuery.Append("SELECT " + string.Join(",", table.Item2));//Columns to be fetched
            sqlQuery.Append(" FROM " + table.Item1); //Table Name
            sqlQuery.Append(" WHERE " + string.Join(",", table.Item3)); //Where Clause

        }


        return DAL.ExecuteDataset(_connection, CommandType.Text, sqlQuery.ToString(), _params);
    }
    /// <summary>
    /// Returns a DataSet With Number of Tables each containing only flags for the given conditions.
    /// </summary>
    /// <param name="_tableNamesAndConditions">KeyValue Pair list of Tables And Conditions 1st is database TableName, 2nd is condition , 3rd is validation TableName</param>
    /// <param name="_connection"> An open Connection</param>
    /// <param name="_params">List of MySql Prameters.</param>
    /// <returns> Returns a DataSet With Number of Tables each containing only flags for the given conditions.</returns>
    public static DataSet Exists(IEnumerable<Tuple<string, string, string>> _tableNamesAndConditions, MySqlConnection _connection, MySqlParameter[] _params)
    {

        MySqlDataAdapter _adapter = new MySqlDataAdapter("", _connection);
        DataSet dt = new DataSet();
        StringBuilder sqlQuery = new StringBuilder();

        foreach (Tuple<string, string, string> table in _tableNamesAndConditions)
        {
            sqlQuery.Append("select if(exists(select 1 from " + table.Item1);
            sqlQuery.Append(" where " + table.Item2);
            sqlQuery.Append("  limit 1),1,0)" + " as " + table.Item3);
            sqlQuery.Append(";");
        }


        _adapter.SelectCommand.Parameters.AddRange(_params);
        _adapter.SelectCommand.CommandText = sqlQuery.ToString();
        _adapter.Fill(dt);

        for (int i = 0; i < dt.Tables.Count; i++)
        {
            dt.Tables[i].TableName = dt.Tables[i].Columns[0].ColumnName;
        }

        //return DAL.ExecuteDataset(_connection, CommandType.Text, sqlQuery.ToString(), _params);
        return dt;
    }

    public static DataSet GetDataTableSchema(MySqlConnection con, params string[] tableNames)
    {
        DataSet dt = new DataSet("LCS");
        string sqlQuery = "";
        foreach (string tableName in tableNames)
        {
            sqlQuery += "select * from " + tableName + " where 1=2;";
        }
        using (var cmd = con.CreateCommand())
        {
            cmd.Connection = con;
            cmd.CommandText = sqlQuery;
            cmd.CommandType = CommandType.Text;

            using (var adapter = new MySqlDataAdapter(cmd))
            {
                adapter.Fill(dt);
            }

        }
        for (int i = 0; i < tableNames.Length; i++)
        {
            dt.Tables[i].TableName = tableNames[i];
        }
        return dt;
    }
    public static DataTable GetDataTableSchemaWithConstraint(MySqlConnection con, string tableName, bool FillSchema = true)
    {
        DataTable dt = new DataTable(tableName);
        string sqlQuery = "";
        sqlQuery = "select * from " + tableName + " where 1=2;";
        using (var cmd = con.CreateCommand())
        {
            cmd.Connection = con;
            cmd.CommandText = sqlQuery;
            cmd.CommandType = CommandType.Text;
            using (var adapter = new MySqlDataAdapter(cmd))
            {
                adapter.FillSchema(dt, SchemaType.Source);
            }
        }
        return dt;
    }
    /// <summary>
    /// List Of Countries
    /// </summary>
    /// <param name="_connection">SqlConnection</param>
    /// <param name="forDropDown">If result set is being used for dropdown binding.</param>
    /// <returns>List Of Countries</returns>
    public static DataTable GetCountries(MySqlConnection _connection, bool forDropDown = false)
    {

        var countryiesList = DAL.ExecuteDataTable(_connection, CommandType.Text, "SELECT c.code,c.FullName FROM hr_country c  ORDER BY c.`FullName` ASC;");

        if (forDropDown)
        {

            DataRow row = countryiesList.NewRow();
            row[1] = "Please Select";
            row[0] = "0";
            countryiesList.Rows.InsertAt(row, 0);
        }

        return countryiesList;
    }
    public static DataTable GetCompanies(MySqlConnection _connection, int countryId, bool forDropDown = false)
    {

        var companiesList = DAL.ExecuteDataTable(_connection, CommandType.Text, $"SELECT c.`CompanyID`,c.`Name`  FROM `lcs_setup`.`company` c WHERE c.`IsDeleted`=0 AND c.`CountryID` = {countryId};");

        if (forDropDown)
        {

            DataRow row = companiesList.NewRow();
            row[1] = "Please Select";
            row[0] = "0";
            companiesList.Rows.InsertAt(row, 0);
        }

        return companiesList;
    }
    /// <summary>
    /// List Of Countries
    /// </summary>    
    /// <param name="forDropDown">If result set is being used for dropdown binding.</param>
    /// <returns>List Of Countries</returns>
   
    /// <summary>
    /// List of Employees Types
    /// </summary>
    /// <param name="con">An open Sql Connection</param>
    /// <param name="forDropDown">If result set is being used for dropdown binding.</param>
    /// <returns>List of Employees Types</returns>
 
    /// <summary>
    /// List of Employees Types
    /// </summary>    
    /// <param name="forDropDown">If result set is being used for dropdown binding.</param>
    /// <returns>List of Employees Types</returns>
    /// 

    /// <summary>
    /// List of Job  Types
    /// </summary>
    /// <returns>List of Employees Types</returns>
    public static DataTable GetEmployeeJobTypes(MySqlConnection con, bool forDropDown = false)
    {

      var EMPJobMode =  DAL.ExecuteDataTable(con, CommandType.Text, "SELECT ID,`Name` FROM  hr_Jobtype WHERE `IsDeleted` = 0;");
        if (forDropDown)
        {

            DataRow row = EMPJobMode.NewRow();
            row[1] = "Please Select";
            row[0] = "0";
            EMPJobMode.Rows.InsertAt(row, 0);
        }
        return EMPJobMode;


    }
    /// <summary>
    /// List of Employees Types
    /// </summary>    
    /// <param name="forDropDown">If result set is being used for dropdown binding.</param>
    /// <returns>List of Employees Types</returns>

    public static DataTable GetEmployeeTypes(bool forDropDown = false)
    {


        DataTable employeeTypes = null;

        using (var _connection = DAL.GetConnection())
        {

            employeeTypes = DAL.ExecuteDataTable(_connection, CommandType.Text, "SELECT Code,FullName FROM hr_employeetype");


        }

        if (forDropDown)
        {

            DataRow row = employeeTypes.NewRow();
            row[1] = "Please Select";
            row[0] = "00";
            employeeTypes.Rows.InsertAt(row, 0);
        }

        return employeeTypes;
    }

    //Created By Mohammad Qasim Bajwa
    public static DataTable GetEmployeeDetailByCode(string emp_no)
    {
        DataTable employeeDetail = null;

        using (var _connection = DAL.GetConnection())
        {

            employeeDetail = DAL.ExecuteDataTable(_connection, CommandType.Text, @"SELECT E.*, B.BusinessUnitID FROM `hr_employeepersonaldetail` E
                                                                                    INNER JOIN hr_empbunitdetails B ON B.Emp_No = E.Emp_No
                                                                                    WHERE E.EMP_NO =" + emp_no.ToString().Trim());
        }
        return employeeDetail;
    }

    //Created By Mohammad Qasim Bajwa
    public static DataTable GetEmployee_Dep_Job_DetailByCode(string emp_no)
    {
        DataTable employeeDetail = null;

        using (var _connection = DAL.GetConnection())
        {

            employeeDetail = DAL.ExecuteDataTable(_connection, CommandType.Text, @"SELECT 	E.`EMP_NO`, E.`NAME`AS EMPName,B.`BUID`,
                                                                                	B.`Name`AS BusinessUnitName, 
                                                                                	pd.`PDID`, pd.`PDName`, 
                                                                                	sd.`SDID`, sd.`FullName` AS SubDepartment ,
                                                                                	ed.`FromDate`, ed.`ToDate`,
	                                                                                ed.`Code` AS EMP_Dep_Code 
                                                                                FROM `hr_employeepersonaldetail` E
                                                                                            INNER JOIN hr_employeedepartmentdetails ed ON ed.`Emp_No` = E.`EMP_NO`
                                                                                            AND ed.`ToDate` IS NULL
                                                                                            INNER JOIN hr_subdepartment sd ON sd.`SDID` = ed.`DeptCode`
                                                                                            INNER JOIN hr_parentdepartment pd ON pd.`PDID` = sd.`ParentID` 
                                                                                            INNER JOIN lcs_setup.`businessunit` B ON B.`BUID` = pd.`BUID`
                                                                                            WHERE E.EMP_NO =" + emp_no.ToString().Trim() +
                                                                                            "  ORDER BY ed.`Created_Date`;" );
        }
        return employeeDetail;
    }
    public static DataTable Get3rdParties(MySqlConnection con, bool forDropDown = false)
    {
        return DAL.ExecuteDataTable(con, CommandType.Text, $"SELECT TPId,TPName FROM `thirdparty` WHERE `IsDeleted` = 0;");
    }
    /// <summary>
    /// List of cities
    /// </summary>
    /// <param name="_connection"> An open sql connection.</param>
    /// <param name="countryCode">Country Code</param>
    /// <param name="forDropDown">If result set is being used for dropdown binding.</param>
    /// <returns>List of cities</returns>
    public static DataTable GetCities(MySqlConnection _connection, string countryCode, string userid = "0", bool forDropDown = false)
    {
        // ** Query Edit by Faheem for the login user cities only.
        string sqlQuery = "";
        if (userid.Trim() == "0")
        {
            sqlQuery = @"SELECT c.Code,c.FullName FROM hr_city c WHERE c.CountryCode=@CountryCode  order by `FullName` ";
        }
        else
        {
            sqlQuery = @"SELECT c.Code,c.FullName FROM hr_city c INNER JOIN lcs_user_location lul ON c.Code = lul.city_code WHERE lul.userid='" + userid.Trim() + "' and c.CountryCode=@CountryCode  order by `FullName` ";
        }
        var citiesList = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, new MySqlParameter("@CountryCode", Convert.ToInt32(countryCode)));


        if (forDropDown)
        {

            DataRow row = citiesList.NewRow();
            row[1] = "Please Select";
            row[0] = "00";
            citiesList.Rows.InsertAt(row, 0);
        }
        return citiesList;

    }
    public static DataTable GetCitiesByZoneID(MySqlConnection _connection, int zoneCode, bool forDropDown = false)
    {
        // ** Query Edit by Faheem for the login user cities only.
        string sqlQuery = string.Empty;
       
            sqlQuery = @"SELECT c.Code,c.FullName FROM hr_city c INNER JOIN lcs_user_location lul ON c.Code = lul.city_code WHERE lul.userid='" + StateHelper.userid + "' and c.`RZoneCode`=@zoneCode  order by `FullName` ";
      
        var citiesList = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, new MySqlParameter("@zoneCode", zoneCode));


        if (forDropDown)
        {

            DataRow row = citiesList.NewRow();
            row[1] = "Please Select";
            row[0] = "00";
            citiesList.Rows.InsertAt(row, 0);
        }
        return citiesList;

    }

    public static DataTable GetZone(MySqlConnection _connection,int countryID, bool forDropDown = false, string _dropdownDescription = "Please Select")
    {
        string sqlQuery = $@"SELECT CODE, FullName  FROM `hr_regionalzones` WHERE CountryId = {countryID} AND CODE IN (SELECT `RZoneCode` FROM `hr_city` WHERE CODE IN  ({StateHelper.usercities}));";
        var divList = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery);

        if (forDropDown)
        {

            DataRow row = divList.NewRow();
            row[1] = _dropdownDescription;
            row[0] = "0";
            divList.Rows.InsertAt(row, 0);
        }
        return divList;
    }


    /// <summary>
    /// List of Departments
    /// </summary>
    /// <param name="_connection"> An open sql connection.</param>
    /// <param name="forDropDown">If result set is being used for dropdown binding.</param>
    /// <param name="_dropdownDescription">Optional Description for DropDown</param>
    /// <returns>List of Departments</returns>

    public static DataTable GetParentDepartmentsByID(MySqlConnection _connection, int compnyID, int BUID=0, bool forDropDown = false, string _dropdownDescription = "All")
    {
        string sqlQuery = $@"SELECT pd.`PDID`,pd.`PDName` FROM `hr_parentdepartment` pd WHERE  pd.`IsDeleted` = 0   AND pd.`BUID` = {BUID}  ORDER BY pd.`PDName` ASC;";
     
        var pdept = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery);

        if (forDropDown)
        {

            DataRow row = pdept.NewRow();
            row[1] = _dropdownDescription;
            row[0] = "0";
            pdept.Rows.InsertAt(row, 0);
        }
        return pdept;
    }
    public static DataTable GetParentDepartments(MySqlConnection _connection, bool forDropDown = false, string _dropdownDescription = "All")
    {
        string sqlQuery = @"SELECT pd.`PDID`,CONCAT(pd.`ShortName`,'-',pd.`PDName`) fullname  FROM `hr_parentdepartment` pd ORDER BY pd.`PDName`";
        var citiesList = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery);

        if (forDropDown)
        {

            DataRow row = citiesList.NewRow();
            row[1] = _dropdownDescription;
            row[0] = "00";
            citiesList.Rows.InsertAt(row, 0);
        }
        return citiesList;

    }

    public static DataTable GetDepartments(MySqlConnection _connection, bool forDropDown = false, string _dropdownDescription = "Please Select",int pDeptID=0)
    {
        string sqlQuery = @"SELECT d.`SDID`,CONCAT(d.`ShortName`,'-',d.FullName) fullname FROM `hr_subdepartment` d WHERE d.`ParentID`="+pDeptID+" ORDER BY d.`SDID`,d.FullName";
        var citiesList = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery);

        if (forDropDown)
        {

            DataRow row = citiesList.NewRow();
            row[1] = _dropdownDescription;
            row[0] = "00";
            citiesList.Rows.InsertAt(row, 0);
        }
        return citiesList;

    }
    public static DataTable GetSubDepartmentsByID(MySqlConnection _connection,   int PID, bool forDropDown = false, string _dropdownDescription = "All")
    {
        string sqlQuery = $@"SELECT d.`SDID`,d.FullName FROM `hr_subdepartment` d WHERE  d.`ParentID` = {PID} AND d.`IsDeleted` =0 ORDER BY d.FullName;";
        var subDept = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery);

        if (forDropDown)
        {

            DataRow row = subDept.NewRow();
            row[1] = _dropdownDescription;
            row[0] = "0";
            subDept.Rows.InsertAt(row, 0);
        }
        return subDept;
    }

    public static DataTable GetLocationscitywise(MySqlConnection _connection, string city, bool forDropDown = false, string _dropdownDescription = "Please Select")
    {
        string sqlQuery = @" SELECT DISTINCT l.LocationID,l.`LocationName`,
IF(l.LocationTypeID=4,0,l.LocationTypeID) AS sortorder
FROM lcs_setup.locations l 
 INNER JOIN lcs_hr.`hr_locationmapping` lm  ON lm.`BStationId` = l.`BILLINGCITYID`
WHERE l.BILLINGCITYID=(SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code='" + city+ "') AND l.`LocationTypeID` NOT IN ( 1,2 ) ORDER BY sortorder;";
        var LocationList = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery);

        if (forDropDown)
        {

            DataRow row = LocationList.NewRow();
            row[1] = _dropdownDescription;
            row[0] = "0";
            LocationList.Rows.InsertAt(row, 0);
        }
        return LocationList;
    }
    public static DataTable Getterminatedemployeesforreplacement(MySqlConnection _connection, string emp,string dept, bool forDropDown = false, string _dropdownDescription = "New Joining")
    {
        //        string sqlQuery = @"SELECT he.EMP_NO, he.NAME  FROM hr_employeepersonaldetail he INNER JOIN hr_employeedepartmentdetails he1 ON he.EMP_NO = he1.Emp_No WHERE he.EMP_STATUS <> 'A' AND he.APPOINT_DATE IS NOT NULL AND he.EMP_NO NOT IN
        //  (SELECT he1.Emp_replace  FROM hr_employeepersonaldetail he1 WHERE he1.Emp_replace=he.EMP_NO) AND he.P_CITY_CODE='"+city+"' AND he1.DeptCode='"+dept+"'";

        string sqlQuery = @"SELECT he.EMP_NO, CONCAT(he.EMP_NO,' - ',he.NAME) AS `NAME`  FROM hr_employeepersonaldetail he INNER JOIN hr_employeedepartmentdetails he1 ON he.EMP_NO = he1.Emp_No WHERE he.EMP_STATUS <> 'A' AND he.APPOINT_DATE IS NOT NULL AND he.EMP_NO NOT IN
  (SELECT he1.Emp_replace  FROM hr_employeepersonaldetail he1 WHERE he1.Emp_replace=he.EMP_NO) AND he1.DeptCode='" + dept + "' UNION ALL SELECT he.emp_replace EMP_NO, (SELECT he1.NAME  FROM hr_employeepersonaldetail he1 WHERE he1.EMP_NO=he.emp_replace LIMIT 1) Name FROM hr_employeepersonaldetail he WHERE he.EMP_NO='" + emp + "'";
        var citiesList = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery);

        if (forDropDown)
        {

            DataRow row = citiesList.NewRow();
            row[1] = _dropdownDescription;
            row[0] = "00";
            citiesList.Rows.InsertAt(row, 0);
        }
        return citiesList;
    }
    public static DataTable GetDesignations(MySqlConnection _connection,int P_DeptId ,bool forDropDown = false, string _dropdownDescription = "Please Select")
    {
        string sqlQuery = $@"SELECT DISTINCT  hj.Code, hj.FullName  
FROM hr_jobs hj 
INNER JOIN `hr_designationmapping` dm ON dm.`DesignationId` =hj.`Code`
WHERE dm.`PDeptId`={P_DeptId}
ORDER BY hj.FullName ASC";
        var citiesList = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery);

        if (forDropDown)
        {

            DataRow row = citiesList.NewRow();
            row[1] = _dropdownDescription;
            row[0] = "00";
            citiesList.Rows.InsertAt(row, 0);
        }
        return citiesList;

    }

    public static DataTable GetReportToEmployeeList(MySqlConnection _connection, string dept, bool forDropDown = false, string _dropdownDescription = "Rizwan Saadat")
    {
        string sqlQuery = $@"
SELECT e.Emp_no,e.Name AS EmpName  FROM hr_employeepersonaldetail e
INNER JOIN lcs_hr.`hr_employeedepartmentdetails` ed ON e.`EMP_NO`=ed.`Emp_No` AND ed.`ToDate` IS NULL
INNER JOIN lcs_hr.definehierarchy dh ON e.Emp_no = dh.`Emp_no`
WHERE e.`LEFT_DATE` IS NULL AND  ed.DeptCode='{dept}';";
        var reportTo = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery);

        if (forDropDown)
        {

            DataRow row = reportTo.NewRow();
            row[1] = _dropdownDescription;
            row[0] = "00000000003188";
            reportTo.Rows.InsertAt(row, 0);
        }
        return reportTo;

    }

    public static DataTable GetDivision(MySqlConnection _connection,int compID, bool forDropDown = false, string _dropdownDescription = "Please Select")
    {
        string sqlQuery = $@"SELECT `Divisionid`,`Name` FROM `lcs_setup`.`divisions` WHERE `IsDeleted` = 0 AND `IsActive` = 1 AND CompanyID = {compID};";
        var divList = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery);

        if (forDropDown)
        {

            DataRow row = divList.NewRow();
            row[1] = _dropdownDescription;
            row[0] = "0";
            divList.Rows.InsertAt(row, 0);
        }
        return divList;

    }



    public static DataTable GetBussinessUnit(MySqlConnection _connection, bool forDropDown = false, string _dropdownDescription = "Please Select")
    {
        string sqlQuery = @"SELECT bu.`BUID`,bu.`Name` FROM `lcs_setup`.`BusinessUnit` bu WHERE bu.`IsDeleted` =0 ORDER BY bu.`SOrder` ASC;";
        var buList = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery);

        if (forDropDown)
        {

            DataRow row = buList.NewRow();
            row[1] = _dropdownDescription;
            row[0] = "0";
            buList.Rows.InsertAt(row, 0);
        }
        return buList;

    }

    /// <summary>
    /// List of cities
    /// </summary>    
    /// <param name="countryCode">Country Code</param>
    /// <param name="forDropDown">If result set is being used for dropdown binding.</param>
    /// <param name="_dropdownDescription">Optional Description for DropDown</param>
    /// <returns>List of cities</returns>


    public static DataTable GetCities(string countryCode, bool forDropDown = false, string _dropdownDescription = "Please Select")
    {
        string sqlQuery = @"SELECT `Code`,`FullName` FROM `hr_city` WHERE CountryCode=@CountryCode order by `FullName` ";


        DataTable citiesList = null;

        using (var _connection = DAL.GetConnection())
        {

            citiesList = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, new MySqlParameter("@CountryCode", countryCode));

        }

        if (forDropDown)
        {

            DataRow row = citiesList.NewRow();
            row[1] = _dropdownDescription;
            row[0] = "00";
            citiesList.Rows.InsertAt(row, 0);
        }
        return citiesList;

    }
    /// <summary>
    /// List OF Fuel Types
    /// </summary>
    /// <param name="forDropDown">Is the result using for DropDown Binding?</param>
    /// <returns>List OF Fuel Types</returns>
    public static DataTable GetFuelTypes(bool forDropDown = false)
    {
        DataTable fuelTypeList = null;
        using (var _connection = DAL.GetConnection())
        {
            fuelTypeList = DAL.ExecuteDataTable(_connection, CommandType.Text, "SELECT Code,Type FROM hr_fueltype");

        }
        if (forDropDown)
        {

            DataRow row = fuelTypeList.NewRow();
            row[1] = "Please Select";
            row[0] = "00";
            fuelTypeList.Rows.InsertAt(row, 0);
        }

        return fuelTypeList;
    }
    /// <summary>
    /// List OF Fuel Types
    /// </summary>
    /// <param name="_connection">An Open Connection</param>
    /// <param name="forDropDown">Is the result using for DropDown Binding?</param>
    /// <returns>List OF Fuel Types</returns>
    public static DataTable GetFuelTypes(MySqlConnection _connection, bool forDropDown = false)
    {
        var fuleTypeList = DAL.ExecuteDataTable(_connection, CommandType.Text, "SELECT Code,Type FROM hr_fueltype");

        if (forDropDown)
        {

            DataRow row = fuleTypeList.NewRow();
            row[1] = "Please Select";
            row[0] = "00";
            fuleTypeList.Rows.InsertAt(row, 0);
        }

        return fuleTypeList;
    }
    public static string GetWebAppRoot()
    {
        string port = System.Web.HttpContext.Current.Request.ServerVariables["SERVER_PORT"];
        if (port == null || port == "80" || port == "443")
            port = "";
        else
            port = ":" + port;

        string protocol = System.Web.HttpContext.Current.Request.ServerVariables["SERVER_PORT_SECURE"];
        if (protocol == null || protocol == "0")
            protocol = "http://";
        else
            protocol = "https://";

        string sOut = protocol + System.Web.HttpContext.Current.Request.ServerVariables["SERVER_NAME"] + port + System.Web.HttpContext.Current.Request.ApplicationPath;

        if (sOut.EndsWith("/"))
        {
            sOut = sOut.Substring(0, sOut.Length - 1);
        }

        return sOut;
    }

    public static void BindYearDropDown(DropDownList ddl, int previousYears = 5)
    {
        var _years = Enumerable.Range(StateHelper.workingdate.Year - previousYears, previousYears + 1);
        ddl.DataSource = _years;
        ddl.DataBind();
        ddl.SelectedValue = StateHelper.workingdate.Year.ToString();
    }
    public static void BindMonthDropDown(DropDownList ddl, int _month = 12)
    {
        var monthsLists = CultureInfo.CurrentCulture.DateTimeFormat.MonthGenitiveNames
            .Take(_month)
            .Select((month, index) => new
            {
                month,
                index = index + 1
            }).ToArray();
        ddl.DataValueField = "index";
        ddl.DataTextField = "month";
        ddl.DataSource = monthsLists;
        ddl.DataBind();
        ddl.SelectedValue = StateHelper.workingdate.Month.ToString();
    }

    /// <summary>
    /// Deletes Directory with all subdirectories including files.
    /// </summary>
    /// <param name="target_dir">Target Directory</param>
    public static void DeleteDirectory(string target_dir)
    {
        string[] files = Directory.GetFiles(target_dir);
        string[] dirs = Directory.GetDirectories(target_dir);

        foreach (string file in files)
        {
            File.SetAttributes(file, FileAttributes.Normal);
            File.Delete(file);
        }

        foreach (string dir in dirs)
        {
            DeleteDirectory(dir);
        }

        Directory.Delete(target_dir, false);
    }
    /// <summary>
    /// Returns an empty NameValueCollection object for Handling QueryString ..
    /// </summary>
    /// <returns>NameValueCollection</returns>
    public static NameValueCollection GetEmptyQueryString()
    {

        NameValueCollection queryString = HttpUtility.ParseQueryString(string.Empty);
        return queryString;
    }
    /// <summary>
    /// Creates a Thumbnail of the Byte Array of image passed to this function
    /// </summary>
    /// <param name="myImage">Byte Array of Image</param>
    /// <param name="ImageFormat">Enumeration of ImageFormat e.g JPEG,PNG</param>
    /// <param name="thumbWidth">Width of Thumbnail</param>
    /// <param name="thumbHeight">Width of Thumbnail</param>    
    /// <returns>Byte Array of image</returns>
    public static byte[] MakeThumbnailFromBytes(byte[] myImage, System.Drawing.Imaging.ImageFormat ImageFormat, int thumbWidth = 100, int thumbHeight = 100)
    {
        using (MemoryStream ms = new MemoryStream())
        using (System.Drawing.Image thumbnail = System.Drawing.Image.FromStream(new MemoryStream(myImage)).GetThumbnailImage(thumbWidth, thumbHeight, null, new IntPtr()))
        {
            thumbnail.Save(ms, ImageFormat);
            return ms.ToArray();
        }
    }
    /// <summary>
    /// Creates a Thumbnail of the Byte Array of image passed to this function
    /// </summary>
    /// <param name="FilePath">File Path</param>
    /// <param name="ImageFormat">Enumeration of ImageFormat e.g JPEG,PNG</param>
    /// <param name="thumbWidth">Width of Thumbnail</param>
    /// <param name="thumbHeight">Width of Thumbnail</param>    
    /// <returns>Byte Array of image</returns>
    public static byte[] MakeThumbnailFromFile(string FilePath, System.Drawing.Imaging.ImageFormat ImageFormat, int thumbWidth = 100, int thumbHeight = 100)
    {
        using (MemoryStream ms = new MemoryStream())
        using (System.Drawing.Image thumbnail = System.Drawing.Image.FromFile(FilePath).GetThumbnailImage(thumbWidth, thumbHeight, null, new IntPtr()))
        {
            thumbnail.Save(ms, ImageFormat);
            return ms.ToArray();
        }
    }
    /// <summary>
    /// Dumps datatable content to excel file , and returns it's path.
    /// </summary>
    /// <param name="dt">Datatable containing data</param>
    /// <param name="desiredFileName">Desired Excel file name</param>
    /// <returns>Path to the generated Excel file </returns>
    public static string CreateExcel(DataTable dt, string desiredFileName)
    {
        string excelFileName = "";
        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    string exportPath = Path.Combine(Path.GetTempPath(), desiredFileName.GetCustomFileName());

                    excelFileName = exportPath + ".xlsx";
                    wb.Worksheets.Add(dt, "Sheet_1");
                    wb.SaveAs(excelFileName);
                }
            }
        }

        return excelFileName;

    }

    /// <summary>
    /// Dumps converted data from datatable to the stream object.
    /// </summary>
    /// <param name="dt">Datatable containing data</param>
    /// <param name="desiredFileName">Desired Excel file name</param>
    /// <param name="_stream">Empty Stream for dumping converted data</param>
    public static void CreateExcel(DataTable dt, string desiredFileName, Stream _stream)
    {

        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Sheet_1");
                    wb.SaveAs(_stream);
                }
            }
        }
    }

    /// <summary>
    /// Returns Employees current Salary till _fromDate passing.
    /// </summary>
    /// <param name="employee_No">14 character Emp_no</param>
    /// <param name="_fromDate">Current Date</param>
    /// <param name="taxPayableAmount">output TaxPayable Amount</param>
    /// <returns>Returns Employees current Salary till _fromDate passing.</returns>
    public static decimal GetCurrentSalary(MySqlConnection con, string employee_No, DateTime? _fromDate, out decimal taxPayableAmount)
    {
        decimal currentSalary = 0m;
        taxPayableAmount = 0m;
        try
        {
            if (string.IsNullOrEmpty(employee_No))
            {
                throw new ArgumentException("For Current salary calculation Employee No should be provided.");
            }
            if (employee_No.Trim().Length != 14)
            {
                throw new ArgumentException("Invalid Employee No. It's length should be 14.");
            }
            if (!_fromDate.HasValue)
            {
                throw new ArgumentException("For Current salary FromDate should be provided.");
            }


            string currentSalaryQuery = @"SELECT (SELECT `GetCurrentSalary`(@emp_no,NOW())) AS basicSalary,he.AmtCash   FROM hr_employeesalarydetails he where he.emp_no=@emp_no;";
           // string currentSalaryQuery = "SELECT `GetCurrentSalary`(@emp_no,NOW());";
          /*  string oldIncrementsQuery = @"SELECT inc.Type,  SUM(IFNULL( inc.Amount,0))amount FROM hr_increment inc
  WHERE inc.ID=@emp_no and fromDate<=@increAmount GROUP BY inc.type;";*/
            DataSet results = null;

           // results = DAL.ExecuteDataset(con, CommandType.Text, string.Concat(currentSalaryQuery, oldIncrementsQuery), new MySqlParameter[] { new MySqlParameter("@increAmount", _fromDate),
            results = DAL.ExecuteDataset(con, CommandType.Text, currentSalaryQuery, new MySqlParameter[] { 
                new MySqlParameter("@emp_no",employee_No)
                });

            if (results != null)
            {
                if (results.Tables.Count > 0)
                {
                    decimal basicSalary = 0m;
                  /*  decimal oldIncrements = 0m;
                    decimal olddecrements = 0m;*/

                    if (results.Tables[0] != null)
                    {
                        if (results.Tables[0].Rows.Count > 0)
                        {
                            if (!decimal.TryParse(results.Tables[0].Rows[0][0].ToString(), out basicSalary))
                            {
                                basicSalary = 0;
                            }

                            if (!decimal.TryParse(results.Tables[0].Rows[0][1].ToString(), out taxPayableAmount))
                            {
                                taxPayableAmount = 0m;
                            }
                        }
                    }



                    //if (results.Tables[1] != null)
                    //{
                    //    if (results.Tables[1].Rows.Count > 0)
                    //    {
                    //        foreach (DataRow dr in results.Tables[1].Rows)
                    //        {
                    //            if (dr[0].ToString() == "I") oldIncrements = Convert.ToDecimal(dr[1]); else olddecrements = Convert.ToDecimal(dr[1]);
                    //        }
                    //        //if(!decimal.TryParse(results.Tables[1].Rows[0][0].ToString(), out oldIncrements))
                    //        //{
                    //        //    oldIncrements = 0;
                    //        //}
                    //    }
                    //}

                    //if (basicSalary + oldIncrements == 0)
                    //{
                    //    throw new ArgumentException("Employee's salary has not been defined yet.");
                    //}
                    currentSalary = basicSalary; //+ oldIncrements) - olddecrements;
                }
            }
        }
        catch (ArgumentException ex)
        {
            throw ex;
        }
        catch
        {
            throw new ArgumentException("Error calculating current salary for Emp_No : " + employee_No);

        }

        return currentSalary;
    }
    public static decimal GetCurrentSalary(MySqlConnection con, string employee_No, DateTime _fromDate, out decimal taxPayableAmount, out string paymentmode)
    {
        decimal currentSalary = 0m;
        taxPayableAmount = 0m;
        paymentmode = "";
        try
        {
            if (string.IsNullOrEmpty(employee_No))
            {
                throw new ArgumentException("For Current salary calculation Employee No should be provided.");
            }
            if (employee_No.Trim().Length != 14)
            {
                throw new ArgumentException("Invalid Employee No. It's length should be 14.");
            }
            if (_fromDate < Convert.ToDateTime("2000/01/01"))
            {
                throw new ArgumentException("For Current salary FromDate should be provided.");
            }


            string currentSalaryQuery = @"SELECT (
  CASE 
    WHEN @increAmount<=he.EffectiveFrom  THEN he.SalaryAmount
    WHEN @increAmount>he.EffectiveFrom  THEN he.IncrementAmount
    ELSE NULL
  END 
  ) AS basicSalary,he.AmtCash,he.Current_Flag   FROM hr_employeesalarydetails he
where he.emp_no=@emp_no
;";

            string oldIncrementsQuery = @"SELECT inc.Type,  SUM(IFNULL( inc.Amount,0)) amount FROM hr_increment inc
  WHERE inc.ID=@emp_no and inc.IncStatusID=2 and fromDate<=@increAmount GROUP BY inc.type;";
            DataSet results = null;

            results = DAL.ExecuteDataset(con, CommandType.Text, string.Concat(currentSalaryQuery, oldIncrementsQuery),
                new MySqlParameter[] {
                    new MySqlParameter("@increAmount", _fromDate.ToString("yyyy/MM/dd")),
                    new MySqlParameter("@emp_no",employee_No)
                });

            if (results != null)
            {
                decimal basicSalary = 0m;
                decimal oldIncrements = 0m;
                decimal olddecrements = 0m;
                if (results.Tables.Count > 0)
                {


                    if (results.Tables[0].Rows.Count > 0)
                    {
                        if (!decimal.TryParse(results.Tables[0].Rows[0][0].ToString(), out basicSalary))
                        {
                            basicSalary = 0;
                        }


                        if (!decimal.TryParse(results.Tables[0].Rows[0][1].ToString(), out taxPayableAmount))
                        {
                            taxPayableAmount = 0m;
                        }
                        paymentmode = results.Tables[0].Rows[0][2].ToString();
                    }
                    if (results.Tables[1].Rows.Count > 0)
                    {
                        foreach (DataRow dr in results.Tables[1].Rows)
                        {
                            if (dr[0].ToString() == "I") oldIncrements = Convert.ToDecimal(dr[1]); else olddecrements = Convert.ToDecimal(dr[1]);
                        }
                        //if (!decimal.TryParse(results.Tables[1].Rows[0][0].ToString(), out oldIncrements))
                        //{
                        //    oldIncrements = 0;
                        //}
                    }

                    currentSalary = (basicSalary + oldIncrements) - olddecrements;

                }
            }
        }
        catch
        {
            throw new ArgumentException("Error calculating current salary for Emp_No : " + employee_No);

        }

        return currentSalary;
    }


    /// <summary>
    /// Get List of days for which are holidays in give year and month EmployeeWise
    /// </summary>
    /// <param name="con">Open MySqlConnection</param>
    /// <param name="year">Year </param>
    /// <param name="month">Month</param>
    /// /// <param name="emp_no">emp_no (optional)</param>
    /// <param name="excludeSundays">Whether to include Sundays or Not</param>
    /// <returns>Get List of days for which are holidays in give year and month EmployeeWise</returns>
    public static List<int> GetListOfHolidaysEmployeeWise(MySqlConnection con, int year, int month, string emp_no = "", bool excludeSundays = false)
    {
        List<int> _HolidaysList = new List<int>();

        string sqlQuery = @"SELECT
  ho.FromDate,
  ho.ToDate
FROM hr_gazetted_holidays ho
WHERE YEAR = @year AND MONTH = @month AND Holiday_flag = 'All'
GROUP BY YEAR,
         MONTH,DAY(ho.FromDate)
UNION DISTINCT
SELECT
  hol.FromDate,
  hol.ToDate
FROM hr_gazetted_holidays hol
  INNER JOIN hr_department hd
    ON hol.Holiday_flag = hd.city_id
  INNER JOIN hr_employeedepartmentdetails he
    ON hd.Code = he.DeptCode
WHERE hol.YEAR = @year AND hol.MONTH = @month AND he.Emp_No = @emp_no AND he.ToDate IS NULL
GROUP BY YEAR,
         MONTH,DAY(hol.FromDate)";
        List<MySqlParameter> _params = new List<MySqlParameter>() { 
        
        new MySqlParameter("@year",year),
        new MySqlParameter("@month",month),
        new MySqlParameter("@emp_no",emp_no.Trim())        
        };

        var fetchedHolidays = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());



        if (fetchedHolidays != null)
        {
            foreach (DataRow row in fetchedHolidays.Rows)
            {
                if (excludeSundays)
                    _HolidaysList.AddRange(LCS.GetListOfDaysExcludingWeekDay(row.Field<DateTime>("ToDate"),
                        row.Field<DateTime>("FromDate"),
                        DayOfWeek.Sunday));
                else
                {
                    _HolidaysList.AddRange(GetListOfDays(row.Field<DateTime>("ToDate"),
                     row.Field<DateTime>("FromDate")));
                }

            }

        }

        return _HolidaysList;
    }


    /// <summary>
    /// List of rows of days for which are holidays in give year and month EmployeeWise
    /// </summary>
    /// <param name="con">Open MySqlConnection</param>
    /// <param name="year">Year </param>
    /// <param name="month">Month</param>
    /// /// <param name="emp_no">emp_no (optional)</param>
    /// <param name="excludeSundays">Whether to include Sundays or Not</param>
    /// <returns>List of rows of days for which are holidays in give year and month EmployeeWise</returns>
    public static DataTable GetHolidaysEmployeeWise(MySqlConnection con, int year, int month, string emp_no = "", bool excludeSundays = true)
    {


        string sqlQuery = @"SELECT
  ho.FromDate,
  ho.ToDate
FROM hr_gazetted_holidays ho
WHERE YEAR = @year AND MONTH = @month AND Holiday_flag = 'All'
GROUP BY YEAR,
         MONTH,DAY(ho.FromDate)
UNION DISTINCT
SELECT
  hol.FromDate,
  hol.ToDate
FROM hr_gazetted_holidays hol
  INNER JOIN hr_department hd
    ON hol.Holiday_flag = hd.city_id
  INNER JOIN hr_employeedepartmentdetails he
    ON hd.Code = he.DeptCode
WHERE hol.YEAR = @year AND hol.MONTH = @month AND he.Emp_No = @emp_no AND he.ToDate IS NULL
GROUP BY YEAR,
         MONTH,DAY(hol.FromDate)";
        List<MySqlParameter> _params = new List<MySqlParameter>() { 
        
        new MySqlParameter("@year",year),
        new MySqlParameter("@month",month),
        new MySqlParameter("@emp_no",emp_no.Trim())        
        };

        var fetchedHolidays = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());


        return fetchedHolidays;
    }



    /// <summary>
    /// Get List of days for which are holidays in give year and month departmentWise
    /// </summary>
    /// <param name="con">Open MySqlConnection</param>
    /// <param name="year">Year </param>
    /// <param name="month">Month</param>
    /// /// <param name="departmentCode">Department No (optional)</param>
    /// <param name="excludeSundays">Whether to include Sundays or Not</param>
    /// <returns>Get List of days for which are holidays in give year and month departmentWise</returns>
    public static List<int> GetListOfHolidaysDepartmentWise(MySqlConnection con, int year, int month, string departmentCode = "", bool excludeSundays = true)
    {
        List<int> _HolidaysList = new List<int>();

        string sqlQuery = @"SELECT
  ho.FromDate,
  ho.ToDate
FROM hr_gazetted_holidays ho
WHERE YEAR = @year AND MONTH = @month AND Holiday_flag = 'All'
GROUP BY YEAR,
         MONTH,DAY(ho.FromDate)
UNION DISTINCT
SELECT
  hol.FromDate,
  hol.ToDate
FROM hr_gazetted_holidays hol
  INNER JOIN hr_department hd
    ON hol.Holiday_flag = hd.city_id  
WHERE hol.YEAR = @year AND hol.MONTH = @month AND hd.Code=@departmentCode
GROUP BY YEAR,
         MONTH,DAY(hol.FromDate)";
        List<MySqlParameter> _params = new List<MySqlParameter>() { 
        
        new MySqlParameter("@year",year),
        new MySqlParameter("@month",month),
        new MySqlParameter("@departmentCode",departmentCode.Trim())        
        };

        var fetchedHolidays = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());



        if (fetchedHolidays != null)
        {
            foreach (DataRow row in fetchedHolidays.Rows)
            {
                if (excludeSundays)
                    _HolidaysList.AddRange(LCS.GetListOfDaysExcludingWeekDay(row.Field<DateTime>("ToDate"),
                        row.Field<DateTime>("FromDate"),
                        DayOfWeek.Sunday));
                else
                {
                    _HolidaysList.AddRange(GetListOfDays(row.Field<DateTime>("ToDate"),
                     row.Field<DateTime>("FromDate")));
                }

            }

        }

        return _HolidaysList;
    }


    /// <summary>
    /// List of rows of days for which are holidays in give year and month departmentWise
    /// </summary>
    /// <param name="con">Open MySqlConnection</param>
    /// <param name="year">Year </param>
    /// <param name="month">Month</param>
    /// /// <param name="departmentCode">Department No (optional)</param>
    /// <param name="excludeSundays">Whether to include Sundays or Not</param>
    /// <returns>List of rows of days for which are holidays in give year and month departmentWise</returns>
    public static DataTable GetHolidaysDepartmentWise(MySqlConnection con, int year, int month, string departmentCode = "", bool excludeSundays = true)
    {
        List<int> _HolidaysList = new List<int>();

        string sqlQuery = @"SELECT
  ho.FromDate,
  ho.ToDate
FROM hr_gazetted_holidays ho
WHERE YEAR = @year AND MONTH = @month AND Holiday_flag = 'All'
GROUP BY YEAR,
         MONTH,DAY(ho.FromDate)
UNION DISTINCT
SELECT
  hol.FromDate,
  hol.ToDate
FROM hr_gazetted_holidays hol
  INNER JOIN hr_department hd
    ON hol.Holiday_flag = hd.city_id  
WHERE hol.YEAR = @year AND hol.MONTH = @month AND hd.Code=@departmentCode
GROUP BY YEAR,
         MONTH,DAY(hol.FromDate)";
        List<MySqlParameter> _params = new List<MySqlParameter>() { 
        
        new MySqlParameter("@year",year),
        new MySqlParameter("@month",month),
        new MySqlParameter("@departmentCode",departmentCode.Trim())        
        };

        var fetchedHolidays = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());
        return fetchedHolidays;
    }

    /// <summary>
    /// Checking Whether the url is valid or not
    /// </summary>
    /// <param name="url"></param>
    /// <returns>True if valid URL</returns>
    public static bool CheckUrlExistence(string url)
    {
        try
        {
            using (var client = new MyClient())
            {
                client.HeadOnly = true;
                // fine, no content downloaded
                string s1 = client.DownloadString(url);
                return true;
            }

        }
        catch (Exception)
        {

            return false;
        }
        //return false;
    }




    /// <summary>
    /// Redirect to destination URL with Return URL in querystring
    /// </summary>
    /// <param name="redirectPath">Redirect URL</param>
    /// <param name="Request">Page Request Object</param>
    /// <returns>Complete URL with QueryString</returns>
    public static string GetRedirectUrl(string redirectPath, HttpRequest Request)
    {
        var queryString = LCS.GetEmptyQueryString();
        queryString.Add("redirectUrl", Request.Url.AbsoluteUri);
        return string.Concat(redirectPath, "?", queryString.ToString());
    }


    public static void CreateConstraint(DataSet dataSet, string keyName,
    string parentTableName, string childTableName, string parentColumnName, string childColumnName,
        Rule deleteRule = Rule.None, Rule updateRule = Rule.None, AcceptRejectRule acceptRejectRule = AcceptRejectRule.None)
    {
        // Declare parent column and child column variables.
        DataColumn parentColumn;
        DataColumn childColumn;
        ForeignKeyConstraint foreignKeyConstraint;

        // Set parent and child column variables.
        parentColumn = dataSet.Tables[parentTableName].Columns[parentColumnName];
        childColumn = dataSet.Tables[childTableName].Columns[childColumnName];
        foreignKeyConstraint = new ForeignKeyConstraint
           (keyName, parentColumn, childColumn);


        foreignKeyConstraint.DeleteRule = deleteRule;
        foreignKeyConstraint.UpdateRule = updateRule;
        foreignKeyConstraint.AcceptRejectRule = acceptRejectRule;

        // Add the constraint, and set EnforceConstraints to true.
        dataSet.Tables[parentTableName].Constraints.Add(foreignKeyConstraint);
        dataSet.EnforceConstraints = true;
    }
    public static string CreateID(UInt64 primaryKey, UInt64 keyLength)
    {

        string prefixZeros = "";

        var length = Convert.ToInt32(keyLength) - Convert.ToString(primaryKey).Length;
        for (int i = 0; i < length; i++)
        {
            prefixZeros += "0";
        }
        return prefixZeros + primaryKey;


    }
    /// <summary>
    /// Validates ConnectionString for connection Connectivity.
    /// </summary>
    /// <param name="connectionString">ConnectionString for connecting to server</param>
    /// <returns>bool -> IsConnection is valid??</returns>
    public static bool ValidteConnection(string connectionString)
    {
        bool isValid = false;
        try
        {
            using (var con = new MySqlConnection(connectionString))
            {
                con.Open();
                con.Close();
                isValid = true;
            }

        }
        catch
        {

            isValid = false;
        }
        return isValid;
    }
    public static void TabkeDbBakUp(MySqlConnection serverConnection)
    {
        try
        {
            string databaseName = serverConnection.Database;
            string fileName = CreateDataBaseBackUpFileName(databaseName);

            if (File.Exists(fileName))
            {
                File.Delete(fileName);
            }

            using (MySqlCommand cmd = new MySqlCommand())
            {
                using (MySqlBackup mb = new MySqlBackup(cmd))
                {

                    cmd.Connection = serverConnection;

                    mb.ExportToFile(fileName);

                }
            }

        }
        catch (Exception ex)
        {

            throw new ArgumentException("Error while taking database backup.", ex);
        }
    }

    /// <summary>
    /// Copies backStream to MemoryStream Passed
    /// </summary>
    /// <param name="serverConnection">MySqlConnection</param>
    /// <param name="memoryStream">MemoryStream for storing BackUp Stream</param>
    public static void TabkeDbBakUp(MySqlConnection serverConnection, MemoryStream memoryStream)
    {
        try
        {

            using (MySqlCommand cmd = new MySqlCommand())
            {
                using (MySqlBackup mb = new MySqlBackup(cmd))
                {
                    cmd.Connection = serverConnection;
                    mb.ExportToMemoryStream(memoryStream, true);

                }
            }

        }
        catch (Exception ex)
        {

            throw new ArgumentException("Error while taking database backup.", ex);
        }
    }
    /// <summary>
    /// Returns SqlBackUp FileName
    /// </summary>
    /// <param name="dataBaseName"> DataBse Name</param>
    /// <returns>string --->Returns SqlBackUP FileName</returns>
    public static string CreateDataBaseBackUpFileName(string dataBaseName)
    {

        string fileName = HttpContext.Current.Server.MapPath(Path.Combine(@"~\DbBackups\", string.Format("{0}_{1}_by_{2}.sql", dataBaseName, DateTime.Now.ToString("dd-MM-yyyy HH-mm-ss").GetCustomFileName(), StateHelper.username)));

        return fileName;
    }


    /// <summary>
    /// Checks whether Employee exists or not (Excluding its status)
    /// </summary>
    /// <param name="empName">Employee Name</param>
    /// <param name="emp_No">Employee No</param>
    /// <returns>Checks whether Employee exists or not (Excluding its status)</returns>
    public static bool CheckEmployeeExistence(string empName, string emp_No)
    {

        bool ifExists = false;
        string sqlQuery = @"SELECT 1 FROM hr_employeepersonaldetail emp
  WHERE emp.EMP_NO=@emp_no AND emp.NAME=@Name AND emp.EMP_STATUS <> 'I'";
        List<MySqlParameter> _params = new List<MySqlParameter>() { 
        
        new MySqlParameter("@Name",empName),
        new MySqlParameter("@emp_no",emp_No)
        };
        using (var con = DAL.GetConnection())
        {
            var queryResult = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, _params.ToArray());
            if (queryResult != DBNull.Value)
            {
                if (queryResult != null)
                {
                    int testInt;
                    if (int.TryParse(queryResult.ToString(), out testInt))
                    {
                        ifExists = true;
                    }
                }
            }

        }

        return ifExists;
    }

    public static bool CheckEmployeeExistencePenalty(string empName, string emp_No)
    {

        bool ifExists = false;
        string sqlQuery = @"SELECT 1 FROM hr_employeepersonaldetail emp
  WHERE emp.EMP_NO=@emp_no AND emp.NAME=@Name";
        List<MySqlParameter> _params = new List<MySqlParameter>() {

        new MySqlParameter("@Name",empName),
        new MySqlParameter("@emp_no",emp_No)
        };
        using (var con = DAL.GetConnection())
        {
            var queryResult = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, _params.ToArray());
            if (queryResult != DBNull.Value)
            {
                if (queryResult != null)
                {
                    int testInt;
                    if (int.TryParse(queryResult.ToString(), out testInt))
                    {
                        ifExists = true;
                    }
                }
            }

        }

        return ifExists;
    }
    /// <summary>
    /// Checks whether Employee exists or not (Active and in Actives both)
    /// </summary>
    /// <param name="empName">Employee Name</param>
    /// <param name="emp_No">Employee No</param>
    /// <returns>Checks whether Employee exists or not (Excluding its status)</returns>
    public static bool CheckEmployeeExistenceInactive(string empName, string emp_No)
    {

        bool ifExists = false;
        string sqlQuery = @"SELECT 1 FROM hr_employeepersonaldetail emp
  WHERE emp.EMP_NO=@emp_no AND emp.NAME=@Name";
        List<MySqlParameter> _params = new List<MySqlParameter>() { 
        
        new MySqlParameter("@Name",empName),
        new MySqlParameter("@emp_no",emp_No)
        };
        using (var con = DAL.GetConnection())
        {
            var queryResult = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, _params.ToArray());
            if (queryResult != DBNull.Value)
            {
                if (queryResult != null)
                {
                    int testInt;
                    if (int.TryParse(queryResult.ToString(), out testInt))
                    {
                        ifExists = true;
                    }
                }
            }

        }

        return ifExists;
    }

    /// <summary>
    /// List of employees in department mentioned
    /// </summary>
    /// <param name="con">An open connection</param>
    /// <param name="fromDate">Mentioned Date</param>
    /// <param name="deptCode">Department Code</param>
    /// <returns>List of employees in department mentioned</returns>
    public static List<string> GetCurrentDepartmentEmployees(MySqlConnection con, DateTime fromDate, string deptCode)
    {
        List<string> employees = new List<string>();

        string sqlQuery = @"SELECT DISTINCT deptDepts.Emp_No FROM hr_employeedepartmentdetails deptDepts
WHERE @paramDate BETWEEN deptDepts.FromDate AND IFNULL(deptDepts.ToDate,NOW()) AND deptDepts.DeptCode=@DeptCode";


        List<MySqlParameter> _params = new List<MySqlParameter>() { 
        
        new MySqlParameter("@DeptCode",deptCode),
        new MySqlParameter("@paramDate",fromDate)
        };
        var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());
        if (resultSet != null)
        {
            if (resultSet.Rows.Count > 0)
            {
                foreach (DataRow _datarow in resultSet.Rows)
                {
                    employees.Add(_datarow[0].ToString());
                }
            }
        }
        return employees;
    }
    public static Dictionary<string, string> GetCurrentDepartmentEmployeesWithLoc(MySqlConnection con, DateTime fromDate, int pDeptID,int subDeptID)
    {
        Dictionary<string, string> employees = new Dictionary<string, string>();
        //List<string> employees = new List<string>();

        string sqlQuery = @"SELECT DISTINCT deptDepts.Emp_No ,p.`P_CITY_CODE`
FROM hr_employeedepartmentdetails deptDepts 
INNER JOIN `hr_subdepartment` hd ON deptDepts.DeptCode = hd.SDID
INNER JOIN `hr_employeepersonaldetail` p ON p.`EMP_NO` =  deptDepts.`Emp_No`   AND p.`LEFT_DATE` IS NULL
WHERE @paramDate BETWEEN deptDepts.FromDate AND IFNULL(deptDepts.ToDate,DATE_ADD(Now(), INTERVAL 100 YEAR)) "; 
if (pDeptID != 0)
            {

                sqlQuery += " AND hd.`ParentID` = " + pDeptID + " ";
            }
            if (subDeptID != 0)
            {

                sqlQuery += " AND hd.`SDID` =  " + subDeptID + " ";
            }



        List<MySqlParameter> _params = new List<MySqlParameter>() { 
        
       
        new MySqlParameter("@paramDate",fromDate)
        };
        var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());
        if (resultSet != null)
        {
            if (resultSet.Rows.Count > 0)
            {
                foreach (DataRow _datarow in resultSet.Rows)
                {
                    employees.Add(_datarow[0].ToString(), _datarow[1].ToString());
                }
            }
        }
        return employees;

    }
    public static DataTable GetBanks()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("id");
        dt.Columns.Add("value");

        string[] banklist = { "First Women Bank",
"National Bank of Pakistan",
"Sindh Bank Limited",
"The Bank of Khyber",
"The Bank of Punjab",
"Allied Bank",
"Askari Bank",
"Bank Alfalah",
"Bank Al Habib",
"Faysal Bank",
"Habib Bank",
"Habib Metropolitan Bank",
"JS Bank",
"MCB Bank",
"NIB Bank",
"SAMBA Bank",
"SILKBANK",
"Soneri Bank",
"Standard Chartered Bank",
"Summit Bank",
"United Bank",
"AlBaraka Bank",
"Bank Islami",
"Burj Bank",
"Dubai Islamic Bank",
"Meezan Bank",
"Tameer Micro Finance Bank"};
        int i = 1;
        foreach (var item in banklist)
        {
            dt.Rows.Add(i, item);
            i++;

        }
        dt.DefaultView.Sort = dt.Columns[1].ToString() + " asc";

        DataRow row = dt.NewRow();
        row[1] = "<- Please Select ->";
        row[0] = "0";
        dt.Rows.InsertAt(row, 0);
        return dt;

    }

    /// <summary>
    /// List Of Asset Attribute
    /// </summary>
    /// <param name="_connection">An Open Connection</param>
    /// <param name="forDropDown">Is the result using for DropDown Binding?</param>
    /// <returns>List Asset Attribute</returns>
    public static DataTable GetAssetAttributesList(MySqlConnection _connection, bool forDropDown = false)
    {
        var assetTypeList = DAL.ExecuteDataTable(_connection, CommandType.Text, "SELECT assStr.Code,assStr.Description FROM hr_assetstructure assStr");

        if (forDropDown)
        {

            DataRow row = assetTypeList.NewRow();
            row[1] = "Please select asset type";
            row[0] = "00";
            assetTypeList.Rows.InsertAt(row, 0);
        }

        return assetTypeList;
    }

    /// <summary>
    /// Function will export datatable object content to Exccel file
    /// </summary>
    /// <param name="customDataTable">Datatable to export</param>
    /// <param name="Response">Page response</param>
    /// <param name="desiredFileName">excelFileName</param>
    /// <param name="Context">Application context object</param>
    public static void ExportToExcel(DataTable customDataTable, HttpResponse Response, string desiredFileName, HttpContext Context)
    {
        Response.ClearHeaders();
        Response.Buffer = true;
        Response.Charset = "";
        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        Response.AddHeader("content-disposition", "attachment;filename=" + desiredFileName + ".xlsx");
        Response.ContentEncoding = Encoding.UTF8;
        using (MemoryStream _memoryStream = new MemoryStream())
        {
            LCS.CreateExcel(customDataTable, desiredFileName, _memoryStream);
            Response.BinaryWrite(_memoryStream.ToArray());

            Response.Flush();
            //Response.End();
            Response.SuppressContent = true;
            Context.ApplicationInstance.CompleteRequest();
        }
    }
    public static bool checkappsession(string userid)
    {
        if (!string.IsNullOrEmpty(Convert.ToString(HttpContext.Current.Application["usr_" + userid])))
        {
            if (!HttpContext.Current.Application["usr_" + userid].Equals(HttpContext.Current.Session.SessionID))
            {
                return false;
            }
        }
        else
        {
            return false;
        }
        return true;
    }


    public static bool CheckInactiveEmployeeCityWise(string empName, string emp_No)
    {
        bool ifExists = false;
        //        string sqlQuery = @"SELECT
        //  1
        //FROM hr_employeepersonaldetail e
        //  INNER JOIN hr_employeedepartmentdetails deptDet
        //    ON e.emp_no = deptDet.emp_no
        //  INNER JOIN hr_department dept
        //    ON deptDet.DeptCode = dept.Code
        //WHERE deptDet.ToDate IS NULL AND e.LEFT_DATE IS NULL AND e.EMP_STATUS = 'I'
        // AND e.P_CITY_CODE IN (" + StateHelper.usercities + ")";


        string sqlQuery = @"SELECT 1
FROM hr_employeepersonaldetail e INNER JOIN hr_employeedepartmentdetails deptDet ON e.EMP_NO = deptDet.Emp_No 
INNER JOIN hr_department dept ON deptDet.DeptCode = dept.Code where deptDet.ToDate IS NULL and e.LEFT_DATE IS NULL AND e.dual_job_approve='N' AND e.emp_no=@emp_no AND e.P_CITY_CODE IN (" + StateHelper.usercities + ")";
        List<MySqlParameter> _params = new List<MySqlParameter>() { 
        new MySqlParameter("@Name",empName),
        new MySqlParameter("@emp_no",emp_No)
        };
        using (var con = DAL.GetConnection())
        {
            var queryResult = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, _params.ToArray());
            if (queryResult != DBNull.Value)
            {
                if (queryResult != null)
                {
                    int testInt;
                    if (int.TryParse(queryResult.ToString(), out testInt))
                    {
                        ifExists = true;
                    }
                }
            }
        }
        ifExists = true;
        return ifExists;
    }
    public static bool CheckAssetExistence(string assetDescription, string assetCode)
    {
        bool ifExists = false;
        string sqlQuery = @"SELECT 1 FROM hr_companyassets 
WHERE CODE=@code AND NAME=@Name limit 1";
        List<MySqlParameter> _params = new List<MySqlParameter>() { 
        new MySqlParameter("@Name",assetDescription),
        new MySqlParameter("@code",assetCode)
        };
        using (var con = DAL.GetConnection())
        {
            var queryResult = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, _params.ToArray());
            if (queryResult != DBNull.Value)
            {
                if (queryResult != null)
                {
                    int testInt;
                    if (int.TryParse(queryResult.ToString(), out testInt))
                    {
                        ifExists = true;
                    }
                }
            }
        }
        return ifExists;
    }
    public static string GetAttendanceStatus(string empNo, DateTime attendanceDay)
    {
        string _Status = string.Empty;
        string inStatus = "";
        string outStatus = "";
        try
        {
            DataTable dt = LCS.GetEmployeeShift(empNo, DAL.GetConnection());
            if (dt != null)
            {
                if (dt.Rows.Count == 1)
                {
                    TimeSpan? Start_Time = null;
                    TimeSpan? End_Time = null;
                    TimeSpan? Grace_Time_IN = null;
                    TimeSpan? Grace_Time_OUT = null;
                    TimeSpan? Begin_IN = null;
                    TimeSpan? End_IN = null;
                    TimeSpan? Begin_OUT = null;
                    TimeSpan? End_OUT = null;
                    if (!dt.Rows[0].IsNull("Start_Time"))
                    {
                        Start_Time = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("Start_Time");
                    }
                    else
                    {
                        throw new ArgumentException("Start time cannot be null");
                    }
                    if (!dt.Rows[0].IsNull("End_Time"))
                    {
                        End_Time = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("End_Time");
                    }
                    else
                    {
                        throw new ArgumentException("End time cannot be null");
                    }
                    if (!dt.Rows[0].IsNull("Grace_Time_IN"))
                    {
                        Grace_Time_IN = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("Grace_Time_IN");
                    }
                    else
                    {
                        throw new ArgumentException("Grace time in cannot be null");
                    }
                    if (!dt.Rows[0].IsNull("Grace_Time_OUT"))
                    {
                        Grace_Time_OUT = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("Grace_Time_OUT");
                    }
                    else
                    {
                        throw new ArgumentException("Grace time out cannot be null");
                    }
                    if (!dt.Rows[0].IsNull("Begin_IN"))
                    {
                        Begin_IN = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("Begin_IN");
                    }
                    else
                    {
                        throw new ArgumentException("Begin in time cannot be null");
                    }
                    if (!dt.Rows[0].IsNull("End_IN"))
                    {
                        End_IN = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("End_IN");
                    }
                    else
                    {
                        throw new ArgumentException("End in time cannot be null");
                    }
                    if (!dt.Rows[0].IsNull("Begin_OUT"))
                    {
                        Begin_OUT = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("Begin_OUT");
                    }
                    else
                    {
                        throw new ArgumentException("Begin out time cannot be null");
                    }
                    if (!dt.Rows[0].IsNull("End_OUT"))
                    {
                        End_OUT = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("End_OUT");
                    }
                    else
                    {
                        throw new ArgumentException("End out time cannot be null");
                    }
                    DataTable attendanceLog = LCS.GetEmpAttendanceLog(empNo, attendanceDay, DAL.GetConnection());
                    if (attendanceLog != null)
                    {
                        if (attendanceLog.Rows.Count > 0)
                        {
                            var filterByDay = from t in attendanceLog.AsEnumerable()
                                              group t by new DateTime(t.Field<DateTime>("CHECKTIME").Year, t.Field<DateTime>("CHECKTIME").Month, t.Field<DateTime>("CHECKTIME").Day) into g
                                              select g;
                            foreach (var day in filterByDay)
                            {
                                if (day.IsAny())
                                {
                                    if (day.Count() == 2)
                                    {
                                        var daylist = day.ToArray();
                                        DateTime _inTime = daylist[0].Field<DateTime>("CHECKTIME");
                                        DateTime _outTime = daylist[1].Field<DateTime>("CHECKTIME");
                                        if (_inTime.TimeOfDay <= End_IN && _inTime.TimeOfDay >= Begin_IN)
                                        {
                                            if ((Start_Time + Grace_Time_IN) < _inTime.TimeOfDay)
                                            {
                                                inStatus = "L";
                                            }
                                            else
                                            {
                                                inStatus = "N";
                                                //return "N";
                                                //newDataRow[_inTime.Day + "_" + "3"] = ShiftFlags.Normal;
                                            }

                                        }
                                        else
                                        {
                                            /* If not in range(i-e begin in and end in time) than no need to check the out timing */
                                            // return "RA";
                                            inStatus = "RA";

                                            //ruleAbsents++;
                                            //newDataRow[_outTime.Day + "_" + "3"] = ShiftFlags.RuleAbsent;

                                        }


                                        /* Checking for Out */
                                        if (_outTime.TimeOfDay <= End_OUT && _outTime.TimeOfDay >= Begin_OUT)
                                        {
                                            if ((End_Time - Grace_Time_OUT) >= _outTime.TimeOfDay)
                                            {
                                                outStatus = "E";
                                                //return "E";
                                                //early++;
                                                //newDataRow[_outTime.Day + "_" + "4"] = ShiftFlags.Early;
                                            }
                                            else
                                            {
                                                outStatus = "N";
                                                //return "N";
                                                //newDataRow[_outTime.Day + "_" + "4"] = ShiftFlags.Normal;
                                            }

                                        }
                                        else
                                        {
                                            outStatus = "NO";
                                            //return "NO";
                                            //notOut++;
                                            //newDataRow[_outTime.Day + "_" + "4"] = ShiftFlags.NotOut;
                                        }


                                    }
                                    else if (day.Count() == 1)
                                    {
                                        var daylist = day.ToArray();
                                        DateTime thumpTime = daylist[0].Field<DateTime>("CHECKTIME");



                                        //if(thumpTime.TimeOfDay <= new TimeSpan(12, 0, 0))
                                        //{
                                        //    newDataRow[thumpTime.Day + "_" + "1"] = thumpTime.TimeOfDay.ToString(@"hh\:mm");
                                        //}
                                        //else if(thumpTime.TimeOfDay > new TimeSpan(12, 0, 0))
                                        //{
                                        //    newDataRow[thumpTime.Day + "_" + "2"] = thumpTime.TimeOfDay.ToString(@"hh\:mm");
                                        //}
                                        /* Checking for In */
                                        if (thumpTime.TimeOfDay <= End_IN && thumpTime.TimeOfDay >= Begin_IN)
                                        {
                                            if ((Start_Time + Grace_Time_IN) < thumpTime.TimeOfDay)
                                            {
                                                inStatus = "L";
                                                outStatus = "NO";
                                                //    return "L";
                                                //late++;
                                                //newDataRow[thumpTime.Day + "_" + "3"] = ShiftFlags.Late;
                                                //newDataRow[thumpTime.Day + "_" + "4"] = ShiftFlags.NotOut;
                                            }
                                            else
                                            {
                                                inStatus = "N";
                                                outStatus = "NO";
                                                //return "N";
                                                //newDataRow[thumpTime.Day + "_" + "3"] = ShiftFlags.Normal;
                                                //newDataRow[thumpTime.Day + "_" + "4"] = ShiftFlags.NotOut;
                                            }

                                            //notOut++;



                                        }
                                        else
                                        {
                                            /* If not in range(i-e begin in and end in time) than no need to check the out timing */

                                            //ruleAbsents++;
                                            inStatus = "RA";

                                            if (thumpTime.TimeOfDay <= new TimeSpan(12, 0, 0))
                                            {
                                                inStatus = "RA";
                                                outStatus = "NO";
                                                //return "RA";

                                                //newDataRow[thumpTime.Day + "_" + "3"] = ShiftFlags.RuleAbsent;
                                                //newDataRow[thumpTime.Day + "_" + "4"] = ShiftFlags.NotOut;
                                                //notOut++;

                                            }
                                            else if (thumpTime.TimeOfDay > new TimeSpan(12, 0, 0))
                                            {
                                                inStatus = "NI";
                                                outStatus = "RA";
                                                //return "RA";

                                                //newDataRow[thumpTime.Day + "_" + "3"] = ShiftFlags.NotIn;
                                                //newDataRow[thumpTime.Day + "_" + "4"] = ShiftFlags.RuleAbsent;
                                            }

                                            continue;
                                        }

                                    }

                                }
                            }
                        }

                        else
                        {
                            return "A-A";
                        }

                    }
                    else
                    {
                        return "A-A";
                    }


                }
                else
                {
                    throw new ArgumentException(string.Format("No shift has been defined for employee no (0)", empNo));
                }
            }
            else
            {
                throw new ArgumentException(string.Format("No shift has been defined for employee no (0)", empNo));
            }

        }
        catch (Exception)
        {

            _Status = string.Concat(inStatus, "-", outStatus);
        }
        return string.Concat(inStatus, "-", outStatus);
    }

    /// <summary>
    /// For Fetching attendance log of the given attendance day
    /// </summary>
    /// <param name="empNo">Employee No (14 characters)</param>
    /// <param name="attendanceDay">Day Calulation</param>
    /// <param name="con">Open Connection</param>
    /// <returns>Attendance Log</returns>
    private static DataTable GetEmpAttendanceLog(string empNo, DateTime attendanceDay, MySqlConnection con)
    {
        DataTable resultSet = null;
        string sqlQuery = "";
        List<MySqlParameter> _params = new List<MySqlParameter>(){
        
        new MySqlParameter("@year",attendanceDay.Year),
        new MySqlParameter("@month",attendanceDay.Month),
        new MySqlParameter("@day",attendanceDay.Day),
        new MySqlParameter("@emp_no", empNo)

        };


        // 04-Aug-2016 (B/C Status Column)       
        //        sqlQuery = @"SELECT  
        //  empatt.CHECKTIME
        //FROM hr_employeeattendance empatt  
        //WHERE YEAR(empatt.`CHECKTIME`) = @year
        //AND MONTH(empatt.`CHECKTIME`) = @month AND DAY(empatt.CHECKTIME)=@day and empatt.emp_no = @emp_no;";
        sqlQuery = @"
SELECT
  empatt.CHECKTIME
FROM hr_employeeattendance empatt
WHERE empatt.status <> 'D' 
  AND empatt.Year = @year 
  AND empatt.Month = @month 
  AND empatt.Day = @day 
  AND empatt.emp_no = @emp_no;
";

        resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());

        return resultSet;
    }
    /// <summary>
    /// Returns the status of the rule applied to the attendanceDay
    /// <para>"L" Late</para>
    /// <para>"RA" Rule Abset</para>
    /// <para>"N" Normal</para>
    /// <para>"NI" Not In</para>
    /// <para>"NO" Not Out</para>
    /// <para>"E" Early</para>        
    /// </summary>
    /// <param name="empNo">Employee No</param>
    /// <param name="attendanceDay">Attendance Calucation day</param>
    /// <param name="con">Open Connection</param>
    /// <returns>Status Code</returns>
    public static string GetAttendanceStatus(string empNo, DateTime attendanceDay, MySqlConnection con)
    {
        string _Status = string.Empty;
        string inStatus = "";
        string outStatus = "";


        try
        {
            DataTable dt = LCS.GetEmployeeShift(empNo, con);
            if (dt != null)
            {
                if (dt.Rows.Count == 1)
                {

                    TimeSpan? Start_Time = null;
                    TimeSpan? End_Time = null;
                    TimeSpan? Grace_Time_IN = null;
                    TimeSpan? Grace_Time_OUT = null;
                    TimeSpan? Begin_IN = null;
                    TimeSpan? End_IN = null;
                    TimeSpan? Begin_OUT = null;
                    TimeSpan? End_OUT = null;

                    if (!dt.Rows[0].IsNull("Start_Time"))
                    {

                        Start_Time = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("Start_Time");

                    }
                    else
                    {
                        throw new ArgumentException("Start time cannot be null");
                    }


                    if (!dt.Rows[0].IsNull("End_Time"))
                    {

                        End_Time = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("End_Time");


                    }
                    else
                    {
                        throw new ArgumentException("End time cannot be null");
                    }


                    if (!dt.Rows[0].IsNull("Grace_Time_IN"))
                    {

                        Grace_Time_IN = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("Grace_Time_IN");

                    }
                    else
                    {
                        throw new ArgumentException("Grace time in cannot be null");
                    }



                    if (!dt.Rows[0].IsNull("Grace_Time_OUT"))
                    {

                        Grace_Time_OUT = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("Grace_Time_OUT");

                    }
                    else
                    {
                        throw new ArgumentException("Grace time out cannot be null");
                    }



                    if (!dt.Rows[0].IsNull("Begin_IN"))
                    {
                        Begin_IN = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("Begin_IN");
                    }
                    else
                    {
                        throw new ArgumentException("Begin in time cannot be null");

                    }



                    if (!dt.Rows[0].IsNull("End_IN"))
                    {
                        End_IN = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("End_IN");
                    }
                    else
                    {
                        throw new ArgumentException("End in time cannot be null");
                    }



                    if (!dt.Rows[0].IsNull("Begin_OUT"))
                    {
                        Begin_OUT = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("Begin_OUT");
                    }
                    else
                    {
                        throw new ArgumentException("Begin out time cannot be null");

                    }



                    if (!dt.Rows[0].IsNull("End_OUT"))
                    {
                        End_OUT = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("End_OUT");
                    }
                    else
                    {
                        throw new ArgumentException("End out time cannot be null");
                    }



                    /* Calculating status */

                    DataTable attendanceLog = LCS.GetEmpAttendanceLog(empNo, attendanceDay, con);
                    if (attendanceLog != null)
                    {

                        if (attendanceLog.Rows.Count > 0)
                        {
                            var filterByDay = from t in attendanceLog.AsEnumerable()
                                              group t by new DateTime(t.Field<DateTime>("CHECKTIME").Year, t.Field<DateTime>("CHECKTIME").Month, t.Field<DateTime>("CHECKTIME").Day) into g
                                              select g;
                            foreach (var day in filterByDay)
                            {
                                if (day.IsAny())
                                {


                                    if (day.Count() == 2)
                                    {
                                        var daylist = day.ToArray();
                                        DateTime _inTime = daylist[0].Field<DateTime>("CHECKTIME");

                                        DateTime _outTime = daylist[1].Field<DateTime>("CHECKTIME");
                                        //newDataRow[_inTime.Day + "_" + "1"] = _inTime.TimeOfDay.ToString(@"hh\:mm");
                                        //newDataRow[_outTime.Day + "_" + "2"] = _outTime.TimeOfDay.ToString(@"hh\:mm");


                                        /* Checking for In */

                                        if (_inTime.TimeOfDay <= End_IN && _inTime.TimeOfDay >= Begin_IN)
                                        {
                                            if ((Start_Time + Grace_Time_IN) < _inTime.TimeOfDay)
                                            {
                                                //return "L";
                                                inStatus = "L";
                                                //late++;
                                                //newDataRow[_inTime.Day + "_" + "3"] = ShiftFlags.Late;
                                            }
                                            else
                                            {
                                                inStatus = "N";
                                                //return "N";
                                                //newDataRow[_inTime.Day + "_" + "3"] = ShiftFlags.Normal;
                                            }

                                        }
                                        else
                                        {
                                            /* If not in range(i-e begin in and end in time) than no need to check the out timing */
                                            // return "RA";
                                            inStatus = "RA";

                                            //ruleAbsents++;
                                            //newDataRow[_outTime.Day + "_" + "3"] = ShiftFlags.RuleAbsent;

                                        }


                                        /* Checking for Out */
                                        if (_outTime.TimeOfDay <= End_OUT && _outTime.TimeOfDay >= Begin_OUT)
                                        {
                                            if ((End_Time - Grace_Time_OUT) >= _outTime.TimeOfDay)
                                            {
                                                outStatus = "E";
                                                //return "E";
                                                //early++;
                                                //newDataRow[_outTime.Day + "_" + "4"] = ShiftFlags.Early;
                                            }
                                            else
                                            {
                                                outStatus = "N";
                                                //return "N";
                                                //newDataRow[_outTime.Day + "_" + "4"] = ShiftFlags.Normal;
                                            }

                                        }
                                        else
                                        {
                                            outStatus = "NO";
                                            //return "NO";
                                            //notOut++;
                                            //newDataRow[_outTime.Day + "_" + "4"] = ShiftFlags.NotOut;
                                        }


                                    }
                                    else if (day.Count() == 1)
                                    {
                                        var daylist = day.ToArray();
                                        DateTime thumpTime = daylist[0].Field<DateTime>("CHECKTIME");



                                        //if(thumpTime.TimeOfDay <= new TimeSpan(12, 0, 0))
                                        //{
                                        //    newDataRow[thumpTime.Day + "_" + "1"] = thumpTime.TimeOfDay.ToString(@"hh\:mm");
                                        //}
                                        //else if(thumpTime.TimeOfDay > new TimeSpan(12, 0, 0))
                                        //{
                                        //    newDataRow[thumpTime.Day + "_" + "2"] = thumpTime.TimeOfDay.ToString(@"hh\:mm");
                                        //}
                                        /* Checking for In */
                                        if (thumpTime.TimeOfDay <= End_IN && thumpTime.TimeOfDay >= Begin_IN)
                                        {
                                            if ((Start_Time + Grace_Time_IN) < thumpTime.TimeOfDay)
                                            {
                                                inStatus = "L";
                                                outStatus = "NO";
                                                //    return "L";
                                                //late++;
                                                //newDataRow[thumpTime.Day + "_" + "3"] = ShiftFlags.Late;
                                                //newDataRow[thumpTime.Day + "_" + "4"] = ShiftFlags.NotOut;
                                            }
                                            else
                                            {
                                                inStatus = "N";
                                                outStatus = "NO";
                                                //return "N";
                                                //newDataRow[thumpTime.Day + "_" + "3"] = ShiftFlags.Normal;
                                                //newDataRow[thumpTime.Day + "_" + "4"] = ShiftFlags.NotOut;
                                            }

                                            //notOut++;



                                        }
                                        else
                                        {
                                            /* If not in range(i-e begin in and end in time) than no need to check the out timing */

                                            //ruleAbsents++;
                                            inStatus = "RA";

                                            if (thumpTime.TimeOfDay <= new TimeSpan(12, 0, 0))
                                            {
                                                inStatus = "RA";
                                                outStatus = "NO";
                                                //return "RA";

                                                //newDataRow[thumpTime.Day + "_" + "3"] = ShiftFlags.RuleAbsent;
                                                //newDataRow[thumpTime.Day + "_" + "4"] = ShiftFlags.NotOut;
                                                //notOut++;

                                            }
                                            else if (thumpTime.TimeOfDay > new TimeSpan(12, 0, 0))
                                            {
                                                inStatus = "NI";
                                                outStatus = "RA";
                                                //return "RA";

                                                //newDataRow[thumpTime.Day + "_" + "3"] = ShiftFlags.NotIn;
                                                //newDataRow[thumpTime.Day + "_" + "4"] = ShiftFlags.RuleAbsent;
                                            }

                                            continue;
                                        }

                                    }

                                }
                            }
                        }

                        else
                        {
                            return "A-A";
                        }

                    }
                    else
                    {
                        return "A-A";
                    }


                }
                else
                {
                    throw new ArgumentException(string.Format("No shift has been defined for employee no (0)", empNo));
                }
            }
            else
            {
                throw new ArgumentException(string.Format("No shift has been defined for employee no (0)", empNo));
            }

        }
        catch (Exception)
        {

            _Status = string.Concat(inStatus, "-", outStatus);
        }
        return string.Concat(inStatus, "-", outStatus);
    }

    /// <summary>
    /// Resultset of the shift
    /// </summary>
    /// <param name="empNo">Emloyee No (14 Characters)</param>
    /// <returns></returns>
    private static DataTable GetEmployeeShift(string empNo)
    {
        DataTable resultSet = null;

        string sqlQuery = @"SELECT
  shiftDet.Start_Time,
  shiftDet.End_Time,
  shiftDet.Grace_Time_IN,
  shiftDet.Grace_Time_OUT,
  shiftDet.Begin_IN,
  shiftDet.End_IN,
  shiftDet.Begin_OUT,
  shiftDet.End_OUT
FROM hr_employeeshifttimings empShifts
  INNER JOIN hr_shiftdetails shiftDet
    ON empShifts.ShiftCode = shiftDet.Code
WHERE empShifts.Emp_No=@empNo";
        resultSet = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, sqlQuery, new MySqlParameter("@empNo", empNo));

        return resultSet;
    }
    /// <summary>
    /// Resultset of the shift
    /// </summary>
    /// <param name="empNo">Emloyee No (14 Characters)</param>
    /// <param name="con">Open Connection</param>
    /// <returns>Resultset of the shift</returns>
    private static DataTable GetEmployeeShift(string empNo, MySqlConnection con)
    {
        DataTable resultSet = null;

        string sqlQuery = @"SELECT
  shiftDet.Start_Time,
  shiftDet.End_Time,
  shiftDet.Grace_Time_IN,
  shiftDet.Grace_Time_OUT,
  shiftDet.Begin_IN,
  shiftDet.End_IN,
  shiftDet.Begin_OUT,
  shiftDet.End_OUT
FROM hr_employeeshifttimings empShifts
  INNER JOIN hr_shiftdetails shiftDet
    ON empShifts.ShiftCode = shiftDet.Code
WHERE empShifts.ToDate IS NULL AND empShifts.Emp_No=@empNo";
        resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, new MySqlParameter("@empNo", empNo));

        return resultSet;
    }

    public static DateTime[] GetListOfHoliDays(DateTime toDate, DateTime fromDate)
    {
        List<DateTime> holidaysList = new List<DateTime>();

        int noOfDays = (toDate - fromDate).Days + 1;
        for (int i = 0; i < noOfDays; i++)
        {

            holidaysList.Add((fromDate.AddDays(i)));

        }
        return holidaysList.ToArray();
    }


    public static Dictionary<int, string> GetAdujustmentStatusMonthWise(string empNo, int year, int month, MySqlConnection con)
    {
        Dictionary<int, string> adjustmentStatus = new Dictionary<int, string>();
        string _Status = string.Empty;
        string inStatus = "";
        string outStatus = "";


        try
        {
            DataTable dt = LCS.GetEmployeeShift(empNo, con);
            if (dt != null)
            {
                if (dt.Rows.Count == 1)
                {

                    TimeSpan? Start_Time = null;
                    TimeSpan? End_Time = null;
                    TimeSpan? Grace_Time_IN = null;
                    TimeSpan? Grace_Time_OUT = null;
                    TimeSpan? Begin_IN = null;
                    TimeSpan? End_IN = null;
                    TimeSpan? Begin_OUT = null;
                    TimeSpan? End_OUT = null;

                    if (!dt.Rows[0].IsNull("Start_Time"))
                    {

                        Start_Time = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("Start_Time");

                    }
                    else
                    {
                        throw new ArgumentException("Start time cannot be null");
                    }


                    if (!dt.Rows[0].IsNull("End_Time"))
                    {

                        End_Time = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("End_Time");


                    }
                    else
                    {
                        throw new ArgumentException("End time cannot be null");
                    }


                    if (!dt.Rows[0].IsNull("Grace_Time_IN"))
                    {

                        Grace_Time_IN = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("Grace_Time_IN");

                    }
                    else
                    {
                        throw new ArgumentException("Grace time in cannot be null");
                    }



                    if (!dt.Rows[0].IsNull("Grace_Time_OUT"))
                    {

                        Grace_Time_OUT = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("Grace_Time_OUT");

                    }
                    else
                    {
                        throw new ArgumentException("Grace time out cannot be null");
                    }



                    if (!dt.Rows[0].IsNull("Begin_IN"))
                    {
                        Begin_IN = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("Begin_IN");
                    }
                    else
                    {
                        throw new ArgumentException("Begin in time cannot be null");

                    }



                    if (!dt.Rows[0].IsNull("End_IN"))
                    {
                        End_IN = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("End_IN");
                    }
                    else
                    {
                        throw new ArgumentException("End in time cannot be null");
                    }



                    if (!dt.Rows[0].IsNull("Begin_OUT"))
                    {
                        Begin_OUT = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("Begin_OUT");
                    }
                    else
                    {
                        throw new ArgumentException("Begin out time cannot be null");

                    }



                    if (!dt.Rows[0].IsNull("End_OUT"))
                    {
                        End_OUT = (TimeSpan?)dt.Rows[0].Field<TimeSpan>("End_OUT");
                    }
                    else
                    {
                        throw new ArgumentException("End out time cannot be null");
                    }


                    /* Calculating status */

                    DataTable attendanceLog = LCS.GetEmpAttendanceLogMonthWise(empNo, year, month, con);
                    if (attendanceLog != null)
                    {

                        if (attendanceLog.Rows.Count > 0)
                        {
                            var filterByDay = from t in attendanceLog.AsEnumerable()
                                              group t by new DateTime(t.Field<DateTime>("CHECKTIME").Year, t.Field<DateTime>("CHECKTIME").Month, t.Field<DateTime>("CHECKTIME").Day) into g
                                              select g;
                            foreach (var day in filterByDay)
                            {
                                if (day.IsAny())
                                {


                                    if (day.Count() == 2)
                                    {
                                        var daylist = day.ToArray();
                                        DateTime _inTime = daylist[0].Field<DateTime>("CHECKTIME");

                                        DateTime _outTime = daylist[1].Field<DateTime>("CHECKTIME");
                                        //newDataRow[_inTime.Day + "_" + "1"] = _inTime.TimeOfDay.ToString(@"hh\:mm");
                                        //newDataRow[_outTime.Day + "_" + "2"] = _outTime.TimeOfDay.ToString(@"hh\:mm");


                                        /* Checking for In */

                                        if (_inTime.TimeOfDay <= End_IN && _inTime.TimeOfDay >= Begin_IN)
                                        {
                                            if ((Start_Time + Grace_Time_IN) < _inTime.TimeOfDay)
                                            {
                                                //return "L";
                                                inStatus = "L";
                                                //late++;
                                                //newDataRow[_inTime.Day + "_" + "3"] = ShiftFlags.Late;
                                            }
                                            else
                                            {
                                                inStatus = "N";
                                                //return "N";
                                                //newDataRow[_inTime.Day + "_" + "3"] = ShiftFlags.Normal;
                                            }

                                        }
                                        else
                                        {
                                            /* If not in range(i-e begin in and end in time) than no need to check the out timing */
                                            // return "RA";
                                            inStatus = "RA";

                                            //ruleAbsents++;
                                            //newDataRow[_outTime.Day + "_" + "3"] = ShiftFlags.RuleAbsent;

                                        }


                                        /* Checking for Out */
                                        if (_outTime.TimeOfDay <= End_OUT && _outTime.TimeOfDay >= Begin_OUT)
                                        {
                                            if ((End_Time - Grace_Time_OUT) >= _outTime.TimeOfDay)
                                            {
                                                outStatus = "E";
                                                //return "E";
                                                //early++;
                                                //newDataRow[_outTime.Day + "_" + "4"] = ShiftFlags.Early;
                                            }
                                            else
                                            {
                                                outStatus = "N";
                                                //return "N";
                                                //newDataRow[_outTime.Day + "_" + "4"] = ShiftFlags.Normal;
                                            }

                                        }
                                        else
                                        {
                                            outStatus = "NO";
                                            //return "NO";
                                            //notOut++;
                                            //newDataRow[_outTime.Day + "_" + "4"] = ShiftFlags.NotOut;
                                        }


                                        adjustmentStatus.Add(_inTime.Day, string.Concat(inStatus, '-', outStatus));

                                    }
                                    else if (day.Count() == 1)
                                    {
                                        var daylist = day.ToArray();
                                        DateTime thumpTime = daylist[0].Field<DateTime>("CHECKTIME");



                                        //if(thumpTime.TimeOfDay <= new TimeSpan(12, 0, 0))
                                        //{
                                        //    newDataRow[thumpTime.Day + "_" + "1"] = thumpTime.TimeOfDay.ToString(@"hh\:mm");
                                        //}
                                        //else if(thumpTime.TimeOfDay > new TimeSpan(12, 0, 0))
                                        //{
                                        //    newDataRow[thumpTime.Day + "_" + "2"] = thumpTime.TimeOfDay.ToString(@"hh\:mm");
                                        //}
                                        /* Checking for In */
                                        if (thumpTime.TimeOfDay <= End_IN && thumpTime.TimeOfDay >= Begin_IN)
                                        {
                                            if ((Start_Time + Grace_Time_IN) < thumpTime.TimeOfDay)
                                            {
                                                inStatus = "L";
                                                outStatus = "NO";
                                                //    return "L";
                                                //late++;
                                                //newDataRow[thumpTime.Day + "_" + "3"] = ShiftFlags.Late;
                                                //newDataRow[thumpTime.Day + "_" + "4"] = ShiftFlags.NotOut;
                                            }
                                            else
                                            {
                                                inStatus = "N";
                                                outStatus = "NO";
                                                //return "N";
                                                //newDataRow[thumpTime.Day + "_" + "3"] = ShiftFlags.Normal;
                                                //newDataRow[thumpTime.Day + "_" + "4"] = ShiftFlags.NotOut;
                                            }

                                            //notOut++;



                                        }
                                        else
                                        {
                                            /* If not in range(i-e begin in and end in time) than no need to check the out timing */

                                            //ruleAbsents++;
                                            inStatus = "RA";

                                            if (thumpTime.TimeOfDay <= new TimeSpan(12, 0, 0))
                                            {
                                                inStatus = "RA";
                                                outStatus = "NO";
                                                //return "RA";

                                                //newDataRow[thumpTime.Day + "_" + "3"] = ShiftFlags.RuleAbsent;
                                                //newDataRow[thumpTime.Day + "_" + "4"] = ShiftFlags.NotOut;
                                                //notOut++;

                                            }
                                            else if (thumpTime.TimeOfDay > new TimeSpan(12, 0, 0))
                                            {
                                                inStatus = "NI";
                                                outStatus = "RA";
                                                //return "RA";

                                                //newDataRow[thumpTime.Day + "_" + "3"] = ShiftFlags.NotIn;
                                                //newDataRow[thumpTime.Day + "_" + "4"] = ShiftFlags.RuleAbsent;
                                            }
                                            adjustmentStatus.Add(thumpTime.Day, string.Concat(inStatus, '-', outStatus));

                                            continue;
                                        }

                                        adjustmentStatus.Add(thumpTime.Day, string.Concat(inStatus, '-', outStatus));

                                    }

                                }
                            }
                        }

                        else
                        {
                            PassAbsentForWorkingDays(adjustmentStatus, year, month, empNo, con);
                        }

                    }
                    else
                    {
                        PassAbsentForWorkingDays(adjustmentStatus, year, month, empNo, con);

                    }


                }
                else
                {
                    throw new ArgumentException(string.Format("No shift has been defined for employee no (0)", empNo));
                }
            }
            else
            {
                throw new ArgumentException(string.Format("No shift has been defined for employee no (0)", empNo));
            }
            if (adjustmentStatus != null)
            {
                if (adjustmentStatus.Count > 0)
                {

                    var daysinMonth = Enumerable.Range(1, DateTime.DaysInMonth(year, month));
                    var daysExcludingSundays = LCS.GetListOfDays(year, month, DayOfWeek.Sunday);
                    var _HolidaysList = GetListOfHolidaysEmployeeWise(con, year, month, empNo, true);
                    var absentDays = daysinMonth.Except(adjustmentStatus.Select(a => a.Key).ToList()).Except(_HolidaysList).Except(daysExcludingSundays);
                    if (absentDays != null)
                    {
                        if (absentDays.Count() > 0)
                        {
                            foreach (var absetnDay in absentDays)
                            {
                                adjustmentStatus.Add(absetnDay, "A-A");
                            }
                        }
                    }


                }
            }



        }
        catch (Exception)
        {

            _Status = string.Concat(inStatus, "-", outStatus);
        }
        return adjustmentStatus;
    }


    public static Dictionary<int, string> GetAdujustmentStatusMonthWise(string empNo, int year, int month,
        DataTable ShiftsDetail,
        DataTable AttendanceLog,
        List<int> HolidaysList,
        MySqlConnection con
        )
    {
        Dictionary<int, string> adjustmentStatus = new Dictionary<int, string>();
        string _Status = string.Empty;
        string inStatus = "";
        string outStatus = "";
        try
        {
            DataTable dt_ShiftsDetail = ShiftsDetail;
            if (dt_ShiftsDetail != null)
            {
                if (dt_ShiftsDetail.Rows.Count == 1)
                {
                    #region ShiftsCalculation
                    TimeSpan? Start_Time = null;
                    TimeSpan? End_Time = null;
                    TimeSpan? Grace_Time_IN = null;
                    TimeSpan? Grace_Time_OUT = null;
                    TimeSpan? Begin_IN = null;
                    TimeSpan? End_IN = null;
                    TimeSpan? Begin_OUT = null;
                    TimeSpan? End_OUT = null;
                    if (!dt_ShiftsDetail.Rows[0].IsNull("Start_Time"))
                    {
                        Start_Time = (TimeSpan?)dt_ShiftsDetail.Rows[0].Field<TimeSpan>("Start_Time");
                    }
                    else
                    {
                        throw new ArgumentException("Start time cannot be null");
                    }
                    if (!dt_ShiftsDetail.Rows[0].IsNull("End_Time"))
                    {
                        End_Time = (TimeSpan?)dt_ShiftsDetail.Rows[0].Field<TimeSpan>("End_Time");
                    }
                    else
                    {
                        throw new ArgumentException("End time cannot be null");
                    }
                    if (!dt_ShiftsDetail.Rows[0].IsNull("Grace_Time_IN"))
                    {
                        Grace_Time_IN = (TimeSpan?)dt_ShiftsDetail.Rows[0].Field<TimeSpan>("Grace_Time_IN");
                    }
                    else
                    {
                        throw new ArgumentException("Grace time in cannot be null");
                    }
                    if (!dt_ShiftsDetail.Rows[0].IsNull("Grace_Time_OUT"))
                    {
                        Grace_Time_OUT = (TimeSpan?)dt_ShiftsDetail.Rows[0].Field<TimeSpan>("Grace_Time_OUT");
                    }
                    else
                    {
                        throw new ArgumentException("Grace time out cannot be null");
                    }
                    if (!dt_ShiftsDetail.Rows[0].IsNull("Begin_IN"))
                    {
                        Begin_IN = (TimeSpan?)dt_ShiftsDetail.Rows[0].Field<TimeSpan>("Begin_IN");
                    }
                    else
                    {
                        throw new ArgumentException("Begin in time cannot be null");
                    }
                    if (!dt_ShiftsDetail.Rows[0].IsNull("End_IN"))
                    {
                        End_IN = (TimeSpan?)dt_ShiftsDetail.Rows[0].Field<TimeSpan>("End_IN");
                    }
                    else
                    {
                        throw new ArgumentException("End in time cannot be null");
                    }
                    if (!dt_ShiftsDetail.Rows[0].IsNull("Begin_OUT"))
                    {
                        Begin_OUT = (TimeSpan?)dt_ShiftsDetail.Rows[0].Field<TimeSpan>("Begin_OUT");
                    }
                    else
                    {
                        throw new ArgumentException("Begin out time cannot be null");
                    }
                    if (!dt_ShiftsDetail.Rows[0].IsNull("End_OUT"))
                    {
                        End_OUT = (TimeSpan?)dt_ShiftsDetail.Rows[0].Field<TimeSpan>("End_OUT");
                    }
                    else
                    {
                        throw new ArgumentException("End out time cannot be null");
                    }
                    #endregion
                    DataTable attendanceLog = AttendanceLog;
                    if (attendanceLog != null)
                    {
                        if (attendanceLog.Rows.Count == 1 && attendanceLog.Rows[0]["CHECKTIME"] == DBNull.Value)
                        {
                            for (int day = 1; day <= DateTime.DaysInMonth(year, month); day++)
                            {
                                if (!((new DateTime(year, month, day)).DayOfWeek == DayOfWeek.Sunday))
                                {
                                    adjustmentStatus.Add(day, "A-A");
                                }
                            }
                        }
                        else
                        {
                            if (attendanceLog.Rows.Count > 0)
                            {
                                var filterByDay = from t in attendanceLog.AsEnumerable()
                                                  group t by new DateTime(t.Field<DateTime>("CHECKTIME").Year, t.Field<DateTime>("CHECKTIME").Month, t.Field<DateTime>("CHECKTIME").Day) into g
                                                  select g;
                                foreach (var day in filterByDay)
                                {
                                    if (day.IsAny())
                                    {
                                        if (day.Count() == 2)
                                        {
                                            var daylist = day.ToArray();
                                            DateTime _inTime = daylist[0].Field<DateTime>("CHECKTIME");
                                            DateTime _outTime = daylist[1].Field<DateTime>("CHECKTIME");
                                            if (_inTime.TimeOfDay <= End_IN && _inTime.TimeOfDay >= Begin_IN)
                                            {
                                                if ((Start_Time + Grace_Time_IN) < _inTime.TimeOfDay)
                                                {
                                                    inStatus = "L";
                                                }
                                                else
                                                {
                                                    inStatus = "N";
                                                }
                                            }
                                            else
                                            {
                                                inStatus = "RA";
                                            }
                                            if (_outTime.TimeOfDay <= End_OUT && _outTime.TimeOfDay >= Begin_OUT)
                                            {
                                                if ((End_Time - Grace_Time_OUT) >= _outTime.TimeOfDay)
                                                {
                                                    outStatus = "E";
                                                }
                                                else
                                                {
                                                    outStatus = "N";
                                                }
                                            }
                                            else
                                            {
                                                outStatus = "NO";
                                            }
                                            adjustmentStatus.Add(_inTime.Day, string.Concat(inStatus, '-', outStatus));
                                        }
                                        else if (day.Count() == 1)
                                        {
                                            var daylist = day.ToArray();
                                            DateTime thumpTime = daylist[0].Field<DateTime>("CHECKTIME");
                                            if (thumpTime.TimeOfDay <= End_IN && thumpTime.TimeOfDay >= Begin_IN)
                                            {
                                                if ((Start_Time + Grace_Time_IN) < thumpTime.TimeOfDay)
                                                {
                                                    inStatus = "L";
                                                    outStatus = "NO";
                                                }
                                                else
                                                {
                                                    inStatus = "N";
                                                    outStatus = "NO";
                                                }
                                            }
                                            else
                                            {
                                                inStatus = "RA";
                                                if (thumpTime.TimeOfDay <= new TimeSpan(12, 0, 0))
                                                {
                                                    inStatus = "RA";
                                                    outStatus = "NO";
                                                }
                                                else if (thumpTime.TimeOfDay > new TimeSpan(12, 0, 0))
                                                {
                                                    inStatus = "NI";
                                                    outStatus = "RA";
                                                }
                                                adjustmentStatus.Add(thumpTime.Day, string.Concat(inStatus, '-', outStatus));
                                                continue;
                                            }
                                            adjustmentStatus.Add(thumpTime.Day, string.Concat(inStatus, '-', outStatus));
                                        }
                                    }
                                }
                            }
                            else
                            {
                                PassAbsentForWorkingDays(adjustmentStatus, year, month, empNo, con);
                            }
                        }
                    }
                    else
                    {
                        PassAbsentForWorkingDays(adjustmentStatus, year, month, empNo, con);
                    }
                }
                else
                {
                    throw new ArgumentException(string.Format("No shift has been defined for employee no (0)", empNo));
                }
            }
            else
            {
                throw new ArgumentException(string.Format("No shift has been defined for employee no (0)", empNo));
            }
            if (adjustmentStatus != null)
            {
                if (adjustmentStatus.Count > 0)
                {
                    var daysinMonth = Enumerable.Range(1, DateTime.DaysInMonth(year, month));
                    var daysExcludingSundays = LCS.GetListOfDays(year, month, DayOfWeek.Sunday);
                    List<int> _HolidaysList = HolidaysList;
                    var filteredDays = daysinMonth.Except(adjustmentStatus.Select(a => a.Key).ToList()).Except(daysExcludingSundays);
                    if (filteredDays != null)
                    {
                        if (filteredDays.Count() > 0)
                        {
                            foreach (var absentAndHoliday in filteredDays)
                            {
                                if (_HolidaysList.Contains(absentAndHoliday))
                                    adjustmentStatus.Add(absentAndHoliday, "H-H");
                                else
                                    adjustmentStatus.Add(absentAndHoliday, "A-A");
                            }
                        }
                    }
                }
            }
        }
        catch (Exception)
        {
            _Status = string.Concat(inStatus, "-", outStatus);
        }
        return adjustmentStatus;
    }
    /// <summary>
    /// This function will fill dictionary with Absent status for the employee ,for the seelcted month , incase employee is new and has no attendance log in database
    /// </summary>
    /// <param name="adjustmentStatus">Dictionary of statuses</param>
    /// <param name="year">attendance year</param>
    /// <param name="month">attendance month</param>
    /// <param name="empNo">Employee No (14 chars)</param>
    /// <param name="con">An Open Connection to database</param>
    private static void PassAbsentForWorkingDays(Dictionary<int, string> adjustmentStatus, int year, int month, string empNo, MySqlConnection con)
    {
        IEnumerable<int> daysinMonth = Enumerable.Range(1, DateTime.DaysInMonth(year, month));
        int[] daysExcludingSundays = LCS.GetListOfDays(year, month, DayOfWeek.Sunday);
        List<int> _HolidaysList = GetListOfHolidaysEmployeeWise(con, year, month, empNo, false);
        IEnumerable<int> absentDays = daysinMonth.Except(adjustmentStatus.Select(a => a.Key).ToList()).Except(_HolidaysList).Except(daysExcludingSundays);
        if (absentDays != null)
        {
            if (absentDays.Count() > 0)
            {
                foreach (var absetnDay in absentDays)
                {
                    adjustmentStatus.Add(absetnDay, "A-A");
                }
            }
        }
    }


    /// <summary>
    /// For fetching Attendance log of the employee
    /// </summary>
    /// <param name="empNo">Employee No (14 Chars)</param>
    /// <param name="year">Attendance Year</param>
    /// <param name="month">Attendance Month</param>
    /// <param name="con">An Open Connection to database</param>
    /// <returns>Attendance Log (Datatable)</returns>
    private static DataTable GetEmpAttendanceLogMonthWise(string empNo, int year, int month, MySqlConnection con)
    {
        DataTable resultSet = null;
        string sqlQuery = "";
        List<MySqlParameter> _params = new List<MySqlParameter>(){
        
        new MySqlParameter("@year",year),
        new MySqlParameter("@month",month),        
        new MySqlParameter("@emp_no", empNo)

        };


        // 04-Aug-2016 (B/C Status Column)       
        //sqlQuery = @"SELECT  
        //  empatt.CHECKTIME
        //FROM hr_employeeattendance empatt  
        //WHERE YEAR(empatt.`CHECKTIME`) = @year
        //AND MONTH(empatt.`CHECKTIME`) = @month AND empatt.emp_no = @emp_no;";
        sqlQuery = @"
SELECT
  empatt.CHECKTIME
FROM hr_employeeattendance empatt
WHERE empatt.status <> 'D'
AND empatt.Year = @year
AND empatt.Month = @month AND empatt.emp_no = @emp_no;
";

        resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());

        return resultSet;
    }
    public static DataTable GetDepartmentStrength(MySqlConnection con, string department , string subdept , string cityID)
    {
        DataTable resultSet = null;
        string sqlQuery = "";
        List<MySqlParameter> _params = new List<MySqlParameter>(){
        
        //new MySqlParameter("@City",city),
        new MySqlParameter("@Dept",department)
        };
        StringBuilder sb = new StringBuilder();
        if (!string.IsNullOrEmpty(department))
        {
            //sb.Append(department);
            //sb.Append(subdept);
            //sb.Append(cityID);
        }

        sqlQuery = @"SELECT COUNT(he.EMP_NO) strength 
                    ,IFNULL((SELECT hds.value  FROM hr_department_strength hds WHERE hds.DeptID = '"+department+"'  AND SubDeptID= '"+subdept+"' AND CityID='"+cityID+"'),0) Allow"+
                    @" FROM hr_employeepersonaldetail he 
                    INNER JOIN hr_employeedepartmentdetails he1 ON he.EMP_NO = he1.Emp_No  AND he1.ToDate IS NULL
                    INNER JOIN `hr_subdepartment` hd ON he1.DeptCode = hd.`SDID`
                    WHERE  hd.`ParentID`=@Dept AND he.EMP_STATUS = 'A' 
                    AND he.`LEFT_DATE` IS NULL AND he.`P_CITY_CODE`="+ cityID + " AND hd.`SDID`="+ subdept + "";

        resultSet = DAL.ExecuteDataTable(con, CommandType.Text, string.Format(sqlQuery, sb.ToString()), _params.ToArray());

        return resultSet;
    }



    public static void ExportToExcel(DataTable resultSet, HttpResponse Response, string sheetName, HttpContext Context, string groupingColumn, string columnHeaderPrefix = "", int zoomLevel = 100, float fontsize = 12, string mainSheetHeading = "Main Sheet")
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        using (ExcelPackage p = new ExcelPackage())
        {
            ExcelWorksheet ws_mainSheet = p.Workbook.Worksheets.Add(sheetName);//ws.Name = sheetName; //Setting Sheet's name


            /* Creating Excel Style for header */
            var headerRowStyle = ws_mainSheet.Workbook.Styles.CreateNamedStyle("HDR");
            headerRowStyle.Style.Border.BorderAround(ExcelBorderStyle.Dashed, Color.Black);
            headerRowStyle.Style.Font.Size = 13;
            headerRowStyle.Style.Font.Bold = true;
            headerRowStyle.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            var headerCell = ws_mainSheet.GetHeaderCell();
            headerCell.Value = mainSheetHeading;
            headerCell[1, 1, 1, resultSet.Columns.Count].Merge = true;
            headerCell.StyleName = "HDR";


            /* Loading Main Rows From dataSource */
            ws_mainSheet.Cells[2, 1].LoadFromDataTable(resultSet, true);
            ws_mainSheet.Row(2).Style.Font.Bold = true;

            /* Getting index of all columns for sum (i.e Only Decimal Data Types) */
            var indexesOfDecimalValues = resultSet.Columns.OfType<DataColumn>().Where(a => a.DataType == typeof(decimal)).Select(b => b.Ordinal).ToArray();
            var indexesOfIntValues = resultSet.Columns.OfType<DataColumn>().Where(a => a.DataType == typeof(int)).Select(b => b.Ordinal).ToArray();

            var indexesOfBigIntValues = resultSet.Columns.OfType<DataColumn>().Where(a => a.DataType == typeof(Int64)).Select(b => b.Ordinal).ToArray();

            var indexesOfDatetimeValues = resultSet.Columns.OfType<DataColumn>().Where(a => a.DataType == typeof(DateTime)).Select(b => b.Ordinal).ToArray();

            ///* Column index 3 for sum */
            int lastRow = ws_mainSheet.Dimension.End.Row + 1;
            ws_mainSheet.InsertRow(lastRow, 1);

            ws_mainSheet.Row(lastRow).Style.Fill.PatternType = ExcelFillStyle.LightUp;
            ws_mainSheet.Row(lastRow).Style.Fill.BackgroundColor.SetColor(Color.FromArgb(192, 224, 180));

            ws_mainSheet.Cells[lastRow, 1].Value = "Total";
            ws_mainSheet.Cells[lastRow, 1].Style.Font.Bold = true;
            ws_mainSheet.Cells[lastRow, 1].Style.Font.UnderLine = true;

            if (!string.IsNullOrEmpty(groupingColumn))
            {

                var sheetsGroups = resultSet.AsEnumerable().GroupBy(a => a[groupingColumn].ToString().ToLower());
                if (sheetsGroups != null)
                {
                    if (sheetsGroups.IsAny())
                    {
                        int number = 0;
                        foreach (var sheet in sheetsGroups)
                        {
                            number += 1;
                            ExcelWorksheet tempWorkSheet = p.Workbook.Worksheets.Add(number.ToString() + "-" + new string(sheet.Key.Take(35).ToArray()));
                            var tempHeaderCell = tempWorkSheet.GetHeaderCell();
                            tempHeaderCell.Value = columnHeaderPrefix + " " + sheet.Key;
                            tempHeaderCell[1, 1, 1, resultSet.Columns.Count].Merge = true;
                            tempHeaderCell.StyleName = "HDR";


                            /* Loading Sheet's Rows From Grouped dataSource */

                            tempWorkSheet.Cells[2, 1].LoadFromDataTable(sheet.CopyToDataTable(), true);
                            tempWorkSheet.Row(2).Style.Font.Bold = true;

                            int tempLastRow = tempWorkSheet.Dimension.End.Row + 1;
                            tempWorkSheet.InsertRow(tempLastRow, 1);

                            tempWorkSheet.Row(tempLastRow).Style.Fill.PatternType = ExcelFillStyle.LightUp;
                            tempWorkSheet.Row(tempLastRow).Style.Fill.BackgroundColor.SetColor(Color.FromArgb(192, 224, 180));

                            tempWorkSheet.Cells[tempLastRow, 1].Value = "Total";
                            tempWorkSheet.Cells[tempLastRow, 1].Style.Font.Bold = true;
                            tempWorkSheet.Cells[tempLastRow, 1].Style.Font.UnderLine = true;

                            string _statement = "0";
                            var _cond = tempWorkSheet.ConditionalFormatting.AddLessThan(new ExcelAddress(tempWorkSheet.Dimension.Address));
                            _cond.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            _cond.Style.Fill.BackgroundColor.Color = Color.Red;
                            _cond.Formula = _statement;
                            foreach (int colIndex in indexesOfDecimalValues)
                            {
                                var _colIndex = colIndex + 1;
                                tempWorkSheet.Cells[tempLastRow, _colIndex].Formula = "Sum(" + tempWorkSheet.Cells[3, _colIndex].Address + ":" + tempWorkSheet.Cells[tempLastRow - 1, _colIndex].Address + ")";
                                tempWorkSheet.Cells[tempLastRow, _colIndex].Style.Font.Bold = true;
                                tempWorkSheet.Cells[tempLastRow, _colIndex].Style.Numberformat.Format = "#,##0";

                            }

                        }
                    }

                }
            }

            foreach (int colIndex in indexesOfDecimalValues)
            {
                var _colIndex = colIndex + 1;
                ws_mainSheet.Cells[lastRow, _colIndex].Formula = "Sum(" + ws_mainSheet.Cells[3, _colIndex].Address + ":" + ws_mainSheet.Cells[lastRow - 1, _colIndex].Address + ")";
                ws_mainSheet.Cells[lastRow, _colIndex].Style.Font.Bold = true;
                ws_mainSheet.Cells[lastRow, _colIndex].Style.Numberformat.Format = "#,##0.00";
            }
            foreach (int colIndex in indexesOfIntValues)
            {
                var _colIndex = colIndex + 1;
                ws_mainSheet.Cells[lastRow, _colIndex].Formula = "Sum(" + ws_mainSheet.Cells[3, _colIndex].Address + ":" + ws_mainSheet.Cells[lastRow - 1, _colIndex].Address + ")";
                ws_mainSheet.Cells[lastRow, _colIndex].Style.Font.Bold = true;
                ws_mainSheet.Cells[lastRow, _colIndex].Style.Numberformat.Format = "#,##0.00";
            }
            foreach (int colIndex in indexesOfBigIntValues)
            {
                var _colIndex = colIndex + 1;
                ws_mainSheet.Cells[lastRow, _colIndex].Formula = "Sum(" + ws_mainSheet.Cells[3, _colIndex].Address + ":" + ws_mainSheet.Cells[lastRow - 1, _colIndex].Address + ")";
                ws_mainSheet.Cells[lastRow, _colIndex].Style.Font.Bold = true;
                ws_mainSheet.Cells[lastRow, _colIndex].Style.Numberformat.Format = "#,##0";
            }


            foreach (int dateCol in indexesOfDatetimeValues)
            {
                var _colIndex = dateCol +
                    1;
                ws_mainSheet.Column(_colIndex).Style.Numberformat.Format = "dd-MMM-yyyy";
            }
            p.Workbook.Calculate();

            foreach (var sheet in p.Workbook.Worksheets)
            {

                if (ws_mainSheet.Dimension.End.Column > 6)
                    sheet.View.FreezePanes(3, 6);
                else
                    sheet.View.FreezePanes(3, 2);
                sheet.View.ZoomScale = zoomLevel;


                ExcelRange range = sheet.Cells[sheet.Dimension.Start.Row, sheet.Dimension.Start.Column, sheet.Dimension.End.Row, sheet.Dimension.End.Column];

                range.Style.Border.Bottom.Style = range.Style.Border.Left.Style = range.Style.Border.Right.Style = range.Style.Border.Top.Style = ExcelBorderStyle.Thin;

                /* Setting Border For Header Row*/
                sheet.Cells[2, 1, 2, sheet.Dimension.End.Column].Style.Border.BorderAround(ExcelBorderStyle.Medium, Color.Black);

                sheet.Cells[2, 1, 2, sheet.Dimension.End.Column].Style.Fill.PatternType = ExcelFillStyle.Solid;
                sheet.Cells[2, 1, 2, sheet.Dimension.End.Column].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 217, 102));

                string _statement = "0";
                var _cond = sheet.ConditionalFormatting.AddLessThan(new ExcelAddress(sheet.Dimension.Address));
                _cond.Style.Fill.PatternType = ExcelFillStyle.Solid;
                _cond.Style.Fill.BackgroundColor.Color = Color.Red;
                _cond.Formula = _statement;
                sheet.Cells.Style.Font.Size = fontsize;
                range.AutoFitColumns();
                sheet.Cells.AutoFitColumns();
            }

            Response.ClearHeaders();
            Response.ClearContent();
            Response.Clear();
            Response.AddHeader("content-disposition", string.Format("attachment;  filename={0}.xlsx", sheetName.GetCustomFileName()));
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            string fileName = Path.GetTempFileName();
            FileInfo f = new FileInfo(fileName);
            try
            {
                p.SaveAs(f);
                //Response.BinaryWrite(p.GetAsByteArray());
                Response.WriteFile(fileName);
                Response.Flush();
                //Response.End();
                Response.SuppressContent = true;
                Context.ApplicationInstance.CompleteRequest();
            }
            catch
            {
            }
            finally
            {
                try
                {
                    File.Delete(fileName);
                }
                catch
                {
                }
            }
        }
    }
    public static bool Checkprocessesstatus(string city, string year, string month)
    {
        string previous_month = (Convert.ToInt32(month) - 1).ToString();
        string previous_year = year;

        if (previous_month == "0")
        {
            previous_month = "12";
            previous_year = (Convert.ToInt32(year) - 1).ToString();
        }
        



        bool ifExists = false;
        string sqlQuery = @"SELECT 1 FROM hr_closeprocesses hc WHERE hc.City=@city AND hc.year=@year AND hc.Month=@month";
        List<MySqlParameter> _params = new List<MySqlParameter>() { 
        
        new MySqlParameter("@city",city),
        new MySqlParameter("@year",year),
        new MySqlParameter("@month",month),
        new MySqlParameter("@premonth",previous_month),
        new MySqlParameter("@preyear",previous_year)
        };
        using (var con = DAL.GetConnection())
        {
            var queryResult = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, _params.ToArray());
            if (queryResult != DBNull.Value)
            {
                if (queryResult != null)
                {
                    int testInt;
                    if (int.TryParse(queryResult.ToString(), out testInt))
                    {
                        //  ifExists = true;
                        throw new ArgumentException("Process is closed.");
                    }
                }
            }

            sqlQuery = @"SELECT 1 FROM hr_closeprocesses hc WHERE hc.City=@city AND hc.year=@preyear AND hc.Month=@premonth";
            queryResult = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, _params.ToArray());
            if (queryResult != DBNull.Value)
            {
                if (queryResult == null)
                {
                     throw new ArgumentException("You must close previous month first.");
                }
            }

        }

        return ifExists;
    }




    /// <summary>
    ///   Shift Details (i.e. Only Active employees)
    ///<para>Columns are : "Emp_no,ShiftCode"</para>   
    ///   
    /// </summary>
    /// <param name="_connection">Open SqlConnectin</param>
    /// <param name="cityID">Required City Id</param>
    /// <param name="year">Current Year</param>
    /// <param name="month">Current Month</param>
    /// <returns>Shift Details Datatable</returns>
    public static DataTable GetEmployeesCurrentShifts(MySqlConnection _connection, string cityID, int year, int month)
    {


        string sqlQuery = @"SELECT
  perDet.Emp_No,
  (SELECT shitDet.ShiftCode FROM hr_employeeshifttimings shitDet
WHERE  shitDet.FromDate<=@currntDate AND shitDet.Emp_No=perDet.Emp_No
ORDER BY shitDet.ID DESC LIMIT 1)ShiftCode
FROM hr_employeepersonaldetail perDet
WHERE perDet.EMP_STATUS <> 'I' AND perDet.P_CITY_CODE =@city AND perDet.APPOINT_DATE <=@currntDate";
        List<MySqlParameter> _params = new List<MySqlParameter>(){
        new MySqlParameter("@city",cityID),
        new MySqlParameter("@currntDate",new DateTime(year,month,DateTime.DaysInMonth(year,month)))
        };

        return DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, _params.ToArray());

    }
    /// <summary>
    ///   Shift Details (i.e. Only Active employees)
    ///<para>Columns are : "</para>   
    ///<para>emp_no,</para>   
    ///<para>ShiftCode</para>   
    ///<para>Start_Time</para>   
    ///<para>End_Time</para>   
    ///<para>Grace_Time_IN</para>   
    ///<para>Grace_Time_OUT</para>   
    ///<para>Begin_IN</para>   
    ///<para>End_IN</para>   
    ///<para>Begin_OUT</para>   
    ///<para>End_OUT</para>   
    ///<para>Active</para>   
    ///<para>NightShift</para>
    /// </summary>
    /// <param name="_Connection">Open SqlConnection</param>
    /// <param name="cityID">Required City ID</param>
    /// <param name="year">Current Year</param>
    /// <param name="month">Current Month</param>
    /// <returns>Shift Details Datatable</returns>
    public static DataTable GetEmployeesCurrentShiftDetailsCityWise(MySqlConnection _Connection, string cityID, int year, int month,int cityI=0)
    {

        int monthDiff = 0;
        int yearDiff = 0;
        if (month - 1 == 0)
        {
            monthDiff = 12;
            yearDiff = year - 1;
        }
        else
        {
            monthDiff = month - 1;
            yearDiff = year;
        }


        string sqlQuery = @"
SELECT 
  perDet.emp_no,
  empShifts.ShiftCode,
  shiftDet.Start_Time,
  shiftDet.End_Time,
  shiftDet.Grace_Time_IN,
  shiftDet.Grace_Time_OUT,
  shiftDet.Begin_IN,
  shiftDet.End_IN,
  shiftDet.Begin_OUT,
  shiftDet.End_OUT,
  shiftDet.Active,
  shiftDet.TotalHours,
  shiftDet.NightShift,
  empShifts.`FromDate`,
  empShifts.`ToDate`
  
  
FROM hr_employeeshifttimings empShifts
INNER JOIN hr_employeepersonaldetail perDet ON perDet.`EMP_NO`=empShifts.`Emp_No`
INNER JOIN hr_shiftdetails shiftDet ON shiftDet.`Code`=empShifts.`ShiftCode`
WHERE  perDet.`LEFT_DATE` IS NULL AND 
perDet.APPOINT_DATE <= @ToDate AND (DATE(empShifts.`FromDate`)<=@ToDate AND DATE(empShifts.`ToDate`)>=@fromdate OR empShifts.`ToDate` IS NULL) 
AND perDet.P_CITY_CODE = @city ; ";
        //-- and perDet.IsExecutive=1

        List<MySqlParameter> _params = new List<MySqlParameter>(){
            new MySqlParameter("@city",cityID),
            new MySqlParameter("@fromdate",new DateTime(yearDiff,monthDiff,26)),
            new MySqlParameter("@ToDate",new DateTime(year,month,25))
        };

        return DAL.ExecuteDataTable(_Connection, CommandType.Text, sqlQuery, _params.ToArray());


    }




    /// <summary>
    ///   Shift Details (i.e. Only Active employees)
    ///<para>Columns are : "</para>   
    ///<para>emp_no,</para>   
    ///<para>ShiftCode</para>   
    ///<para>Start_Time</para>   
    ///<para>End_Time</para>   
    ///<para>Grace_Time_IN</para>   
    ///<para>Grace_Time_OUT</para>   
    ///<para>Begin_IN</para>   
    ///<para>End_IN</para>   
    ///<para>Begin_OUT</para>   
    ///<para>End_OUT</para>   
    ///<para>Active</para>   
    ///<para>NightShift</para>
    /// </summary>
    /// <param name="_Connection">Open SqlConnection</param>
    /// <param name="EmpNo">Required Employee (varchar (14))</param>
    /// <param name="year">Current Year</param>
    /// <param name="month">Current Month</param>
    /// <returns>Shift Details Datatable</returns>

    public static DataTable GetEmployeeCurrentShiftDetails(MySqlConnection _Connection, string EmpNo, int year, int month)
    {
        int monthDiff = 0;
        int yearDiff = 0;
        if (month - 1 == 0)
        {
            monthDiff = 12;
            yearDiff = year - 1;
        }
        else
        {
            monthDiff = month - 1;
            yearDiff = year;
        }

        if (string.IsNullOrEmpty(EmpNo))
        {
            throw new ArgumentException("Employee No cannot be blank.");
        }
        //if (EmpNo.Length != 14)
        //{
        //    throw new ArgumentException("Employee No should be 14 characters in length");
        //}
        string sqlQuery = @"




SELECT 
  perDet.emp_no,
  empShifts.ShiftCode,
  shiftDet.Start_Time,
  shiftDet.End_Time,
  shiftDet.Grace_Time_IN,
  shiftDet.Grace_Time_OUT,
  shiftDet.Begin_IN,
  shiftDet.End_IN,
  shiftDet.Begin_OUT,
  shiftDet.End_OUT,
  shiftDet.Active,
  shiftDet.TotalHours,
  shiftDet.NightShift,
  empShifts.`FromDate`,
  empShifts.`ToDate`
  
FROM hr_employeeshifttimings empShifts
INNER JOIN hr_employeepersonaldetail perDet ON perDet.`EMP_NO`=empShifts.`Emp_No`
INNER JOIN hr_shiftdetails shiftDet ON shiftDet.`Code`=empShifts.`ShiftCode`
WHERE perDet.EMP_NO = @emp_no  AND perDet.`LEFT_DATE` IS NULL
 AND  perDet.APPOINT_DATE <= @ToDate AND (DATE(empShifts.`FromDate`)<=@ToDate AND DATE(empShifts.`ToDate`)>=@fromdate OR empShifts.`ToDate` IS NULL)

";

        List<MySqlParameter> _params = new List<MySqlParameter>(){
            new MySqlParameter("@emp_no",EmpNo),
            new MySqlParameter("@fromdate",new DateTime(yearDiff,monthDiff,26)),
            new MySqlParameter("@ToDate",new DateTime(year,month,25))
        };

        return DAL.ExecuteDataTable(_Connection, CommandType.Text, sqlQuery, _params.ToArray());


    }


    /// <summary>
    ///   Shift Details (i.e. Only Active employees)
    ///<para>Columns are : "</para>   
    ///<para>emp_no,</para>   
    ///<para>ShiftCode</para>   
    ///<para>Start_Time</para>   
    ///<para>End_Time</para>   
    ///<para>Grace_Time_IN</para>   
    ///<para>Grace_Time_OUT</para>   
    ///<para>Begin_IN</para>   
    ///<para>End_IN</para>   
    ///<para>Begin_OUT</para>   
    ///<para>End_OUT</para>   
    ///<para>Active</para>   
    ///<para>NightShift</para>
    /// </summary>
    /// <param name="_Connection">Open SqlConnection</param>
    ///<param name="deptCode"> Required Department Code (varchar(3))</param>
    /// <param name="year">Current Year</param>
    /// <param name="month">Current Month</param>
    /// <returns>Shift Details Datatable</returns>

    public static DataTable GetEmployeesCurrentShiftDetailsDepartmentWise(MySqlConnection _Connection, string deptCode, int year, int month,int cityid=0,int pDeptID=0)
    {
        int monthDiff = 0;
        int yearDiff = 0;
        if (month - 1 == 0)
        {
            monthDiff = 12;
            yearDiff = year - 1;
        }
        else
        {
            monthDiff = month - 1;
            yearDiff = year;
        }

        if (string.IsNullOrEmpty(deptCode))
        {
            throw new ArgumentException("Department Code cannot be blank.");
        }
        if (deptCode.Length > 4)
        {
            throw new ArgumentException("In-Valid Department Code");
        }

        string sqlQuery = @"
SELECT 
  perDet.emp_no,
  empShifts.ShiftCode,
  shiftDet.Start_Time,
  shiftDet.End_Time,
  shiftDet.Grace_Time_IN,
  shiftDet.Grace_Time_OUT,
  shiftDet.Begin_IN,
  shiftDet.End_IN,
  shiftDet.Begin_OUT,
  shiftDet.End_OUT,
  shiftDet.Active,
shiftDet.TotalHours,
  shiftDet.NightShift,
  empShifts.`FromDate`,
  empShifts.`ToDate`  
FROM hr_employeeshifttimings empShifts
INNER JOIN hr_employeepersonaldetail perDet ON perDet.`EMP_NO`=empShifts.`Emp_No`
INNER JOIN hr_shiftdetails shiftDet ON shiftDet.`Code`=empShifts.`ShiftCode`
INNER JOIN hr_employeedepartmentdetails deptDet ON deptDet.`Emp_No`=perDet.`EMP_NO` AND deptDet.`ToDate` IS NULL
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = deptDet.`DeptCode`
WHERE perDet.`LEFT_DATE` IS NULL AND perDet.APPOINT_DATE <= @currentDate
AND (DATE(empShifts.`FromDate`)<=@currentDate AND DATE(empShifts.`ToDate`)>=@fromDate OR empShifts.`ToDate` IS NULL) ";


        if(pDeptID!=0)
        {
            sqlQuery += "  AND sd.`ParentID` ="+ pDeptID +"";
        }
        if(!string.IsNullOrEmpty(deptCode) && deptCode !="0")
        {
           sqlQuery +=" AND deptDet.`DeptCode`= @deptCode";
        }
        if(cityid!=0)
        {
            sqlQuery += " AND perdet.`P_CITY_CODE`=" + cityid + " ";
        }

        List<MySqlParameter> _params = new List<MySqlParameter>(){
            new MySqlParameter("@deptCode",deptCode),
            new MySqlParameter("@currentDate",new DateTime(year,month,26)),
            new MySqlParameter("@fromDate",new DateTime(yearDiff,monthDiff,25))
        };

        return DAL.ExecuteDataTable(_Connection, CommandType.Text, sqlQuery, _params.ToArray());


    }




    /// <summary>
    /// DataTable of adjustment (emp_no,adjustmentType,year,month)
    /// </summary>
    /// <param name="_connection">Open Mysql Connection</param>
    /// <param name="cityID">Required City VarChar(3)</param>
    /// <param name="year">Required  Year</param>
    /// <param name="month">Required Month</param>
    /// <param name="PartialAttendance">Whether process logs partially or not</param>
    /// <param name="dayStart">Month start day</param>
    /// <param name="dayEnd">Month end day</param>
    /// <returns> DataTable of adjustment (emp_no,adjustmentType,year,month)</returns>

    public static DataTable GetAdjustmentListsCityWise(MySqlConnection _connection, string cityID, int year, int month, bool PartialAttendance = false, int dayStart = -1, int dayEnd = -1)
    {
        var from = new DateTime();
        var to = new DateTime(year, month, 25);
        if (month - 1 == 0)
        {
            from = new DateTime(year - 1, 12, 26);
        }
        else { from = new DateTime(year, month - 1, 26); }

        string sqlQuery = @"SELECT
  adj.emp_no,
  adj.adjustmentType,
  adj.Year,
  adj.Month,
  adj.adjustmentDate
FROM hr_employeeattandenceadjust adj
  INNER JOIN hr_employeepersonaldetail perDet
    ON adj.emp_no = perDet.emp_no
WHERE adjustmentDate BETWEEN @from AND @to AND perDet.P_CITY_CODE = @P_CITY_CODE  AND perDet.EMP_STATUS <> 'I'
AND perDet.`LEFT_DATE` IS NULL  AND  perDet.APPOINT_DATE<=@currentDate ";
        //and perDet.IsExecutive=1
        List<MySqlParameter> _params = new List<MySqlParameter>();
        _params.Add(new MySqlParameter("@year", year));
        _params.Add(new MySqlParameter("@month", month));
        _params.Add(new MySqlParameter("@lastMonth", month - 1));
        _params.Add(new MySqlParameter("@from", from));
        _params.Add(new MySqlParameter("@to", to));
        _params.Add(new MySqlParameter("@P_CITY_CODE", cityID));
        _params.Add(new MySqlParameter("@currentDate", new DateTime(year, month, 25)));


        if (PartialAttendance)
        {
            sqlQuery += " AND DAY(adj.adjustmentDate)>=@startDay and DAY(adj.adjustmentDate)<=@endDay";
            _params.Add(new MySqlParameter("@startDay", dayStart));
            _params.Add(new MySqlParameter("@endDay", dayEnd));
        }
        return DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, _params.ToArray());
    }



    /// <summary>
    /// DataTable of adjustment (emp_no,adjustmentType,year,month)
    /// </summary>
    /// <param name="_connection">Open Mysql Connection</param>
    /// <param name="DepartmentID">Department ID VarChar(3)</param>
    /// <param name="year">Required  Year</param>
    /// <param name="month">Required Month</param>
    /// <param name="PartialAttendance">Whether process logs partially or not</param>
    /// <param name="dayStart">Month start day</param>
    /// <param name="dayEnd">Month end day</param>
    /// <returns>DataTable of adjustment (emp_no,adjustmentType,year,month)</returns>

    public static DataTable GetAdjustmentListsDepartmentWise(MySqlConnection _connection, string DepartmentID, int year, int month, bool PartialAttendance = false, int dayStart = -1, int dayEnd = -1, int cityid = 0,int pDept=0)
    {
        var from = new DateTime();
        var to = new DateTime(year, month, 25);
        if (month - 1 == 0)
        {
            from = new DateTime(year - 1, 12, 26);
        }
        else { from = new DateTime(year, month - 1, 26); }
        if (string.IsNullOrEmpty(DepartmentID))
        {
            throw new ArgumentException("Department ID cannot be left blank.");
        }
        if (DepartmentID.Length > 4)
        {
            throw new ArgumentException("In-Valid Department Code");
        }
        string sqlQuery = @"SELECT
  adj.emp_no,
  adj.adjustmentType,
  adj.Year,
  adj.Month,
  adj.adjustmentDate
FROM hr_employeeattandenceadjust adj
  INNER JOIN hr_employeepersonaldetail perDet
    ON adj.emp_no = perDet.emp_no
  INNER JOIN hr_employeedepartmentdetails deptDet
    ON perDet.emp_no = deptDet.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`=deptDet.`DeptCode`
WHERE Year = @year AND Month BETWEEN @lastMonth AND @month AND  adj.adjustmentDate BETWEEN @from AND @to AND perDet.EMP_STATUS = 'A' AND perDet.`LEFT_DATE` IS NULL
AND perDet.APPOINT_DATE <= @currentDate 
AND deptDet.FromDate <= @currentDate AND deptDet.Code = (SELECT
    MAX(he.Code)
  FROM hr_employeedepartmentdetails he
  WHERE he.emp_no = deptDet.emp_no)";


        if (cityid != 0)
        {
            sqlQuery += " AND perdet.`P_CITY_CODE`= " + cityid + " ";
        }
        if(pDept!=0)
        {
            sqlQuery += "  AND sd.`ParentID`=" + pDept + " ";
        }

        if (!string.IsNullOrEmpty(DepartmentID) && DepartmentID != "0")
        {
            sqlQuery += " AND deptDet.DeptCode =@deptCode ";
        }

        List<MySqlParameter> _params = new List<MySqlParameter>();
        _params.Add(new MySqlParameter("@year", year));
        _params.Add(new MySqlParameter("@month", month));
        _params.Add(new MySqlParameter("@lastMonth", month - 1));
        _params.Add(new MySqlParameter("@from", from));
        _params.Add(new MySqlParameter("@to", to));
        _params.Add(new MySqlParameter("@deptCode", DepartmentID));
        _params.Add(new MySqlParameter("@currentDate", new DateTime(year, month, DateTime.DaysInMonth(year, month))));


        if (PartialAttendance)
        {
            sqlQuery += " AND DAY(adj.adjustmentDate)>=@startDay and DAY(adj.adjustmentDate)<=@endDay";
            _params.Add(new MySqlParameter("@startDay", dayStart));
            _params.Add(new MySqlParameter("@endDay", dayEnd));
        }

        return DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, _params.ToArray());
    }


    /// <summary>
    /// DataTable of adjustment (emp_no,adjustmentType,year,month)
    /// </summary>
    /// <param name="_connection">Open Mysql Connection</param>
    /// <param name="DepartmentID">Department ID VarChar(3)</param>
    /// <param name="year">Required  Year</param>
    /// <param name="month">Required Month</param>
    /// <param name="PartialAttendance">Whether process logs partially or not</param>
    /// <param name="dayStart">Month start day</param>
    /// <param name="dayEnd">Month end day</param>
    /// <returns>DataTable of adjustment (emp_no,adjustmentType,year,month)</returns>

    public static DataTable GetAdjustmentListsForEmployee(MySqlConnection _connection, string EmpNo, int year, int month, bool PartialAttendance = false, int dayStart = -1, int dayEnd = -1)
    {
        var from = new DateTime();
        var to = new DateTime(year, month, 25);
        if (month - 1 == 0)
        {
            from = new DateTime(year - 1, 12, 26);
        }
        else { from = new DateTime(year, month - 1, 26); }
        if (string.IsNullOrEmpty(EmpNo))
        {
            throw new ArgumentException("Employee no cannot be blank");
        }

        //if (EmpNo.Length != 14)
        //{
        //    throw new ArgumentException("Employee No should be 14 characters in length");
        //}
        string sqlQuery = @"SELECT
  adj.emp_no,
  adj.adjustmentType,
  adj.Year,
  adj.Month,
  adj.adjustmentDate
FROM hr_employeeattandenceadjust adj
INNER JOIN hr_employeepersonaldetail perDet
 ON adj.emp_no = perDet.emp_no
WHERE adjustmentDate BETWEEN @from AND @to AND adj.emp_no=@emp_no 
AND perDet.APPOINT_DATE<=@currentDate  and  perDet.LEFT_DATE IS NULL";

        List<MySqlParameter> _params = new List<MySqlParameter>();
        _params.Add(new MySqlParameter("@year", year));
        _params.Add(new MySqlParameter("@month", month));
        _params.Add(new MySqlParameter("@lastMonth", month - 1));
        _params.Add(new MySqlParameter("@from", from));
        _params.Add(new MySqlParameter("@to", to));
        _params.Add(new MySqlParameter("@emp_no", EmpNo));
        _params.Add(new MySqlParameter("@currentDate", new DateTime(year, month, 25)));

        if (PartialAttendance)
        {
            sqlQuery += " AND DAY(adj.adjustmentDate)>=@startDay and DAY(adj.adjustmentDate)<=@endDay";
            _params.Add(new MySqlParameter("@startDay", dayStart));
            _params.Add(new MySqlParameter("@endDay", dayEnd));
        }

        return DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, _params.ToArray());
    }


    /// <summary>
    /// This function fetches employees' attendance logs department wise
    /// <para>
    /// Result set columns are
    /// <para> Emp_no (VarChar(14))</para>
    /// <para>Name (VarChar(45))</para>
    /// <para>CHECKTIME (DateTime)</para>
    /// <para>Month (Int)</para>
    /// <para>Year(Int)</para>
    /// <para>Day(Int)</para>
    /// <para>CHECKTYPE(VarChar(1) i.e. "Y" OR "O"</para>
    /// <para>City(VarChar(3))</para>
    /// <para>USERID (Int64)</para>
    /// </para>
    /// </summary>
    /// <param name="_connection">Open MySql Connection</param>
    /// <param name="DeptID">Required Department ID (VarChar(3))</param>
    /// <param name="year">Required Year</param>
    /// <param name="month">Required Month</param>
    /// <param name="PartialAttendance">Whether process logs partially or not</param>
    /// <param name="dayStart">Month start day</param>
    /// <param name="dayEnd">Month end day</param>
    /// <returns>employees' attendance logs department wise
    /// <para>
    /// Result set columns are
    /// <para> Emp_no (VarChar(14))</para>
    /// <para>Name (VarChar(45))</para>
    /// <para>CHECKTIME (DateTime)</para>
    /// <para>Month (Int)</para>
    /// <para>Year(Int)</para>
    /// <para>Day(Int)</para>
    /// <para>CHECKTYPE(VarChar(1) i.e. "Y" OR "O"</para>
    /// <para>City(VarChar(3))</para>
    /// <para>USERID (Int64)</para>
    /// </para>
    /// </returns>

    public static DataTable FetchAttendanceLogsDepartmentWise(MySqlConnection _connection, string DeptID, int year, int month, bool PartialAttendance = false, int dayStart = -1, int dayEnd = -1,int ciytid=0,int Pdept=0)
    {

        if (string.IsNullOrEmpty(DeptID))
        {
            throw new ArgumentException("Department ID cannot be blank");
        }

        if (DeptID.Length > 4)
        {
            throw new ArgumentException("In-Valid Department ID");
        }

        DataTable _empWithShiftCode_dt = new DataTable();

        string sqlQuery = @"SELECT
  perDet.emp_no,
  CONCAT(perDet.Name, '(', IFNULL(GetEmpJobDetailWithDate(@currntDate, perDet.emp_no), ''), ')') Name,
  GetEmpDepartmentNameAll(perDet.emp_no, @currntDate) Depart,
  (SELECT
      shitDet.ShiftCode
    FROM hr_employeeshifttimings shitDet
    WHERE shitDet.FromDate <= @currntDate AND shitDet.emp_no = perDet.emp_no
    ORDER BY shitDet.ID DESC LIMIT 1) ShiftCode
FROM hr_employeepersonaldetail perDet
  INNER JOIN hr_employeedepartmentdetails deptDet ON perDet.emp_no = deptDet.emp_no
INNER JOIN `hr_subdepartment` sd ON sd.`SDID`=deptDet.`DeptCode`
    
WHERE perDet.EMP_STATUS = 'A' AND  perDet.`LEFT_DATE` IS NULL
AND perDet.APPOINT_DATE <= @currntDate
AND perDet.APPOINT_DATE <= @currntDate
AND deptDet.FromDate <= @currntDate AND deptDet.Code = (SELECT
    MAX(deptDet2.Code)
  FROM hr_employeedepartmentdetails deptDet2
  WHERE deptDet2.emp_no = deptDet.emp_no)
AND GetEmpDepartmentNameAll(perDet.Emp_No,@currntDate) IS NOT NULL
";

     if(Pdept!=0)
        {
            sqlQuery += " AND sd.`ParentID`=" + Pdept + " ";
        }


      if(!string.IsNullOrEmpty(DeptID) && DeptID!="0")
        {
            sqlQuery += " AND deptDet.DeptCode = @Dept ";
        }
        
        if(ciytid!=0)
        {
            sqlQuery += " AND perdet.`P_CITY_CODE`=" + ciytid + " ";
        }

        List<MySqlParameter> _params = new List<MySqlParameter>(){
        new MySqlParameter("@Dept",DeptID),
        new MySqlParameter("@currntDate",new DateTime(year,month,25))
        };

        _empWithShiftCode_dt = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, _params.ToArray());

        if (_empWithShiftCode_dt != null)
        {
            if (_empWithShiftCode_dt.Rows.Count > 0)
            {
                for (int i = 0; i < _empWithShiftCode_dt.Rows.Count; i++)
                {
                    if (_empWithShiftCode_dt.Rows[i].Field<string>("ShiftCode") == "" || _empWithShiftCode_dt.Rows[i].Field<string>("ShiftCode") == null)
                    {
                        _empWithShiftCode_dt.Rows.RemoveAt(i);
                    }
                }
                _empWithShiftCode_dt = ProcessAttendencelog(_connection, year, month, LogsDataMode.DepartmentWise, DeptID, _empWithShiftCode_dt, PartialAttendance, dayStart, dayEnd,ciytid,Pdept);
            }
            else
            {
                throw new ArgumentException("No data found in selected month.");
            }
        }
        else
        {
            throw new ArgumentException("No data found in selected month.");
        }


        return _empWithShiftCode_dt;

    }


    /// <summary>
    /// This function fetches employees' attendance logs city wise
    /// <para>
    /// Result set columns are
    /// <para> Emp_no (VarChar(14))</para>
    /// <para>Name (VarChar(45))</para>
    /// <para>CHECKTIME (DateTime)</para>
    /// <para>Month (Int)</para>
    /// <para>Year(Int)</para>
    /// <para>Day(Int)</para>
    /// <para>CHECKTYPE(VarChar(1) i.e. "Y" OR "O"</para>
    /// <para>City(VarChar(3))</para>
    /// <para>USERID (Int64)</para>
    /// </para>
    /// </summary>
    /// <param name="_connection">Open MySql Connection</param>
    /// <param name="CityID">Required City ID (VarChar(3))</param>
    /// <param name="year">Required Year</param>
    /// <param name="month">Required Month</param>
    /// <returns>employees' attendance logs city wise
    /// <para>
    /// Result set columns are
    /// <para> Emp_no (VarChar(14))</para>
    /// <para>Name (VarChar(45))</para>
    /// <para>CHECKTIME (DateTime)</para>
    /// <para>Month (Int)</para>
    /// <para>Year(Int)</para>
    /// <para>Day(Int)</para>
    /// <para>CHECKTYPE(VarChar(1) i.e. "Y" OR "O"</para>
    /// <para>City(VarChar(3))</para>
    /// <para>USERID (Int64)</para>
    /// </para>
    /// </returns>

    public static DataTable FetchAttendanceLogsCityWise(MySqlConnection _connection, string CityID, int year, int month, bool PartialAttendance = false, int dayStart = -1, int dayEnd = -1)
    {

        if (string.IsNullOrEmpty(CityID))
        {
            throw new ArgumentException("Department ID cannot be blank");
        }

        if (CityID.Length > 4)
        {
            throw new ArgumentException("In-Valid Department ID");
        }
        DataTable _empWithShiftCode_dt = new DataTable();

        string sqlQuery = @"SELECT
  perDet.emp_no,
 perDet.NAME AS `Name`,
  -- CONCAT(perDet.Name, '(', IFNULL(GetEmpJobDetailWithDate(@currntDate, perDet.emp_no), ''), ')') Name,
GetEmpDepartmentNameAll(perDet.Emp_No,@currntDate)Depart,
  (SELECT
      shitDet.ShiftCode
    FROM hr_employeeshifttimings shitDet
    WHERE shitDet.FromDate <= @currntDate AND shitDet.emp_no = perDet.emp_no
    ORDER BY shitDet.ID DESC LIMIT 1) ShiftCode
FROM hr_employeepersonaldetail perDet
WHERE perDet.EMP_STATUS <> 'I' AND perDet.`LEFT_DATE` IS NULL
AND perDet.APPOINT_DATE <= @currntDate
AND perDet.P_CITY_CODE = @P_CITY_CODE 
AND GetEmpDepartmentNameAll(perDet.Emp_No,@currntDate) IS NOT NULL;
";
        //and perDet.IsExecutive=1
        List<MySqlParameter> _params = new List<MySqlParameter>(){
        new MySqlParameter("@P_CITY_CODE",CityID),
        new MySqlParameter("@currntDate",new DateTime(year,month,25))
        };

        _empWithShiftCode_dt = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, _params.ToArray());

        if (_empWithShiftCode_dt != null)
        {
            if (_empWithShiftCode_dt.Rows.Count > 0)
            {
                for (int i = 0; i < _empWithShiftCode_dt.Rows.Count; i++)
                {
                    if (_empWithShiftCode_dt.Rows[i].Field<string>("ShiftCode") == "" || _empWithShiftCode_dt.Rows[i].Field<string>("ShiftCode") == null)
                    {
                        _empWithShiftCode_dt.Rows.RemoveAt(i);
                    }
                }
                _empWithShiftCode_dt = ProcessAttendencelog(_connection, year, month, LogsDataMode.CityWise, CityID, _empWithShiftCode_dt, PartialAttendance, dayStart, dayEnd);
            }
            else
            {
                throw new ArgumentException("No data found in selected month.");
            }
        }
        else
        {
            throw new ArgumentException("No data found in selected month.");
        }


        return _empWithShiftCode_dt;


    }

    /// <summary>
    /// This function fetches employees' attendance logs Employee wise
    /// <para>
    /// Result set columns are
    /// <para> Emp_no (VarChar(14))</para>
    /// <para>Name (VarChar(45))</para>
    /// <para>CHECKTIME (DateTime)</para>
    /// <para>Month (Int)</para>
    /// <para>Year(Int)</para>
    /// <para>Day(Int)</para>
    /// <para>CHECKTYPE(VarChar(1) i.e. "Y" OR "O"</para>
    /// <para>City(VarChar(3))</para>
    /// <para>USERID (Int64)</para>
    /// </para>
    /// </summary>
    /// <param name="_connection">Open MySql Connection</param>
    ///<param name="EmpNo">Employee No (VarChar(14))</param>
    /// <param name="year">Required Year</param>
    /// <param name="month">Required Month</param>
    /// <param name="PartialAttendance">Whether process logs partially or not</param>
    /// <param name="dayStart">Month start day</param>
    /// <param name="dayEnd">Month end day</param>
    /// <returns>employees' attendance logs Employee wise
    /// <para>
    /// Result set columns are
    /// <para> Emp_no (VarChar(14))</para>
    /// <para>Name (VarChar(45))</para>
    /// <para>CHECKTIME (DateTime)</para>
    /// <para>Month (Int)</para>
    /// <para>Year(Int)</para>
    /// <para>Day(Int)</para>
    /// <para>CHECKTYPE(VarChar(1) i.e. "Y" OR "O"</para>
    /// <para>City(VarChar(3))</para>
    /// <para>USERID (Int64)</para>
    /// </para>
    /// </returns>


    public static DataTable FetchAttendanceLogsEmployeeWise(MySqlConnection _connection, string EmpNo, int year, int month, bool PartialAttendance = false, int dayStart = -1, int dayEnd = -1)
    {

        if (string.IsNullOrEmpty(EmpNo))
        {
            throw new ArgumentException("Employee No cannot be blank");
        }

        //if (EmpNo.Length != 14)
        //{
        //    throw new ArgumentException("Employee No should be 14 characters in length");
        //}
        DataTable _empWithShiftCode_dt = new DataTable();

        string sqlQuery = @"SELECT
  perDet.emp_no,
 -- CONCAT(perDet.Name) NAME,
  CONCAT(perDet.Name, '(', IFNULL(GetEmpJobDetailWithDate(@currntDate, perDet.emp_no), ''), ')') Name,
GetEmpDepartmentNameAll(perDet.Emp_No,@currntDate)Depart,
  (SELECT
      shitDet.ShiftCode
    FROM hr_employeeshifttimings shitDet
    WHERE shitDet.FromDate <= @currntDate AND shitDet.emp_no = perDet.emp_no
    ORDER BY shitDet.ID DESC LIMIT 1) ShiftCode
FROM hr_employeepersonaldetail perDet
WHERE perDet.APPOINT_DATE <= @currntDate
AND perDet.EMP_NO=@empno and perDet.`LEFT_DATE` IS NULL
AND GetEmpDepartmentNameAll(perDet.Emp_No,@currntDate) IS NOT NULL
LIMIT 1";

        List<MySqlParameter> _params = new List<MySqlParameter>(){
        new MySqlParameter("@empno",EmpNo),
        new MySqlParameter("@currntDate",new DateTime(year,month,25))
        };

        _empWithShiftCode_dt = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, _params.ToArray());

        if (_empWithShiftCode_dt != null)
        {
            if (_empWithShiftCode_dt.Rows.Count > 0)
            {
                for (int i = 0; i < _empWithShiftCode_dt.Rows.Count; i++)
                {
                    if (_empWithShiftCode_dt.Rows[i].Field<string>("ShiftCode") == "" || _empWithShiftCode_dt.Rows[i].Field<string>("ShiftCode") == null)
                    {
                        _empWithShiftCode_dt.Rows.RemoveAt(i);
                    }
                }
                _empWithShiftCode_dt = ProcessAttendencelog(_connection, year, month, LogsDataMode.EmployeeWise, EmpNo, _empWithShiftCode_dt, PartialAttendance, dayStart, dayEnd);
            }
            else
            {
                throw new ArgumentException("No data found in selected month.");
            }
        }
        else
        {
            throw new ArgumentException("No data found in selected month.");
        }


        return _empWithShiftCode_dt;


    }


    /// <summary>
    /// Merges Shift DataSource with LogsData
    /// </summary>
    /// <param name="_connection">Open MySql Connection</param>
    /// <param name="year">Current Year</param>
    /// <param name="month">Current Month</param>
    /// <param name="_logsDataMode">Mode i.e. CityWise,DepartmentWise or EmployeeWise (Enumeration) /></param>
    /// <param name="ModeID">CityID,DepartmentID Or Employee No (N.B. Depends Enum Value)</param>
    /// <param name="_shiftCodeEmpWise_dt">DataSource of EmpNo with their shiftcodes</param>
    /// <param name="PartialAttendance">Whether process logs partially or not</param>
    /// <param name="dayStart">Month start day</param>
    /// <param name="dayEnd">Month end day</param>
    /// <returns>Processed DataTable</returns>
    public static DataTable ProcessAttendencelog(MySqlConnection _connection, int year, int month, LogsDataMode _logsDataMode, string ModeID, DataTable _shiftCodeEmpWise_dt, bool PartialAttendance = false, int dayStart = -1, int dayEnd = -1,int cityid=0,int pDept=0)
    {

        var from = new DateTime();
        var to = new DateTime(year, month, 26);
        if (month - 1 == 0)
        {
            from = new DateTime(year - 1, 12, 26);
        }
        else { from = new DateTime(year, month - 1, 26); }
        string sqlQuery = "";
        List<MySqlParameter> _params = new List<MySqlParameter>();
        _params.Add(new MySqlParameter("@year", year));
        _params.Add(new MySqlParameter("@month", month));
        _params.Add(new MySqlParameter("@lastMonth", month - 1));
        _params.Add(new MySqlParameter("@from", from));
        _params.Add(new MySqlParameter("@to", to));
        _params.Add(new MySqlParameter("@currentDate", new DateTime(year, month, 25)));

        if (_logsDataMode == LogsDataMode.DepartmentWise)
        {
            /*       04-Aug-2016 (B/C Status Column)     
              
              sqlQuery = @"SELECT
              att.emp_no,
            ''Name,
            ''Depart,
              att.CHECKTIME,
              att.Month,
              att.Year,
              att.Day,
              att.CHECKTYPE,
              att.City,
              att.USERID  
            FROM hr_employeeattendance att,
                 (( SELECT
                     perDet.emp_no,
                     (SELECT
                         deptDet.DeptCode dCode
                       FROM hr_employeedepartmentdetails  deptDet
                       WHERE deptDet.FromDate <= @currentDate AND deptDet.emp_no = perDet.emp_no
                       ORDER BY deptDet.Code DESC LIMIT 1) dCode
                   FROM hr_employeepersonaldetail perDet
                   WHERE perDet.EMP_STATUS <> 'I' AND perDet.APPOINT_DATE<=@currentDate )) deptt

            WHERE att.Year = @year AND att.Month = @month AND deptt.dCode=@Dept AND   att.emp_no=deptt.emp_no ";
             */


            sqlQuery = @"
                SELECT
                att.emp_no,
                ''Name,
                ''Depart,
                att.CHECKTIME,
                att.Month,
                att.Year,
                att.Day,
                att.CHECKTYPE,
                att.City,
                att.USERID  
                FROM hr_employeeattendance att,
                ( SELECT
                perDet.emp_no,
                (SELECT
                deptDet.DeptCode dCode
                FROM hr_employeedepartmentdetails  deptDet
                WHERE deptDet.FromDate <= @currentDate AND deptDet.emp_no = perDet.emp_no
                AND deptDet.ToDate IS NULL
                ORDER BY deptDet.Code DESC LIMIT 1) dCode,
                (SELECT
                sd.ParentID pdCode
                FROM hr_employeedepartmentdetails  deptDet
                INNER JOIN `hr_subdepartment` sd ON sd.SDID = deptDet.DeptCode
                WHERE deptDet.FromDate <= @currentDate AND deptDet.emp_no = perDet.emp_no
                AND deptDet.ToDate IS NULL
                ORDER BY deptDet.Code DESC LIMIT 1) pdCode
                FROM hr_employeepersonaldetail perDet  
                WHERE perDet.EMP_STATUS <> 'I' AND perDet.`LEFT_DATE` IS NULL AND   perDet.APPOINT_DATE<=@currentDate ";

            if(cityid!=0)
            {
                sqlQuery += "   AND perdet.`P_CITY_CODE`=" + cityid + " ";
            }

sqlQuery += " ) deptt WHERE att.Status<>'D' AND att.`CHECKTIME` BETWEEN @from AND @to " +
                "   and  att.emp_no=deptt.emp_no ";

            if(pDept!=0)
            {
                sqlQuery += " AND deptt.pdCode = "+pDept+" ";
            }
            if (!string.IsNullOrEmpty(ModeID) && ModeID!="0")
            {
                sqlQuery += " AND deptt.dCode=@Dept ";
            }

            _params.Add(new MySqlParameter("@Dept", ModeID));

            
        }
        else if (_logsDataMode == LogsDataMode.CityWise)
        {
            /* 
             04-Aug-2016 (B/C Status Column)
             * sqlQuery = @"SELECT
  att.emp_no,
''Name,
''Depart,
  att.CHECKTIME,
  att.Month,
  att.Year,
  att.Day,
  att.CHECKTYPE,
  att.City,
  att.USERID  
FROM hr_employeeattendance att,
     (( SELECT
         perDet.emp_no,
         perDet.P_CITY_CODE cityID,
         (SELECT
             deptDet.DeptCode dCode
           FROM hr_employeedepartmentdetails  deptDet
           WHERE deptDet.FromDate <= @currentDate AND deptDet.emp_no = perDet.emp_no
           ORDER BY deptDet.Code DESC LIMIT 1) dCode
       FROM hr_employeepersonaldetail perDet
       WHERE perDet.EMP_STATUS <> 'I' AND perDet.APPOINT_DATE<=@currentDate AND perDet.P_CITY_CODE=@P_CITY_CODE)) deptt

WHERE att.Year = @year AND att.Month = @month AND   att.emp_no=deptt.emp_no AND deptt.cityID=@P_CITY_CODE "; */



            sqlQuery = @"SELECT
  att.emp_no,
''Name,
''Depart,
  att.CHECKTIME,
  att.Month,
  att.Year,
  att.Day,
  att.CHECKTYPE,
  att.City,
  att.USERID  
FROM hr_employeeattendance att,
     (( SELECT
         perDet.emp_no,
         perDet.P_CITY_CODE cityID,
         (SELECT
             deptDet.DeptCode dCode
           FROM hr_employeedepartmentdetails  deptDet
           WHERE deptDet.FromDate <= @currentDate AND deptDet.emp_no = perDet.emp_no
           ORDER BY deptDet.Code DESC LIMIT 1) dCode
       FROM hr_employeepersonaldetail perDet
       WHERE perDet.EMP_STATUS <> 'I' AND perDet.`LEFT_DATE` IS NULL  AND perDet.APPOINT_DATE<=@currentDate AND perDet.P_CITY_CODE=@P_CITY_CODE )) deptt

WHERE att.Status<>'D'   AND att.`CHECKTIME` BETWEEN @from AND @to AND   att.emp_no=deptt.emp_no AND deptt.cityID=@P_CITY_CODE ";
            //and perDet.IsExecutive=1
            _params.Add(new MySqlParameter("@P_CITY_CODE", ModeID));

        }
        else
        {

            /* 
             04-Aug-2016 (B/C Status Column)
              sqlQuery = @"SELECT
  att.emp_no,
''Name,
''Depart,
  att.CHECKTIME,
  att.Month,
  att.Year,
  att.Day,
  att.CHECKTYPE,
  att.City,
  att.USERID
FROM hr_employeeattendance att,
     ((SELECT
           perDet.emp_no,
           (SELECT
               deptDet.DeptCode dCode
             FROM hr_employeedepartmentdetails deptDet
             WHERE deptDet.FromDate <= @currentDate AND deptDet.emp_no = perDet.emp_no
             ORDER BY deptDet.Code DESC LIMIT 1) dCode
         FROM hr_employeepersonaldetail perDet
         WHERE perDet.EMP_STATUS <> 'I' AND perDet.APPOINT_DATE <= @currentDate AND perDet.emp_no = @empno LIMIT 1)) deptt

WHERE att.Year = @year AND att.Month = @month AND att.emp_no = @empno AND att.emp_no = deptt.emp_no"; */



            sqlQuery = @"SELECT
  att.emp_no,
''Name,
''Depart,
  att.CHECKTIME,
  att.Month,
  att.Year,
  att.Day,
  att.CHECKTYPE,
  att.City,
  att.USERID
FROM hr_employeeattendance att,
     ((SELECT
           perDet.emp_no,
           (SELECT
               deptDet.DeptCode dCode
             FROM hr_employeedepartmentdetails deptDet
             WHERE deptDet.FromDate <= @currentDate AND deptDet.emp_no = perDet.emp_no
             ORDER BY deptDet.Code DESC LIMIT 1) dCode
         FROM hr_employeepersonaldetail perDet
         WHERE perDet.EMP_STATUS <> 'I' AND perDet.`LEFT_DATE` IS NULL AND perDet.APPOINT_DATE <= @currentDate AND perDet.emp_no = @empno LIMIT 1)) deptt

WHERE att.Status<>'D' and  att.`CHECKTIME` BETWEEN @from AND @to AND att.emp_no = @empno AND att.emp_no = deptt.emp_no";

            _params.Add(new MySqlParameter("@empno", ModeID));

        }


        if (PartialAttendance)
        {
            sqlQuery += " and att.Day>=@dayFrom AND att.Day<=@dayTo";
            _params.Add(new MySqlParameter("@dayFrom", dayStart));
            _params.Add(new MySqlParameter("@dayTo", dayEnd));
        }


        DataTable _fetchedAttLogs_dt = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, _params.ToArray());

        DataTable _fetchedAttLogsCloned_dt = _fetchedAttLogs_dt.Clone();
        _fetchedAttLogsCloned_dt.Clear();


        foreach (DataRow dr in _shiftCodeEmpWise_dt.Rows)
        {
            DataRow[] _filteredLogsEmpWise = _fetchedAttLogs_dt.Select("emp_no = '" + dr["emp_no"].ToString().Trim() + "'");

            if (_filteredLogsEmpWise != null && _filteredLogsEmpWise.Count() > 0)
            {
                foreach (DataRow _filteredEmpLog in _filteredLogsEmpWise)
                {
                    DataRow row = _fetchedAttLogsCloned_dt.NewRow();
                    row["emp_no"] = dr["emp_no"].ToString();
                    row["Name"] = dr["Name"].ToString();
                    row["Depart"] = dr["Depart"].ToString();
                    row["CHECKTIME"] = _filteredEmpLog["CHECKTIME"];
                    row["CHECKTYPE"] = _filteredEmpLog["CHECKTYPE"];
                    row["City"] = _filteredEmpLog["City"];
                    row["USERID"] = _filteredEmpLog["USERID"];
                    row["Year"] = _filteredEmpLog["Year"];
                    row["Month"] = _filteredEmpLog["Month"];
                    row["Day"] = _filteredEmpLog["Day"];

                    _fetchedAttLogsCloned_dt.Rows.Add(row);
                }
            }
            else
            {
                DataRow row = _fetchedAttLogsCloned_dt.NewRow();
                row["emp_no"] = dr["emp_no"].ToString();
                row["Name"] = dr["Name"].ToString();
                row["Depart"] = dr["Depart"].ToString();
                row["CHECKTIME"] = DBNull.Value;
                row["CHECKTYPE"] = DBNull.Value;
                row["City"] = DBNull.Value;
                row["USERID"] = DBNull.Value;

                _fetchedAttLogsCloned_dt.Rows.Add(row);
            }
        }

        return _fetchedAttLogsCloned_dt;
    }
    public static int MasterDetailEntry(DataTable _dataTable, MySqlConnection _connection, string FieldTerminator = "\t", string LineTerminator = "\n", bool IgnoreColumnsName = false)
    {
        MySqlConnection myCon = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);
        List<string> csvFiles = new List<string>();
        string CSV = "";
        int NumberOfRecordsInserted = 0;
        try
        {
                try
                {
                    for (int i = 0; i < _dataTable.Rows.Count; i++)
                    {
                        if (myCon.State != ConnectionState.Open)
                            myCon.Open();
                        string _sqlQuery = @"INSERT INTO hr_employeeattendanceprocess (Year, Month, emp_no, city, Absents, Sundays, Holidays, Late, ruleAbsents, Notout, adjustmentLate, 
                            adjustmentRAbsent, CreatedBy, Created_Date)  VALUES
                              ('" + _dataTable.Rows[i]["year"] + "', '" + _dataTable.Rows[i]["Month"] + "', '" + _dataTable.Rows[i]["emp_no"] + "', '" + _dataTable.Rows[i]["city"] + "', '" + _dataTable.Rows[i]["Absents"] + "', '" + _dataTable.Rows[i]["Sundays"] + "', '" + _dataTable.Rows[i]["Holidays"] + "', '" + _dataTable.Rows[i]["Late"] + "', '" + _dataTable.Rows[i]["ruleAbsents"] + "', '" + _dataTable.Rows[i]["Notout"] + "', '" + _dataTable.Rows[i]["adjustmentLate"] + "', '" + _dataTable.Rows[i]["adjustmentRAbsent"] + "', '" + _dataTable.Rows[i]["CreatedBy"] + "', sysdate()) ;";


                        int noOfRowsInserted = DAL.ExecuteNonQuery(myCon, CommandType.Text, _sqlQuery);
                        NumberOfRecordsInserted += noOfRowsInserted;
                        if (myCon.State != ConnectionState.Closed)
                            myCon.Close();
                        if (noOfRowsInserted == -1)
                        {
                            throw new ArgumentException("Error while inserting data in the database.");
                        }


                        //using (_connection)
                        //{
                            /*string _sqlDQuery = @"delete from hr_employeeattendanceprocess where year = @Year and month = @Month and emp_no = @Emp_No and city = @City;";
                            List<MySqlParameter> Delparam = new List<MySqlParameter>()
                                {
                                  new MySqlParameter("@Year",_dataTable.Rows[i]["year"]),
                                  new MySqlParameter("@Month",_dataTable.Rows[i]["month"]),
                                  new MySqlParameter("@Emp_No",_dataTable.Rows[i]["emp_no"]),
                                  new MySqlParameter("@City",_dataTable.Rows[i]["city"]),
                                };
                            int noOfRowsDeleted = DAL.ExecuteNonQuery(_connection, CommandType.Text, _sqlDQuery, Delparam.ToArray());*/

                            /*try
                            {
                                MySqlDataAdapter MySqlDataAdapter = new MySqlDataAdapter();
                                MySqlDataAdapter.SelectCommand = new MySqlCommand("", new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString));
                                MySqlDataAdapter.SelectCommand.CommandType = CommandType.Text;
                                MySqlDataAdapter.SelectCommand.CommandText = @"INSERT INTO hr_employeeattendanceprocess
                            (Year, Month, emp_no, city, Absents, Sundays, Holidays, Late, ruleAbsents, Notout, adjustmentLate, 
                            adjustmentRAbsent, CreatedBy, Created_Date)  
                            VALUES
                              (
                                '"+_dataTable.Rows[i]["year"]+"', '"+_dataTable.Rows[i]["Month"]+"', '"+_dataTable.Rows[i]["emp_no"]+"', '"+_dataTable.Rows[i]["city"]+"', '"+_dataTable.Rows[i]["Absents"]+"', '"+_dataTable.Rows[i]["Sundays"]+"', '"+_dataTable.Rows[i]["Holidays"]+"', '"+_dataTable.Rows[i]["Late"]+"', '"+_dataTable.Rows[i]["ruleAbsents"]+"', '"+_dataTable.Rows[i]["Notout"]+"', '"+_dataTable.Rows[i]["adjustmentLate"]+"', '"+_dataTable.Rows[i]["adjustmentRAbsent"]+"', '"+_dataTable.Rows[i]["CreatedBy"]+"', sysdate()) ;";
                                *//*MySqlCommand MySqlCommand = new MySqlCommand();
                                if (_connection.State != ConnectionState.Open)
                                    _connection.Open();
                                MySqlCommand.Connection = _connection;
                                MySqlCommand.CommandText = "sp_getEmp_Dates";
                                MySqlCommand.CommandType = CommandType.StoredProcedure;
                                MySqlCommand.CommandTimeout = 6000000;
                                MySqlCommand.Parameters.AddWithValue("@pYear", "2017");
                                MySqlCommand.Parameters.AddWithValue("@pMonth", "05");
                                MySqlCommand.Parameters.AddWithValue("@pEmpNo", "00000000000286");*/

                                /*MySqlDataAdapter.Fill(delDays_dt);
                                //MySqlCommand.Parameters.Clear();
                            }
                            catch (Exception ex)
                            {
                                string a = "";
                                a = ex.Message;
                            }*/

                            
                        //}
                    }
                }
                catch (ArgumentException ex)
                {

                        ErrorLogger.LogError(ex);
                        throw;
                }
                catch (MySqlException ex)
                {
                    ErrorLogger.LogError(ex);
                    throw;
                }
                catch (Exception ex)
                {
                    
                    ErrorLogger.LogError(ex);
                    throw;
                }

            /*string csvFileName = _dataTable.ConvertDtToCsv(FieldTerminator, LineTerminator);
            csvFiles.Add(csvFileName);
            CSV = csvFileName;
            MySqlBulkLoader bLoader = new MySqlBulkLoader(_connection);
            bLoader.TableName = _dataTable.TableName;
            bLoader.FieldTerminator = FieldTerminator;
            bLoader.LineTerminator = LineTerminator;
            bLoader.Timeout = 10 * 60 * 10;
            bLoader.FileName = csvFileName;
            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }
            bLoader.NumberOfLinesToSkip = IgnoreColumnsName == true ? 1 : 0;
            NumberOfRecordsInserted = bLoader.Load();*/
        }
        catch(Exception ex)
        {
            throw;
        }
        finally
        {

            try
            {
                //foreach (string fileName in csvFiles)
                {
                    File.Delete(CSV);
                }
            }
            catch
            {

            }


        }
        return NumberOfRecordsInserted;

    }

    public static int MasterDetailEntry(DataSet excelDataSet, MySqlConnection serverConnection, DataTable dbDatatable)
    {
        List<string> csvFiles = new List<string>();
        int result = 0;
        try
        {

            foreach (DataTable _dataTable in excelDataSet.Tables)
            {


                string csvFileName = _dataTable.ConvertDtToCsv(dbDatatable);
                csvFiles.Add(csvFileName);
                MySqlBulkLoader bulkDumper = new MySqlBulkLoader(serverConnection);
                bulkDumper.TableName = _dataTable.TableName;

                bulkDumper.FieldTerminator = "\t";
                bulkDumper.LineTerminator = "\n";
                bulkDumper.FileName = csvFileName;
                bulkDumper.NumberOfLinesToSkip = 0;
                bulkDumper.ConflictOption = MySqlBulkLoaderConflictOption.Replace;

                result += bulkDumper.Load();
            }
        }
        catch
        {
            throw;
        }
        finally
        {

            try
            {
                foreach (string fileName in csvFiles)
                {
                    File.Delete(fileName);
                }
            }
            catch
            {

            }
        }
        return result;
    }

    /// <summary>
    /// Performing audit for backup
    /// </summary>
    /// <param name="_connection">Open MySql Connection</param>
    /// <param name="tableName">Name of Table</param>
    /// <param name="OpType">"U" for update and "D" for delete</param>
    /// <param name="paramaters">List of primary key , keyValue pairs</param>
    public static void AuditChanges(MySqlConnection _connection, string tableName, string OpType, params MySqlParameter[] paramaters)
    {
        using (MySqlCommand cmd = _connection.CreateCommand())
        {

            string tblPk = "";

            if (paramaters == null)
            {
                throw new ArgumentException("Parameters cannot be null");
            }
            if (paramaters.Count() == 0)
            {
                throw new ArgumentException("Number of parameters cannot be zero");
            }

            string selecQuery = string.Format(@"select * from {0} where 1=1 ", tableName);

            foreach (var param in paramaters)
            {
                selecQuery += string.Concat(" and ", param.ParameterName.Replace("@", ""), "=", param.ParameterName);
                //tblPk += string.Concat(param.Value,"-");
            }
            tblPk = string.Join("$$", paramaters.Select(a => string.Format("{0}={1}", a.ParameterName.Replace("@", ""), a.Value.ToString().ToSQuote())).ToArray());
            cmd.Connection = _connection;
            var resultSet = DAL.ExecuteDataTable(_connection, CommandType.Text, selecQuery, paramaters);

            string Values = GetConcatenatedValues(resultSet);

            AuditChanges(_connection, tableName, Values, tblPk, OpType);

        }
    }
    /// <summary>
    /// Performing audit for backup
    /// </summary>
    /// <param name="_connection">Open MySql Connection</param>
    /// <param name="tableName">Name of Table</param>
    /// <param name="values">Concated list of values</param>
    /// <param name="tblPk">Table primary key</param>
    /// <param name="OpType">Operation type "U" for update and "D" for delete</param>
    public static void AuditChanges(MySqlConnection _connection, string tableName, string values, string tblPk, string OpType)
    {
        using (MySqlCommand cmd = _connection.CreateCommand())
        {



            if (string.IsNullOrEmpty(tableName))
            {
                throw new ArgumentException("Table Name cannot be null");
            }

            cmd.Connection = _connection;


            List<MySqlParameter> _params = new List<MySqlParameter>();

            _params.Add(new MySqlParameter("@TblName", tableName));
            _params.Add(new MySqlParameter("@Vals", values));
            _params.Add(new MySqlParameter("@OptType", OpType));
            _params.Add(new MySqlParameter("@TblPk", tblPk));
            _params.Add(new MySqlParameter("@UserID", StateHelper.userid));

            DAL.ExecuteNonQuery(_connection, CommandType.StoredProcedure, "AuditChanges", _params.ToArray());

        }
    }

    /// <summary>
    /// Gets Concatenated value of all rows and columns in datatable
    /// </summary>
    /// <param name="resultSet">Source datatable</param>
    /// <returns>Concatenated value of all rows and columns in datatable</returns>
    private static string GetConcatenatedValues(DataTable resultSet)
    {
        StringBuilder sb = new StringBuilder();
        List<Type> sQouteTypes = new List<Type>(){
        {typeof(char)},{typeof(DateTime)},{typeof(string)},{typeof(TimeSpan)}};

        //List<Type> withoutQutes = new List<Type>(){
        //{typeof(bool)},{typeof(decimal)},
        //{typeof(double)},{typeof(float)},
        //{typeof(int)},{typeof(uint)},
        //{typeof(long)},{typeof(ulong)},
        //{typeof(short)},{typeof(ushort)}
        //};


        for (int row = 0; row < resultSet.Rows.Count; row++)
        {
            for (int col = 0; col < resultSet.Columns.Count; col++)
            {
                try
                {
                    sb.AppendFormat("[{0}]=", resultSet.Columns[col]);
                    if (resultSet.Columns[col].DataType == typeof(DateTime))
                    {
                        try
                        {
                            var _date = Convert.ToDateTime(resultSet.Rows[row][col].ToString());
                            sb.Append(_date.ToString("yyyy/MM/dd HH:mm:ss").ToSQuote());
                        }
                        catch (Exception)
                        {

                            sb.Append("null");
                        }

                    }
                    else if (sQouteTypes.Any(a => a == resultSet.Columns[col].DataType))
                    {
                        // if(resultSet.Rows[row][col].ToString().Equals("null",StringComparison.InvariantCultureIgnoreCase))
                        if (resultSet.Rows[row][col] == DBNull.Value || resultSet.Rows[row][col] == null)
                        {
                            sb.Append("null");
                        }
                        else
                        {
                            sb.Append(resultSet.Rows[row][col].ToString().ToSQuote());
                        }
                    }
                    else
                    {

                        if (resultSet.Rows[row][col] == DBNull.Value || resultSet.Rows[row][col] == null)
                        {
                            sb.Append("null");
                        }
                        else
                        {
                            sb.Append(resultSet.Rows[row][col].ToString());
                        }


                    }
                    sb.Append("$$");
                }
                catch
                {
                    // just ignoring error , it's most probably string concatenation error :-)
                    continue;
                }
            }
            sb.AppendFormat("####");
        }



        return sb.ToString();
    }



    public static bool isFinalCommssionProcess(MySqlConnection con,int month,int year,string cityId)
    {
        bool isProcess = false;

        string query = $@"select * from is_final_commission_process  where  CityID='{cityId}' AND MONTH={month} AND YEAR={year}";
        var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, query);
        if (resultSet != null && resultSet.Rows.Count == 1)
        {
            isProcess = true;    
        }

        return isProcess;
    }


    /// <summary>
    /// Checks Whether Processes (e.g. Salary Process,Commission Process etc..) have been closed or not.
    /// Means all Salary Slips have been distributed
    /// </summary>
    /// <param name="_connection">Open MysqlConnectioin</param>
    /// <param name="year">Selected Year</param>
    /// <param name="month">Selected Month</param>
    /// <param name="locID">Station Location ID</param>
    /// <returns>Processes Status (i.e. Closed Or Not)</returns>
    /// 





    public static bool IsProcessesClosed(MySqlConnection _connection, int year, int month, string locID)
    {
        bool isLocked = false;

        if (string.IsNullOrEmpty(locID))
        {
            throw new ArgumentException("Location ID of city cannot be empty or null.");
        }
        if (locID.Length != 3)
        {
            throw new ArgumentException("Location ID parameter error.Invalid Location ID length.");

        }



        var currentMonth = new DateTime(year, month, 1);


        /* Checking whether Process has been locked or not */
        string sqlQuery = @"
SELECT
  IF(EXISTS ((SELECT
        1
      FROM hr_closeprocesses clp
      WHERE clp.City = @City
      AND clp.Year = @year
      AND clp.Month = @Month)), 1, 0) CurrentClosed,

  IF(
  EXISTS ((SELECT
        1
      FROM hr_closeprocesses clp
      WHERE clp.City = @City
      AND clp.Year = @pYear
      AND clp.Month = @pMonth)), 1, 0
  ) PreviouseClosed;
";

        List<MySqlParameter> _params = new List<MySqlParameter>();

        _params.Add(new MySqlParameter("@Year", currentMonth.Year));
        _params.Add(new MySqlParameter("@pYear", currentMonth.AddMonths(-1).Year));
        _params.Add(new MySqlParameter("@Month", currentMonth.Month));
        _params.Add(new MySqlParameter("@pMonth", currentMonth.AddMonths(-1).Month));
        _params.Add(new MySqlParameter("@City", locID));


        var resultSet = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, _params.ToArray());

        /* 
         0=Not Closed
         1=Closed
         */
        if (resultSet != null && resultSet.Rows.Count == 1)
        {
            if (int.Parse(resultSet.Rows[0]["PreviouseClosed"].ToString()) == 0)
            {
                throw new ArgumentException(
                    string.Format("You should first close processes for the month {0} .", currentMonth.AddMonths(-1).ToString("MMMM,yyyy").ToDQuote())
                    );
            }

            isLocked = int.Parse(resultSet.Rows[0]["CurrentClosed"].ToString()) == 1;
        }

        return isLocked;
    }

    /// <summary>
    /// Get List of days for which are holidays in give year and month departmentWise
    /// </summary>
    /// <param name="_connection">Open MySqlConnection</param>
    /// <param name="year">Year </param>
    /// <param name="month">Month</param>
    /// /// <param name="cityCode">Location ID (3 chars)</param>
    /// <param name="excludeSundays">Whether to include Sundays or Not</param>
    /// <returns>Get List of days for which are holidays in give year and month departmentWise</returns>
    public static List<int> GetHolidaysCityWise(MySqlConnection _connection, int year, int month, string cityCode, bool excludeSundays = true)
    {
        List<int> _HolidaysList = new List<int>();

        string sqlQuery = @"
SELECT
  ho.FromDate,
  ho.ToDate
FROM hr_gazetted_holidays ho
WHERE YEAR = @year AND MONTH = @month AND Holiday_flag = 'All'
GROUP BY YEAR,
         MONTH,DAY(ho.FromDate)
UNION DISTINCT
SELECT
  hol.FromDate,
  hol.ToDate
FROM hr_gazetted_holidays hol
  INNER JOIN hr_department hd
    ON hol.Holiday_flag = hd.city_id  
WHERE hol.YEAR = @year AND hol.MONTH = @month AND hd.city_id=@city
GROUP BY YEAR,
         MONTH,DAY(hol.FromDate)";
        List<MySqlParameter> _params = new List<MySqlParameter>() { 
        
        new MySqlParameter("@year",year),
        new MySqlParameter("@month",month),
        new MySqlParameter("@city",cityCode.Trim())        
        };

        var fetchedHolidays = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, _params.ToArray());



        if (fetchedHolidays != null)
        {
            foreach (DataRow row in fetchedHolidays.Rows)
            {
                if (excludeSundays)
                    _HolidaysList.AddRange(LCS.GetListOfDaysExcludingWeekDay(row.Field<DateTime>("ToDate"),
                        row.Field<DateTime>("FromDate"),
                        DayOfWeek.Sunday));
                else
                {
                    _HolidaysList.AddRange(GetListOfDays(row.Field<DateTime>("ToDate"),
                     row.Field<DateTime>("FromDate")));
                }

            }

        }

        return _HolidaysList;
    }
    public static int NumberOfParticularDaysInMonth(int year, int month, DayOfWeek dayOfWeek)
    {
        DateTime startDate = new DateTime(year, month, 1);
        int totalDays = startDate.AddMonths(1).Subtract(startDate).Days;

        int answer = Enumerable.Range(1, totalDays)
            .Select(item => new DateTime(year, month, item))
            .Where(date => date.DayOfWeek == dayOfWeek)
            .Count();

        return answer;
    }

    /// <summary>
    /// Gets abbreviated Month Name
    /// </summary>
    /// <param name="Month">Month value</param>
    /// <returns>Abbreviated Month Name</returns>
    public static string ToShortMonthName(int Month)
    {
        return CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(Month);
    }

    /// <summary>
    /// Gets Employee's CityCode (Varchar(3))
    /// </summary>
    /// <param name="_connection">Opem Mysql Connection</param>
    /// <param name="EmpNo">EmpNo (14 Char)</param>
    /// <returns>Employee's CityCode (Varchar(3))</returns>
    public static string GetEmployeeCityCode(MySqlConnection _connection, string EmpNo)
    {
        string cityID = "";

        string sqlQuery = @"SELECT he.P_CITY_CODE FROM hr_employeepersonaldetail he
WHERE he.EMP_NO=@EMP_NO limit 1 ";
        var resultCity = DAL.ExecuteScalar(_connection, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@EMP_NO", EmpNo) });
        if (resultCity != null && resultCity != DBNull.Value)
        {
            cityID = resultCity.ToString();
        }

        return cityID;
    }
    public static string GetEmployeeRouteCodes(MySqlConnection _connection, string EmpNo)
    {
        string routeIDs = string.Empty;

        string sqlQuery = @"SELECT GROUP_CONCAT(`RouteCode`) FROM `hr_employeeroutecode` WHERE Emp_no = @EMP_NO AND `Todate` IS NULL; ";
        var resultRouteCodes = DAL.ExecuteScalar(_connection, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@EMP_NO", EmpNo) });
        if (resultRouteCodes != null && resultRouteCodes != DBNull.Value)
        {
            if (!string.IsNullOrEmpty(resultRouteCodes.ToString()))
            {
                string[] a = resultRouteCodes.ToString().Split(',');
                for (int i = 0; i < a.Length; i++)
                {
                    routeIDs += "'"+a[i].Trim()+"'"+",";
                }
                routeIDs = routeIDs.TrimEnd(',');
            }

        }

        return routeIDs;
    }


    public static string GetStationIDs(MySqlConnection _connection, string cityCode)
    {
        string stationsID = string.Empty;

        string sqlQuery = $@"SELECT DISTINCT `BStationId` FROM lcs_hr.`hr_locationmapping` lm 
WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code =@cityID)) AND BStationId IS NOT NULL ";
        var resultRouteCodes = DAL.ExecuteScalar(_connection, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@cityID", cityCode) });
        if (resultRouteCodes != null && resultRouteCodes != DBNull.Value)
        {
            if (!string.IsNullOrEmpty(resultRouteCodes.ToString()))
            {
                string[] a = resultRouteCodes.ToString().Split(',');
                for (int i = 0; i < a.Length; i++)
                {
                    stationsID += "'" + a[i].Trim() + "'" + ",";
                }
                stationsID = stationsID.TrimEnd(',');
            }

        }

        return stationsID;
    }

    public static string GetCityName(MySqlConnection _connection, string cityId)
    {
        string cityID = "";

        string sqlQuery = @"SELECT FullName FROM hr_city WHERE Code =@cityId limit 1 ";
        var resultCity = DAL.ExecuteScalar(_connection, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@cityId", cityId) });
        if (resultCity != null && resultCity != DBNull.Value)
        {
            cityID = resultCity.ToString();
        }

        return cityID;
    }
    /// <summary>
    /// Get Substring between two indexes of string
    /// </summary>
    /// <param name="_string">Source string</param>
    /// <param name="startIndex">Start Index</param>
    /// <param name="endIndex">End Index</param>
    /// <returns>Sliced string</returns>
    public static string SubString(string _string, int startIndex, int endIndex)
    {
        int length = endIndex - startIndex + 1;
        return _string.Substring(startIndex, length);

    }
    /// <summary>
    /// Get Substring between two strings
    /// </summary>
    /// <param name="_string">Source String</param>
    /// <param name="startStr">First String</param>
    /// <param name="endStr">Second String</param>
    /// <returns>Sliced String</returns>
    public static string SubString(string _string, string startStr, string endStr)
    {
        return SubString(_string, _string.IndexOf(startStr), _string.IndexOf(endStr));

    }

    /// <summary>
    /// Fetches List of Holidays for the designated city including whole country i.e Pakistan
    /// </summary>
    /// <param name="_connection">Opem MySql Connection</param>
    /// <param name="year">Year</param>
    /// <param name="month">Month</param>
    /// <param name="cityID">City ID (Varchar (3))</param>
    /// <returns>Fetches List of Holidays for the designated city including whole country i.e Pakistan
    /// <para>DataTable-->FromDate,ToDate</para>
    /// </returns>
    public static DataTable GetListOfHolidays(MySqlConnection _connection, int year, int month, string cityID)
    {
        string sqlQuery = @"SELECT 
         FromDate,
  ToDate
FROM
  `hr_gazetted_holidays` 
WHERE YEAR=@year AND MONTH=@month AND Holiday_flag in ('All',@city)";

        var fetchedHolidays = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@year", year), new MySqlParameter("@month", month), new MySqlParameter("@city", cityID) });

        return fetchedHolidays;
    }
    public static bool IsSessionExpired()
    {
        if (HttpContext.Current.Session != null)
        {
            if (HttpContext.Current.Session.IsNewSession)
            {
                string CookieHeaders = HttpContext.Current.Request.Headers["Cookie"];

                if ((null != CookieHeaders) && (CookieHeaders.IndexOf("ASP.NET_SessionId") >= 0))
                {
                    return true;
                }
            }
        }
        return false;
    }


    /// <summary>
    /// Validates Source DataTable for correct DateTime format
    /// <para>On Exception RowIndex will be passed in Exception.Data property with Key "RowNo"</para>
    /// </summary>
    /// <param name="dt_Source">Source DataTable</param>
    /// <param name="columnName">Column Name To Validate</param>
    public static void ValidateDateTime(DataTable dt_Source, string columnName)
    {

        for (int rowCounter = 0; rowCounter < dt_Source.Rows.Count; rowCounter++)
        {
            try
            {
                var dateTime = dt_Source.Rows[rowCounter][columnName].ToString();
                if (string.IsNullOrEmpty(dateTime))
                {
                    var ex = new ArgumentException(string.Format(" Column \"{0}\"  cannot be left empty.", columnName));
                    ex.Data["RowNo"] = rowCounter;
                    throw ex;
                }
                /* If DateTime is Invalid, FormatException or InvalidCastException will be thrown */
                Convert.ToDateTime(dateTime);
            }
            //catch(FormatException)
            //{
            //    throw new ArgumentException(string.Format("Invalid CHECKTIME format. Error @ RowNo {0}",rowCounter + 2));
            //}
            //catch(InvalidCastException)
            //{
            //    throw new ArgumentException(string.Format("Invalid CHECKTIME format. Error @ RowNo {0}",rowCounter + 2));
            //}
            catch (ArgumentException ex)
            {
                throw ex;
            }
            catch (Exception)
            {
                var ex = new ArgumentException(string.Format("Invalid format for Column \"{0}\".", columnName));
                ex.Data["RowNo"] = rowCounter;
                throw ex;
            }
        }
    }
    public static string NumberToWords(long number)
    {
        if (number == 0)
            return "zero";
        if (number < 0)
            return "minus " + NumberToWords(Math.Abs(number));
        string words = "";
        if ((number / 1000000000000000000) > 0)
        {
            words += NumberToWords(number / 1000000000000000000) + " quintillion ";
            number %= 1000000000000000000;
        }
        if ((number / 1000000000000000) > 0)
        {
            words += NumberToWords(number / 1000000000000000) + " quadrillion ";
            number %= 1000000000000000;
        }
        if ((number / 1000000000000) > 0)
        {
            words += NumberToWords(number / 1000000000000) + " trillion ";
            number %= 1000000000000;
        }
        if ((number / 1000000000) > 0)
        {
            words += NumberToWords(number / 1000000000) + " billion ";
            number %= 1000000000;
        }
        if ((number / 1000000) > 0)
        {
            words += NumberToWords(number / 1000000) + " million ";
            number %= 1000000;
        }
        if ((number / 1000) > 0)
        {
            words += NumberToWords(number / 1000) + " thousand ";
            number %= 1000;
        }
        if ((number / 100) > 0)
        {
            words += NumberToWords(number / 100) + " hundred ";
            number %= 100;
        }
        if (number > 0)
        {
            if (words != "")
                words += "and ";
            var unitsMap = new[] { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
            var tensMap = new[] { "zero", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };
            if (number < 20)
                words += unitsMap[number];
            else
            {
                words += tensMap[number / 10];
                if ((number % 10) > 0)
                    words += "-" + unitsMap[number % 10];
            }
        }
        return words;
    }
    public static int res;
    public static async Task<int> CloseProcess(DateTime curdate)
    {
        
        
        string csvFileName = "";
       
        try
        {
            var month = curdate.Month -1;
            var year = curdate.Year;
            if (month == 0)
            {
                month = 12;
                year = year - 1;
            }
            DataTable Data = new DataTable();

            string qry = "SELECT 1 FROM hr_closeprocesses hc WHERE hc.year='" + year + "' AND hc.Month='" + month + "' LIMIT 1";

            using (var con = DAL.GetConnection())
            {
                var trans = con.BeginTransactionAsync().Result;
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, qry);
                var result = "";
                if (dt != null)
                {
                    if (dt.Rows.Count == 0)
                    {
                        Data = LCS.GetDataTableSchema(con, "hr_closeprocesses").Tables[0];
                        Data.TableName = "hr_closeprocesses";
                        qry = "SELECT hc.Code  FROM hr_city hc";
                        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry);
                        if (dt != null)
                        {
                            if (dt.Rows.Count > 0)
                            {
                                foreach (DataRow dr in dt.Rows)
                                {
                                    DataRow row = Data.NewRow();
                                    row["City"] = dr["code"];
                                    row["year"] = year;
                                    row["Month"] = month;
                                    row["UpdatedBy"] = "001";
                                    row["Updated_Date"] = DateTime.Now.ToString("yyyy-MM-dd");
                                    Data.Rows.Add(row);
                                }
                                List<ClosesProcess> objectCloseProcess = new List<ClosesProcess>();
                                objectCloseProcess = (from DataRow dr in Data.Rows
                                                      select new ClosesProcess()
                                                      {
                                                          city = dr["City"].ToString(),
                                                          year = int.Parse(dr["year"].ToString()),
                                                          month = int.Parse(dr["Month"].ToString()),
                                                          updatedBy = dr["UpdatedBy"].ToString(),
                                                          updatedDate=Convert.ToDateTime(dr["Updated_Date"].ToString()).ToString("yyyyy-mm-dd")

                                                      }).ToList();

                                qry = @"INSERT INTO `hr_closeprocesses` VALUES (@city,@year,@month,@updatedby,@updatedDate)";

                                res = await con.ExecuteAsync(qry, objectCloseProcess.Select(x => new
                                {
                                    @city = x.city,
                                    @year = x.year,
                                    @month = x.month,
                                    @updatedby = x.updatedBy,
                                    @updatedDate = x.updatedDate
                                }), transaction: trans, commandTimeout: int.MaxValue);

                                trans.Commit();
                                con.CloseAsync().Wait();
                                
                                //csvFileName = Data.ConvertDtToCsv();
                                //MySqlBulkLoader bcp1 = new MySqlBulkLoader(con);
                                //bcp1.TableName = Data.TableName;
                                //bcp1.FieldTerminator = "\t";
                                //bcp1.LineTerminator = "\n";
                                //bcp1.FileName = csvFileName;
                                //bcp1.NumberOfLinesToSkip = 0;

                            }
                        }
                    }
                    else
                    {
                       
                    }
                }
                else
                {
                    
                }
                
            }
            return res;
        }
        catch (Exception ex)
        {
            throw;
        }
        finally
        {

            try
            {
                File.Delete(csvFileName);
            }
            catch
            {

            }


        }
    }
    public static DateTime GetEmpCreatedate(string empno)
    {
        using (var con = DAL.GetConnection())
        {
            string sqlQuery = @"SELECT he.Created_Date  FROM hr_employeepersonaldetail he WHERE he.EMP_NO='"+ empno+"'";
            var Result = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
            if (Result.Rows.Count > 0)
            {
                return Convert.ToDateTime(Result.Rows[0][0]);
            }
            else
            {
                return DateTime.Now ;
            }
        }
    }
    public static DateTime StartDdateFiscalDate(int month, int year)
    {
        return month > 6 ? new DateTime(year, 7, 1) : new DateTime(year - 1, 7, 1);
    }
    public static DateTime EndDdateFiscalDate(int month, int year)
    {
        return month > 6 ? new DateTime(year + 1, 6, 30) : new DateTime(year, 6, 30);
    }
    public static Array GetMonths(DateTime date1, DateTime date2)
    {
        //Note - You may change the format of date as required.  
        return GetDates(date1, date2).Select(x => x.ToString("yyyy-MM-01")).ToArray();
    }



    public static IEnumerable<DateTime> GetDates(DateTime date1, DateTime date2)
    {
        while (date1 < date2)
        {
            yield return date1;
            date1 = date1.AddMonths(1);
        }
        if (date1 > date2 && date1.Month == date2.Month)
        {
            // Include the last month  
            yield return date1;
            // date1 = date1.AddMonths(-1);
        }
    }

    public static bool IsExecutiveEmp(string emp_No)
    {

        bool ifExecutive = false;
        string sqlQuery = @"SELECT 1 FROM hr_employeepersonaldetail emp WHERE emp.EMP_NO='" + emp_No + "' AND emp.`IsExecutive` = 1;";

        using (var con = DAL.GetConnection())
        {
            var queryResult = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery);
            if (queryResult != DBNull.Value)
            {
                if (queryResult != null)
                {
                    int testInt;
                    if (int.TryParse(queryResult.ToString(), out testInt))
                    {
                        ifExecutive = true;
                    }
                }
            }

        }

        return ifExecutive;
    }
    public static IEnumerable<List<T>> partition<T>(this List<T> objlist, int chunkSize)
    {
        for (int i = 0; i < objlist.Count; i += chunkSize)
        {
            yield return objlist.GetRange(i, Math.Min(chunkSize, objlist.Count - i));
        }
    }


    public static string GetOddoDBSessionID(string url, string jsonBody)
    {
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.ContentType = "application/json";

            request.CookieContainer = new CookieContainer(); // 👈 Add this line

            byte[] requestBody = Encoding.UTF8.GetBytes(jsonBody);
            request.ContentLength = requestBody.Length;

            using (Stream requestStream = request.GetRequestStream())
            {
                requestStream.Write(requestBody, 0, requestBody.Length);
            }

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            {
                // Extract session_id from response cookies
                CookieCollection cookies = request.CookieContainer.GetCookies(new Uri(url)); // 👈 Fix here

                foreach (Cookie cookie in cookies)
                {
                    if (cookie.Name == "session_id")
                    {
                        return cookie.Value;
                    }
                }

                throw new Exception("session_id cookie not found in the response.");
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error in GetOddoDBSessionID: " + ex.Message, ex);
        }
    }


    //public static string GetOddoDBSessionID(string url, string jsonBody)
    //{
    //    try
    //    {
    //        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

    //        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
    //        request.Method = "POST";
    //        request.ContentType = "application/json";

    //        byte[] requestBody = Encoding.UTF8.GetBytes(jsonBody);
    //        request.ContentLength = requestBody.Length;

    //        using (Stream requestStream = request.GetRequestStream())
    //        {
    //            requestStream.Write(requestBody, 0, requestBody.Length);
    //        }

    //        using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
    //        {
    //            // Extract session_id from response cookies
    //            CookieCollection cookies = response.Cookies;
    //            foreach (Cookie cookie in cookies)
    //            {
    //                if (cookie.Name == "session_id")
    //                {
    //                    return cookie.Value;
    //                }
    //            }

    //            throw new Exception("session_id cookie not found in the response.");
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        throw new Exception("Error in GetOddoDBSessionID: " + ex.Message, ex);
    //    }
    //}



    //public static string GetOddoDBSessionID(string URl,string jsonBody)
    //{ 

    //    try
    //    {
    //        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
    //        string SessionID;
    //        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(URl);
    //        request.Method = "POST";
    //        request.ContentType = "application/json";         
    //        byte[] requestBody =Encoding.UTF8.GetBytes(jsonBody);
    //        request.ContentLength = requestBody.Length;
    //        Stream requestStream = request.GetRequestStream(); 
    //        requestStream.Write(requestBody, 0, requestBody.Length); 
    //        HttpWebResponse response = (HttpWebResponse)request.GetResponse();
    //        SessionID = response.Headers["Set-Cookie"];
    //        var cook = SessionID.Split(';');
    //        return cook[0].ToString();
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //}




    // FOR NEW BASIC SALARY WORK 2024-08-22

    public static decimal CurrentBasicSalary(int empno)
    {
        GLService service = new GLService();
        var serviceResult = service.EmployeeBasicAndNetSalary(empno.ToString("00000000000000"), Convert.ToInt32(empno).ToString("00000000000000"), DateTime.Now.ToString());

        if (serviceResult != "0")
        {
            var splitedValue = serviceResult.Split('~');
            decimal NewbSal = Convert.ToDecimal(splitedValue[0]);
            return NewbSal;
        }

        // Return 0 if serviceResult is "0" or if any issues occur
        return 0m;
    }

    public static decimal SalaryAdjustmentExtraFixed(int empno)
    {
        decimal station = 0m;

        using (var _connection = DAL.GetConnection())
        {
            // Define the query with a parameter placeholder
            string query = @"
        SELECT COALESCE(SUM(a.Amount), 0) 
        FROM hr_employee_extras_fixed a
        WHERE a.Emp_no = @EmpNo
          AND a.Extra_TypeID = 33 
          AND a.ToDate IS NULL";

            // Define the parameter and its value
            var parameters = new[]
            {
            new MySqlParameter("@EmpNo", SqlDbType.Int) { Value = empno.ToString("00000000000000") }
        };

            // Execute the query and convert the result to decimal
            var result = DAL.ExecuteScalar(_connection, CommandType.Text, query, parameters);
            if (result != null)
            {
                station = Convert.ToDecimal(result);
            }
        }

        return station;
    }

    public static decimal TotalFixedGross(int empno)
    {
        decimal totalFixedGross = 0m;

        using (var _connection = DAL.GetConnection())
        {
            // Define the query with parameter placeholders
            string query = @"
        SELECT 
    (
        COALESCE(
            (SELECT SUM(a.Amount) 
             FROM hr_employee_extras_fixed a 
             WHERE a.Emp_no = hr.Emp_No AND a.Extra_TypeID = 33 AND a.ToDate IS NULL
            ), 0
        ) 
        + 
        COALESCE(
            (SELECT FixGrossSalary(hr.Emp_No)
            ), 0
        )
    ) AS TotalAmount
FROM 
    hr_employeepersonaldetail hr
WHERE 
    hr.Emp_No = @EmpNo;



        ";

            // Define parameters
            var parameters = new[]
            {
            new MySqlParameter("@EmpNo", SqlDbType.Int) { Value = empno }
        };

            // Execute the query and convert the result to decimal
            var result = DAL.ExecuteScalar(_connection, CommandType.Text, query, parameters);
            if (result != null)
            {
                totalFixedGross = Convert.ToDecimal(result);
            }

            return totalFixedGross;
        }
    }



    public static decimal NewBasicSalary(int empno)
    {
        // Call the methods to get the current basic salary and the salary adjustments
        decimal basicSalary = CurrentBasicSalary(empno);
        decimal adjustment = SalaryAdjustmentExtraFixed(empno);

        decimal totalSalary;
        decimal totalfixedgross = TotalFixedGross(empno);
        if (totalfixedgross >= 40000)
        {
            totalSalary = basicSalary + adjustment * 65 / 100;
        }
        // Add the two values together
        else
        {
            totalSalary = basicSalary + adjustment * 80 / 100;

        }

        // Return the combined total
        return totalSalary;
    }

    // Add Code for Expire Password
    public static bool IsUpdatedPasswordThisMonth(int UserId)
    {

        string sqlQuery = @"SELECT u.Expiry_date + INTERVAL 30 DAY > CURDATE()  FROM lcs_hr.lcs_users u WHERE u.UserId= " + UserId + "";

        using (var con = DAL.GetConnection())
        {
            var queryResult = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery);
            Console.WriteLine(queryResult);
            return Convert.ToBoolean(queryResult);
        }

        return true;
    }

    public static string HashPassword(string password)
    {
        // Use a fixed salt (DO NOT DO THIS IN PRODUCTION!)
        byte[] salt = Encoding.UTF8.GetBytes("FixedSaltValue@FSV110#");

        using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000))
        {
            byte[] hash = pbkdf2.GetBytes(32);
            byte[] hashBytes = new byte[salt.Length + hash.Length];

            Buffer.BlockCopy(salt, 0, hashBytes, 0, salt.Length);
            Buffer.BlockCopy(hash, 0, hashBytes, salt.Length, hash.Length);

            return Convert.ToBase64String(hashBytes);
        }
    }



    // Verify entered password with stored hash
    public static bool VerifyPassword(string enteredPassword, string storedHash)
    {
        byte[] hashBytes = Convert.FromBase64String(storedHash);

        // Extract salt (first 16 bytes)
        byte[] salt = new byte[16];
        Buffer.BlockCopy(hashBytes, 0, salt, 0, salt.Length);

        using (var pbkdf2 = new Rfc2898DeriveBytes(enteredPassword, salt, 100000))
        {
            byte[] hash = pbkdf2.GetBytes(32); // Compute hash with extracted salt

            // Compare hash byte by byte
            for (int i = 0; i < hash.Length; i++)
            {
                if (hashBytes[salt.Length + i] != hash[i])
                    return false;
            }
        }

        return true; // Password matches
    }



    public static bool CheckCurrentPassword(int UserId, string pass)
    {
        using (var con = DAL.GetConnection()) // Ensure connection is managed properly
        {

            var query = @"SELECT Password FROM lcs_hr.lcs_users WHERE UserId = @id";

            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = query;
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@id", UserId);

                var storedPassword = cmd.ExecuteScalar() as string;

                if (string.IsNullOrEmpty(storedPassword))
                {
                    return false;
                }

                return storedPassword == pass;
            }
        }
    }




    public static bool SaveNewPassword(int UserId, string pass)
    {
        using (var con = DAL.GetConnection()) // Ensure connection is managed properly
        {
            //con.Open();

            var query = @"UPDATE lcs_hr.lcs_users 
                      SET Password = @pass, Expiry_date = NOW()
                      -- ,IsLogin = 0 
                      WHERE UserId = @id";

            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = query;
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@id", UserId);
                cmd.Parameters.AddWithValue("@pass", pass);

                int affectedRows = cmd.ExecuteNonQuery(); // Returns number of affected rows

                return affectedRows > 0; // True if the password was updated, false otherwise
            }
        }
    }

    //GetUserExpiry
    public static DateTime? GetUserExpiry(int UserId)
    {
        string sqlQuery = @"SELECT u.Expiry_date FROM lcs_hr.lcs_users u WHERE u.UserId = @id";

        using (var con = DAL.GetConnection())
        {

            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = sqlQuery;
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@id", UserId);

                var queryResult = cmd.ExecuteScalar(); // Get the first column of the first row

                DateTime expiryDate;
                if (queryResult != null && DateTime.TryParse(queryResult.ToString(), out expiryDate))
                {
                    return expiryDate;
                }

                return null; // Return null if no valid date is found
            }
        }
    }

    private static Dictionary<string, int> lastUsedIds = new Dictionary<string, int>();
    public static string BulkUploadGetID(string tableName, string columnName)
    {



        string key = tableName + "." + columnName;
        int colLength = 0;
        int newId = 0;

        using (var con = DAL.GetConnection())
        {

            string columnLengthQuery = $@"
            SELECT CHARACTER_MAXIMUM_LENGTH
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_NAME = '{tableName}' 
              AND TABLE_SCHEMA = '{con.Database}' 
              AND COLUMN_NAME = '{columnName}'";

            var colResult = DAL.ExecuteScalar(con, CommandType.Text, columnLengthQuery);
            if (!string.IsNullOrEmpty(colResult?.ToString()))
            {
                colLength = Convert.ToInt32(colResult);
            }


            if (!lastUsedIds.ContainsKey(key))
            {
                string sqlQuery = $@"SELECT IFNULL(MAX(CAST({columnName} AS UNSIGNED)), 0) + 1 FROM {tableName}";
                var result = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery);
                newId = Convert.ToInt32(result);
            }
            else
            {

                newId = lastUsedIds[key] + 1;
            }

            lastUsedIds[key] = newId;
        }


        return newId.ToString().PadLeft(colLength, '0');
    }

}