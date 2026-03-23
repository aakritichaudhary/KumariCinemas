Imports Oracle.ManagedDataAccess.Client

Public Class Showtimes
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadDropdowns()
            BindGrid()
        End If
    End Sub

    Private Sub LoadDropdowns()
        ' Movies dropdown
        ddlMovie.Items.Clear()
        ddlMovie.Items.Add(New Web.UI.WebControls.ListItem("-- Select Movie --", ""))
        Dim dtMovies = DBHelper.ExecuteQuery("SELECT MovieID, Title FROM Movies ORDER BY Title")
        For Each row As Data.DataRow In dtMovies.Rows
            ddlMovie.Items.Add(New Web.UI.WebControls.ListItem(row("TITLE").ToString(), row("MOVIEID").ToString()))
        Next

        ' Halls dropdown
        ddlHall.Items.Clear()
        ddlHall.Items.Add(New Web.UI.WebControls.ListItem("-- Select Hall --", ""))
        Dim dtHalls = DBHelper.ExecuteQuery("SELECT h.HallID, h.HallName || ' - ' || t.TheaterName || ' (' || t.TheaterLocation || ')' AS DisplayText FROM Halls h JOIN Theaters t ON h.TheaterID = t.TheaterID ORDER BY t.TheaterName, h.HallName")
        For Each row As Data.DataRow In dtHalls.Rows
            ddlHall.Items.Add(New Web.UI.WebControls.ListItem(row("DISPLAYTEXT").ToString(), row("HALLID").ToString()))
        Next
    End Sub

    Private Sub BindGrid()
        Dim sql = "SELECT s.ShowID, s.ShowDate, s.ShowTime, m.Title AS MovieTitle, " &
                  "h.HallName || ' - ' || t.TheaterName || ' (' || t.TheaterLocation || ')' AS HallDisplay, " &
                  "s.MovieID, s.HallID " &
                  "FROM Shows s " &
                  "JOIN Movies m ON s.MovieID = m.MovieID " &
                  "JOIN Halls h ON s.HallID = h.HallID " &
                  "JOIN Theaters t ON h.TheaterID = t.TheaterID " &
                  "ORDER BY s.ShowDate DESC, s.ShowTime"
        Dim dt = DBHelper.ExecuteQuery(sql)
        gvShows.DataSource = dt
        gvShows.DataBind()
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs)
        Try
            If String.IsNullOrEmpty(hfShowID.Value) Then
                Dim newId = DBHelper.ExecuteScalar("SELECT NVL(MAX(ShowID),0)+1 FROM Shows")
                Dim sql = "INSERT INTO Shows (ShowID, ShowDate, ShowTime, MovieID, HallID) VALUES (:p_showid, :sdate, :stime, :mid, :hid)"
                Dim params() As OracleParameter = {
                    New OracleParameter(":p_showid", Convert.ToInt32(newId)),
                    New OracleParameter(":sdate", DateTime.Parse(txtShowDate.Text)),
                    New OracleParameter(":stime", If(String.IsNullOrEmpty(txtShowTime.Text.Trim()), CObj(DBNull.Value), txtShowTime.Text.Trim())),
                    New OracleParameter(":mid", Convert.ToInt32(ddlMovie.SelectedValue)),
                    New OracleParameter(":hid", Convert.ToInt32(ddlHall.SelectedValue))
                }
                DBHelper.ExecuteNonQuery(sql, params)
                ShowMessage("Showtime added successfully!", True)
            Else
                Dim sql = "UPDATE Shows SET ShowDate=:sdate, ShowTime=:stime, MovieID=:mid, HallID=:hid WHERE ShowID=:p_showid"
                Dim params() As OracleParameter = {
                    New OracleParameter(":sdate", DateTime.Parse(txtShowDate.Text)),
                    New OracleParameter(":stime", If(String.IsNullOrEmpty(txtShowTime.Text.Trim()), CObj(DBNull.Value), txtShowTime.Text.Trim())),
                    New OracleParameter(":mid", Convert.ToInt32(ddlMovie.SelectedValue)),
                    New OracleParameter(":hid", Convert.ToInt32(ddlHall.SelectedValue)),
                    New OracleParameter(":p_showid", Convert.ToInt32(hfShowID.Value))
                }
                DBHelper.ExecuteNonQuery(sql, params)
                ShowMessage("Showtime updated successfully!", True)
            End If
            ClearForm()
            BindGrid()
        Catch ex As Exception
            ShowMessage("Error: " & ex.Message, False)
        End Try
    End Sub

    Protected Sub gvShows_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        Dim showId = Convert.ToInt32(e.CommandArgument)
        If e.CommandName = "EditShow" Then
            Dim dt = DBHelper.ExecuteQuery("SELECT * FROM Shows WHERE ShowID = :p_showid", {New OracleParameter(":p_showid", showId)})
            If dt.Rows.Count > 0 Then
                Dim row = dt.Rows(0)
                hfShowID.Value = row("SHOWID").ToString()
                If Not IsDBNull(row("SHOWDATE")) Then
                    txtShowDate.Text = Convert.ToDateTime(row("SHOWDATE")).ToString("yyyy-MM-dd")
                End If
                txtShowTime.Text = row("SHOWTIME").ToString()
                ddlMovie.SelectedValue = row("MOVIEID").ToString()
                ddlHall.SelectedValue = row("HALLID").ToString()
                lblFormTitle.Text = "Edit Showtime"
            End If
        ElseIf e.CommandName = "DeleteShow" Then
            Try
                DBHelper.ExecuteNonQuery("DELETE FROM Shows WHERE ShowID = :p_showid", {New OracleParameter(":p_showid", showId)})
                ShowMessage("Showtime deleted successfully!", True)
                BindGrid()
            Catch ex As Exception
                ShowMessage("Error deleting showtime: " & ex.Message, False)
            End Try
        End If
    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs)
        ClearForm()
    End Sub

    Private Sub ClearForm()
        hfShowID.Value = ""
        txtShowDate.Text = ""
        txtShowTime.Text = ""
        If ddlMovie.Items.Count > 0 Then ddlMovie.SelectedIndex = 0
        If ddlHall.Items.Count > 0 Then ddlHall.SelectedIndex = 0
        lblFormTitle.Text = "Add New Showtime"
    End Sub

    Private Sub ShowMessage(msg As String, isSuccess As Boolean)
        lblMessage.Text = msg
        lblMessage.CssClass = If(isSuccess, "alert alert-success d-block", "alert alert-danger d-block")
        lblMessage.Visible = True
    End Sub

End Class
