<%@ Page Title="Movie Details" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Movies.aspx.vb" Inherits="KumariCinemas.Movies" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <h2 class="mb-4">Movie Details</h2>
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <div class="card mb-4">
            <div class="card-header bg-primary text-white">
                <asp:Label ID="lblFormTitle" runat="server" Text="Add New Movie"></asp:Label>
            </div>
            <div class="card-body">
                <asp:HiddenField ID="hfMovieID" runat="server" />
                <div class="row">
                    <div class="col-md-4 mb-3">
                        <label class="form-label">Title</label>
                        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" MaxLength="150"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvTitle" runat="server" ControlToValidate="txtTitle"
                            ErrorMessage="Title is required" CssClass="text-danger" Display="Dynamic" ValidationGroup="MovieForm" />
                    </div>
                    <div class="col-md-4 mb-3">
                        <label class="form-label">Duration (minutes)</label>
                        <asp:TextBox ID="txtDuration" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                    </div>
                    <div class="col-md-4 mb-3">
                        <label class="form-label">Language</label>
                        <asp:TextBox ID="txtLanguage" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4 mb-3">
                        <label class="form-label">Genre</label>
                        <asp:TextBox ID="txtGenre" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                    </div>
                    <div class="col-md-4 mb-3">
                        <label class="form-label">Release Date</label>
                        <asp:TextBox ID="txtReleaseDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                    </div>
                </div>
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success me-2" OnClick="btnSave_Click" ValidationGroup="MovieForm" />
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-secondary" OnClick="btnCancel_Click" CausesValidation="false" />
            </div>
        </div>

        <div class="card">
            <div class="card-header bg-dark text-white">Movie List</div>
            <div class="card-body table-responsive">
                <asp:GridView ID="gvMovies" runat="server" CssClass="table table-striped table-bordered table-hover"
                    AutoGenerateColumns="False" DataKeyNames="MOVIEID"
                    OnRowCommand="gvMovies_RowCommand" EmptyDataText="No movies found.">
                    <Columns>
                        <asp:BoundField DataField="MOVIEID" HeaderText="ID" ReadOnly="true" />
                        <asp:BoundField DataField="TITLE" HeaderText="Title" />
                        <asp:BoundField DataField="DURATION" HeaderText="Duration (min)" />
                        <asp:BoundField DataField="LANGUAGE" HeaderText="Language" />
                        <asp:BoundField DataField="GENRE" HeaderText="Genre" />
                        <asp:BoundField DataField="RELEASEDATE" HeaderText="Release Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditMovie" CommandArgument='<%# Eval("MOVIEID") %>'
                                    CssClass="btn btn-sm btn-warning me-1" CausesValidation="false">Edit</asp:LinkButton>
                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteMovie" CommandArgument='<%# Eval("MOVIEID") %>'
                                    CssClass="btn btn-sm btn-danger" CausesValidation="false"
                                    OnClientClick="return confirm('Are you sure you want to delete this movie?');">Delete</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </main>
</asp:Content>
