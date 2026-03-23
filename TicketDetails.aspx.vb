Imports Oracle.ManagedDataAccess.Client

Public Class TicketDetails
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadDropdowns()
            BindBookingGrid()
            BindTicketGrid()
        End If
    End Sub

    Private Sub LoadDropdowns()
        ' Users for booking
        ddlBookingUser.Items.Clear()
        ddlBookingUser.Items.Add(New Web.UI.WebControls.ListItem("-- Select User --", ""))
        Dim dtUsers = DBHelper.ExecuteQuery("SELECT UserID, Username FROM Users ORDER BY Username")
        For Each row As Data.DataRow In dtUsers.Rows
            ddlBookingUser.Items.Add(New Web.UI.WebControls.ListItem(row("USERNAME").ToString(), row("USERID").ToString()))
        Next

        ' Bookings for ticket
        ddlBooking.Items.Clear()
        ddlBooking.Items.Add(New Web.UI.WebControls.ListItem("-- Select Booking --", ""))
        Dim dtBookings = DBHelper.ExecuteQuery("SELECT b.BookingID, 'Booking #' || b.BookingID || ' - ' || u.Username AS DisplayText FROM Bookings b JOIN Users u ON b.UserID = u.UserID ORDER BY b.BookingID DESC")
        For Each row As Data.DataRow In dtBookings.Rows
            ddlBooking.Items.Add(New Web.UI.WebControls.ListItem(row("DISPLAYTEXT").ToString(), row("BOOKINGID").ToString()))
        Next

        ' Shows for ticket
        ddlShow.Items.Clear()
        ddlShow.Items.Add(New Web.UI.WebControls.ListItem("-- Select Show --", ""))
        Dim dtShows = DBHelper.ExecuteQuery("SELECT s.ShowID, m.Title || ' - ' || TO_CHAR(s.ShowDate,'YYYY-MM-DD') || ' ' || s.ShowTime AS DisplayText FROM Shows s JOIN Movies m ON s.MovieID = m.MovieID ORDER BY s.ShowDate DESC")
        For Each row As Data.DataRow In dtShows.Rows
            ddlShow.Items.Add(New Web.UI.WebControls.ListItem(row("DISPLAYTEXT").ToString(), row("SHOWID").ToString()))
        Next

        ' Price categories
        ddlPriceCategory.Items.Clear()
        ddlPriceCategory.Items.Add(New Web.UI.WebControls.ListItem("-- Select --", ""))
        Dim dtPrices = DBHelper.ExecuteQuery("SELECT PriceID, 'Rs.' || TicketPrice || CASE WHEN IsPublicHoliday='Yes' THEN ' (Holiday)' ELSE ' (Regular)' END AS DisplayText FROM Ticket_Prices ORDER BY TicketPrice")
        For Each row As Data.DataRow In dtPrices.Rows
            ddlPriceCategory.Items.Add(New Web.UI.WebControls.ListItem(row("DISPLAYTEXT").ToString(), row("PRICEID").ToString()))
        Next
    End Sub

    ' ===== BOOKING SECTION =====
    Private Sub BindBookingGrid()
        Dim sql = "SELECT b.BookingID, u.Username, b.BookingStatus, b.PaymentMethod, b.BookingDateTime, b.UserID " &
                  "FROM Bookings b JOIN Users u ON b.UserID = u.UserID ORDER BY b.BookingID DESC"
        gvBookings.DataSource = DBHelper.ExecuteQuery(sql)
        gvBookings.DataBind()
    End Sub

    Protected Sub btnSaveBooking_Click(sender As Object, e As EventArgs)
        Try
            Dim bookingDT As Object = DBNull.Value
            If Not String.IsNullOrEmpty(txtBookingDateTime.Text) Then
                bookingDT = DateTime.Parse(txtBookingDateTime.Text)
            Else
                bookingDT = DateTime.Now
            End If

            If String.IsNullOrEmpty(hfBookingID.Value) Then
                Dim newId = DBHelper.ExecuteScalar("SELECT NVL(MAX(BookingID),0)+1 FROM Bookings")
                Dim sql = "INSERT INTO Bookings (BookingID, BookingDateTime, BookingStatus, PaymentMethod, UserID) VALUES (:bid, :bdt, :bstatus, :pmethod, :p_userid)"
                Dim params() As OracleParameter = {
                    New OracleParameter(":bid", Convert.ToInt32(newId)),
                    New OracleParameter(":bdt", bookingDT),
                    New OracleParameter(":bstatus", ddlBookingStatus.SelectedValue),
                    New OracleParameter(":pmethod", ddlPaymentMethod.SelectedValue),
                    New OracleParameter(":p_userid", Convert.ToInt32(ddlBookingUser.SelectedValue))
                }
                DBHelper.ExecuteNonQuery(sql, params)
                ShowMessage("Booking added successfully!", True)
            Else
                Dim sql = "UPDATE Bookings SET BookingDateTime=:bdt, BookingStatus=:bstatus, PaymentMethod=:pmethod, UserID=:p_userid WHERE BookingID=:bid"
                Dim params() As OracleParameter = {
                    New OracleParameter(":bdt", bookingDT),
                    New OracleParameter(":bstatus", ddlBookingStatus.SelectedValue),
                    New OracleParameter(":pmethod", ddlPaymentMethod.SelectedValue),
                    New OracleParameter(":p_userid", Convert.ToInt32(ddlBookingUser.SelectedValue)),
                    New OracleParameter(":bid", Convert.ToInt32(hfBookingID.Value))
                }
                DBHelper.ExecuteNonQuery(sql, params)
                ShowMessage("Booking updated successfully!", True)
            End If
            ClearBookingForm()
            BindBookingGrid()
            LoadDropdowns()
        Catch ex As Exception
            ShowMessage("Error: " & ex.Message, False)
        End Try
    End Sub

    Protected Sub gvBookings_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        Dim bookingId = Convert.ToInt32(e.CommandArgument)
        If e.CommandName = "EditBooking" Then
            Dim dt = DBHelper.ExecuteQuery("SELECT * FROM Bookings WHERE BookingID = :bid", {New OracleParameter(":bid", bookingId)})
            If dt.Rows.Count > 0 Then
                Dim row = dt.Rows(0)
                hfBookingID.Value = row("BOOKINGID").ToString()
                ddlBookingUser.SelectedValue = row("USERID").ToString()
                ddlBookingStatus.SelectedValue = row("BOOKINGSTATUS").ToString()
                ddlPaymentMethod.SelectedValue = row("PAYMENTMETHOD").ToString()
                If Not IsDBNull(row("BOOKINGDATETIME")) Then
                    txtBookingDateTime.Text = Convert.ToDateTime(row("BOOKINGDATETIME")).ToString("yyyy-MM-ddTHH:mm")
                End If
                lblBookingFormTitle.Text = "Edit Booking"
            End If
        ElseIf e.CommandName = "DeleteBooking" Then
            Try
                DBHelper.ExecuteNonQuery("DELETE FROM Bookings WHERE BookingID = :bid", {New OracleParameter(":bid", bookingId)})
                ShowMessage("Booking deleted successfully!", True)
                BindBookingGrid()
                LoadDropdowns()
            Catch ex As Exception
                ShowMessage("Error deleting booking: " & ex.Message, False)
            End Try
        End If
    End Sub

    Protected Sub btnCancelBooking_Click(sender As Object, e As EventArgs)
        ClearBookingForm()
    End Sub

    Private Sub ClearBookingForm()
        hfBookingID.Value = ""
        If ddlBookingUser.Items.Count > 0 Then ddlBookingUser.SelectedIndex = 0
        ddlBookingStatus.SelectedIndex = 0
        ddlPaymentMethod.SelectedIndex = 0
        txtBookingDateTime.Text = ""
        lblBookingFormTitle.Text = "Add New Booking"
    End Sub

    ' ===== TICKET SECTION =====
    Private Sub BindTicketGrid()
        Dim sql = "SELECT t.TicketID, " &
                  "'#' || b.BookingID || ' - ' || u.Username AS BookingDisplay, " &
                  "m.Title || ' ' || TO_CHAR(s.ShowDate,'YYYY-MM-DD') || ' ' || s.ShowTime AS ShowDisplay, " &
                  "t.SeatNumber, t.TicketPrice, t.TicketStatus, t.PaymentStatus, t.PurchaseDateTime, " &
                  "t.BookingID, t.ShowID, t.PriceID " &
                  "FROM Tickets t " &
                  "JOIN Bookings b ON t.BookingID = b.BookingID " &
                  "JOIN Users u ON b.UserID = u.UserID " &
                  "JOIN Shows s ON t.ShowID = s.ShowID " &
                  "JOIN Movies m ON s.MovieID = m.MovieID " &
                  "ORDER BY t.TicketID DESC"
        gvTickets.DataSource = DBHelper.ExecuteQuery(sql)
        gvTickets.DataBind()
    End Sub

    Protected Sub btnSaveTicket_Click(sender As Object, e As EventArgs)
        Try
            Dim purchaseDT As Object = DBNull.Value
            If Not String.IsNullOrEmpty(txtPurchaseDateTime.Text) Then
                purchaseDT = DateTime.Parse(txtPurchaseDateTime.Text)
            Else
                purchaseDT = DateTime.Now
            End If

            If String.IsNullOrEmpty(hfTicketID.Value) Then
                Dim newId = DBHelper.ExecuteScalar("SELECT NVL(MAX(TicketID),0)+1 FROM Tickets")
                Dim sql = "INSERT INTO Tickets (TicketID, TicketPrice, SeatNumber, TicketStatus, PaymentStatus, PurchaseDateTime, BookingID, ShowID, PriceID) " &
                          "VALUES (:tid, :tprice, :seat, :tstatus, :pstatus, :pdt, :bid, :p_showid, :prid)"
                Dim params() As OracleParameter = {
                    New OracleParameter(":tid", Convert.ToInt32(newId)),
                    New OracleParameter(":tprice", If(String.IsNullOrEmpty(txtTicketPrice.Text), CObj(DBNull.Value), CObj(Convert.ToDecimal(txtTicketPrice.Text)))),
                    New OracleParameter(":seat", If(String.IsNullOrEmpty(txtSeatNumber.Text.Trim()), CObj(DBNull.Value), txtSeatNumber.Text.Trim())),
                    New OracleParameter(":tstatus", ddlTicketStatus.SelectedValue),
                    New OracleParameter(":pstatus", ddlPaymentStatus.SelectedValue),
                    New OracleParameter(":pdt", purchaseDT),
                    New OracleParameter(":bid", Convert.ToInt32(ddlBooking.SelectedValue)),
                    New OracleParameter(":p_showid", Convert.ToInt32(ddlShow.SelectedValue)),
                    New OracleParameter(":prid", If(String.IsNullOrEmpty(ddlPriceCategory.SelectedValue), CObj(DBNull.Value), CObj(Convert.ToInt32(ddlPriceCategory.SelectedValue))))
                }
                DBHelper.ExecuteNonQuery(sql, params)
                ShowMessage("Ticket added successfully!", True)
            Else
                Dim sql = "UPDATE Tickets SET TicketPrice=:tprice, SeatNumber=:seat, TicketStatus=:tstatus, PaymentStatus=:pstatus, " &
                          "PurchaseDateTime=:pdt, BookingID=:bid, ShowID=:p_showid, PriceID=:prid WHERE TicketID=:tid"
                Dim params() As OracleParameter = {
                    New OracleParameter(":tprice", If(String.IsNullOrEmpty(txtTicketPrice.Text), CObj(DBNull.Value), CObj(Convert.ToDecimal(txtTicketPrice.Text)))),
                    New OracleParameter(":seat", If(String.IsNullOrEmpty(txtSeatNumber.Text.Trim()), CObj(DBNull.Value), txtSeatNumber.Text.Trim())),
                    New OracleParameter(":tstatus", ddlTicketStatus.SelectedValue),
                    New OracleParameter(":pstatus", ddlPaymentStatus.SelectedValue),
                    New OracleParameter(":pdt", purchaseDT),
                    New OracleParameter(":bid", Convert.ToInt32(ddlBooking.SelectedValue)),
                    New OracleParameter(":p_showid", Convert.ToInt32(ddlShow.SelectedValue)),
                    New OracleParameter(":prid", If(String.IsNullOrEmpty(ddlPriceCategory.SelectedValue), CObj(DBNull.Value), CObj(Convert.ToInt32(ddlPriceCategory.SelectedValue)))),
                    New OracleParameter(":tid", Convert.ToInt32(hfTicketID.Value))
                }
                DBHelper.ExecuteNonQuery(sql, params)
                ShowMessage("Ticket updated successfully!", True)
            End If
            ClearTicketForm()
            BindTicketGrid()
        Catch ex As Exception
            ShowMessage("Error: " & ex.Message, False)
        End Try
    End Sub

    Protected Sub gvTickets_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        Dim ticketId = Convert.ToInt32(e.CommandArgument)
        If e.CommandName = "EditTicket" Then
            Dim dt = DBHelper.ExecuteQuery("SELECT * FROM Tickets WHERE TicketID = :tid", {New OracleParameter(":tid", ticketId)})
            If dt.Rows.Count > 0 Then
                Dim row = dt.Rows(0)
                hfTicketID.Value = row("TICKETID").ToString()
                txtTicketPrice.Text = row("TICKETPRICE").ToString()
                txtSeatNumber.Text = row("SEATNUMBER").ToString()
                ddlTicketStatus.SelectedValue = row("TICKETSTATUS").ToString()
                ddlPaymentStatus.SelectedValue = row("PAYMENTSTATUS").ToString()
                If Not IsDBNull(row("PURCHASEDATETIME")) Then
                    txtPurchaseDateTime.Text = Convert.ToDateTime(row("PURCHASEDATETIME")).ToString("yyyy-MM-ddTHH:mm")
                End If
                ddlBooking.SelectedValue = row("BOOKINGID").ToString()
                ddlShow.SelectedValue = row("SHOWID").ToString()
                If Not IsDBNull(row("PRICEID")) Then
                    ddlPriceCategory.SelectedValue = row("PRICEID").ToString()
                End If
                lblTicketFormTitle.Text = "Edit Ticket"
            End If
        ElseIf e.CommandName = "DeleteTicket" Then
            Try
                DBHelper.ExecuteNonQuery("DELETE FROM Tickets WHERE TicketID = :tid", {New OracleParameter(":tid", ticketId)})
                ShowMessage("Ticket deleted successfully!", True)
                BindTicketGrid()
            Catch ex As Exception
                ShowMessage("Error deleting ticket: " & ex.Message, False)
            End Try
        End If
    End Sub

    Protected Sub btnCancelTicket_Click(sender As Object, e As EventArgs)
        ClearTicketForm()
    End Sub

    Private Sub ClearTicketForm()
        hfTicketID.Value = ""
        txtTicketPrice.Text = ""
        txtSeatNumber.Text = ""
        ddlTicketStatus.SelectedIndex = 0
        ddlPaymentStatus.SelectedIndex = 0
        txtPurchaseDateTime.Text = ""
        If ddlBooking.Items.Count > 0 Then ddlBooking.SelectedIndex = 0
        If ddlShow.Items.Count > 0 Then ddlShow.SelectedIndex = 0
        If ddlPriceCategory.Items.Count > 0 Then ddlPriceCategory.SelectedIndex = 0
        lblTicketFormTitle.Text = "Add New Ticket"
    End Sub

    Private Sub ShowMessage(msg As String, isSuccess As Boolean)
        lblMessage.Text = msg
        lblMessage.CssClass = If(isSuccess, "alert alert-success d-block", "alert alert-danger d-block")
        lblMessage.Visible = True
    End Sub

End Class
