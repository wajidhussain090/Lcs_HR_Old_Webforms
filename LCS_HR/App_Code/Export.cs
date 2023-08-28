using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.IO;
using System.Data;
using MySql.Data.MySqlClient;



public enum Export
{
    PDF = 0,
    Excel = 1,
    MsWord = 2,
    Html = 3

}