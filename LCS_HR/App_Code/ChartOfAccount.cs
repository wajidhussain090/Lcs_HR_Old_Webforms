using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Summary description for CustomClasses
/// </summary>

public class ChartOfAccount
{

    public ChartOfAccount(string _accountID)
    {
        if (_accountID.Length != 14)
        {
            throw new ArgumentException("Chart of Account ID length should be 14");
        }
        string __GlCode = _accountID;
        _GLNATURE_OF_A_C = "1";
        _GLBROAD_CATEGORY = "00";
        _GLCONTROL_A_C = "00";
        _GLSUB_CONTROL_A_C = "0000";
        _GLSUBSIDARY_A_C = "00000";

        if (__GlCode.Length >= 1)
        {
            _GLNATURE_OF_A_C = __GlCode.Substring(0, 1);
        }


        if (__GlCode.Length >= 3)
        {
            _GLBROAD_CATEGORY = __GlCode.Substring(1, 2);
        }



        if (__GlCode.Length >= 5)
        {
            _GLCONTROL_A_C = __GlCode.Substring(3, 2);
        }



        if (__GlCode.Length >= 9)
        {
            _GLSUB_CONTROL_A_C = __GlCode.Substring(5, 4);
        }



        if (__GlCode.Length >= 14)
        {
            _GLSUBSIDARY_A_C = __GlCode.Substring(9, 5);
        }


        if (_GLBROAD_CATEGORY == "00") _Level = 1;
        if (_GLCONTROL_A_C == "00") _Level = 2;
        if (_GLSUB_CONTROL_A_C == "0000") _Level = 3;
        if (_GLSUBSIDARY_A_C == "00000") _Level = 4;
        else _Level = 5;

    }
    private string _GLNATURE_OF_A_C;

    public string GLNATURE_OF_A_C
    {
        get { return _GLNATURE_OF_A_C; }

    }

    private string _GLBROAD_CATEGORY;

    public string GLBROAD_CATEGORY
    {
        get { return _GLBROAD_CATEGORY; }

    }

    private string _GLCONTROL_A_C;

    public string GLCONTROL_A_C
    {
        get { return _GLCONTROL_A_C; }
        set { _GLCONTROL_A_C = value; }
    }

    private string _GLSUB_CONTROL_A_C;

    public string GLSUB_CONTROL_A_C
    {
        get { return _GLSUB_CONTROL_A_C; }

    }

    private string _GLSUBSIDARY_A_C;

    public string GLSUBSIDARY_A_C
    {
        get { return _GLSUBSIDARY_A_C; }

    }

    private int _Level;

    public int Level
    {
        get { return _Level; }
        set { _Level = value; }
    }



}