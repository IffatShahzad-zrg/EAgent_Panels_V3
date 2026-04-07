Imports System.Data.SqlClient


Public Class ClsSession

    Shared _clsDBAccess As New ClsDbAccess
    Public Sub checkSessionSuperAdmin(ByVal roleid As String)
        Dim context = HttpContext.Current
        Dim IsLoginCheck As Boolean
        If context.Session("UserID") = Nothing Then
            context.Response.Redirect("../Logout.aspx")

        Else
            Dim sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            Try
                Using sqlCon
                    sqlCon.Open()
                    Using com As New SqlCommand("select islogin from users where userid = @userid and LastLoginIPAddress =@LastLoginIPAddress and 
LastBrowserInfo=@CurrentBrowserInfo and roleid = @roleid", sqlCon)
                        com.Parameters.AddWithValue("@roleid", roleid)
                        com.Parameters.AddWithValue("@userid", context.Session("UserID"))
                        com.Parameters.AddWithValue("@LastLoginIPAddress", context.Session("LastLoginIPAddress"))
                        com.Parameters.AddWithValue("@CurrentBrowserInfo", context.Session("CurrentBrowserInfoSuper"))
                        IsLoginCheck = com.ExecuteScalar()
                    End Using
                    sqlCon.Close()
                End Using
            Catch
            Finally
                sqlCon.Close()
            End Try
            If context.Session("SessionID") = Nothing Or IsLoginCheck = False Then
                context.Session("AlreadyOpened") = Nothing
                context.Response.Redirect("../Logout.aspx")
            End If
        End If
        If Not context.Session("AlreadyOpened") Is Nothing Then
            Dim LastOpenedPageURL As String = HttpContext.Current.Request.Url.AbsoluteUri
            Dim _LastURLPageName = VirtualPathUtility.GetFileName(HttpContext.Current.Request.Url.AbsolutePath)
            context.Session("LastOpenedPageURL") = LastOpenedPageURL
            context.Session("LastURLPageName") = _LastURLPageName
            context.Session("AlreadyOpened") = "True"
        Else
            context.Response.Redirect("../Logout.aspx")
        End If
    End Sub


    Public Sub checkSessionAgent()
        Dim context = HttpContext.Current
        Dim IsLoginCheck As Boolean
        If context.Session("UserID") = Nothing Then
            context.Response.Redirect("../Logout.aspx")

        Else
            Dim sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            Try
                Using sqlCon
                    sqlCon.Open()
                    Using com As New SqlCommand("select islogin from users where userid = @userid and roleid = 3", sqlCon)
                        com.Parameters.AddWithValue("@userid", context.Session("UserID").ToString)
                        IsLoginCheck = com.ExecuteScalar()
                    End Using
                    sqlCon.Close()
                End Using

            Catch ex As Exception
                Dim e = ex.Message

            Finally
                sqlCon.Close()
            End Try
            If context.Session("SessionID") = Nothing Or IsLoginCheck = False Then
                context.Session("AlreadyOpened") = Nothing
                context.Response.Redirect("../Logout.aspx")
            End If
        End If
        If Not context.Session("AlreadyOpened") Is Nothing Then
            Dim LastOpenedPageURL As String = HttpContext.Current.Request.Url.AbsoluteUri
            Dim _LastURLPageName = VirtualPathUtility.GetFileName(HttpContext.Current.Request.Url.AbsolutePath)
            context.Session("LastOpenedPageURL") = LastOpenedPageURL
            context.Session("LastURLPageName") = _LastURLPageName
            context.Session("AlreadyOpened") = "True"
        Else
            context.Response.Redirect("../Logout.aspx")
        End If
    End Sub

End Class
