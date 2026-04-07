Imports System.Data.SqlClient
Imports System.Web.Services

Public Class NotReady
    Inherits System.Web.UI.Page

    Dim StartedTime As DateTime
    Shared _clsDBAccess As New ClsDbAccess
    Dim _ClsEncryption As New ClsEncryption
    Dim _ClsSecurity = New ClsSecurity
    Shared _ClsSettings As New ClsSettings
    Shared _ClsCommon As New ClsCommon

    Shared systemSettings As Dictionary(Of String, String)
    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionAgent()
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                strlogtkn.Value = _ClsSecurity.GenerateToken()

                lbl.Text = DateTime.Now
                If Session("PreviousState") IsNot Nothing Then
                    Label1.Text = Label1.Text + Session("PreviousState").ToString()
                Else
                    Session("PreviousState") = "Timed out"
                    Label1.Text = Label1.Text + Session("PreviousState").ToString()
                End If

                Try
                    Dim _activity As String = "NotReady"

                    If Session("PreviousState").ToString() = "ACW" Then
                        _activity = "NotReady-ACW"
                    End If
                    Dim diff As TimeSpan = DateTime.Now - Convert.ToDateTime(HttpContext.Current.Session("ActTimeBegin"))
                    Dim diffT = Convert.ToInt32(diff.Seconds) + (Convert.ToInt32(diff.Minutes) * 60) + (Convert.ToInt32(diff.Hours) * 60 * 60)

                    HttpContext.Current.Session("ActTimeBegin") = DateTime.Now

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Insert into Agent_Activity_Log (UserId,ActivityTime,Activity,Duration,PreviousState) values (@UserId,@ActivityTime,@Activity,@Duration,@PreviousState) ", sqlCon)

                            com.Parameters.AddWithValue("@UserId", Session("UserID"))
                            com.Parameters.AddWithValue("@ActivityTime", DateTime.Now)
                            com.Parameters.AddWithValue("@Activity", _activity)
                            com.Parameters.AddWithValue("@Duration", diffT)
                            com.Parameters.AddWithValue("@PreviousState", Session("PreviousState"))
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using

                    Session("PreviousState") = Nothing
                    Session("PreviousState") = _activity

                    systemSettings = _ClsSettings.LoadSystemSettings()


                Catch ex As Exception
                    Logger.catchFunc("", "NotReady", "Load", ex)
                End Try

            End If
        Catch ex As Exception
            Logger.catchFunc("", "NotReady", "Load", ex)
        End Try
    End Sub

    <WebMethod(EnableSession:=True)>
    Public Shared Function ToReadyAgent(ByVal UserState As String, ByVal TimeElapsed As String) As String
        Dim userId As String = Convert.ToString(HttpContext.Current.Session("UserID"))
        Console.WriteLine("Current Session UserID: " & userId)
        Dim context As HttpContext = HttpContext.Current
        Try
            Dim _HeaderToken As String = context.Request.Headers("slogToken")
            Dim tknResponce As String = ClsSecurity.ValidateToken(_HeaderToken)
            If tknResponce.ToString().Trim().ToLower() = "ok" Then
                Dim rtnStr As String = ""

                If TimeElapsed = "" Then
                    TimeElapsed = "00:00:01"
                End If

                Dim TimeElapsedArr As String() = TimeElapsed.Split(":")
                Dim Duration = (Convert.ToInt32(TimeElapsedArr(0)) * 3600) + (Convert.ToInt32(TimeElapsedArr(1)) * 60) + (Convert.ToInt32(TimeElapsedArr(2)))

                If context.Session("PreviousState") Is Nothing Then
                    context.Session("PreviousState") = "Timed out"
                End If
                context.Session("ActTimeBegin") = DateTime.Now
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Insert into Agent_Activity_Log (UserId,ActivityTime,Activity,Duration,PreviousState) values (@UserId,@ActivityTime,@Activity,@Duration,@PreviousState) ", sqlCon)

                        com.Parameters.AddWithValue("@UserId", HttpContext.Current.Session("UserID"))
                        com.Parameters.AddWithValue("@ActivityTime", DateTime.Now)
                        com.Parameters.AddWithValue("@Activity", UserState)
                        com.Parameters.AddWithValue("@Duration", Duration)
                        com.Parameters.AddWithValue("@PreviousState", context.Session("PreviousState"))
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using

                context.Session("PreviousState") = Nothing
                context.Session("PreviousState") = UserState

                Logger.logActivity(context.Session("LoginName").ToString, "NotReady", "ToReadyAgent", "User is in Ready state")

                Dim _AutoExitTime = _ClsSettings.GetSetting("autoexitfromemailcaseafter", systemSettings)

                Dim FifoAssignmentByChannelsPriority = _ClsSettings.GetSetting("fifoassignmentbychannelspriority", systemSettings)

                Dim dtOwn As New DataTable()
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("
                        SELECT TOP 1 * FROM case_master
                        WHERE status = @status
                        AND (SmtpExceptionOccurred != 1 OR SmtpExceptionOccurred IS NULL) 
                        AND AssignedToOwner = 0
                        AND OwnedBy = @OwnedBy
                        AND Groupid = @groupid
                        AND userworkingon = 0
                        AND NewMsgArrived = 0
                        ORDER BY ModifiedDate DESC, CreatedDate", sqlCon)

                        com.Parameters.AddWithValue("@status", "Pending")
                        com.Parameters.AddWithValue("@groupid", HttpContext.Current.Session("GroupId"))
                        com.Parameters.AddWithValue("@OwnedBy", HttpContext.Current.Session("UserID"))
                        Dim objDA As New SqlDataAdapter(com)
                        objDA.Fill(dtOwn)
                    End Using
                    sqlCon.Close()
                End Using

                If dtOwn.Rows.Count > 0 Then
                    Logger.logActivity(context.Session("LoginName").ToString, "NotReady", "ToReadyAgent", "UserId " & HttpContext.Current.Session("UserID") & " has been assigned the pending cases under its ownership In working state With caseid " & dtOwn.Rows(0)("caseid").ToString())
                    Logger.logFiFoActivity(context.Request.ServerVariables("REMOTE_HOST").ToString(), context.Session("LoginName").ToString, "UserId " & HttpContext.Current.Session("UserID") & " has been assigned the pending cases under its ownership In working state With caseid " & dtOwn.Rows(0)("caseid").ToString())
                    Dim _NotReady As New NotReady()
                    rtnStr = _NotReady.movetoCaseDetailPage(dtOwn.Rows(0)("caseid"), dtOwn.Rows(0)("status"))

                Else
                    Logger.logActivity(context.Session("LoginName").ToString, "NotReady", "ToReadyAgent", "No pending cases under userid: " & HttpContext.Current.Session("UserID") & " ownership In working state.")

                    Dim dtOwnAssigned = New DataTable()
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Select top 1 * from case_master where status = @status
                        And Groupid = @groupid And (SmtpExceptionOccurred != 1 Or SmtpExceptionOccurred Is null)  And OwnedBy= @OwnedBy
                        And userworkingon = 0 And AssignedToOwner = 1 order by AssignDate", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            objDA.SelectCommand.CommandTimeout = 60
                            com.Parameters.AddWithValue("@status", "Pending")
                            com.Parameters.AddWithValue("@groupid", HttpContext.Current.Session("GroupId"))
                            com.Parameters.AddWithValue("@OwnedBy", HttpContext.Current.Session("UserID"))
                            objDA.Fill(dtOwnAssigned)
                        End Using
                        sqlCon.Close()
                    End Using


                    If dtOwnAssigned.Rows.Count > 0 Then
                        Logger.logActivity(context.Session("LoginName").ToString, "NotReady", "ToReadyAgent", "UserId " & HttpContext.Current.Session("UserID") & " has been assigned the pending cases under its ownership in assigned state with caseid " & dtOwnAssigned.Rows(0)("caseid").ToString())
                        Logger.logFiFoActivity(context.Request.ServerVariables("REMOTE_HOST").ToString(), context.Session("LoginName").ToString, "UserId " & HttpContext.Current.Session("UserID") & " has been assigned the pending cases under its ownership in assigned state with caseid " & dtOwnAssigned.Rows(0)("caseid").ToString())
                        Dim _NotReady As New NotReady()
                        rtnStr = _NotReady.movetoCaseDetailPage(dtOwnAssigned.Rows(0)("caseid"), dtOwnAssigned.Rows(0)("status"))

                    Else

                        Logger.logActivity(context.Session("LoginName").ToString, "NotReady", "ToReadyAgent", "No pending cases under userid" & HttpContext.Current.Session("UserID") & " ownership in assigned state.")
                        Logger.logActivity(context.Session("LoginName").ToString, "NotReady", "ToReadyAgent", "Userid: " & HttpContext.Current.Session("UserID") & " looking for any pending case Not modified for more than alloted timeout")

                        Dim dtOld = New DataTable()

                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                            sqlCon.Open()
                            Using com As New SqlCommand("Select * from case_master
                            where (status = 'New' or status = 'Pending') 
                            and NewMsgArrived = 0
                            and groupid=@groupid 
                            and DATEDIFF(SECOND,ModifiedDate,getdate()) > @_AutoExitTime
                            And caseid in (select caseid from Email_Transactions)
                            and channelid = (select channelid from channels where channel = 'EMAIL')
                            and caseid in (select caseid from Email_Transactions)
                            and userworkingon = 0 and ownedby = @ownedby and AssignedToOwner = 0 
                            order by ModifiedDate desc, CreatedDate", sqlCon)
                                Dim objDA As New SqlDataAdapter
                                objDA.SelectCommand = com
                                objDA.SelectCommand.CommandTimeout = 60
                                com.Parameters.AddWithValue("@groupid", context.Session("GroupId").ToString())
                                com.Parameters.AddWithValue("@ownedby", context.Session("UserId").ToString())
                                com.Parameters.AddWithValue("@_AutoExitTime", _AutoExitTime)
                                objDA.Fill(dtOld)
                            End Using
                            sqlCon.Close()
                        End Using

                        If dtOld.Rows.Count > 0 Then
                            Logger.logActivity(context.Session("LoginName").ToString, "NotReady", "ToReadyAgent", "UserId: " & HttpContext.Current.Session("UserID") & " has been assigned the case not modified for more than alloted timeout with caseid: " & dtOld.Rows(0)("caseid").ToString())
                            Logger.logFiFoActivity(context.Request.ServerVariables("REMOTE_HOST").ToString(), context.Session("LoginName").ToString, "UserId: " & HttpContext.Current.Session("UserID") & " has been assigned the case not modified for more than alloted timeout with caseid: " & dtOld.Rows(0)("caseid").ToString())
                            Dim _NotReady As New NotReady()
                            rtnStr = _NotReady.movetoCaseDetailPage(dtOld.Rows(0)("caseid"), dtOld.Rows(0)("status"))
                        Else
                            Logger.logActivity(context.Session("LoginName").ToString, "NotReady", "ToReadyAgent", "No pending cases found that do not modified for more than alloted timeout")
                            Logger.logActivity(context.Session("LoginName").ToString, "NotReady", "ToReadyAgent", "Userid: " & HttpContext.Current.Session("UserID") & " looking for any new case")

                            Dim query = ""

                            If FifoAssignmentByChannelsPriority.ToLower() = "true" Then
                                query = "SELECT top 1 c.caseid,c.[status],c.AssignedPriority,c.channelid 
                                FROM Case_Master c 
                                inner join channels ch on c.channelid = ch.channelid 
                                where NewMsgArrived = 1 
                                and (c.Status = 'New' or c.status = 'Pending') 
                                and groupid = @groupid
                                and userworkingon = 0 
                                and (SmtpExceptionOccurred != 1 or SmtpExceptionOccurred is null)
                                and c.channelid in (select channelid from usermedias where userid = @UserId) 
                                order by ch.Priority, 
                                case when c.assignedpriority = 0 then 2 
                                WHEN c.assignedpriority is null THEN 2 else 1 end,
                                c.createddate"
                            Else
                                query = "SELECT top 1 c.caseid,c.[status],c.AssignedPriority,c.channelid FROM Case_Master c 
                             where NewMsgArrived = 1 and (c.Status = 'New' or c.status = 'Pending') and groupid = @groupid and userworkingon = 0 and (SmtpExceptionOccurred != 1 or SmtpExceptionOccurred is null)
                             and c.channelid in (select channelid from usermedias where userid  = @UserId) order by case  when c.assignedpriority = 0 then 2  WHEN  c.assignedpriority is null THEN 2 else 1
                             end,lasttransactiondate"
                            End If
                            Dim dtNew = New DataTable()
                            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                                sqlCon.Open()
                                Using com As New SqlCommand(query, sqlCon)
                                    Dim objDA As New SqlDataAdapter
                                    objDA.SelectCommand = com
                                    objDA.SelectCommand.CommandTimeout = 60
                                    com.Parameters.AddWithValue("@groupid", context.Session("GroupId").ToString())
                                    com.Parameters.AddWithValue("@UserId", context.Session("UserID").ToString())
                                    objDA.Fill(dtNew)
                                End Using
                                sqlCon.Close()
                            End Using

                            If dtNew.Rows.Count > 0 Then
                                Logger.logActivity(context.Session("LoginName").ToString, "NotReady", "ToReadyAgent", "UserId: " & HttpContext.Current.Session("UserID") & " has been assigned the new case transaction by the system with caseid: " & dtNew.Rows(0)("caseid").ToString())
                                Logger.logFiFoActivity(context.Request.ServerVariables("REMOTE_HOST").ToString(), context.Session("LoginName").ToString, "UserId: " & HttpContext.Current.Session("UserID") & " has been assigned the new case transaction by the system with caseid: " & dtNew.Rows(0)("caseid").ToString())
                                Dim _NotReady As New NotReady()
                                rtnStr = _NotReady.movetoCaseDetailPage(dtNew.Rows(0)("caseid"), dtNew.Rows(0)("status"))
                            Else
                                'koi new email nahi hai, waiting pe jana hai
                                Logger.logActivity(context.Session("LoginName").ToString, "NotReady", "ToReadyAgent", "No new Email found, go to wait screen")
                                rtnStr = "Go to WaitScreen"
                            End If
                        End If
                    End If
                End If
                Return rtnStr
            Else
                Logger.logActivity(context.Session("LoginName").ToString, "NotReady", "ToReadyAgent", "Not authorized")
                Return "ERROR: Not authorized."
            End If


        Catch EX As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, "NotReady", "ToReadyAgent", EX)
            Return "Exception: " & EX.Message
        End Try

    End Function

    Protected Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Try
            Dim span As TimeSpan = DateTime.Now.Subtract(lbl.Text) 'DateTime.Now.Subtract(startTime)
            StartedTime = DateTime.Now
            lblNotReadyTimer.Text = span.Hours.ToString("00") & ":" & span.Minutes.ToString("00") & ":" & span.Seconds.ToString("00")

        Catch EX As Exception
            Logger.catchFunc(Session("LoginName").ToString, "NotReady", "Timer1_Tick", EX)
        End Try

    End Sub

    Function movetoCaseDetailPage(ByVal caseid As String, ByVal status As String) As String
        Dim rtnStr As String = ""
        Try
            CalculateINCount(caseid)
            Dim encryptedCaseid As String
            encryptedCaseid = _ClsEncryption.EncryptData(caseid)
            encryptedCaseid = HttpUtility.UrlEncode(encryptedCaseid)

            Dim channel As String = _ClsCommon.GetCaseChannel(caseid)

            Dim Qry = ""
            If status = "New" Then
                Qry = "Update Case_Master set NewMsgArrived = 0,UserWorkingOn = @UserWorkingOn, OpenedDate=@dt,ModifiedDate=@dt, EscalationLevel=1,Status = 'Pending' , OwnedBy =  @Userid ,CurrentUser =  @Userid where caseId = @caseId  and status = 'New'"
            Else
                Qry = "Update Case_Master set NewMsgArrived = 0,UserWorkingOn = @UserWorkingOn,ModifiedDate=@dt, CurrentUser = @Userid , OwnedBy =  @Userid where caseId = @caseId"
            End If
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand(Qry, sqlCon)
                    com.Parameters.AddWithValue("@caseId", caseid)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@UserWorkingOn", 1)
                    com.Parameters.AddWithValue("@Userid", Session("UserID").ToString)
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            If channel.ToLower = "whatsapp" Then
                Logger.logActivity(Session("LoginName").ToString, "NotReady", "openCaseDetail", "Opening whatsapp case detail page for caseid: " & caseid)
                rtnStr = "Success,../Supervisor_Panel/WhatsApp_Case_Detail.aspx?id=" & encryptedCaseid
            ElseIf channel.ToLower = "facebook" Then
                Logger.logActivity(Session("LoginName").ToString, "NotReady", "openCaseDetail", "Opening facebook case detail page for caseid: " & caseid)
                rtnStr = "Success,../Supervisor_Panel/Facebook_Case_Detail.aspx?id=" & encryptedCaseid
            ElseIf channel.ToLower = "webchat" Then
                Logger.logActivity(Session("LoginName").ToString, "NotReady", "openCaseDetail", "Opening webchat case detail page for caseid: " & caseid)
                rtnStr = "Success,../Supervisor_Panel/WebChat_Case_Detail.aspx?id=" & encryptedCaseid
            Else
                Logger.logActivity(Session("LoginName").ToString, "NotReady", "openCaseDetail", "Opening case detail page for caseid: " & caseid)
                rtnStr = "Success,../Supervisor_Panel/Case_Detail.aspx?id=" & encryptedCaseid
            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "ToReadyAgent", "openCaseDetail", ex)
            rtnStr = "Exception: " & ex.Message
        End Try
        Return rtnStr
    End Function

    Protected Sub CalculateINCount(caseid As String)
        Try
            Dim ReadOnlyWC = "", SimINCount = ""
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select Workcode from workcodes where description = @desc and groupid = @groupid", sqlCon)
                    com.Parameters.AddWithValue("@desc", "Read Only")
                    com.Parameters.AddWithValue("@groupId", Context.Session("GroupId").ToString())
                    ReadOnlyWC = com.ExecuteScalar()
                End Using
                sqlCon.Close()
            End Using

            Dim dtTran As New DataTable()
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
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

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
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
