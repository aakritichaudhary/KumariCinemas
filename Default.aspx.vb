Public Class _Default
    Inherits Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Try
                lblUserCount.Text = DBHelper.ExecuteScalar("SELECT COUNT(*) FROM Users").ToString()
                lblMovieCount.Text = DBHelper.ExecuteScalar("SELECT COUNT(*) FROM Movies").ToString()
                lblTheaterCount.Text = DBHelper.ExecuteScalar("SELECT COUNT(*) FROM Theaters").ToString()
                lblHallCount.Text = DBHelper.ExecuteScalar("SELECT COUNT(*) FROM Halls").ToString()
                lblShowCount.Text = DBHelper.ExecuteScalar("SELECT COUNT(*) FROM Shows").ToString()
                lblTicketCount.Text = DBHelper.ExecuteScalar("SELECT COUNT(*) FROM Tickets").ToString()

                ' Recent movies (top 5)
                Dim dtMovies = DBHelper.ExecuteQuery("SELECT * FROM (SELECT Title, Genre, Language, Duration, ReleaseDate FROM Movies ORDER BY ReleaseDate DESC) WHERE ROWNUM <= 5")
                gvRecentMovies.DataSource = dtMovies
                gvRecentMovies.DataBind()
            Catch ex As Exception
                ' If database is not connected, show zeros
            End Try
        End If
    End Sub
End Class