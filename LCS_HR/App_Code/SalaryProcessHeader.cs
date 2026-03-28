using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for SalaryProcessHeader
/// </summary>
public class SalaryProcessHeader
{
    public int SalaryYear { get; set; }
    public int SalaryMonth { get; set; }
    public string Emp_No { get; set; }
    public string Dept { get; set; }
    public string SalaryProcessedDate { get; set; }
    public decimal BasicSalary { get; set; }
    public int WorkedDays { get; set; }
    public decimal currentsalary { get; set; }
    public int AbsentDays { get; set; }
    public int RAbsentDays { get; set; }
    public decimal Absent_amt { get; set; }
    public decimal OT_Amount { get; set; }
    public decimal PT_Amount { get; set; }
    public decimal extra_hours { get; set; }
    public decimal extra_hours_amt { get; set; }
    public decimal extra_days { get; set; }
    public decimal extra_days_amt { get; set; }
    public decimal extra_fuel { get; set; }
    public decimal extra_fuel_amt { get; set; }
    public decimal Extra_amount { get; set; }
    public decimal Extra_Amount_Taxable { get; set; }
    public decimal Fuel_pday { get; set; }
    public int Fuel_days { get; set; }
    public decimal Fuel_Amount { get; set; }
    public decimal Fuel_Card_Usage { get; set; }
    public decimal FuelCard_Qty_Usage { get; set; }
    public decimal CommAmount { get; set; }
    public decimal CODKPIBonus { get; set; }
    public decimal CODKPIDeduction { get; set; }
    public decimal Allowances { get; set; }
    public decimal deductions { get; set; }
    public decimal Loan { get; set; }
    public decimal loan_balance { get; set; }
    public decimal Advance { get; set; }
    public decimal Tax { get; set; }
    public decimal GrossPay { get; set; }
    public decimal Total_Deduction { get; set; }
    public decimal NetPay { get; set; }
    public decimal CashPayment { get; set; }
    public decimal amount_bank { get; set; }
    public decimal amount_cash { get; set; }
    public string Payment_Mode { get; set; }
    public string Comments { get; set; }
    public string CreatedBy { get; set; }
    public string Created_Date { get; set; }
    public string UpdatedBy { get; set; }
    public string Updated_Date { get; set; }
    public int IsPrint { get; set; }
    public int IsPaid { get; set; }
    public int createdStation { get; set; }
    public int CreatedLocation { get; set; }
    public string Type { get; set; }
    public int IsViewable { get; set; }
    public int IsProcessed { get; set; }
    public string error { get; set; }
    public int isShiftedtoarrears { get; set; }
    public decimal Arrears { get; set; }
    public int dupCount { get; set; }
    public int IsReverse { get; set; }
    public string Pvtype { get; set; }
    public int IsReprocessed { get; set; }
    public int IsCPVMade { get; set; }
    public int IsBPVMade { get; set; }
    public int CPVCount { get; set; }

    public decimal SalaryAdjustmentExtraFixed { get; set; }
    public decimal TotalFixedGross { get; set; }
    public decimal NewBasic { get; set; }
    public decimal FixGross { get; set; }
    public decimal PF { get; set; }

}