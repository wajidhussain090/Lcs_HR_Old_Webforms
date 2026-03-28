<%@ Page Title="Employee Detail" Language="C#" AutoEventWireup="true" CodeFile="EmployeeDetail.aspx.cs" Inherits="EmployeeDetail" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>


<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="<%#ResolveUrl("../js/jquery.maskedinput.min.js")%>"></script>
    <script type="text/javascript" src="<%#ResolveUrl("../js/script.js")%>"></script>




    <style type="text/css">
        .MyTabStyle a {
            color: #555;
        }

        .MyTabStyle .ajax__tab_header {
            font-family: "Segoe UI";
            color: #555;
            font-size: 14px;
            font-weight: bold;
            display: block;
        }

            .MyTabStyle .ajax__tab_header .ajax__tab_outer {
                color: #555;
                padding-left: 10px;
                margin-right: 3px;
                border: 2px solid rgba(0, 0, 0, 0.3);
                box-shadow: 0 1px 4px rgba(0, 0, 0, 0.3), 0 0 40px rgba(0, 0, 0, 0.1) inset;
                border-radius: 4px;
            }

            .MyTabStyle .ajax__tab_header .ajax__tab_inner {
                border-color: 2px solid rgba(0, 0, 0, 0.3);
                color: #555;
                padding: 1px 8px 0px 0px;
            }

        .MyTabStyle .ajax__tab_hover .ajax__tab_outer {
            background-color: #f4f4f4;
        }

        .MyTabStyle .ajax__tab_hover .ajax__tab_inner {
            color: rgba(0, 0, 0, 0.3);
        }

        .MyTabStyle .ajax__tab_active .ajax__tab_outer {
            border-bottom-color: #ccc;
            background-color: #ccc;
        }

        .MyTabStyle .ajax__tab_active .ajax__tab_inner {
            color: #555;
            border-color: #333;
        }

        .MyTabStyle .ajax__tab_body {
            font-family: Segoe UI;
            font-size: 10pt;
            background-color: #fff;
            border-top-width: 0;
            border: solid 1px #d7d7d7;
            border-top-color: #ffffff;
        }

        .RadUpload {
            width: 0px !important;
        }
    </style>





    <script>
        $(function () {

            //$('#txtEmployeeDescription').blur(function () {
            //    var result = $('#txtEmployeeDescription').val().split('|');
            //    if (result != undefined) {
            //        if (result.length == 2) {

            //            $.ajax({
            //                url: "../WebServices/GLService.asmx/EmployeeExists",
            //                data: "{ 'description': '" + result[0].split('~')[1] +
            //                    "', 'id': '" + result[1] + "' }",
            //                dataType: "json",
            //                type: "POST",
            //                contentType: "application/json; charset=utf-8",
            //                success: function (data) {
            //                    if (data.d == '0') {
            //                        $('#txtEmployeeCode').val('');
            //                        $('#txtEmployeeDescription').val('');

            //                    } else {
            //                        $('#txtEmployeeDescription').val(result[0].split('~')[1]);
            //                        $('#txtEmployeeCode').val(result[1]);

            //                }
            //            }
            //        });


            //    }
            //    else {
            //        var description = $('#txtEmployeeDescription').val();

            //        if (description.indexOf('Use wildcard') == -1) {
            //            $.ajax({
            //                url: "../WebServices/GLService.asmx/EmployeeExists",
            //                data: "{ 'description': '" + description +
            //                    "', 'id': '" + $('#txtEmployeeCode').val() + "' }",
            //                dataType: "json",
            //                type: "POST",
            //                contentType: "application/json; charset=utf-8",
            //                success: function (data) {
            //                    if (data.d == '0') {
            //                        $('#txtEmployeeCode').val('');
            //                        $('#txtEmployeeDescription').val('');

            //                    }
            //                }
            //            });
            //        } else {
            //            $('#txtEmployeeCode').val('');
            //            $('#txtEmployeeDescription').val('');

            //        }
            //    }

            //}
            //else {
            //    $('#txtEmployeeCode').val('');
            //    $('#txtEmployeeDescription').val('');
            //}
            //});


            $('#txtEmployeeDescription').change(function () {
                var result = $('#txtEmployeeDescription').val().split('|');
                if (result != undefined) {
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
                                    debugger
                                    $('#txtEmployeeDescription').val(result[0].split('~')[1]);
                                    $('#hfEmployeeCode').attr("Value", result[1].replace(/^0+/, ''))
                                    $('#txtEmployeeCode').val(result[1].replace(/^0+/, ''));
                                    //  $('#hfEmployeeCode').val(result[1].replace(/^0+/, ''));

                                }
                            }
                        });


                    }
                    else {
                        var description = $('#txtEmployeeDescription').val();

                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/EmployeeExists",
                                data: "{ 'description': '" + description +
                                    "', 'id': '" + $('#txtEmployeeCode').val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {
                                    if (data.d == '0') {
                                        $('#txtEmployeeCode').val('');
                                        $('#hfEmployeeCode').attr("Value", '');
                                        $('#txtEmployeeDescription').val('');

                                    }
                                }
                            });
                        } else {
                            $('#txtEmployeeCode').val('');
                            $('#hfEmployeeCode').attr("Value", '');
                            $('#txtEmployeeDescription').val('');

                        }
                    }

                }
                else {
                    $('#txtEmployeeCode').val('');
                    $('#hfEmployeeCode').attr("Value", '');
                    $('#txtEmployeeDescription').val('');
                }
            });


        });

        $(window).on('load', function () {

            $("#ContentPlaceHolder1_MainTabContainer_tab1_AutoCompleteExtender2_completionListElem").css({ "visibility": "hidden", "display": "none" });
        });





    </script>


</asp:Content>


<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">

        <ContentTemplate>
            <div class="content_fullwidth">
                <div id="pnlmessage" runat="server">
                </div>
                <div style="margin-bottom: 20px;"></div>
                <div class="container">
                    <table id="Table1" runat="server" class="shadow backimage Maintabel">
                        <tr>

                            <td>
                                <cc1:TabContainer runat="server" ID="MainTabContainer" AutoPostBack="false" CssClass="MyTabStyle" ActiveTabIndex="0">
                                    <cc1:TabPanel ID="tab1" runat="server" HeaderText="Employee Personal Detail">

                                        <ContentTemplate>
                                            <table id="tablMainTab" runat="server" class="shadow backimage Maintabel">
                                                <tr runat="server">
                                                    <td runat="server">
                                                        <fieldset>
                                                            <table class="formTable" width="98%" border="0" cellpadding="0" cellspacing="5">
                                                                <tbody>
                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanEmployeeCode" class="heading_black_thin">Employee No</span>
                                                                        </td>
                                                                        <td style="width: 23%;">
                                                                            <asp:TextBox Width="200px" ID="tab1TxtEmployeeNo" runat="server" Text="Auto Generated" Enabled="False"></asp:TextBox>

                                                                        </td>





                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanAppointDate" class="heading_black_thin">Appoint Date</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtAppointDate" Width="200px" runat="server" ReadOnly="True" CssClass="req" />
                                                                            <cc1:CalendarExtender ID="tab1AppointDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar"
                                                                                TargetControlID="tab1TxtAppointDate" Enabled="True">
                                                                            </cc1:CalendarExtender>
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ErrorMessage="*" ControlToValidate="tab1TxtAppointDate" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" />
                                                                        </td>

                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanLeftDate" class="heading_black_thin">Left Date</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1txtLeftDate" Width="200px" runat="server" ReadOnly="True" Enabled="False" />
                                                                            <cc1:CalendarExtender ID="tab1LeftDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar"
                                                                                TargetControlID="tab1txtLeftDate" Enabled="True">
                                                                            </cc1:CalendarExtender>

                                                                        </td>

                                                                    </tr>
                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanName" class="heading_black_thin">Name</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtName" runat="server" Width="200px" CssClass="req"></asp:TextBox>
                                                                            <asp:RequiredFieldValidator ID="tab1RfvName" ErrorMessage="*" ControlToValidate="tab1TxtName" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" />
                                                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" TargetControlID="tab1TxtName" ValidChars=" ',.()[]-" FilterType="Custom, UppercaseLetters, LowercaseLetters" runat="server" Enabled="True"></cc1:FilteredTextBoxExtender>

                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanFatherName" class="heading_black_thin">Father/Husband</span>

                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtFatherName" Width="200px" runat="server" CssClass="req" />
                                                                            <asp:RequiredFieldValidator ID="tab1RfvFatheName" ErrorMessage="*" ControlToValidate="tab1TxtFatherName" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" />
                                                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="tab1TxtFatherName" ValidChars=" ',.()[]-" FilterType="Custom, UppercaseLetters, LowercaseLetters" runat="server" Enabled="True"></cc1:FilteredTextBoxExtender>


                                                                        </td>



                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanMaritalStatus" class="heading_black_thin">Marital Status</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="tab1DropDownMaritalStatus" runat="server" CssClass="ddl req" OnSelectedIndexChanged="tab1DropDownMaritalStatus_SelectedIndexChanged" AutoPostBack="True" Width="200px">
                                                                                <asp:ListItem Text="Please Select" Value="0" />
                                                                                <asp:ListItem Text="Single" Value="S" />
                                                                                <asp:ListItem Text="Married" Value="M" />
                                                                            </asp:DropDownList>
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator16" InitialValue="0" ErrorMessage="*" ControlToValidate="tab1DropDownMaritalStatus" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" Display="Dynamic" />

                                                                        </td>

                                                                    </tr>

                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanGender" class="heading_black_thin">Gender</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="tab1DropDownGender" Width="200px" runat="server" CssClass="ddl req">
                                                                                <asp:ListItem Text="Please Select" Value="0" />
                                                                                <asp:ListItem Text="Male" Value="M" />
                                                                                <asp:ListItem Text="Female" Value="F" />
                                                                            </asp:DropDownList>
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator18" InitialValue="0" ErrorMessage="*" ControlToValidate="tab1DropDownGender" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" />
                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanP_ADDRESS_1" class="heading_black_thin" title="Permanent Address">Current Address</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtPAddress1" Width="200px" runat="server" MaxLength="250" />
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ErrorMessage="*" ControlToValidate="tab1TxtPAddress1" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" />

                                                                        </td>

                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanBirthDate" class="heading_black_thin">Birth Date</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtBirthDate" Width="200px" ReadOnly="True" runat="server" CssClass="req" />
                                                                            <cc1:CalendarExtender ID="tab1BirthDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar"
                                                                                TargetControlID="tab1TxtBirthDate" Enabled="True">
                                                                            </cc1:CalendarExtender>
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator17" ErrorMessage="*" ControlToValidate="tab1TxtBirthDate" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" />
                                                                        </td>

                                                                    </tr>
                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanPCountry" class="heading_black_thin">Posting Country</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="tab1DropDownpPcountry" Width="200px" runat="server" OnSelectedIndexChanged="tab1DropDownpPcountry_SelectedIndexChanged" AutoPostBack="True" CssClass="ddl">
                                                                                <asp:ListItem Text="Please Select" Value="00" />
                                                                            </asp:DropDownList>
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" InitialValue="00" ErrorMessage="*" ControlToValidate="tab1DropDownpPcountry" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" Display="Dynamic" />

                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span class="heading_black_thin">Company</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="tab1DropDownpPCompany" Width="200px" runat="server" OnSelectedIndexChanged="tab1DropDownpPCompany_SelectedIndexChanged" AutoPostBack="True" CssClass="ddl">
                                                                                <asp:ListItem Text="Please Select" Value="0" />
                                                                            </asp:DropDownList>
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator12" InitialValue="0" ErrorMessage="*" ControlToValidate="tab1DropDownpPCompany" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" Display="Dynamic" />

                                                                        </td>



                                                                        <td class="fCaption" width="130px">
                                                                            <span class="heading_black_thin">Businness Unit</span>
                                                                        </td>

                                                                        <td>
                                                                            <asp:DropDownList ID="tab1DropDownDivision" runat="server" CssClass="ddl req" Width="200px"></asp:DropDownList>
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" InitialValue="0" ErrorMessage="*" ControlToValidate="tab1DropDownDivision" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" Display="Dynamic" />
                                                                        </td>
                                                                    </tr>

                                                                    <tr>

                                                                        <td class="fCaption" width="130px">
                                                                            <span class="heading_black_thin">Zone</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="tab1DropDownZone" runat="server" CssClass="ddl" Width="200px" AutoPostBack="True" OnSelectedIndexChanged="tab1DropDownZone_SelectedIndexChanged">
                                                                                <asp:ListItem Text="Please Select" Value="00" />
                                                                            </asp:DropDownList>
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator15" InitialValue="00" ErrorMessage="*" ControlToValidate="tab1DropDownZone" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" Display="Dynamic" />
                                                                        </td>

                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanPCity" class="heading_black_thin">Posting City</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="tab1DropDownPCity" runat="server" CssClass="ddl" Width="200px" AutoPostBack="True" OnSelectedIndexChanged="tab1DropDownPCity_SelectedIndexChanged">
                                                                                <asp:ListItem Text="Please Select" Value="00" />
                                                                            </asp:DropDownList>
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" InitialValue="00" ErrorMessage="*" ControlToValidate="tab1DropDownPCity" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" Display="Dynamic" />
                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span class="heading_black_thin">Location</span>
                                                                        </td>

                                                                        <td>
                                                                            <asp:DropDownList ID="tab1DropDownLocation" runat="server" CssClass="ddl req" Width="200px" OnSelectedIndexChanged="tab1DropDownLocation_SelectedIndexChanged"></asp:DropDownList>
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator110" InitialValue="0" ErrorMessage="*" ControlToValidate="tab1DropDownLocation" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" Display="Dynamic" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>


                                                                        <td class="fCaption" width="130px">
                                                                            <span class="heading_black_thin">Division</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="tab1DropDownBU" Width="200px" runat="server" OnSelectedIndexChanged="tab1DropDownBU_SelectedIndexChanged" AutoPostBack="True" CssClass="ddl">
                                                                                <asp:ListItem Text="Please Select" Value="0" />
                                                                            </asp:DropDownList>
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator13" InitialValue="0" ErrorMessage="*" ControlToValidate="tab1DropDownBU" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" Display="Dynamic" />

                                                                        </td>


                                                                        <td class="fCaption" width="130px">
                                                                            <span class="heading_black_thin">Department</span>
                                                                        </td>
                                                                        <td>

                                                                            <asp:DropDownList ID="tab1DropDownParentDepartment" runat="server" CssClass="ddl req" Width="200px" AutoPostBack="True" OnSelectedIndexChanged="tab1DropDownParentDepartment_SelectedIndexChanged">
                                                                                <asp:ListItem Text="Please Select" Value="00" />
                                                                            </asp:DropDownList>
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator14" InitialValue="00" ErrorMessage="*" ControlToValidate="tab1DropDownParentDepartment" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" Display="Dynamic" />
                                                                        </td>


                                                                        <td class="fCaption" width="130px">
                                                                            <span class="heading_black_thin" title="Employee current Department">Sub-Department</span>
                                                                        </td>
                                                                        <td>

                                                                            <asp:DropDownList ID="tab1DropDownDepartment" runat="server" CssClass="ddl req" Width="200px" AutoPostBack="True" OnSelectedIndexChanged="tab1DropDownDepartment_SelectedIndexChanged">
                                                                                <asp:ListItem Text="Please Select" Value="00" />
                                                                            </asp:DropDownList>
                                                                            <asp:RequiredFieldValidator ID="rfvtab1DropDownDepartment" InitialValue="00" ErrorMessage="*" ControlToValidate="tab1DropDownDepartment" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" Display="Dynamic" />
                                                                        </td>
                                                                    </tr>


                                                                    <tr>

                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanpPhone" class="heading_black_thin">Designation</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="tab1DropDowndesignation" runat="server" CssClass="ddl req" Width="200px">
                                                                                <asp:ListItem Text="Please Select" Value="00" />
                                                                            </asp:DropDownList>

                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" InitialValue="00" ErrorMessage="*" ControlToValidate="tab1DropDowndesignation" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" Display="Dynamic" />

                                                                        </td>

                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanEmployeeType" style="color:red" class="heading_black_thin">Employee Type</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList runat="server" ID="tab1DropDownEmployeeType" AutoPostBack="True" OnSelectedIndexChanged="tab1DropDownEmployeeType_SelectedIndexChanged" CssClass="ddl req" Width="200px">
                                                                            </asp:DropDownList>
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator19" InitialValue="00" ErrorMessage="*" ControlToValidate="tab1DropDownEmployeeType" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" Display="Dynamic" />



                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span class="heading_black_thin">Vendor</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList runat="server" ID="tab1DropDownvendor" CssClass="ddl" Width="200px"></asp:DropDownList>
                                                                        </td>




                                                                    </tr>



                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanTAddress1" class="heading_black_thin" title="Employee Temporary Department 1">Permanent Address 1</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtTAddress1" Width="200px" MaxLength="250" runat="server" />

                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanTAddress2" class="heading_black_thin" title="Employee Temporary Department 2">Permanent Address 2</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtTAddress2" Width="200px" runat="server" />
                                                                        </td>

                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanTCountry" class="heading_black_thin" title="Employee Temporary Country">Replace/New</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtCellContact2" Width="200px" runat="server" ClientIDMode="Static" Visible="False" />
                                                                            <asp:DropDownList ID="tab1DropDownreplacement" runat="server" CssClass="ddl req" Width="200px" OnSelectedIndexChanged="tab1DropDownreplacement_SelectedIndexChanged">
                                                                            </asp:DropDownList>

                                                                        </td>


                                                                    </tr>

                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanCellContact1" class="heading_black_thin" title="Mobile Phone #">Cell Contact 1</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtCellContact1" Width="200px" runat="server" ClientIDMode="Static" />
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ErrorMessage="*" ControlToValidate="tab1TxtCellContact1" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" />


                                                                        </td>


                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanEmergencyContactNo1" class="heading_black_thin" title="Emergency Contact #">E Contact No 1</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtEmergencyContactNo1" Width="200px" runat="server" />

                                                                        </td>
                                                                        <td class="fCaption" width="130">
                                                                            <span id="spanEmergencyContactNo2" width="100px" class="heading_black_thin" title="Emergency Contact #">E Contact No 2</span></td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtEmergencyContactNo2" Width="200px" runat="server" />

                                                                        </td>
                                                                    </tr>


                                                                    <tr>
                                                                        <td class="fCaption" width="130">
                                                                            <span id="spanNationality" class="heading_black_thin">Nationality</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtNationality" Width="200px" runat="server" CssClass="req" />
                                                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender23" TargetControlID="tab1TxtNationality" ValidChars=" '," FilterType="Custom, UppercaseLetters, LowercaseLetters" runat="server" Enabled="True"></cc1:FilteredTextBoxExtender>


                                                                        </td>
                                                                        <td class="fCaption" width="130">
                                                                            <span id="spanNIC" class="heading_black_thin" title="National Identity Card #">NIC No</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtNIC" Width="200px" runat="server" ClientIDMode="Static" />
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ErrorMessage="*" ControlToValidate="tab1TxtNIC" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" />
                                                                            <asp:Label ID="lbloldnic" runat="server" Visible="False"></asp:Label>
                                                                        </td>


                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanReligion" class="heading_black_thin">Relegion</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtRelegion" Width="200px" runat="server" CssClass="req" />
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator21" ErrorMessage="*" ControlToValidate="tab1TxtRelegion" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" />
                                                                        </td>


                                                                    </tr>

                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanNtnNo" class="heading_black_thin" title="National Tax Number">NTN No</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtNtnNo" Width="200px" runat="server" ClientIDMode="Static" />

                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanEobiNo" class="heading_black_thin" title="Employees Old-Age Benefits Institution No">EOBI No</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtEobiNo" Width="200px" runat="server" ClientIDMode="Static" />

                                                                        </td>

                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanBloodGroup" class="heading_black_thin">Blood Group</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtBloodGroup" Width="200px" runat="server" />
                                                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="tab1TxtNationality" ValidChars=" +-" FilterType="Custom, UppercaseLetters, LowercaseLetters" runat="server" Enabled="True"></cc1:FilteredTextBoxExtender>


                                                                        </td>
                                                                    </tr>

                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span class="heading_black_thin">Express Center</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtMotherTongue" Width="200px" runat="server" />

                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanMarriageDate" class="heading_black_thin">Marriage Date</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtMarriageDate" Width="200px" runat="server" ReadOnly="True" Enabled="False" />
                                                                            <cc1:CalendarExtender ID="tab1MarriageDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar"
                                                                                TargetControlID="tab1TxtMarriageDate" Enabled="True">
                                                                            </cc1:CalendarExtender>

                                                                        </td>

                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanEmployeeStatus" class="heading_black_thin" title="Yes / No i-e whether employee Salary Hold or not.">Generate Salary</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList runat="server" ID="tab1DropDowngeneratesalary" CssClass="ddl" Width="200px">
                                                                                <asp:ListItem Text="Yes" Value="Y" Selected="True" />
                                                                                <asp:ListItem Text="No" Value="N" />
                                                                            </asp:DropDownList>
                                                                        </td>

                                                                    </tr>

                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanEmailAddress" class="heading_black_thin">Personal Email Address</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtEmailAddress" runat="server" Width="200px" />

                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanMarkOfID" class="heading_black_thin" title="Mark of Identification">Mark Of ID</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtmarkOfId" Width="200px" runat="server" />
                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanEmployeePStatus"style="color:red" class="heading_black_thin">Is Permanent</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList runat="server" ID="ddlProbstatus" CssClass="ddl req" Width="200px">
                                                                                <asp:ListItem Text="Please Select" Value="0" Selected="True"  />
                                                                                <asp:ListItem Text="Permanent" Value="Y" />
                                                                                <asp:ListItem Text="On Probation" Value="N" />
                                                                                <asp:ListItem Text="Temporary" Value="T"/>
                                                                            </asp:DropDownList>
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator20" InitialValue="0" ErrorMessage="*" ControlToValidate="ddlProbstatus" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" />
                                                                        </td>

                                                                    </tr>
                                                                    <tr>
    <td class="fCaption" width="130px">
        <span id="spanPayrollType" class="heading_black_thin">Payroll Type</span>
    </td>
    <td>
        <asp:DropDownList ID="ddlPayrollType" runat="server" CssClass="ddl req">
             <asp:ListItem Text="Normal" Value="b'00000000'" />
            <asp:ListItem Text="Executive" Value="b'1'" />
           <%-- <asp:ListItem Text="Normal" Value="b'00000000'" />--%>
        </asp:DropDownList>
        
    </td>

                                                                        <td class="fCaption" width="130px">
                                                                            <span class="heading_black_thin">Line Manager</span>
                                                                        </td>
                                                                        <td>

                                                                            <asp:TextBox ClientIDMode="Static" ID="txtEmployeeDescription" runat="server" CssClass="req" Width="142px"></asp:TextBox>
                                                                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtEmployeeDescription" ServiceMethod="getemployeecitywise" CompletionSetCount="100"
                                                                                runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="False"
                                                                                ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                                                CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass" DelimiterCharacters="" Enabled="True">
                                                                            </cc1:AutoCompleteExtender>
                                                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                                                                TargetControlID="txtEmployeeDescription"
                                                                                WatermarkText="Use wildcard '%'"
                                                                                WatermarkCssClass="watermarked req" Enabled="True" />

                                                                            <asp:TextBox ID="txtEmployeeCode" ClientIDMode="Static" runat="server" CssClass="req" Width="55px" Disabled="Disabled"></asp:TextBox>
                                                                            <asp:HiddenField ClientIDMode="Static" ID="hfEmployeeCode" runat="server" />
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator10" ControlToValidate="txtEmployeeCode" ErrorMessage="*" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" Display="Dynamic" />




                                                                        </td>

                                                                        <td class="fCaption" width="130px">
                                                                            <span class="heading_black_thin">Job Mode</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList runat="server" ID="tab1DDLjobMode" CssClass="ddl req" Width="200px"></asp:DropDownList>
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" InitialValue="0" ErrorMessage="*" ControlToValidate="tab1DDLjobMode" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" Display="Dynamic" />
                                                                        </td>
                                                                    </tr>

                                                                    <tr>



                                                                        <td>
                                                                            <span id="spanTab1EmployeeAttandenceID" class="heading_black_thin">Comments</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtComments" Width="200px" runat="server" />


                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span class="heading_black_thin">Attendance Code</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1txtAttendenceCode" Width="200px" runat="server" CssClass="req" />

                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span class="heading_black_thin">Multiple Jobs</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtdualjobs" Width="200px" runat="server" Enabled="False" Font-Bold="True" />
                                                                            <asp:Label ID="lblglcode" runat="server" Visible="False"></asp:Label>
                                                                        </td>

                                                                    </tr>

                                                                    <tr>
                                                                        <td class="fCaption">
                                                                            <span id="lblSignature" class="heading_black_thin">Picture</span>
                                                                        </td>
                                                                        <td>

                                                                            <telerik:RadAsyncUpload ID="tab1ImgUploadSignature" runat="server" AllowedFileExtensions="jpeg,jpg,png"
                                                                                MaxFileInputsCount="1" MaxFileSize="<%$ AppSettings:GenDocSize %>" PostbackTriggers="tab1BtnSave,tab1BtnUpdate" TemporaryFileExpiration="00:04:00" ToolTip="File extension Supported are  (jpeg,jpg,png)" PersistConfiguration="True" UploadedFilesRendering="BelowFileInput"
                                                                                OnClientValidationFailed="validationFailed" InputSize="30" OnClientFileDropped="" OnClientFileSelected="" OnClientFilesSelected="">
                                                                                <FileFilters>
                                                                                    <telerik:FileFilter Description="Images(jpeg;jpg;png)" Extensions="jpeg,jpg,png" />
                                                                                </FileFilters>
                                                                            </telerik:RadAsyncUpload>

                                                                        </td>

                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanPassportNo" class="heading_black_thin">Khandan No</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1TxtPassportNo" Width="200px" runat="server" />
                                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" ErrorMessage="*" ControlToValidate="tab1TxtPassportNo" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" Display="Dynamic" />
                                                                            <asp:Label ID="lblkhandan" runat="server" Visible="False"></asp:Label>


                                                                        </td>



                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanTab1Comment" class="heading_black_thin">Employee Status</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtemployeestatus" Width="200px" runat="server" Enabled="False" Font-Bold="True" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanWalletNumber" class="heading_black_thin">Wallet Number</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab1txtWalletNumber" runat="server" Width="200px" />
                                                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1"
                                                                                ControlToValidate="tab1txtWalletNumber" runat="server"
                                                                                ErrorMessage="Only Numbers allowed" ForeColor="Red"
                                                                                ValidationExpression="\d+"></asp:RegularExpressionValidator>
                                                                        </td>
                                                                        <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;</td>
                                                                        <td>
                                                                            <img runat="server" id="imgSignature" width="100" height="100" />
                                                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</img></td>


                                                                    </tr>

                                                                    <tr id="trUploaderWalletNo" runat="server" visible="False">
                                                                        <td class="fCaption" runat="server">
                                                                            <span class="heading_black_thin">Bulk Uploader For WalletNo</span><br />
                                                                            <span>(Excel File In CSV)</span>
                                                                        </td>
                                                                        <td runat="server">

                                                                            <asp:FileUpload ID="bulkBindWalletNoFile" runat="server" />

                                                                        </td>
                                                                    </tr>


                                                              <tr>
           <td class="fCaption">
        <span class="heading_black_thin">Upload Bulk Employee Detail </span>
    </td>
    <td>
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
                <asp:Panel ID="pnlUploader" runat="server" Visible="true">
                    <asp:FileUpload ID="bulkEmployeedetailFile" runat="server" />
                    <%--<asp:Button ID="btnupdatesalarybreakups" runat="server" Text="Update Salary Breakups" OnClick="btnupdatesalarybreakups_Click" />--%>
                </asp:Panel>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnUpload" />
            </Triggers>
        </asp:UpdatePanel>
        <asp:Label ID="Label1" runat="server" ForeColor="Green" Visible="false" />


    </td>
</tr>




                                                                      <td colspan="2">
            <asp:Label ID="lblMessage" runat="server" ForeColor="Green" />
                                                                          </td>
        </td>
                                                 </tr>

                                                                </tbody>
                                                            </table>
                                                            <div class="buttonWrapper">
                                                                <asp:HiddenField ID="Editmode" Value="0" runat="server" />
                                                                <asp:Button ID="tab1BtnSave" runat="server" Text="Save" OnClick="tab1BtnSave_Click" ValidationGroup="tab1" />
                                                                <asp:Button ID="tab1BtnUpdate" runat="server" Text="Update" OnClick="tab1BtnUpdate_Click" ValidationGroup="tab1" style="height: 26px" />
                                                                <asp:Button ID="tab1BtnDelete" runat="server" Text="Delete" OnClick="tab1BtnDelete_Click" OnClientClick="return confirm('All Related records will be delete, Are you sure to delete?')" />
                                                                <asp:Button ID="tab1BtnReset" runat="server" Text="Reset" OnClick="tab1BtnReset_Click" />
                                                                <asp:Button ID="tabBtnBAck" runat="server" Text="Back" OnClick="tabBtnBAck_Click" />
                                                                <asp:Button ID="btnBulkUploadWalletNo" runat="server" Text="Bulk Insert WalletNo" OnClick="btnBulkUploadWalletNo_Click" />
                                                                 <asp:Button ID="btnUpload" runat="server" Text="BulkInsertion"  OnClick="btnBulkUpload_Click" />
                                                            </div>
                                                        </fieldset>
                                                    </td>

                                                </tr>
                                            </table>


                                        </ContentTemplate>

                                    </cc1:TabPanel>
                                    <cc1:TabPanel ID="tab2" runat="server" HeaderText="Employee Experience">
                                        <ContentTemplate>
                                            <table id="Table3" runat="server" class="shadow backimage Maintabel">
                                                <tr>
                                                    <td>
                                                        <fieldset>
                                                            <table class="formTable" width="98%" border="0" cellpadding="0" cellspacing="5">
                                                                <tbody>
                                                                    <tr>
                                                                        <td class="fCaption" width="200px">
                                                                            <span id="spanEmployeeCode2" class="heading_black_thin" title="Employee No">Employee No</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab2TxtEmployeeNo" runat="server" Width="200px" Text="Auto Generated" Enabled="False"></asp:TextBox>

                                                                        </td>
                                                                        <td class="fCaption" width="200px">
                                                                            <span id="spanOrganizationName" class="heading_black_thin" title="Organization or Company Name">Organization</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab2TxtOrganizationName" Width="200px" runat="server" CssClass="req" />
                                                                            <asp:RequiredFieldValidator ID="rfvTab2TxtOrganizationName" ErrorMessage="*" ControlToValidate="tab2TxtOrganizationName" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab2" Display="Dynamic" />

                                                                        </td>
                                                                        <td class="fCaption" width="200px">
                                                                            <span id="spanDesignation" class="heading_black_thin">Designation</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab2TxtDesignation" Width="200px" runat="server" CssClass="req" />
                                                                            <asp:RequiredFieldValidator ID="rfvTab2TxtDesignation" ErrorMessage="*" ControlToValidate="tab2TxtDesignation" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab2" Display="Dynamic" />
                                                                        </td>

                                                                    </tr>

                                                                    <tr>
                                                                        <td class="fCaption" width="200px">
                                                                            <span id="spanFromDate2" class="heading_black_thin">From Date</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab2TxtFromDate" Width="200px" runat="server"></asp:TextBox>
                                                                            <cc1:CalendarExtender ID="tab2FromDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar"
                                                                                TargetControlID="tab2TxtFromDate" Enabled="True">
                                                                            </cc1:CalendarExtender>
                                                                            <asp:RequiredFieldValidator ID="rfvTab2FromDate" ErrorMessage="*" ControlToValidate="tab2TxtFromDate" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab2" Display="Dynamic" />
                                                                        </td>
                                                                        <td class="fCaption" width="200px">
                                                                            <span id="spanToDate2" class="heading_black_thin">To Date</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab2TxtToDate" Width="200px" runat="server" ReadOnly="True" CssClass="req" />
                                                                            <cc1:CalendarExtender ID="tab2ToDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar"
                                                                                TargetControlID="tab2TxtToDate" Enabled="True">
                                                                            </cc1:CalendarExtender>
                                                                            <asp:RequiredFieldValidator ID="rfvTab2ToDate" ErrorMessage="*" ControlToValidate="tab2TxtToDate" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab2" Display="Dynamic" />

                                                                        </td>

                                                                        <td class="fCaption" width="200px">
                                                                            <span id="spanReasonForLeaving2" class="heading_black_thin" title="Reason for Leaving">Reason</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox runat="server" ID="tab2TxtReasonForLeaving" Width="200px" />

                                                                        </td>
                                                                    </tr>

                                                                    <tr>
                                                                        <td class="fCaption" width="200px">
                                                                            <span id="spanCommentsTab2" class="heading_black_thin">Comments</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab2TxtComments" Width="200px" runat="server" />

                                                                        </td>


                                                                    </tr>
                                                                </tbody>
                                                            </table>

                                                            <div class="buttonWrapper">
                                                                <asp:Button ID="btnAddValuesToGrid" runat="server" Text="Add To Grid" OnClick="btnAddValuesToGrid_Click" ValidationGroup="tab2" />

                                                            </div>
                                                            <table runat="server" class="shadow backimage Maintabel">
                                                                <tr runat="server">
                                                                    <td valign="top" width="100%" style="padding-right: 10px;" runat="server">


                                                                        <asp:GridView ID="tab2Dg1" runat="server" AutoGenerateColumns="False" OnPageIndexChanging="tab2Dg1_PageIndexChanging" Width="99%" ShowHeaderWhenEmpty="True" ShowFooter="True" CellPadding="5" CellSpacing="5" OnRowDataBound="tab2Dg1_RowDataBound">
                                                                            <HeaderStyle CssClass="listerheader" />
                                                                            <RowStyle CssClass="gridRow" />
                                                                            <AlternatingRowStyle CssClass="altrow" />
                                                                            <FooterStyle CssClass="grfooter" />
                                                                            <PagerStyle CssClass="gridfooter" />
                                                                            <Columns>
                                                                                <asp:TemplateField>
                                                                                    <ItemTemplate>
                                                                                        <asp:ImageButton ID="btndeletrow" runat="server" ToolTip="Delete" ImageUrl="~/images/delete.png" OnClick="btndeletrow_Click" />
                                                                                    </ItemTemplate>
                                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                                </asp:TemplateField>

                                                                                <asp:TemplateField HeaderText="Organization Name" SortExpression="OrganizationName">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblOrganizationName" runat="server" Text='<%#Eval("OrganizationName") %>' Visible="TRUE"></asp:Label>
                                                                                    </ItemTemplate>
                                                                                    <FooterStyle HorizontalAlign="Left" />
                                                                                    <HeaderStyle HorizontalAlign="Left" />
                                                                                    <ItemStyle HorizontalAlign="Left" />
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Designation" SortExpression="Designation">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblDesignation" runat="server" Text='<%#Eval("Designation") %>' Visible="TRUE"></asp:Label>
                                                                                    </ItemTemplate>
                                                                                    <FooterStyle HorizontalAlign="Left" />
                                                                                    <HeaderStyle HorizontalAlign="Left" />
                                                                                    <ItemStyle HorizontalAlign="Left" />
                                                                                </asp:TemplateField>

                                                                                <asp:TemplateField HeaderText="From Date" SortExpression="FromDate">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblFromDate" runat="server" Text='<%#Eval("FromDate") %>' Visible="TRUE"></asp:Label>
                                                                                    </ItemTemplate>
                                                                                    <FooterStyle HorizontalAlign="Left" />
                                                                                    <HeaderStyle HorizontalAlign="Left" />
                                                                                    <ItemStyle HorizontalAlign="Left" />
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="To Date" SortExpression="ToDate">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblToDate" runat="server" Text='<%#Eval("ToDate") %>'></asp:Label>
                                                                                    </ItemTemplate>

                                                                                    <FooterStyle HorizontalAlign="Left" />
                                                                                    <HeaderStyle HorizontalAlign="Left" />
                                                                                    <ItemStyle HorizontalAlign="Left" />

                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Leaving Reason" SortExpression="ReasonForLeaving">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblReasonForLeaving" runat="server" Text='<%#Eval("ReasonForLeaving") %>'></asp:Label>
                                                                                    </ItemTemplate>
                                                                                    <FooterStyle HorizontalAlign="Left" />
                                                                                    <HeaderStyle HorizontalAlign="Left" />
                                                                                    <ItemStyle HorizontalAlign="Left" />
                                                                                </asp:TemplateField>

                                                                                <asp:TemplateField HeaderText="Comments" SortExpression="Comments">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblGridComments" runat="server" Text='<%#Eval("Comments") %>'></asp:Label>
                                                                                    </ItemTemplate>
                                                                                    <FooterStyle HorizontalAlign="Left" />
                                                                                    <HeaderStyle HorizontalAlign="Left" />
                                                                                    <ItemStyle HorizontalAlign="Left" />
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Download" SortExpression="Download" HeaderStyle-HorizontalAlign="Left"
                                                                                    FooterStyle-HorizontalAlign="left">
                                                                                    <ItemTemplate>

                                                                                        <asp:ImageButton ID="tabExperiencelnkDownload" runat="server" Text='Download' OnClick="tabExperiencelnkDownload_Click" ImageUrl="~/images/downloads.png" Visible='<%#Convert.ToInt16(Eval("hasFile")==DBNull.Value?0:Eval("hasFile"))==1 %>' />

                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField Visible="false">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblPicFlag" runat="server" Text='<%#Eval("picFlag") %>'></asp:Label>
                                                                                        <asp:Label ID="lblSno" runat="server" Text='<%#Eval("sno")%>'></asp:Label>

                                                                                    </ItemTemplate>

                                                                                </asp:TemplateField>

                                                                            </Columns>
                                                                        </asp:GridView>
                                                                    </td>

                                                                </tr>
                                                            </table>


                                                            <div class="buttonWrapper">
                                                                <asp:HiddenField ID="HiddenField2" Value="0" runat="server" />
                                                                <asp:Button ID="tb2BtnSave" runat="server" Text="Save" OnClick="tb2BtnSave_Click" />
                                                                <asp:Button ID="tb2BtnUpdate" runat="server" Text="Update" OnClick="tb2BtnUpdate_Click" />
                                                                <asp:Button ID="tb2BtnDelete" runat="server" Text="Delete" OnClick="tb2BtnDelete_Click" OnClientClick="return confirm('Do you want to delete?')" />
                                                                <asp:Button ID="tb2BtnReset" runat="server" Text="Reset" OnClick="tb2BtnReset_Click" />
                                                                <asp:Button ID="tb2BtnBack" runat="server" Text="Back" OnClick="tb2BtnBack_Click" />
                                                            </div>
                                                        </fieldset>
                                                    </td>

                                                </tr>
                                            </table>


                                        </ContentTemplate>
                                    </cc1:TabPanel>
                                    <cc1:TabPanel ID="tab3" runat="server" HeaderText="Employee Education">
                                        <ContentTemplate>
                                            <table id="tableEducation" runat="server" class="shadow backimage Maintabel">
                                                <tr runat="server">
                                                    <td runat="server">
                                                        <fieldset>
                                                            <table class="formTable" width="98%" border="0" cellpadding="0" cellspacing="5">
                                                                <tbody>

                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanEmployeeCode3" class="heading_black_thin">Employee No</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox Width="200px" ID="tab3TxtEmployeeNo" runat="server" Text="Auto Generated" Enabled="False"></asp:TextBox>

                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanDegreeTitle" class="heading_black_thin">Degree Title</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab3TxtDegreeTitile" Width="200px" runat="server" CssClass="req" />
                                                                            <asp:RequiredFieldValidator ID="rfvtab3TxtDegreeTitile" ErrorMessage="*" ControlToValidate="tab3TxtDegreeTitile" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab3" Display="Dynamic" />
                                                                        </td>

                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanArea" class="heading_black_thin" title="e.g IT,Business ,Marketing etc..">Area</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab3TxtArea" Width="200px" runat="server" />
                                                                            <asp:RequiredFieldValidator Display="Dynamic" ID="rfvtab3TxtArea" ErrorMessage="*" ControlToValidate="tab3TxtArea" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab3" />

                                                                        </td>

                                                                    </tr>

                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanInstitutionName" class="heading_black_thin">Institution Name</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab3TxtInstitutionName" runat="server" Width="200px" CssClass="req"></asp:TextBox>
                                                                            <asp:RequiredFieldValidator Display="Dynamic" ID="rfvtab3TxtInstitutionName" ErrorMessage="*" ControlToValidate="tab3TxtInstitutionName" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab3" />
                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanInstitutionType" class="heading_black_thin" title="e.g Engineering,Medical etc..">Institution Type</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab3TxtInstitutionType" Width="200px" runat="server" CssClass="req" />
                                                                            <asp:RequiredFieldValidator Display="Dynamic" ID="rfvtab3TxtInstitutionType" ErrorMessage="*" ControlToValidate="tab3TxtInstitutionType" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab3" />

                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanGrad" class="heading_black_thin" title="CGPA or Grade">Grade</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox runat="server" ID="tab3TxtGrade" Width="200px" MaxLength="15" />

                                                                        </td>
                                                                    </tr>

                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanStatus" class="heading_black_thin">Status</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab3TxtStatus" runat="server" Width="200px"></asp:TextBox>
                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanFromDate3" class="heading_black_thin">From Date</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab3TxtFromDate" Width="200px" runat="server" ReadOnly="True" CssClass="req" />
                                                                            <cc1:CalendarExtender ID="tab3FromDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar"
                                                                                TargetControlID="tab3TxtFromDate" Enabled="True">
                                                                            </cc1:CalendarExtender>
                                                                            <asp:RequiredFieldValidator Display="Dynamic" ID="rfvtab3TxtFromDate" ErrorMessage="*" ControlToValidate="tab3TxtFromDate" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab3" />
                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanToDate3" class="heading_black_thin">To Date</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab3TxtToDate" Width="200px" runat="server" ReadOnly="True" CssClass="req" />
                                                                            <cc1:CalendarExtender ID="tab3ToDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar"
                                                                                TargetControlID="tab3TxtToDate" Enabled="True">
                                                                            </cc1:CalendarExtender>
                                                                            <asp:RequiredFieldValidator Display="Dynamic" ID="rfvtab3TxtToDate" ErrorMessage="*" ControlToValidate="tab3TxtToDate" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab3" />

                                                                        </td>
                                                                    </tr>


                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanCountry3" class="heading_black_thin">Country</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="tab3DdlCountry" runat="server" OnSelectedIndexChanged="tab3DdlCountry_SelectedIndexChanged" AutoPostBack="True" Width="200px" CssClass="ddl">
                                                                                <asp:ListItem Text="Please Select" Value="00" />
                                                                            </asp:DropDownList>

                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanCity3" class="heading_black_thin">City</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="tab3DdlCity" runat="server" Width="200px" CssClass="ddl">
                                                                                <asp:ListItem Text="Please Select" Value="00" />
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanComments" class="heading_black_thin">Comments</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox runat="server" ID="tab3TxtComments" Width="200px" />
                                                                            <asp:HiddenField ID="indexno" Value="0" runat="server" />

                                                                        </td>
                                                                    </tr>

                                                                </tbody>
                                                            </table>

                                                            <div class="buttonWrapper">
                                                                <asp:Button ID="tab3BtnAddValuesToGrid" runat="server" Text="Add To Grid" OnClick="tab3BtnAddValuesToGrid_Click" ValidationGroup="tab3" />

                                                            </div>
                                                            <table runat="server" class="shadow backimage Maintabel">
                                                                <tr runat="server">
                                                                    <td valign="top" width="100%" style="padding-right: 10px;" runat="server">


                                                                        <asp:GridView ID="tab3EducationGrid" runat="server" AutoGenerateColumns="False" OnPageIndexChanging="tab3EducationGrid_PageIndexChanging" Width="99%" ShowHeaderWhenEmpty="True" ShowFooter="True" CellPadding="5" CellSpacing="5" OnRowDataBound="tab3EducationGrid_RowDataBound">
                                                                            <HeaderStyle CssClass="listerheader" />
                                                                            <RowStyle CssClass="gridRow" />
                                                                            <AlternatingRowStyle CssClass="altrow" />
                                                                            <FooterStyle CssClass="grfooter" />
                                                                            <PagerStyle CssClass="gridfooter" />
                                                                            <Columns>
                                                                                <asp:TemplateField>
                                                                                    <ItemTemplate>
                                                                                        <asp:ImageButton ID="tab3EducationGridbtndeletrow" runat="server" ToolTip="Delete" ImageUrl="~/images/delete.png" OnClick="tab3EducationGridbtndeletrow_Click" RowIndex='<%# Container.DisplayIndex %>' />
                                                                                        <asp:ImageButton ID="tab3EducationGridbtneditrow" runat="server" ToolTip="Edit" ImageUrl="~/images/edit.png" OnClick="tab3EducationGridbtneditrow_Click" RowIndex='<%# Container.DisplayIndex %>' />
                                                                                    </ItemTemplate>
                                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                                </asp:TemplateField>

                                                                                <asp:TemplateField HeaderText="Degree Title" SortExpression="DegreeTitle">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblDegreeTitle" runat="server" Text='<%#Eval("DegreeTitle") %>' Visible="TRUE"></asp:Label>
                                                                                    </ItemTemplate>
                                                                                    <FooterStyle HorizontalAlign="Left" />
                                                                                    <HeaderStyle HorizontalAlign="Left" />
                                                                                    <ItemStyle HorizontalAlign="Left" />
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Area" SortExpression="Area">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblArea" runat="server" Text='<%#Eval("Area") %>' Visible="TRUE"></asp:Label>
                                                                                    </ItemTemplate>
                                                                                    <FooterStyle HorizontalAlign="Left" />
                                                                                    <HeaderStyle HorizontalAlign="Left" />
                                                                                    <ItemStyle HorizontalAlign="Left" />
                                                                                </asp:TemplateField>

                                                                                <asp:TemplateField HeaderText="Institution Name" SortExpression="InstitutionName">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblInstitutionName" runat="server" Text='<%#Eval("InstitutionName") %>'></asp:Label>
                                                                                    </ItemTemplate>
                                                                                    <FooterStyle HorizontalAlign="Left" />
                                                                                    <HeaderStyle HorizontalAlign="Left" />
                                                                                    <ItemStyle HorizontalAlign="Left" />
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField Visible="False">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblInstitutionType" runat="server" Text='<%#Eval("InstitutionType") %>' Visible="false"></asp:Label>
                                                                                        <asp:Label ID="lblCountryCode" runat="server" Text='<%#Eval("CountryCode") %>' Visible="false"></asp:Label>
                                                                                        <asp:Label ID="lblCityCode" runat="server" Text='<%#Eval("CityCode") %>' Visible="false"></asp:Label>
                                                                                        <asp:Label ID="lblComments" runat="server" Text='<%#Eval("Comments") %>' Visible="false"></asp:Label>
                                                                                    </ItemTemplate>
                                                                                    <FooterStyle HorizontalAlign="Left" />
                                                                                    <HeaderStyle HorizontalAlign="Left" />
                                                                                    <ItemStyle HorizontalAlign="Left" />
                                                                                </asp:TemplateField>

                                                                                <asp:TemplateField HeaderText="From Date" SortExpression="FromDate">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblFromDate" runat="server" Text='<%#Eval("FromDate") %>' Visible="TRUE"></asp:Label>
                                                                                    </ItemTemplate>
                                                                                    <FooterStyle HorizontalAlign="Left" />
                                                                                    <HeaderStyle HorizontalAlign="Left" />
                                                                                    <ItemStyle HorizontalAlign="Left" />
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="To Date" SortExpression="ToDate">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblToDate" runat="server" Text='<%#Eval("ToDate") %>'></asp:Label>
                                                                                    </ItemTemplate>

                                                                                    <FooterStyle HorizontalAlign="Left" />
                                                                                    <HeaderStyle HorizontalAlign="Left" />
                                                                                    <ItemStyle HorizontalAlign="Left" />

                                                                                </asp:TemplateField>

                                                                                <asp:TemplateField HeaderText="Grade/GPA" SortExpression="Grade">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblGrade" runat="server" Text='<%#Eval("Grade") %>'></asp:Label>
                                                                                    </ItemTemplate>
                                                                                    <FooterStyle HorizontalAlign="Left" />
                                                                                    <HeaderStyle HorizontalAlign="Left" />
                                                                                    <ItemStyle HorizontalAlign="Left" />
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Status" SortExpression="Status">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblStatus" runat="server" Text='<%#Eval("Status") %>'></asp:Label>
                                                                                    </ItemTemplate>
                                                                                    <FooterStyle HorizontalAlign="Left" />
                                                                                    <HeaderStyle HorizontalAlign="Left" />
                                                                                    <ItemStyle HorizontalAlign="Left" />
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Download" SortExpression="Download">
                                                                                    <ItemTemplate>

                                                                                        <asp:ImageButton ID="tabEducationlnkDownload" runat="server" Text='Download' OnClick="tabEducationlnkDownload_Click" ImageUrl="~/images/downloads.png" Visible='<%#Convert.ToInt16(Eval("hasFile")==DBNull.Value?0:Eval("hasFile"))==1 %>' />

                                                                                    </ItemTemplate>
                                                                                    <FooterStyle HorizontalAlign="Left" />
                                                                                    <HeaderStyle HorizontalAlign="Left" />
                                                                                    <ItemStyle HorizontalAlign="Left" />
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField Visible="False">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblPicFlag" runat="server" Text='<%#Eval("picFlag") %>'></asp:Label>
                                                                                        <asp:Label ID="lblSno" runat="server" Text='<%#Eval("sno")%>'></asp:Label>

                                                                                    </ItemTemplate>

                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                        </asp:GridView>
                                                                    </td>

                                                                </tr>
                                                            </table>


                                                            <div class="buttonWrapper">
                                                                <asp:HiddenField ID="HiddenField1" Value="0" runat="server" />
                                                                <asp:Button ID="tab3BtnSave" runat="server" Text="Save" OnClick="tab3BtnSave_Click" />
                                                                <asp:Button ID="tab3BtnUpdate" runat="server" Text="Update" OnClick="tab3BtnUpdate_Click" />
                                                                <asp:Button ID="tab3BtnDelete" runat="server" Text="Delete" OnClick="tab3BtnDelete_Click" OnClientClick="return confirm('Do you want to delete?')" />
                                                                <asp:Button ID="tab3BtnReset" runat="server" Text="Reset" OnClick="tab3BtnReset_Click" />
                                                                <asp:Button ID="tab3BtnBack" runat="server" Text="Back" OnClick="tab3BtnBack_Click" />
                                                            </div>
                                                        </fieldset>
                                                    </td>

                                                </tr>
                                            </table>


                                        </ContentTemplate>
                                    </cc1:TabPanel>
                                    <cc1:TabPanel ID="tab4" runat="server" HeaderText="Employee Medical">
                                        <ContentTemplate>
                                            <table id="tableMedical" runat="server" class="shadow backimage Maintabel">
                                                <tr>
                                                    <td>
                                                        <fieldset>
                                                            <table class="formTable" width="98%" border="0" cellpadding="0" cellspacing="5">
                                                                <tbody>

                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanEmployeeCode4" class="heading_black_thin">Employee No</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox Width="200px" ID="tab4TxtEmployeeNo" runat="server" Text="Auto Generated" Enabled="False"></asp:TextBox>

                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanDeaseasName" class="heading_black_thin">Disease Name</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab4TxtDiseaseName" Width="200px" runat="server" CssClass="req" />
                                                                            <asp:RequiredFieldValidator ID="rfvtab4TxtDiseaseName" ErrorMessage="*" ControlToValidate="tab4TxtDiseaseName" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="tab4" Display="Dynamic" />
                                                                        </td>

                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanDiagnosticDetail" class="heading_black_thin">Diagnostic Detail</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab4TxtDiagnosticDetail" Width="200px" runat="server" />
                                                                            <asp:RequiredFieldValidator Display="Dynamic" ID="rfvtab4TxtDiagnosticDetail" ErrorMessage="*" ControlToValidate="tab4TxtDiagnosticDetail" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="tab4" />
                                                                        </td>

                                                                    </tr>

                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanFromDate4" class="heading_black_thin">From Date</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab4TxtFromDate" Width="200px" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                                            <cc1:CalendarExtender ID="tab4FromDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar"
                                                                                TargetControlID="tab4TxtFromDate" Enabled="True">
                                                                            </cc1:CalendarExtender>
                                                                            <asp:RequiredFieldValidator Display="Dynamic" ID="rfvtab4TxtFromDate" ErrorMessage="*" ControlToValidate="tab4TxtFromDate" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="tab4" />
                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanToDate4" class="heading_black_thin">To Date</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab4TxtToDate" Width="200px" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                                            <cc1:CalendarExtender ID="tab4ToDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar"
                                                                                TargetControlID="tab4TxtToDate" Enabled="True">
                                                                            </cc1:CalendarExtender>
                                                                            <asp:RequiredFieldValidator Display="Dynamic" ID="rfvtab4TxtToDate" ErrorMessage="*" ControlToValidate="tab4TxtToDate" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="tab4" />

                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanHospitalName" class="heading_black_thin">Hospital Name</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab4TxtHospitalName" runat="server" Width="200px" CssClass="req"> </asp:TextBox>
                                                                            <asp:RequiredFieldValidator Display="Dynamic" ID="rfvtab4TxtHospitalName" ErrorMessage="*" ControlToValidate="tab4TxtHospitalName" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="tab4" />
                                                                        </td>

                                                                    </tr>


                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanDoctorName" class="heading_black_thin">Doctor Name</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab4TxtDoctorName" runat="server" Width="200px" CssClass="req"> </asp:TextBox>


                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanTreatmentDetail" class="heading_black_thin">Treatment Detail</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="tab4TxtTreatmentDetail" runat="server" Width="200px"> </asp:TextBox>

                                                                        </td>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanCurrentSituation" class="heading_black_thin">Current Situation</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox runat="server" ID="tab4TxtCurrentSituation" Width="200px" />

                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanComments4" class="heading_black_thin">Comments</span>
                                                                        </td>
                                                                        <td colspan="5">
                                                                            <asp:TextBox ID="tab4TxtComments" runat="server" Width="200px"> </asp:TextBox>
                                                                        </td>

                                                                    </tr>

                                                                </tbody>
                                                            </table>

                                                            <div class="buttonWrapper">
                                                                <asp:Button ID="tab4BtnAddValuesToGrid" runat="server" Text="Add To Grid" OnClick="tab4BtnAddValuesToGrid_Click" ValidationGroup="tab4" />

                                                            </div>
                                                            <table runat="server" class="shadow backimage Maintabel">
                                                                <tr>
                                                                    <td valign="top" width="100%" style="padding-right: 10px;">


                                                                        <asp:GridView ID="tab4MedicalGrid" runat="server" AutoGenerateColumns="false" OnPageIndexChanging="tab4MedicalGrid_PageIndexChanging" Width="99%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true" CellPadding="5" CellSpacing="5" OnRowDataBound="tab4MedicalGrid_RowDataBound">
                                                                            <HeaderStyle CssClass="listerheader" />
                                                                            <RowStyle CssClass="gridRow" />
                                                                            <AlternatingRowStyle CssClass="altrow" />
                                                                            <FooterStyle CssClass="grfooter" />
                                                                            <PagerStyle CssClass="gridfooter" />
                                                                            <Columns>
                                                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                                                    <ItemTemplate>
                                                                                        <asp:ImageButton ID="tab4MedicalGridbtndeletrow" runat="server" ToolTip="Delete" ImageUrl="~/images/delete.png" OnClick="tab4MedicalGridbtndeletrow_Click" RowIndex='<%#Container.DisplayIndex%>' />
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>

                                                                                <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Disease Name" SortExpression="DiseaseName" HeaderStyle-HorizontalAlign="Left"
                                                                                    FooterStyle-HorizontalAlign="left">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblDiseaseName" runat="server" Text='<%#Eval("DiseaseName") %>' Visible="TRUE"></asp:Label>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Diagnostic Detail" SortExpression="DiagnosticDetail" HeaderStyle-HorizontalAlign="Left"
                                                                                    FooterStyle-HorizontalAlign="left">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblDiagnosticDetail" runat="server" Text='<%#Eval("DiagnosticDetail") %>' Visible="TRUE"></asp:Label>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="From Date" SortExpression="FromDate" HeaderStyle-HorizontalAlign="Left"
                                                                                    FooterStyle-HorizontalAlign="left">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblFromDate" runat="server" Text='<%#Eval("FromDate") %>' Visible="TRUE"></asp:Label>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="To Date" SortExpression="ToDate" HeaderStyle-HorizontalAlign="Left"
                                                                                    FooterStyle-HorizontalAlign="left">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblToDate" runat="server" Text='<%#Eval("ToDate") %>'></asp:Label>
                                                                                    </ItemTemplate>

                                                                                </asp:TemplateField>

                                                                                <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Hospital Name" SortExpression="Checkup_HospitalName" HeaderStyle-HorizontalAlign="Left"
                                                                                    FooterStyle-HorizontalAlign="left">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblCheckup_HospitalName" runat="server" Text='<%#Eval("Checkup_HospitalName") %>'></asp:Label>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Download" SortExpression="Download" HeaderStyle-HorizontalAlign="Left"
                                                                                    FooterStyle-HorizontalAlign="left">
                                                                                    <ItemTemplate>

                                                                                        <asp:ImageButton ID="tabMedicallnkDownload" runat="server" Text='Download' OnClick="tabMedicallnkDownload_Click" ImageUrl="~/images/downloads.png" Visible='<%#Convert.ToInt16(Eval("hasFile")==DBNull.Value?0:Eval("hasFile"))==1 %>' />

                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField Visible="false">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblPicFlag" runat="server" Text='<%#Eval("picFlag") %>'></asp:Label>
                                                                                        <asp:Label ID="lblSno" runat="server" Text='<%#Eval("sno")%>'></asp:Label>

                                                                                    </ItemTemplate>

                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Left"
                                                                                    FooterStyle-HorizontalAlign="left" Visible="false">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblTreatmentDetail" runat="server" Text='<%#Eval("TreatmentDetail") %>' Visible="false"></asp:Label>
                                                                                        <asp:Label ID="lblCurrentSituation" runat="server" Text='<%#Eval("CurrentSituation") %>' Visible="false"></asp:Label>
                                                                                        <asp:Label ID="lblCheckup_DoctorName" runat="server" Text='<%#Eval("Checkup_DoctorName") %>' Visible="false"></asp:Label>
                                                                                        <asp:Label ID="lblComments" runat="server" Text='<%#Eval("Comments") %>' Visible="false"></asp:Label>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                        </asp:GridView>
                                                                    </td>

                                                                </tr>
                                                            </table>


                                                            <div class="buttonWrapper">
                                                                <asp:HiddenField ID="HiddenField3" Value="0" runat="server" />
                                                                <asp:Button ID="tab4BtnSave" runat="server" Text="Save" OnClick="tab4BtnSave_Click" />
                                                                <asp:Button ID="tab4BtnUpdate" runat="server" Text="Update" OnClick="tab4BtnUpdate_Click" Enabled="true" />
                                                                <asp:Button ID="tab4BtnDelete" runat="server" Text="Delete" OnClick="tab4BtnDelete_Click" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />
                                                                <asp:Button ID="tab4BtnReset" runat="server" Text="Reset" Enabled="true" OnClick="tab3BtnReset_Click" />
                                                                <asp:Button ID="tab4BtnBack" runat="server" Text="Back" Enabled="true" OnClick="tab3BtnBack_Click" />
                                                            </div>
                                                        </fieldset>
                                                    </td>

                                                </tr>
                                            </table>


                                        </ContentTemplate>
                                    </cc1:TabPanel>
                                    <cc1:TabPanel ID="tab5" runat="server" HeaderText="Supporting Documents">
                                        <ContentTemplate>
                                            <table id="tableSupporingDocuments" runat="server" class="shadow backimage Maintabel">
                                                <tr runat="server">
                                                    <td runat="server">
                                                        <fieldset>
                                                            <table class="formTable" width="98%" border="0" cellpadding="0" cellspacing="5">
                                                                <tbody>

                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="tabSupDocsSpanEmpNo" class="heading_black_thin">Employee No</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox Width="200px" ID="tabSupDocsTxtEmployeeNo" runat="server" Text="Auto Generated" Enabled="False"></asp:TextBox>

                                                                        </td>
                                                                        <td></td>

                                                                    </tr>

                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanTabSupDocsDocumentTypes" class="heading_black_thin">Document Type</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList runat="server" ID="tabSupDocsddlDocumentType" CssClass="ddl" Width="200px" OnSelectedIndexChanged="tabSupDocsddlDocumentType_SelectedIndexChanged" AutoPostBack="True">
                                                                                <asp:ListItem Text="<---Please Select--->" Value="00" Selected="True" />
                                                                                <asp:ListItem Text="Experience Documents" Value="EX" />
                                                                                <asp:ListItem Text="Education Documents" Value="ED" />
                                                                                <asp:ListItem Text="Medical Documents" Value="ME" />
                                                                                <asp:ListItem Text="General Documents" Value="GD" />
                                                                            </asp:DropDownList>
                                                                            <asp:RequiredFieldValidator ID="rfvtabSupDocsDocumentType" ErrorMessage="*" ControlToValidate="tabSupDocsddlDocumentType" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab5" Display="Dynamic" />
                                                                        </td>
                                                                        <td></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td class="fCaption" width="130px">

                                                                            <span id="spanTabSupDocsDocument" class="heading_black_thin">Document</span>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList runat="server" ID="tabSupDocsDdlDocument" CssClass="ddl" Width="200px" OnSelectedIndexChanged="tabSupDocsDdlDocument_SelectedIndexChanged" AutoPostBack="true">
                                                                            </asp:DropDownList>
                                                                            <asp:RequiredFieldValidator Display="Dynamic" ID="rfvtabSupDocsDdlDocument" InitialValue="" ErrorMessage="*" ControlToValidate="tabSupDocsDdlDocument" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab5" />
                                                                        </td>
                                                                        <td></td>

                                                                    </tr>

                                                                    <tr>
                                                                        <td class="fCaption" width="130px">
                                                                            <span id="spanTabSupDocsUpload" class="heading_black_thin" title="Max 500KB">Document Upload</span>
                                                                        </td>
                                                                        <td>
                                                                            <telerik:RadAsyncUpload ID="TabSupDocsRadAsyncUpload" runat="server" AllowedFileExtensions="jpeg,jpg,gif,doc,docx,pdf"
                                                                                MaxFileInputsCount="<%$ AppSettings:PaDocsCount %>" MaxFileSize="<%$ AppSettings:GenDocSize %>" PostbackTriggers="TabSupDocsBtnUpdate" TemporaryFileExpiration="00:04:00" ToolTip="File extension Supported are  (.doc,.docx,.pdf,jpeg,bmp,jpg,gif)" PersistConfiguration="True" UploadedFilesRendering="BelowFileInput"
                                                                                OnClientValidationFailed="validationFailed" InputSize="30">
                                                                                <FileFilters>

                                                                                    <telerik:FileFilter Description="Images(jpeg;jpg;gif)" Extensions="jpeg,jpg,gif" />
                                                                                    <telerik:FileFilter Description="Office Docs(doc,docx)" Extensions="doc,docx" />
                                                                                    <telerik:FileFilter Description="PDF(pdf)" Extensions="pdf" />
                                                                                </FileFilters>
                                                                            </telerik:RadAsyncUpload>
                                                                        </td>
                                                                        <td>Max File Size 500KB</td>

                                                                    </tr>
                                                                    <tr>
                                                                        <div id="imgDiv" runat="server" visible="false">
                                                                            <td colspan="2">
                                                                                <a id="tabSupDocsImgLink" runat="server" onserverclick="tabSupDocsImgLink_ServerClick">
                                                                                    <img id="TabSupDocsImg" src="#" alt="Picture" runat="server" height="100" width="100" />
                                                                                </a>
                                                                            </td>
                                                                        </div>
                                                                    </tr>
                                                                </tbody>
                                                            </table>



                                                            <div class="buttonWrapper">
                                                                <asp:HiddenField ID="HiddenField4" Value="0" runat="server" />
                                                                <asp:Button ID="TabSupDocsBtnSave" runat="server" Text="Save" OnClick="TabSupDocsBtnSave_Click" />
                                                                <asp:Button ID="TabSupDocsBtnUpdate" runat="server" Text="Update" OnClick="TabSupDocsBtnUpdate_Click" />
                                                                <asp:Button ID="TabSupDocsBtnDelete" runat="server" Text="Delete" OnClick="TabSupDocsBtnDelete_Click" OnClientClick="return confirm('Do you want to delete?')" />
                                                                <asp:Button ID="TabSupDocsBtnReset" runat="server" Text="Reset" OnClick="TabSupDocsBtnReset_Click" />
                                                                <asp:Button ID="TabSupDocsBtnBack" runat="server" Text="Back" OnClick="TabSupDocsBtnBack_Click" />
                                                            </div>
                                                        </fieldset>

                                                    </td>

                                                </tr>
                                            </table>


                                        </ContentTemplate>
                                    </cc1:TabPanel>
                                    <cc1:TabPanel ID="tab6" Visible="false" runat="server" HeaderText="Bulk Hold Salaries">
                                        <ContentTemplate>
                                            <table id="table2" runat="server" class="shadow backimage Maintabel">
                                                <tr>
                                                    <td>
                                                        <fieldset>
                                                            <table class="formTable" width="98%" border="0" cellpadding="0" cellspacing="5">
                                                                <tbody>
                                                                    <tr>
                                                                        <td>
                                                                            <h1 style="margin: 0px">Excel File In CSV</h1>
                                                                        </td>
                                                                    </tr>

                                                                    <tr id="trUploader" runat="server">

                                                                        <td>

                                                                            <%-- <cc1:AjaxFileUpload ID="bulkExtraFile" runat="server" 
                                                        MaximumNumberOfFiles="1"  OnUploadComplete="bulkExtraFile_UploadComplete" />--%>
                                                                            <asp:FileUpload ID="FileUploadHoldSalaries" runat="server" />

                                                                        </td>
                                                                        <td style="width: 50%"></td>

                                                                    </tr>
                                                                </tbody>
                                                            </table>

                                                            <div class="buttonWrapper">

                                                                <asp:Button ID="btnUploadHoldSalaries" runat="server" Text="BUlk Hold Salaries" OnClick="btnUploadHoldSalaries_Click" />

                                                            </div>


                                                        </fieldset>

                                                    </td>

                                                </tr>
                                            </table>


                                        </ContentTemplate>
                                    </cc1:TabPanel>

                                </cc1:TabContainer>

                            </td>
                        </tr>


                    </table>


                </div>
            </div>

            <%-- <asp:UpdateProgress runat="server" ID="PageUpdateProgress" DisplayAfter="0" DynamicLayout="true"
                        AssociatedUpdatePanelID="UpdatePanel1">
                        <ProgressTemplate>
                            <div class="bgTran"></div>
                            <div class="Loading">Please Wait...  <i class="fa fa-cog fa-spin fa-2x"></i></div>
                        </ProgressTemplate>

                    </asp:UpdateProgress>--%>
            <script type="text/javascript">
                //<![CDATA[
                Sys.Application.add_load(function () {
                    demo.initialize();
                });
                        //]]>
            </script>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="MainTabContainer" />

        </Triggers>
    </asp:UpdatePanel>


</asp:Content>
