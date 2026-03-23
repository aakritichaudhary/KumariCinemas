<%@ Page Title="User Tickets" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserTickets.aspx.vb" Inherits="KumariCinemas.UserTickets" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <h2 class="mb-4">User Ticket Report</h2>
        <p class="text-muted">View ticket details for any user during the last 6 months.</p>
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <!-- Filter Section -->
        <div class="card mb-4">
            <div class="card-header bg-primary text-white">Filter</div>
            <div class="card-body">
                <div class="row align-items-end">
                    <div class="col-md-5 mb-3">
                        <label class="form-label">Select User</label>
                        <asp:DropDownList ID="ddlUser" runat="server" CssClass="form-select"></asp:DropDownList>
                    </div>
                    <div class="col-md-3 mb-3">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                    </div>
                </div>
            </div>
        </div>

        <!-- User Details -->
        <asp:Panel ID="pnlUserDetails" runat="server" Visible="false">
            <div class="card mb-4">
                <div class="card-header bg-success text-white">User Information</div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-md-3"><strong>Username:</strong> <asp:Label ID="lblUsername" runat="server"></asp:Label></div>
                        <div class="col-md-3"><strong>Email:</strong> <asp:Label ID="lblEmail" runat="server"></asp:Label></div>
                        <div class="col-md-3"><strong>Phone:</strong> <asp:Label ID="lblPhone" runat="server"></asp:Label></div>
                        <div class="col-md-3"><strong>Address:</strong> <asp:Label ID="lblAddress" runat="server"></asp:Label></div>
                    </div>
                </div>
            </div>

            <div class="card">
                <div class="card-header bg-dark text-white">Tickets (Last 6 Months)</div>
                <div class="card-body table-responsive">
                    <asp:GridView ID="gvUserTickets" runat="server" CssClass="table table-striped table-bordered table-hover"
                        AutoGenerateColumns="False" EmptyDataText="No tickets found for this user in the last 6 months.">
                        <Columns>
                            <asp:BoundField DataField="TICKETID" HeaderText="Ticket ID" />
                            <asp:BoundField DataField="MOVIETITLE" HeaderText="Movie" />
                            <asp:BoundField DataField="SHOWDATE" HeaderText="Show Date" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="SHOWTIME" HeaderText="Show Time" />
                            <asp:TemplateField HeaderText="Theater - Hall">
                                <ItemTemplate><%# Eval("THEATERHALL") %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="SEATNUMBER" HeaderText="Seat" />
                            <asp:BoundField DataField="TICKETPRICE" HeaderText="Price" DataFormatString="Rs. {0:N2}" />
                            <asp:BoundField DataField="TICKETSTATUS" HeaderText="Ticket Status" />
                            <asp:BoundField DataField="PAYMENTSTATUS" HeaderText="Payment Status" />
                            <asp:BoundField DataField="PURCHASEDATETIME" HeaderText="Purchased" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>
    </main>
</asp:Content>
