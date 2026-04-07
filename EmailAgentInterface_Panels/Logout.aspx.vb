Imports System.Data.SqlClient
Imports System.IO
Imports System.Web.Hosting

Public Class Logout
    Inherits System.Web.UI.Page

    Shared _clsDBAccess As New ClsDbAccess

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim ip = Request.ServerVariables("REMOTE_HOST")
        If Session("UserID") = Nothing Then
            Logger.logException("", "Logout", "Pageload", "Session(""UserID"") became null therefore clearing session without logout entry")
            ClearSession()
            Exit Sub
        End If
        If Not IsPostBack Then
            Try
                If Session("RoleTitle") = "Agent" Then
                    If Context.Session("PreviousState") Is Nothing Then
                        Context.Session("PreviousState") = "Timed out"
                    End If
                    Dim diff As TimeSpan = DateTime.Now - Convert.ToDateTime(HttpContext.Current.Session("ActTimeBegin"))
                    'Dim diffT = Convert.ToInt32(diff.Seconds)
                    Dim diffT = Convert.ToInt32(diff.Seconds) + (Convert.ToInt32(diff.Minutes) * 60) + (Convert.ToInt32(diff.Hours) * 60 * 60)

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Insert into Agent_Activity_Log (UserId,ActivityTime,Activity,Duration,PreviousState) values (@UserId,@ActivityTime,@Activity,@Duration,@PreviousState) ", sqlCon)

                            com.Parameters.AddWithValue("@UserId", HttpContext.Current.Session("UserID"))
                            com.Parameters.AddWithValue("@ActivityTime", DateTime.Now)
                            com.Parameters.AddWithValue("@Activity", "Logout")
                            com.Parameters.AddWithValue("@Duration", diffT)
                            com.Parameters.AddWithValue("@PreviousState", Session("PreviousState").ToString())
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using

                End If


                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("Update users set islogin = @islogin where userid = @userid", sqlCon)
                            com.Parameters.AddWithValue("@islogin", 0)
                            com.Parameters.AddWithValue("@userid", Session("UserID"))
                            com.ExecuteNonQuery()
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("update case_master set userworkingon = 0 where currentuser =@userid and userworkingon = 1", sqlCon)
                            com.Parameters.AddWithValue("@userid", Session("UserID"))
                            com.ExecuteNonQuery()
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using

                Logger.logActivity( "", "Login", "Logout", "UserID: " & Session("UserID") & "| Logout Successfully")

            Catch ex As Exception
                Logger.catchFunc(Session("UserID"), "Logout", "Pageload", ex)
            End Try
            ClearSession()
        End If
    End Sub
    Protected Sub ClearSession()
        Me.Session.Clear()
        Me.Session.RemoveAll()
        Me.Session.Abandon()

        Session("AlreadyOpened") = Nothing
        Session("LastOpenedPageURL") = Nothing
        Session("LastURLPageName") = Nothing
        Session("PasswordAttemptCounter") = Nothing
        Response.Redirect("Login.aspx")
    End Sub

End Class