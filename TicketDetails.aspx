<%@ Page Title="Ticket Details" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TicketDetails.aspx.vb" Inherits="KumariCinemas.TicketDetails" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <h2 class="mb-4">Ticket Details</h2>
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <!-- BOOKING SECTION -->
        <div class="card mb-4">
            <div class="card-header bg-primary text-white">
                <asp:Label ID="lblBookingFormTitle" runat="server" Text="Add New Booking"></asp:Label>
            </div>
            <div class="card-body">
                <asp:HiddenField ID="hfBookingID" runat="server" />
                <div class="row">
                    <div class="col-md-3 mb-3">
                        <label class="form-label">User</label>
                        <asp:DropDownList ID="ddlBookingUser" runat="server" CssClass="form-select"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvBookingUser" runat="server" ControlToValidate="ddlBookingUser"
                            InitialValue="" ErrorMessage="Select a user" CssClass="text-danger" Display="Dynamic" ValidationGroup="BookingForm" />
                    </div>
                    <div class="col-md-3 mb-3">
                        <label class="form-label">Booking Status</label>
                        <asp:DropDownList ID="ddlBookingStatus" runat="server" CssClass="form-select">
                            <asp:ListItem Value="Confirmed">Confirmed</asp:ListItem>
                            <asp:ListItem Value="Pending">Pending</asp:ListItem>
                            <asp:ListItem Value="Cancelled">Cancelled</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3 mb-3">
                        <label class="form-label">Payment Method</label>
                        <asp:DropDownList ID="ddlPaymentMethod" runat="server" CssClass="form-select">
                            <asp:ListItem Value="Cash">Cash</asp:ListItem>
                            <asp:ListItem Value="Card">Card</asp:ListItem>
                            <asp:ListItem Value="Online">Online</asp:ListItem>
                            <asp:ListItem Value="eSewa">eSewa</asp:ListItem>
                            <asp:ListItem Value="Khalti">Khalti</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3 mb-3">
                        <label class="form-label">Booking Date/Time</label>
                        <asp:TextBox ID="txtBookingDateTime" runat="server" CssClass="form-control" TextMode="DateTimeLocal"></asp:TextBox>
                    </div>
                </div>
                <asp:Button ID="btnSaveBooking" runat="server" Text="Save Booking" CssClass="btn btn-success me-2" OnClick="btnSaveBooking_Click" ValidationGroup="BookingForm" />
                <asp:Button ID="btnCancelBooking" runat="server" Text="Cancel" CssClass="btn btn-secondary" OnClick="btnCancelBooking_Click" CausesValidation="false" />
            </div>
        </div>

        <div class="card mb-4">
            <div class="card-header bg-dark text-white">Booking List</div>
            <div class="card-body table-responsive">
                <asp:GridView ID="gvBookings" runat="server" CssClass="table table-striped table-bordered table-hover"
                    AutoGenerateColumns="False" DataKeyNames="BOOKINGID"
                    OnRowCommand="gvBookings_RowCommand" EmptyDataText="No bookings found.">
                    <Columns>
                        <asp:BoundField DataField="BOOKINGID" HeaderText="ID" />
                        <asp:TemplateField HeaderText="User">
                            <ItemTemplate><%# Eval("USERNAME") %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="BOOKINGSTATUS" HeaderText="Status" />
                        <asp:BoundField DataField="PAYMENTMETHOD" HeaderText="Payment" />
                        <asp:BoundField DataField="BOOKINGDATETIME" HeaderText="Date/Time" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditBooking" CommandArgument='<%# Eval("BOOKINGID") %>'
                                    CssClass="btn btn-sm btn-warning me-1" CausesValidation="false">Edit</asp:LinkButton>
                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteBooking" CommandArgument='<%# Eval("BOOKINGID") %>'
                                    CssClass="btn btn-sm btn-danger" CausesValidation="false"
                                    OnClientClick="return confirm('Delete this booking?');">Delete</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <hr />

        <!-- TICKET SECTION -->
        <div class="card mb-4">
            <div class="card-header bg-info text-white">
                <asp:Label ID="lblTicketFormTitle" runat="server" Text="Add New Ticket"></asp:Label>
            </div>
            <div class="card-body">
                <asp:HiddenField ID="hfTicketID" runat="server" />
                <div class="row">
                    <div class="col-md-3 mb-3">
                        <label class="form-label">Booking</label>
                        <asp:DropDownList ID="ddlBooking" runat="server" CssClass="form-select"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvBooking" runat="server" ControlToValidate="ddlBooking"
                            InitialValue="" ErrorMessage="Select a booking" CssClass="text-danger" Display="Dynamic" ValidationGroup="TicketForm" />
                    </div>
                    <div class="col-md-3 mb-3">
                        <label class="form-label">Show</label>
                        <asp:DropDownList ID="ddlShow" runat="server" CssClass="form-select"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvShow" runat="server" ControlToValidate="ddlShow"
                            InitialValue="" ErrorMessage="Select a show" CssClass="text-danger" Display="Dynamic" ValidationGroup="TicketForm" />
                    </div>
                    <div class="col-md-2 mb-3">
                        <label class="form-label">Seat Number</label>
                        <asp:TextBox ID="txtSeatNumber" runat="server" CssClass="form-control" MaxLength="10"></asp:TextBox>
                    </div>
                    <div class="col-md-2 mb-3">
                        <label class="form-label">Ticket Price</label>
                        <asp:TextBox ID="txtTicketPrice" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-2 mb-3">
                        <label class="form-label">Price Category</label>
                        <asp:DropDownList ID="ddlPriceCategory" runat="server" CssClass="form-select"></asp:DropDownList>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-3 mb-3">
                        <label class="form-label">Ticket Status</label>
                        <asp:DropDownList ID="ddlTicketStatus" runat="server" CssClass="form-select">
                            <asp:ListItem Value="Active">Active</asp:ListItem>
                            <asp:ListItem Value="Used">Used</asp:ListItem>
                            <asp:ListItem Value="Cancelled">Cancelled</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3 mb-3">
                        <label class="form-label">Payment Status</label>
                        <asp:DropDownList ID="ddlPaymentStatus" runat="server" CssClass="form-select">
                            <asp:ListItem Value="Paid">Paid</asp:ListItem>
                            <asp:ListItem Value="Unpaid">Unpaid</asp:ListItem>
                            <asp:ListItem Value="Refunded">Refunded</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3 mb-3">
                        <label class="form-label">Purchase Date/Time</label>
                        <asp:TextBox ID="txtPurchaseDateTime" runat="server" CssClass="form-control" TextMode="DateTimeLocal"></asp:TextBox>
                    </div>
                </div>
                <asp:Button ID="btnSaveTicket" runat="server" Text="Save Ticket" CssClass="btn btn-success me-2" OnClick="btnSaveTicket_Click" ValidationGroup="TicketForm" />
                <asp:Button ID="btnCancelTicket" runat="server" Text="Cancel" CssClass="btn btn-secondary" OnClick="btnCancelTicket_Click" CausesValidation="false" />
            </div>
        </div>

        <div class="card">
            <div class="card-header bg-dark text-white">Ticket List</div>
            <div class="card-body table-responsive">
                <asp:GridView ID="gvTickets" runat="server" CssClass="table table-striped table-bordered table-hover"
                    AutoGenerateColumns="False" DataKeyNames="TICKETID"
                    OnRowCommand="gvTickets_RowCommand" EmptyDataText="No tickets found.">
                    <Columns>
                        <asp:BoundField DataField="TICKETID" HeaderText="ID" />
                        <asp:TemplateField HeaderText="Booking">
                            <ItemTemplate><%# Eval("BOOKINGDISPLAY") %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Show">
                            <ItemTemplate><%# Eval("SHOWDISPLAY") %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="SEATNUMBER" HeaderText="Seat" />
                        <asp:BoundField DataField="TICKETPRICE" HeaderText="Price" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="TICKETSTATUS" HeaderText="Status" />
                        <asp:BoundField DataField="PAYMENTSTATUS" HeaderText="Payment" />
                        <asp:BoundField DataField="PURCHASEDATETIME" HeaderText="Purchased" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditTicket" CommandArgument='<%# Eval("TICKETID") %>'
                                    CssClass="btn btn-sm btn-warning me-1" CausesValidation="false">Edit</asp:LinkButton>
                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteTicket" CommandArgument='<%# Eval("TICKETID") %>'
                                    CssClass="btn btn-sm btn-danger" CausesValidation="false"
                                    OnClientClick="return confirm('Delete this ticket?');">Delete</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </main>
</asp:Content>
