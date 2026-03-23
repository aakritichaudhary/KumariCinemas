Imports Oracle.ManagedDataAccess.Client
Imports Oracle.ManagedDataAccess.Types
Imports System.Configuration
Imports System.Data

Public Class DBHelper

    Public Shared Function GetConnection() As OracleConnection
        Dim connStr As String = ConfigurationManager.ConnectionStrings("OracleConn").ConnectionString
        Return New OracleConnection(connStr)
    End Function

    Public Shared Function ExecuteQuery(sql As String, Optional params As OracleParameter() = Nothing) As DataTable
        Dim dt As New DataTable()
        Using conn As OracleConnection = GetConnection()
            Using cmd As New OracleCommand(sql, conn)
                If params IsNot Nothing Then
                    cmd.Parameters.AddRange(params)
                End If
                conn.Open()
                Using reader As OracleDataReader = cmd.ExecuteReader()
                    For i As Integer = 0 To reader.FieldCount - 1
                        dt.Columns.Add(reader.GetName(i), GetType(Object))
                    Next

                    While reader.Read()
                        Dim rowValues(reader.FieldCount - 1) As Object
                        For i As Integer = 0 To reader.FieldCount - 1
                            rowValues(i) = SafeGetValue(reader, i)
                        Next
                        dt.Rows.Add(rowValues)
                    End While
                End Using
            End Using
        End Using
        Return dt
    End Function

    Private Shared Function SafeGetValue(reader As OracleDataReader, index As Integer) As Object
        If reader.IsDBNull(index) Then
            Return DBNull.Value
        End If

        Try
            Return reader.GetValue(index)
        Catch ex As InvalidCastException
            Dim oracleValue = reader.GetOracleValue(index)

            If TypeOf oracleValue Is OracleDecimal Then
                Dim numberValue = DirectCast(oracleValue, OracleDecimal)
                If numberValue.IsNull Then
                    Return DBNull.Value
                End If

                Dim parsedDecimal As Decimal
                If Decimal.TryParse(numberValue.ToString(), parsedDecimal) Then
                    Return parsedDecimal
                End If

                Return numberValue.ToString()
            End If

            Return oracleValue
        End Try
    End Function

    Public Shared Function ExecuteNonQuery(sql As String, Optional params As OracleParameter() = Nothing) As Integer
        Using conn As OracleConnection = GetConnection()
            Using cmd As New OracleCommand(sql, conn)
                If params IsNot Nothing Then
                    cmd.Parameters.AddRange(params)
                End If
                conn.Open()
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Shared Function ExecuteScalar(sql As String, Optional params As OracleParameter() = Nothing) As Object
        Using conn As OracleConnection = GetConnection()
            Using cmd As New OracleCommand(sql, conn)
                If params IsNot Nothing Then
                    cmd.Parameters.AddRange(params)
                End If
                conn.Open()
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

End Class
