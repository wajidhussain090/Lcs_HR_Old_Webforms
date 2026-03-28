using OfficeOpenXml;
using OfficeOpenXml.Style;
using OfficeOpenXml.Style.XmlAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.IO.Compression;
using OfficeOpenXml.Drawing.Chart;
/// <summary>
/// Summary description for ExcelExport
/// </summary>
public class ExcelExport: IDisposable
{
    public bool IncludeHeader
    {
        get;
        set;
    }
    public bool AddSummary
    {
        get;
        set;
    }
    public string MainSheetHeaderText
    {
        get;
        set;
    }
    public string MainSheetName
    {
        get;
        set;
    }
    public bool EnableFilter
    {
        get;
        set;
    }
    public int ZoomLevel
    {
        get;
        set;
    }
    public float ContentFontSize
    {
        get;
        set;
    }
    public float HeadingsFontSize
    {
        get;
        set;
    }
    public bool EnableGrouping
    {
        get;
        set;
    }
    public string GroupingColumnName
    {
        get;
        set;
    }
    public string GroupingColumnPrefix
    {
        get;
        set;
    }

    public bool SeperateEachSheetInFile
    {
        get;
        set;
    }
    /// <summary>
    /// Date Time Format of DateTime Object default if ("dd-MMM-yyyy HH:mm:ss")
    /// </summary>
    public string DateTimeFormate
    {
        get;
        set;
    }


    public bool HighlightNegatives
    {
        get;
        set;
    }

    private DataTable _dataSource = new DataTable();
    public DataTable DataSource
    {
        get
        {
            return _dataSource;
        }
        set
        {
            if(value == null || value.Rows.Count == 0)
                throw new ArgumentException("DataSource cannot be empty");
            /* Getting index of all columns for sum (i.e Only Decimal Data Types) */
            _IndexesOfDecimalValues = value.Columns.OfType<DataColumn>().Where(a => a.DataType == typeof(decimal)).Select(b => b.Ordinal).ToArray();

            /* Getting index of all coulumns for DateTime Type */
            _IndexesOfDatetimeValues = value.Columns.OfType<DataColumn>().Where(a => a.DataType == typeof(DateTime)).Select(b => b.Ordinal).ToArray();
            _dataSource = value;
        }

    }
    public int FreezingColumnIndex
    {
        get;
        set;
    }


    private int[] _IndexesOfDecimalValues;
    private int[] _IndexesOfDatetimeValues;
    private string tempDirectory;
    private string tempFileName;
    /// <summary>
    /// 
    /// </summary>
    public ExcelExport()
    {

        IncludeHeader = false;
        MainSheetHeaderText = "Main Sheet";
        MainSheetName = "Main_Sheet";
        ZoomLevel = 100;
        ContentFontSize = 10;
        HeadingsFontSize = 13;
        EnableGrouping = false;
        GroupingColumnName = "";
        GroupingColumnPrefix = "";
        SeperateEachSheetInFile = false;
        DateTimeFormate = "dd-MMM-yyyy HH:mm:ss";
        EnableFilter = true;


    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="_IncludeHeader"></param>
    /// <param name="_MainSheetHeaderText"></param>
    /// <param name="_ZoomLevel"></param>
    /// <param name="_ContentFontSize"></param>
    /// <param name="_HeadingsFontSize"></param>
    /// <param name="_EnableGrouping"></param>
    /// <param name="_GroupingColumnName"></param>
    /// <param name="_GroupingColumnPrefix"></param>
    /// <param name="_SeperateEachSheetInFile"></param>
    public ExcelExport(bool _IncludeHeader,string _MainSheetHeaderText,int _ZoomLevel,float _ContentFontSize,float _HeadingsFontSize,bool _EnableGrouping,string _GroupingColumnName,string _GroupingColumnPrefix,bool _SeperateEachSheetInFile)
    {
        IncludeHeader = _IncludeHeader;
        if(string.IsNullOrEmpty(MainSheetName))
        {
            MainSheetName = _MainSheetHeaderText;
        }
        MainSheetHeaderText = _MainSheetHeaderText;
        ZoomLevel = _ZoomLevel;
        ContentFontSize = _ContentFontSize;
        HeadingsFontSize = _HeadingsFontSize;
        EnableGrouping = _EnableGrouping;
        GroupingColumnName = _GroupingColumnName;
        GroupingColumnPrefix = _GroupingColumnPrefix;
        SeperateEachSheetInFile = _SeperateEachSheetInFile;
    }

    public void ExportToHttpResponse(DataTable resultSet,HttpResponse Response,HttpContext Context,string FileName = "")
    {
        DataSource = resultSet;
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        using (ExcelPackage _excelPackage = GetExcelFromDt(DataSource))
        {

            ExportToHttpResponse(_excelPackage,Response,Context,FileName);
        }
    }
    public ExcelPackage GetExcelPackageFromDataTable(DataTable resultSet)
    {
        return GetExcelFromDt(resultSet);
    }
    public void ExportToHttpResponse(ExcelPackage excelPackage,HttpResponse Response,HttpContext Context,string FileName = "")
    {
        Response.ClearHeaders();
        Response.ClearContent();
        Response.Clear();
        Response.AddHeader("content-disposition",string.Format("attachment;  filename={0}.xlsx",string.IsNullOrEmpty(FileName) ? MainSheetName.GetCustomFileName() : FileName.GetCustomFileName()));
        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        string fileName = Path.GetTempFileName();
        FileInfo f = new FileInfo(fileName);
        try
        {
            excelPackage.SaveAs(f);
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



    private ExcelPackage GetExcelFromDt(DataTable resultSet)
    {
        ExcelPackage excelPackage = new ExcelPackage();
        DataSource = resultSet;

        ExcelWorksheet ws_mainSheet = excelPackage.Workbook.Worksheets.Add(MainSheetName);//ws.Name = sheetName; //Setting Sheet's name

        /* Creating Excel Style for header */
        SetHeadingStyle(DataSource,ws_mainSheet);
        int lastRow;


        #region Loading Data
        /* Loading Main Rows From dataSource */
        var contentRange = ws_mainSheet.Cells[1 + (IncludeHeader == true ? 1 : 0),1].LoadFromDataTable(DataSource,true);
        ws_mainSheet.Cells[contentRange.Address].Style.Font.Size = ContentFontSize;

        ws_mainSheet.Row(1 + (IncludeHeader == true ? 1 : 0)).Style.Font.Bold = true;
        #endregion




        #region Summary Adding
        if(AddSummary)
        {
            lastRow = ws_mainSheet.Dimension.End.Row + 1;
            AddSumAndFormatDecimals(ws_mainSheet,lastRow);
        }

        #endregion

        if(EnableGrouping)
        {

            IEnumerable<IGrouping<string,DataRow>> sheetsGroups = DataSource.AsEnumerable().GroupBy(a => a[GroupingColumnName].ToString().ToLower());
            if(sheetsGroups != null)
            {
                if(sheetsGroups.IsAny())
                {
                    var keys = sheetsGroups.Select(a => a.Key).ToList();
                    foreach(var sheet in sheetsGroups)
                    {
                        var sheetName=new string(sheet.Key.Take(30).ToArray()).ToTitleCase();
                        if(string.IsNullOrEmpty(sheetName))
                        {
                            sheetName="Unknown";
                        }
                        ExcelWorksheet subSheet = excelPackage.Workbook.Worksheets.Add(sheetName);
                        var subSheetHeaderCell = subSheet.GetHeaderCell();
                        subSheetHeaderCell.Value = GroupingColumnPrefix + " " + sheet.Key.ToTitleCase();
                        subSheetHeaderCell[1,1,1,DataSource.Columns.Count].Merge = true;
                        subSheetHeaderCell.StyleName = "HDR";


                        /* Loading Sheet's Rows From Grouped dataSource */

                        subSheet.Cells[1 + (IncludeHeader == true ? 1 : 0),1].LoadFromDataTable(sheet.CopyToDataTable(),true);
                        subSheet.Row(1 + (IncludeHeader == true ? 1 : 0)).Style.Font.Bold = true;



                        if(HighlightNegatives)
                        {
                            GetHighlightNegatives(subSheet);
                        }
                        if(AddSummary)
                        {
                            int tempLastRow = subSheet.Dimension.End.Row + 1;
                            AddSumAndFormatDecimals(subSheet,tempLastRow);
                        }

                    }
                }

            }
        }



        excelPackage.Workbook.Calculate();




        /* Freezing and Bordering all sheets */
        foreach(var sheet in excelPackage.Workbook.Worksheets)
        {

            if(FreezingColumnIndex == 0)
            {
                if(ws_mainSheet.Dimension.End.Column > 6)
                    sheet.View.FreezePanes(3,6);

                else
                    sheet.View.FreezePanes(3,2);
            }
            else
            {
                sheet.View.FreezePanes(3,FreezingColumnIndex + 1);
            }
            sheet.View.ZoomScale = ZoomLevel;

            /* Formatting all DateTime columns */
            foreach(int dateCol in _IndexesOfDatetimeValues)
            {
                var _colIndex = dateCol + 1;
                sheet.Column(_colIndex).Style.Numberformat.Format = DateTimeFormate; ;
            }


            ExcelRange range = sheet.Cells[sheet.Dimension.Start.Row,sheet.Dimension.Start.Column,sheet.Dimension.End.Row,sheet.Dimension.End.Column];

            range.Style.Border.Bottom.Style = range.Style.Border.Left.Style = range.Style.Border.Right.Style = range.Style.Border.Top.Style = ExcelBorderStyle.Thin;

            /* Setting Border For Header Row*/
            sheet.Cells[2,1,2,sheet.Dimension.End.Column].Style.Border.BorderAround(ExcelBorderStyle.Medium,Color.Black);

            sheet.Cells[2,1,2,sheet.Dimension.End.Column].Style.Fill.PatternType = ExcelFillStyle.Solid;
            sheet.Cells[2,1,2,sheet.Dimension.End.Column].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255,217,102));

            if(HighlightNegatives)
            {
                GetHighlightNegatives(sheet);
            }

            range.AutoFitColumns();
            if(EnableFilter)
            {
                SetFilter(sheet,EnableFilter);
                //range.AutoFilter = EnableFilter; 
            }
            sheet.Cells.AutoFitColumns();
        }
        return excelPackage;
    }
    private void SetHeadingStyle(DataTable resultSet,ExcelWorksheet ws_mainSheet)
    {
        /* Creating Excel Style for header */
        ExcelNamedStyleXml headerRowStyle = ws_mainSheet.Workbook.Styles.CreateNamedStyle("HDR");
        headerRowStyle.Style.Border.BorderAround(ExcelBorderStyle.Dashed,Color.Black);
        headerRowStyle.Style.Font.Size = HeadingsFontSize;
        headerRowStyle.Style.Font.Bold = true;
        headerRowStyle.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

        ExcelRange headerCell = ws_mainSheet.GetHeaderCell();
        headerCell.Value = MainSheetHeaderText;
        headerCell[1,1,1,DataSource.Columns.Count].Merge = true;
        headerCell.StyleName = "HDR";
    }
    public void ExportBarGraphToHttpResponse(HttpResponse Response,HttpContext Context,string sheetName,List<string> columnsName,List<string> seriesTitles,string chartTitle,int chartWitdth = 600,int chartHeight = 600,eChartStyle ChartStyle = eChartStyle.None)
    {
        using(var package = new ExcelPackage())
        {
            var workbook = package.Workbook;
            var ws = workbook.Worksheets.Add(sheetName);

            ws.Cells[1,1].LoadFromDataTable(DataSource,true);

            //Create the chart

            var chart = (ExcelBarChart)ws.Drawings.AddChart("barChart",eChartType.BarClustered);
            chart.SetSize(chartWitdth,chartHeight);
            chart.SetPosition(1,10,3,10);
            chart.Title.Text = chartTitle;
            chart.Style = ChartStyle;

            //chart.Direction = eDirection.Column; // error: Property or indexer 'OfficeOpenXml.Drawing.Chart.ExcelBarChart.Direction' cannot be assigned to -- it is read only

            //chart.Series.Add("B2:B35", "A2:A35");
            chart.Series.Add(
                ExcelRange.GetAddress(2,DataSource.Columns[columnsName.ElementAt(1)].Ordinal + 1,DataSource.Rows.Count + 1,DataSource.Columns.Count)
                ,ExcelRange.GetAddress(2,DataSource.Columns[columnsName.ElementAt(0)].Ordinal + 1,DataSource.Rows.Count + 1,DataSource.Columns.Count - 1));
            int counter = 0;
            foreach(ExcelChartSerie serie in chart.Series)
            {
                serie.Header = seriesTitles.ElementAt(counter++);
            }
            chart.Series[0].Header = "Salary";

            //chart.DataLabel.ShowBubbleSize = true;
            //art.ShowDataLabelsOverMaximum = true;
            chart.DataLabel.ShowValue = true;





            AddSumAndFormatDecimals(ws,GetLastRowIndex(ws));
            GetHighlightNegatives(ws);
            ws.Calculate();
            ws.Cells.AutoFitColumns();
            SetFilter(ws,EnableFilter);


            Response.ClearHeaders();
            Response.ClearContent();
            Response.Clear();
            Response.AddHeader("content-disposition",string.Format("attachment;  filename={0}.xlsx",MainSheetName.GetCustomFileName()));
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            string fileName = Path.GetTempFileName();
            FileInfo f = new FileInfo(fileName);
            try
            {
                package.SaveAs(f);
                //Response.BinaryWrite(p.GetAsByteArray());
                Response.WriteFile(fileName);
                Response.Flush();
               // Response.End();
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
    private void AddSumAndFormatDecimals(ExcelWorksheet subSheet,int tempLastRow)
    {
        subSheet.InsertRow(tempLastRow,1);


        subSheet.Cells[tempLastRow,1,tempLastRow,subSheet.Dimension.Columns].Style.Fill.PatternType = ExcelFillStyle.LightUp;
        subSheet.Cells[tempLastRow,1,tempLastRow,subSheet.Dimension.Columns].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(192,224,180));

        subSheet.Cells[tempLastRow,1].Value = "Total";
        subSheet.Cells[tempLastRow,1,tempLastRow,subSheet.Dimension.Columns].Style.Font.Bold = true;
        subSheet.Cells[tempLastRow,1,tempLastRow,subSheet.Dimension.Columns].Style.Font.UnderLine = true;


        foreach(int colIndex in _IndexesOfDecimalValues)
        {
            var _colIndex = colIndex + 1;
            subSheet.Cells[tempLastRow,_colIndex].Formula = string.Format("Sum({0}:{1})",subSheet.Cells[3,_colIndex].Address,subSheet.Cells[tempLastRow - 1,_colIndex].Address);
            subSheet.Cells[tempLastRow,_colIndex].Style.Font.Bold = true;
            subSheet.Column(_colIndex).Style.Numberformat.Format = "#,##0"; ;

        }
    }
    private static void GetHighlightNegatives(ExcelWorksheet subSheet)
    {
        string _statement = "0";
        OfficeOpenXml.ConditionalFormatting.Contracts.IExcelConditionalFormattingLessThan _cond = subSheet.ConditionalFormatting.AddLessThan(new ExcelAddress(subSheet.Dimension.Address));
        _cond.Style.Fill.PatternType = ExcelFillStyle.Solid;
        _cond.Style.Fill.BackgroundColor.Color = Color.Red;
        _cond.Formula = _statement;
    }
    private int GetLastRowIndex(ExcelWorksheet ws)
    {
        return ws.Dimension.End.Row + 1;
    }
    private void SetFilter(ExcelWorksheet _workSheet,bool EnableAutoFilter)
    {
        int add = 0;
        if(IncludeHeader) add++;
        _workSheet.Cells[_workSheet.Dimension.Start.Row + add,_workSheet.Dimension.Start.Column,_workSheet.Dimension.End.Row,_workSheet.Dimension.End.Column].AutoFilter = EnableAutoFilter;
    }
    public void Dispose()
    {
        if(_dataSource != null)
        {
            _dataSource.Dispose();
            _dataSource = null;
        }
    }

    public void ExportToZiplHttpResponse(DataTable resultSet,HttpResponse Response,HttpContext Context)
    {
        DataSource = resultSet;



        using(ExcelPackage _excelPackage = GetExcelFromDt(DataSource))
        {
            ExportToZiplHttpResponse(_excelPackage,Response,Context);

        }


    }
    public void ExportToZiplHttpResponse(ExcelPackage excelPackage,HttpResponse Response,HttpContext Context)
    {
        tempDirectory = Path.GetTempPath() + @"ZipFiles";
        tempFileName = Path.GetTempPath() + @"zipFileDownload.zip";

        if(Directory.Exists(tempDirectory))
        {
            Directory.Delete(tempDirectory,true);
        }
        else
        {
            Directory.CreateDirectory(tempDirectory);
        }
        if(File.Exists(tempFileName))
        {
            File.Delete(tempFileName);
        }
        using(excelPackage = GetExcelFromDt(DataSource))
        {
            foreach(ExcelWorksheet Sheet in excelPackage.Workbook.Worksheets)
            {
                using(var tempPackage = new ExcelPackage())
                {
                    tempPackage.Workbook.Worksheets.Add(Sheet.Name,Sheet);
                    string excelFileName = string.Format(@"{0}\{1}.xlsx",tempDirectory,Sheet.Name.GetCustomFileName());
                    FileInfo fileInfo = new FileInfo(excelFileName);
                    tempPackage.SaveAs(fileInfo);
                }
            }
        }
        ZipFile.CreateFromDirectory(tempDirectory,tempFileName,System.IO.Compression.CompressionLevel.Optimal,true);
        string zipeMime = @"application/x-zip-compressed";

        Response.ClearHeaders();
        Response.ClearContent();
        Response.Clear();
        Response.AddHeader("content-disposition",string.Format("attachment;  filename={0}.zip","ZipFiles".GetCustomFileName()));
        Response.ContentType = zipeMime;

        try
        {

            Response.WriteFile(tempFileName);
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
                Directory.Delete(tempDirectory,true);
            }
            catch
            {
            }
        }
    }
}