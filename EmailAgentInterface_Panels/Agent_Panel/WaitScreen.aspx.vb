Imports System.Data.SqlClient
Imports System.Web.Services

Public Class WaitScreen
    Inherits System.Web.UI.Page

    Shared _ClsDbAccess As New ClsDbAccess
    Dim _ClsEncryption As New ClsEncryption
    Shared _ClsSettings As New ClsSettings
    Shared _ClsCommon As New ClsCommon

    Shared systemSettings As Dictionary(Of String, String)
    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionAgent()
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            systemSettings = _ClsSettings.LoadSystemSettings()
            SetTimeInterval()

            'systemSettings = _ClsSettings.LoadSystemSettings()
            If Not Page.IsPostBack Then
                Dim changePassOption As HtmlAnchor = Me.Page.Master.FindControl("changePassOption")
                changePassOption.Attributes.Add("style", "display:none;")

                If Context.Session("PreviousState") Is Nothing Then
                    Context.Session("PreviousState") = "Timed out"
                End If

                Dim diff As TimeSpan = DateTime.Now - Convert.ToDateTime(HttpContext.Current.Session("ActTimeBegin"))
                Dim diffT = Convert.ToInt32(diff.Seconds) + (Convert.ToInt32(diff.Minutes) * 60) + (Convert.ToInt32(diff.Hours) * 60 * 60)

                If diffT = 0 And HttpContext.Current.Session("PreviousState") = "Wait" Then
                Else

                    HttpContext.Current.Session("ActTimeBegin") = DateTime.Now

                    Using sqlCon = New SqlConnection(_ClsDbAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Insert into Agent_Activity_Log (UserId,ActivityTime,Activity,Duration,PreviousState) values (@UserId,@ActivityTime,@Activity,@Duration,@PreviousState) ", sqlCon)

                            com.Parameters.AddWithValue("@UserId", Session("UserID"))
                            com.Parameters.AddWithValue("@ActivityTime", DateTime.Now)
                            com.Parameters.AddWithValue("@Activity", "Wait")
                            com.Parameters.AddWithValue("@Duration", diffT)
                            com.Parameters.AddWithValue("@PreviousState", HttpContext.Current.Session("PreviousState"))
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using

                    Context.Session("PreviousState") = Nothing
                    HttpContext.Current.Session("PreviousState") = "Wait"
                End If
                LoadData()
            End If

        Catch ex As Exception
            Logger.catchFunc("", "WaitScreen", "Load", ex)
        End Try
    End Sub

    Public Sub SetTimeInterval()
        Refreshtime.InnerText = DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt")

        Dim _AutoRefreshTimer = _ClsSettings.GetSetting("autorefreshtimer", systemSettings)

        hiddenInterval.Value = (Convert.ToInt32(_AutoRefreshTimer) * 1000).ToString()
    End Sub
    Protected Sub LoadData()
        Try

            Dim _AutoExitTime = _ClsSettings.GetSetting("autoexitfromemailcaseafter", systemSettings)

            Dim FifoAssignmentByChannelsPriority = _ClsSettings.GetSetting("fifoassignmentbychannelspriority", systemSettings)

            Dim dtOwn As New DataTable()
            Using sqlCon = New SqlConnection(_ClsDbAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select top 1 * from case_master where status = 'Pending' And
                (SmtpExceptionOccurred != 1 Or SmtpExceptionOccurred Is null) And AssignedToOwner= 0 And OwnedBy= @OwnedBy And
                userworkingon = 0 And NewMsgArrived = 0 order by ModifiedDate desc, CreatedDate ", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    objDA.SelectCommand.CommandTimeout = 60
                    com.Parameters.AddWithValue("@OwnedBy", HttpContext.Current.Session("UserID"))
                    objDA.Fill(dtOwn)
                End Using
                sqlCon.Close()
            End Using

            If dtOwn.Rows.Count > 0 Then
                Logger.logActivity(Session("LoginName").ToString, "WaitScreen", "ToReadyAgent", "UserId: " & HttpContext.Current.Session("UserID") & " has been assigned the pending cases under its ownership in working state with caseid: " & dtOwn.Rows(0)("caseid").ToString())
                Logger.logFiFoActivity(Request.ServerVariables("REMOTE_HOST").ToString(), Session("LoginName").ToString, "UserId: " & HttpContext.Current.Session("UserID") & " has been assigned the pending cases under its ownership in working state with caseid: " & dtOwn.Rows(0)("caseid").ToString())

                CalculateINCount(dtOwn.Rows(0)("caseid"))
                GotoCaseDetailPage(dtOwn)

            Else
                Logger.logActivity(Session("LoginName").ToString, "WaitScreen", "ToReadyAgent", "No pending cases under userid: " & HttpContext.Current.Session("UserID") & " ownership in working state.")

                Dim dtOwnAssigned = New DataTable()
                Using sqlCon = New SqlConnection(_ClsDbAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Select top 1 * from case_master where status = 'Pending' And 
                    (SmtpExceptionOccurred != 1 Or SmtpExceptionOccurred Is null) And OwnedBy= @OwnedBy And userworkingon = 0 And 
                    AssignedToOwner = 1 order by AssignDate", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        objDA.SelectCommand.CommandTimeout = 60
                        com.Parameters.AddWithValue("@status", "Pending")
                        com.Parameters.AddWithValue("@OwnedBy", HttpContext.Current.Session("UserID"))
                        objDA.Fill(dtOwnAssigned)
                    End Using
                    sqlCon.Close()
                End Using

                If dtOwnAssigned.Rows.Count > 0 Then
                    Logger.logActivity(Session("LoginName").ToString, "WaitScreen", "ToReadyAgent", "UserId: " & HttpContext.Current.Session("UserID") & " has been assigned the pending cases under its ownership in assigned state with caseid: " & dtOwnAssigned.Rows(0)("caseid").ToString())
                    Logger.logFiFoActivity(Request.ServerVariables("REMOTE_HOST").ToString(), Context.Session("UserID").ToString, "UserId: " & HttpContext.Current.Session("UserID") & " has been assigned the pending cases under its ownership in assigned state with caseid: " & dtOwnAssigned.Rows(0)("caseid").ToString())

                    CalculateINCount(dtOwnAssigned.Rows(0)("caseid"))
                    GotoCaseDetailPage(dtOwnAssigned)


                Else
                    Logger.logActivity(Session("LoginName").ToString, "WaitScreen", "ToReadyAgent", "No pending cases under userid: " & HttpContext.Current.Session("UserID") & " ownership in assigned state.")
                    Logger.logActivity(Session("LoginName").ToString, "WaitScreen", "ToReadyAgent", HttpContext.Current.Session("UserID") & " looking for any pending case not modified for more than alloted timeout")

                    Dim dtOld = New DataTable()
                    Using sqlCon = New SqlConnection(_ClsDbAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Select * from case_master where (status = 'New' or status = 'Pending') and
                        NewMsgArrived= 0 and groupid = @groupid and DATEDIFF(SECOND,ModifiedDate,getdate()) > @_AutoExitTime and
                        channelid = (select channelid from channels where channel = 'EMAIL') And caseid in (select caseid from Email_Transactions) and userworkingon = 0 and ownedby = @ownedby and AssignedToOwner = 0 order by ModifiedDate desc, CreatedDate", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            objDA.SelectCommand.CommandTimeout = 60
                            com.Parameters.AddWithValue("@groupid", Context.Session("GroupId").ToString())
                            com.Parameters.AddWithValue("@ownedby", Context.Session("UserId").ToString())
                            com.Parameters.AddWithValue("@_AutoExitTime", _AutoExitTime)
                            objDA.Fill(dtOld)
                        End Using
                        sqlCon.Close()
                    End Using

                    If dtOld.Rows.Count > 0 Then
                        Logger.logActivity(Session("LoginName").ToString, "WaitScreen", "ToReadyAgent", "UserId: " & HttpContext.Current.Session("UserID") & " has been assigned the case not modified for more than alloted timeout with caseid: " & dtOld.Rows(0)("caseid").ToString())
                        Logger.logFiFoActivity(Request.ServerVariables("REMOTE_HOST").ToString(), Session("LoginName").ToString, "UserId: " & HttpContext.Current.Session("UserID") & " has been assigned the case not modified for more than alloted timeout with caseid: " & dtOld.Rows(0)("caseid").ToString())

                        CalculateINCount(dtOld.Rows(0)("caseid"))
                        GotoCaseDetailPage(dtOld)
                    Else
                        Logger.logActivity(Session("LoginName").ToString, "WaitScreen", "ToReadyAgent", "No pending cases found that do not modified for more than alloted timeout")
                        Logger.logActivity(Session("LoginName").ToString, "WaitScreen", "ToReadyAgent", "Userid: " & HttpContext.Current.Session("UserID") & " looking for any new case")

                        Dim NewQuery = ""

                        If FifoAssignmentByChannelsPriority.ToLower() = "true" Then
                            NewQuery = "SELECT top 1 c.caseid,c.[status],c.AssignedPriority,c.channelid FROM Case_Master c inner join channels ch on c.channelid = ch.channelid 
                            where NewMsgArrived = 1 and (c.Status = 'New' or c.status = 'Pending') and userworkingon = 0 and (SmtpExceptionOccurred != 1 or SmtpExceptionOccurred is null)
	                        and c.channelid in (select channelid from usermedias where userid  =  @UserId) and groupid = @groupid order by ch.Priority, case when c.assignedpriority = 0 then 2 
	                        WHEN c.assignedpriority is null THEN 2 else 1 end,c.createddate"
                        Else
                            NewQuery = "SELECT top 1 c.caseid,c.[status],c.AssignedPriority,c.channelid FROM Case_Master c  
	                        where NewMsgArrived = 1  and (c.Status = 'New' or c.status = 'Pending') and userworkingon = 0 and (SmtpExceptionOccurred != 1 or SmtpExceptionOccurred is null)
	                        and c.channelid in (select channelid from usermedias where userid = @UserId) and groupid = @groupid order by case  when c.assignedpriority = 0 then 2  WHEN  c.assignedpriority is null THEN 2 else 1
	                        end,lasttransactiondate"
                        End If
                        Dim dtNew = New DataTable()

                        Using sqlCon = New SqlConnection(_ClsDbAccess.DecryptedConnection)
                            sqlCon.Open()
                            Using com As New SqlCommand(NewQuery, sqlCon)
                                Dim objDA As New SqlDataAdapter
                                objDA.SelectCommand = com
                                objDA.SelectCommand.CommandTimeout = 60
                                com.Parameters.AddWithValue("@groupid", Context.Session("GroupId").ToString())
                                com.Parameters.AddWithValue("@UserId", Context.Session("UserID").ToString())
                                objDA.Fill(dtNew)
                            End Using
                            sqlCon.Close()
                        End Using

                        If dtNew.Rows.Count > 0 Then
                            Logger.logActivity(Session("LoginName").ToString, "WaitScreen", "ToReadyAgent", "UserId: " & HttpContext.Current.Session("UserID") & " has been assigned the new case transaction by the system with caseid: " & dtNew.Rows(0)("caseid").ToString())
                            Logger.logFiFoActivity(Request.ServerVariables("REMOTE_HOST").ToString(), Session("LoginName").ToString, "UserId: " & HttpContext.Current.Session("UserID") & " has been assigned the new case transaction by the system with caseid: " & dtNew.Rows(0)("caseid").ToString())

                            CalculateINCount(dtNew.Rows(0)("caseid"))
                            GotoCaseDetailPage(dtNew)
                        Else
                            'koi new email nahi hai, waiting pe jana hai
                            Logger.logActivity(Session("LoginName").ToString, "WaitScreen", "LoadData", "No new Email found, go to wait screen")
                            Session("WaitScreen1stLoad") = 1
                        End If
                    End If
                End If
            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "WaitScreen", "LoadData", ex)
        End Try
    End Sub
    Protected Sub GotoCaseDetailPage(ByVal dt As DataTable)
        Try
            Dim caseid = dt.Rows(0)("caseid")
            Dim status = dt.Rows(0)("status")

            movetoCaseDetailPage(caseid, status)

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "WaitScreen", "GotoCaseDetailPage", ex)
        End Try
    End Sub
    Sub movetoCaseDetailPage(ByVal caseid As String, ByVal status As String)
        Try

            Dim encryptedCaseid As String

            encryptedCaseid = _ClsEncryption.EncryptData(caseid)
            encryptedCaseid = HttpUtility.UrlEncode(encryptedCaseid)

            Dim channel As String = _ClsCommon.GetCaseChannel(caseid)

            Dim Qry = ""
            If status = "New" Then
                Qry = "Update Case_Master set NewMsgArrived = 0,UserWorkingOn = 1, OpenedDate=@dt,ModifiedDate=@dt,
EscalationLevel=1,Status = @Status , OwnedBy =  @Userid ,CurrentUser =  @Userid where caseId = @caseId  and status = 'New'"

            Else
                Qry = "Update Case_Master set NewMsgArrived = 0,UserWorkingOn = 1,ModifiedDate=@dt, CurrentUser = @Userid ,
OwnedBy =  @Userid where caseId = @caseId"
            End If

            Using sqlCon = New SqlConnection(_ClsDbAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand(Qry, sqlCon)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@Status", "Pending")
                    com.Parameters.AddWithValue("@caseId", caseid)
                    com.Parameters.AddWithValue("@Userid", Session("UserID").ToString)
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            If channel.ToLower = "whatsapp" Then
                Logger.logActivity(Session("LoginName").ToString, "WaitScreen", "openCaseDetail", "Opening whatsapp case detail page for caseid: " & caseid)
                Response.Redirect("../Supervisor_Panel/WhatsApp_Case_Detail.aspx?id=" & encryptedCaseid, False)
            ElseIf channel.ToLower = "facebook" Then
                Logger.logActivity(Session("LoginName").ToString, "WaitScreen", "openCaseDetail", "Opening facebook case detail page for caseid: " & caseid)
                Response.Redirect("../Supervisor_Panel/Facebook_Case_Detail.aspx?id=" & encryptedCaseid, False)
            ElseIf channel.ToLower = "webchat" Then
                Logger.logActivity(Session("LoginName").ToString, "WaitScreen", "openCaseDetail", "Opening webchat case detail page for caseid: " & caseid)
                Response.Redirect("../Supervisor_Panel/WebChat_Case_Detail.aspx?id=" & encryptedCaseid, False)
            Else
                Logger.logActivity(Session("LoginName").ToString, "WaitScreen", "openCaseDetail", "Opening case detail page for caseid: " & caseid)
                Response.Redirect("../Supervisor_Panel/Case_Detail.aspx?id=" & encryptedCaseid, False)
            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "WaitScreen", "movetoCaseDetailPage", ex)
        End Try

    End Sub

    <WebMethod(EnableSession:=True)>
    Public Shared Function OutboundClick() As String
        Dim context As HttpContext = HttpContext.Current
        Try
            If context.Session("PreviousState") Is Nothing Then
                context.Session("PreviousState") = "Timed out"
            End If

            Dim diff As TimeSpan = DateTime.Now - Convert.ToDateTime(HttpContext.Current.Session("ActTimeBegin"))
            Dim diffT = Convert.ToInt32(diff.Seconds) + (Convert.ToInt32(diff.Minutes) * 60) + (Convert.ToInt32(diff.Hours) * 60 * 60)

            HttpContext.Current.Session("ActTimeBegin") = DateTime.Now
            Using sqlCon = New SqlConnection(_ClsDbAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Insert into Agent_Activity_Log (UserId,ActivityTime,Activity,Duration,PreviousState) values (@UserId,@ActivityTime,@Activity,@Duration,@PreviousState) ", sqlCon)

                    com.Parameters.AddWithValue("@UserId", HttpContext.Current.Session("UserID"))
                    com.Parameters.AddWithValue("@ActivityTime", DateTime.Now)
                    com.Parameters.AddWithValue("@Activity", "Outbound")
                    com.Parameters.AddWithValue("@Duration", diffT)
                    com.Parameters.AddWithValue("@PreviousState", HttpContext.Current.Session("PreviousState"))
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            context.Session("PreviousState") = Nothing
            HttpContext.Current.Session("PreviousState") = "Outbound"

            Logger.logActivity(context.Session("LoginName").ToString, "WaitScreen", "OutboundClick", "User is in Outbound mode")

            Return "Go to Outbound"

        Catch ex As Exception

            Logger.catchFunc(context.Session("LoginName").ToString, "WaitScreen", "OutboundClick", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function

    Protected Sub CalculateINCount(caseid As String)
        Try
            Dim ReadOnlyWC = "", SimINCount = ""
            Using sqlCon = New SqlConnection(_ClsDbAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select Workcode from workcodes where description = @desc and groupid = @groupid", sqlCon)
                    com.Parameters.AddWithValue("@desc", "Read Only")
                    com.Parameters.AddWithValue("@groupId", Context.Session("GroupId").ToString())
                    ReadOnlyWC = com.ExecuteScalar()
                End Using
                sqlCon.Close()
            End Using

            Dim dtTran As New DataTable()
            Using sqlCon = New SqlConnection(_ClsDbAccess.DecryptedConnection)
                sqlCon.Open()

                Using com As New SqlCommand("Select Recid,direction FROM Email_Transactions where testflag is null and  caseid = @caseid and recid not in (select recid from cases_workcodes where workcode = @ReadOnlyWC) order by createddate desc", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@caseid", caseid)
                    com.Parameters.AddWithValue("@ReadOnlyWC", ReadOnlyWC)
                    objDA.Fill(dtTran)
                End Using
                sqlCon.Close()
            End Using

            Dim preDirValue = ""

            If dtTran.Rows.Count > 0 Then
                For i As Integer = 0 To dtTran.Rows.Count - 1
                    If i = 0 Then
                        preDirValue = dtTran.Rows(i)("direction").ToString()
                        SimINCount = (i + 1)
                    Else
                        If preDirValue = "IN" Then
                            If preDirValue = dtTran.Rows(i)("direction").ToString() Then
                                SimINCount = Convert.ToInt32(SimINCount) + 1
                            Else
                                Exit For
                            End If

                        End If
                    End If
                Next
            End If

            If Context.Session("PreviousState") Is Nothing Then
                Context.Session("PreviousState") = "Timed out"
            End If
            Dim diff As TimeSpan = DateTime.Now - Convert.ToDateTime(HttpContext.Current.Session("ActTimeBegin"))
            'Dim diffT = Convert.ToInt32(diff.Seconds)
            Dim diffT = Convert.ToInt32(diff.Seconds) + (Convert.ToInt32(diff.Minutes) * 60) + (Convert.ToInt32(diff.Hours) * 60 * 60)
            HttpContext.Current.Session("ActTimeBegin") = DateTime.Now

            Using sqlCon = New SqlConnection(_ClsDbAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Insert into Agent_Activity_Log (Caseid, emailcount,UserId,ActivityTime,Activity,Duration,PreviousState) values (@caseid,@emailcount,@UserId,@ActivityTime,@Activity,@Duration,@PreviousState) ", sqlCon)
                    com.Parameters.AddWithValue("@UserId", HttpContext.Current.Session("UserID"))
                    com.Parameters.AddWithValue("@ActivityTime", DateTime.Now)
                    com.Parameters.AddWithValue("@Activity", "InBound Received")
                    com.Parameters.AddWithValue("@Duration", diffT)
                    com.Parameters.AddWithValue("@PreviousState", Session("PreviousState"))
                    com.Parameters.AddWithValue("@caseid", caseid)
                    com.Parameters.AddWithValue("@emailcount", SimINCount)
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            Session("PreviousState") = Nothing
            HttpContext.Current.Session("PreviousState") = "InBound Received" 'ACW
        Catch ex As Exception

        End Try
    End Sub

End Class