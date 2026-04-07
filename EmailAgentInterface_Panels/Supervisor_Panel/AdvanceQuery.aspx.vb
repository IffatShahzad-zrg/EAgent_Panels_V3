Imports System.Data.SqlClient
Imports System.IO
Public Class AdvanceQuery
    Inherits System.Web.UI.Page

    Shared _clsDBAccess As New ClsDbAccess
    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionSuperAdmin("2")
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not IsPostBack Then
                txtDate.Value = Now.ToString("dd-MM-yyyy")
                Dim dtSettings As New DataTable

                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("select settingname, settingvalue from settings where settingname in ('ShowCustomOption','AllowDeleteCustom',
'AdvanceQueryRowCount')", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            objDA.Fill(dtSettings)
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using

                For Each row As DataRow In dtSettings.Rows
                    If row.Item("SettingName").tolower() = "showcustomoption" Then
                        If row.Item("settingvalue").ToString().ToLower() = "true" Then
                            divCustomOption.Visible = True
                        End If
                    ElseIf row.Item("SettingName") = "AllowDeleteCustom" Then
                        hdnAllowDelete.Value = row.Item("settingvalue").ToString()
                    ElseIf row.Item("SettingName") = "AdvanceQueryRowCount" Then
                        hdnRowCount.Value = row.Item("settingvalue").ToString()
                    End If
                Next

            End If
        Catch ex As Exception
            Logger.catchFunc("", "AdvanceQuery", "Page_Load", ex)
        End Try
    End Sub

    <System.Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function GetRecords(table, value, allowDelete, rowCount) As String
        'Dim sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
        Dim dt As New DataTable()
        Dim records As String = ""
        Try
            If table = "Email_Transactions" Then
                If value = "" Then
                    records = "Select recid,caseid,emailto,emailcc,emailbcc,emailsubject,userid,createddate As receiveddate,direction, emailfromname As sendername, emailfrom As senderaddress, IfExisting, LastIncomingRecId,sentdate from  " + table
                Else
                    records = "Select recid,caseid,emailto,emailcc,emailbcc,emailsubject,userid,createddate As receiveddate,direction, emailfromname As sendername, emailfrom As senderaddress, IfExisting, LastIncomingRecId, sentdate from  " + table + " where  " + value
                End If

            ElseIf table = "Case_Master" Then
                If value = "" Then
                    records = "Select caseid,sendername,ownedby,currentuser,status,workcode,newmsgarrived,Subject,createddate As receiveddate,openeddate,senderaddress,type,replieddate,sentdate from  " + table
                Else
                    records = "Select caseid,sendername,ownedby,currentuser,status,workcode,newmsgarrived,Subject,createddate As receiveddate,openeddate,senderaddress,type,replieddate, sentdate from  " + table + " where  " + value
                End If
            ElseIf table = "EmailAssignData" Then
                If value = "" Then
                    records = "Select * FROM " + table
                Else
                    records = "Select * FROM " + table + " where  " + value
                End If
            ElseIf table = "Custom" Then
                If value.ToLower.Contains("select") Then
                    records = value
                ElseIf value.ToLower.Contains("delete") Then
                    If allowDelete.tolower() = "true" Then
                        records = "UpdateQuery"
                    Else
                        Return "Delete query Is Not allowed. | Success"
                    End If
                Else
                    records = "UpdateQuery"
                End If
            Else
                If value = "" Then
                    records = "Select  * from  " + table + ""
                Else
                    records = "Select * from  " + table + " where  " + value
                End If
            End If

            If records = "UpdateQuery" Then
                Dim RowsAffected As Integer
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand(value, sqlCon)
                            RowsAffected = com.ExecuteNonQuery()
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using
                Return "CustomSuccess | " & RowsAffected
            Else
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand(records, sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            objDA.Fill(dt)
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using
            End If


            Dim rows As Integer = dt.Rows.Count
            If rows > rowCount Then
                Return "False | " & rows
            Else
                Dim result As String = Newtonsoft.Json.JsonConvert.SerializeObject(dt)
                Return result
            End If
        Catch ex As Exception
            Return "[]"
        End Try
    End Function



    <System.Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function GetCount(ByVal TableName As String, ByVal WhereClause As String) As String()

        Dim sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
        Dim returnStatement(2) As String
        Try
            Dim query As String = ""
            If TableName.ToLower() = "custom" Then
                query = WhereClause
            Else

                query = "Select * FROM " & TableName
                If WhereClause.Trim() <> "" Then
                    query = query & " WHERE " & WhereClause
                End If
            End If
            Dim ds As New DataSet

            '
            Dim sda As New SqlDataAdapter(query, sqlCon)
            sda.Fill(ds)

            If ds.Tables(0).Rows.Count > 0 Then
                returnStatement(0) = "success"
                returnStatement(1) = ds.Tables(0).Rows.Count
            Else
                returnStatement(0) = "norecordfound"
                returnStatement(1) = "No record found."
            End If
        Catch ex As Exception
            returnStatement(0) = "exception"
            returnStatement(1) = ex.Message
            Logger.catchFunc("", "AdvanceQuery", "GetCount", ex)
        End Try
        Return returnStatement
    End Function

    <System.Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function GetLogs(ByVal ToDate As String, ByVal AppName As String) As String()
        Dim returnStatment(2) As String
        Try
            Dim LogsPath As String = String.Empty
            Dim NewLogsFolder As String = HttpContext.Current.Server.MapPath("~/TempLogs/" & DateTime.Now.ToString("ddMMyyyyhhmmss"))
            If Directory.Exists(NewLogsFolder) = False Then
                Directory.CreateDirectory(NewLogsFolder)
            End If
            Try
                Dim dir As DirectoryInfo = New DirectoryInfo(HttpContext.Current.Server.MapPath("~/TempLogs/"))
                For Each path As DirectoryInfo In dir.GetDirectories
                    path.Delete(True)
                Next
            Catch ex As Exception
                'Logger.catchFunc("", "AdvanceQuery", "GetLogs", ex)
            End Try

            Dim filereader As String = CopyFilesToFolder(NewLogsFolder, ToDate, AppName)

            If filereader = "" Then
                returnStatment(0) = "nologsfound"
                returnStatment(1) = "No logs found"
            Else
                returnStatment(0) = "success"
                returnStatment(1) = filereader

            End If
        Catch ex As Exception
            returnStatment(0) = "exception"
            returnStatment(1) = ex.Message
            Logger.catchFunc("", "AdvanceQuery", "GetLogs", ex)
        End Try
        Return returnStatment
    End Function



    <System.Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Sub ExportLogs(ByVal ToDate As String, ByVal AppName As String)
        Dim returnStatment(2) As String
        Try
            Dim LogsPath As String = String.Empty
            Dim NewLogsFolder As String = HttpContext.Current.Server.MapPath("~/TempLogs/" & DateTime.Now.ToString("ddMMyyyyhhmmss"))
            If Directory.Exists(NewLogsFolder) = False Then
                Directory.CreateDirectory(NewLogsFolder)
            End If
            Dim dir As DirectoryInfo = New DirectoryInfo(HttpContext.Current.Server.MapPath("~/TempLogs/"))
            For Each path As DirectoryInfo In dir.GetDirectories
                path.Delete(True)
            Next

            Dim filereader As String = CopyFilesToFolder(NewLogsFolder, ToDate, AppName)
            Dim strFriendlyName As String = AppName & CDate(ToDate).ToString("dd-MM-yyyy") & ".txt"
            'Dim strFileName As String = System.IO.Path.GetRandomFileName()

            'Using sw As New StreamWriter(Server.MapPath("TextFiles/" + strFileName + ".txt"))
            '    sw.WriteLine(txtText.Text)
            '    sw.Close()
            'End Using

            '       Dim fs As System.IO.FileStream = Nothing


            '       fs = System.IO.File.Open(Server.MapPath("TextFiles/" + strFileName +
            '".txt"), System.IO.FileMode.Open)
            'Dim btFile(filereader.Length) As Byte
            ''       fs.Read(btFile, 0, fs.Length)
            ''       fs.Close()
            'With HttpContext.Current.Response
            '    .AddHeader("Content-disposition", "attachment;filename=" & strFriendlyName)
            '    '.AppendHeader("Content-Length", filereader.Length.ToString())
            '    .ContentType = "application/octet-stream"
            '    '.AppendHeader("Content-Disposition", "attachment;filename=\" & AppName & CDate(FromDate).ToString("dd-MM-yyyy") & "_TO_" & CDate(ToDate).ToString("dd-MM-yyyy") & ".txt\ ")
            '    .BinaryWrite(btFile)
            '    .End()
            'End With

            'HttpContext.Current.Response.Clear()
            'HttpContext.Current.Response.ClearHeaders()
            Dim Response As HttpResponse = HttpContext.Current.Response
            Response.Clear()
            'Response.ContentType = "application/octet-stream"
            Response.Charset = ""
            HttpContext.Current.Response.AppendHeader("Content-Length", filereader.Length.ToString())
            HttpContext.Current.Response.ContentType = "text/plain"
            HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=\" & AppName & CDate(ToDate).ToString("dd-MM-yyyy") & ".txt\ ")

            'Response.AddHeader("Content-Disposition", String.Format("attachment; filename=\" & strFriendlyName))
            Response.Flush()
            Response.Write(filereader)
            Response.End()
            'HttpContext.Current.Response.AppendHeader("Content-Length", filereader.Length.ToString())
            'HttpContext.Current.Response.ContentType = "text/plain"
            'HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=\" & AppName & CDate(FromDate).ToString("dd-MM-yyyy") & "_TO_" & CDate(ToDate).ToString("dd-MM-yyyy") & ".txt\ ")

            'HttpContext.Current.Response.Write(filereader)
            ''HttpContext.Current.Response.End()

            'HttpContext.Current.Response.Flush() ' Sends all currently buffered output To the client.
            'HttpContext.Current.Response.SuppressContent = True ' Gets Or sets a value indicating whether To send HTTP content To the client.
            ''HttpContext.Current.ApplicationInstance.CompleteRequest() ' Causes ASP.NET To bypass all events And filtering In the HTTP pipeline chain Of execution And directly execute the EndRequest Event.


            'If filereader = "" Then
            '    returnStatment(0) = "nologsfound"
            '    returnStatment(1) = "No logs found"
            'Else
            '    returnStatment(0) = "success"
            '    returnStatment(1) = filereader

            'End If
        Catch ex As Exception
            returnStatment(0) = "exception"
            returnStatment(1) = ex.Message
            Logger.catchFunc("", "AdvanceQuery", "ExportLogs", ex)
        End Try
        'Return returnStatment
    End Sub

    Private Shared Function GetPanelLocation() As String
        Using con As New SqlConnection(_clsDBAccess.DecryptedConnection)
            Using cmd As New SqlCommand("Select SettingValue from Settings where SettingName = 'LogLocation'", con)
                con.Open()
                Dim result As Object = cmd.ExecuteScalar()
                If result IsNot Nothing Then
                    Return result.ToString()
                End If
            End Using
        End Using
        Throw New Exception("LogLocation setting not found in database.")
    End Function

    Private Shared Function GetServiceLocation() As String
        Using con As New SqlConnection(_clsDBAccess.DecryptedConnection)
            Using cmd As New SqlCommand("Select SettingValue from Settings where SettingName = 'ServiceLogLocation'", con)
                con.Open()
                Dim result As Object = cmd.ExecuteScalar()
                If result IsNot Nothing Then
                    Return result.ToString()
                End If
            End Using
        End Using
        Throw New Exception("ServiceLogLocation setting not found in database.")
    End Function

    Private Shared Function GetWhatsAppLocation() As String
        Using con As New SqlConnection(_clsDBAccess.DecryptedConnection)
            Using cmd As New SqlCommand("Select SettingValue from Settings where SettingName = 'WhatsappServiceLogsPath'", con)
                con.Open()
                Dim result As Object = cmd.ExecuteScalar()
                If result IsNot Nothing Then
                    Return result.ToString()
                End If
            End Using
        End Using
        Throw New Exception("WhatsAppLogLocation setting not found in database.")
    End Function

    Private Shared Function GetCampaignLocation() As String
        Using con As New SqlConnection(_clsDBAccess.DecryptedConnection)
            Using cmd As New SqlCommand("Select SettingValue from Settings where SettingName = 'CampaignServiceLogsPath'", con)
                con.Open()
                Dim result As Object = cmd.ExecuteScalar()
                If result IsNot Nothing Then
                    Return result.ToString()
                End If
            End Using
        End Using
        Throw New Exception("CampaignLogLocation setting not found in database.")
    End Function


    Public Shared Function CopyFilesToFolder(ByVal DestinationPath As String, ByVal ToDate As String, ByVal AppName As String) As String

        Try
            Dim dt As New DataTable
            dt.Columns.Add("FileName")
            dt.Columns.Add("FilePath")
            Dim PanelLogSourcePath As String = GetPanelLocation()
            Dim SourcePath As String = GetServiceLocation()
            Dim WhatsAppSourcePath As String = GetWhatsAppLocation()
            Dim CampaignSourcePath As String = GetCampaignLocation()
            Dim LogsPath As String = "", searchPatt As String = "*"
            Dim debugDir = New DirectoryInfo(PanelLogSourcePath & "\Activity")

            If AppName.ToLower() = "panelactivity" Then
                LogsPath = DestinationPath & "\PanelActivity"
                debugDir = New DirectoryInfo(PanelLogSourcePath & "\Activity")
                searchPatt = "EMSPanel_Activity_" & Convert.ToDateTime(ToDate).ToString("ddMMyyyy") & "*"

            ElseIf AppName.ToLower() = "panelfifoactivity" Then
                LogsPath = DestinationPath & "\FifoActivity"
                debugDir = New DirectoryInfo(PanelLogSourcePath & "\FifoActivity")
                searchPatt = "EMSPanel_FiFoActivity_" & Convert.ToDateTime(ToDate).ToString("ddMMyyyy") & "*"

            ElseIf AppName.ToLower() = "panelerror" Then
                LogsPath = DestinationPath & "\PanelError"
                debugDir = New DirectoryInfo(PanelLogSourcePath & "\Error")
                searchPatt = "EMSPanel_Error_" & Convert.ToDateTime(ToDate).ToString("ddMMyyyy") & "*"

            ElseIf AppName.ToLower() = "retrieveservice" Then
                LogsPath = DestinationPath & "\RetrieveService"
                debugDir = New DirectoryInfo(SourcePath & "\RetrieveActivity")
                searchPatt = "EMSService_Retrieve_" & Convert.ToDateTime(ToDate).ToString("ddMMyyyy") & "*"

            ElseIf AppName.ToLower() = "processservice" Then
                LogsPath = DestinationPath & "\ProcessService"
                debugDir = New DirectoryInfo(SourcePath & "\ProcessActivity")
                searchPatt = "EMSService_Process_" & Convert.ToDateTime(ToDate).ToString("ddMMyyyy") & "*"

            ElseIf AppName.ToLower() = "checkuser" Then
                LogsPath = DestinationPath & "\CheckUser"
                debugDir = New DirectoryInfo(SourcePath & "\CheckUserActivity")
                searchPatt = "EMSService_CheckUser_" & Convert.ToDateTime(ToDate).ToString("ddMMyyyy") & "*"

            ElseIf AppName.ToLower() = "serviceerror" Then
                LogsPath = DestinationPath & "\ServiceError"
                debugDir = New DirectoryInfo(SourcePath & "\Error")
                searchPatt = "EMSService_Error_" & Convert.ToDateTime(ToDate).ToString("ddMMyyyy") & "*"

            ElseIf AppName.ToLower() = "escalationservice" Then
                LogsPath = DestinationPath & "\Escalation"
                debugDir = New DirectoryInfo(SourcePath & "\EscalationActivity")
                searchPatt = "EMSService_Escalation_" & Convert.ToDateTime(ToDate).ToString("ddMMyyyy") & "*"

            ElseIf AppName.ToLower() = "fetchedemails" Then
                LogsPath = DestinationPath & "\FetchedEmails"
                debugDir = New DirectoryInfo(SourcePath & "\FetchedEmails")
                searchPatt = "EMSService_Fetched_" & Convert.ToDateTime(ToDate).ToString("ddMMyyyy") & "*"

            ElseIf AppName.ToLower() = "lostandfound" Then
                LogsPath = DestinationPath & "\LostAndFound"
                debugDir = New DirectoryInfo(SourcePath & "\LostAndFound")
                searchPatt = "EMSService_Lost_" & Convert.ToDateTime(ToDate).ToString("ddMMyyyy") & "*"

            ElseIf AppName.ToLower() = "previousqueue" Then
                LogsPath = DestinationPath & "\PreviousQueue"
                debugDir = New DirectoryInfo(SourcePath & "\PreviousQueue")
                searchPatt = "EMSService_PrevQueue_" & Convert.ToDateTime(ToDate).ToString("ddMMyyyy") & "*"

            ElseIf AppName.ToLower() = "whatsappservicedebug" Then
                LogsPath = DestinationPath & "\WhatsAppDebug"
                debugDir = New DirectoryInfo(WhatsAppSourcePath)
                searchPatt = Convert.ToDateTime(ToDate).ToString("yyyyMMdd") & ".dbg"

            ElseIf AppName.ToLower() = "whatsappserviceerror" Then
                LogsPath = DestinationPath & "\WhatsAppError"
                debugDir = New DirectoryInfo(WhatsAppSourcePath)
                searchPatt = Convert.ToDateTime(ToDate).ToString("yyyyMMdd") & ".elg"

            ElseIf AppName.ToLower() = "campaignservicedebug" Then
                LogsPath = DestinationPath & "\CampaignDebug"
                debugDir = New DirectoryInfo(CampaignSourcePath & "\DebugLog")
                searchPatt = "EMSCampaign_Debug_" & Convert.ToDateTime(ToDate).ToString("ddMMyyyy") & "*"

            ElseIf AppName.ToLower() = "campaignserviceerror" Then
                LogsPath = DestinationPath & "\CampaignError" & "\Error"
                debugDir = New DirectoryInfo(CampaignSourcePath & "\Error")
                searchPatt = "EMSCampaign_Error_" & Convert.ToDateTime(ToDate).ToString("ddMMyyyy") & "*"

            End If


            Dim di As DirectoryInfo = New DirectoryInfo(SourcePath)

            If Not Directory.Exists(LogsPath) Then
                Directory.CreateDirectory(LogsPath)
            End If

            Dim fileReader As String = ""
            Dim counter As Integer = 0
            For Each file As FileInfo In debugDir.GetFiles(searchPatt)
                Dim fileName As String = file.Name.ToString()

                fileReader = WriteLogsFunc(file, LogsPath, fileName, AppName)

                counter += 1
            Next

            Return fileReader
        Catch ex As Exception
            Logger.catchFunc("", "AdvanceQuery", "CopyFilesToFolder", ex)
            Return "Exception: " & ex.Message
        End Try
    End Function

    Public Shared Function WriteLogsFunc(ByVal file As FileInfo, ByVal LogsPath As String, ByVal fileName As String, ByVal AppName As String) As String


        Dim fileReader As String = ""
        Dim destFile As String = System.IO.Path.Combine(LogsPath, fileName)
        file.CopyTo(destFile)
        Dim objReader As New StreamReader(destFile)
        Dim sLine As String = ""
        Dim arrText As New ArrayList()
        Do
            sLine = objReader.ReadLine()
            If Not sLine Is Nothing Then
                arrText.Add(sLine)
            End If
        Loop Until sLine Is Nothing
        objReader.Close()
        If AppName.ToLower() = "fetchedemails" Or AppName.ToLower() = "whatsappservice" Or AppName.ToLower() = "whatsappserviceerror" Then
            fileReader = String.Join(System.Environment.NewLine, arrText.ToArray())
        Else
            arrText.Reverse()
            fileReader = String.Join(System.Environment.NewLine, arrText.ToArray())
        End If
        Return fileReader
    End Function
    Protected Sub btnExportLogs_Click(sender As Object, e As EventArgs)
        Try
            Dim AppName = sltApplication.Value

            Dim ofDate = txtDate.Value
            Dim LogsPath As String = String.Empty
            Dim NewLogsFolder As String = HttpContext.Current.Server.MapPath("~/TempLogs/" & DateTime.Now.ToString("ddMMyyyyhhmmss"))
            If Directory.Exists(NewLogsFolder) = False Then
                Directory.CreateDirectory(NewLogsFolder)
            End If
            Dim dir As DirectoryInfo = New DirectoryInfo(HttpContext.Current.Server.MapPath("~/TempLogs/"))
            For Each path As DirectoryInfo In dir.GetDirectories
                path.Delete(True)
            Next

            Dim filereader As String = CopyFilesToFolder(NewLogsFolder, ofDate, AppName)
            Dim strFriendlyName As String = AppName & CDate(ofDate).ToString("dd-MM-yyyy") & ".txt"

            Dim Response As HttpResponse = HttpContext.Current.Response
            Response.Clear()
            'Response.ContentType = "application/octet-stream"
            Response.Charset = ""
            HttpContext.Current.Response.AppendHeader("Content-Length", filereader.Length.ToString())
            HttpContext.Current.Response.ContentType = "text/plain"
            HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=\" & DateTime.Now.ToString("dd-MM-yyyy") & ".txt")

            'Response.AddHeader("Content-Disposition", String.Format("attachment; filename=\" & strFriendlyName))
            Response.Flush()
            Response.Write(filereader)
            Response.End()
        Catch ex As Exception
            If Not ex.Message = "Thread was being aborted." Then
                Logger.catchFunc("", "AdvanceQuery", "Button1_Click", ex)
            End If
        End Try
    End Sub


End Class
