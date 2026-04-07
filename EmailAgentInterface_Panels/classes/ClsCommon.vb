Imports System.Data.SqlClient

Public Class ClsCommon
    Shared _clsDBAccess As New ClsDbAccess



    Public Sub ClearHighlights(ByVal nodes As TreeNodeCollection)
        For Each node As TreeNode In nodes
            node.Text = node.Text.Replace("<span style='background-color:yellow'>", "").Replace("</span>", "")
            ClearHighlights(node.ChildNodes)
        Next
    End Sub

    Public Sub HighlightNodes(ByVal nodes As TreeNodeCollection, ByVal searchFor As String)
        For Each node As TreeNode In nodes
            If node.Text.ToUpper().Contains(searchFor) Then

                If node.Parent IsNot Nothing Then
                    node.Parent.Expand()
                    If node.Parent.Parent IsNot Nothing Then
                        node.Parent.Parent.Expand()
                    End If
                End If
                node.Text = $"<span style='background-color:yellow'>{node.Text}</span>"
            End If
            HighlightNodes(node.ChildNodes, searchFor)
        Next
    End Sub

    Public Sub MarkAbondonedCases(ip, groupid, _AutoExitFromWACaseAfter, _AutoExitFromWebchatCaseAfter)
        Try
            Dim dt As New DataTable
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select * from case_master where status = 'Pending' and [type] = 'IN' and groupid = @groupid and DATEDIFF(SECOND,ModifiedDate,getdate()) > @AutoExitFromWACaseAfter
and channel = @Channelname and currentuser is not null
order by ModifiedDate desc, CreatedDate", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    objDA.SelectCommand.CommandTimeout = 60 ' seconds
                    com.Parameters.AddWithValue("@Channelname", "whatsapp")
                    com.Parameters.AddWithValue("@groupid", groupid)
                    com.Parameters.AddWithValue("@AutoExitFromWACaseAfter", _AutoExitFromWACaseAfter)

                    objDA.Fill(dt)
                End Using

                sqlCon.Close()
            End Using
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select * from case_master where status = 'Pending' and groupid = @groupid and DATEDIFF(SECOND,ModifiedDate,getdate()) > @AutoExitFromWebchatCaseAfter
and channel = @Channelname and currentuser is not null
order by ModifiedDate desc, CreatedDate", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    objDA.SelectCommand.CommandTimeout = 60 ' seconds
                    com.Parameters.AddWithValue("@Channelname", "webchat")
                    com.Parameters.AddWithValue("@groupid", groupid)
                    com.Parameters.AddWithValue("@AutoExitFromWebchatCaseAfter", _AutoExitFromWebchatCaseAfter)

                    objDA.Fill(dt)
                End Using

                sqlCon.Close()
            End Using
            Dim GroupName = ""
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select groupname from Groups where groupid = @groupid", sqlCon)
                    com.Parameters.AddWithValue("@groupid", groupid)
                    GroupName = com.ExecuteScalar()
                End Using
                sqlCon.Close()
            End Using
            If dt.Rows.Count > 0 Then

                For Each r In dt.Rows
                    Dim ownby As String = r("ownedby").ToString()
                    Dim caseid As String = r("caseid").ToString()
                    Dim chatid As String = r("chatid").ToString()
                    Dim subject As String = r("subject").ToString()
                    Dim channelid As String = r("channelid").ToString()
                    Dim channelname As String = r("channel").ToString()
                    Dim receiver As String = r("receivermailbox").ToString()
                    Dim sender As String = r("senderaddress").ToString()
                    Dim sendername As String = r("sendername").ToString()

                    Dim dtt = DateTime.Now
                    dtt = DateTime.ParseExact(dtt.ToString("yyyy-MM-dd HH:mm:ss"), "yyyy-MM-dd HH:mm:ss", Nothing)


                    If r("Channel").tolower() = "whatsapp" Then
                        Dim query As String = "Insert into Whatsapp_Transactions (Sent,EmailTo,ChatId,modifieddate,IfExisting,CaseId, Type , EmailSubject,EmailBody,CreatedDate,Status,Direction,EmailFromName,
EmailFrom,userid,groupid,channelid,GroupName)
output INSERTED.recID values (0,@emailto,@chatid,@dateT,@IfExisting,@caseId ,@type,@subject,@body,@dateT,'New',@direction,@fromName,@from,@userid,@groupid,@channelid,@GroupName)"

                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                            sqlCon.Open()
                            Using com As New SqlCommand(query, sqlCon)
                                com.Parameters.AddWithValue("@chatid", chatid)
                                com.Parameters.AddWithValue("@dateT", dtt)
                                com.Parameters.AddWithValue("@IfExisting", 0)
                                com.Parameters.AddWithValue("@caseId", caseid)
                                com.Parameters.AddWithValue("@type", "chat")
                                com.Parameters.AddWithValue("@subject", subject)
                                com.Parameters.AddWithValue("@body", "Thank you for contacting. Hope to see you again soon. Bye...")
                                com.Parameters.AddWithValue("@direction", "OUT")
                                com.Parameters.AddWithValue("@emailto", receiver)
                                com.Parameters.AddWithValue("@from", sender)
                                com.Parameters.AddWithValue("@fromName", sendername)
                                com.Parameters.AddWithValue("@userid", ownby)
                                com.Parameters.AddWithValue("@groupid", groupid)
                                com.Parameters.AddWithValue("@channelid", channelid)
                                com.Parameters.AddWithValue("@GroupName", GroupName)

                                com.ExecuteScalar()
                            End Using
                            sqlCon.Close()
                        End Using
                    Else


                        Dim query As String = "Insert into webChat_Transactions (EmailTo,IfExisting,CaseId, MessageType , EmailSubject,EmailBody,CreatedDate,Status,Direction,EmailFromName,
EmailFrom,userid,groupid,channelid,GroupName,addedinchat)
output INSERTED.recID values (@emailto,@IfExisting,@caseId ,@type,@subject,@body,@dateT,'New',@direction,@fromName,@from,@userid,@groupid,@channelid,@GroupName,0)"

                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                            sqlCon.Open()
                            Using com As New SqlCommand(query, sqlCon)
                                com.Parameters.AddWithValue("@dateT", dtt)
                                com.Parameters.AddWithValue("@IfExisting", 0)
                                com.Parameters.AddWithValue("@caseId", caseid)
                                com.Parameters.AddWithValue("@type", "Text")
                                com.Parameters.AddWithValue("@subject", subject)
                                com.Parameters.AddWithValue("@body", "Thank you for contacting. Hope to see you again soon. Bye...")
                                com.Parameters.AddWithValue("@direction", "OUT")
                                com.Parameters.AddWithValue("@emailto", receiver)
                                com.Parameters.AddWithValue("@from", sender)
                                com.Parameters.AddWithValue("@fromName", sendername)
                                com.Parameters.AddWithValue("@userid", ownby)
                                com.Parameters.AddWithValue("@groupid", groupid)
                                com.Parameters.AddWithValue("@channelid", channelid)
                                com.Parameters.AddWithValue("@GroupName", GroupName)
                                com.ExecuteScalar()
                            End Using
                            sqlCon.Close()
                        End Using
                    End If



                    Dim strQuery = "Update Case_Master set status=@status ,replieddate=@dt, ModifiedDate =@dt where caseId = @caseId"
                    Dim bool As Boolean = False
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand(strQuery, sqlCon)
                            com.Parameters.AddWithValue("@status", "Replied")
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.Parameters.AddWithValue("@caseId", caseid)
                            bool = com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Insert into Cases_Workcodes (caseid,workcode,addedon,userid,channel) values(@caseid,@wcode,@dt,@userid,@channel)", sqlCon)
                            com.Parameters.AddWithValue("@wcode", "Abondoned")
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.Parameters.AddWithValue("@userid", ownby)
                            com.Parameters.AddWithValue("@caseId", caseid)
                            com.Parameters.AddWithValue("@channel", channelname)
                            bool = com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using

                    Logger.logActivity("", "AbondonedClass", "MarkAbondonedCases", "Caseid: " & caseid & " is marked as abondoned")
                Next
            End If
        Catch ex As Exception
            Logger.catchFunc("", "AbondonedClass", "MarkAbondonedCases", ex)
        End Try


    End Sub

    Public Function GetUserWorkingOnCase(caseid As String) As Boolean
        Dim isUserWorkingOn As Boolean
        Dim dt As New DataTable
        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("select UserWorkingOn from case_master where caseId= @caseid", sqlCon)
                Dim objDA As New SqlDataAdapter
                objDA.SelectCommand = com
                com.Parameters.AddWithValue("@caseid", caseid)
                objDA.Fill(dt)
            End Using
            sqlCon.Close()
        End Using
        If dt.Rows.Count > 0 Then
            If IsDBNull(dt.Rows(0)(0)) Then
                isUserWorkingOn = 0
            Else
                isUserWorkingOn = dt.Rows(0)(0)
            End If
        End If
        Return isUserWorkingOn
    End Function

    Public Function GetCaseChannel(caseid As String)
        Dim channel As String = ""
        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("select channel from Case_Master where caseId = @caseId", sqlCon)
                com.Parameters.AddWithValue("@caseId", caseid)
                channel = com.ExecuteScalar()
            End Using
            sqlCon.Close()
        End Using
        Return channel
    End Function


End Class
