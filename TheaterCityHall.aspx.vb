Imports Oracle.ManagedDataAccess.Client

Public Class TheaterCityHall
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindTheaterGrid()
            BindHallGrid()
            LoadTheaterDropdown()
        End If
    End Sub

    ' ===== THEATER SECTION =====
    Private Sub BindTheaterGrid()
        Dim dt = DBHelper.ExecuteQuery("SELECT TheaterID, TheaterName, TheaterLocation, OpeningTime, ClosingTime FROM Theaters ORDER BY TheaterID")
        gvTheaters.DataSource = dt
        gvTheaters.DataBind()
    End Sub

    Protected Sub btnSaveTheater_Click(sender As Object, e As EventArgs)
        Try
            If String.IsNullOrEmpty(hfTheaterID.Value) Then
                Dim newId = DBHelper.ExecuteScalar("SELECT NVL(MAX(TheaterID),0)+1 FROM Theaters")
                Dim sql = "INSERT INTO Theaters (TheaterID, TheaterName, TheaterLocation, OpeningTime, ClosingTime) VALUES (:tid, :tname, :tloc, :otime, :ctime)"
                Dim params() As OracleParameter = {
                    New OracleParameter(":tid", Convert.ToInt32(newId)),
                    New OracleParameter(":tname", txtTheaterName.Text.Trim()),
                    New OracleParameter(":tloc", If(String.IsNullOrEmpty(txtTheaterLocation.Text.Trim()), CObj(DBNull.Value), txtTheaterLocation.Text.Trim())),
                    New OracleParameter(":otime", If(String.IsNullOrEmpty(txtOpeningTime.Text.Trim()), CObj(DBNull.Value), txtOpeningTime.Text.Trim())),
                    New OracleParameter(":ctime", If(String.IsNullOrEmpty(txtClosingTime.Text.Trim()), CObj(DBNull.Value), txtClosingTime.Text.Trim()))
                }
                DBHelper.ExecuteNonQuery(sql, params)
                ShowMessage("Theater added successfully!", True)
            Else
                Dim sql = "UPDATE Theaters SET TheaterName=:tname, TheaterLocation=:tloc, OpeningTime=:otime, ClosingTime=:ctime WHERE TheaterID=:tid"
                Dim params() As OracleParameter = {
                    New OracleParameter(":tname", txtTheaterName.Text.Trim()),
                    New OracleParameter(":tloc", If(String.IsNullOrEmpty(txtTheaterLocation.Text.Trim()), CObj(DBNull.Value), txtTheaterLocation.Text.Trim())),
                    New OracleParameter(":otime", If(String.IsNullOrEmpty(txtOpeningTime.Text.Trim()), CObj(DBNull.Value), txtOpeningTime.Text.Trim())),
                    New OracleParameter(":ctime", If(String.IsNullOrEmpty(txtClosingTime.Text.Trim()), CObj(DBNull.Value), txtClosingTime.Text.Trim())),
                    New OracleParameter(":tid", Convert.ToInt32(hfTheaterID.Value))
                }
                DBHelper.ExecuteNonQuery(sql, params)
                ShowMessage("Theater updated successfully!", True)
            End If
            ClearTheaterForm()
            BindTheaterGrid()
            LoadTheaterDropdown()
        Catch ex As Exception
            ShowMessage("Error: " & ex.Message, False)
        End Try
    End Sub

    Protected Sub gvTheaters_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        Dim theaterId = Convert.ToInt32(e.CommandArgument)
        If e.CommandName = "EditTheater" Then
            Dim dt = DBHelper.ExecuteQuery("SELECT * FROM Theaters WHERE TheaterID = :tid", {New OracleParameter(":tid", theaterId)})
            If dt.Rows.Count > 0 Then
                Dim row = dt.Rows(0)
                hfTheaterID.Value = row("THEATERID").ToString()
                txtTheaterName.Text = row("THEATERNAME").ToString()
                txtTheaterLocation.Text = row("THEATERLOCATION").ToString()
                txtOpeningTime.Text = row("OPENINGTIME").ToString()
                txtClosingTime.Text = row("CLOSINGTIME").ToString()
                lblTheaterFormTitle.Text = "Edit Theater"
            End If
        ElseIf e.CommandName = "DeleteTheater" Then
            Try
                DBHelper.ExecuteNonQuery("DELETE FROM Theaters WHERE TheaterID = :tid", {New OracleParameter(":tid", theaterId)})
                ShowMessage("Theater deleted successfully!", True)
                BindTheaterGrid()
                LoadTheaterDropdown()
            Catch ex As Exception
                ShowMessage("Error deleting theater: " & ex.Message, False)
            End Try
        End If
    End Sub

    Protected Sub btnCancelTheater_Click(sender As Object, e As EventArgs)
        ClearTheaterForm()
    End Sub

    Private Sub ClearTheaterForm()
        hfTheaterID.Value = ""
        txtTheaterName.Text = ""
        txtTheaterLocation.Text = ""
        txtOpeningTime.Text = ""
        txtClosingTime.Text = ""
        lblTheaterFormTitle.Text = "Add New Theater"
    End Sub

    ' ===== HALL SECTION =====
    Private Sub LoadTheaterDropdown()
        ddlTheater.Items.Clear()
        ddlTheater.Items.Add(New Web.UI.WebControls.ListItem("-- Select Theater --", ""))
        Dim dt = DBHelper.ExecuteQuery("SELECT TheaterID, TheaterName || ' - ' || TheaterLocation AS DisplayText FROM Theaters ORDER BY TheaterName")
        For Each row As Data.DataRow In dt.Rows
            ddlTheater.Items.Add(New Web.UI.WebControls.ListItem(row("DISPLAYTEXT").ToString(), row("THEATERID").ToString()))
        Next
    End Sub

    Private Sub BindHallGrid()
        Dim sql = "SELECT h.HallID, h.HallName, h.HallNumber, h.HallCapacity, h.TheaterID, t.TheaterName || ' - ' || t.TheaterLocation AS TheaterName " &
                  "FROM Halls h JOIN Theaters t ON h.TheaterID = t.TheaterID ORDER BY h.HallID"
        Dim dt = DBHelper.ExecuteQuery(sql)
        gvHalls.DataSource = dt
        gvHalls.DataBind()
    End Sub

    Protected Sub btnSaveHall_Click(sender As Object, e As EventArgs)
        Try
            If String.IsNullOrEmpty(hfHallID.Value) Then
                Dim newId = DBHelper.ExecuteScalar("SELECT NVL(MAX(HallID),0)+1 FROM Halls")
                Dim sql = "INSERT INTO Halls (HallID, HallName, HallNumber, HallCapacity, TheaterID) VALUES (:hid, :hname, :hnum, :hcap, :tid)"
                Dim params() As OracleParameter = {
                    New OracleParameter(":hid", Convert.ToInt32(newId)),
                    New OracleParameter(":hname", txtHallName.Text.Trim()),
                    New OracleParameter(":hnum", If(String.IsNullOrEmpty(txtHallNumber.Text), CObj(DBNull.Value), CObj(Convert.ToInt32(txtHallNumber.Text)))),
                    New OracleParameter(":hcap", If(String.IsNullOrEmpty(txtHallCapacity.Text), CObj(DBNull.Value), CObj(Convert.ToInt32(txtHallCapacity.Text)))),
                    New OracleParameter(":tid", Convert.ToInt32(ddlTheater.SelectedValue))
                }
                DBHelper.ExecuteNonQuery(sql, params)
                ShowMessage("Hall added successfully!", True)
            Else
                Dim sql = "UPDATE Halls SET HallName=:hname, HallNumber=:hnum, HallCapacity=:hcap, TheaterID=:tid WHERE HallID=:hid"
                Dim params() As OracleParameter = {
                    New OracleParameter(":hname", txtHallName.Text.Trim()),
                    New OracleParameter(":hnum", If(String.IsNullOrEmpty(txtHallNumber.Text), CObj(DBNull.Value), CObj(Convert.ToInt32(txtHallNumber.Text)))),
                    New OracleParameter(":hcap", If(String.IsNullOrEmpty(txtHallCapacity.Text), CObj(DBNull.Value), CObj(Convert.ToInt32(txtHallCapacity.Text)))),
                    New OracleParameter(":tid", Convert.ToInt32(ddlTheater.SelectedValue)),
                    New OracleParameter(":hid", Convert.ToInt32(hfHallID.Value))
                }
                DBHelper.ExecuteNonQuery(sql, params)
                ShowMessage("Hall updated successfully!", True)
            End If
            ClearHallForm()
            BindHallGrid()
        Catch ex As Exception
            ShowMessage("Error: " & ex.Message, False)
        End Try
    End Sub

    Protected Sub gvHalls_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        Dim hallId = Convert.ToInt32(e.CommandArgument)
        If e.CommandName = "EditHall" Then
            Dim dt = DBHelper.ExecuteQuery("SELECT * FROM Halls WHERE HallID = :hid", {New OracleParameter(":hid", hallId)})
            If dt.Rows.Count > 0 Then
                Dim row = dt.Rows(0)
                hfHallID.Value = row("HALLID").ToString()
                txtHallName.Text = row("HALLNAME").ToString()
                txtHallNumber.Text = row("HALLNUMBER").ToString()
                txtHallCapacity.Text = row("HALLCAPACITY").ToString()
                ddlTheater.SelectedValue = row("THEATERID").ToString()
                lblHallFormTitle.Text = "Edit Hall"
            End If
        ElseIf e.CommandName = "DeleteHall" Then
            Try
                DBHelper.ExecuteNonQuery("DELETE FROM Halls WHERE HallID = :hid", {New OracleParameter(":hid", hallId)})
                ShowMessage("Hall deleted successfully!", True)
                BindHallGrid()
            Catch ex As Exception
                ShowMessage("Error deleting hall: " & ex.Message, False)
            End Try
        End If
    End Sub

    Protected Sub btnCancelHall_Click(sender As Object, e As EventArgs)
        ClearHallForm()
    End Sub

    Private Sub ClearHallForm()
        hfHallID.Value = ""
        txtHallName.Text = ""
        txtHallNumber.Text = ""
        txtHallCapacity.Text = ""
        If ddlTheater.Items.Count > 0 Then ddlTheater.SelectedIndex = 0
        lblHallFormTitle.Text = "Add New Hall"
    End Sub

    Private Sub ShowMessage(msg As String, isSuccess As Boolean)
        lblMessage.Text = msg
        lblMessage.CssClass = If(isSuccess, "alert alert-success d-block", "alert alert-danger d-block")
        lblMessage.Visible = True
    End Sub

End Class
