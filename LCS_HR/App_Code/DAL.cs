using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MySql.Data;
using MySql.Data.MySqlClient;
using System.Xml;
using System.Collections;
using System.Text;
using System.Web.UI;
using System.IO;
using Excel;

/// <summary>
/// DAL class By Muhammad Faheem Qamar LCS/KHI 07/01/2015
/// </summary>
public sealed class DAL
{
    public DAL()
    {

    }
    static public MySqlConnection GetConnection()
    {
        string strCon = System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString;
        MySqlConnection con = new MySqlConnection(strCon);
        con.Open();
        return con;
    }

    static public MySqlConnection CloseConnection()
    {
        string strCon = System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString;
        MySqlConnection con = new MySqlConnection(strCon);
        con.Close();
        return con;
    }
    /// <summary>
    /// Will Remove All Empty Rows from All Tables in DataSet
    /// </summary>
    /// <param name="_sourceDataTables"></param>
    public static void RemoveEmptyRow(DataSet _sourceDataTables)
    {

        foreach (DataTable _dataTable in _sourceDataTables.Tables)
        {


            List<DataRow> rowToDelete = new List<DataRow>();
            foreach (DataRow _row in _dataTable.Rows)
            {
                List<bool> isNulls = new List<bool>();
                foreach (DataColumn _col in _dataTable.Columns)
                {
                    if (_row.IsNull(_col))
                    {
                        isNulls.Add(true);
                    }
                }
                if (isNulls.Count == _dataTable.Columns.Count)
                {
                    if (isNulls.All(a => a == true))
                    {
                        rowToDelete.Add(_row);
                    }
                }
            }

            foreach (DataRow row in rowToDelete)
            {
                _dataTable.Rows.Remove(row);
            }

        }

    }
    /// <summary>
    /// Will remove Empty Rows from DataTable
    /// </summary>
    /// <param name="_dataTable"></param>
    public static void RemoveEmptyRow(DataTable _dataTable)
    {

        List<DataRow> rowToDelete = new List<DataRow>();
        foreach (DataRow _row in _dataTable.Rows)
        {
            List<bool> isNulls = new List<bool>();
            foreach (DataColumn _col in _dataTable.Columns)
            {
                if (_row.IsNull(_col))
                {
                    isNulls.Add(true);
                }
            }
            if (isNulls.Count == _dataTable.Columns.Count)
            {
                if (isNulls.All(a => a == true))
                {
                    rowToDelete.Add(_row);
                }
            }
        }

        foreach (DataRow row in rowToDelete)
        {
            _dataTable.Rows.Remove(row);
        }



    }
    /// <summary>
    /// Will check the schema of DataSet to Corrosponding Table(s) in DataBase
    /// </summary>
    /// <param name="excelDataSet">DataSet Object</param>
    /// <param name="con">Connection String for connecting to database</param>
    /// <returns>Datatable from database for validation</returns>
    public static DataTable ValidateDataSource(DataSet excelDataSet, MySqlConnection con)
    {
        DataTable _dbTables = null;
        DataTable schemaDt = null;

        foreach (DataTable _excelDataTable in excelDataSet.Tables)
        {

            //string sqlQuery = "select * from " + _excelDataTable.TableName + " where 1=0";
            string sqlQuery = string.Format("select * from {0} where 1=0", _excelDataTable.TableName.Replace(" ", ""));

            using (var cmd = con.CreateCommand())
            {

                cmd.Connection = con;
                cmd.CommandText = sqlQuery;
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.Add(new MySqlParameter("@tableName", _excelDataTable.TableName.Replace(" ", "")));
                _dbTables = new DataTable(_excelDataTable.TableName.Replace(" ", ""));
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                try
                {
                    adapter.Fill(_dbTables);
                    schemaDt = new DataTable();
                    schemaDt.Load(_dbTables.CreateDataReader());
                }
                catch (Exception ex)
                {

                    if (ex.HResult == -2147467259)
                    {
                        throw new ArgumentException(string.Format("Table {0} does not exist in database. Sheets in excel file should have as same as tables in database.", _excelDataTable.TableName.ToSQuote()));
                    }
                }

                //foreach(DataColumn exelCols in _excelDataTable.Columns)
                //{
                //    if(!_dbTables.Columns.OfType<DataColumn>().Select(excelSheet => excelSheet.ColumnName.ToLower()).ToList().Contains(exelCols.ColumnName.ToLower()))
                //    {
                //        throw new ArgumentException(string.Format("Schema Difference! The structure of sheet you are uploading is different to the one in the database. ( Table Name: {0} ) , ColName :",_excelDataTable.TableName,exelCols.ColumnName));


                //    {




                //foreach (DataColumn dbTable in _dbTables.Columns)
                //{
                //    if (!_excelDataTable.Columns.OfType<DataColumn>().Select(excelSheet => excelSheet.ColumnName.ToLower()).ToList().Contains(dbTable.ColumnName.ToLower()))
                //    {
                //        throw new ArgumentException("Schema Difference.");
                //    }

                //}


            }
        }

        DataTable dtCloned = excelDataSet.Tables[0].Clone();
        DataTable tempClonedData = excelDataSet.Tables[0].Copy();
        for (int colNo = 0; colNo < _dbTables.Columns.Count; colNo++)
        {

            if (_dbTables.Columns[colNo].AllowDBNull == true)
            {
                _dbTables.Columns[colNo].DataType = typeof(string);
            }
            else
            {
                dtCloned.Columns[colNo].DataType = _dbTables.Columns[colNo].DataType;
            }
        }
        foreach (DataRow row in tempClonedData.Rows)
        {
            dtCloned.ImportRow(row);
        }
        excelDataSet.Tables[0].Rows.Clear();
        excelDataSet.Tables.Clear();
        excelDataSet.Tables.Add(dtCloned);
        excelDataSet.Tables[0].Load(dtCloned.CreateDataReader());
        return schemaDt;


    }
    private static void ConvertOADateTime(DataSet _dataSet)
    {
        foreach (DataTable _table in _dataSet.Tables)
        {
            List<DataColumn> dateTimeColumns = new List<DataColumn>();

            foreach (DataColumn _column in _table.Columns)
            {
                if (_column.DataType == typeof(DateTime))
                {
                    dateTimeColumns.Add(_column);
                }
            }


            foreach (DataRow row in _table.Rows)
            {
                foreach (DataColumn dateColumn in dateTimeColumns)
                {
                    double t;

                    if (double.TryParse(row.Field<double>(dateColumn).ToString(), out t))
                    {

                        row.SetField<DateTime>(dateColumn, DateTime.FromOADate(t));
                    }
                }

            }
        }
    }
    /// <summary>
    /// Return DataSet Object from Excel File
    /// </summary>
    /// <param name="SourceFilePath">Excel File Path</param>
    /// <returns>DataSet</returns>
    public static DataSet GetDataTableFromExcel(string SourceFilePath)
    {
        using (FileStream stream = File.Open(SourceFilePath, FileMode.Open, FileAccess.Read))
        {
            IExcelDataReader excelReader = null;
            if (Path.GetExtension(SourceFilePath).Equals(".xls", StringComparison.InvariantCultureIgnoreCase))
            {
                excelReader = ExcelReaderFactory.CreateBinaryReader(stream, true);
            }
            else if (Path.GetExtension(SourceFilePath).Equals(".xlsx", StringComparison.InvariantCultureIgnoreCase))
            {
                excelReader = ExcelReaderFactory.CreateOpenXmlReader(stream);
            }
            using (excelReader)
            {
                excelReader.IsFirstRowAsColumnNames = true;
                DataSet result = excelReader.AsDataSet(true);
                return result;
            }

        }

    }

    /// <summary>
    /// DataSet of converted excel sheets
    /// </summary>
    /// <param name="excelStream">Excel Stream in byte array</param>
    /// <param name="IsOpenXml">Whether excel has .xls file extension or .xlsx (openxml => excel 2007 with .xlsx extension) </param>
    /// <returns>DataSet</returns>

    public static DataSet GetDataTableFromExcel(byte[] excelStream, bool IsOpenXml)
    {
        DataSet result = null;
        using (MemoryStream stream = new MemoryStream(excelStream))
        {
            IExcelDataReader excelReader = null;

            if (!IsOpenXml)
            {
                try
                {
                    excelReader = ExcelReaderFactory.CreateBinaryReader(stream, true);
                }
                catch (Exception ex)
                {

                    throw new ArgumentException("Error reading file.Please check file format", ex);
                }
            }

            else
            {
                try
                {
                    excelReader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                }
                catch (Exception ex)
                {

                    throw new ArgumentException("Error reading file.Please check file format", ex);
                }
            }
            using (excelReader)
            {
                excelReader.IsFirstRowAsColumnNames = true;

                try
                {
                    result = excelReader.AsDataSet(true);
                }
                catch (Exception ex)
                {

                    throw new ArgumentException("Error reading file.Please check file format", ex);

                }


                return result;
            }

        }


    }


    public static int ExecuteNonQuery(MySqlTransaction transaction, CommandType commandType, string[] commandText, MySqlParameter[] commandParameters)
    {

        int result = 0; 
        foreach (string obj_Query in commandText.ToArray())
        {
            if (!string.IsNullOrEmpty(obj_Query) && obj_Query!="")
                result += DAL.ExecuteNonQuery(transaction , commandType, obj_Query.ToString(), commandParameters);
            if (result < 0)
                return result;
        }
        if (result >= 1)
            transaction.Commit();
        return result;
    }
    public static string checkexist(string tblname, string condition)
    {
        using (var con = GetConnection())
        {
            string qry = "SELECT IF( EXISTS( SELECT 1 FROM " + tblname + " WHERE " + condition + " ), 'yes', 'no')";
            return (string)ExecuteScalar(con, CommandType.Text, qry);

        }

    }
    private static void AttachParameters(MySqlCommand command, MySqlParameter[] commandParameters)
    {
        foreach (MySqlParameter MySqlParameter in commandParameters)
        {
            if (MySqlParameter.Direction == ParameterDirection.InputOutput && MySqlParameter.Value == null)
                MySqlParameter.Value = (object)DBNull.Value;
            command.Parameters.Add(MySqlParameter);
        }
    }

    private static void AssignParameterValues(MySqlParameter[] commandParameters, object[] parameterValues)
    {
        if (commandParameters == null || parameterValues == null)
            return;
        if (commandParameters.Length != parameterValues.Length)
            throw new ArgumentException("Parameter count does not match Parameter Value count.");
        int index = 0;
        for (int length = commandParameters.Length; index < length; ++index)
            commandParameters[index].Value = parameterValues[index];
    }

    private static void PrepareCommand(MySqlCommand command, MySqlConnection connection, MySqlTransaction transaction, CommandType commandType, string commandText, MySqlParameter[] commandParameters)
    {
        if (connection.State != ConnectionState.Open)
            connection.Open();
        command.Connection = connection;
        command.CommandText = commandText;
        command.CommandTimeout = int.MaxValue;
        if (transaction != null)
            command.Transaction = transaction;
        command.CommandType = commandType;
        if (commandParameters == null)
            return;
        DAL.AttachParameters(command, commandParameters);
    }

    public static int ExecuteNonQuery(string connectionString, CommandType commandType, string commandText)
    {
        return DAL.ExecuteNonQuery(connectionString, commandType, commandText, (MySqlParameter[])null);
    }

    public static int ExecuteNonQuery(string connectionString, CommandType commandType, string commandText, params MySqlParameter[] commandParameters)
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            connection.Open();
            return DAL.ExecuteNonQuery(connection, commandType, commandText, commandParameters);
        }
    }

    public static int ExecuteNonQuery(string connectionString, string spName, params object[] parameterValues)
    {
        if (parameterValues == null || parameterValues.Length <= 0)
            return DAL.ExecuteNonQuery(connectionString, CommandType.StoredProcedure, spName);
        MySqlParameter[] spParameterSet = DALParameterCache.GetSpParameterSet(connectionString, spName);
        DAL.AssignParameterValues(spParameterSet, parameterValues);
        return DAL.ExecuteNonQuery(connectionString, CommandType.StoredProcedure, spName, spParameterSet);
    }

    public static int ExecuteNonQuery(MySqlConnection connection, CommandType commandType, string commandText)
    {
        return DAL.ExecuteNonQuery(connection, commandType, commandText, (MySqlParameter[])null);
    }

    public static int ExecuteNonQuery(MySqlConnection connection, CommandType commandType, string commandText, params MySqlParameter[] commandParameters)
    {
        int num = 0;
        try
        {
            if (connection.State != ConnectionState.Closed)
                connection.Close();
            connection.Open();
            MySqlCommand command = new MySqlCommand();
            DAL.PrepareCommand(command, connection, (MySqlTransaction)null, commandType, commandText, commandParameters);
            num = command.ExecuteNonQuery();
            command.Parameters.Clear();
        }
        catch (Exception ex)
        {
           
        }
        return num;
    }

    public static int ExecuteNonQuery(MySqlConnection connection, string spName, params object[] parameterValues)
    {
        if (parameterValues == null || parameterValues.Length <= 0)
            return DAL.ExecuteNonQuery(connection, CommandType.StoredProcedure, spName);
        MySqlParameter[] spParameterSet = DALParameterCache.GetSpParameterSet(connection.ConnectionString, spName);
        DAL.AssignParameterValues(spParameterSet, parameterValues);
        return DAL.ExecuteNonQuery(connection, CommandType.StoredProcedure, spName, spParameterSet);
    }

    public static int ExecuteNonQuery(MySqlTransaction transaction, CommandType commandType, string commandText)
    {
        return DAL.ExecuteNonQuery(transaction, commandType, commandText, (MySqlParameter[])null);
    }

    public static int ExecuteNonQuery(MySqlTransaction transaction, CommandType commandType, string commandText, params MySqlParameter[] commandParameters)
    {
        int num = 0;
        try
        {
            MySqlCommand command = new MySqlCommand();
            DAL.PrepareCommand(command, transaction.Connection, transaction, commandType, commandText, commandParameters);
            num = command.ExecuteNonQuery();
            command.Parameters.Clear();
            //if (num >= 1)
            //    transaction.Commit();
            //else
              return num;
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            transaction.Connection.Close();
        }
        return num;
    }

    public static int ExecuteNonQuery(MySqlTransaction transaction, string spName, params object[] parameterValues)
    {
        if (parameterValues == null || parameterValues.Length <= 0)
            return DAL.ExecuteNonQuery(transaction, CommandType.StoredProcedure, spName);
        MySqlParameter[] spParameterSet = DALParameterCache.GetSpParameterSet(transaction.Connection.ConnectionString, spName);
        DAL.AssignParameterValues(spParameterSet, parameterValues);
        return DAL.ExecuteNonQuery(transaction, CommandType.StoredProcedure, spName, spParameterSet);
    }

    public static DataSet ExecuteDataset(string connectionString, CommandType commandType, string commandText)
    {
        return DAL.ExecuteDataset(connectionString, commandType, commandText, (MySqlParameter[])null);
    }

    public static DataSet ExecuteDataset(string connectionString, CommandType commandType, string commandText, params MySqlParameter[] commandParameters)
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            connection.Open();
            return DAL.ExecuteDataset(connection, commandType, commandText, commandParameters);
        }
    }

    public static DataSet ExecuteDataset(string connectionString, string spName, params object[] parameterValues)
    {
        if (parameterValues == null || parameterValues.Length <= 0)
            return DAL.ExecuteDataset(connectionString, CommandType.StoredProcedure, spName);
        MySqlParameter[] spParameterSet = DALParameterCache.GetSpParameterSet(connectionString, spName);
        DAL.AssignParameterValues(spParameterSet, parameterValues);
        return DAL.ExecuteDataset(connectionString, CommandType.StoredProcedure, spName, spParameterSet);
    }

    public static DataSet ExecuteDataset(MySqlConnection connection, CommandType commandType, string commandText)
    {
        return DAL.ExecuteDataset(connection, commandType, commandText, (MySqlParameter[])null);
    }

    public static DataSet ExecuteDataset(MySqlConnection connection, CommandType commandType, string commandText, params MySqlParameter[] commandParameters)
    {
        MySqlCommand MySqlCommand = new MySqlCommand();
        DAL.PrepareCommand(MySqlCommand, connection, (MySqlTransaction)null, commandType, commandText, commandParameters);
        MySqlDataAdapter MySqlDataAdapter = new MySqlDataAdapter(MySqlCommand);
        DataSet dataSet = new DataSet();
        MySqlCommand.CommandTimeout = 6000;
        MySqlDataAdapter.Fill(dataSet);
        MySqlCommand.Parameters.Clear();
        return dataSet;
    }

    public static DataSet ExecuteDataset(MySqlConnection connection, string spName, params object[] parameterValues)
    {
        if (parameterValues == null || parameterValues.Length <= 0)
            return DAL.ExecuteDataset(connection, CommandType.StoredProcedure, spName);
        MySqlParameter[] spParameterSet = DALParameterCache.GetSpParameterSet(connection.ConnectionString, spName);
        DAL.AssignParameterValues(spParameterSet, parameterValues);
        return DAL.ExecuteDataset(connection, CommandType.StoredProcedure, spName, spParameterSet);
    }

    public static DataSet ExecuteDataset(MySqlTransaction transaction, CommandType commandType, string commandText)
    {
        return DAL.ExecuteDataset(transaction, commandType, commandText, (MySqlParameter[])null);
    }

    public static DataSet ExecuteDataset(MySqlTransaction transaction, CommandType commandType, string commandText, params MySqlParameter[] commandParameters)
    {
        MySqlCommand MySqlCommand = new MySqlCommand();
        DAL.PrepareCommand(MySqlCommand, transaction.Connection, transaction, commandType, commandText, commandParameters);
        MySqlDataAdapter MySqlDataAdapter = new MySqlDataAdapter(MySqlCommand);
        DataSet dataSet = new DataSet();
        MySqlCommand.CommandTimeout = 6000;
        MySqlDataAdapter.Fill(dataSet);
        MySqlCommand.Parameters.Clear();
        return dataSet;
    }

    public static DataSet ExecuteDataset(MySqlTransaction transaction, string spName, params object[] parameterValues)
    {
        if (parameterValues == null || parameterValues.Length <= 0)
            return DAL.ExecuteDataset(transaction, CommandType.StoredProcedure, spName);
        MySqlParameter[] spParameterSet = DALParameterCache.GetSpParameterSet(transaction.Connection.ConnectionString, spName);
        DAL.AssignParameterValues(spParameterSet, parameterValues);
        return DAL.ExecuteDataset(transaction, CommandType.StoredProcedure, spName, spParameterSet);
    }

    public static DataTable ExecuteDataTable(string connectionString, CommandType commandType, string commandText)
    {
        return DAL.ExecuteDataTable(connectionString, commandType, commandText, (MySqlParameter[])null);
    }

    public static DataTable ExecuteDataTable(string connectionString, CommandType commandType, string commandText, params MySqlParameter[] commandParameters)
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            connection.Open();
            return DAL.ExecuteDataTable(connection, commandType, commandText, commandParameters);
        }
    }

    public static DataTable ExecuteDataTable(string connectionString, string spName, params object[] parameterValues)
    {
        if (parameterValues == null || parameterValues.Length <= 0)
            return DAL.ExecuteDataTable(connectionString, CommandType.StoredProcedure, spName);
        MySqlParameter[] spParameterSet = DALParameterCache.GetSpParameterSet(connectionString, spName);
        DAL.AssignParameterValues(spParameterSet, parameterValues);
        return DAL.ExecuteDataTable(connectionString, CommandType.StoredProcedure, spName, spParameterSet);
    }

    public static DataTable ExecuteDataTable(MySqlConnection connection, CommandType commandType, string commandText)
    {
        return DAL.ExecuteDataTable(connection, commandType, commandText, (MySqlParameter[])null);
    }

    public static DataTable ExecuteDataTable(MySqlConnection connection, CommandType commandType, string commandText, params MySqlParameter[] commandParameters)
    {
        try
        {

          

            MySqlCommand MySqlCommand = new MySqlCommand();
            DAL.PrepareCommand(MySqlCommand, connection, (MySqlTransaction)null, commandType, commandText, commandParameters);
            MySqlDataAdapter MySqlDataAdapter = new MySqlDataAdapter(MySqlCommand);
            DataTable dataTable = new DataTable();
            MySqlDataAdapter.SelectCommand.CommandTimeout = 600000;
            MySqlDataAdapter.Fill(dataTable);
            MySqlCommand.Parameters.Clear();
            return dataTable;
        }
        catch (Exception ex)
        {
            throw;
        }
       
    }

    public static DataTable ExecuteDataTable(MySqlConnection connection, string spName, params object[] parameterValues)
    {
        if (parameterValues == null || parameterValues.Length <= 0)
            return DAL.ExecuteDataTable(connection, CommandType.StoredProcedure, spName);
        MySqlParameter[] spParameterSet = DALParameterCache.GetSpParameterSet(connection.ConnectionString, spName);
        DAL.AssignParameterValues(spParameterSet, parameterValues);
        return DAL.ExecuteDataTable(connection, CommandType.StoredProcedure, spName, spParameterSet);
    }

    public static DataTable ExecuteDataTable(MySqlTransaction transaction, CommandType commandType, string commandText)
    {
        return DAL.ExecuteDataTable(transaction, commandType, commandText, (MySqlParameter[])null);
    }

    public static DataTable ExecuteDataTable(MySqlTransaction transaction, CommandType commandType, string commandText, params MySqlParameter[] commandParameters)
    {
        MySqlCommand MySqlCommand = new MySqlCommand();
        DAL.PrepareCommand(MySqlCommand, transaction.Connection, transaction, commandType, commandText, commandParameters);
        MySqlDataAdapter MySqlDataAdapter = new MySqlDataAdapter(MySqlCommand);
        DataTable dataTable = new DataTable();
        MySqlDataAdapter.Fill(dataTable);
        MySqlCommand.Parameters.Clear();
        return dataTable;
    }

    public static DataTable ExecuteDataTable(MySqlTransaction transaction, string spName, params object[] parameterValues)
    {
        if (parameterValues == null || parameterValues.Length <= 0)
            return DAL.ExecuteDataTable(transaction, CommandType.StoredProcedure, spName);
        MySqlParameter[] spParameterSet = DALParameterCache.GetSpParameterSet(transaction.Connection.ConnectionString, spName);
        DAL.AssignParameterValues(spParameterSet, parameterValues);
        return DAL.ExecuteDataTable(transaction, CommandType.StoredProcedure, spName, spParameterSet);
    }

    private static MySqlDataReader ExecuteReader(MySqlConnection connection, MySqlTransaction transaction, CommandType commandType, string commandText, MySqlParameter[] commandParameters, DAL.SqlConnectionOwnership connectionOwnership)
    {
        MySqlCommand command = new MySqlCommand();
        DAL.PrepareCommand(command, connection, transaction, commandType, commandText, commandParameters);
        MySqlDataReader sqlDataReader = connectionOwnership != DAL.SqlConnectionOwnership.External ? command.ExecuteReader(CommandBehavior.CloseConnection) : command.ExecuteReader();
        command.Parameters.Clear();
        return sqlDataReader;
    }

    public static MySqlDataReader ExecuteReader(string connectionString, CommandType commandType, string commandText)
    {
        return DAL.ExecuteReader(connectionString, commandType, commandText, (MySqlParameter[])null);
    }

    public static MySqlDataReader ExecuteReader(string connectionString, CommandType commandType, string commandText, params MySqlParameter[] commandParameters)
    {
        MySqlConnection connection = new MySqlConnection(connectionString);
        connection.Open();
        try
        {
            return DAL.ExecuteReader(connection, (MySqlTransaction)null, commandType, commandText, commandParameters, DAL.SqlConnectionOwnership.Internal);
        }
        catch
        {
            connection.Close();
            throw;
        }
    }

    public static MySqlDataReader ExecuteReader(string connectionString, string spName, params object[] parameterValues)
    {
        if (parameterValues == null || parameterValues.Length <= 0)
            return DAL.ExecuteReader(connectionString, CommandType.StoredProcedure, spName);
        MySqlParameter[] spParameterSet = DALParameterCache.GetSpParameterSet(connectionString, spName);
        DAL.AssignParameterValues(spParameterSet, parameterValues);
        return DAL.ExecuteReader(connectionString, CommandType.StoredProcedure, spName, spParameterSet);
    }

    public static MySqlDataReader ExecuteReader(MySqlConnection connection, CommandType commandType, string commandText)
    {
        return DAL.ExecuteReader(connection, commandType, commandText, (MySqlParameter[])null);
    }

    public static MySqlDataReader ExecuteReader(MySqlConnection connection, CommandType commandType, string commandText, params MySqlParameter[] commandParameters)
    {
        return DAL.ExecuteReader(connection, (MySqlTransaction)null, commandType, commandText, commandParameters, DAL.SqlConnectionOwnership.External);
    }

    public static MySqlDataReader ExecuteReader(MySqlConnection connection, string spName, params object[] parameterValues)
    {
        if (parameterValues == null || parameterValues.Length <= 0)
            return DAL.ExecuteReader(connection, CommandType.StoredProcedure, spName);
        MySqlParameter[] spParameterSet = DALParameterCache.GetSpParameterSet(connection.ConnectionString, spName);
        DAL.AssignParameterValues(spParameterSet, parameterValues);
        return DAL.ExecuteReader(connection, CommandType.StoredProcedure, spName, spParameterSet);
    }

    public static MySqlDataReader ExecuteReader(MySqlTransaction transaction, CommandType commandType, string commandText)
    {
        return DAL.ExecuteReader(transaction, commandType, commandText, (MySqlParameter[])null);
    }

    public static MySqlDataReader ExecuteReader(MySqlTransaction transaction, CommandType commandType, string commandText, params MySqlParameter[] commandParameters)
    {
        return DAL.ExecuteReader(transaction.Connection, transaction, commandType, commandText, commandParameters, DAL.SqlConnectionOwnership.External);
    }

    public static MySqlDataReader ExecuteReader(MySqlTransaction transaction, string spName, params object[] parameterValues)
    {
        if (parameterValues == null || parameterValues.Length <= 0)
            return DAL.ExecuteReader(transaction, CommandType.StoredProcedure, spName);
        MySqlParameter[] spParameterSet = DALParameterCache.GetSpParameterSet(transaction.Connection.ConnectionString, spName);
        DAL.AssignParameterValues(spParameterSet, parameterValues);
        return DAL.ExecuteReader(transaction, CommandType.StoredProcedure, spName, spParameterSet);
    }

    public static object ExecuteScalar(string connectionString, CommandType commandType, string commandText)
    {
        return DAL.ExecuteScalar(connectionString, commandType, commandText, (MySqlParameter[])null);
    }

    public static object ExecuteScalar(string connectionString, CommandType commandType, string commandText, params MySqlParameter[] commandParameters)
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            connection.Open();
            return DAL.ExecuteScalar(connection, commandType, commandText, commandParameters);
        }
    }

    public static object ExecuteScalar(string connectionString, string spName, params object[] parameterValues)
    {
        if (parameterValues == null || parameterValues.Length <= 0)
            return DAL.ExecuteScalar(connectionString, CommandType.StoredProcedure, spName);
        MySqlParameter[] spParameterSet = DALParameterCache.GetSpParameterSet(connectionString, spName);
        DAL.AssignParameterValues(spParameterSet, parameterValues);
        return DAL.ExecuteScalar(connectionString, CommandType.StoredProcedure, spName, spParameterSet);
    }

    public static object ExecuteScalar(MySqlConnection connection, CommandType commandType, string commandText)
    {
        return DAL.ExecuteScalar(connection, commandType, commandText, (MySqlParameter[])null);
    }

    public static object ExecuteScalar(MySqlConnection connection, CommandType commandType, string commandText, params MySqlParameter[] commandParameters)
    {
        MySqlCommand command = new MySqlCommand();
        DAL.PrepareCommand(command, connection, (MySqlTransaction)null, commandType, commandText, commandParameters);
        object obj = command.ExecuteScalar();
        command.Parameters.Clear();
        return obj;
    }

    public static object ExecuteScalar(MySqlConnection connection, string spName, params object[] parameterValues)
    {
        if (parameterValues == null || parameterValues.Length <= 0)
            return DAL.ExecuteScalar(connection, CommandType.StoredProcedure, spName);
        MySqlParameter[] spParameterSet = DALParameterCache.GetSpParameterSet(connection.ConnectionString, spName);
        DAL.AssignParameterValues(spParameterSet, parameterValues);
        return DAL.ExecuteScalar(connection, CommandType.StoredProcedure, spName, spParameterSet);
    }

    public static object ExecuteScalar(MySqlTransaction transaction, CommandType commandType, string commandText)
    {
        return DAL.ExecuteScalar(transaction, commandType, commandText, (MySqlParameter[])null);
    }

    public static object ExecuteScalar(MySqlTransaction transaction, CommandType commandType, string commandText, params MySqlParameter[] commandParameters)
    {
        MySqlCommand command = new MySqlCommand();
        DAL.PrepareCommand(command, transaction.Connection, transaction, commandType, commandText, commandParameters);
        object obj = command.ExecuteScalar();
        command.Parameters.Clear();
        return obj;
    }

    public static object ExecuteScalar(MySqlTransaction transaction, string spName, params object[] parameterValues)
    {
        if (parameterValues == null || parameterValues.Length <= 0)
            return DAL.ExecuteScalar(transaction, CommandType.StoredProcedure, spName);
        MySqlParameter[] spParameterSet = DALParameterCache.GetSpParameterSet(transaction.Connection.ConnectionString, spName);
        DAL.AssignParameterValues(spParameterSet, parameterValues);
        return DAL.ExecuteScalar(transaction, CommandType.StoredProcedure, spName, spParameterSet);
    }

    public static XmlReader ExecuteXmlReader(MySqlConnection connection, CommandType commandType, string commandText)
    {
        return DAL.ExecuteXmlReader(connection, commandType, commandText, (MySqlParameter[])null);
    }

    public static XmlReader ExecuteXmlReader(MySqlConnection connection, CommandType commandType, string commandText, params MySqlParameter[] commandParameters)
    {
        MySqlCommand command = new MySqlCommand();
        DAL.PrepareCommand(command, connection, (MySqlTransaction)null, commandType, commandText, commandParameters);
        XmlReader xmlReader = null; //command.ExecuteXmlReader();
        command.Parameters.Clear();
        return xmlReader;
    }

    public static XmlReader ExecuteXmlReader(MySqlConnection connection, string spName, params object[] parameterValues)
    {
        if (parameterValues == null || parameterValues.Length <= 0)
            return DAL.ExecuteXmlReader(connection, CommandType.StoredProcedure, spName);
        MySqlParameter[] spParameterSet = DALParameterCache.GetSpParameterSet(connection.ConnectionString, spName);
        DAL.AssignParameterValues(spParameterSet, parameterValues);
        return DAL.ExecuteXmlReader(connection, CommandType.StoredProcedure, spName, spParameterSet);
    }

    public static XmlReader ExecuteXmlReader(MySqlTransaction transaction, CommandType commandType, string commandText)
    {
        return DAL.ExecuteXmlReader(transaction, commandType, commandText, (MySqlParameter[])null);
    }

    public static XmlReader ExecuteXmlReader(MySqlTransaction transaction, CommandType commandType, string commandText, params MySqlParameter[] commandParameters)
    {
        MySqlCommand command = new MySqlCommand();
        DAL.PrepareCommand(command, transaction.Connection, transaction, commandType, commandText, commandParameters);
        XmlReader xmlReader = null; //command.ExecuteXmlReader();
        command.Parameters.Clear();
        return xmlReader;
    }

    public static XmlReader ExecuteXmlReader(MySqlTransaction transaction, string spName, params object[] parameterValues)
    {
        if (parameterValues == null || parameterValues.Length <= 0)
            return DAL.ExecuteXmlReader(transaction, CommandType.StoredProcedure, spName);
        MySqlParameter[] spParameterSet = DALParameterCache.GetSpParameterSet(transaction.Connection.ConnectionString, spName);
        DAL.AssignParameterValues(spParameterSet, parameterValues);
        return DAL.ExecuteXmlReader(transaction, CommandType.StoredProcedure, spName, spParameterSet);
    }

    private enum SqlConnectionOwnership
    {
        Internal,
        External,
    }

    #region Qasim Bajwa
    public static int ExecuteNonQuery_Test(MySqlTransaction transaction, CommandType commandType, string commandText, params MySqlParameter[] commandParameters)
    {
        int num = 0;
        try
        {

            MySqlCommand command = new MySqlCommand();
            DAL.PrepareCommand(command, transaction.Connection, transaction, commandType, commandText, commandParameters);
            //int num = command.ExecuteNonQuery();

            if (command.ExecuteNonQuery() != 1)
            {
                //transaction.Rollback();
                num = 0;
            }
            else { num = 1; }
            command.Parameters.Clear();

        }
        catch (Exception ex)
        {
            transaction.Rollback();
        }
        return num;
    }
    #endregion
}
public sealed class DALParameterCache
{
    private static Hashtable paramCache = Hashtable.Synchronized(new Hashtable());

    private DALParameterCache()
    {
    }

    private static MySqlParameter[] DiscoverSpParameterSet(string connectionString, string spName, bool includeReturnValueParameter)
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            using (MySqlCommand command = new MySqlCommand(spName, connection))
            {
                connection.Open();
                command.CommandType = CommandType.StoredProcedure;
                MySqlCommandBuilder.DeriveParameters(command);
                if (!includeReturnValueParameter)
                    command.Parameters.RemoveAt(0);
                MySqlParameter[] MySqlParameterArray = new MySqlParameter[command.Parameters.Count];
                command.Parameters.CopyTo((Array)MySqlParameterArray, 0);
                return MySqlParameterArray;
            }
        }
    }

    private static MySqlParameter[] CloneParameters(MySqlParameter[] originalParameters)
    {
        MySqlParameter[] MySqlParameterArray = new MySqlParameter[originalParameters.Length];
        int index = 0;
        for (int length = originalParameters.Length; index < length; ++index)
            MySqlParameterArray[index] = (MySqlParameter)((ICloneable)originalParameters[index]).Clone();
        return MySqlParameterArray;
    }

    public static void CacheParameterSet(string connectionString, string commandText, params MySqlParameter[] commandParameters)
    {
        string str = connectionString + ":" + commandText;
        DALParameterCache.paramCache[(object)str] = (object)commandParameters;
    }

    public static MySqlParameter[] GetCachedParameterSet(string connectionString, string commandText)
    {
        string str = connectionString + ":" + commandText;
        MySqlParameter[] originalParameters = (MySqlParameter[])DALParameterCache.paramCache[(object)str];
        if (originalParameters == null)
            return (MySqlParameter[])null;
        return DALParameterCache.CloneParameters(originalParameters);
    }

    public static MySqlParameter[] GetSpParameterSet(string connectionString, string spName)
    {
        return DALParameterCache.GetSpParameterSet(connectionString, spName, false);
    }

    public static MySqlParameter[] GetSpParameterSet(string connectionString, string spName, bool includeReturnValueParameter)
    {
        string str = connectionString + ":" + spName + (includeReturnValueParameter ? ":include ReturnValue Parameter" : "");
        return DALParameterCache.CloneParameters((MySqlParameter[])DALParameterCache.paramCache[(object)str] ?? (MySqlParameter[])(DALParameterCache.paramCache[(object)str] = (object)DALParameterCache.DiscoverSpParameterSet(connectionString, spName, includeReturnValueParameter)));
    }
    public static void MasterDetailEntry(DataSet ds)
    {
        using (var con = DAL.GetConnection())
        {
            MySqlCommand cmd = null;
            MySqlTransaction transaction = con.BeginTransaction();
            try
            {
                foreach (DataTable dt in ds.Tables)
                {
                    List<string> colNames = new List<string>();
                    colNames = dt.Columns.OfType<DataColumn>().Select(a => a.ColumnName).ToList();


                    StringBuilder queryColumnsList = new StringBuilder();
                    StringBuilder sqlVariableList = new StringBuilder();
                    queryColumnsList.Append("(");
                    sqlVariableList.Append("(");
                    for (int i = 0; i < colNames.Count; i++)
                    {
                        queryColumnsList.Append(colNames[i]);
                        sqlVariableList.Append("@" + colNames[i]);

                        if (i + 1 < colNames.Count)
                        {
                            queryColumnsList.Append(",");
                            sqlVariableList.Append(",");
                        }
                    }
                    queryColumnsList.Append(")");
                    sqlVariableList.Append(")");


                    foreach (DataRow dr in dt.Rows)
                    {

                        var parameters = dt.Columns.OfType<DataColumn>()
                                        .Select((a, index) => new MySqlParameter("@" + a.ColumnName, dr[index] ?? DBNull.Value))
                                        .ToArray();
                        using (cmd = con.CreateCommand())
                        {
                            cmd.Connection = con;
                            cmd.Transaction = transaction;
                            cmd.CommandText = string.Format("insert into {0} {1} values {2}", dt.TableName, queryColumnsList, sqlVariableList);
                            cmd.Parameters.AddRange(parameters);
                            cmd.ExecuteNonQuery();

                        }


                    }

                }
                transaction.Commit();

            }
            catch (Exception ex)
            {
                if (transaction != null)
                {
                    if (transaction.Connection != null)
                        if (transaction.Connection.State == ConnectionState.Open)
                            transaction.Rollback();
                    throw new Exception(ex.Message);

                }
            }
            finally
            {
                transaction = null;
            }


        }

    }

}

