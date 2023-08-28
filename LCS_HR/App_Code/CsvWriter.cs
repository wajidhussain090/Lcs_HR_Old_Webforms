using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;


/// <summary>
/// Summary description for CsvWriter
/// </summary>
public static class CsvWriter
{

    /// <summary>
    /// Writes DataTable to CSV File and returns file path.
    /// </summary>
    /// <param name="dt">DataTable to Convert</param>
    /// <param name="db_table">Datatable for validation (Fetched from database)</param>
    /// <returns>File Path of CSV File</returns>
        public static string ConvertDtToCsv(this DataTable dt,DataTable db_table,string FieldTerminator = "\t",string LineTerminator = "\n")
    {

        StringBuilder sb = new StringBuilder();

        foreach(DataRow row in dt.Rows)
        {

            List<string> fields = new List<string>();

            for(int colIndex = 0;colIndex < row.ItemArray.Count();colIndex++)
            {
                bool asDateAdded = false;
                DateTime tempTime = new DateTime();
                //List<string> timeChars = new List<string>() { 
                //"/","-",@"\"
                //};
                var field = row.ItemArray[colIndex];
                var colType = db_table.Columns[colIndex].DataType;
                if(colType == typeof(DateTime))
                {
                    if((!field.ToString().ContainsAny(@"\N")) && !string.IsNullOrEmpty(field.ToString()) && field.ToString().Length > 2)
                    {
                        if(DateTime.TryParse(field.ToString(),out tempTime))
                        {
                            asDateAdded = true;
                            fields.Add(tempTime.ToString("yyyy/MM/dd HH:mm:ss"));
                        }
                        else
                        {
                            string message = string.Format("Couldn't convert column '{0}' .Invalid data in row ;\n{1}",db_table.Columns[colIndex].ColumnName,string.Join("\t",row.ItemArray));
                            throw new ArgumentException(message);
                        }
                    }

                }

                if(!asDateAdded)
                {

                    if(colType == typeof(DateTime))
                    {
                        if(field == DBNull.Value || field.ToString() == @"\N" || field == null)
                        {
                            fields.Add(@"\N");
                        }

                        else
                        {

                            //    fields.Add(tempTime.ToString("yyyy/MM/dd HH:mm:ss"));
                            throw new ArgumentException("Error Converting DateTime,Column : " + db_table.Columns[colIndex].ColumnName);
                        }

                    }
                    else if(field == DBNull.Value)
                    {
                        fields.Add(@"\N");
                    }
                    else
                    {
                        fields.Add(field.ToString());
                    }
                }
            }
            //foreach(object field in row.ItemArray)
            //{
            //    bool asDateAdded = false;
            //    DateTime tempTime = new DateTime();
            //    List<string> timeChars = new List<string>() { 
            //    "/","-",@"\"
            //    };
            //    if(field.ToString().ContainsAny(timeChars.ToArray()))
            //    {
            //        if(!DateTime.TryParse(field.ToString(),System.Globalization.CultureInfo.GetCultureInfo("en-us"),System.Globalization.DateTimeStyles.AssumeLocal,out tempTime))
            //        {
            //            if(!DateTime.TryParse(field.ToString(),System.Globalization.CultureInfo.GetCultureInfo("en-GB"),System.Globalization.DateTimeStyles.AssumeLocal,out tempTime))
            //            {

            //            }
            //            else
            //            {
            //                asDateAdded = true;
            //                fields.Add(tempTime.ToString("yyyy/MM/dd HH:mm:ss"));
            //            }
            //        }
            //        else
            //        {
            //            asDateAdded = true;
            //            fields.Add(tempTime.ToString("yyyy/MM/dd HH:mm:ss"));
            //        }
            //    }
                sb.Append(string.Join(FieldTerminator,fields));
            //    if(!asDateAdded)
            //    {

            //        if(field.GetType() == typeof(DateTime))
            //        {
            //            if(field == DBNull.Value)
            //            {
            //                fields.Add(@"\N");
            //            }
            //            else
            //            {

            //                fields.Add(tempTime.ToString("yyyy/MM/dd HH:mm:ss"));
            //            }

            //        }
            //        else if(field == DBNull.Value)
            //        {
            //            fields.Add(@"\N");
            //        }
            //        else
            //        {
            //            fields.Add(field.ToString());
            //        }
            //    }

            //}

                sb.Append(LineTerminator);
        }

        string filePath = Path.Combine(Path.GetTempPath(),Path.GetFileNameWithoutExtension(Path.GetTempFileName()) + ".csv");

        File.WriteAllText(filePath,sb.ToString());
        return filePath;

    }

    /// <summary>
    /// Writes DataTable to Csv File and returns file path.
    /// </summary>
    /// <param name="dt">DataTable to Convert</param>
    /// <returns>File Path of CSV File</returns>
        public static string ConvertDtToCsv(this DataTable dt,string FieldTerminator = "\t",string LineTerminator = "\n")
    {

        StringBuilder sb = new StringBuilder();

        //IEnumerable<string> columnNames = dt.Columns.Cast<DataColumn>().
        //                                  Select(column => column.ColumnName);
        //sb.AppendLine(string.Join(",", columnNames));

        foreach(DataRow row in dt.Rows)
        {
            //IEnumerable<string> fields = row.ItemArray.Select(field =>
            //  string.Concat("\"", field.ToString().Replace("\"", "\"\""), "\""));
            //sb.AppendLine(string.Join("\t", fields));
            List<string> fields = new List<string>();//= row.ItemArray.Select(field =>
            //field.ToString());

            foreach(object field in row.ItemArray)
            {
                bool asDateAdded = false;
                DateTime tempTime = new DateTime();
                List<string> timeChars = new List<string>() { 
                "/","-",@"\"
                };
                if(field.ToString().ContainsAny(timeChars.ToArray()))
                {
                    if(!DateTime.TryParse(field.ToString(),System.Globalization.CultureInfo.GetCultureInfo("en-us"),System.Globalization.DateTimeStyles.AssumeLocal,out tempTime))
                    {
                        if(!DateTime.TryParse(field.ToString(),System.Globalization.CultureInfo.GetCultureInfo("en-GB"),System.Globalization.DateTimeStyles.AssumeLocal,out tempTime))
                        {

                        }
                        else
                        {
                            asDateAdded = true;
                            fields.Add(tempTime.ToString("yyyy/MM/dd HH:mm:ss"));
                        }
                    }
                    else
                    {
                        asDateAdded = true;
                        fields.Add(tempTime.ToString("yyyy/MM/dd HH:mm:ss"));
                    }
                }

                if(!asDateAdded)
                {

                    if(field.GetType() == typeof(DateTime))
                    {
                        if(field == DBNull.Value)
                        {
                            fields.Add(@"\N");
                        }
                        else
                        {

                            fields.Add(tempTime.ToString("yyyy/MM/dd HH:mm:ss"));
                        }

                    }
                    else if(field == DBNull.Value)
                    {
                        fields.Add(@"\N");
                    }
                    else
                    {
                        fields.Add(field.ToString());
                    }
                }

            }
                sb.Append(string.Join(FieldTerminator,fields));
                sb.Append(LineTerminator);
        }

        string filePath = Path.Combine(Path.GetTempPath(),Path.GetFileNameWithoutExtension(Path.GetTempFileName()) + ".csv");

        File.WriteAllText(filePath,sb.ToString());
        return filePath;

    }
}