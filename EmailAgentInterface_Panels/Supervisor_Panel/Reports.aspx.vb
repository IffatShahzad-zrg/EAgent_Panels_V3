Imports System.Data.SqlClient
Imports System.IO
Imports ClosedXML.Excel

Public Class Reports
    Inherits System.Web.UI.Page

    Shared _ClsSettings As New ClsSettings
    Shared _clsDBAccess As New ClsDbAccess

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionSuperAdmin("2")
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim filterDiv As HtmlGenericControl = Me.Page.Master.FindControl("filterDiv")
        filterDiv.Attributes.Add("style", "display:none;")


        If Not Page.IsPostBack Then
            lblAppTitle.Text = _ClsSettings.GetSettingValue("AppTitle")
            Refreshtime.InnerText = DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt")

            Dim topUI = Master.FindControl("topUl")
            Dim SubmenuDashboard As HtmlGenericControl = topUI.FindControl("SubmenuDashboard")
            Dim SubmenuAll As HtmlGenericControl = topUI.FindControl("SubmenuAll")
            Dim SubmenuMy As HtmlGenericControl = topUI.FindControl("SubmenuMy")
            Dim ReportsLi As HtmlGenericControl = topUI.FindControl("ReportsLi")

            ReportsLi.Attributes.Add("class", "active")
            SubmenuDashboard.Attributes.Add("class", "submenu")
            SubmenuMy.Attributes.Add("class", "submenu")
            SubmenuAll.Attributes.Add("class", "submenu")

            LblStartDate.Text = "Start Date"
            LblEndDate.Text = "End Date"

            HideControls()
            PopulateTree()
            Application("HitReport") = 0

        End If
    End Sub
    Private Sub PopulateTree()
        Try
            Dim dt As New DataTable

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Select * from Report_Names where Status=@Active order by header", sqlCon)
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com
                    com.Parameters.AddWithValue("@Active", 1)
                    objDA.Fill(dt)
                End Using
                sqlCon.Close()
            End Using

            Session("ReportTbl") = dt

            Dim lastTreeNodeIndex As Integer = -1
            Dim LastHeader As String = ""

            For i = 0 To dt.Rows.Count - 1

                If LastHeader = dt.Rows(i).Item("Header").ToString.ToUpper.Trim Then
                    Dim tr As New TreeNode(dt.Rows(i).Item("Name"))

                    TreeView1.Nodes(lastTreeNodeIndex).ChildNodes.Add(tr)
                Else
                    Dim tr1 As New TreeNode(dt.Rows(i).Item("Header"))

                    LastHeader = dt.Rows(i).Item("Header").ToString.ToUpper.Trim
                    lastTreeNodeIndex += 1
                    TreeView1.Nodes.Add(tr1)
                    Dim tr As New TreeNode(dt.Rows(i).Item("Name"))
                    TreeView1.Nodes(lastTreeNodeIndex).ChildNodes.Add(tr)
                End If

            Next

            TreeView1.CollapseAll()



        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "Reporter", "PopulateTree", ex)

        End Try

    End Sub


    Protected Sub TreeView1_SelectedNodeChanged(sender As Object, e As EventArgs) Handles TreeView1.SelectedNodeChanged
        Try
            Dim groupname As String = ""
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()

                Using com As New SqlCommand("Select Groupname from email_transactions where groupid = @groupid", sqlCon)

                    com.Parameters.AddWithValue("@groupid", Context.Session("GroupId").ToString())
                    groupname = com.ExecuteScalar()
                End Using
                sqlCon.Close()
            End Using
            EmptyControl()

            If TreeView1.SelectedNode.Parent Is Nothing Then
            Else
                BlockControls()
                LblReportName.Text = "Selected Report: " + TreeView1.SelectedNode.Text
                LblReportName1.Text = TreeView1.SelectedNode.Text
                Dim dt As DataTable = Session("ReportTbl")
                Dim row() As DataRow = dt.Select("Name = '" & TreeView1.SelectedNode.Text & "'")
                Dim whereClause As String = row(0).Item("WhereClause") & ""
                Dim objType As String = row(0).Item("IsSP") & ""
                Session("IsSP") = objType
                If objType.ToLower = "true" Then
                    whereClause = whereClause.Replace("where", "")
                    If whereClause.ToUpper.Contains("@DATEFROM") Then trStartDate.Visible = True
                    If whereClause.ToUpper.Contains("@DATETO") Then trEndDate.Visible = True
                    ''whereClause = whereClause & " AND [GroupName] = '" & Session("Group") & "'"
                    whereClause = " where [GroupName] = '" & groupname & "' AND (" & whereClause & ")"
                    'If whereClause.ToUpper.Contains("@TIMEFROM") Then trStartTime.Visible = True
                    'If whereClause.ToUpper.Contains("@TIMETO") Then trEndTime.Visible = True
                    If whereClause.ToUpper.Contains("[NAME]") Then trName.Visible = True

                    Session("ViewName") = row(0).Item("TableorViewName") & ""
                    Session("whereClause") = whereClause
                    Session("RptName") = row(0).Item("FileNameRpt") & ""
                    Session("ExportName") = row(0).Item("Name") & ""
                    Session("ExportHeader") = row(0).Item("Header")
                    Session("WithJSON") = row(0).Item("WithJSON")
                Else
                    whereClause = whereClause.Replace("where", "")
                    If whereClause.ToUpper.Contains("[DATEFROM]") Then trStartDate.Visible = True
                    If whereClause.ToUpper.Contains("[DATETO]") Then trEndDate.Visible = True
                    If Not row(0).Item("TableorViewName").tolower() = "vu_exportallocation" Then
                        whereClause = " where [GroupName] = '" & groupname & "' AND (" & whereClause & ")"
                    Else
                        whereClause = " where (" & whereClause & ")"
                    End If
                    If whereClause.ToUpper.Contains("[NAME]") Then trName.Visible = True


                    Session("ViewName") = row(0).Item("TableorViewName") & ""
                    Session("whereClause") = whereClause
                    Session("RptName") = row(0).Item("FileNameRpt") & ""
                    Session("ExportName") = row(0).Item("Name") & ""
                    Session("ExportHeader") = row(0).Item("Header")
                    Session("WithJSON") = row(0).Item("WithJSON")

                End If

                If Session("ExportHeader").ToString.ToUpper = "EXPORT" Then
                    ImageButton1.Visible = True
                    ReportShowImage.Visible = False
                    btnText.InnerText = "Export To Excel"
                Else
                    btnText.InnerText = "Show Report"
                    ImageButton1.Visible = False
                    ReportShowImage.Visible = True
                End If
            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "Reporter", "TreeView1_SelectedNodeChanged", ex)
        End Try

    End Sub

    Protected Sub ReportShowImage_Click(sender As Object, e As ImageClickEventArgs) Handles ReportShowImage.Click
        Try
            Dim txtDate As String = Request.Form("txtDate")
            Dim txtDate1 As String = Request.Form("txtDate1")

            If LblReportName.Text = "" Then
                lblError.Text = "Please select a report"
                Exit Sub
            ElseIf txtDate.Trim = "" Or txtDate1.Trim = "" Then
                lblError.Text = "Please fill the dates"
                Exit Sub
            End If

            Session("txtDate1") = txtDate1
            Session("txtDate") = txtDate

            'Session("StartTime") = StartTime.Text
            'Session("EndTime") = EndTime.Text
            Session("Name") = TxtName.Text

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "OpenWindow", "window.open('Show.aspx?RptName=" & Session("RptName") & "', '_blank');", True)
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "Reporter", "ReportShow_Click", ex)
        Finally

        End Try

    End Sub



    Private Sub HideControls()
        trStartDate.Style.Add("display", "none")
        trEndDate.Style.Add("display", "none")
        'trStartTime.Style.Add("display", "none")
        'trEndTime.Style.Add("display", "none")
        trName.Style.Add("display", "none")
    End Sub
    Private Sub BlockControls()
        trStartDate.Style.Add("display", "block")
        trEndDate.Style.Add("display", "block")
        'trStartTime.Style.Add("display", "block")
        'trEndTime.Style.Add("display", "block")
        trName.Style.Add("display", "block")
    End Sub

    Private Sub EmptyControl()
        trStartDate.Visible = False
        trEndDate.Visible = False
        'trStartTime.Visible = False
        'trEndTime.Visible = False
        trName.Visible = False
        TxtName.Text = ""
    End Sub

    <Web.Services.WebMethod>
    Public Shared Function ExportAndDownLoad(ByVal ReportName As String, ByVal Date1 As String, ByVal Date2 As String) As String
        Dim sResponse As New StringBuilder
        Try
            If ReportName = "" Then
                sResponse.Append("ERROR^Please select a report")
                GoTo donothing
            End If
            'If Date1.Trim = "" Or Date2.Trim = "" Then
            '    sResponse.Append("ERROR^Please fill the dates")
            '    GoTo donothing
            'End If

            HttpContext.Current.Session("txtDate1") = Date2
            HttpContext.Current.Session("txtDate") = Date1
            'If Group = "*" Then Group = ""
            'HttpContext.Current.Session("Group") = Group
            'HttpContext.Current.Session("StartTime") = StartTime
            'HttpContext.Current.Session("EndTime") = EndTime
            'HttpContext.Current.Session("Name") = Name
            'HttpContext.Current.Session("CaseItem") = CaseItem
            'HttpContext.Current.Session("CaseType") = CaseType
            'HttpContext.Current.Session("SourceName") = Source
            'HttpContext.Current.Session("JobStatus") = JobStatus
            'HttpContext.Current.Session("StageStatus") = StageStatus
            'HttpContext.Current.Session("DepartmentName") = DepartmentName
            'HttpContext.Current.Session("ZoneName") = ZoneName
            'HttpContext.Current.Session("RegionName") = RegionName
            'HttpContext.Current.Session("GroupName") = GroupName
            'HttpContext.Current.Session("CaseID") = CaseID
            'Dim FileName As String = HttpContext.Current.Session("ExportName").ToString & "-" & Date.Now.ToString("hhmmss") & ".xlsx"
            Dim FileName As String = HttpContext.Current.Session("ExportName").ToString.Substring(0, 12) & DateTime.Now.ToString("ddMMyyyyhhmmss") & ".xlsx"
            FileName = FileName.Replace(" ", "")
            Dim d As String = ExportToExcel(FileName)
            Dim arr() As String = d.Split("^")

            If arr(0).StartsWith("False") Then
                sResponse.Append("ERROR^" & arr(1))
            Else
                sResponse.Append("OK^" & HttpContext.Current.Session("UserId").ToString & "/" & FileName)
            End If
donothing:
        Catch ex As Exception
            sResponse.Append("ERROR^" & ex.Message)
        End Try
        Return sResponse.ToString
    End Function

    Private Shared Function ExportToExcel(ByVal FileName As String) As String
        Dim Dt As New DataTable
        'Dim JsonDT As DataTable

        Dim str2return As String = ""
        Dim NewwhereClause As String = ""

        Dim objShowReport As New ClsReport()
        Try
            Dim whereClause As String = HttpContext.Current.Session("WhereClause")
            If Not whereClause = "" Then
                If HttpContext.Current.Session("ViewName").ToString().ToLower = "eagentdailyrowdata" Or HttpContext.Current.Session("ViewName").ToString().ToLower = "vu_exportconsolidation" Then
                    NewwhereClause = whereClause
                Else
                    NewwhereClause = whereClause.Substring(0, whereClause.IndexOf("23:59:59") + 9)
                    NewwhereClause = NewwhereClause & ")"
                End If


                NewwhereClause = NewwhereClause.ToUpper.Replace("[DATEFROM]", Format(Date.Parse(HttpContext.Current.Session("txtdate1")), "yyyy-MM-dd"))
                NewwhereClause = NewwhereClause.ToUpper.Replace("[DATETO]", Format(Date.Parse(HttpContext.Current.Session("txtdate")), "yyyy-MM-dd"))

                'NewwhereClause = NewwhereClause.ToUpper.Replace("[DATEFROM]", Format(Date.Parse(HttpContext.Current.Session("txtdate1")), "dd-MM-yyyy"))
                'NewwhereClause = NewwhereClause.ToUpper.Replace("[DATETO]", Format(Date.Parse(HttpContext.Current.Session("txtdate")), "dd-MM-yyyy"))

                Dim wherearr() As String = whereClause.Substring(whereClause.IndexOf("23:59:59") + 9).Split(" IN ")
            End If

            Dt = objShowReport.Simple(HttpContext.Current.Session("ViewName"), NewwhereClause)


            Dim column As DataColumn = Dt.Columns.Add("S.No", GetType(Integer))
            column.SetOrdinal(0)

            For count = 0 To Dt.Rows.Count - 1
                Dt.Rows(count)("S.No") = count + 1
            Next


            If HttpContext.Current.Session("ViewName").ToString().ToLower = "vu_eagentworkcode" Then
                Dt.Columns.RemoveAt(Dt.Columns.Count - 1)
            End If

            If Dt.Rows.Count = 0 Then
                str2return = "False^Unable to export due to no record found"
                Return str2return
            End If

            Dim ReportPath As String = HttpContext.Current.Server.MapPath("ExportExcel/" & HttpContext.Current.Session("UserId").ToString & "/")
            If Directory.Exists(ReportPath) = False Then
                Directory.CreateDirectory(ReportPath)
            End If
            Dim FullPath As String = ReportPath & FileName

            Dim dir As DirectoryInfo = New DirectoryInfo(ReportPath)
            For Each path As FileInfo In dir.GetFiles
                path.Delete()
            Next


            Using wb As XLWorkbook = New XLWorkbook()
                wb.Worksheets.Add(Dt, FileName)
                wb.SaveAs(FullPath)
            End Using
            str2return = "True^Success"

        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("LoginName").ToString, "Reporter", "ExportToEcel", ex)
            str2return = "False^" & ex.InnerException.Message
        End Try
        Return str2return
    End Function

















































    Protected Sub Button1_Click(sender As Object, e As EventArgs)
        Try

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)

                Using cmd As New SqlCommand("SELECT * FROM EagentDailyRowData ")

                    Using sda As New SqlDataAdapter()
                        cmd.Connection = sqlCon
                        sda.SelectCommand = cmd
                        'sda.SelectCommand.Parameters.AddWithValue("@fromDate", Format(Date.Parse(Session("txtdate1")), "yyyy-MM-dd"))
                        'sda.SelectCommand.Parameters.AddWithValue("@toDate", Format(Date.Parse(Session("txtdate")), "yyyy-MM-dd"))
                        cmd.CommandType = CommandType.Text
                        Using dt As New DataTable()
                            sda.Fill(dt)
                            Using wb As New XLWorkbook()
                                wb.Worksheets.Add(dt, "Customers")
                                Response.Clear()
                                Response.Buffer = True
                                Response.Charset = ""
                                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                                Response.AddHeader("content-disposition", "attachment;filename=SqlExport.xlsx")
                                Using MyMemoryStream As New MemoryStream()
                                    wb.SaveAs(MyMemoryStream)
                                    MyMemoryStream.WriteTo(Response.OutputStream)
                                    Response.Flush()
                                    Response.End()
                                End Using
                            End Using
                        End Using
                    End Using
                End Using
            End Using






        Catch ex As Exception

            'MsgBox(ex.ToString)

        End Try
    End Sub
End Class