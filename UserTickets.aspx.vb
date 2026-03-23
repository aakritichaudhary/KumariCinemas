Imports Oracle.ManagedDataAccess.Client

Public Class UserTickets
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadUsers()
        End If
    End Sub

    Private Sub LoadUsers()
        ddlUser.Items.Clear()
        ddlUser.Items.Add(New Web.UI.WebControls.ListItem("-- Select User --", ""))
        Dim dt = DBHelper.ExecuteQuery("SELECT UserID, Username FROM Users ORDER BY Username")
        For Each row As Data.DataRow In dt.Rows
            ddlUser.Items.Add(New Web.UI.WebControls.ListItem(row("USERNAME").ToString(), row("USERID").ToString()))
        Next
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs)
        If String.IsNullOrEmpty(ddlUser.SelectedValue) Then
            lblMessage.Text = "Please select a user."
            lblMessage.CssClass = "alert alert-warning d-block"
            lblMessage.Visible = True
            pnlUserDetails.Visible = False
            Return
        End If

        lblMessage.Visible = False
        Dim userId = Convert.ToInt32(ddlUser.SelectedValue)

        ' Load user details
        Dim dtUser = DBHelper.ExecuteQuery("SELECT * FROM Users WHERE UserID = :p_userid", {New OracleParameter(":p_userid", userId)})
        If dtUser.Rows.Count > 0 Then
            Dim row = dtUser.Rows(0)
            lblUsername.Text = row("USERNAME").ToString()
            lblEmail.Text = row("EMAIL").ToString()
            lblPhone.Text = row("PHONE").ToString()
            lblAddress.Text = row("ADDRESS").ToString()
        End If

        ' SQL: Show tickets bought by this user in the last 6 months
        Dim sql = "SELECT t.TicketID, m.Title AS MovieTitle, s.ShowDate, s.ShowTime, " &
                  "th.TheaterName || ' - ' || h.HallName AS TheaterHall, " &
                  "t.SeatNumber, t.TicketPrice, t.TicketStatus, t.PaymentStatus, t.PurchaseDateTime " &
                  "FROM Tickets t " &
                  "JOIN Bookings b ON t.BookingID = b.BookingID " &
                  "JOIN Shows s ON t.ShowID = s.ShowID " &
                  "JOIN Movies m ON s.MovieID = m.MovieID " &
                  "JOIN Halls h ON s.HallID = h.HallID " &
                  "JOIN Theaters th ON h.TheaterID = th.TheaterID " &
                  "WHERE b.UserID = :p_userid " &
                  "AND t.PurchaseDateTime >= ADD_MONTHS(SYSDATE, -6) " &
                  "ORDER BY t.PurchaseDateTime DESC"

        Dim dtTickets = DBHelper.ExecuteQuery(sql, {New OracleParameter(":p_userid", userId)})
        gvUserTickets.DataSource = dtTickets
        gvUserTickets.DataBind()
        pnlUserDetails.Visible = True
    End Sub

End Class
