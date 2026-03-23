<%@ Page Title="Movie Occupancy Report" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MovieOccupancy.aspx.vb" Inherits="KumariCinemas.MovieOccupancy" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <h2 class="mb-4">Movie Theater Occupancy Report</h2>
        <p class="text-muted">For any movie, view the top 3 theater/city/halls with maximum seat occupancy based on percentage. Only paid tickets are counted.</p>
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <!-- Filter -->
        <div class="card mb-4">
            <div class="card-header bg-primary text-white">Filter by Movie</div>
            <div class="card-body">
                <div class="row align-items-end">
                    <div class="col-md-5 mb-3">
                        <label class="form-label">Select Movie</label>
                        <asp:DropDownList ID="ddlMovie" runat="server" CssClass="form-select"></asp:DropDownList>
                    </div>
                    <div class="col-md-3 mb-3">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                    </div>
                </div>
            </div>
        </div>

        <!-- Movie Info -->
        <asp:Panel ID="pnlDetails" runat="server" Visible="false">
            <div class="card mb-4">
                <div class="card-header bg-success text-white">Movie Information</div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-md-3"><strong>Title:</strong> <asp:Label ID="lblTitle" runat="server"></asp:Label></div>
                        <div class="col-md-2"><strong>Genre:</strong> <asp:Label ID="lblGenre" runat="server"></asp:Label></div>
                        <div class="col-md-2"><strong>Language:</strong> <asp:Label ID="lblLanguage" runat="server"></asp:Label></div>
                        <div class="col-md-2"><strong>Duration:</strong> <asp:Label ID="lblDuration" runat="server"></asp:Label></div>
                        <div class="col-md-3"><strong>Release Date:</strong> <asp:Label ID="lblReleaseDate" runat="server"></asp:Label></div>
                    </div>
                </div>
            </div>

            <div class="card">
                <div class="card-header bg-dark text-white">Top 3 Theater/Halls by Seat Occupancy (Paid Tickets Only)</div>
                <div class="card-body table-responsive">
                    <asp:GridView ID="gvOccupancy" runat="server" CssClass="table table-striped table-bordered table-hover"
                        AutoGenerateColumns="False" EmptyDataText="No occupancy data found for this movie.">
                        <Columns>
                            <asp:BoundField DataField="RANKNO" HeaderText="Rank" />
                            <asp:BoundField DataField="THEATERNAME" HeaderText="Theater" />
                            <asp:BoundField DataField="THEATERLOCATION" HeaderText="City/Location" />
                            <asp:BoundField DataField="HALLNAME" HeaderText="Hall" />
                            <asp:BoundField DataField="HALLCAPACITY" HeaderText="Hall Capacity" />
                            <asp:BoundField DataField="TOTALSHOWS" HeaderText="Total Shows" />
                            <asp:BoundField DataField="TOTALSEATCAPACITY" HeaderText="Total Seat Capacity" />
                            <asp:BoundField DataField="PAIDTICKETS" HeaderText="Paid Tickets" />
                            <asp:BoundField DataField="OCCUPANCYPERCENT" HeaderText="Occupancy %" DataFormatString="{0:N2}%" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>
    </main>
</asp:Content>
