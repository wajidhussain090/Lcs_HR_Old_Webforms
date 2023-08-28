using System;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace Telerik.Web.Examples.HtmlChart.ChartTypes.BarChart
{
    public partial class DefaultCS : System.Web.UI.Page
    {
        protected void Page_Load(object sender, System.EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //ComboBox datasources
                //LabelsPosition.DataSource = System.Enum.GetValues(typeof(Telerik.Web.UI.HtmlChart.BarColumnLabelsPosition));
                //LabelsPosition.DataBind();
                //LabelsPosition.SelectedIndex = 0;
            }
            else
            {
                ApplyConfiguratorsValues();
            }
        }
        private void ApplyConfiguratorsValues()
        {
            //BarSeries barSeries = BarChart.PlotArea.Series[0] as BarSeries;
            //if (barSeries != null)
            //{
            //    barSeries.Stacked = IsStacked.Checked;
            //    barSeries.LabelsAppearance.Position =
            //        (Telerik.Web.UI.HtmlChart.BarColumnLabelsPosition)Enum.Parse(typeof(Telerik.Web.UI.HtmlChart.BarColumnLabelsPosition), LabelsPosition.SelectedValue, true);

            //    double ChartGapParsed = 0;
            //    double.TryParse(ChartGap.Text, out ChartGapParsed);
            //    barSeries.Gap = ChartGapParsed;

            //    double ChartSpacingParsed = 0;
            //    double.TryParse(ChartSpacing.Text, out ChartSpacingParsed);
            //    barSeries.Spacing = ChartSpacingParsed;
            //}
        }
    }
}