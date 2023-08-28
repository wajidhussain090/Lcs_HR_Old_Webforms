<%@ Page Language="C#" AutoEventWireup="true"  MasterPageFile="~/MasterPage.master" CodeFile="Assign_Multiple_Locations.aspx.cs" Inherits="Setup_Assign_Multiple_Locations" %>

<%--<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
        
</head>--%>
    <asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link type="text/css" href="../Css/treeview/css/jquery.tree-multiselect.min.css" rel="stylesheet" ></link>
    <script src="../Css/treeview/js/jquery-1.11.3.min.js"></script>
    <script src="../Css/treeview/js/jquery.tree-multiselect.min.js"></script>
    <script type="text/javascript">
        $(function () {


            var larray = [];
            larray = <%= Newtonsoft.Json.JsonConvert.SerializeObject(list.ToArray()) %> ;
            var abc = '';
            for (var i = 0; i < larray.length; i++) {
                abc += '<option value="' + larray[i].LocationId + '" data-section="' + larray[i].CountryName + '/' + larray[i].ZoneName + '/' + larray[i].CityName + '">' + larray[i].LocationName + '</option>';
                // alert(abc);
            }

            var rows = $(abc);
            debugger;
            $("#locationstree").append(rows);
            $("#locationstree").treeMultiselect({ searchable: true, startCollapsed: true });


            $('#txtEmployeeDescription').change(function () {
                var result = $('#txtEmployeeDescription').val().split('|');
                if (result != undefined)
                {
                    if (result.length == 2) {

                        $.ajax({
                            url: "../WebServices/GLService.asmx/EmployeeExists",
                            data: "{ 'description': '" + result[0].split('~')[1] +
                                "', 'id': '" + result[1] + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                if (data.d == '0') {
                                    $('#txtEmployeeCode').val('');
                                    $('#hfEmployeeCode').attr("Value", '');
                                    $('#txtEmployeeDescription').val('');

                                } else {
                                    debugger;




                                    $('#txtEmployeeDescription').val(result[0].split('~')[1]);
                                    $('#hfEmployeeCode').attr("Value", result[1].replace(/^0+/, ''))
                                    $('#txtEmployeeCode').val(result[1].replace(/^0+/, ''));
                                    //  $('#hfEmployeeCode').val(result[1].replace(/^0+/, ''));
                           
                                    $.ajax({
                                        type: "POST",
                                        url: "Assign_Multiple_Locations.aspx/GetLocations",
                                        data: JSON.stringify({ empNo: $('#txtEmployeeCode').val() }),
                                        contentType: "application/json; charset=utf-8",
                                        dataType: "json",
                                     
                                        success: function (res) {
                                            debugger;
                                            if (res.d != null && res.d != '') {
                                                $('.tree-multiselect').remove();
                                                $.each(res.d.split(','),
                                                    function (i, e) {
                                                        if (e) {
                                                            $("#locationstree option[value='" + e + "']").attr('selected', 'selected');

                                                        }
                                                    });
                                                $("#locationstree").treeMultiselect({ searchable: true, startCollapsed: true });
                                            }
                                           

                                        },
                                        failure: function (response) {
                                            $("#pnlmessage").html("<div class='error'><div class='message-box-wrap'><strong>Error! </strong>" + response.d.Result + "</div></div>");
                                        }
                                    });




                                }
                            }
                        });


                    }
                    //else {
                    //    var description = $('#txtEmployeeDescription').val();

                    //    if (description.indexOf('Use wildcard') == -1) {
                    //        $.ajax({
                    //            url: "../WebServices/GLService.asmx/EmployeeExists",
                    //            data: "{ 'description': '" + description +
                    //                "', 'id': '" + $('#txtEmployeeCode').val() + "' }",
                    //            dataType: "json",
                    //            type: "POST",
                    //            contentType: "application/json; charset=utf-8",
                    //            success: function (data) {
                    //                if (data.d == '0') {
                    //                    $('#txtEmployeeCode').val('');
                    //                    $('#hfEmployeeCode').attr("Value", '');
                    //                    $('#txtEmployeeDescription').val('');

                    //                }
                    //            }
                    //        });
                    //    } else {
                    //        $('#txtEmployeeCode').val('');
                    //        $('#hfEmployeeCode').attr("Value", '');
                    //        $('#txtEmployeeDescription').val('');

                    //    }
                    //}

                }
                else {
                    $('#txtEmployeeCode').val('');
                    $('#hfEmployeeCode').attr("Value", '');
                    $('#txtEmployeeDescription').val('');
                }
            });

            $("#btnAssignLoc").click(function () {
                debugger;
                var EmpNo = $("#txtEmployeeCode").val();
                var LocationIds = $('#locationstree').val();
                if (LocationIds == null || EmpNo == '')
                {
                    $("#pnlmessage").html("<div class='error'><div class='message-box-wrap'><strong>Error! </strong>Please Select Locations or Employee</div></div>");
                    return false;
                }
                $.ajax({
                    type: "POST",
                    url: "Assign_Multiple_Locations.aspx/SaveLocations",
                    data: JSON.stringify({ empNo: EmpNo, locIds: LocationIds }),
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: OnSuccess,
                   failure: function (response) {
                       $("#pnlmessage").html(  "<div class='error'><div class='message-box-wrap'><strong>Error! </strong>" + response.d.Result + "</div></div>");
                   }
               });

            //    return false;
            });

        });
    

        function OnSuccess(response) {
            debugger;
            if (response.d.Result == 'Save Successfully!') {
                $("#pnlmessage").html("<div class='success'><div class='message-box-wrap'><strong>Success! </strong>" + response.d.Result + "</div></div>");
            }
            else {
                $("#pnlmessage").html("<div class='error'><div class='message-box-wrap'><strong>Error! </strong>" + response.d.Result + "</div></div>");
            }
            //alert(response.d);
        }

   
    </script>

        <style>
            input[type="checkbox"] + label{
                background:none!important;
            }
           input[type='checkbox'] {opacity:1 !important;height: 13px !important;}
          
        </style>
        </asp:Content>
    <asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

          <asp:UpdatePanel ID="UpdatePanel1" runat="server">
   
        <ContentTemplate>
            <div class="content_fullwidth">
                <div id="pnlmessage"></div>
                <div style="margin-bottom: 20px;"></div>
                <div class="container">
                    <table id="Table1" runat="server" class="shadow backimage Maintabel">
                        <tr>
                            <td style="vertical-align: baseline;">
                                <fieldset>
                                    <legend>Entry</legend>

                                    <div class="row">
                                        <div class="col-md-3">
                                         
                                                   <asp:TextBox ClientIDMode="Static" ID="txtEmployeeDescription" runat="server" CssClass="req" Width="142px" AutoPostBack="false"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtEmployeeDescription" ServiceMethod="getemployeecitywise" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                                        TargetControlID="txtEmployeeDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                    <asp:TextBox ID="txtEmployeeCode" ClientIDMode="Static" runat="server" CssClass="req" Width="55px" Disabled="Disabled"></asp:TextBox>
                                                    <asp:HiddenField ClientIDMode="Static" ID="hfEmployeeCode" runat="server" />

                                

                                        </div>
                                   
                                              <div  class="col-md-9" style="overflow-y:scroll;height:300px !important;">
                                             <select id="locationstree"  multiple="multiple" name="LocationIds"> </select>
                                                 
                                        </div>
                                       
                                      

                                    </div>


                                 <%--   <table width="100%" border="0" cellpadding="0" cellspacing="2">
                                        <tbody>
                                            <tr>
                                        
                                                 <td>
                                                     
                      
            
                                                 </td>
                                            </tr>
                                        </tbody>
                                    </table>--%>
                                 
                                    <br />
                                    
                                </fieldset>
                                <div class="buttonWrapper">
                                    
                                 
                                
                                 <%--   <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />--%>
                                     <button type="button" id="btnAssignLoc">Assign Locations</button>
                                </div>
                            </td>
                        </tr>
                    </table>
                    <asp:UpdateProgress runat="server" ID="PageUpdateProgress" DisplayAfter="0" DynamicLayout="true"
                        AssociatedUpdatePanelID="UpdatePanel1">
                        <ProgressTemplate>
                            <div class="bgTran"></div>
                            <div class="Loading">Please Wait...  <i class="fa fa-cog fa-spin fa-2x"></i></div>
                        </ProgressTemplate>

                    </asp:UpdateProgress>
        </ContentTemplate>
  
    </asp:UpdatePanel>

















        
        </asp:Content>
<%--<body>
    <form id="form1" runat="server">
     
    </form>
</body>
</html>--%>
