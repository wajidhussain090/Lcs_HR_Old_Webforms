using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.IO;
using System.Data;



public class ReportsClass : IDisposable
{


    private string _companyName;

    /// <summary>
    /// Company Name e.g Leopards Courier Services
    /// </summary>
    public string CompanyName
    {

        set
        {
            _companyName = value;
        }
        get
        {
            return _companyName;
        }
    }

    private string _heading;

    /// <summary>
    /// Heading which will be printed on the report
    /// </summary>
    public string Heading
    {
        get
        {
            return _heading;
        }
        set
        {
            _heading = value;
        }
    }


    private string _criteria;

    /// <summary>
    /// Crystal Report Export Criteria i-e Filters which are being applied.
    /// </summary>
    public string Criteria
    {

        set
        {
            _criteria = value;
        }
    }


    private string _reportPath;

    /// <summary>
    /// Crystal Reprot Path
    /// </summary>
    public string ReportPath
    {
        get
        {
            return _reportPath;
        }
        set
        {
            _reportPath = value;
        }
    }

    private string _filePath;

    public string FilePath
    {
        get
        {
            return _filePath;
        }
        set
        {
            _filePath = value;
        }
    }


    private Export _ExportType;

    /// <summary>
    /// Crystal Report Export Type i-e 0 for PDF, 1 for Excel , 2 for MS Word and 3 for HTML
    /// </summary>
    public Export ExportType
    {

        set
        {
            _ExportType = value;
        }
    }



    /// <summary>
    /// List of Crystal Reports Objects Name you want be suppressed.
    /// </summary>
    public List<string> SuppressedControls
    {
        get;
        set;
    }
    /// <summary>
    /// List of Crystal Reports Sections indexes (i.e. zero based) you want be suppressed.
    /// </summary>
    public List<int> SuppressedSections
    {
        get;
        set;
    }
    /// <summary>
    /// Current Page HttpResponse Object
    /// </summary>
    public HttpResponse PageResponse
    {
        get;
        set;
    }

    private DataTable _dataTable;

    /// <summary>
    /// Crystal Report Main DataSource
    /// </summary>
    public DataTable Data
    {

        set
        {
            _dataTable = null; _dataTable = value.Copy();
        }
    }

    private DataSet _SubReports;

    /// <summary>
    /// DataSet consisting of SubReports Data
    /// </summary>
    public DataSet SubReports
    {
        get
        {
            return _SubReports;
        }
        set
        {
            _SubReports = value;
        }
    }


    private Dictionary<string, object> __parameters;

    /// <summary>
    /// List of Formula Parameters applied in crystal report.
    /// </summary>
    public Dictionary<string, object> FormulaParameters
    {
        get
        {
            return __parameters;
        }
        set
        {
            __parameters = value;
        }
    }

    private Dictionary<string, object> _crystallParameters;

    /// <summary>
    /// List of Crystal Report Parameter Object applied in Crystal Report.
    /// </summary>
    public Dictionary<string, object> CrystallParameters
    {
        get
        {
            return _crystallParameters;
        }
        set
        {
            _crystallParameters = value;
        }
    }

    private ReportDocument _rptObj;

    public ReportDocument MainReport
    {
        get
        {
            if (_rptObj == null)
            {
                throw new ArgumentNullException("Report Object Not initialized");
            }

            return _rptObj;
        }

    }


    public ReportsClass()
    {
        _reportPath = string.Empty;

        _heading = string.Empty;
        _companyName = string.Empty;
        _ExportType = Export.PDF;
        _dataTable = null;
        _rptObj = new ReportDocument();
        _rptObj.Load(System.Web.HttpContext.Current.Server.MapPath(_reportPath));
        _rptObj.Refresh();
        _rptObj.DataSourceConnections.Clear();
        __parameters = new Dictionary<string, object>();
        _crystallParameters = new Dictionary<string, object>();
        this.PageResponse = null;
        SuppressedControls = new List<string>();
        SuppressedSections = new List<int>();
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
    public ReportsClass(DataTable __dataTable, string reportPath, string heading, string companyName, Export exportType, HttpResponse response, Dictionary<string, object> _parameters = null, Dictionary<string, object> __crystallParameters = null)
    {
        _dataTable = __dataTable;
        _reportPath = heading == "Death Compensation Voucher" ? "~/Reports/"+ reportPath : reportPath;
        _ExportType = exportType;
        _heading = heading;
        _rptObj = new ReportDocument();

        _rptObj.Load(System.Web.HttpContext.Current.Server.MapPath(_reportPath));
        _rptObj.Refresh();
        _rptObj.DataSourceConnections.Clear();
        _companyName = companyName;
        SuppressedControls = new List<string>();
        SuppressedSections = new List<int>();
        this.PageResponse = response;
        if (_parameters == null)
        {
            __parameters = new Dictionary<string, object>();
        }
        else
        {

            __parameters = _parameters;
        }

        if (__crystallParameters != null)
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
    public int PrintReport(string PdfFileFolder = "", bool deleteExportFile = true)
    {

        int result = 1;

        if (string.IsNullOrEmpty(_reportPath.Trim()))
            throw new ArgumentException("Report Path is Null");
        if (string.IsNullOrEmpty(_companyName.Trim()))
            throw new ArgumentException("Company name argument is null.");
        if (!File.Exists(System.Web.HttpContext.Current.Server.MapPath(_reportPath)))
            throw new ArgumentException("Report File does not exist.");
        if (this.PageResponse == null)
            throw new ArgumentException("HttpResponse is null.");
        if (_dataTable == null)
            return 0;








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


        using (DataTable dt = _dataTable)
        {

            if (dt.Rows.Count == 0)
            {
                return 0;
            }

            /* Setting Crystal Report Main DataSource */
            if (_SubReports != null)
            {
                if (_SubReports.Tables.Count > 0)
                {
                    _rptObj.SetDataSource(_SubReports);
                }
            }
            else
            {
                _rptObj.SetDataSource(dt);
            }

         
            _rptObj.DataDefinition.FormulaFields["userID"].Text = StateHelper.username.ToSQuote();
            _rptObj.DataDefinition.FormulaFields["heading"].Text = _heading.ToSQuote();
            _rptObj.DataDefinition.FormulaFields["CompanyName"].Text = _companyName.ToSQuote();
            _rptObj.DataDefinition.FormulaFields["Criteria"].Text = _criteria;

            // _rptObj.DataDefinition.FormulaFields["RPTName"].Text = "ABC";

            /*  Suppressing controls if there any !! */
            if (SuppressedControls != null)
                foreach (string suppressControl in SuppressedControls)
                {
                    _rptObj.ReportDefinition.ReportObjects[suppressControl].ObjectFormat.EnableSuppress = true;
                }
            if (SuppressedSections != null)
            {
                foreach (int sectionIndex in SuppressedSections)
                {
                    _rptObj.ReportDefinition.Sections[sectionIndex].SectionFormat.EnableSuppress = true;
                }
            }


            /* Setting Crystal Report Formulas Fields */
            if (__parameters != null)
            {
                if (__parameters.Count > 0)
                {
                    foreach (KeyValuePair<string, object> _entry in __parameters)
                    {
                        if (_entry.Value.GetType() == typeof(string))
                        {
                            _rptObj.DataDefinition.FormulaFields[_entry.Key].Text = _entry.Value.ToString().ToSQuote();

                        }
                        else
                        {
                            _rptObj.DataDefinition.FormulaFields[_entry.Key].Text = _entry.Value.ToString();

                        }
                    }
                }
            }
            /* Setting Crystal Report Prameters Fields */
            if (_crystallParameters != null)
            {

                if (_crystallParameters.Count > 0)
                {
                    foreach (KeyValuePair<string, object> valuePair in _crystallParameters)
                    {
                        ParameterValues _myParam = new ParameterValues();
                        ParameterDiscreteValue myDiscreteValue = new ParameterDiscreteValue();

                        myDiscreteValue.Value = valuePair.Value;
                        _myParam.Add(myDiscreteValue);

                        _rptObj.DataDefinition.ParameterFields[valuePair.Key].ApplyCurrentValues(_myParam);
                    }

                }

            }
            /* Setting Crystal Report SubReports Data*/
            if (_SubReports != null)
            {
                if (_SubReports.Tables.Count > 0)
                {
                    foreach (DataTable subReport in _SubReports.Tables)
                    {


                        var condition = _rptObj.Subreports.OfType<ReportDocument>().Where(a => a.Name.Equals(subReport.TableName, StringComparison.InvariantCultureIgnoreCase)).SingleOrDefault();
                        if (condition != null)
                        {
                            _rptObj.Subreports[subReport.TableName].DataSourceConnections.Clear();
                            _rptObj.Subreports[subReport.TableName].SetDataSource(subReport.Copy());
                        }



                    }
                }
            }
            if (_SubReports != null)
            {
                if (_SubReports.Tables.Count > 0)
                {
                   
                    _rptObj.SetDataSource(dt);
                    if (_heading== "Expense Voucher" || _heading== "Salary Voucher" || _heading == "Death Compensation Voucher")
                    {
                        var fm = dt.Rows[0]["Fuel_Mode"] != null ? dt.Rows[0]["Fuel_Mode"].ToString() : "";
                        _rptObj.SetParameterValue("Fuel_Mode", fm);
                    }
                
                }
            }

            //Stream oStream = null;
            //byte[] byteArray = null;
            PageResponse.ClearContent();
            PageResponse.ClearHeaders();

            var filePath = Path.GetTempFileName();
            var finalFilePath = Path.GetFullPath(filePath).Substring(0, filePath.IndexOf('.'));
            FilePath = finalFilePath;
            DiskFileDestinationOptions exportDestinationOptions = new DiskFileDestinationOptions();

            /* Setting Crystal Report Export Options */
            ExportOptions exportOptions = new ExportOptions();
            exportOptions.ExportDestinationOptions = exportDestinationOptions;
            exportOptions.ExportDestinationType = ExportDestinationType.DiskFile;

            if (deleteExportFile)
            {
                if (_ExportType == Export.PDF)
                {

                    // rpt.ExportToHttpResponse(ExportFormatType.PortableDocFormat, PageResponse, true, _heading.Replace(' ', '_'));
                    exportOptions.ExportFormatType = ExportFormatType.PortableDocFormat;
                    exportDestinationOptions.DiskFileName = string.Concat(finalFilePath, ".pdf");
                    _rptObj.ExportToDisk(ExportFormatType.PortableDocFormat, exportDestinationOptions.DiskFileName);
                    PageResponse.ContentType = "application/pdf";
                }

                else if (_ExportType == Export.Excel)
                {
                    //rpt.ExportToHttpResponse(ExportFormatType.Excel, PageResponse, true, _heading.Replace(' ', '_'));

                    //oStream = rpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.Excel);

                    exportOptions.ExportFormatType = ExportFormatType.Excel;
                    exportDestinationOptions.DiskFileName = string.Concat(finalFilePath, ".xls");
                    _rptObj.ExportToDisk(ExportFormatType.Excel, exportDestinationOptions.DiskFileName);
                    PageResponse.ContentType = "application/vnd.ms-excel";

                }
                else if (_ExportType == Export.MsWord)
                {
                    //rpt.ExportToHttpResponse(ExportFormatType.WordForWindows, PageResponse, true, _heading.Replace(' ', '_'));
                    // oStream = rpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.WordForWindows);

                    exportOptions.ExportFormatType = ExportFormatType.WordForWindows;
                    exportDestinationOptions.DiskFileName = string.Concat(finalFilePath, ".doc");
                    _rptObj.ExportToDisk(ExportFormatType.WordForWindows, exportDestinationOptions.DiskFileName);
                    PageResponse.ContentType = "application/msword";
                }
                else if (_ExportType == Export.Html)
                {

                    //oStream = rpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.HTML40);
                    exportOptions.ExportFormatType = ExportFormatType.HTML40;
                    exportDestinationOptions.DiskFileName = string.Concat(finalFilePath, ".htm");
                    _rptObj.ExportToDisk(ExportFormatType.HTML40, exportDestinationOptions.DiskFileName);
                    PageResponse.ContentType = "text/html";
                }




                /* Setting Headers data e.g FileName*/
                var fname = string.Format("attachment; filename={0}{1}", _heading.Replace(' ', '-'), exportDestinationOptions.DiskFileName.Substring(filePath.IndexOf('.')));
                PageResponse.AddHeader("content-disposition", fname.Replace(",",""));
                PageResponse.WriteFile(exportDestinationOptions.DiskFileName);
                PageResponse.Flush();
                PageResponse.Close();
            }
            else
            {
                string rptFile = HttpContext.Current.Server.MapPath(string.Format("~/Reports/pdfExporter/web/{0}/{1}_rpt.pdf", PdfFileFolder, StateHelper.userid));
                if (File.Exists(rptFile))
                {
                    File.Delete(rptFile);
                }
                exportOptions.ExportFormatType = ExportFormatType.PortableDocFormat;
                exportDestinationOptions.DiskFileName = rptFile;
                _rptObj.ExportToDisk(ExportFormatType.PortableDocFormat, exportDestinationOptions.DiskFileName);

                //string pdfViewer = string.Format("~/Reports/pdfExporter/web/viewer.html?file={0}_rpt.pdf",StateHelper.userid);
                //PageResponse.Redirect(pdfViewer);
            }
            try
            {
                /* Deleting temporary Exported Report */
                if (exportDestinationOptions != null)
                {


                    if (deleteExportFile)
                    {
                        File.Delete(exportDestinationOptions.DiskFileName);
                    }
                }
            }
            catch
            {


            }


            _rptObj.Close();
            _rptObj.Dispose();
            exportDestinationOptions = null;
            exportOptions = null;
            GC.Collect();


        }




        return result;
    }
    private List<string> GetSubReprotsName(ReportDocument rpt)
    {
        List<string> subRptNames = new List<string>();
        foreach (ReportDocument subRpt in rpt.Subreports)
        {

        }
        return subRptNames;
    }
    public void Dispose()
    {
        if (_dataTable != null)
        {
            _dataTable.Dispose();
            _dataTable = null;
        }
        if (_rptObj != null)
        {
            _rptObj.Dispose();
            _rptObj = null;
        }
    }


}
