using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for TaxSlabList
/// </summary>
public class TaxSlabList
{
    public int sno { get; set; }
    public decimal LimitFrom { get; set; }
    public decimal LimitTo { get; set; }
    public decimal Pct_Amount { get; set; }
    public decimal Fix_Amount { get; set; }
}