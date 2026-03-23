Imports Oracle.ManagedDataAccess.Client

Public Class MovieOccupancy
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadMovies()
        End If
    End Sub

    Private Sub LoadMovies()
        ddlMovie.Items.Clear()
        ddlMovie.Items.Add(New Web.UI.WebControls.ListItem("-- Select Movie --", ""))
        Dim dt = DBHelper.ExecuteQuery("SELECT MovieID, Title FROM Movies ORDER BY Title")
        For Each row As Data.DataRow In dt.Rows
            ddlMovie.Items.Add(New Web.UI.WebControls.ListItem(row("TITLE").ToString(), row("MOVIEID").ToString()))
        Next
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs)
        If String.IsNullOrEmpty(ddlMovie.SelectedValue) Then
            lblMessage.Text = "Please select a movie."
            lblMessage.CssClass = "alert alert-warning d-block"
            lblMessage.Visible = True
            pnlDetails.Visible = False
            Return
        End If

        lblMessage.Visible = False
        Dim movieId = Convert.ToInt32(ddlMovie.SelectedValue)

        ' Load movie details
        Dim dtMovie = DBHelper.ExecuteQuery("SELECT * FROM Movies WHERE MovieID = :mid", {New OracleParameter(":mid", movieId)})
        If dtMovie.Rows.Count > 0 Then
            Dim row = dtMovie.Rows(0)
            lblTitle.Text = row("TITLE").ToString()
            lblGenre.Text = row("GENRE").ToString()
            lblLanguage.Text = row("LANGUAGE").ToString()
            lblDuration.Text = row("DURATION").ToString() & " min"
            If Not IsDBNull(row("RELEASEDATE")) Then
                lblReleaseDate.Text = Convert.ToDateTime(row("RELEASEDATE")).ToString("yyyy-MM-dd")
            End If
        End If

        ' SQL: Top 3 theater/city/halls by seat occupancy percentage
        ' Only PAID tickets count as seat occupancy
        Dim sql = "SELECT * FROM (" &
                  "  SELECT " &
                  "    RANK() OVER (ORDER BY " &
                  "      CASE WHEN (COUNT(s2.ShowID) * h.HallCapacity) > 0 " &
                  "           THEN (COUNT(t.TicketID) * 100.0) / (COUNT(DISTINCT s2.ShowID) * h.HallCapacity) " &
                  "           ELSE 0 END DESC" &
                  "    ) AS RankNo, " &
                  "    th.TheaterName, " &
                  "    th.TheaterLocation, " &
                  "    h.HallName, " &
                  "    h.HallCapacity, " &
                  "    COUNT(DISTINCT s2.ShowID) AS TotalShows, " &
                  "    COUNT(DISTINCT s2.ShowID) * h.HallCapacity AS TotalSeatCapacity, " &
                  "    COUNT(t.TicketID) AS PaidTickets, " &
                  "    CASE WHEN (COUNT(DISTINCT s2.ShowID) * h.HallCapacity) > 0 " &
                  "         THEN (COUNT(t.TicketID) * 100.0) / (COUNT(DISTINCT s2.ShowID) * h.HallCapacity) " &
                  "         ELSE 0 END AS OccupancyPercent " &
                  "  FROM Shows s2 " &
                  "  JOIN Halls h ON s2.HallID = h.HallID " &
                  "  JOIN Theaters th ON h.TheaterID = th.TheaterID " &
                  "  LEFT JOIN Tickets t ON t.ShowID = s2.ShowID AND t.PaymentStatus = 'Paid' " &
                  "  WHERE s2.MovieID = :mid " &
                  "  GROUP BY th.TheaterName, th.TheaterLocation, h.HallName, h.HallCapacity, h.HallID " &
                  ") WHERE RankNo <= 3 " &
                  "ORDER BY RankNo"

        Dim dtOccupancy = DBHelper.ExecuteQuery(sql, {New OracleParameter(":mid", movieId)})
        gvOccupancy.DataSource = dtOccupancy
        gvOccupancy.DataBind()
        pnlDetails.Visible = True
    End Sub

End Class
