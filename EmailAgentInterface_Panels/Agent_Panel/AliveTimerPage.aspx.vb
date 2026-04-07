Imports System.Data.SqlClient
Imports System.Web.Services

Public Class AliveTimerPage
    Inherits System.Web.UI.Page

    Shared _clsDBAccess As New ClsDbAccess
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub
    <WebMethod(EnableSession:=True)>
    Public Shared Function UpdateAliveTimer() As String

        Dim context As HttpContext = HttpContext.Current

        Try
            If context IsNot Nothing Then
                If context.Session("UserID") = Nothing Then
                    Logger.logActivity("", "AliveTimerPage", "UpdateAliveTimer", "Session('UserID') is null while updating user/agent alive timer")
                    context.Response.Redirect("../Logout.aspx")
                Else



                    Dim rtnStr As String = ""


                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Update Users set LastUserAliveTime =  @dt where UserId =  @Userid", sqlCon)
                            com.Parameters.AddWithValue("@dt", DateTime.Now.ToString)
                            com.Parameters.AddWithValue("@Userid", context.Session("UserID"))
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using

                    rtnStr = "1"

                    Return rtnStr

                End If
            Else
                Return "ERROR: Not authorized."
            End If
        Catch EX As Exception

            Logger.catchFunc("", "AliveTimerPage", "UpdateAliveTimer", EX)
            Return "Exception: " & EX.Message
        End Try
        Return Nothing
    End Function
End Class