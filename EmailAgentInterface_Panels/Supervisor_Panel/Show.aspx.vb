Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine

Public Class Show
    Inherits System.Web.UI.Page
    Dim objDatatable As DataTable

    Public Shared _DailyWorkcodeSession
    Public Shared _DailyEmailtrafficSession
    Public Shared _DailyCasestrafficSession
    Public Shared _DailyTeamActivitySession
    Public Shared _etdrSession
	Public Shared _assingcasesSession
    Public Shared _junkunjunkSession					  
     Public Shared _loginlogoutSession
    Public Shared _breaktrialSession
    Public Shared _hourlyTeamActivitySession
    Public Shared _consolidateSession

    Shared _clsDBAccess As New ClsDbAccess
    Protected Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        Dim objShowReport As New ClsReport()
        Dim whereClause As String = ""
        Dim crystalReport As New ReportDocument()
        Try
            If Not IsPostBack Then
                If Not IO.File.Exists(Server.MapPath("~/Report/" & Session("RptName") & ".rpt")) Then
                    Logger.logException(Session("LoginName").ToString, "Reporter", "Page_Load", "Err: " & Session("RptName") & ".rpt not found")
                    Page.ClientScript.RegisterStartupScript(Me.GetType(), "myScript", "ShowAlert('" & Session("RptName") & ".rpt not found""');", True)
                    Exit Sub
                End If
                Dim rptname = Server.MapPath("~/Report/" & Session("RptName") & ".rpt")
                crystalReport.Load(Server.MapPath("~/Report/" & Session("RptName") & ".rpt"))
                whereClause = Session("WhereClause")
                If Session("IsSP").ToString.ToLower = "true" Then
                    '''''Dim paramarr() As String = Session("WhereClause").ToString.Split(",")
                    '''''Dim arr() As String
                    '''''Dim dict As New Dictionary(Of String, Object)
                    '''''For index As Integer = 0 To paramarr.Length - 1
                    '''''    arr = paramarr(index).Split("|")
                    '''''    If arr(0).ToLower = "@condition" Then
                    '''''        dict.Add(arr(0), arr(1))
                    '''''    Else
                    '''''        dict.Add(arr(0), Session(arr(1)))
                    '''''    End If

                    '''''Next
                    '''''objDatatable = New DataTable
                    '''''objDatatable = objShowReport.Simple_Sp(Session("ViewName"), dict)
                Else
                    whereClause = whereClause.ToUpper.Replace("[DATEFROM]", Format(Date.Parse(Session("txtdate1")), "yyyy-MM-dd"))
                    whereClause = whereClause.ToUpper.Replace("[DATETO]", Format(Date.Parse(Session("txtdate")), "yyyy-MM-dd"))
                    'whereClause = whereClause & " AND [GroupName] = '" & Session("Group") & "'"
                    whereClause = whereClause.ToUpper.Replace("[NAME]", Session("Name"))
                    objDatatable = New DataTable
                    objDatatable = objShowReport.Simple(Session("ViewName"), whereClause)

                End If

                If Session("WithJSON").ToString.ToUpper = "TRUE" Then
                    ''For i As Integer = 0 To objDatatable.Rows.Count - 1
                    ''    JsonDT = New DataTable
                    ''    If objDatatable.Rows(i)("JsonData").ToString <> "" Then
                    ''        JsonDT = ConvertJSONtoDataTable(objDatatable.Rows(i)("JsonData").ToString)
                    ''        For a As Integer = 0 To JsonDT.Columns.Count - 1
                    ''            Try
                    ''                objDatatable.Columns.Add(JsonDT.Columns(a).ColumnName)
                    ''            Catch ex As Exception

                    ''            End Try
                    ''        Next

                    ''        For c As Integer = 0 To objDatatable.Columns.Count - 1
                    ''            For b As Integer = 0 To JsonDT.Columns.Count - 1
                    ''                If objDatatable.Columns(c).ColumnName = JsonDT.Columns(b).ColumnName Then
                    ''                    objDatatable.Rows(i)(objDatatable.Columns(c).ColumnName) = JsonDT.Rows(0)(JsonDT.Columns(b).ColumnName).ToString
                    ''                    objDatatable.AcceptChanges()
                    ''                End If
                    ''            Next
                    ''        Next
                    ''    End If

                    ''Next
                End If

                If Session("RptName").ToString.ToLower = "emailtrafficdailysummary" Then
                    Dim Dt As DataTable = DailyTraffic(Session("txtdate1"), Session("txtdate"))
                    'Logger.logActivity(Session("UserID").tostring,"Show", "InitDailyTraffic", Dt.Rows.Count.ToString)
                    Try
                        Dim Query As String = ""
                        Query = "TRUNCATE TABLE TEMPDailyTraffic"
                        Dim truncate As Integer = ExecQuery(Query)
                        Dim Insert As Integer = 0
                        For b As Integer = 0 To Dt.Rows.Count - 1
                            Try
                                Query = "INSERT INTO TEMPDailyTraffic (Date,TotalCreated,TotalReplied,TotalReadOnly,TotalPreviousQueue,TotalJunk,TotalNotJunkPrevious,TotalNotJunkToday,GroupId,GroupName,TotalForward) VALUES ('" & Dt.Rows(b)("Date").ToString & "','" & Dt.Rows(b)("TotalCreated").ToString & "','" & Dt.Rows(b)("TotalReplied").ToString & "','" & Dt.Rows(b)("TotalReadOnly").ToString & "','" & Dt.Rows(b)("totalpreviousqueue").ToString & "','" & Dt.Rows(b)("TotalJunk").ToString & "','" & Dt.Rows(b)("TotalNotJunkPrevious").ToString & "','" & Dt.Rows(b)("TotalNotJunkToday").ToString & "','" & Session("GroupId").ToString & "','" & Session("Group").ToString & "','" & Dt.Rows(b)("TotalForward").ToString & "')"
                                Insert = ExecQuery(Query)
                            Catch ex As Exception
                                Logger.catchFunc(Session("LoginName").ToString, "Show", "Init", ex)
                            End Try

                        Next

                    Catch ex As Exception
                        Logger.catchFunc(Session("LoginName").ToString, "Show", "Init", ex)
                    End Try
                    objDatatable = New DataTable
                    objDatatable = objShowReport.Simple(Session("ViewName"), whereClause)
                End If


                If Session("ViewName").ToString.ToLower = "tempdailytraffic_cases" Then
                    Dim Dt As DataTable = DailyTrafficCases(Session("txtdate1"), Session("txtdate"))
                    'Logger.logActivity(Session("UserID").tostring,"Show", "InitDailyTraffic", Dt.Rows.Count.ToString)
                    Try
                        Dim Query As String = ""
                        Query = "TRUNCATE TABLE TEMPDailyTraffic_Cases"
                        Dim truncate As Integer = ExecQuery(Query)
                        Dim Insert As Integer = 0
                        For b As Integer = 0 To Dt.Rows.Count - 1
                            Try
                                Query = "INSERT INTO TEMPDailyTraffic_Cases (Date,TotalCreated,TotalReplied,TotalReadOnly,TotalPreviousQueue,TotalJunk,TotalNotJunkPrevious,TotalNotJunkToday,GroupId,GroupName,TotalForward) VALUES ('" & Dt.Rows(b)("Date").ToString & "','" & Dt.Rows(b)("TotalCreated").ToString & "','" & Dt.Rows(b)("TotalReplied").ToString & "','" & Dt.Rows(b)("TotalReadOnly").ToString & "','" & Dt.Rows(b)("totalpreviousqueue").ToString & "','" & Dt.Rows(b)("TotalJunk").ToString & "','" & Dt.Rows(b)("TotalNotJunkPrevious").ToString & "','" & Dt.Rows(b)("TotalNotJunkToday").ToString & "','" & Session("GroupId").ToString & "','" & Session("Group").ToString & "','" & Dt.Rows(b)("TotalForward").ToString & "')"
                                Insert = ExecQuery(Query)
                            Catch ex As Exception
                                Logger.catchFunc(Session("LoginName").ToString, "Show", "Init", ex)
                            End Try

                        Next

                    Catch ex As Exception
                        Logger.catchFunc(Session("LoginName").ToString, "Show", "Init", ex)
                    End Try
                    objDatatable = New DataTable
                    objDatatable = objShowReport.Simple(Session("ViewName"), whereClause)
                End If
OnlyCaseID:

                If objDatatable.Rows.Count = 0 Then
                    Page.ClientScript.RegisterStartupScript(Me.GetType(), "myScript", "ShowAlert('No record found');", True)
                    Exit Sub
                End If

                crystalReport.SetDataSource(objDatatable)
                If Request.QueryString("CaseID") Is Nothing Then
                    crystalReport.DataDefinition.FormulaFields("Criteria").Text = """From  " & Format(Date.Parse(Session("txtDate1")), "dd-MM-yyyy") & " to " & Format(Date.Parse(Session("txtDate")), "dd-MM-yyyy") & """"

                End If

                CrystalReportViewer1.ReportSource = crystalReport
                ''Session(Request.QueryString("RptName").ToString) = crystalReport
                If Session("RptName").ToString.ToLower = "emailtrafficdailysummary" Then
                    _DailyEmailtrafficSession = crystalReport
                ElseIf Session("RptName").ToString.ToLower = "emailtrafficdailysummary1" Then
                    _DailyCasestrafficSession = crystalReport
                ElseIf Session("RptName").ToString.ToLower = "dailyworkcode" Then
                    _DailyWorkcodeSession = crystalReport
                ElseIf Session("RptName").ToString.ToLower = "teamactivity" Then
                    _DailyTeamActivitySession = crystalReport
                ElseIf Session("RptName").ToString.ToLower = "etdr" Then
                    _etdrSession = crystalReport
                ElseIf Session("RptName").ToString.ToLower = "assingcases" Then
                    _assingcasesSession = crystalReport
                ElseIf Session("RptName").ToString.ToLower = "junkunjunk" Then
                    _junkunjunkSession = crystalReport
                ElseIf Session("RptName").ToString.ToLower = "loginlogout" Then
                    _loginlogoutSession = crystalReport
                ElseIf Session("RptName").ToString.ToLower = "breaktrial" Then
                    _breaktrialSession = crystalReport
                ElseIf Session("RptName").ToString.ToLower = "hourlyteamactivity" Then
                    _hourlyTeamActivitySession = crystalReport
                ElseIf Session("RptName").ToString.ToLower = "consolidate" Then
                    _consolidateSession = crystalReport
                End If
            Else
                If Session("RptName").ToString.ToLower = "emailtrafficdailysummary" Then
                    '_DailyEmailtrafficSession = crystalReport
                    CrystalReportViewer1.ReportSource = _DailyEmailtrafficSession
                ElseIf Session("RptName").ToString.ToLower = "emailtrafficdailysummary1" Then
                    CrystalReportViewer1.ReportSource = _DailyCasestrafficSession
                ElseIf Session("RptName").ToString.ToLower = "dailyworkcode" Then
                    CrystalReportViewer1.ReportSource = _DailyWorkcodeSession
                ElseIf Session("RptName").ToString.ToLower = "teamactivity" Then
                    CrystalReportViewer1.ReportSource = _DailyTeamActivitySession
                ElseIf Session("RptName").ToString.ToLower = "etdr" Then
                    CrystalReportViewer1.ReportSource = _etdrSession
                ElseIf Session("RptName").ToString.ToLower = "assingcases" Then
                    CrystalReportViewer1.ReportSource = _assingcasesSession
                ElseIf Session("RptName").ToString.ToLower = "junkunjunk" Then
                    CrystalReportViewer1.ReportSource = _junkunjunkSession
                ElseIf Session("RptName").ToString.ToLower = "loginlogout" Then
                    'TransferIntoTemporaryTable()
                    'PostingIntoTemporaryTable()
                    CrystalReportViewer1.ReportSource = _loginlogoutSession
                ElseIf Session("RptName").ToString.ToLower = "breaktrial" Then
                    CrystalReportViewer1.ReportSource = _breaktrialSession
                ElseIf Session("RptName").ToString.ToLower = "hourlyteamactivity" Then
                    CrystalReportViewer1.ReportSource = _hourlyTeamActivitySession
                ElseIf Session("RptName").ToString.ToLower = "consolidate" Then
                    CrystalReportViewer1.ReportSource = _consolidateSession
                End If
                ''CrystalReportViewer1.ReportSource = Session(Request.QueryString("RptName").ToString)
            End If
        Catch ex As Exception
            Logger.catchFunc("", "Show", "Init", ex)
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "myScript", "ShowAlert('" & ex.InnerException.Message & "');", True)
        End Try
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub
    Private Function GetData(query As String) As DataTable
        Dim dt As New DataTable()

        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            Using cmd As New SqlCommand(query)
                Using sda As New SqlDataAdapter()
                    cmd.CommandType = CommandType.Text
                    cmd.Connection = sqlCon
                    sda.SelectCommand = cmd
                    sda.Fill(dt)
                End Using
            End Using
            Return dt
        End Using
    End Function
    Private Function ExecQuery(query As String) As Integer
        Dim Exec As Integer = 0

        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            Using cmd As New SqlCommand(query)

                cmd.CommandType = CommandType.Text
                cmd.Connection = sqlCon
                cmd.Connection.Open()
                Exec = CInt(cmd.ExecuteNonQuery())
                cmd.Connection.Close()
            End Using
        End Using
        Return Exec

    End Function


    Private Function DailyTraffic(ByVal sDateFrom As String, ByVal sDateTo As String) As DataTable
        Dim CreatedDT As New DataTable
        Dim RepliedDT As New DataTable
        Dim RepliedOnlyDT As New DataTable
        Dim ReadOnlyDT As New DataTable
        Dim ForwardOnlyDT As New DataTable
        Dim JunkOnlyDT As New DataTable
        Dim NotJunkPreviousOnlyDT As New DataTable
        Dim NotJunkTodayOnlyDT As New DataTable
        Dim PreviousQueueDT As New DataTable
        Dim CaseDt As New DataTable
        Dim _SQL As StringBuilder
        Try
            'PendindDate = CDate(sDateFrom)
            'PendindDate = PendindDate.AddDays(-1)
            _SQL = New StringBuilder
            _SQL.Append("SELECT  TOP (DATEDIFF(DAY, '" & sDateFrom & "', '" & sDateTo & "  23:59:59') + 1)
           date = DATEADD(DAY, ROW_NUMBER() OVER(ORDER BY a.object_id) - 1, '" & sDateFrom & "'), 0 AS 'totalcreated' , 0 AS 'totalreplied',0 AS 'totalreadonly',0 AS 'totalforward', 0 AS 'totalpreviousqueue' ,0 AS 'totaljunk',0 AS 'totalnotjunkprevious',0 AS 'totalnotjunktoday' FROM    sys.all_objects a 
CROSS JOIN sys.all_objects b;")
            CaseDt = GetData(_SQL.ToString)
            If CaseDt.Rows.Count > 0 Then

                Try
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        Using cmd As New SqlCommand("TempDailyTrafficCreated")
                            Using sda As New SqlDataAdapter()
                                cmd.Connection = sqlCon
                                sda.SelectCommand = cmd
                                sda.SelectCommand.Parameters.AddWithValue("@sDateFrom", sDateFrom)
                                sda.SelectCommand.Parameters.AddWithValue("@sDateTo", sDateTo & " 23:59:59")
                                sda.SelectCommand.Parameters.AddWithValue("@GroupId", Session("GroupId"))
                                cmd.CommandType = CommandType.StoredProcedure
                                sda.Fill(CreatedDT)
                            End Using
                        End Using
                    End Using
                    '                    _SQL = New StringBuilder
                    '                    _SQL.Append("Select count(Convert(DateTime, Convert(Date, e.CreatedDate, 105), 121)) As totalcreated,CONVERT(datetime, CONVERT(Date, e.CreatedDate, 105), 121) as [createddate]
                    'From dbo.Email_Transactions e inner join dbo.Case_Master c on e.caseid = c.caseid")

                    '                    _SQL.Append(" WHERE Direction = 'IN' and c.groupid = '" & Session("GroupId") & "' and e.createddate BETWEEN '" & sDateFrom & "' AND '" & sDateTo & "  23:59:59'")
                    '                    _SQL.Append(" Group by CONVERT(datetime, Convert(Date, e.CreatedDate, 105), 121)")
                    '                    CreatedDT = GetData(_SQL.ToString)
                Catch ex As Exception
                    Logger.catchFunc(Session("LoginName").ToString, "Show", "DailyTraffic", ex)
                End Try

                Try
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        Using cmd As New SqlCommand("TempDailyTrafficReplied")
                            Using sda As New SqlDataAdapter()
                                cmd.Connection = sqlCon
                                sda.SelectCommand = cmd
                                sda.SelectCommand.Parameters.AddWithValue("@sDateFrom", sDateFrom)
                                sda.SelectCommand.Parameters.AddWithValue("@sDateTo", sDateTo & " 23:59:59")
                                sda.SelectCommand.Parameters.AddWithValue("@GroupId", Session("GroupId"))
                                cmd.CommandType = CommandType.StoredProcedure
                                sda.Fill(RepliedOnlyDT)
                            End Using
                        End Using
                    End Using
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        Using cmd As New SqlCommand("TempDailyTrafficReadOnly")
                            Using sda As New SqlDataAdapter()
                                cmd.Connection = sqlCon
                                sda.SelectCommand = cmd
                                sda.SelectCommand.Parameters.AddWithValue("@sDateFrom", sDateFrom)
                                sda.SelectCommand.Parameters.AddWithValue("@sDateTo", sDateTo & " 23:59:59")
                                sda.SelectCommand.Parameters.AddWithValue("@GroupId", Session("GroupId"))
                                cmd.CommandType = CommandType.StoredProcedure
                                sda.Fill(ReadOnlyDT)
                            End Using
                        End Using
                    End Using

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        Using cmd As New SqlCommand("TempDailyTrafficForward")
                            Using sda As New SqlDataAdapter()
                                cmd.Connection = sqlCon
                                sda.SelectCommand = cmd
                                sda.SelectCommand.Parameters.AddWithValue("@sDateFrom", sDateFrom)
                                sda.SelectCommand.Parameters.AddWithValue("@sDateTo", sDateTo & " 23:59:59")
                                sda.SelectCommand.Parameters.AddWithValue("@GroupId", Session("GroupId"))
                                cmd.CommandType = CommandType.StoredProcedure
                                sda.Fill(ForwardOnlyDT)
                            End Using
                        End Using
                    End Using

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        Using cmd As New SqlCommand("TempDailyTrafficJunk")
                            Using sda As New SqlDataAdapter()
                                cmd.Connection = sqlCon
                                sda.SelectCommand = cmd
                                sda.SelectCommand.Parameters.AddWithValue("@sDateFrom", sDateFrom)
                                sda.SelectCommand.Parameters.AddWithValue("@sDateTo", sDateTo & " 23:59:59")
                                sda.SelectCommand.Parameters.AddWithValue("@GroupId", Session("GroupId"))
                                cmd.CommandType = CommandType.StoredProcedure
                                sda.Fill(JunkOnlyDT)
                            End Using
                        End Using
                    End Using
                    Dim IsReadTodaysUnjunkTrafficReport = ""
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("select Settingvalue from settings where settingname = @settname", sqlCon)
                            com.Parameters.AddWithValue("@settname", "ReadTodaysUnjunkTrafficReport")
                            IsReadTodaysUnjunkTrafficReport = com.ExecuteScalar()
                        End Using
                        sqlCon.Close()
                    End Using
                    Dim spName = ""
                    If IsReadTodaysUnjunkTrafficReport.ToLower() = "true" Then
                        spName = "TempDailyTrafficNotJunk"
                    Else
                        spName = "TempDailyTrafficNotJunkPrevious"
                    End If
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        Using cmd As New SqlCommand(spName)
                            Using sda As New SqlDataAdapter()
                                cmd.Connection = sqlCon
                                sda.SelectCommand = cmd
                                sda.SelectCommand.Parameters.AddWithValue("@sDateFrom", sDateFrom)
                                sda.SelectCommand.Parameters.AddWithValue("@sDateTo", sDateTo & " 23:59:59")
                                sda.SelectCommand.Parameters.AddWithValue("@GroupId", Session("GroupId"))
                                cmd.CommandType = CommandType.StoredProcedure
                                sda.Fill(NotJunkPreviousOnlyDT)
                            End Using
                        End Using
                    End Using

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        Using cmd As New SqlCommand("TempDailyTrafficNotJunkToday")
                            Using sda As New SqlDataAdapter()
                                cmd.Connection = sqlCon
                                sda.SelectCommand = cmd
                                sda.SelectCommand.Parameters.AddWithValue("@sDateFrom", sDateFrom)
                                sda.SelectCommand.Parameters.AddWithValue("@sDateTo", sDateTo & " 23:59:59")
                                sda.SelectCommand.Parameters.AddWithValue("@GroupId", Session("GroupId"))
                                cmd.CommandType = CommandType.StoredProcedure
                                sda.Fill(NotJunkTodayOnlyDT)
                            End Using
                        End Using
                    End Using
                Catch ex As Exception
                    Logger.catchFunc(Session("LoginName").ToString, "Show", "DailyTraffic", ex)
                End Try

                Try
                    For r As Integer = 0 To CaseDt.Rows.Count - 1
                        Dim tempDt As New DataTable

                        Dim dateF = CaseDt.Rows(r)("Date").ToString()
                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                            Using cmd As New SqlCommand("TempDailyTrafficPreviousQueue")
                                Using sda As New SqlDataAdapter()
                                    cmd.Connection = sqlCon
                                    sda.SelectCommand = cmd
                                    sda.SelectCommand.Parameters.AddWithValue("@dateF", dateF)
                                    sda.SelectCommand.Parameters.AddWithValue("@GroupId", Session("GroupId"))
                                    cmd.CommandType = CommandType.StoredProcedure
                                    sda.Fill(tempDt)
                                End Using
                            End Using
                        End Using

                        '_SQL = New StringBuilder
                        '_SQL.Append("Select Previousqueuecount As 'Previousqueue',CONVERT(datetime, '" & dateF & "') as previousqueuedate")
                        '_SQL.Append(" from PreviousQueueData")
                        '_SQL.Append(" where groupid = '" & Session("GroupId") & "' and Convert(Date, [Date])  = Convert(Date, '" & dateF & "')")
                        'tempDt = GetData(_SQL.ToString)
                        PreviousQueueDT.Merge(tempDt)

                    Next

                    'PreviousQueueDT = GetData(_SQL.ToString)
                Catch ex As Exception
                    Logger.catchFunc(Session("LoginName").ToString, "Show", "DailyTraffic", ex)
                End Try

                For r As Integer = 0 To CaseDt.Rows.Count - 1
                    For c As Integer = 0 To CreatedDT.Rows.Count - 1
                        If CaseDt.Rows(r)("date").ToString.Replace(" ", "").ToLower = CreatedDT.Rows(c)("createddate").ToString.Replace(" ", "").ToLower Then
                            CaseDt.Rows(r)("totalcreated") = CreatedDT.Rows(c)("totalcreated")
                            CaseDt.AcceptChanges()
                        End If
                    Next
                Next
                For r As Integer = 0 To CaseDt.Rows.Count - 1
                    For i As Integer = 0 To RepliedOnlyDT.Rows.Count - 1
                        If CaseDt.Rows(r)("date").ToString.Replace(" ", "").ToLower = RepliedOnlyDT.Rows(i)("replieddate").ToString.Replace(" ", "").ToLower Then
                            CaseDt.Rows(r)("totalreplied") = RepliedOnlyDT.Rows(i)("totalreplied")
                            CaseDt.AcceptChanges()
                        End If
                    Next
                Next
                For r As Integer = 0 To CaseDt.Rows.Count - 1
                    For i As Integer = 0 To ReadOnlyDT.Rows.Count - 1
                        If CaseDt.Rows(r)("date").ToString.Replace(" ", "").ToLower = ReadOnlyDT.Rows(i)("replieddate").ToString.Replace(" ", "").ToLower Then
                            'CaseDt.Rows(r)("totalreadonly") = CaseDt.Rows(r)("totalreplied") + ReadOnlyDT.Rows(i)("totalreplied")
                            CaseDt.Rows(r)("totalreadonly") = ReadOnlyDT.Rows(i)("totalreplied")
                            CaseDt.AcceptChanges()
                        End If
                    Next
                Next
                For r As Integer = 0 To CaseDt.Rows.Count - 1
                    For i As Integer = 0 To ForwardOnlyDT.Rows.Count - 1
                        If CaseDt.Rows(r)("date").ToString.Replace(" ", "").ToLower = ForwardOnlyDT.Rows(i)("replieddate").ToString.Replace(" ", "").ToLower Then
                            CaseDt.Rows(r)("totalforward") = ForwardOnlyDT.Rows(i)("totalreplied")
                            CaseDt.AcceptChanges()
                        End If
                    Next
                Next
                For r As Integer = 0 To CaseDt.Rows.Count - 1
                    For i As Integer = 0 To JunkOnlyDT.Rows.Count - 1
                        If CaseDt.Rows(r)("date").ToString.Replace(" ", "").ToLower = JunkOnlyDT.Rows(i)("junkdate").ToString.Replace(" ", "").ToLower Then
                            CaseDt.Rows(r)("totaljunk") = JunkOnlyDT.Rows(i)("totaljunk")
                            CaseDt.AcceptChanges()
                        End If
                    Next
                Next
                For r As Integer = 0 To CaseDt.Rows.Count - 1
                    For i As Integer = 0 To NotJunkPreviousOnlyDT.Rows.Count - 1
                        If CaseDt.Rows(r)("date").ToString.Replace(" ", "").ToLower = NotJunkPreviousOnlyDT.Rows(i)("notjunkdate").ToString.Replace(" ", "").ToLower Then
                            CaseDt.Rows(r)("totalnotjunkprevious") = NotJunkPreviousOnlyDT.Rows(i)("totalnotjunk")
                            CaseDt.AcceptChanges()
                        End If
                    Next
                Next
                For r As Integer = 0 To CaseDt.Rows.Count - 1
                    For i As Integer = 0 To NotJunkTodayOnlyDT.Rows.Count - 1
                        If CaseDt.Rows(r)("date").ToString.Replace(" ", "").ToLower = NotJunkTodayOnlyDT.Rows(i)("notjunkdate").ToString.Replace(" ", "").ToLower Then
                            CaseDt.Rows(r)("totalnotjunktoday") = NotJunkTodayOnlyDT.Rows(i)("totalnotjunk")
                            CaseDt.AcceptChanges()
                        End If
                    Next
                Next
                For r As Integer = 0 To CaseDt.Rows.Count - 1
                    For i As Integer = 0 To PreviousQueueDT.Rows.Count - 1
                        If CaseDt.Rows(r)("date").ToString.Replace(" ", "").ToLower = PreviousQueueDT.Rows(i)("previousqueuedate").ToString.Replace(" ", "").ToLower Then
                            CaseDt.Rows(r)("totalpreviousqueue") = PreviousQueueDT.Rows(i)("Previousqueue")
                            CaseDt.AcceptChanges()
                        End If
                    Next
                Next

            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "Show", "DailyTraffic", ex)
        End Try
        Return CaseDt
    End Function

    Private Function DailyTrafficCases(ByVal sDateFrom As String, ByVal sDateTo As String) As DataTable
        Dim CreatedDT As New DataTable
        Dim RepliedDT As New DataTable
        Dim RepliedOnlyDT As New DataTable
        Dim ReadOnlyDT As New DataTable
        Dim ForwardOnlyDT As New DataTable
        Dim JunkOnlyDT As New DataTable
        Dim NotJunkPreviousOnlyDT As New DataTable
        Dim NotJunkTodayOnlyDT As New DataTable
        Dim PreviousQueueDT As New DataTable
        Dim CaseDt As New DataTable
        Dim _SQL As StringBuilder
        Try
            _SQL = New StringBuilder
            _SQL.Append("SELECT  TOP (DATEDIFF(DAY, '" & sDateFrom & "', '" & sDateTo & "  23:59:59') + 1)
           date = DATEADD(DAY, ROW_NUMBER() OVER(ORDER BY a.object_id) - 1, '" & sDateFrom & "'), 0 AS 'totalcreated' , 0 AS 'totalreplied',0 AS 'totalreadonly',0 AS 'totalforward', 0 AS 'totalpreviousqueue' ,0 AS 'totaljunk',0 AS 'totalnotjunkprevious',0 AS 'totalnotjunktoday' FROM    sys.all_objects a 
CROSS JOIN sys.all_objects b;")
            CaseDt = GetData(_SQL.ToString)
            If CaseDt.Rows.Count > 0 Then

                Try
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        Using cmd As New SqlCommand("TempDailyTrafficCreated_Cases")
                            Using sda As New SqlDataAdapter()
                                cmd.Connection = sqlCon
                                sda.SelectCommand = cmd
                                sda.SelectCommand.Parameters.AddWithValue("@sDateFrom", sDateFrom)
                                sda.SelectCommand.Parameters.AddWithValue("@sDateTo", sDateTo & " 23:59:59")
                                sda.SelectCommand.Parameters.AddWithValue("@GroupId", Session("GroupId"))
                                cmd.CommandType = CommandType.StoredProcedure
                                sda.Fill(CreatedDT)
                            End Using
                        End Using
                    End Using
                Catch ex As Exception
                    Logger.catchFunc(Session("LoginName").ToString, "Show", "DailyTrafficCases", ex)
                End Try

                Try
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        Using cmd As New SqlCommand("TempDailyTrafficReplied_Cases")
                            Using sda As New SqlDataAdapter()
                                cmd.Connection = sqlCon
                                sda.SelectCommand = cmd
                                sda.SelectCommand.Parameters.AddWithValue("@sDateFrom", sDateFrom)
                                sda.SelectCommand.Parameters.AddWithValue("@sDateTo", sDateTo & " 23:59:59")
                                sda.SelectCommand.Parameters.AddWithValue("@GroupId", Session("GroupId"))
                                cmd.CommandType = CommandType.StoredProcedure
                                sda.Fill(RepliedOnlyDT)
                            End Using
                        End Using
                    End Using
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        Using cmd As New SqlCommand("TempDailyTrafficReadOnly")
                            Using sda As New SqlDataAdapter()
                                cmd.Connection = sqlCon
                                sda.SelectCommand = cmd
                                sda.SelectCommand.Parameters.AddWithValue("@sDateFrom", sDateFrom)
                                sda.SelectCommand.Parameters.AddWithValue("@sDateTo", sDateTo & " 23:59:59")
                                sda.SelectCommand.Parameters.AddWithValue("@GroupId", Session("GroupId"))
                                cmd.CommandType = CommandType.StoredProcedure
                                sda.Fill(ReadOnlyDT)
                            End Using
                        End Using
                    End Using

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        Using cmd As New SqlCommand("TempDailyTrafficForward_Cases")
                            Using sda As New SqlDataAdapter()
                                cmd.Connection = sqlCon
                                sda.SelectCommand = cmd
                                sda.SelectCommand.Parameters.AddWithValue("@sDateFrom", sDateFrom)
                                sda.SelectCommand.Parameters.AddWithValue("@sDateTo", sDateTo & " 23:59:59")
                                sda.SelectCommand.Parameters.AddWithValue("@GroupId", Session("GroupId"))
                                cmd.CommandType = CommandType.StoredProcedure
                                sda.Fill(ForwardOnlyDT)
                            End Using
                        End Using
                    End Using

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        Using cmd As New SqlCommand("TempDailyTrafficJunk_Cases")
                            Using sda As New SqlDataAdapter()
                                cmd.Connection = sqlCon
                                sda.SelectCommand = cmd
                                sda.SelectCommand.Parameters.AddWithValue("@sDateFrom", sDateFrom)
                                sda.SelectCommand.Parameters.AddWithValue("@sDateTo", sDateTo & " 23:59:59")
                                sda.SelectCommand.Parameters.AddWithValue("@GroupId", Session("GroupId"))
                                cmd.CommandType = CommandType.StoredProcedure
                                sda.Fill(JunkOnlyDT)
                            End Using
                        End Using
                    End Using
                    Dim IsReadTodaysUnjunkTrafficReport = ""
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("select Settingvalue from settings where settingname = @settname", sqlCon)
                            com.Parameters.AddWithValue("@settname", "ReadTodaysUnjunkTrafficReport")
                            IsReadTodaysUnjunkTrafficReport = com.ExecuteScalar()
                        End Using
                        sqlCon.Close()
                    End Using
                    Dim spName = ""
                    If IsReadTodaysUnjunkTrafficReport.ToLower() = "true" Then
                        spName = "TempDailyTrafficNotJunk_Cases"
                    Else
                        spName = "TempDailyTrafficNotJunkPrevious_Cases"
                    End If
                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        Using cmd As New SqlCommand(spName)
                            Using sda As New SqlDataAdapter()
                                cmd.Connection = sqlCon
                                sda.SelectCommand = cmd
                                sda.SelectCommand.Parameters.AddWithValue("@sDateFrom", sDateFrom)
                                sda.SelectCommand.Parameters.AddWithValue("@sDateTo", sDateTo & " 23:59:59")
                                sda.SelectCommand.Parameters.AddWithValue("@GroupId", Session("GroupId"))
                                cmd.CommandType = CommandType.StoredProcedure
                                sda.Fill(NotJunkPreviousOnlyDT)
                            End Using
                        End Using
                    End Using

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        Using cmd As New SqlCommand("TempDailyTrafficNotJunkToday_Cases")
                            Using sda As New SqlDataAdapter()
                                cmd.Connection = sqlCon
                                sda.SelectCommand = cmd
                                sda.SelectCommand.Parameters.AddWithValue("@sDateFrom", sDateFrom)
                                sda.SelectCommand.Parameters.AddWithValue("@sDateTo", sDateTo & " 23:59:59")
                                sda.SelectCommand.Parameters.AddWithValue("@GroupId", Session("GroupId"))
                                cmd.CommandType = CommandType.StoredProcedure
                                sda.Fill(NotJunkTodayOnlyDT)
                            End Using
                        End Using
                    End Using
                Catch ex As Exception
                    Logger.catchFunc(Session("LoginName").ToString, "Show", "DailyTrafficCases", ex)
                End Try

                Try
                    For r As Integer = 0 To CaseDt.Rows.Count - 1
                        Dim tempDt As New DataTable

                        Dim dateF = CaseDt.Rows(r)("Date").ToString()
                        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                            Using cmd As New SqlCommand("TempDailyTrafficPreviousQueue_Cases")
                                Using sda As New SqlDataAdapter()
                                    cmd.Connection = sqlCon
                                    sda.SelectCommand = cmd
                                    sda.SelectCommand.Parameters.AddWithValue("@dateF", dateF)
                                    sda.SelectCommand.Parameters.AddWithValue("@GroupId", Session("GroupId"))
                                    cmd.CommandType = CommandType.StoredProcedure
                                    sda.Fill(tempDt)
                                End Using
                            End Using
                        End Using
                        PreviousQueueDT.Merge(tempDt)

                    Next

                Catch ex As Exception
                    Logger.catchFunc(Session("LoginName").ToString, "Show", "DailyTrafficCases", ex)
                End Try

                For r As Integer = 0 To CaseDt.Rows.Count - 1
                    For c As Integer = 0 To CreatedDT.Rows.Count - 1
                        If CaseDt.Rows(r)("date").ToString.Replace(" ", "").ToLower = CreatedDT.Rows(c)("createddate").ToString.Replace(" ", "").ToLower Then
                            CaseDt.Rows(r)("totalcreated") = CreatedDT.Rows(c)("totalcreated")
                            CaseDt.AcceptChanges()
                        End If
                    Next
                Next
                For r As Integer = 0 To CaseDt.Rows.Count - 1
                    For i As Integer = 0 To RepliedOnlyDT.Rows.Count - 1
                        If CaseDt.Rows(r)("date").ToString.Replace(" ", "").ToLower = RepliedOnlyDT.Rows(i)("replieddate").ToString.Replace(" ", "").ToLower Then
                            CaseDt.Rows(r)("totalreplied") = RepliedOnlyDT.Rows(i)("totalreplied")
                            CaseDt.AcceptChanges()
                        End If
                    Next
                Next
                For r As Integer = 0 To CaseDt.Rows.Count - 1
                    For i As Integer = 0 To ReadOnlyDT.Rows.Count - 1
                        If CaseDt.Rows(r)("date").ToString.Replace(" ", "").ToLower = ReadOnlyDT.Rows(i)("replieddate").ToString.Replace(" ", "").ToLower Then
                            'CaseDt.Rows(r)("totalreadonly") = CaseDt.Rows(r)("totalreplied") + ReadOnlyDT.Rows(i)("totalreplied")
                            CaseDt.Rows(r)("totalreadonly") = ReadOnlyDT.Rows(i)("totalreplied")
                            CaseDt.AcceptChanges()
                        End If
                    Next
                Next
                For r As Integer = 0 To CaseDt.Rows.Count - 1
                    For i As Integer = 0 To ForwardOnlyDT.Rows.Count - 1
                        If CaseDt.Rows(r)("date").ToString.Replace(" ", "").ToLower = ForwardOnlyDT.Rows(i)("replieddate").ToString.Replace(" ", "").ToLower Then
                            CaseDt.Rows(r)("totalforward") = ForwardOnlyDT.Rows(i)("totalreplied")
                            CaseDt.AcceptChanges()
                        End If
                    Next
                Next
                For r As Integer = 0 To CaseDt.Rows.Count - 1
                    For i As Integer = 0 To JunkOnlyDT.Rows.Count - 1
                        If CaseDt.Rows(r)("date").ToString.Replace(" ", "").ToLower = JunkOnlyDT.Rows(i)("junkdate").ToString.Replace(" ", "").ToLower Then
                            CaseDt.Rows(r)("totaljunk") = JunkOnlyDT.Rows(i)("totaljunk")
                            CaseDt.AcceptChanges()
                        End If
                    Next
                Next
                For r As Integer = 0 To CaseDt.Rows.Count - 1
                    For i As Integer = 0 To NotJunkPreviousOnlyDT.Rows.Count - 1
                        If CaseDt.Rows(r)("date").ToString.Replace(" ", "").ToLower = NotJunkPreviousOnlyDT.Rows(i)("notjunkdate").ToString.Replace(" ", "").ToLower Then
                            CaseDt.Rows(r)("totalnotjunkprevious") = NotJunkPreviousOnlyDT.Rows(i)("totalnotjunk")
                            CaseDt.AcceptChanges()
                        End If
                    Next
                Next
                For r As Integer = 0 To CaseDt.Rows.Count - 1
                    For i As Integer = 0 To NotJunkTodayOnlyDT.Rows.Count - 1
                        If CaseDt.Rows(r)("date").ToString.Replace(" ", "").ToLower = NotJunkTodayOnlyDT.Rows(i)("notjunkdate").ToString.Replace(" ", "").ToLower Then
                            CaseDt.Rows(r)("totalnotjunktoday") = NotJunkTodayOnlyDT.Rows(i)("totalnotjunk")
                            CaseDt.AcceptChanges()
                        End If
                    Next
                Next
                For r As Integer = 0 To CaseDt.Rows.Count - 1
                    For i As Integer = 0 To PreviousQueueDT.Rows.Count - 1
                        If CaseDt.Rows(r)("date").ToString.Replace(" ", "").ToLower = PreviousQueueDT.Rows(i)("previousqueuedate").ToString.Replace(" ", "").ToLower Then
                            CaseDt.Rows(r)("totalpreviousqueue") = PreviousQueueDT.Rows(i)("Previousqueue")
                            CaseDt.AcceptChanges()
                        End If
                    Next
                Next

            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "Reporter", "DailyTrafficCases", ex)
        End Try
        Return CaseDt
    End Function


End Class