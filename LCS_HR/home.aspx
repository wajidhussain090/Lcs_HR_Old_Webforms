<%@ Page Title="LCS - HR" Language="C#" AutoEventWireup="true" CodeFile="home.aspx.cs" Inherits="_Default" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script>
		debugger;
		var ExtrasData = <%= extrasChartData %>;
		var DeductionsData = <%= deductionChartData %>;
window.onload = function () {

var options = {
	animationEnabled: true,  
	title:{
		text: "Extras"
	},
	axisY: {
		title: "Amount",
		
	},
	data: [{
		yValueFormatString: "#,###",

		type: "spline",
		dataPoints: [
			
            { label: ExtrasData[0].MM, y: ExtrasData[0].Extras },
            { label: ExtrasData[1].MM, y: ExtrasData[1].Extras },
            { label: ExtrasData[2].MM, y: ExtrasData[2].Extras },
            { label: ExtrasData[3].MM, y: ExtrasData[3].Extras },
            { label: ExtrasData[4].MM, y: ExtrasData[4].Extras },
            { label: ExtrasData[5].MM, y: ExtrasData[5].Extras },

		]
	}]
    };

    var chart = new CanvasJS.Chart("chartContainerDeduction", {
        animationEnabled: true,
        theme: "light2", // "light1", "light2", "dark1", "dark2"
        title: {
            text: "Deductions"
        },
        axisY: {
            title: "Amount"
        },
        data: [{
            type: "column",
            yValueFormatString: "#,###",
            showInLegend: true,
            legendMarkerColor: "grey",
            legendText: "Month Wise",
            dataPoints: [
                { label: DeductionsData[0].MM, y: DeductionsData[0].Deduction },
                { label: DeductionsData[1].MM, y: DeductionsData[1].Deduction },
                { label: DeductionsData[2].MM, y: DeductionsData[2].Deduction },
                { label: DeductionsData[3].MM, y: DeductionsData[3].Deduction },
                { label: DeductionsData[4].MM, y: DeductionsData[4].Deduction },
                { label: DeductionsData[5].MM, y: DeductionsData[5].Deduction },
              
              
            ]
        }]
    });
chart.render();



    $("#chartContainerExtras").CanvasJSChart(options);
    $("#chartContainerDeduction").CanvasJSChart(chart);

}
    </script>
</asp:Content>
<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <%--        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnShowMsg" EventName="Click" />
        </Triggers>--%>
        <ContentTemplate>
			<div class="container">
                <div class="row">
                    <div class="col-md-12">
                        	<div id="imgLeopard"  runat="server">
					      <div class="col-md-offset-2" >
                        <asp:Image ID="Image1" runat="server" ImageUrl="~/images/lcs_trans.png" />
                        <b style="font-family:'Segoe UI';color: #262127;display: block;font-size: 40px;line-height: 50px;margin: 0;">Leopards HR Management System</b>
                       <%-- <P>Financial Year <% =this.fiscalrange() %></P>--%>
                        <b>Developed By : Leopards Courier Services Pvt Ltd.</b>
                    </div>
				</div>

				<div id="divDashboard" class="margin_top1"  runat="server">
					   <div class="col-md-5 shadow" >
						    <div id="chartContainerExtras" style="height: 300px; width: 100%;"></div>
			</div>

                    <div class="col-md-2" >
                        </div>

					<div class="col-md-5 shadow" >
                        <div id="chartContainerDeduction" style="height: 300px; width: 100%;"></div>
					</div>
				</div>
                    </div>
                </div>
			


			</div>
         
     
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress runat="server" ID="PageUpdateProgress" DisplayAfter="0" DynamicLayout="true"
        AssociatedUpdatePanelID="UpdatePanel1">
        <ProgressTemplate>
            <div class="bgTran"></div>
            <div class="Loading">Please Wait...  <i class="fa fa-cog fa-spin fa-2x"></i></div>
        </ProgressTemplate>

    </asp:UpdateProgress>





    <script src="js/canvasjs.min.js"></script>
</asp:Content>