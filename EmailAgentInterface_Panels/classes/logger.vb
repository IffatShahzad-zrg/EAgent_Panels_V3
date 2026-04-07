Imports System.Data.SqlClient
Imports System.IO

'Public Class Logger
'    Shared LogsPath As String = ConfigurationManager.AppSettings("LogLocation")

'    Shared ActivityLogsPath As String = LogsPath & "\Activity"
'    Shared FifoActivityLogsPath As String = LogsPath & "\FifoActivity"
'    Shared ErrorLogsPath As String = LogsPath & "\Error"

'    Public Shared Sub logActivity(ByVal LoginId As String, ByVal ModuleName As String, ByVal ProcName As String, ByVal ActivityString As String)
'        Try
'            Dim IPAddress = HttpContext.Current.Request.ServerVariables("REMOTE_HOST")
'            Dim fs As New FileStream(ActivityLogsPath & "\" & "EMSPanel_Activity_" & Format(Date.Now.ToString("ddMMyyyy") & ".log"), FileMode.OpenOrCreate, FileAccess.Write)
'            Dim sw As New StreamWriter(fs)
'            sw.BaseStream.Seek(0, SeekOrigin.[End])
'            sw.WriteLine(Now.ToString("dd-MM-yyyy hh:mm:ss tt").PadRight(25) & IPAddress.PadRight(20) & LoginId.PadRight(20) & ModuleName.PadRight(20) & ProcName.PadRight(20) & ActivityString)
'            sw.Flush()
'            fs.Close()

'        Catch ex As Exception

'        End Try
'    End Sub
'    Public Shared Sub logFiFoActivity(ByVal IPAddress As String, ByVal LoginId As String, ByVal ActivityString As String)
'        Try
'            Dim fs As New FileStream(FifoActivityLogsPath & "\" & "EMSPanel_FiFoActivity_" & Format(Date.Now.ToString("ddMMyyyy") & ".log"), FileMode.OpenOrCreate, FileAccess.Write)
'            Dim sw As New StreamWriter(fs)
'            sw.BaseStream.Seek(0, SeekOrigin.[End])
'            sw.WriteLine(Now.ToString("dd-MM-yyyy hh:mm:ss tt").PadRight(25) & IPAddress.PadRight(20) & LoginId.PadRight(20) & ActivityString)
'            sw.Flush()
'            fs.Close()

'        Catch ex As Exception

'        End Try
'    End Sub

'    Public Shared Sub logException(ByVal LoginId As String, ByVal ModuleName As String, ByVal ProcName As String, ByVal ErrorString As String)
'        Try
'            Dim IPAddress = HttpContext.Current.Request.ServerVariables("REMOTE_HOST")
'            Dim fs As New FileStream(ErrorLogsPath & "\" & "EMSPanel_Error_" & Format(Date.Now.ToString("ddMMyyyy") & ".elg"), FileMode.OpenOrCreate, FileAccess.Write)
'            Dim sw As New StreamWriter(fs)
'            sw.BaseStream.Seek(0, SeekOrigin.[End])
'            sw.WriteLine(Now.ToString("dd-MM-yyyy hh:mm:ss tt").PadRight(25) & IPAddress.PadRight(20) & LoginId.PadRight(20) & ModuleName.PadRight(20) & ProcName.PadRight(20) & ErrorString)
'            sw.Flush()
'            fs.Close()
'        Catch ex As Exception

'        End Try
'    End Sub

'    Public Shared Sub Initialize()
'        Try
'            Directory.CreateDirectory(LogsPath)
'            Directory.CreateDirectory(ErrorLogsPath)
'            Directory.CreateDirectory(ActivityLogsPath)
'            Directory.CreateDirectory(FifoActivityLogsPath)
'        Catch ex As Exception

'        End Try

'    End Sub


'    Public Shared Sub catchFunc(ByVal loginname As String, ByVal ModuleName As String, ByVal ProcName As String, ByVal ex As Exception)

'        Dim errorText As String = ""
'        Dim Trace As New StackTrace(True)
'        Trace = New StackTrace(ex, True)
'        For i As Integer = 0 To Trace.FrameCount - 1
'            If Not Trace.GetFrame(i).GetFileLineNumber() = 0 Then
'                errorText += " ,Line Number: " + Trace.GetFrame(i).GetFileLineNumber().ToString()
'            End If
'        Next
'        Logger.logException(loginname, ModuleName, ProcName, "Err: " & ex.Message & errorText)
'    End Sub
'End Class


Public Class Logger

    Shared LogsPath As String
    Shared ActivityLogsPath As String
    Shared FifoActivityLogsPath As String
    Shared ErrorLogsPath As String
    Shared JsonLogsPath As String

    Shared EnableDebugLogging As Boolean = IIf(Val(ConfigurationManager.AppSettings("EnableDebugLogging")) = 1, True, False)

    Public Shared currentDay As String
    Public Shared previousDay As String

    Private Shared __connString As String

    Shared Sub New()
        Try
            Dim connString As String = ConfigurationManager.ConnectionStrings("eAgentConnection").ToString()
            Dim conEncrypt As New ClsEncryption
            __connString = conEncrypt.DecryptSQLPassword(connString)
        Catch ex As Exception
        End Try
    End Sub


    Private Shared Function GetLogLocation() As String
        Using con As New SqlConnection(__connString)
            Using cmd As New SqlCommand("SELECT SettingValue FROM Settings WHERE SettingName = 'LogLocation'", con)
                con.Open()
                Dim result As Object = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    Return result.ToString()
                End If
            End Using
        End Using
        Throw New Exception("LogLocation setting not found in database.")
    End Function

    Public Shared Sub Initialize()
        Try
            LogsPath = GetLogLocation()
            ActivityLogsPath = Path.Combine(LogsPath, "Activity")
            FifoActivityLogsPath = Path.Combine(LogsPath, "FifoActivity")
            ErrorLogsPath = Path.Combine(LogsPath, "Error")
            JsonLogsPath = Path.Combine(LogsPath, "Json")

            Directory.CreateDirectory(LogsPath)
            Directory.CreateDirectory(ActivityLogsPath)
            Directory.CreateDirectory(FifoActivityLogsPath)
            Directory.CreateDirectory(ErrorLogsPath)
            Directory.CreateDirectory(JsonLogsPath)
        Catch ex As Exception
        End Try
    End Sub

    Public Shared Sub logActivity(LoginId As String, ModuleName As String, ProcName As String, ActivityString As String)
        Try
            If EnableDebugLogging Then
                Dim IP = HttpContext.Current.Request.ServerVariables("REMOTE_HOST")
                Dim filePath = Path.Combine(ActivityLogsPath, "EMSPanel_Activity_" & Date.Now.ToString("ddMMyyyy") & ".log")

                Using fs As New FileStream(filePath, FileMode.Append, FileAccess.Write)
                    Using sw As New StreamWriter(fs)
                        sw.WriteLine($"{Now:dd-MM-yyyy hh:mm:ss tt} {IP} {LoginId} {ModuleName} {ProcName} {ActivityString}")
                    End Using
                End Using
            End If
        Catch ex As Exception
            Logger.catchFunc(LoginId, ModuleName, ProcName, ex)
        End Try
    End Sub

    Public Shared Sub logFiFoActivity(ByVal IPAddress As String, ByVal LoginId As String, ByVal ActivityString As String)
        Try
            Dim fs As New FileStream(FifoActivityLogsPath & "\" & "EMSPanel_FiFoActivity_" & Format(Date.Now.ToString("ddMMyyyy") & ".log"), FileMode.OpenOrCreate, FileAccess.Write)
            Dim sw As New StreamWriter(fs)
            sw.BaseStream.Seek(0, SeekOrigin.[End])
            sw.WriteLine(Now.ToString("dd-MM-yyyy hh:mm:ss tt").PadRight(25) & IPAddress.PadRight(20) & LoginId.PadRight(20) & ActivityString)
            sw.Flush()
            fs.Close()

        Catch ex As Exception

        End Try
    End Sub

    Public Shared Sub logJson(ModuleName As String, ProcName As String, ActivityString As String)
        Try
            If EnableDebugLogging Then
                currentDay = HttpContext.Current.Session("CurrentState")
                previousDay = HttpContext.Current.Session("PreviousState")
                Dim filePath = Path.Combine(JsonLogsPath, currentDay & ".jsn")

                If currentDay <> previousDay Then
                    File.WriteAllText(filePath, "")
                    HttpContext.Current.Session("PreviousState") = System.DateTime.Now.DayOfWeek.ToString()
                End If

                Using fs As New FileStream(filePath, FileMode.Append, FileAccess.Write)
                    Using sw As New StreamWriter(fs)
                        sw.WriteLine($"{Now:HH:mm:ss.fff} {ModuleName.PadRight(20)} {ProcName.PadRight(20)} {ActivityString}")
                    End Using
                End Using
            End If
        Catch ex As Exception
        End Try
    End Sub

    Public Shared Sub logException(ByVal LoginId As String, ByVal ModuleName As String, ByVal ProcName As String, ByVal ErrorString As String)
        Try
            Dim IP = HttpContext.Current.Request.ServerVariables("REMOTE_HOST")
            Dim fs As New FileStream(ErrorLogsPath & "\" & "EMSPanel_Error_" & Format(Date.Now.ToString("ddMMyyyy") & ".elg"), FileMode.OpenOrCreate, FileAccess.Write)
            Dim sw As New StreamWriter(fs)
            sw.BaseStream.Seek(0, SeekOrigin.[End])
            sw.WriteLine(Now.ToString("dd-MM-yyyy hh:mm:ss tt").PadRight(25) & IP.PadRight(20) & LoginId.PadRight(20) & ModuleName.PadRight(20) & ProcName.PadRight(20) & ErrorString)
            sw.Flush()
            fs.Close()
        Catch ex As Exception
        End Try
    End Sub

    Public Shared Sub catchFunc(ByVal loginname As String, ByVal ModuleName As String, ByVal ProcName As String, ByVal ex As Exception)

        Dim errorText As String = ""
        Dim Trace As New StackTrace(True)
        Trace = New StackTrace(ex, True)
        For i As Integer = 0 To Trace.FrameCount - 1
            If Not Trace.GetFrame(i).GetFileLineNumber() = 0 Then
                errorText += " ,Line Number: " + Trace.GetFrame(i).GetFileLineNumber().ToString()
            End If
        Next
        Logger.logException(loginname, ModuleName, ProcName, "Err: " & ex.Message & errorText)
    End Sub
End Class