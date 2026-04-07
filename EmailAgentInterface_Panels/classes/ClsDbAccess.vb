Imports System.Data.SqlClient

Public Class ClsDbAccess

    Dim _ClsEncryption As New ClsEncryption
    Public Shared Function GetConnection() As String

        Return ConfigurationManager.ConnectionStrings("eAgentConnection").ConnectionString
    End Function

    Public Function DecryptedConnection() As String
        Return _ClsEncryption.DecryptSQLPassword(ConfigurationManager.ConnectionStrings("eAgentConnection").ConnectionString)
    End Function

    Public Function DecryptedArchiveConnection() As String
        Dim isArchivingOn As String = ConfigurationManager.AppSettings("IsArchivingOn")
        If isArchivingOn = 1 Then
            Return _ClsEncryption.DecryptSQLPassword(ConfigurationManager.ConnectionStrings("EMSArchiveConnection").ConnectionString)
        End If
    End Function

    Public Function getDatatable(Query As String) As DataTable
        Dim dt As New DataTable
        Using sqlCon = New SqlConnection(DecryptedConnection())
            sqlCon.Open()
            Using com As New SqlCommand(Query, sqlCon)
                Dim objDA As New SqlDataAdapter
                objDA.SelectCommand = com
                objDA.Fill(dt)
            End Using
            sqlCon.Close()
        End Using
        Return dt
    End Function

    Public Sub ExecuteNonQuery(query As String)
        Using sqlCon = New SqlConnection(DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand(query, sqlCon)
                com.ExecuteNonQuery()
            End Using
            sqlCon.Close()
        End Using
    End Sub

    Public Function GetScalar(query As String) As String
        Dim value = ""
        Using sqlCon = New SqlConnection(DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand(query, sqlCon)
                If Not IsDBNull(com.ExecuteScalar()) Then
                    value = com.ExecuteScalar()
                End If
            End Using
            sqlCon.Close()
        End Using
        Return value
    End Function
End Class




