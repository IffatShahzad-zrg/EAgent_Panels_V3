Imports System.Data.SqlClient
Public Class ClsReport

#Region "Variables"
    'Private dac As clsDBAccess

    Dim _ViewName As String

    Shared _clsDBAccess As New ClsDbAccess

#End Region


#Region "Properties"
    Public Property PViewName() As String
        Get
            Return _ViewName
        End Get
        Set(ByVal value As String)
            _ViewName = value
        End Set
    End Property
#End Region

#Region "Simple Report"
    Public Function Simple(ByVal PViewName As String, ByVal clause As String) As DataTable
        Dim objdt As New DataTable
        Try

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select * from " & PViewName & " " & clause & "", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    objDA.Fill(objdt)
                End Using
                sqlCon.Close()
            End Using
            'objdt = dac.getDataTable("select * from " & PViewName & " " & clause & " ")

        Catch ex As Exception
            Logger.catchFunc("", "Cls_ShowReport", "Simple", ex)
        End Try
        Return objdt
    End Function


#End Region


#Region " Report Name"
    Public Function ReportName(ByVal Report As String) As DataTable
        Dim objdt As New DataTable
        Try
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select * from Report where Name = '" & Report & "'", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    objDA.Fill(objdt)
                End Using
                sqlCon.Close()
            End Using
            'objdt = dac.getDataTable("select * from Report where Name = '" & Report & "'")

        Catch ex As Exception
        End Try
        Return objdt
    End Function
#End Region

End Class


