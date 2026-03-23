<%@ Page Title="Showtimes Details" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Showtimes.aspx.vb" Inherits="KumariCinemas.Showtimes" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <h2 class="mb-4">Showtimes Details</h2>
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <div class="card mb-4">
            <div class="card-header bg-primary text-white">
                <asp:Label ID="lblFormTitle" runat="server" Text="Add New Showtime"></asp:Label>
            </div>
            <div class="card-body">
                <asp:HiddenField ID="hfShowID" runat="server" />
                <div class="row">
                    <div class="col-md-3 mb-3">
                        <label class="form-label">Show Date</label>
                        <asp:TextBox ID="txtShowDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvShowDate" runat="server" ControlToValidate="txtShowDate"
                            ErrorMessage="Show date is required" CssClass="text-danger" Display="Dynamic" ValidationGroup="ShowForm" />
                    </div>
                    <div class="col-md-3 mb-3">
                        <label class="form-label">Show Time</label>
                        <asp:TextBox ID="txtShowTime" runat="server" CssClass="form-control" MaxLength="20" placeholder="e.g. Morning, Day, Evening"></asp:TextBox>
                    </div>
                    <div class="col-md-3 mb-3">
                        <label class="form-label">Movie</label>
                        <asp:DropDownList ID="ddlMovie" runat="server" CssClass="form-select"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvMovie" runat="server" ControlToValidate="ddlMovie"
                            InitialValue="" ErrorMessage="Select a movie" CssClass="text-danger" Display="Dynamic" ValidationGroup="ShowForm" />
                    </div>
                    <div class="col-md-3 mb-3">
                        <label class="form-label">Hall</label>
                        <asp:DropDownList ID="ddlHall" runat="server" CssClass="form-select"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvHall" runat="server" ControlToValidate="ddlHall"
                            InitialValue="" ErrorMessage="Select a hall" CssClass="text-danger" Display="Dynamic" ValidationGroup="ShowForm" />
                    </div>
                </div>
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success me-2" OnClick="btnSave_Click" ValidationGroup="ShowForm" />
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-secondary" OnClick="btnCancel_Click" CausesValidation="false" />
            </div>
        </div>

        <div class="card">
            <div class="card-header bg-dark text-white">Showtimes List</div>
            <div class="card-body table-responsive">
                <asp:GridView ID="gvShows" runat="server" CssClass="table table-striped table-bordered table-hover"
                    AutoGenerateColumns="False" DataKeyNames="SHOWID"
                    OnRowCommand="gvShows_RowCommand" EmptyDataText="No showtimes found.">
                    <Columns>
                        <asp:BoundField DataField="SHOWID" HeaderText="ID" />
                        <asp:BoundField DataField="SHOWDATE" HeaderText="Show Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="SHOWTIME" HeaderText="Show Time" />
                        <asp:TemplateField HeaderText="Movie">
                            <ItemTemplate>
                                <%# Eval("MOVIETITLE") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Hall (Theater)">
                            <ItemTemplate>
                                <%# Eval("HALLDISPLAY") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditShow" CommandArgument='<%# Eval("SHOWID") %>'
                                    CssClass="btn btn-sm btn-warning me-1" CausesValidation="false">Edit</asp:LinkButton>
                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteShow" CommandArgument='<%# Eval("SHOWID") %>'
                                    CssClass="btn btn-sm btn-danger" CausesValidation="false"
                                    OnClientClick="return confirm('Delete this showtime?');">Delete</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </main>
</asp:Content>
