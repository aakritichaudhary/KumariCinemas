<%@ Page Title="Dashboard" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.vb" Inherits="KumariCinemas._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main>
        <!-- Hero Section -->
        <div class="p-5 mb-4 rounded-3 text-white" style="background: linear-gradient(135deg, #1a1a2e 0%, #16213e 50%, #0f3460 100%);">
            <div class="container-fluid py-3">
                <h1 class="display-5 fw-bold">Kumari Cinemas</h1>
                <p class="col-md-8 fs-5">Cinema Management System - Manage theaters, movies, showtimes, bookings, and tickets all in one place.</p>
            </div>
        </div>

        <!-- Dashboard Stats Cards -->
        <div class="row mb-4">
            <div class="col-md-2">
                <div class="card text-white bg-primary shadow">
                    <div class="card-body text-center">
                        <h5 class="card-title">Users</h5>
                        <h2><asp:Label ID="lblUserCount" runat="server" Text="0"></asp:Label></h2>
                        <a href="Users" class="text-white text-decoration-none">Manage &raquo;</a>
                    </div>
                </div>
            </div>
            <div class="col-md-2">
                <div class="card text-white bg-success shadow">
                    <div class="card-body text-center">
                        <h5 class="card-title">Movies</h5>
                        <h2><asp:Label ID="lblMovieCount" runat="server" Text="0"></asp:Label></h2>
                        <a href="Movies" class="text-white text-decoration-none">Manage &raquo;</a>
                    </div>
                </div>
            </div>
            <div class="col-md-2">
                <div class="card text-white bg-info shadow">
                    <div class="card-body text-center">
                        <h5 class="card-title">Theaters</h5>
                        <h2><asp:Label ID="lblTheaterCount" runat="server" Text="0"></asp:Label></h2>
                        <a href="TheaterCityHall" class="text-white text-decoration-none">Manage &raquo;</a>
                    </div>
                </div>
            </div>
            <div class="col-md-2">
                <div class="card text-white bg-warning shadow">
                    <div class="card-body text-center">
                        <h5 class="card-title">Halls</h5>
                        <h2><asp:Label ID="lblHallCount" runat="server" Text="0"></asp:Label></h2>
                        <a href="TheaterCityHall" class="text-white text-decoration-none">Manage &raquo;</a>
                    </div>
                </div>
            </div>
            <div class="col-md-2">
                <div class="card text-white bg-danger shadow">
                    <div class="card-body text-center">
                        <h5 class="card-title">Shows</h5>
                        <h2><asp:Label ID="lblShowCount" runat="server" Text="0"></asp:Label></h2>
                        <a href="Showtimes" class="text-white text-decoration-none">Manage &raquo;</a>
                    </div>
                </div>
            </div>
            <div class="col-md-2">
                <div class="card text-white bg-dark shadow">
                    <div class="card-body text-center">
                        <h5 class="card-title">Tickets</h5>
                        <h2><asp:Label ID="lblTicketCount" runat="server" Text="0"></asp:Label></h2>
                        <a href="TicketDetails" class="text-white text-decoration-none">Manage &raquo;</a>
                    </div>
                </div>
            </div>
        </div>

        <!-- Quick Links -->
        <div class="row mb-4">
            <div class="col-md-6">
                <div class="card shadow">
                    <div class="card-header bg-dark text-white"><strong>Basic Forms</strong></div>
                    <div class="list-group list-group-flush">
                        <a href="Users" class="list-group-item list-group-item-action">User Details - Manage registered users</a>
                        <a href="Movies" class="list-group-item list-group-item-action">Movie Details - Manage movie catalog</a>
                        <a href="TheaterCityHall" class="list-group-item list-group-item-action">Theater &amp; Hall Details - Manage theaters and halls</a>
                        <a href="Showtimes" class="list-group-item list-group-item-action">Showtimes Details - Schedule movie shows</a>
                        <a href="TicketDetails" class="list-group-item list-group-item-action">Ticket Details - Manage bookings and tickets</a>
                    </div>
                </div>
            </div>
            <div class="col-md-6">
                <div class="card shadow">
                    <div class="card-header bg-dark text-white"><strong>Reports (Complex Forms)</strong></div>
                    <div class="list-group list-group-flush">
                        <a href="UserTickets" class="list-group-item list-group-item-action">User Tickets - View user ticket history (last 6 months)</a>
                        <a href="TheaterCityHallMovie" class="list-group-item list-group-item-action">Theater Movie Schedule - View movies by theater/hall</a>
                        <a href="MovieOccupancy" class="list-group-item list-group-item-action">Movie Occupancy - Top 3 halls by seat occupancy %</a>
                    </div>
                </div>
            </div>
        </div>

        <!-- Recent Movies -->
        <div class="card shadow mb-4">
            <div class="card-header bg-success text-white"><strong>Recent Movies</strong></div>
            <div class="card-body table-responsive">
                <asp:GridView ID="gvRecentMovies" runat="server" CssClass="table table-striped table-bordered"
                    AutoGenerateColumns="False" EmptyDataText="No movies in the system yet.">
                    <Columns>
                        <asp:BoundField DataField="TITLE" HeaderText="Title" />
                        <asp:BoundField DataField="GENRE" HeaderText="Genre" />
                        <asp:BoundField DataField="LANGUAGE" HeaderText="Language" />
                        <asp:BoundField DataField="DURATION" HeaderText="Duration (min)" />
                        <asp:BoundField DataField="RELEASEDATE" HeaderText="Release Date" DataFormatString="{0:yyyy-MM-dd}" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </main>

</asp:Content>
