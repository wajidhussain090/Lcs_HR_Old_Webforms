<%@ Page Title="Personal Detail Report" Language="C#" AutoEventWireup="true" CodeFile="EmpPerDetail_rpt.aspx.cs" Inherits="EmpPerDetail_rpt " EnableEventValidation="true" MasterPageFile="~/MasterPage.master" %>




<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function pageLoad() {

            $('.menu_main').hide();
            $('.logoarea').hide();

            $('#<%=tab1BtnUpdate.ClientID%>').click(function () {
                if (confirm("Are you sure you want to close?") == true)
                    window.close();
                else
                    return false;
            });

        };

    </script>

    <style type="text/css">
        .labelstyle {
        }
    </style>

</asp:Content>
<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
         <Triggers>
            <asp:PostBackTrigger ControlID="tab1BtnSave" />
        </Triggers>
        <ContentTemplate>
            <div class="content_fullwidth">
                <div id="pnlmessage" runat="server">
                </div>
                <div style="margin-bottom: 20px;"></div>
                <div class="container">
                    <%--<table id="Table1" runat="server" class="shadow backimage Maintabel">--%>
                    <table id="Table1" runat="server">
                        <tr>

                            <td>

                                <table id="tablMainTab" runat="server">
                                    <tr>
                                        <td>
                                            <fieldset>
                                                <legend>Personal Information Details</legend>
                                                <table width="98%" border="0" cellpadding="0" cellspacing="5" class="shadow backimage Maintabel">
                                                    <tbody>
                                                        <tr>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanEmployeeCode" class="heading_black_thin">Employee No</span>
                                                            </td>
                                                            <td colspan="2">

                                                                <asp:Label Width="200px" ID="tab1TxtEmployeeNo" runat="server" Text="Auto Generated" Enabled="False" CssClass="labelstyle"></asp:Label>

                                                            </td>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanAppointDate" class="heading_black_thin">Appoint Date</span>
                                                            </td>
                                                            <td>

                                                                <asp:Label ID="lblAppointDate" Width="200px" runat="server" CssClass="labelstyle" />

                                                            </td>

                                                            <td class="fCaption" width="130px">
                                                                <span id="spanLeftDate" class="heading_black_thin">Left Date</span>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblLeftDate" Width="200px" runat="server" CssClass="labelstyle" />



                                                            </td>

                                                        </tr>
                                                        <tr>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanName" class="heading_black_thin">Name</span>
                                                            </td>
                                                            <td colspan="2">
                                                                <asp:Label ID="lblName" runat="server" Width="200px" CssClass="labelstyle"></asp:Label>

                                                            </td>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanFatherName" class="heading_black_thin">Father Name</span>

                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblFatherName" Width="200px" runat="server" CssClass="labelstyle" />
                                                            </td>



                                                            <td class="fCaption" width="130px">
                                                                <span id="spanMaritalStatus" class="heading_black_thin">Marital Status</span>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblMaritalStatus" Width="200px" runat="server" CssClass="labelstyle" />
                                                            </td>

                                                        </tr>

                                                        <tr>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanGender" class="heading_black_thin">Gender</span>
                                                            </td>
                                                            <td colspan="2">
                                                                <asp:Label ID="lblGender" Width="200px" runat="server" CssClass="labelstyle" />

                                                            </td>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanP_ADDRESS_1" class="heading_black_thin">P Address 1</span>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblPAddress1" Width="200px" runat="server" CssClass="labelstyle" />
                                                            </td>


                                                            <td class="fCaption" width="130px">
                                                                <span id="spanDepartment" class="heading_black_thin">Department</span>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblDepartment" Width="200px" runat="server" CssClass="labelstyle" />

                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanPCountry" class="heading_black_thin">Permenant Country</span>
                                                            </td>
                                                            <td colspan="2">
                                                                <asp:Label ID="lblPcountry" Width="200px" runat="server" CssClass="labelstyle" />

                                                            </td>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanPCity" class="heading_black_thin">Permenant City</span>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblPCity" Width="200px" runat="server" CssClass="labelstyle" />

                                                            </td>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanpPhone" class="heading_black_thin">Permenant Phone #</span>
                                                            </td>
                                                            <td>

                                                                <asp:Label ID="lblPphoneNo" Width="200px" runat="server" CssClass="labelstyle" />


                                                            </td>
                                                        </tr>


                                                        <tr>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanTAddress1" class="heading_black_thin">Temp Add 1</span>
                                                            </td>
                                                            <td colspan="2">

                                                                <asp:Label ID="lblAddress1" Width="200px" runat="server" CssClass="labelstyle" />

                                                            </td>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanTAddress2" class="heading_black_thin">Temp Add 2</span>
                                                            </td>
                                                            <td>

                                                                <asp:Label ID="lblTAddress2" Width="200px" runat="server" CssClass="labelstyle" />
                                                            </td>

                                                            <td class="fCaption" width="130px">
                                                                <span id="spanTCountry" class="heading_black_thin">Temp Country</span>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblTempCountry" Width="200px" runat="server" CssClass="labelstyle" />

                                                            </td>


                                                        </tr>

                                                        <tr>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanTPhone" class="heading_black_thin">Temp Phone #</span>
                                                            </td>
                                                            <td colspan="2">

                                                                <asp:Label ID="lblTPhoneNo" Width="200px" runat="server" CssClass="labelstyle" />

                                                            </td>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanCellContact1" class="heading_black_thin">Cell Contact 1</span>
                                                            </td>
                                                            <td>

                                                                <asp:Label ID="lblCellContact1" Width="200px" runat="server" CssClass="labelstyle" />


                                                            </td>


                                                            <td class="fCaption" width="130px">
                                                                <span id="spanTCity" class="heading_black_thin">Temp City</span>
                                                            </td>
                                                            <td>

                                                                <asp:Label ID="lblTCity" Width="200px" runat="server" CssClass="labelstyle" />


                                                            </td>

                                                        </tr>


                                                        <tr>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanEmergencyContactNo1" class="heading_black_thin">E Contact No 1</span>
                                                            </td>
                                                            <td colspan="2">

                                                                <asp:Label ID="lblEmergencyContactNo1" Width="200px" runat="server" CssClass="labelstyle" />

                                                            </td>
                                                            <td class="fCaption" width="130">
                                                                <span id="spanEmergencyContactNo2" width="100px" class="heading_black_thin">E Contact No 2</span></td>
                                                            <td>

                                                                <asp:Label ID="lblEmergencyContactNo2" Width="200px" runat="server" CssClass="labelstyle" />

                                                            </td>


                                                            <td class="fCaption" width="130px">
                                                                <span id="spanCellContact2" class="heading_black_thin">Cell Contact 2</span>
                                                            </td>
                                                            <td>

                                                                <asp:Label ID="lblCellContact2" Width="200px" runat="server" ClientIDMode="Static" CssClass="labelstyle" />

                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="fCaption" width="130">
                                                                <span id="spanNationality" class="heading_black_thin">Nationality</span>
                                                            </td>
                                                            <td colspan="2">

                                                                <asp:Label ID="lblNationality" Width="200px" runat="server" CssClass="labelstyle" />


                                                            </td>
                                                            <td class="fCaption" width="130">
                                                                <span id="spanNIC" class="heading_black_thin">NIC No</span>
                                                            </td>
                                                            <td>

                                                                <asp:Label ID="lblNIC" Width="200px" runat="server" CssClass="labelstyle" />
                                                            </td>


                                                            <td class="fCaption" width="130px">
                                                                <span id="spanReligion" class="heading_black_thin">Relegion</span>
                                                            </td>
                                                            <td>

                                                                <asp:Label ID="lblRelegion" Width="200px" runat="server" CssClass="labelstyle" />

                                                            </td>


                                                        </tr>

                                                        <tr>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanNtnNo" class="heading_black_thin">NTN No</span>
                                                            </td>
                                                            <td colspan="2">

                                                                <asp:Label ID="lblNtnNo" Width="200px" runat="server" CssClass="labelstyle" />

                                                            </td>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanEobiNo" class="heading_black_thin">EOBI No</span>
                                                            </td>
                                                            <td>

                                                                <asp:Label ID="lblEobiNo" Width="200px" runat="server" CssClass="labelstyle" />

                                                            </td>

                                                            <td class="fCaption" width="130px">
                                                                <span id="spanBloodGroup" class="heading_black_thin">Blood Group</span>
                                                            </td>
                                                            <td>

                                                                <asp:Label ID="lblBloodGroup" Width="200px" runat="server" CssClass="labelstyle" />



                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanBirthCountry" class="heading_black_thin">Birth Country</span>
                                                            </td>
                                                            <td colspan="2">
                                                                <asp:Label ID="lblBirthCountry" Width="200px" runat="server" CssClass="labelstyle" />

                                                            </td>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanBirthCity" class="heading_black_thin">Birth City</span>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblBirthCity" Width="200px" runat="server" CssClass="labelstyle" />

                                                            </td>

                                                            <td class="fCaption" width="130px">
                                                                <span id="spanBirthDate" class="heading_black_thin">Birth Date</span>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblBirthDate" Width="200px" runat="server" CssClass="labelstyle" />

                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanEmployeeMotherTongue" class="heading_black_thin">Mother Tongue</span>
                                                            </td>
                                                            <td colspan="2">

                                                                <asp:Label ID="lblMotherTongue" Width="200px" runat="server" CssClass="labelstyle" />

                                                            </td>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanMarriageDate" class="heading_black_thin">Marriage Date</span>
                                                            </td>
                                                            <td>

                                                                <asp:Label ID="lblMarriageDate" Width="200px" runat="server" CssClass="labelstyle" />


                                                            </td>

                                                            <td class="fCaption" width="130px">
                                                                <span id="spanEmployeeStatus" class="heading_black_thin">Employee Status</span>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblEmployeeStatus" Width="200px" runat="server" CssClass="labelstyle" />

                                                            </td>

                                                        </tr>

                                                        <tr>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanEmailAddress" class="heading_black_thin">Email Address</span>
                                                            </td>
                                                            <td colspan="2">

                                                                <asp:Label ID="lblEmailAddress" runat="server" Width="200px" CssClass="labelstyle" />

                                                            </td>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanMarkOfID" class="heading_black_thin">Mark Of ID</span>
                                                            </td>
                                                            <td>

                                                                <asp:Label ID="lblMarkOfId" Width="200px" runat="server" CssClass="labelstyle" />
                                                            </td>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanRetirementDate" class="heading_black_thin">Retirement Date</span>
                                                            </td>
                                                            <td>

                                                                <asp:Label ID="lblRetirementDate" Width="200px" runat="server" CssClass="labelstyle" />


                                                            </td>


                                                        </tr>
                                                        <tr>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanPayrollStartDate" class="heading_black_thin">Payroll Date</span>
                                                            </td>
                                                            <td colspan="2">

                                                                <asp:Label ID="lblPayrollStartDate" runat="server" Width="200px" CssClass="labelstyle" />
                                                            </td>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanEmployeeType" class="heading_black_thin">Employee Type</span>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblEmployeeType" runat="server" Width="200px" CssClass="labelstyle" />
                                                            </td>

                                                            <td class="fCaption" width="130px">
                                                                <span id="spanPassportNo" class="heading_black_thin">Passport No</span>
                                                            </td>
                                                            <td>

                                                                <asp:Label ID="lblPassportNo" Width="200px" runat="server" CssClass="labelstyle" />


                                                            </td>
                                                        </tr>

                                                        <tr>



                                                            <td>
                                                                <span id="spanTab1EmployeeAttandenceID" class="heading_black_thin">Comments</span>
                                                            </td>
                                                            <td colspan="2">
                                                                <asp:Label ID="lblComments" Width="200px" runat="server" />


                                                            </td>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanTab1Comment" class="heading_black_thin">Attendance Code</span>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblAttendenceCode" Width="200px" runat="server" CssClass="labelstyle" />


                                                            </td>

                                                        </tr>
                                                        <tr>
                                                            <td class="fCaption">
                                                                <span id="lblSignature" class="heading_black_thin">Picture</span>
                                                            </td>

                                                            <td></td>
                                                            <td colspan="2">
                                                                <img runat="server" id="imgSignature" width="100" height="100" enableviewstate="true" />
                                                            </td>
                                                        </tr>

                                                    </tbody>
                                                </table>

                                            </fieldset>
                                        </td>

                                    </tr>
                                </table>

                                <table id="Table3" runat="server" class="">
                                    <tr>
                                        <td>
                                            <fieldset>
                                                <legend>Experience Details</legend>
                                                <table runat="server" class="shadow backimage Maintabel">
                                                    <tr>
                                                        <td valign="top" width="100%" style="padding-right: 10px;">


                                                            <asp:GridView ID="tab2Dg1" runat="server" AutoGenerateColumns="false" OnPageIndexChanging="tab2Dg1_PageIndexChanging" Width="99%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true" CellPadding="5" CellSpacing="5" OnRowDataBound="tab2Dg1_RowDataBound">
                                                                <HeaderStyle CssClass="listerheader" />
                                                                <RowStyle CssClass="gridRow" />
                                                                <AlternatingRowStyle CssClass="altrow" />
                                                                <FooterStyle CssClass="grfooter" />
                                                                <PagerStyle CssClass="gridfooter" />
                                                                <Columns>
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Organization Name" SortExpression="OrganizationName" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblOrganizationName" runat="server" Text='<%#Eval("OrganizationName") %>' Visible="TRUE"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Designation" SortExpression="Designation" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblDesignation" runat="server" Text='<%#Eval("Designation") %>' Visible="TRUE"></asp:Label>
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
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Leaving Reason" SortExpression="ReasonForLeaving" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblReasonForLeaving" runat="server" Text='<%#Eval("ReasonForLeaving") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>


                                                                </Columns>
                                                            </asp:GridView>
                                                        </td>

                                                    </tr>
                                                </table>

                                            </fieldset>
                                        </td>

                                    </tr>
                                </table>

                                <table id="tableEducation" runat="server" class="">
                                    <tr>
                                        <td>
                                            <fieldset>
                                                <legend>Education Details</legend>

                                                <table runat="server" class="shadow backimage Maintabel">
                                                    <tr>
                                                        <td valign="top" width="100%" style="padding-right: 10px;">


                                                            <asp:GridView ID="tab3EducationGrid" runat="server" AutoGenerateColumns="false" OnPageIndexChanging="tab3EducationGrid_PageIndexChanging" Width="99%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true" CellPadding="5" CellSpacing="5" OnRowDataBound="tab3EducationGrid_RowDataBound">
                                                                <HeaderStyle CssClass="listerheader" />
                                                                <RowStyle CssClass="gridRow" />
                                                                <AlternatingRowStyle CssClass="altrow" />
                                                                <FooterStyle CssClass="grfooter" />
                                                                <PagerStyle CssClass="gridfooter" />
                                                                <Columns>


                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Degree Title" SortExpression="DegreeTitle" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblDegreeTitle" runat="server" Text='<%#Eval("DegreeTitle") %>' Visible="TRUE"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Area" SortExpression="Area" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblArea" runat="server" Text='<%#Eval("Area") %>' Visible="TRUE"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Institution Type" SortExpression="InstitutionType" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblInstitutionType" runat="server" Text='<%#Eval("InstitutionType") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Institution Name" SortExpression="InstitutionName" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblInstitutionName" runat="server" Text='<%#Eval("InstitutionName") %>'></asp:Label>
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
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblCountry" runat="server" Text='<%#Eval("countryName") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblCity" runat="server" Text='<%#Eval("cityName") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Grade/GPA" SortExpression="Grade" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblGrade" runat="server" Text='<%#Eval("Grade") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Status" SortExpression="Status" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblStatus" runat="server" Text='<%#Eval("Status") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </td>

                                                    </tr>
                                                </table>
                                            </fieldset>
                                        </td>

                                    </tr>
                                </table>

                                <table id="tableMedical" runat="server" class="">
                                    <tr>
                                        <td>
                                            <fieldset>
                                                <legend>Medical Details </legend>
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


                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Disease Name" SortExpression="DiseaseName" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblDiseaseName" runat="server" Text='<%#Eval("DiseaseName") %>' Visible="TRUE"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="From Date" SortExpression="FromDate" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblFromDate" runat="server" Text='<%#Eval("FromDate") %>' Visible="TRUE" CssClass="labelstyle"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="To Date" SortExpression="ToDate" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblToDate" runat="server" Text='<%#Eval("ToDate") %>' CssClass="labelstyle"></asp:Label>
                                                                        </ItemTemplate>

                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Hospital Name" SortExpression="Checkup_HospitalName" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblCheckup_HospitalName" runat="server" Text='<%#Eval("Checkup_HospitalName") %>' CssClass="labelstyle"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>

                                                                            <asp:Label ID="lblCheckup_DoctorName" runat="server" Text='<%#Eval("Checkup_DoctorName") %>' CssClass="labelstyle"></asp:Label>

                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </td>

                                                    </tr>
                                                </table>
                                            </fieldset>
                                        </td>

                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                    <div class="buttonWrapper">

                        <asp:Button ID="tab1BtnSave" runat="server" Text="Print Report" OnClick="tab1BtnSave_Click" ValidationGroup="tab1" Width="190px" />
                        <asp:Button ID="tab1BtnUpdate" runat="server" Text="Close Window" Width="190px" />
                        <asp:Button ID="tab1BtnDelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Visible="false" />
                        <asp:Button ID="tab1BtnReset" runat="server" Text="Reset" OnClick="tab1BtnReset_Click" Visible="false" />
                        <asp:Button ID="tabBtnBAck" runat="server" Text="Back" OnClick="tabBtnBAck_Click" Visible="false" />
                    </div>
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
