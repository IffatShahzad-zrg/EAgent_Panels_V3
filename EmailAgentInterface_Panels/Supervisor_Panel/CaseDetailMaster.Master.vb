Imports System.Data.SqlClient
Imports System.Net.Mail
Imports System.Threading.Tasks
Public Class CaseDetailMaster
    Inherits System.Web.UI.MasterPage

    Shared _ClsSettings As New ClsSettings
    Shared _clsDBAccess As New ClsDbAccess
    Dim _ClsEncryption As New ClsEncryption

    Public Shared ModuleName As String = "CaseDetailMaster"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("RoleTitle") = "Agent" Then
                homeIconRedirect.Visible = False
            End If


            If Not Page.IsPostBack Then

                'Dim aceMinCssFilename = ""
                'Dim urrl = HttpContext.Current.Request.Url.AbsoluteUri
                'If urrl.ToLower().Contains("webchat") Then
                '    aceMinCssFilename = "ace_min_green.css"
                'ElseIf urrl.ToLower().Contains("whatsapp") Then
                '    aceMinCssFilename = "ace_min_green.css"
                'Else
                '    aceMinCssFilename = "ace_min.css"
                'End If

                'aceMinCss.Attributes("href") = "../css/" & aceMinCssFilename


            End If
        Catch ex As Exception


            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "PageLoad", ex)

        End Try
    End Sub





    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            Session("Exit") = "false"
        Catch ex As Exception

            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "PageUnload", ex)

        End Try
    End Sub

    Protected Sub btnHomeIcon_Click(sender As Object, e As EventArgs)
        Try
            Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("UPDATE Case_Master SET UserWorkingOn = 0 WHERE CurrentUser = @cUser AND UserWorkingOn = 1", sqlCon)
                    com.Parameters.AddWithValue("@cUser", Session("UserID").ToString())
                    com.ExecuteNonQuery()
                End Using
            End Using

            If Session("RoleTitle") = "Agent" Then
                Dim diff As TimeSpan = DateTime.Now - Convert.ToDateTime(HttpContext.Current.Session("ActTimeBegin"))
                Dim diffT As Integer = CInt(diff.TotalSeconds)

                Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("INSERT INTO Agent_Activity_Log (UserId, ActivityTime, Activity, Duration, PreviousState)
                                             VALUES (@UserId, @ActivityTime, @Activity, @Duration, @PreviousState)", sqlCon)
                        com.Parameters.AddWithValue("@UserId", HttpContext.Current.Session("UserID"))
                        com.Parameters.AddWithValue("@ActivityTime", DateTime.Now)
                        com.Parameters.AddWithValue("@Activity", "ACW")
                        com.Parameters.AddWithValue("@Duration", diffT)
                        com.Parameters.AddWithValue("@PreviousState", HttpContext.Current.Session("PreviousState"))
                        com.ExecuteNonQuery()
                    End Using
                End Using

                HttpContext.Current.Session("ActTimeBegin") = DateTime.Now
                HttpContext.Current.Session("PreviousState") = "ACW"

                Response.Redirect("../Agent_Panel/NotReady.aspx", False)
            Else
                Response.Redirect(Session("homeIconPath"), False)
            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, ModuleName, "btnHomeIconClick", ex)
        End Try
    End Sub

End Class