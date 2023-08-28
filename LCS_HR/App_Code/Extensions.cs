using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Collections.Specialized;
using System.Text;
using System.Data;
using OfficeOpenXml;


public static class Extensions
{
    public static bool ContainsAny(this string haystack, params string[] needles)
    {
        foreach (string needle in needles)
        {
            if (haystack.Contains(needle))
                return true;
        }

        return false;
    }
    public static string ToNewLine(this string str)
    {
        return "+ chr(13) +'" + str + "'";
    }
    public static string ToSQuote(this string str)
    {
        return "'" + str + "'";
    }
    public static string ToDQuote(this string str)
    {
        return "\"" + str + "\"";
    }
    public static bool IsAny<T>(this IEnumerable<T> data)
    {
        return data != null && data.Any();
    }
    /// <summary>
    /// Sets TextBox's Text Property to Empty String.
    /// </summary>
    /// <param name="_textBox">TextBox</param>
    public static void Clear(this TextBox _textBox)
    {
        _textBox.Text = "";
    }
    /// <summary>
    /// Converts String to Title Case
    /// </summary>
    /// <param name="_string"></param>
    /// <returns>Converted String to Title Case</returns>
    public static string ToTitleCase(this string _string)
    {
        return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(_string);
    }
    public static void Redirect(this HttpResponse response, string url, string target, string windowFeatures)
    {

        if ((String.IsNullOrEmpty(target) || target.Equals("_self", StringComparison.OrdinalIgnoreCase)) && String.IsNullOrEmpty(windowFeatures))
        {
            response.Redirect(url);
        }
        else
        {
            Page page = (Page)HttpContext.Current.Handler;

            if (page == null)
            {
                throw new InvalidOperationException("Cannot redirect to new window outside Page context.");
            }
            url = page.ResolveClientUrl(url);

            string script;
            if (!String.IsNullOrEmpty(windowFeatures))
            {
                script = @"window.open(""{0}"", ""{1}"", ""{2}"");";
            }
            else
            {
                script = @"window.open(""{0}"", ""{1}"");";
            }
            script = String.Format(script, url, target, windowFeatures);
            ScriptManager.RegisterStartupScript(page, typeof(Page), "Redirect", script, true);
        }
    }

    /// <summary>
    /// Read All Bytes in the Source Stream
    /// </summary>
    /// <param name="sourceStream">Input Stream</param>
    /// <returns>Byte Array of Data</returns>
    public static byte[] ReadAllBytes(this Stream sourceStream)
    {
        using (var memoryStream = new MemoryStream())
        {
            sourceStream.CopyTo(memoryStream);
            return memoryStream.ToArray();
        }
    }
    public static void Each<T>(this IEnumerable<T> ie, Action<T, int> action)
    {
        var i = 0;
        foreach (var e in ie) action(e, i++);
    }

    /// <summary>
    /// Returns a Valid File Name Excluding Invalid Characters with UnderScore
    /// </summary>
    /// <param name="_str">File Name</param>
    /// <returns>Valid File Name Excluding Invalid Characters with UnderScore</returns>
    public static string GetCustomFileName(this string _str)
    {

        StringBuilder sb = new StringBuilder();
        var invalidChars = Path.GetInvalidFileNameChars();
        foreach (char ch in _str)
        {
            if (invalidChars.Contains(ch) || ch == ' ')
            {
                sb.Append("_");
            }
            else
            {
                sb.Append(ch);
            }
        }

        return sb.ToString();
    }

    /// <summary>
    /// Returns Total No of Rows in the DataRowCollection which have not been deleted yet
    /// </summary>
    /// <param name="dt">DataRowCollection</param>
    /// <returns>Total No of Rows in the DataRowCollection which have not been deleted yet</returns>
    public static int CountUndeletedRows(this DataRowCollection dt)
    {
        int count = 0;

        if (dt == null)
        {
            return 0;
        }
        foreach (DataRow row in dt)
        {
            if (row.RowState != DataRowState.Deleted)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>
    /// Returns Total No of Rows in the DataRowCollection which have been Added
    /// </summary>
    /// <param name="dt">DataRowCollection</param>
    /// <returns>Total No of Rows in the DataRowCollection which have  been Added </returns>

    public static int CountAddedRows(this DataRowCollection dt)
    {
        int count = 0;

        if (dt == null)
        {
            return 0;
        }
        foreach (DataRow row in dt)
        {
            if (row.RowState == DataRowState.Added)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>
    /// Returns Total No of Rows in the DataRowCollection which have been Modified
    /// </summary>
    /// <param name="dt">DataRowCollection</param>
    /// <returns>Total No of Rows in the DataRowCollection which have  been Modified </returns>

    public static int CountUpdatedRows(this DataRowCollection dt)
    {
        int count = 0;

        if (dt == null)
        {
            return 0;
        }
        foreach (DataRow row in dt)
        {
            if (row.RowState != DataRowState.Deleted)
            {
                if (row.RowState== DataRowState.Modified)
                {
                    count++; 
                }
            }
        }

        return count;
    }

    /// <summary>
    /// Indicates whether the string is null or string.empty.
    /// </summary>
    /// <param name="_string">String</param>
    /// <returns>bool</returns>
    public static bool IsNullOrEmpty(this string _string)
    {
        return string.IsNullOrEmpty(_string);
    }

    /// <summary>
    /// Left of the first occurance of c
    /// </summary>
    /// <param name="src">The source string.</param>
    /// <param name="c">Return everything to the left of this character.</param>
    /// <returns>String to the left of c, or the entire string.</returns>
    public static string LeftOf(string src, char c)
    {
        string ret = src;
        int idx = src.IndexOf(c);
        if(idx != -1)
        {
            ret = src.Substring(0, idx);
        }
        return ret;
    }

    /// <summary>
    /// Left of the n'th occurance of c.
    /// </summary>
    /// <param name="src">The source string.</param>
    /// <param name="c">Return everything to the left n'th occurance of this character.</param>
    /// <param name="n">The occurance.</param>
    /// <returns>String to the left of c, or the entire string if not found or n is 0.</returns>
    public static string LeftOf(string src, char c, int n)
    {
        string ret = src;
        int idx = -1;
        while(n > 0)
        {
            idx = src.IndexOf(c, idx + 1);
            if(idx == -1)
            {
                break;
            }
            --n;
        }
        if(idx != -1)
        {
            ret = src.Substring(0, idx);
        }
        return ret;
    }

    /// <summary>
    /// Right of the first occurance of c
    /// </summary>
    /// <param name="src">The source string.</param>
    /// <param name="c">The search char.</param>
    /// <returns>Returns everything to the right of c, or an empty string if c is not found.</returns>
    public static string RightOf(string src, char c)
    {
        string ret = String.Empty;
        int idx = src.IndexOf(c);
        if(idx != -1)
        {
            ret = src.Substring(idx + 1);
        }
        return ret;
    }

    /// <summary>
    /// Right of the n'th occurance of c
    /// </summary>
    /// <param name="src">The source string.</param>
    /// <param name="c">The search char.</param>
    /// <param name="n">The occurance.</param>
    /// <returns>Returns everything to the right of c, or an empty string if c is not found.</returns>
    public static string RightOf(string src, char c, int n)
    {
        string ret = String.Empty;
        int idx = -1;
        while(n > 0)
        {
            idx = src.IndexOf(c, idx + 1);
            if(idx == -1)
            {
                break;
            }
            --n;
        }

        if(idx != -1)
        {
            ret = src.Substring(idx + 1);
        }

        return ret;
    }

    /// <summary>
    /// Returns everything to the left of the righmost char c.
    /// </summary>
    /// <param name="src">The source string.</param>
    /// <param name="c">The search char.</param>
    /// <returns>Everything to the left of the rightmost char c, or the entire string.</returns>
    public static string LeftOfRightmostOf(string src, char c)
    {
        string ret = src;
        int idx = src.LastIndexOf(c);
        if(idx != -1)
        {
            ret = src.Substring(0, idx);
        }
        return ret;
    }

    /// <summary>
    /// Returns everything to the right of the rightmost char c.
    /// </summary>
    /// <param name="src">The source string.</param>
    /// <param name="c">The seach char.</param>
    /// <returns>Returns everything to the right of the rightmost search char, or an empty string.</returns>
    public static string RightOfRightmostOf(string src, char c)
    {
        string ret = String.Empty;
        int idx = src.LastIndexOf(c);
        if(idx != -1)
        {
            ret = src.Substring(idx + 1);
        }
        return ret;
    }

    /// <summary>
    /// Returns everything between the start and end chars, exclusive.
    /// </summary>
    /// <param name="src">The source string.</param>
    /// <param name="start">The first char to find.</param>
    /// <param name="end">The end char to find.</param>
    /// <returns>The string between the start and stop chars, or an empty string if not found.</returns>
    public static string Between(string src, char start, char end)
    {
        string ret = String.Empty;
        int idxStart = src.IndexOf(start);
        if(idxStart != -1)
        {
            ++idxStart;
            int idxEnd = src.IndexOf(end, idxStart);
            if(idxEnd != -1)
            {
                ret = src.Substring(idxStart, idxEnd - idxStart);
            }
        }
        return ret;
    }

    /// <summary>
    /// Returns the number of occurances of "find".
    /// </summary>
    /// <param name="src">The source string.</param>
    /// <param name="find">The search char.</param>
    /// <returns>The # of times the char occurs in the search string.</returns>
    public static int Count(string src, char find)
    {
        int ret = 0;
        foreach(char s in src)
        {
            if(s == find)
            {
                ++ret;
            }
        }
        return ret;
    }

    /// <summary>
    /// Returns the rightmost char in src.
    /// </summary>
    /// <param name="src">The source string.</param>
    /// <returns>The rightmost char, or '\0' if the source has zero length.</returns>
    public static char Rightmost(string src)
    {
        char c = '\0';
        if(src.Length > 0)
        {
            c = src[src.Length - 1];
        }
        return c;
    }

    public static ExcelRange GetHeaderCell(this ExcelWorksheet ws)
    {

        return ws.Cells[1, 1];

    }

    public static string ToStringWithPadding(this object source,string format)
    {
        string retVal = string.Empty;
        if(!string.IsNullOrEmpty(source.ToString()))
        {
            if(!string.IsNullOrEmpty(format))
            {
                if(source.ToString().Length > format.Length)
                {
                    retVal = source.ToString();
                }
                else
                {
                    retVal = source.ToString().PadLeft(format.Length,format[0]);
                }
            }
        }
        return retVal;
    }
    public static string SubStringFromRight(this string _string,int NoCharsFromRight)
    {
        string str = "";
        if(NoCharsFromRight < 1)
        {
            return str;
        }
        if(!string.IsNullOrEmpty(_string))
        {
            str = _string.Trim();
            if(str.Length > NoCharsFromRight)
            {
                str = str.Substring(str.Length - NoCharsFromRight,NoCharsFromRight);
            }
        }
        return str;
    }
    public static string ToMonthName(this DateTime dateTime)
    {
        return CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(dateTime.Month);
    }
    public static string ToShortMonthName(this DateTime dateTime)
    {
        return CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(dateTime.Month);
    }     
    public static string ToCurrencyString(this string str)
    {
        string convertedStr=str;
        try
        {
            convertedStr=string.Format("{0:N}",decimal.Parse(str));
        }
        catch
        {
        }
        return convertedStr;
    }
}
