<%@ Page Title="Theater City Hall Details" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TheaterCityHall.aspx.vb" Inherits="KumariCinemas.TheaterCityHall" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <h2 class="mb-4">Theater &amp; Hall Details</h2>
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <!-- THEATER SECTION -->
        <div class="card mb-4">
            <div class="card-header bg-primary text-white">
                <asp:Label ID="lblTheaterFormTitle" runat="server" Text="Add New Theater"></asp:Label>
            </div>
            <div class="card-body">
                <asp:HiddenField ID="hfTheaterID" runat="server" />
                <div class="row">
                    <div class="col-md-4 mb-3">
                        <label class="form-label">Theater Name</label>
                        <asp:TextBox ID="txtTheaterName" runat="server" CssClass="form-control" MaxLength="150"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvTheaterName" runat="server" ControlToValidate="txtTheaterName"
                            ErrorMessage="Theater name is required" CssClass="text-danger" Display="Dynamic" ValidationGroup="TheaterForm" />
                    </div>
                    <div class="col-md-4 mb-3">
                        <label class="form-label">Location</label>
                        <asp:TextBox ID="txtTheaterLocation" runat="server" CssClass="form-control" MaxLength="150"></asp:TextBox>
                    </div>
                    <div class="col-md-2 mb-3">
                        <label class="form-label">Opening Time</label>
                        <asp:TextBox ID="txtOpeningTime" runat="server" CssClass="form-control" MaxLength="20"></asp:TextBox>
                    </div>
                    <div class="col-md-2 mb-3">
                        <label class="form-label">Closing Time</label>
                        <asp:TextBox ID="txtClosingTime" runat="server" CssClass="form-control" MaxLength="20"></asp:TextBox>
                    </div>
                </div>
                <asp:Button ID="btnSaveTheater" runat="server" Text="Save Theater" CssClass="btn btn-success me-2" OnClick="btnSaveTheater_Click" ValidationGroup="TheaterForm" />
                <asp:Button ID="btnCancelTheater" runat="server" Text="Cancel" CssClass="btn btn-secondary" OnClick="btnCancelTheater_Click" CausesValidation="false" />
            </div>
        </div>

        <div class="card mb-4">
            <div class="card-header bg-dark text-white">Theater List</div>
            <div class="card-body table-responsive">
                <asp:GridView ID="gvTheaters" runat="server" CssClass="table table-striped table-bordered table-hover"
                    AutoGenerateColumns="False" DataKeyNames="THEATERID"
                    OnRowCommand="gvTheaters_RowCommand" EmptyDataText="No theaters found.">
                    <Columns>
                        <asp:BoundField DataField="THEATERID" HeaderText="ID" />
                        <asp:BoundField DataField="THEATERNAME" HeaderText="Theater Name" />
                        <asp:BoundField DataField="THEATERLOCATION" HeaderText="Location" />
                        <asp:BoundField DataField="OPENINGTIME" HeaderText="Opening" />
                        <asp:BoundField DataField="CLOSINGTIME" HeaderText="Closing" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditTheater" CommandArgument='<%# Eval("THEATERID") %>'
                                    CssClass="btn btn-sm btn-warning me-1" CausesValidation="false">Edit</asp:LinkButton>
                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteTheater" CommandArgument='<%# Eval("THEATERID") %>'
                                    CssClass="btn btn-sm btn-danger" CausesValidation="false"
                                    OnClientClick="return confirm('Delete this theater?');">Delete</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <hr />

        <!-- HALL SECTION -->
        <div class="card mb-4">
            <div class="card-header bg-info text-white">
                <asp:Label ID="lblHallFormTitle" runat="server" Text="Add New Hall"></asp:Label>
            </div>
            <div class="card-body">
                <asp:HiddenField ID="hfHallID" runat="server" />
                <div class="row">
                    <div class="col-md-3 mb-3">
                        <label class="form-label">Hall Name</label>
                        <asp:TextBox ID="txtHallName" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvHallName" runat="server" ControlToValidate="txtHallName"
                            ErrorMessage="Hall name is required" CssClass="text-danger" Display="Dynamic" ValidationGroup="HallForm" />
                    </div>
                    <div class="col-md-2 mb-3">
                        <label class="form-label">Hall Number</label>
                        <asp:TextBox ID="txtHallNumber" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                    </div>
                    <div class="col-md-2 mb-3">
                        <label class="form-label">Capacity</label>
                        <asp:TextBox ID="txtHallCapacity" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                    </div>
                    <div class="col-md-5 mb-3">
                        <label class="form-label">Theater</label>
                        <asp:DropDownList ID="ddlTheater" runat="server" CssClass="form-select">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvTheater" runat="server" ControlToValidate="ddlTheater"
                            InitialValue="" ErrorMessage="Select a theater" CssClass="text-danger" Display="Dynamic" ValidationGroup="HallForm" />
                    </div>
                </div>
                <asp:Button ID="btnSaveHall" runat="server" Text="Save Hall" CssClass="btn btn-success me-2" OnClick="btnSaveHall_Click" ValidationGroup="HallForm" />
                <asp:Button ID="btnCancelHall" runat="server" Text="Cancel" CssClass="btn btn-secondary" OnClick="btnCancelHall_Click" CausesValidation="false" />
            </div>
        </div>

        <div class="card">
            <div class="card-header bg-dark text-white">Hall List</div>
            <div class="card-body table-responsive">
                <asp:GridView ID="gvHalls" runat="server" CssClass="table table-striped table-bordered table-hover"
                    AutoGenerateColumns="False" DataKeyNames="HALLID"
                    OnRowCommand="gvHalls_RowCommand" EmptyDataText="No halls found.">
                    <Columns>
                        <asp:BoundField DataField="HALLID" HeaderText="ID" />
                        <asp:BoundField DataField="HALLNAME" HeaderText="Hall Name" />
                        <asp:BoundField DataField="HALLNUMBER" HeaderText="Hall #" />
                        <asp:BoundField DataField="HALLCAPACITY" HeaderText="Capacity" />
                        <asp:TemplateField HeaderText="Theater">
                            <ItemTemplate>
                                <%# Eval("THEATERNAME") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditHall" CommandArgument='<%# Eval("HALLID") %>'
                                    CssClass="btn btn-sm btn-warning me-1" CausesValidation="false">Edit</asp:LinkButton>
                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteHall" CommandArgument='<%# Eval("HALLID") %>'
                                    CssClass="btn btn-sm btn-danger" CausesValidation="false"
                                    OnClientClick="return confirm('Delete this hall?');">Delete</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </main>
</asp:Content>
