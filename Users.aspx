<%@ Page Title="User Details" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Users.aspx.vb" Inherits="KumariCinemas.Users" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <h2 class="mb-4">User Details</h2>
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <!-- Input Form -->
        <div class="card mb-4">
            <div class="card-header bg-primary text-white">
                <asp:Label ID="lblFormTitle" runat="server" Text="Add New User"></asp:Label>
            </div>
            <div class="card-body">
                <asp:HiddenField ID="hfUserID" runat="server" />
                <div class="row">
                    <div class="col-md-4 mb-3">
                        <label class="form-label">Username</label>
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername"
                            ErrorMessage="Username is required" CssClass="text-danger" Display="Dynamic" ValidationGroup="UserForm" />
                    </div>
                    <div class="col-md-4 mb-3">
                        <label class="form-label">Email</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" MaxLength="150" TextMode="Email"></asp:TextBox>
                    </div>
                    <div class="col-md-4 mb-3">
                        <label class="form-label">Phone</label>
                        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" MaxLength="20"></asp:TextBox>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4 mb-3">
                        <label class="form-label">Address</label>
                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" MaxLength="255"></asp:TextBox>
                    </div>
                    <div class="col-md-4 mb-3">
                        <label class="form-label">Registration Date</label>
                        <asp:TextBox ID="txtRegDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                    </div>
                </div>
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success me-2" OnClick="btnSave_Click" ValidationGroup="UserForm" />
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-secondary" OnClick="btnCancel_Click" CausesValidation="false" />
            </div>
        </div>

        <!-- List View -->
        <div class="card">
            <div class="card-header bg-dark text-white">User List</div>
            <div class="card-body table-responsive">
                <asp:GridView ID="gvUsers" runat="server" CssClass="table table-striped table-bordered table-hover"
                    AutoGenerateColumns="False" DataKeyNames="USERID"
                    OnRowCommand="gvUsers_RowCommand" EmptyDataText="No users found.">
                    <Columns>
                        <asp:BoundField DataField="USERID" HeaderText="ID" ReadOnly="true" />
                        <asp:BoundField DataField="USERNAME" HeaderText="Username" />
                        <asp:BoundField DataField="EMAIL" HeaderText="Email" />
                        <asp:BoundField DataField="PHONE" HeaderText="Phone" />
                        <asp:BoundField DataField="ADDRESS" HeaderText="Address" />
                        <asp:BoundField DataField="REGISTRATIONDATE" HeaderText="Reg. Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditUser" CommandArgument='<%# Eval("USERID") %>'
                                    CssClass="btn btn-sm btn-warning me-1" CausesValidation="false">Edit</asp:LinkButton>
                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteUser" CommandArgument='<%# Eval("USERID") %>'
                                    CssClass="btn btn-sm btn-danger" CausesValidation="false"
                                    OnClientClick="return confirm('Are you sure you want to delete this user?');">Delete</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </main>
</asp:Content>
