using System;
using System.Collections.Generic;
using System.Web;
using System.Web.SessionState;
using System.Data;


public class StateHelper
{
    public static HttpSessionState Session
    {
        get
        {
            return HttpContext.Current.Session;
        }
    }

    public static string userid
    {
        get
        {
           object _userid = Session["userid"] ?? null;
            if (_userid != null) return _userid.ToString();
            return null;

        }
        set
        {
            Session["userid"] = value;
        }
    }
    public static string user_role
    {
        get
        {
            object _userrole = Session["user_role"] ?? null;
            if (_userrole != null) return _userrole.ToString();
            return null;

        }
        set
        {
            Session["user_role"] = value;
        }
    }
    public static string roleDesc
    {
        get
        {
            object _roleDesc = Session["roleDesc"] ?? null;
            if (_roleDesc != null) return _roleDesc.ToString();
            return null;

        }
        set
        {
            Session["roleDesc"] = value;
        }
    }

    public static ReportsClass ReportRpt
    {
        get
        {
            ReportsClass _ReportsClass = (ReportsClass)Session["_ReportsClass"] ?? null;
            if (_ReportsClass != null) return _ReportsClass;
            return null;

        }
        set
        {
            Session["_ReportsClass"] = value;
        }
    }

    public static string username
    {
        get
        {

            object username = Session["username"] ?? null;
            if (username != null) return username.ToString();
            return null;

        }
        set
        {
            Session["username"] = value;
        }
    }
    public static DateTime workingdate
    {
        get
        {
            object workingdate = Session["workingdate"] ?? null;
            if (workingdate != null)
            {
                var dt = DateTime.Parse(workingdate.ToString(), new System.Globalization.CultureInfo("EN-US"), System.Globalization.DateTimeStyles.AssumeLocal);
                return dt;
            }
            return DateTime.Now;
        }
        set
        {
            Session["workingdate"] = value;
        }
    }
    public static DateTime EndDate
    {
        get
        {
            object EndDate = Session["EndDate"] ?? null;
            if (EndDate != null)
            {
                var dt = DateTime.Parse(EndDate.ToString(), new System.Globalization.CultureInfo("EN-US"), System.Globalization.DateTimeStyles.AssumeLocal);
                return dt;
            }
            return DateTime.Now;
        }
        set
        {
            Session["EndDate"] = value;
        }
    }
    public static string QueryCondition
    {
        get
        {
            object QueryCondition = Session["QueryCondition"] ?? null;
            if (QueryCondition != null) return QueryCondition.ToString();
            return null;
        }
        set
        {
            Session["QueryCondition"] = value;
        }
    }
    public static DataTable GridDataTable
    {
        get
        {
            object _GridDataTable = Session["GridDataTable"] ?? null;
            if (_GridDataTable != null) return (DataTable) _GridDataTable;
            return null;
        }
        set
        {
            Session["GridDataTable"] = value;
        }
    }
    public static string COALVL1
    {
        get
        {
            object _COALVL1 = Session["COALVL1"] ?? null;
            if (_COALVL1 != null) return _COALVL1.ToString();
            return null;


        }
        set
        {
            Session["COALVL1"] = value;

        }
    }
    public static string COALVL2
    {
        get
        {
            object _COALVL2 = Session["COALVL2"] ?? null;
            if (_COALVL2 != null) return _COALVL2.ToString();
            return null;


        }
        set
        {
            Session["COALVL2"] = value;

        }
    }
    public static string COALVL3
    {
        get
        {
            object _COALVL3 = Session["COALVL3"] ?? null;
            if (_COALVL3 != null) return _COALVL3.ToString();
            return null;


        }
        set
        {
            Session["COALVL3"] = value;

        }
    }
    public static string COALVL4
    {
        get
        {
            object _COALVL4 = Session["COALVL4"] ?? null;
            if (_COALVL4 != null) return _COALVL4.ToString();
            return null;


        }
        set
        {
            Session["COALVL4"] = value;

        }
    }

    public static string BankID
    {


        get
        {
            object bankID = Session["BankID"] ?? null;
            if (bankID != null) return bankID.ToString();
            return null;

        }
        set
        {
            Session["BankID"] = value;
        }

    }
    public static string BranchID
    {


        get
        {
            object branchID = Session["BranchID"] ?? null;
            if (branchID != null) return branchID.ToString();
            return null;

        }
        set
        {
            Session["BranchID"] = value;
        }

    }
    public static string LocationID
    {


        get
        {
            object locationID = Session["LocationID"] ?? null;
            if (locationID != null) return locationID.ToString();
            return null;

        }
        set
        {
            Session["LocationID"] = value;
        }

    }
    public static string usercities
    {


        get
        {
            object usercities = Session["usercities"] ?? null;
            if (usercities != null) return usercities.ToString();
            return null;

        }
        set
        {
            Session["usercities"] = value;
        }

    }


    public static string Company
    {


        get
        {
            object _company = Session["Company"] ?? null;
            if (_company != null) return _company.ToString();
            return null;

        }
        set
        {
            Session["Company"] = value;
        }

    }

    public static string CostCenterSubLocation
    {
        get
        {
            object _costCenterSubLocation = Session["CostCenterSubLocation"] ?? null;
            if (_costCenterSubLocation != null) return _costCenterSubLocation.ToString();
            return null;


        }
        set
        {
            Session["CostCenterSubLocation"] = value;

        }
    }
    public static string CostCenterRegionID
    {
        get
        {
            object _costCenterRegion = Session["CostCenterRegionID"] ?? null;
            if (_costCenterRegion != null) return _costCenterRegion.ToString();
            return null;


        }
        set
        {
            Session["CostCenterRegionID"] = value;

        }
    }


    public static string SignatureFilePath
    {
        get
        {
            object _signatureFilePath = Session["SignatureFilePath"] ?? null;
            if (_signatureFilePath != null) return _signatureFilePath.ToString();
            return null;


        }
        set
        {
            Session["SignatureFilePath"] = value;

        }
    }

    public static string PhotoFilePath
    {
        get
        {
            object _photoFilePath = Session["PhotoFilePath"] ?? null;
            if (_photoFilePath != null) return _photoFilePath.ToString();
            return null;


        }
        set
        {
            Session["PhotoFilePath"] = value;

        }
    }

    public static string View
    {
        get
        {
            object _view = Session["view"] ?? null;
            if (_view != null) return _view.ToString();
            return null;
        }
        set
        {
            Session["view"] = value;
        }
    }
    public static string Insert
    {
        get
        {
            object _insert = Session["insert"] ?? null;
            if (_insert != null) return _insert.ToString();
            return null;
        }
        set
        {
            Session["insert"] = value;
        }
    }
    public static string Update
    {
        get
        {
            object _update = Session["update"] ?? null;
            if (_update != null) return _update.ToString();
            return null;
        }
        set
        {
            Session["update"] = value;
        }
    }
    public static string Delete
    {
        get
        {
            object _delete = Session["delete"] ?? null;
            if (_delete != null) return _delete.ToString();
            return null;
        }
        set
        {
            Session["delete"] = value;
        }
    }
    public static string isAdmin
    {
        get
        {
            object _isAdmin = Session["isAdmin"] ?? null;
            if (_isAdmin != null) return _isAdmin.ToString();
            return null;
        }
        set
        {
            Session["isAdmin"] = value;
        }
    }
    public static string Menus
    {
        get
        {
            object _menus = Session["menus"] ?? null;
            if (_menus != null) return _menus.ToString();
            return null;
        }
        set
        {
            Session["menus"] = value;
        }
    }
    public static string header
    {
        get
        {
            object _header = Session["header"] ?? null;
            if (_header != null) return _header.ToString();
            return null;
        }
        set
        {
            Session["header"] = value;
        }
    }








}
