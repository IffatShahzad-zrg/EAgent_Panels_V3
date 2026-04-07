Imports System.Web.Services
Imports System.ComponentModel
Imports System.Data.SqlClient

' To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line.
<System.Web.Script.Services.ScriptService()>
<System.Web.Services.WebService(Namespace:="http://tempuri.org/")>
<System.Web.Services.WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)>
<ToolboxItem(False)>
Public Class WebService1
    Inherits System.Web.Services.WebService

    Shared _clsDBAccess As New ClsDbAccess
    Dim _ClsEncryption As New ClsEncryption

    <WebMethod(EnableSession:=True)>
    Public Function btnFetchCasesClick(ByVal TextBox2Text As String, ByVal TextBox1Text As String)

        Try
            Dim SearchCriteria As Integer = 0
            Dim StrBldr As New StringBuilder
            Dim clause As String = String.Empty
            Dim fl = 0
            Dim Query = ""
            Dim dt = New DataTable

            If Not TextBox2Text = "" Then
                fl = 1
                If SearchCriteria = 0 Then
                    SearchCriteria += 1
                    StrBldr.Append(" (receivermailbox like @receivermailbox or senderaddress like @receivermailbox)")
                ElseIf SearchCriteria >= 1 Then
                    StrBldr.Append(" and (receivermailbox like @receivermailbox or senderaddress like @receivermailbox)")
                End If
            End If

            If Not TextBox1Text = "" Then

                fl = 1
                Dim parsedValue As Integer
                If Not Integer.TryParse(TextBox1Text, parsedValue) Then
                    If SearchCriteria = 0 Then
                        SearchCriteria += 1
                        StrBldr.Append(" Subject like @Subject")
                    ElseIf SearchCriteria >= 1 Then
                        StrBldr.Append(" and Subject like @Subject")
                    End If

                Else
                    If SearchCriteria = 0 Then
                        SearchCriteria += 1
                        StrBldr.Append(" caseid = @caseid")
                    ElseIf SearchCriteria >= 1 Then
                        StrBldr.Append(" and caseid = @caseid")
                    End If

                End If
            End If
            If fl = 1 Then

                If SearchCriteria = 0 Then
                    SearchCriteria += 1
                    StrBldr.Append(" channel IN ('email','whatsapp') and groupid = @groupid and (status = 'Replied') and (workcode != (select workcode from workcodes where description = 'Junk' and groupid = @groupid) or Workcode is NULL)")

                ElseIf SearchCriteria >= 1 Then
                    StrBldr.Append(" and channel IN ('email','whatsapp') and groupid = @groupid and (status = 'Replied') and (workcode != (select workcode from workcodes where description = 'Junk' and groupid = @groupid) or workcode is null)")
                End If

                Query = "SELECT Caseid,Subject,case when channel = 'EMAIL' then 'envelope' else channel end as Channel from Case_Master where " & StrBldr.ToString() & " order by createddate desc"

                Using sqlcon As New SqlConnection(_clsDBAccess.DecryptedConnection)

                    Using cmd As New SqlCommand(Query)
                        Dim dictionary As New Dictionary(Of String, String)

                        cmd.CommandType = CommandType.Text
                        cmd.Connection = sqlcon
                        sqlcon.Open()
                        cmd.Parameters.AddWithValue("@receivermailbox", "%" + TextBox2Text + "%")
                        cmd.Parameters.AddWithValue("@Subject", "%" + TextBox1Text + "%")
                        cmd.Parameters.AddWithValue("@caseid", TextBox1Text)
                        cmd.Parameters.AddWithValue("@groupid", Session("GroupId").ToString)
                        Using sdr As SqlDataReader = cmd.ExecuteReader()

                            While (sdr.Read())

                                Dim encryptedCaseid As String
                                encryptedCaseid = _ClsEncryption.EncryptData(sdr("Caseid").ToString())

                                encryptedCaseid = HttpUtility.UrlEncode(encryptedCaseid)
                                dictionary.Add(sdr("Caseid").ToString(), sdr("Caseid").ToString() & "," & sdr("Channel").ToString().ToLower() & "," & sdr("Subject").ToString() & "," & encryptedCaseid)
                            End While
                        End Using
                        sqlcon.Close()
                        If dictionary.Count > 0 Then
                            Return dictionary
                        Else
                            Return "No Cases Found"
                        End If
                    End Using
                End Using
            End If
            'If dt.Rows.Count > 0 Then
            '    lblErrors.Text = ""
            '    lblErrors.Visible = False
            '    rdlCases.Visible = True
            '    rdlCases.Items.Clear()
            '    rdlCases.DataSource = dt

            '    rdlCases.DataTextField = "Subject"
            '    rdlCases.DataValueField = "Caseid"
            '    rdlCases.DataBind()
            'Else

            '    rdlCases.Visible = False
            '    lblErrors.Text = "No Cases Found."
            '    lblErrors.Visible = True
            'End If
            Return 1

            'ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "$('#existingCaseModal').modal('show');", True)

        Catch ex As Exception
            Logger.catchFunc("", "WebService1.asmx", "btnFetchCasesClick", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function

    <WebMethod(EnableSession:=True)>
    Public Function bindddpEmailFrom() As String

        Try
            Dim defaultGroupId As String = ""
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select defaultGroupId from Groups where groupid = @groupId ", sqlCon)
                    com.Parameters.AddWithValue("@groupId", Session("GroupId").ToString)
                    defaultGroupId = com.ExecuteScalar()
                End Using
                sqlCon.Close()
            End Using
            Dim Mailaddresses As String = ""
            Dim dtMailbox As New DataTable()
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select * from mailboxes where status = 1 and groupid = @groupId and channel = 'EMAIL'", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@groupId", defaultGroupId)
                    objDA.Fill(dtMailbox)
                End Using
                sqlCon.Close()
            End Using
            For Each row In dtMailbox.Rows
                Mailaddresses += "{""EmailId"":""" & row("EmailId") & """, ""MailboxId"": """ & row("MailboxId") & """},"
            Next
            If Mailaddresses = "" Then
                Mailaddresses = "[]"
            Else
                Mailaddresses = Mailaddresses.Remove(Mailaddresses.Length - 1)
                Mailaddresses = "[" & Mailaddresses & "]"
            End If


            Dim str As String = "{""Emails"":" & Mailaddresses & " }"

            Return str
        Catch ex As Exception
            Logger.catchFunc("", "WebService1.asmx", "btnFetchCasesClick", ex)
            Return 0
        End Try

    End Function

    <WebMethod(EnableSession:=True)>
    Public Function bindddpWAFrom() As String

        Try
            Dim defaultGroupId As String = ""
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select defaultGroupId from Groups where groupid = @groupId ", sqlCon)
                    com.Parameters.AddWithValue("@groupId", Session("GroupId").ToString)
                    defaultGroupId = com.ExecuteScalar()
                End Using
                sqlCon.Close()
            End Using
            Dim MailAddresses As String = ""
            Dim dtMailbox As New DataTable()
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select * from mailboxes where status = 1 and groupid = @groupId and channel = 'whatsapp'", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@groupId", defaultGroupId)
                    objDA.Fill(dtMailbox)
                End Using
                sqlCon.Close()
            End Using
            For Each row In dtMailbox.Rows
                MailAddresses += "{""EmailId"":""" & row("EmailId") & """, ""MailboxId"": """ & row("MailboxId") & """},"
            Next
            If MailAddresses = "" Then
                MailAddresses = "[]"
            Else
                MailAddresses = MailAddresses.Remove(MailAddresses.Length - 1)
                MailAddresses = "[" & MailAddresses & "]"
            End If


            Dim str As String = "{""Emails"":" & MailAddresses & " }"

            Return str
        Catch ex As Exception
            Logger.catchFunc("", "WebService1.asmx", "bindddpWAFrom", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function

    <WebMethod(EnableSession:=True)>
    Public Function getNameFromEmail(ByVal txtToValue As String, ByVal channelname As String) As String
        Try
            Dim query = "Select name from contacts where emailid  = @emailid"
            If channelname = "Whatsapp" Then
                query = "Select name from contacts where contactnumber  = @emailid"
            End If
            Dim contactName = ""
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand(query, sqlCon)
                    com.Parameters.AddWithValue("@emailid", txtToValue)
                    If Not IsDBNull(com.ExecuteScalar()) Then
                        contactName = com.ExecuteScalar()
                    End If
                End Using
                sqlCon.Close()
            End Using

            If contactName IsNot "" AndAlso contactName IsNot Nothing Then
                Return "Name: " & contactName
            Else
                Return "Name not found"
            End If

        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("LoginName").ToString, "WebService1", "txtToChange", ex)
            Return "Exception: " & ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)>
    Public Function btnOpenCaseClick(caseid As String)
        Try
            Dim dt As New DataTable
            Dim isUserWorkingOn As Boolean = 0

            Dim decryptedCaseid As String, detailpage As String = ""
            decryptedCaseid = HttpUtility.UrlDecode(caseid)
            decryptedCaseid = _ClsEncryption.DecryptData(decryptedCaseid)

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select userworkingon,channel from Case_Master  where caseId = @caseId ", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@caseId", decryptedCaseid)
                    objDA.Fill(dt)
                End Using
                sqlCon.Close()
            End Using

            If dt.Rows.Count > 0 Then
                isUserWorkingOn = dt.Rows(0)("userworkingon")
                If dt.Rows(0)("channel").tolower() = "email" Then
                    detailpage = "Case_Detail.aspx"
                Else
                    detailpage = dt.Rows(0)("channel") & "_Case_Detail.aspx"
                End If

            End If
            If Not isUserWorkingOn = True Then
                Logger.logActivity(Session("LoginName").ToString, "WebService1", "openCaseDetail", "Opening case detail page for caseid: " & caseid)

                Return "movetoCaseDetailPage," & detailpage
            Else
                Return "Call anotherUserWorkingModal()"
            End If



        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "WebService1.asmx", "btnOpenCaseClick", ex)
            Return "Exception: " & ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)>
    Public Function checkCaseExists(ddpEmailFromText As String, txtSubjectText As String, txtToText As String) As String
        Try
            Dim subj = txtSubjectText.Trim()

            Dim dt As New DataTable()

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("
                SELECT * FROM Case_Master 
                WHERE SenderAddress = @senderAdd
                AND ReceiverMailbox = @recMail
                AND Subject LIKE '%' + @sub + '%'
                AND Status != 'Started'
                AND UserWorkingOn = 0", sqlCon)

                    com.Parameters.AddWithValue("@senderAdd", ddpEmailFromText)
                    com.Parameters.AddWithValue("@recMail", txtToText)
                    com.Parameters.AddWithValue("@sub", subj)

                    Dim da As New SqlDataAdapter(com)
                    da.Fill(dt)
                End Using
            End Using

            If dt.Rows.Count > 0 Then
                Return "Exists"
            Else
                Return "Not Exists"
            End If

        Catch ex As Exception
            Return "Error"
        End Try
    End Function




    <WebMethod(EnableSession:=True)>
    Public Function btnGenerateCaseClick(ddpEmailFromText As String, txtSubjectText As String, txtToText As String, ddpEmailFromValue As String, txtNameText As String) As String

        Try
            Dim RegexObj As New Regex("^[^<>%$]*$", RegexOptions.Singleline Or RegexOptions.IgnoreCase)
            Dim MatchResults As Match = RegexObj.Match(txtSubjectText)
            Dim MatchResults1 As Match = RegexObj.Match(txtToText)
            Dim MatchResults2 As Match = RegexObj.Match(txtNameText)

            If MatchResults.Length > 0 AndAlso MatchResults1.Length > 0 AndAlso MatchResults2.Length > 0 Then

                txtSubjectText = ClsSecurity.CheckXSS(txtSubjectText, "ThrowError")
                txtToText = ClsSecurity.CheckXSS(txtToText, "ThrowError")
                txtNameText = ClsSecurity.CheckXSS(txtNameText, "ThrowError")
                If txtSubjectText = "Invalid Input" Or txtToText = "Invalid Input" Or txtNameText = "Invalid Input" Then

                    Return "Invalid Input"
                End If
                Dim dt As New DataTable
                Dim dtRestrictedAddress As New DataTable
                Dim dtr As New DataTable
                dtr.Columns.Add("RestrictToAddress")
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("select RestrictToAddress from mailboxes where emailid = @senderAdd and status = 1  ", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@senderAdd", ddpEmailFromText)
                        objDA.Fill(dtRestrictedAddress)
                    End Using
                    sqlCon.Close()
                End Using
                If dtRestrictedAddress.Rows.Count > 0 Then
                    For Each item In dtRestrictedAddress.Rows
                        For Each it In item(0).split(";")
                            dtr.Rows.Add(it)
                        Next
                    Next

                End If
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("select emailid as RestrictToAddress from mailboxes where status = 1", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com

                        objDA.Fill(dtr)
                    End Using
                    sqlCon.Close()
                End Using
                Dim subj = txtSubjectText.Replace("-", "_").Replace(":", "_")
                subj = subj + "-CaseID"
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("select * from Case_Master where SenderAddress = @senderAdd and ReceiverMailbox = @recMail and Subject like @sub  and Status != 'Started' and userworkingon = 0", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@senderAdd", ddpEmailFromText)
                        com.Parameters.AddWithValue("@recMail", txtToText)
                        com.Parameters.AddWithValue("@sub", subj + "%")
                        objDA.Fill(dt)
                    End Using
                    sqlCon.Close()
                End Using
                If dtr.Rows.Count > 0 Then
                    For Each item In dtr.Rows
                        If item("RestrictToAddress") = txtToText Then
                            Return "Sending email to the entered receiver address is not allowed"
                        End If
                    Next
                End If
                If dt.Rows.Count > 0 Then
                    Return "Case with the subject already exists for the same receiver"

                Else

                    Dim startIndex As Integer = ddpEmailFromText.IndexOf("@")
                    Dim endIndex As Integer = ddpEmailFromText.IndexOf(".", startIndex)
                    Dim sourceDomain = ddpEmailFromText.Substring(startIndex + 1, (endIndex - 1) - startIndex)

                    Dim dtEmailFrom As New DataTable
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("select * from mailboxes where mailboxid= @emailId ", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@emailId", ddpEmailFromValue)
                            objDA.Fill(dtEmailFrom)
                        End Using
                        sqlCon.Close()
                    End Using
                    Dim dtCont As New DataTable()
                    Dim existingCRN = ""
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("select emailid,crn from contacts where EmailId =@EmailId", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@EmailId", txtToText)
                            objDA.Fill(dtCont)
                        End Using
                        sqlCon.Close()
                    End Using

                    If dtCont.Rows.Count > 0 Then
                        If Not IsDBNull(dtCont.Rows(0)(1)) Then
                            existingCRN = dtCont.Rows(0)(1)
                        Else
                            existingCRN = ""
                        End If
                    Else
                        existingCRN = ""
                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                            sqlCon.Open()
                            Using com As New SqlCommand("Insert into [Contacts] (Name, EmailId, Status,AddedOn,CRN) values (@Name,@EmailId,@Status,@AddedOn,@CRN)", sqlCon)

                                com.Parameters.AddWithValue("@EmailId", txtToText)
                                com.Parameters.AddWithValue("@Name", txtNameText)
                                com.Parameters.AddWithValue("@Status", 1)
                                com.Parameters.AddWithValue("@AddedOn", DateTime.Now)
                                com.Parameters.AddWithValue("@CRN", "")
                                com.ExecuteNonQuery()
                            End Using
                            sqlCon.Close()
                        End Using
                    End If

                    Dim channelid As String = ""

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("select channelid from channels where channel = 'EMAIL'", sqlCon)

                            If Not IsDBNull(com.ExecuteScalar()) Then
                                channelid = com.ExecuteScalar()
                            End If
                        End Using
                        sqlCon.Close()
                        sqlCon.Dispose()
                    End Using

                    Dim caseid As Integer

                    Dim bool As Boolean
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Insert into [Case_Master] (Channelid,EscalationLevel,OpenedDate,SentDate,CRN,ReceiverName,SenderName,OwnedBy,CurrentUser, Status,NewMsgArrived, Channel, Subject,CreatedDate,sourceDomain,SenderAddress,ReceiverMailbox,UserWorkingOn,Type,GroupId)
    output INSERTED.caseid values (@Channelid,1,@dt,@SentDate,@crn,@ReceiverName, @dtEmailFrom,@userid,@userId,'Started',0,'EMAIL', @sub,@dt,@srcDom, @emailFrom, @to,0,'OUT',@groupId)", sqlCon)


                            com.Parameters.AddWithValue("@Channelid", channelid)
                            com.Parameters.AddWithValue("@SentDate", DateTime.Now)
                            com.Parameters.AddWithValue("@crn", existingCRN)
                            com.Parameters.AddWithValue("@dtEmailFrom", dtEmailFrom.Rows(0)("EmailUsername").ToString)
                            com.Parameters.AddWithValue("@userid", Session("UserID").ToString)
                            com.Parameters.AddWithValue("@sub", txtSubjectText)
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.Parameters.AddWithValue("@srcDom", sourceDomain)
                            com.Parameters.AddWithValue("@groupId", dtEmailFrom.Rows(0)("groupId").ToString())
                            com.Parameters.AddWithValue("@emailFrom", ddpEmailFromText)
                            com.Parameters.AddWithValue("@to", txtToText)
                            com.Parameters.AddWithValue("@ReceiverName", txtNameText)
                            caseid = com.ExecuteScalar()
                            bool = True
                        End Using
                        sqlCon.Close()
                    End Using

                    If bool = True Then

                        Logger.logActivity(Session("LoginName").ToString, "WebService1", "btnGenerateCase", "New case generated successfully with caseid: " & caseid)

                        Dim updatedSubject As String = txtSubjectText.Replace("-", "_")
                        updatedSubject = updatedSubject + "-CaseID:" + caseid.ToString()

                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                            sqlCon.Open()
                            Using com As New SqlCommand("Update case_master set UserWorkingOn = @UserWorkingOn,Subject =@Subject, CurrentUser = @Userid , OwnedBy =  @Userid where caseid =@caseid", sqlCon)
                                com.Parameters.AddWithValue("@caseId", caseid)
                                com.Parameters.AddWithValue("@Subject", updatedSubject)
                                com.Parameters.AddWithValue("@UserWorkingOn", 1)
                                com.Parameters.AddWithValue("@Userid", Session("UserID").ToString)
                                com.ExecuteNonQuery()
                            End Using
                            sqlCon.Close()
                        End Using

                        Dim encryptedCaseid As String
                        encryptedCaseid = _ClsEncryption.EncryptData(caseid)

                        encryptedCaseid = HttpUtility.UrlEncode(encryptedCaseid)
                        Return "Case_Detail.aspx?id=" & encryptedCaseid & "&existingCase=Outbound"


                    End If
                End If
            Else
                Logger.logActivity(Context.Session("LoginName").ToString, "AgentMasterPage", "btnGenerateCase", "Characters not allowed")

                Return "Invalid Input"
            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "Webservice1", "btnGenerateCase", ex)
            Return "Exception: " & ex.Message
        End Try
        Return Nothing
    End Function

    <WebMethod(EnableSession:=True)>
    Public Function CheckIfWhatsappAllowed() As String
        Try
            Dim isEnabled = ""

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select settingvalue from settings  where settingname = 'EnableWhatsappOutbound'", sqlCon)
                    isEnabled = com.ExecuteScalar()
                End Using
                sqlCon.Close()
            End Using

            If isEnabled.ToLower() = "true" Then
                If Session("RoleTitle") = "Agent" Then
                    Dim isEnabledA = ""
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("select um.channelid from usermedias um inner join channels c on um.ChannelId = c.ChannelId 
where c.Channel = 'Whatsapp' and userid = @userid", sqlCon)
                            com.Parameters.AddWithValue("@userid", HttpContext.Current.Session("UserID").ToString)
                            If Not IsDBNull(com.ExecuteScalar()) Then
                                isEnabledA = com.ExecuteScalar()
                            End If
                        End Using
                        sqlCon.Close()
                    End Using
                    If Not isEnabledA = "" AndAlso Not isEnabledA Is Nothing Then
                        Return "Allowed"
                    Else
                        Return "NotAllowed"
                    End If
                End If
                Return "Allowed"
            Else
                Return "NotAllowed"
            End If
        Catch EX As Exception

            Logger.catchFunc(Context.Session("LoginName").ToString, "Webservice1", "CheckIfWhatsappAllowed", EX)
            Return "Exception: " & EX.Message
        End Try
    End Function




    <WebMethod(EnableSession:=True)>
    Public Function btnGenerateWACaseClick(ddpEmailFromText As String, txtSubjectText As String, txtToText As String, ddpEmailFromValue As String, txtNameText As String) As String
        Try
            Dim dt As New DataTable
            Dim subj = txtSubjectText.Replace("-", "_").Replace(":", "_")
            subj = subj + "-CaseID"
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("select caseid from Case_Master where (SenderAddress = @txtTo or ReceiverMailbox = @txtTo) and Status IN ('New','Pending')", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@txtTo", txtToText)
                    objDA.Fill(dt)
                End Using
                sqlCon.Close()
            End Using

            If dt.Rows.Count > 0 Then
                Return "Case already in process for the same receiver"

            Else

                Dim dtEmailFrom As New DataTable
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("select groupid,EmailUsername from mailboxes where mailboxid= @emailId ", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@emailId", ddpEmailFromValue)
                        objDA.Fill(dtEmailFrom)
                    End Using
                    sqlCon.Close()
                End Using
                Dim dtCont As New DataTable()
                Dim existingCRN = ""
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("select emailid,crn,contactid,contactnumber from contacts where ContactNumber =@ContactNumber", sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@ContactNumber", txtToText)
                        objDA.Fill(dtCont)
                    End Using
                    sqlCon.Close()
                End Using

                If dtCont.Rows.Count > 0 Then
                    If Not IsDBNull(dtCont.Rows(0)("crn")) Then
                        existingCRN = dtCont.Rows(0)("crn")
                    Else
                        existingCRN = ""
                    End If
                Else
                    existingCRN = ""
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Insert into [Contacts] (Name, ContactNumber,EmailId, Status,AddedOn,CRN) values (@Name,@No,@EmailId,@Status,@AddedOn,@CRN)", sqlCon)

                            com.Parameters.AddWithValue("@No", txtToText)
                            com.Parameters.AddWithValue("@EmailId", txtToText & "@c.us")
                            com.Parameters.AddWithValue("@Name", txtNameText)
                            com.Parameters.AddWithValue("@Status", 1)
                            com.Parameters.AddWithValue("@AddedOn", DateTime.Now)
                            com.Parameters.AddWithValue("@CRN", "")
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using
                End If

                Dim caseid As Integer

                Dim bool As Boolean
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open() 'query = " NewMsgArrived, CreatedDate, ModifiedDate) VALUES(''" &  & "','" & Name & "','" & Subject & "','WhatsApp','False', '" & Format(Now, "yyyy-MM-dd HH:mm:ss") & "', '" & Format(Now, "yyyy-MM-dd HH:mm:ss") & "')"
                    Using com As New SqlCommand("Insert into [Case_Master] (ChatID,EscalationLevel,OpenedDate,ModifiedDate,CRN,ReceiverName,SenderName,OwnedBy,CurrentUser,
Status,NewMsgArrived, Channel, Subject,CreatedDate,SenderAddress,ReceiverMailbox,UserWorkingOn,Type,GroupId)
    output INSERTED.caseid values (@ChatID,1,@dt,@dt,@crn,@ReceiverName, @SenderName,@userid,@userId,'Started',0,'Whatsapp', @sub,@dt, @emailFrom,
@to,0,'OUT',@groupId)", sqlCon)

                        com.Parameters.AddWithValue("@crn", existingCRN)
                        com.Parameters.AddWithValue("@SenderName", dtEmailFrom.Rows(0)("EmailUsername").ToString)
                        com.Parameters.AddWithValue("@userid", Session("UserID").ToString)
                        com.Parameters.AddWithValue("@sub", txtSubjectText)
                        com.Parameters.AddWithValue("@dt", DateTime.Now)
                        com.Parameters.AddWithValue("@groupId", dtEmailFrom.Rows(0)("groupId").ToString())
                        com.Parameters.AddWithValue("@emailFrom", ddpEmailFromText)
                        com.Parameters.AddWithValue("@to", txtToText)
                        com.Parameters.AddWithValue("@ReceiverName", txtNameText)
                        com.Parameters.AddWithValue("@ChatID", txtToText & "@c.us")
                        caseid = com.ExecuteScalar()
                        bool = True
                    End Using
                    sqlCon.Close()
                End Using

                If bool = True Then

                    Logger.logActivity(Session("LoginName").ToString, "WebService1", "GenerateWACase", "New whatsapp case generated successfully with caseid: " & caseid)

                    Dim updatedSubject As String = txtSubjectText.Replace("-", "_")
                    updatedSubject = updatedSubject + "-CaseID:" + caseid.ToString()

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Update case_master set Subject =@Subject where caseid =@caseid", sqlCon)
                            com.Parameters.AddWithValue("@caseId", caseid)
                            com.Parameters.AddWithValue("@Subject", updatedSubject)
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using

                    Dim encryptedCaseid As String

                    encryptedCaseid = _ClsEncryption.EncryptData(caseid)
                    encryptedCaseid = HttpUtility.UrlEncode(encryptedCaseid)
                    Return "Whatsapp_Case_Detail.aspx?id=" & encryptedCaseid & "&existingCase=Outbound"

                End If
            End If

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "Webservice1", "GenerateWACase", ex)
            Return "Exception: " & ex.Message
        End Try
        Return Nothing
    End Function

    <WebMethod(EnableSession:=True)>
    Public Function ToReadyOutbound(ByVal UserState As String) As String

        Dim context As HttpContext = HttpContext.Current

        Try
            If context.Session("RoleTitle") = "Agent" Then

                If context.Session("PreviousState") Is Nothing Then
                    context.Session("PreviousState") = "Timed out"
                End If


                Dim diff As TimeSpan = DateTime.Now - Convert.ToDateTime(HttpContext.Current.Session("ActTimeBegin"))
                'Dim diffT = Convert.ToInt32(diff.Seconds)
                Dim diffT = Convert.ToInt32(diff.Seconds) + (Convert.ToInt32(diff.Minutes) * 60) + (Convert.ToInt32(diff.Hours) * 60 * 60)

                HttpContext.Current.Session("ActTimeBegin") = DateTime.Now
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Insert into Agent_Activity_Log (UserId,ActivityTime,Activity,Duration,PreviousState) values (@UserId,@ActivityTime,@Activity,@Duration,@PreviousState) ", sqlCon)

                        com.Parameters.AddWithValue("@UserId", HttpContext.Current.Session("UserID"))
                        com.Parameters.AddWithValue("@ActivityTime", DateTime.Now)
                        com.Parameters.AddWithValue("@Activity", UserState)
                        com.Parameters.AddWithValue("@Duration", diffT)
                        com.Parameters.AddWithValue("@PreviousState", HttpContext.Current.Session("PreviousState"))
                        com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using

                context.Session("PreviousState") = Nothing
                HttpContext.Current.Session("PreviousState") = UserState

            End If



            Return "1"

        Catch EX As Exception

            Logger.catchFunc(context.Session("LoginName").ToString, "Webservice1", "ToReadyOutbound", EX)
            Return "Exception: " & EX.Message
        End Try

    End Function

    <WebMethod(EnableSession:=True)>
    Public Function WhatsappSocketError()
        Try
            Logger.logException("", "WebService1", "WhatsappSocketError", "Whatsapp service not connected. Websocket returned an error.")
            Return 1
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "Webservice1", "WhatsappSocketError", ex)
            Return "Exception: " & ex.Message
        End Try
    End Function


    <WebMethod(True)>
    Public Function SetExit() As Boolean
        HttpContext.Current.Session("Exit") = "true"
        Return True
    End Function

    <WebMethod(True)>
    Public Function CallLogoutOnCross() As Boolean
        Try
            If Context.Session("Exit") = "true" Then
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

                Logger.logActivity("", "WebService1", "CallLogoutOnCross", "UserID: " & Session("UserID") & "| Logout Successfully")

                Me.Session.Clear()
                Me.Session.RemoveAll()
                Me.Session.Abandon()

                Session("AlreadyOpened") = Nothing
                Session("LastOpenedPageURL") = Nothing
                Session("LastURLPageName") = Nothing
                Session("PasswordAttemptCounter") = Nothing
            End If
        Catch ex As Exception
            Logger.catchFunc(Session("UserID"), "WebService1", "CallLogoutOnCross", ex)
        End Try
        Return Nothing
    End Function

    <WebMethod(EnableSession:=True)>
    Public Function NotReadyAgent(ByVal NotReadyName As String) As String
        Dim context As HttpContext = HttpContext.Current
        '
        Try

            Dim diff As TimeSpan = DateTime.Now - Convert.ToDateTime(HttpContext.Current.Session("ActTimeBegin"))
            Dim diffT = Convert.ToInt32(diff.Seconds) + (Convert.ToInt32(diff.Minutes) * 60) + (Convert.ToInt32(diff.Hours) * 60 * 60)

            If context.Session("PreviousState") Is Nothing Then
                context.Session("PreviousState") = "Timed out"
            End If
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Insert into Agent_Activity_Log (UserId,ActivityTime,Activity,Duration,PreviousState) values (@UserId,@ActivityTime,@Activity,@Duration,@PreviousState) ", sqlCon)

                    com.Parameters.AddWithValue("@UserId", context.Session("UserID"))
                    com.Parameters.AddWithValue("@ActivityTime", DateTime.Now)
                    com.Parameters.AddWithValue("@Activity", NotReadyName)
                    com.Parameters.AddWithValue("@Duration", diffT)
                    com.Parameters.AddWithValue("@PreviousState", context.Session("PreviousState"))
                    com.ExecuteNonQuery()
                End Using
                sqlCon.Close()
            End Using

            context.Session("ActTimeBegin") = DateTime.Now

            context.Session("PreviousState") = Nothing
            context.Session("PreviousState") = NotReadyName

            Logger.logActivity(context.Session("LoginName").ToString, "WebService1", "NotReadyAgent", "User is at NotReady state for " + NotReadyName)

            Return "Success"


        Catch EX As Exception
            Logger.catchFunc(context.Session("LoginName").ToString, "WebService1", "NotReadyAgent", EX)
            Return "Exception: " & EX.Message
        End Try
    End Function

    <WebMethod(True)>
    Public Function ChangePassword(password As String, previousPasswordCount As String, passwordExpirationDays As String) As String
        Dim context As HttpContext = HttpContext.Current
        Dim rtnStr = ""

        Try
            Dim _HeaderToken As String = context.Request.Headers("slogToken")
            Dim tknResponce As String = ClsSecurity.ValidateToken(_HeaderToken)
            If tknResponce.ToString().Trim().ToLower() = "ok" Then


                Dim passwordvalueAlredyinDB = False
                Dim UserPassword As String

                UserPassword = _ClsEncryption.EncryptData(password)

                Dim dt As New DataTable
                If previousPasswordCount > 0 Then
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("select top (@no) * from PasswordHistory where  userid=@userid  order by LastInsertOn desc", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@no", previousPasswordCount)
                            com.Parameters.AddWithValue("@userId", context.Session("UserID").ToString)
                            objDA.Fill(dt)
                        End Using
                        sqlCon.Close()
                    End Using
                    If dt.Rows.Count > 0 Then

                        For Each row As DataRow In dt.Rows
                            Dim value As String = row("Password").ToString()
                            If value = UserPassword Then
                                passwordvalueAlredyinDB = True
                                Exit For
                            Else
                                passwordvalueAlredyinDB = False
                            End If
                        Next
                    End If

                End If
                If passwordvalueAlredyinDB = False Then
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Update Users set Password= @pass ,PasswordExpiryDate = @passED , FirstLogin=0  where UserId = @userId ", sqlCon)
                            com.Parameters.AddWithValue("@pass", UserPassword)
                            com.Parameters.AddWithValue("@passED", DateTime.Now.AddDays(passwordExpirationDays))
                            com.Parameters.AddWithValue("@userId", context.Session("UserID").ToString())
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using

                    Logger.logActivity(context.Session("LoginName").ToString, "ChangePassword", "btnChangePassword", "User password changed, New Password: " & password)

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Insert into [passwordHistory] (userid,lastinsertOn,password) values ( @userId,@dt,@pass )", sqlCon)

                            com.Parameters.AddWithValue("@userId", HttpContext.Current.Session("UserID").ToString)
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.Parameters.AddWithValue("@pass", UserPassword)
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using

                    Logger.logActivity(context.Session("LoginName").ToString, "ChangePassword", "btnChangePassword", "User password changed, and save in Password History ,New Password: " & password)

                Else

                    Logger.logActivity(context.Session("LoginName").ToString, "ChangePassword", "btnChangePassword", "Err: This password already present in password history table ")
                    Return "ERROR: kindly set new password . This password already exist in history."

                End If
                rtnStr = "1"
                Return rtnStr
            Else
                Logger.logActivity(context.Session("LoginName").ToString, "ChangePassword", "btnChangePassword", "Not authorized")
                Return "ERROR: Not authorized."
            End If
        Catch ex As Exception
            Logger.catchFunc(context.Session("UserID").ToString, "ChangePassword", "btnChangePassword", ex)
            Return "Exception: " & ex.Message
        End Try

        Return Nothing
    End Function
End Class