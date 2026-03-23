Imports Oracle.ManagedDataAccess.Client

Public Class TheaterCityHallMovie
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadTheaterHalls()
        End If
    End Sub

    Private Sub LoadTheaterHalls()
        ddlTheaterHall.Items.Clear()
        ddlTheaterHall.Items.Add(New Web.UI.WebControls.ListItem("-- Select Theater Hall --", ""))
        Dim sql = "SELECT h.HallID, t.TheaterName || ' - ' || t.TheaterLocation || ' | Hall: ' || h.HallName AS DisplayText " &
                  "FROM Halls h JOIN Theaters t ON h.TheaterID = t.TheaterID ORDER BY t.TheaterName, h.HallName"
        Dim dt = DBHelper.ExecuteQuery(sql)
        For Each row As Data.DataRow In dt.Rows
            ddlTheaterHall.Items.Add(New Web.UI.WebControls.ListItem(row("DISPLAYTEXT").ToString(), row("HALLID").ToString()))
        Next
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs)
        If String.IsNullOrEmpty(ddlTheaterHall.SelectedValue) Then
            lblMessage.Text = "Please select a theater hall."
            lblMessage.CssClass = "alert alert-warning d-block"
            lblMessage.Visible = True
            pnlDetails.Visible = False
            Return
        End If

        lblMessage.Visible = False
        Dim hallId = Convert.ToInt32(ddlTheaterHall.SelectedValue)

        ' Load hall & theater details
        Dim dtHall = DBHelper.ExecuteQuery(
            "SELECT h.HallName, h.HallCapacity, t.TheaterName, t.TheaterLocation, t.OpeningTime, t.ClosingTime " &
            "FROM Halls h JOIN Theaters t ON h.TheaterID = t.TheaterID WHERE h.HallID = :hid",
            {New OracleParameter(":hid", hallId)})

        If dtHall.Rows.Count > 0 Then
            Dim row = dtHall.Rows(0)
            lblTheaterName.Text = row("THEATERNAME").ToString()
            lblLocation.Text = row("THEATERLOCATION").ToString()
            lblHallName.Text = row("HALLNAME").ToString()
            lblCapacity.Text = row("HALLCAPACITY").ToString()
            lblHours.Text = row("OPENINGTIME").ToString() & " - " & row("CLOSINGTIME").ToString()
        End If

        ' SQL: For this hall, show all movies and showtimes
        Dim sql = "SELECT m.MovieID, m.Title, m.Duration, m.Language, m.Genre, m.ReleaseDate, " &
                  "s.ShowDate, s.ShowTime " &
                  "FROM Shows s " &
                  "JOIN Movies m ON s.MovieID = m.MovieID " &
                  "WHERE s.HallID = :hid " &
                  "ORDER BY s.ShowDate DESC, s.ShowTime"

        Dim dtSchedule = DBHelper.ExecuteQuery(sql, {New OracleParameter(":hid", hallId)})
        gvMovieSchedule.DataSource = dtSchedule
        gvMovieSchedule.DataBind()
        pnlDetails.Visible = True
    End Sub

End Class
