<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CompleteAttendenceAdjustment.aspx.cs" Inherits="CompleteAttendenceAdjustment" MasterPageFile="~/MasterPage.master" %>


<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="content_fullwidth">
        <div id="pnlmessage" runat="server">
        </div>
        <div style="margin-bottom: 20px;"></div>
        <div class="container" style="padding-bottom: 20px">

            <div class="row">

                  <div class="col-lg-1">
                    <asp:Label runat="server" Text="Upload Mode"></asp:Label><br>
                    
                </div>
               
                <div class="col-lg-4">
                  <asp:RadioButton ID="rdMonthWise" runat="server" AutoPostBack="true" GroupName="mode" Text="Month Wise" OnCheckedChanged="monthWise_CheckedChanged" Checked="true"  />
                  <asp:RadioButton ID="rdDateWise" runat="server" AutoPostBack="true" Text="Date Wise" OnCheckedChanged="dateWise_CheckedChanged"  GroupName="mode" />     
                </div>

                 <br />
                  <br />


            </div>

            <div class="row">
                <div class="col-lg-2">
                    <asp:Label runat="server" Text="Select Excel File"></asp:Label><br>
                    <asp:FileUpload ID="file" runat="server" />
                </div>

                <div id="divMonthWise" runat="server">
                <div class="col-lg-2" style="padding-left: 70px">
                    <asp:Label runat="server" Text="Select Year"></asp:Label><br>
                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="ddl">
                    </asp:DropDownList>
                </div>
                <div class="col-lg-2" style="padding-left: 90px">
                    <asp:Label runat="server" Text="Select Month"></asp:Label><br>
                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="ddl">
                        <asp:ListItem Text="January" Value="1" />
                        <asp:ListItem Text="February" Value="2" />
                        <asp:ListItem Text="March" Value="3" />
                        <asp:ListItem Text="April" Value="4" />
                        <asp:ListItem Text="May" Value="5" />
                        <asp:ListItem Text="June" Value="6" />
                        <asp:ListItem Text="July" Value="7" />
                        <asp:ListItem Text="August" Value="8" />
                        <asp:ListItem Text="September" Value="9" />
                        <asp:ListItem Text="October" Value="10" />
                        <asp:ListItem Text="November" Value="11" />
                        <asp:ListItem Text="December" Value="12" />
                    </asp:DropDownList>
                </div>
                </div>

                <div id="divDateWise" runat="server" visible="false">
                      <div class="col-lg-2" style="padding-left: 70px">
                    <asp:Label runat="server" Text="From Date"></asp:Label><br>
                         <asp:TextBox ID="txtFromDate"  runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                    <cc1:CalendarExtender ID="_FromDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtFromDate">
                                                    </cc1:CalendarExtender>
                </div>

                <div class="col-lg-2" style="padding-left: 90px;margin-bottom:190px">
                    <asp:Label runat="server" Text="To Date"></asp:Label><br>
       <asp:TextBox ID="txtToDate"  runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false"  />
                                                    <cc1:CalendarExtender ID="_ToDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtToDate">
                                                    </cc1:CalendarExtender>
                </div>
              </div>

                <div class="col-lg-2" style="padding-left: 110px">
                    <asp:Button ID="btnupload" runat="server" Text="Upload" OnClick="btnupload_Click" Style="margin-top: 20px" />
                </div>
            </div>
        </div>
    </div>



<div id="divBulkAbsent" visible="false" runat="server">
 <div class="page_title3">
                    <div class="container">
                        <h1>Bulk Absent Mark</h1>
                    </div>

                </div>

 <div class="content_fullwidth">
        <div id="Div1" runat="server">
        </div>
        <div style="margin-bottom: 20px;"></div>
        <div class="container" style="padding-bottom: 20px">
            <div class="row">
                <div class="col-lg-2">
                    <asp:Label runat="server" Text="Select Excel File"></asp:Label><br>
                    <asp:FileUpload ID="FileUploadAbsent" runat="server" />
                </div>
                <div class="col-lg-2" style="padding-left: 70px">
                    <asp:Label runat="server" Text="Select Year"></asp:Label><br>
                    <asp:DropDownList ID="ddlYearAbsent" runat="server" CssClass="ddl">
                    </asp:DropDownList>
                </div>
                <div class="col-lg-2" style="padding-left: 90px">
                    <asp:Label runat="server" Text="Select Month"></asp:Label><br>
                    <asp:DropDownList ID="ddlMonthAbsent" runat="server" CssClass="ddl">
                        <asp:ListItem Text="January" Value="1" />
                        <asp:ListItem Text="February" Value="2" />
                        <asp:ListItem Text="March" Value="3" />
                        <asp:ListItem Text="April" Value="4" />
                        <asp:ListItem Text="May" Value="5" />
                        <asp:ListItem Text="June" Value="6" />
                        <asp:ListItem Text="July" Value="7" />
                        <asp:ListItem Text="August" Value="8" />
                        <asp:ListItem Text="September" Value="9" />
                        <asp:ListItem Text="October" Value="10" />
                        <asp:ListItem Text="November" Value="11" />
                        <asp:ListItem Text="December" Value="12" />
                    </asp:DropDownList>
                </div>
                <div class="col-lg-2" style="padding-left: 110px">
                    <asp:Button ID="btnUploadAbsent" runat="server" Text="Upload Absent" OnClick="btnUploadAbsent_Click" Style="margin-top: 20px" />
                </div>
            </div>
            <br />
            <h5 id="hNote" runat="server" visible="false" style="color:red;">These Employess Absent not marked Please Review File or Contact With IT Department!</h5>
             <asp:GridView ID="dgvBugyEmp" runat="server" GridLines="Both" AutoGenerateColumns="false" AlternatingRowStyle-BorderStyle="Dotted" CellPadding="6">  
            <Columns>  
               
                <asp:BoundField DataField="EmpNo" HeaderText="EmployeeNo" />  
                 <asp:BoundField DataField="AdjDate" HeaderText="Adj-Date" /> 
              
            </Columns>  
            <HeaderStyle BackColor="#0066cc" Font-Bold="true" ForeColor="White" />  
            <RowStyle BackColor="#bfdfff" ForeColor="Black" />  
        </asp:GridView>
        </div>
      
    </div>

 </div>
</asp:Content>