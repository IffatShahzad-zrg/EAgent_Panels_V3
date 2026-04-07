Imports System.Data.SqlClient
Imports System.Net.Mail
Public Class AgentMasterPage
    Inherits System.Web.UI.MasterPage

    Shared _clsDBAccess As New ClsDbAccess
    Dim _ClsEncryption As New ClsEncryption
    Shared _ClsSettings As New ClsSettings
    Shared _ClsSecurity As New ClsSecurity
    Shared systemSettings As Dictionary(Of String, String)
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            lblUserNameNavBar.Text = MyBase.Session("UserName")
            callAliveTimerFunc()
            If Not Page.IsPostBack Then

                strlogtkn.Value = _ClsSecurity.GenerateToken()
                Dim dtPasswordPolicies As New DataTable()
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("select passwordpolicyName,passwordpolicyValue from passwordpolicies where passwordpolicyName in 
('MinPasswordLength','EnforcePasswordComplexity','PasswordExpiration','PreviousPasswordCount')", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            objDA.Fill(dtPasswordPolicies)
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using

                If dtPasswordPolicies.Rows.Count > 0 Then
                    For q = 0 To dtPasswordPolicies.Rows.Count - 1
                        If dtPasswordPolicies.Rows(q)("passwordpolicyName").ToString().ToLower() = "minpasswordlength" Then
                            hfMinPassLength.Value = dtPasswordPolicies.Rows(q)("passwordpolicyValue").ToString()
                        ElseIf dtPasswordPolicies.Rows(q)("passwordpolicyName").ToString().ToLower() = "enforcepasswordcomplexity" Then
                            hfPassComplexity.Value = dtPasswordPolicies.Rows(q)("passwordpolicyValue").ToString()
                        ElseIf dtPasswordPolicies.Rows(q)("passwordpolicyName").ToString().ToLower() = "passwordexpiration" Then
                            hfPassExpiration.Value = dtPasswordPolicies.Rows(q)("passwordpolicyValue").ToString()
                        ElseIf dtPasswordPolicies.Rows(q)("passwordpolicyName").ToString().ToLower() = "previouspasswordcount" Then
                            hfPrevPassCount.Value = dtPasswordPolicies.Rows(q)("passwordpolicyValue").ToString()
                        End If
                    Next
                End If
                systemSettings = _ClsSettings.LoadSystemSettings()

                lblAppTitle.Text = _ClsSettings.GetSetting("apptitle", systemSettings)

                Dim dt As New DataTable()
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("TotalLoginHoursAgent", sqlCon)
                            com.CommandType = CommandType.StoredProcedure
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@UserId", Session("UserID").ToString())
                            objDA.Fill(dt)
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using
                If IsDBNull(dt.Rows(0)("AvgReplyTime")) Then
                    lblAvgReplyTime.Text = "00:00:00"
                Else
                    lblAvgReplyTime.Text = dt.Rows(0)("AvgReplyTime").ToString()
                End If
                lblCasesReplied.Text = dt.Rows(0)("CasesReplied")
                lblLoggedinTime.Text = dt.Rows(0)("LoggedInTime")

                Dim dtSettings As New DataTable
                Dim _AutoExitFromWACaseAfter As String = "", _AutoExitFromWebchatCaseAfter = ""
                Dim groupid = Session("GroupId").ToString

                _AutoExitFromWACaseAfter = _ClsSettings.GetSetting("autoexitfromwacaseafter", systemSettings)
                _AutoExitFromWebchatCaseAfter = _ClsSettings.GetSetting("autoexitfromwebchatcaseafter", systemSettings)

                Dim _Common As New ClsCommon
                _Common.MarkAbondonedCases(Request.ServerVariables("REMOTE_HOST"), groupid, _AutoExitFromWACaseAfter, _AutoExitFromWebchatCaseAfter)

            End If
        Catch ex As Exception
            Logger.catchFunc("", "AgentMasterPage", "Page_Load", ex)

        End Try
    End Sub
    Sub movetoCaseDetailPage(ByVal caseid As String, ByVal statuschanged As Boolean, ByVal CurrentUserChanged As Boolean, ByVal status As String)

        Try

            Dim encryptedCaseid As String
            encryptedCaseid = _ClsEncryption.EncryptData(caseid)

            encryptedCaseid = HttpUtility.UrlEncode(encryptedCaseid)
            Logger.logActivity(Session("LoginName").ToString, "AgentMasterPage", "openCaseDetail", "Opening case detail page for caseid:  " & caseid)

            If status = "New" Then

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Update Case_Master  set OpenedDate=@OpenedDate, EscalationLevel=@EscalationLevel,Status = @Status ,  OwnedBy =  @Userid ,CurrentUser =  @Userid where caseId = @caseId  and status = 'New'", sqlCon)
                        com.Parameters.AddWithValue("@OpenedDate", DateTime.Now)
                        com.Parameters.AddWithValue("@Status", "Pending")
                        com.Parameters.AddWithValue("@Userid", Session("UserID").ToString)
                        com.Parameters.AddWithValue("@caseId", caseid)
                        com.Parameters.AddWithValue("@EscalationLevel", 1)
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using


                If statuschanged = True Then
                    Response.Redirect("../Supervisor_Panel/Case_Detail.aspx?id=" & encryptedCaseid, False)
                End If
            Else

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Update Case_Master  set CurrentUser =  @Userid where caseId = @caseId  ", sqlCon)
                        com.Parameters.AddWithValue("@Userid", Session("UserID").ToString)
                        com.Parameters.AddWithValue("@caseId", caseid)
                        CurrentUserChanged = com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using


                Response.Redirect("../Supervisor_Panel/Case_Detail.aspx?id=" & encryptedCaseid, False)
            End If


        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "AgentMasterPage", "movetoCaseDetailPage", ex)
        End Try

    End Sub
    Protected Sub callAliveTimerFunc()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "function", "callAliveTimeTimer(60);", True)
    End Sub


End Class