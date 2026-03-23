Imports Oracle.ManagedDataAccess.Client

Public Class Movies
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindGrid()
        End If
    End Sub

    Private Sub BindGrid()
        Dim dt = DBHelper.ExecuteQuery("SELECT MovieID, Title, Duration, Language, Genre, ReleaseDate FROM Movies ORDER BY MovieID")
        gvMovies.DataSource = dt
        gvMovies.DataBind()
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs)
        Try
            If String.IsNullOrEmpty(hfMovieID.Value) Then
                Dim newId = DBHelper.ExecuteScalar("SELECT NVL(MAX(MovieID),0)+1 FROM Movies")
                Dim sql = "INSERT INTO Movies (MovieID, Title, Duration, Language, Genre, ReleaseDate) VALUES (:mid, :title, :dur, :lang, :genre, :rdate)"
                Dim params() As OracleParameter = {
                    New OracleParameter(":mid", Convert.ToInt32(newId)),
                    New OracleParameter(":title", txtTitle.Text.Trim()),
                    New OracleParameter(":dur", If(String.IsNullOrEmpty(txtDuration.Text), CObj(DBNull.Value), CObj(Convert.ToInt32(txtDuration.Text)))),
                    New OracleParameter(":lang", If(String.IsNullOrEmpty(txtLanguage.Text.Trim()), CObj(DBNull.Value), txtLanguage.Text.Trim())),
                    New OracleParameter(":genre", If(String.IsNullOrEmpty(txtGenre.Text.Trim()), CObj(DBNull.Value), txtGenre.Text.Trim())),
                    New OracleParameter(":rdate", If(String.IsNullOrEmpty(txtReleaseDate.Text), CObj(DBNull.Value), CObj(DateTime.Parse(txtReleaseDate.Text))))
                }
                DBHelper.ExecuteNonQuery(sql, params)
                ShowMessage("Movie added successfully!", True)
            Else
                Dim sql = "UPDATE Movies SET Title=:title, Duration=:dur, Language=:lang, Genre=:genre, ReleaseDate=:rdate WHERE MovieID=:mid"
                Dim params() As OracleParameter = {
                    New OracleParameter(":title", txtTitle.Text.Trim()),
                    New OracleParameter(":dur", If(String.IsNullOrEmpty(txtDuration.Text), CObj(DBNull.Value), CObj(Convert.ToInt32(txtDuration.Text)))),
                    New OracleParameter(":lang", If(String.IsNullOrEmpty(txtLanguage.Text.Trim()), CObj(DBNull.Value), txtLanguage.Text.Trim())),
                    New OracleParameter(":genre", If(String.IsNullOrEmpty(txtGenre.Text.Trim()), CObj(DBNull.Value), txtGenre.Text.Trim())),
                    New OracleParameter(":rdate", If(String.IsNullOrEmpty(txtReleaseDate.Text), CObj(DBNull.Value), CObj(DateTime.Parse(txtReleaseDate.Text)))),
                    New OracleParameter(":mid", Convert.ToInt32(hfMovieID.Value))
                }
                DBHelper.ExecuteNonQuery(sql, params)
                ShowMessage("Movie updated successfully!", True)
            End If
            ClearForm()
            BindGrid()
        Catch ex As Exception
            ShowMessage("Error: " & ex.Message, False)
        End Try
    End Sub

    Protected Sub gvMovies_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        Dim movieId = Convert.ToInt32(e.CommandArgument)
        If e.CommandName = "EditMovie" Then
            Dim dt = DBHelper.ExecuteQuery("SELECT * FROM Movies WHERE MovieID = :mid", {New OracleParameter(":mid", movieId)})
            If dt.Rows.Count > 0 Then
                Dim row = dt.Rows(0)
                hfMovieID.Value = row("MOVIEID").ToString()
                txtTitle.Text = row("TITLE").ToString()
                txtDuration.Text = row("DURATION").ToString()
                txtLanguage.Text = row("LANGUAGE").ToString()
                txtGenre.Text = row("GENRE").ToString()
                If Not IsDBNull(row("RELEASEDATE")) Then
                    txtReleaseDate.Text = Convert.ToDateTime(row("RELEASEDATE")).ToString("yyyy-MM-dd")
                End If
                lblFormTitle.Text = "Edit Movie"
            End If
        ElseIf e.CommandName = "DeleteMovie" Then
            Try
                DBHelper.ExecuteNonQuery("DELETE FROM Movies WHERE MovieID = :mid", {New OracleParameter(":mid", movieId)})
                ShowMessage("Movie deleted successfully!", True)
                BindGrid()
            Catch ex As Exception
                ShowMessage("Error deleting movie: " & ex.Message, False)
            End Try
        End If
    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs)
        ClearForm()
    End Sub

    Private Sub ClearForm()
        hfMovieID.Value = ""
        txtTitle.Text = ""
        txtDuration.Text = ""
        txtLanguage.Text = ""
        txtGenre.Text = ""
        txtReleaseDate.Text = ""
        lblFormTitle.Text = "Add New Movie"
    End Sub

    Private Sub ShowMessage(msg As String, isSuccess As Boolean)
        lblMessage.Text = msg
        lblMessage.CssClass = If(isSuccess, "alert alert-success d-block", "alert alert-danger d-block")
        lblMessage.Visible = True
    End Sub

End Class
