Imports Oracle.ManagedDataAccess.Client

Public Class Users
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindGrid()
        End If
    End Sub

    Private Sub BindGrid()
        Dim dt = DBHelper.ExecuteQuery("SELECT UserID, Username, Email, Phone, Address, RegistrationDate FROM Users ORDER BY UserID")
        gvUsers.DataSource = dt
        gvUsers.DataBind()
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs)
        Try
            If String.IsNullOrEmpty(hfUserID.Value) Then
                ' Insert
                Dim newId = DBHelper.ExecuteScalar("SELECT NVL(MAX(UserID),0)+1 FROM Users")
                Dim sql = "INSERT INTO Users (UserID, Username, Email, Phone, Address, RegistrationDate) VALUES (:p_userid, :uname, :email, :phone, :addr, :rdate)"
                Dim params() As OracleParameter = {
                    New OracleParameter(":p_userid", Convert.ToInt32(newId)),
                    New OracleParameter(":uname", txtUsername.Text.Trim()),
                    New OracleParameter(":email", If(String.IsNullOrEmpty(txtEmail.Text.Trim()), CObj(DBNull.Value), txtEmail.Text.Trim())),
                    New OracleParameter(":phone", If(String.IsNullOrEmpty(txtPhone.Text.Trim()), CObj(DBNull.Value), txtPhone.Text.Trim())),
                    New OracleParameter(":addr", If(String.IsNullOrEmpty(txtAddress.Text.Trim()), CObj(DBNull.Value), txtAddress.Text.Trim())),
                    New OracleParameter(":rdate", If(String.IsNullOrEmpty(txtRegDate.Text), CObj(DBNull.Value), CObj(DateTime.Parse(txtRegDate.Text))))
                }
                DBHelper.ExecuteNonQuery(sql, params)
                ShowMessage("User added successfully!", True)
            Else
                ' Update
                Dim sql = "UPDATE Users SET Username=:uname, Email=:email, Phone=:phone, Address=:addr, RegistrationDate=:rdate WHERE UserID=:p_userid"
                Dim params() As OracleParameter = {
                    New OracleParameter(":uname", txtUsername.Text.Trim()),
                    New OracleParameter(":email", If(String.IsNullOrEmpty(txtEmail.Text.Trim()), CObj(DBNull.Value), txtEmail.Text.Trim())),
                    New OracleParameter(":phone", If(String.IsNullOrEmpty(txtPhone.Text.Trim()), CObj(DBNull.Value), txtPhone.Text.Trim())),
                    New OracleParameter(":addr", If(String.IsNullOrEmpty(txtAddress.Text.Trim()), CObj(DBNull.Value), txtAddress.Text.Trim())),
                    New OracleParameter(":rdate", If(String.IsNullOrEmpty(txtRegDate.Text), CObj(DBNull.Value), CObj(DateTime.Parse(txtRegDate.Text)))),
                    New OracleParameter(":p_userid", Convert.ToInt32(hfUserID.Value))
                }
                DBHelper.ExecuteNonQuery(sql, params)
                ShowMessage("User updated successfully!", True)
            End If
            ClearForm()
            BindGrid()
        Catch ex As Exception
            ShowMessage("Error: " & ex.Message, False)
        End Try
    End Sub

    Protected Sub gvUsers_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        Dim userId = Convert.ToInt32(e.CommandArgument)
        If e.CommandName = "EditUser" Then
            Dim dt = DBHelper.ExecuteQuery("SELECT * FROM Users WHERE UserID = :p_userid", {New OracleParameter(":p_userid", userId)})
            If dt.Rows.Count > 0 Then
                Dim row = dt.Rows(0)
                hfUserID.Value = row("USERID").ToString()
                txtUsername.Text = row("USERNAME").ToString()
                txtEmail.Text = row("EMAIL").ToString()
                txtPhone.Text = row("PHONE").ToString()
                txtAddress.Text = row("ADDRESS").ToString()
                If Not IsDBNull(row("REGISTRATIONDATE")) Then
                    txtRegDate.Text = Convert.ToDateTime(row("REGISTRATIONDATE")).ToString("yyyy-MM-dd")
                End If
                lblFormTitle.Text = "Edit User"
            End If
        ElseIf e.CommandName = "DeleteUser" Then
            Try
                DBHelper.ExecuteNonQuery("DELETE FROM Users WHERE UserID = :p_userid", {New OracleParameter(":p_userid", userId)})
                ShowMessage("User deleted successfully!", True)
                BindGrid()
            Catch ex As Exception
                ShowMessage("Error deleting user: " & ex.Message, False)
            End Try
        End If
    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs)
        ClearForm()
    End Sub

    Private Sub ClearForm()
        hfUserID.Value = ""
        txtUsername.Text = ""
        txtEmail.Text = ""
        txtPhone.Text = ""
        txtAddress.Text = ""
        txtRegDate.Text = ""
        lblFormTitle.Text = "Add New User"
    End Sub

    Private Sub ShowMessage(msg As String, isSuccess As Boolean)
        lblMessage.Text = msg
        lblMessage.CssClass = If(isSuccess, "alert alert-success d-block", "alert alert-danger d-block")
        lblMessage.Visible = True
    End Sub

End Class
