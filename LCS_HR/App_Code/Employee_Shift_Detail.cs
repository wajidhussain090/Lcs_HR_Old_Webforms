using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Employee_Shift_Detail
/// </summary>
public class Employee_Shift_Detail
{

    private bool _NightShift;
    private bool _Active;
    private TimeSpan? _End_OUT;
    private TimeSpan? _Begin_OUT;
    private TimeSpan? _End_IN;
    private TimeSpan? _Begin_IN;
    private TimeSpan? _Grace_Time_OUT;
    private TimeSpan? _Grace_Time_IN;
    private TimeSpan? _End_Time;
    private  TimeSpan? _Start_Time;
    
    
    public TimeSpan? Start_Time
    {
        get
        {
            return _Start_Time;
        }
    }
    public TimeSpan? End_Time
    {
        get
        {
            return _End_Time;
        }
    }
    public TimeSpan? Grace_Time_IN
    {
        get
        {
            return _Grace_Time_IN;
        }
    }
    public TimeSpan? Grace_Time_OUT
    {
        get
        {
            return _Grace_Time_OUT;
        }
    }
    public TimeSpan? Begin_IN
    {
        get
        {
            return _Begin_IN;
        }
    }
    public TimeSpan? End_IN
    {
        get
        {
            return _End_IN;
        }
    }
    public TimeSpan? Begin_OUT
    {
        get
        {
            return _Begin_OUT;
        }
    }
    public TimeSpan? End_OUT
    {
        get
        {
            return _End_OUT;
        }
    }
    public bool Active
    {
        get
        {
            return _Active;
        }
    }

    public double TotalHours { get; set; }
    public bool NightShift
    {
        get
        {
            return _NightShift;
        }
    }

    public DateTime? _fromDate { get; set; }

    public DateTime? _ToDate { get; set; }


    public Employee_Shift_Detail(DataRow _ShiftDetail)
    {
        ValidateShiftDetail(_ShiftDetail);
        SetProperties(_ShiftDetail);

    }
    private void ValidateShiftDetail(DataRow _ShiftDetails)
    {


        if(_ShiftDetails == null)
        {
            throw new ArgumentException("Shift Details cannot be null.");
        }

        string[] columns = _ShiftDetails.Table.Columns.OfType<DataColumn>()
                             .Select(a => a.ColumnName).OrderBy(a => a).ToArray();

        string[] defaultColumns = (new string[] { 
        "emp_no","ShiftCode","Start_Time","End_Time",
        "Grace_Time_IN","Grace_Time_OUT","Begin_IN","End_IN",
        "Begin_OUT","End_OUT","Active","TotalHours","NightShift","FromDate","ToDate" }).OrderBy(a => a).ToArray();

        if(!columns.SequenceEqual(defaultColumns,StringComparer.InvariantCultureIgnoreCase))
        {
            throw new ArgumentException("Schema difference for Shift Details data source.");
        }
    }
    private void SetProperties(DataRow shiftDetail)
    {
        if (!shiftDetail.IsNull("Start_Time"))
        {

            _Start_Time = (TimeSpan?)shiftDetail.Field<TimeSpan>("Start_Time");

        }
        else
        {
            throw new ArgumentException("Start time cannot be null");
        }
        if (!shiftDetail.IsNull("End_Time"))
        {

            _End_Time = (TimeSpan?)shiftDetail.Field<TimeSpan>("End_Time");


        }
        else
        {
            throw new ArgumentException("End time cannot be null");
        }


        if (!shiftDetail.IsNull("Grace_Time_IN"))
        {

            _Grace_Time_IN = (TimeSpan?)shiftDetail.Field<TimeSpan>("Grace_Time_IN");

        }
        else
        {
            throw new ArgumentException("Grace time in cannot be null");
        }



        if (!shiftDetail.IsNull("Grace_Time_OUT"))
        {

            _Grace_Time_OUT = (TimeSpan?)shiftDetail.Field<TimeSpan>("Grace_Time_OUT");

        }
        else
        {
            throw new ArgumentException("Grace time out cannot be null");
        }



        if (!shiftDetail.IsNull("Begin_IN"))
        {
            _Begin_IN = (TimeSpan?)shiftDetail.Field<TimeSpan>("Begin_IN");
        }
        else
        {
            throw new ArgumentException("Begin in time cannot be null");

        }

        if (!shiftDetail.IsNull("End_IN"))
        {
            _End_IN = (TimeSpan?)shiftDetail.Field<TimeSpan>("End_IN");
        }
        else
        {
            throw new ArgumentException("End in time cannot be null");
        }



        if (!shiftDetail.IsNull("Begin_OUT"))
        {
            _Begin_OUT = (TimeSpan?)shiftDetail.Field<TimeSpan>("Begin_OUT");
        }
        else
        {
            throw new ArgumentException("Begin out time cannot be null");

        }



        if (!shiftDetail.IsNull("End_OUT"))
        {
            _End_OUT = (TimeSpan?)shiftDetail.Field<TimeSpan>("End_OUT");
        }
        else
        {
            throw new ArgumentException("End out time cannot be null");
        }

        if (!shiftDetail.IsNull("Active"))
        {
            _Active = shiftDetail.Field<string>("Active").Equals("y", StringComparison.InvariantCultureIgnoreCase);
        }
        else
        {
            throw new ArgumentException("Shift Active Flag cannot be null");
        }
        if (!shiftDetail.IsNull("TotalHours"))
        {
            TotalHours = shiftDetail.Field<double>("TotalHours");
        }
        else
        {
            TotalHours = 0;
        }

        if (!shiftDetail.IsNull("NightShift"))
        {
            _NightShift = shiftDetail.Field<string>("NightShift").Equals("y", StringComparison.InvariantCultureIgnoreCase);
        }
        else
        {
            throw new ArgumentException("Shift NightShift Flag cannot be null");
        }
        if (!shiftDetail.IsNull("FromDate"))
        {
            _fromDate = (DateTime?)shiftDetail.Field<DateTime>("FromDate");
        }
        else
        {
            throw new ArgumentException("From date Flag cannot be null");
        }
        if (!shiftDetail.IsNull("ToDate"))
        {
            _ToDate = (DateTime?)shiftDetail.Field<DateTime>("ToDate");
        }
        else { _ToDate = null;  }
    }
}