using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.IO;
using System.Data;


public class CrystalReportsClass: IDisposable
{


    private string _companyName;

    /// <summary>
    /// Company Name e.g Leopards Courier Services
    /// </summary>
    public string CompanyName
    {

        set { _companyName = value; }
        get { return _companyName; }
    }

    private string _heading;

    /// <summary>
    /// Heading which will be printed on the report
    /// </summary>
    public string Heading
    {
        get { return _heading; }
        set { _heading = value; }
    }


    private string _criteria;

    /// <summary>
    /// Crystal Report Export Criteria i-e Filters which are being applied.
    /// </summary>
    public string Criteria
    {

        set { _criteria = value; }
    }


    private string _reportPath;

    /// <summary>
    /// Crystal Reprot Path
    /// </summary>
    public string ReportPath
    {
        get { return _reportPath; }
        set { _reportPath = value; }
    }




    private Export _ExportType;

    /// <summary>
    /// Crystal Report Export Type i-e 0 for PDF, 1 for Excel , 2 for MS Word and 3 for HTML
    /// </summary>
    public Export ExportType
    {

        set { _ExportType = value; }
    }



    /// <summary>
    /// List of Crystal Reports Objects Name you want be suppressed.
    /// </summary>
    public List<string> SuppressedControls { get; set; }
    /// <summary>
    /// Current Page HttpResponse Object
    /// </summary>
    public HttpResponse PageResponse { get; set; }

    private DataSet _dataSet;

    /// <summary>
    /// Crystal Report Main DataSource
    /// </summary>
    public DataSet Data
    {

        set { _dataSet = null; _dataSet = value.Copy(); }
    }

    private DataSet _SubReports;

    /// <summary>
    /// DataSet consisting of SubReports Data
    /// </summary>
    public DataSet SubReports
    {
        get { return _SubReports; }
        set { _SubReports = value; }
    }


    private Dictionary<string, object> __parameters;

    /// <summary>
    /// List of Formula Parameters applied in crystal report.
    /// </summary>
    public Dictionary<string, object> FormulaParameters
    {
        get { return __parameters; }
        set { __parameters = value; }
    }

    private Dictionary<string, object> _crystallParameters;

    /// <summary>
    /// List of Crystal Report Parameter Object applied in Crystal Report.
    /// </summary>
    public Dictionary<string, object> CrystallParameters
    {
        get { return _crystallParameters; }
        set { _crystallParameters = value; }
    }



    public CrystalReportsClass()
    {
        _reportPath = string.Empty;

        _heading = string.Empty;
        _companyName = string.Empty;
        _ExportType = Export.PDF;
        _dataSet = null;
        __parameters = new Dictionary<string, object>();
        _crystallParameters = new Dictionary<string, object>();
        this.PageResponse = null;
        SuppressedControls = new List<string>();
    }

    /// <summary>
    /// Non-Default Constructor
    /// </summary>
    /// <param name="__dataTable">Data Table</param>
    /// <param name="reportPath">Report Path</param>

    /// <param name="heading">Report Heading</param>
    /// <param name="companyName">Company Name</param>
    /// <param name="exportType">Export Type e.g PDF,Excel,MsWord</param>
    /// <param name="response">Current Page HttpResponse</param>
    /// <param name="_parameters">List Of Parameters in KeyValue Pair Form Incase necessary</param>
    public CrystalReportsClass(DataSet __dataSet, string reportPath, string heading, string companyName, Export exportType, HttpResponse response, Dictionary<string, object> _parameters = null, Dictionary<string, object> __crystallParameters = null)
    {
        _dataSet = __dataSet;
        _reportPath = reportPath;
        _ExportType = exportType;
        _heading = heading;
        _companyName = companyName;
        SuppressedControls = new List<string>();
        this.PageResponse = response;
        if(_parameters == null)
        {
            __parameters = new Dictionary<string, object>();
        }
        else
        {

            __parameters = _parameters;
        }

        if(__crystallParameters != null)
        {
            _crystallParameters = __crystallParameters;
        }
        else
        {
            _crystallParameters = new Dictionary<string, object>();
        }
    }

    /// <summary>
    /// Print Report
    /// </summary>
    /// <returns>1=Success , 0=Failure( No Records)</returns>
    public int PrintReport()
    {

        int result = 1;

        if(string.IsNullOrEmpty(_reportPath.Trim()))
            throw new ArgumentException("Report Path is Null");
        if(string.IsNullOrEmpty(_companyName.Trim()))
            throw new ArgumentException("Company name argument is null.");
        if(!File.Exists(System.Web.HttpContext.Current.Server.MapPath(_reportPath)))
            throw new ArgumentException("Report File does not exist.");
        if(this.PageResponse == null)
            throw new ArgumentException("HttpResponse is null.");
        if(_dataSet == null)
            return 0;


        ReportDocument rpt = new ReportDocument();


        rpt.Load(System.Web.HttpContext.Current.Server.MapPath(_reportPath));
        rpt.Refresh();
        rpt.DataSourceConnections.Clear();

        //MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);

        //ConnectionInfo connectInfo = new ConnectionInfo()
        //    {

        //        ServerName =builder.Server,
        //        DatabaseName = builder.Database,
        //        UserID = builder.UserID,
        //        Password = builder.Password
        //    };
        //rpt.SetDatabaseLogon(builder.UserID, builder.Password);
        //foreach(Table tbl in rpt.Database.Tables)
        //{
        //    tbl.LogOnInfo.ConnectionInfo = connectInfo;
        //    tbl.ApplyLogOnInfo(tbl.LogOnInfo);
        //}


        using(DataSet _dataSource = _dataSet)
        {

            if(_dataSource.Tables.Count == 0)
            {
                return 0;
            }
            if(_dataSource.Tables[0].Rows.Count == 0)
            {
                return 0;
            }

            /* Setting Crystal Report Main DataSource */
            rpt.SetDataSource(_dataSource);

            rpt.DataDefinition.FormulaFields["userID"].Text = StateHelper.username.ToSQuote();
            rpt.DataDefinition.FormulaFields["heading"].Text = _heading.ToSQuote();
            rpt.DataDefinition.FormulaFields["CompanyName"].Text = _companyName.ToSQuote();


            /*  Suppressing controls if there any !! */
            if(SuppressedControls != null)
                foreach(string suppressControl in SuppressedControls)
                {
                    rpt.ReportDefinition.ReportObjects[suppressControl].ObjectFormat.EnableSuppress = true;
                }

            rpt.DataDefinition.FormulaFields["Criteria"].Text = _criteria;

            /* Setting Crystal Report Formulas Fields */
            if(__parameters != null)
            {
                if(__parameters.Count > 0)
                {
                    foreach(KeyValuePair<string, object> _entry in __parameters)
                    {
                        if(_entry.Value.GetType() == typeof(string))
                        {
                            rpt.DataDefinition.FormulaFields[_entry.Key].Text = _entry.Value.ToString().ToSQuote();

                        }
                        else
                        {
                            rpt.DataDefinition.FormulaFields[_entry.Key].Text = _entry.Value.ToString();

                        }
                    }
                }
            }
            /* Setting Crystal Report Prameters Fields */
            if(_crystallParameters != null)
            {

                if(_crystallParameters.Count > 0)
                {
                    foreach(KeyValuePair<string, object> valuePair in _crystallParameters)
                    {
                        ParameterValues _myParam = new ParameterValues();
                        ParameterDiscreteValue myDiscreteValue = new ParameterDiscreteValue();

                        myDiscreteValue.Value = valuePair.Value;
                        _myParam.Add(myDiscreteValue);

                        rpt.DataDefinition.ParameterFields[valuePair.Key].ApplyCurrentValues(_myParam);
                    }

                }

            }
            /* Setting Crystal Report SubReports Data*/
            if(_SubReports != null)
            {
                if(_SubReports.Tables.Count > 0)
                {
                    foreach(DataTable subReport in _SubReports.Tables)
                    {

                        rpt.Subreports[subReport.TableName].DataSourceConnections.Clear();
                        rpt.Subreports[subReport.TableName].SetDataSource(subReport.Copy());



                    }
                }
            }


            //Stream oStream = null;
            //byte[] byteArray = null;
            PageResponse.ClearContent();
            PageResponse.ClearHeaders();

            var filePath = Path.GetTempFileName();
            var finalFilePath = Path.GetFullPath(filePath).Substring(0, filePath.IndexOf('.'));
            DiskFileDestinationOptions exportDestinationOptions = new DiskFileDestinationOptions();

            /* Setting Crystal Report Export Options */
            ExportOptions exportOptions = new ExportOptions();
            exportOptions.ExportDestinationOptions = exportDestinationOptions;
            exportOptions.ExportDestinationType = ExportDestinationType.DiskFile;

            if(_ExportType == Export.PDF)
            {

                // rpt.ExportToHttpResponse(ExportFormatType.PortableDocFormat, PageResponse, true, _heading.Replace(' ', '_'));
                exportOptions.ExportFormatType = ExportFormatType.PortableDocFormat;
                exportDestinationOptions.DiskFileName = string.Concat(finalFilePath, ".pdf");
                rpt.ExportToDisk(ExportFormatType.PortableDocFormat, exportDestinationOptions.DiskFileName);
                PageResponse.ContentType = "application/pdf";
            }

            else if(_ExportType == Export.Excel)
            {
                //rpt.ExportToHttpResponse(ExportFormatType.Excel, PageResponse, true, _heading.Replace(' ', '_'));

                //oStream = rpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.Excel);

                exportOptions.ExportFormatType = ExportFormatType.Excel;
                exportDestinationOptions.DiskFileName = string.Concat(finalFilePath, ".xls");
                rpt.ExportToDisk(ExportFormatType.Excel, exportDestinationOptions.DiskFileName);
                PageResponse.ContentType = "application/vnd.ms-excel";

            }
            else if(_ExportType == Export.MsWord)
            {
                //rpt.ExportToHttpResponse(ExportFormatType.WordForWindows, PageResponse, true, _heading.Replace(' ', '_'));
                // oStream = rpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.WordForWindows);

                exportOptions.ExportFormatType = ExportFormatType.WordForWindows;
                exportDestinationOptions.DiskFileName = string.Concat(finalFilePath, ".doc");
                rpt.ExportToDisk(ExportFormatType.WordForWindows, exportDestinationOptions.DiskFileName);
                PageResponse.ContentType = "application/msword";
            }
            else if(_ExportType == Export.Html)
            {

                //oStream = rpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.HTML40);
                exportOptions.ExportFormatType = ExportFormatType.HTML40;
                exportDestinationOptions.DiskFileName = string.Concat(finalFilePath, ".htm");
                rpt.ExportToDisk(ExportFormatType.HTML40, exportDestinationOptions.DiskFileName);
                PageResponse.ContentType = "text/html";
            }


            /* Setting Headers data e.g FileName*/
            PageResponse.AddHeader("content-disposition", string.Format("attachment; filename={0}{1}", _heading.Replace(' ', '-'), exportDestinationOptions.DiskFileName.Substring(filePath.IndexOf('.'))));
            PageResponse.WriteFile(exportDestinationOptions.DiskFileName);
            PageResponse.Flush();
            PageResponse.Close();

            try
            {
                /* Deleting temporary Exported Report */
                if(exportDestinationOptions != null)
                {
                    File.Delete(exportDestinationOptions.DiskFileName);
                }
            }
            catch
            {

                throw;
            }

            rpt.Dispose();
            rpt.Close();
            exportDestinationOptions = null;
            exportOptions = null;

        }




        return result;
    }
    public void Dispose()
    {
        if(_dataSet != null)
        {
            _dataSet.Dispose();
            _dataSet = null;
        }
    }
}
