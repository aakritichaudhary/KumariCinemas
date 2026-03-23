<%@ Page Title="Theater City Hall Movie" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TheaterCityHallMovie.aspx.vb" Inherits="KumariCinemas.TheaterCityHallMovie" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <h2 class="mb-4">Theater City Hall - Movie Schedule</h2>
        <p class="text-muted">For any theater/city/hall, view the movies and showtimes.</p>
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <!-- Filter -->
        <div class="card mb-4">
            <div class="card-header bg-primary text-white">Filter by Theater / Hall</div>
            <div class="card-body">
                <div class="row align-items-end">
                    <div class="col-md-5 mb-3">
                        <label class="form-label">Select Theater Hall</label>
                        <asp:DropDownList ID="ddlTheaterHall" runat="server" CssClass="form-select"></asp:DropDownList>
                    </div>
                    <div class="col-md-3 mb-3">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                    </div>
                </div>
            </div>
        </div>

        <!-- Theater/Hall Info -->
        <asp:Panel ID="pnlDetails" runat="server" Visible="false">
            <div class="card mb-4">
                <div class="card-header bg-success text-white">Theater &amp; Hall Information</div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-md-3"><strong>Theater:</strong> <asp:Label ID="lblTheaterName" runat="server"></asp:Label></div>
                        <div class="col-md-3"><strong>Location:</strong> <asp:Label ID="lblLocation" runat="server"></asp:Label></div>
                        <div class="col-md-2"><strong>Hall:</strong> <asp:Label ID="lblHallName" runat="server"></asp:Label></div>
                        <div class="col-md-2"><strong>Capacity:</strong> <asp:Label ID="lblCapacity" runat="server"></asp:Label></div>
                        <div class="col-md-2"><strong>Hours:</strong> <asp:Label ID="lblHours" runat="server"></asp:Label></div>
                    </div>
                </div>
            </div>

            <div class="card">
                <div class="card-header bg-dark text-white">Movies &amp; Showtimes</div>
                <div class="card-body table-responsive">
                    <asp:GridView ID="gvMovieSchedule" runat="server" CssClass="table table-striped table-bordered table-hover"
                        AutoGenerateColumns="False" EmptyDataText="No movies scheduled for this hall.">
                        <Columns>
                            <asp:BoundField DataField="MOVIEID" HeaderText="Movie ID" />
                            <asp:BoundField DataField="TITLE" HeaderText="Movie Title" />
                            <asp:BoundField DataField="DURATION" HeaderText="Duration (min)" />
                            <asp:BoundField DataField="LANGUAGE" HeaderText="Language" />
                            <asp:BoundField DataField="GENRE" HeaderText="Genre" />
                            <asp:BoundField DataField="RELEASEDATE" HeaderText="Release Date" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="SHOWDATE" HeaderText="Show Date" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="SHOWTIME" HeaderText="Show Time" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>
    </main>
</asp:Content>
