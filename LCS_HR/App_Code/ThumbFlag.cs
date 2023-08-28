using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
/// <summary>
/// Flags for Employee Thumbs In and Out
/// </summary>
public enum ThumbFlag
{

    Normal = 1,
    Late = 2,
    NotOut = 3,
    RuleAbsents = 4,
    Early = 5

}