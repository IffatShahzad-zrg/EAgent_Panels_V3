Imports Newtonsoft.Json
Imports System.Data.SqlClient
Imports System.Web.Services

Public Class Dashboard
    Inherits System.Web.UI.Page

    Shared obj_dashboard As New clsdashboard
    Shared _clsDBAccess As New ClsDbAccess
    Shared _ClsSettings As New ClsSettings

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionSuperAdmin("2")
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        Dim filterDiv As HtmlGenericControl = Me.Page.Master.FindControl("filterDiv")
        filterDiv.Attributes.Add("style", "display:none;")

        If Not Page.IsPostBack Then


            Dim topUI = Master.FindControl("topUl")
            Dim SubmenuDashboard As HtmlGenericControl = topUI.FindControl("SubmenuDashboard")
            Dim SubmenuAll As HtmlGenericControl = topUI.FindControl("SubmenuAll")
            Dim SubmenuMy As HtmlGenericControl = topUI.FindControl("SubmenuMy")
            Dim DashboardTopLi As HtmlGenericControl = topUI.FindControl("DashboardTopLi")

            Dim EmailDashboardLi As HtmlGenericControl = topUI.FindControl("EmailDashboardLi")
            Dim MediaDashboardLi As HtmlGenericControl = topUI.FindControl("MediaDashboardLi")

            If Request.QueryString("view") = "social" Then

                MediaDashboardLi.Attributes.Add("class", "active")
            Else
                Refreshtime.InnerText = DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt")
                EmailDashboardLi.Attributes.Add("class", "active")
            End If
            DashboardTopLi.Attributes.Add("class", "active open")
            SubmenuDashboard.Attributes.Add("class", "submenu active open")
            SubmenuMy.Attributes.Add("class", "submenu")
            SubmenuAll.Attributes.Add("class", "submenu")
        End If
    End Sub

#Region "Email Cases"

    <Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function GetCasesRecords() As String
        Dim dt As New DataTable

        Try

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("S_proc_Cases_Count", sqlCon)
                        com.CommandType = CommandType.StoredProcedure
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@GroupId", HttpContext.Current.Session("GroupId").ToString())
                        objDA.Fill(dt)
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using



            Dim records As String = JsonConvert.SerializeObject(dt)
            Return records
        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("UserID").ToString, "Dashboard", "GetCasesRecords", ex)
            Return Nothing
        End Try
    End Function
#End Region


#Region "Agent Status Logged in Not Ready Reay"

    <Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function AgentStatus() As String

        Dim dt As New DataTable
        Try

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("S_Proc_Agent_Status", sqlCon)
                        com.CommandType = CommandType.StoredProcedure
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@GroupId", HttpContext.Current.Session("GroupId").ToString())
                        objDA.Fill(dt)
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using
            Dim records As String = JsonConvert.SerializeObject(dt)
            'Logger.logActivity(Session("UserID").tostring,"Dashboard", "AgentStatus", "LoggedIn Ready NotReady: " & dt.Rows.Count)
            Return records
        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("UserID").ToString, "AgentStatus", "New", ex)
            Return Nothing
        End Try
    End Function
#End Region


#Region "Workcodes Records"

    <Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function WokcodesEmailRecords() As String
        Dim dt As New DataTable
        Try
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("S_Proc_Workcodes", sqlCon)
                        com.CommandType = CommandType.StoredProcedure
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@GroupId", HttpContext.Current.Session("GroupId").ToString())
                        objDA.Fill(dt)
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using
            Dim records As String = JsonConvert.SerializeObject(dt)
            'Logger.logActivity(Session("UserID").tostring,"Dashboard", "Workcodes", "WorkcodesCount: " & dt.Rows.Count)
            Return records
        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("UserID").ToString, "Workcodes", "New", ex)
            Return Nothing
        End Try
    End Function
#End Region


#Region "Call Work Status"

    <Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function CallWorkStatus() As String
        Dim dt As New DataTable
        Try

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("S_proc_CallWorkStatus", sqlCon)
                        com.CommandType = CommandType.StoredProcedure
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@GroupId", HttpContext.Current.Session("GroupId").ToString())
                        objDA.Fill(dt)
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using
            Dim records As String = JsonConvert.SerializeObject(dt)
            'Logger.logActivity(Session("UserID").tostring,"Dashboard", "Callworkstatus", "Inbound Outbound CallWorkStatus: " & dt.Rows.Count)
            Return records
        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("UserID").ToString, "Dashboard", "CallWorkStatus", ex)
            Return Nothing
        End Try
    End Function
#End Region


#Region "Top 5 Agent"

    <Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function TopEmailAgents() As String
        Dim dt As New DataTable
        Try

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("Sp_Top3Agents", sqlCon)
                        com.CommandType = CommandType.StoredProcedure
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@GroupId", HttpContext.Current.Session("GroupId").ToString())
                        objDA.Fill(dt)
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using
            dt = obj_dashboard.ReturnTopThree(dt)
            Dim records As String = JsonConvert.SerializeObject(dt)

            Return records
        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("UserID").ToString, "TopAgents", "New", ex)
            Return Nothing
        End Try
    End Function
#End Region

#Region "Top 5 Workcodes"

    <Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function TopFiveEmailWorkcodes() As String
        Dim dt As New DataTable
        Try

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("Sp_Top5Workcodes", sqlCon)
                        com.CommandType = CommandType.StoredProcedure
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@GroupId", HttpContext.Current.Session("GroupId").ToString())
                        objDA.Fill(dt)
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using
            dt = obj_dashboard.ReturnTopFive(dt)
            Dim records As String = JsonConvert.SerializeObject(dt)

            Return records
        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("UserID").ToString, "TopWorkcodes", "New", ex)
            Return Nothing
        End Try
    End Function

#End Region

    'Type Work
    <WebMethod()>
    Public Shared Function TypeCategoryWork() As String
        Dim dt As New DataTable()
        Try
            Using sqlcon As New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlcon.Open()

                Using cmd As New SqlCommand("TypeRecords", sqlcon)
                    cmd.CommandType = CommandType.StoredProcedure
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = cmd
                    objDA.Fill(dt)
                End Using
                sqlcon.Close()
            End Using
            dt = obj_dashboard.ReturnTopFour(dt)
            Dim Record As String = JsonConvert.SerializeObject(dt)
            Return Record
        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("UserID").ToString, "Typerecord", "New", ex)
            Return JsonConvert.SerializeObject(New With {.error = "An error occurred", .message = ex.Message})
        End Try
    End Function

    'Tone Work
    <WebMethod()>
    Public Shared Function ToneCategoryWork() As String
        Dim dt As New DataTable()
        Try
            Using sqlcon As New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlcon.Open()
                Using cmd As New SqlCommand("ToneRecords", sqlcon)
                    cmd.CommandType = CommandType.StoredProcedure

                    Dim objDa As New SqlDataAdapter
                    objDa.SelectCommand = cmd
                    objDa.Fill(dt)
                End Using
                sqlcon.Close()
            End Using
            dt = obj_dashboard.ReturnTopFour(dt)
            Dim Record As String = JsonConvert.SerializeObject(dt)
            Return Record
        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("User  ID").ToString, "Tonerecord", "New", ex)
            Return JsonConvert.SerializeObject(New With {.error = "An error occurred", .message = ex.Message})
        End Try
    End Function


    'Emotion Work
    <WebMethod()>
    Public Shared Function EmotionCategoryWork() As String
        Dim dt As New DataTable()
        Try
            Using sqlcon As New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlcon.Open()
                Using cmd As New SqlCommand("EmotionRecord", sqlcon)
                    cmd.CommandType = CommandType.StoredProcedure

                    Dim objDa As New SqlDataAdapter
                    objDa.SelectCommand = cmd
                    objDa.Fill(dt)
                End Using
                sqlcon.Close()
            End Using
            dt = obj_dashboard.ReturnTopFour(dt)
            Dim Record As String = JsonConvert.SerializeObject(dt)
            Return Record
        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("UserID").ToString, "Tonerecord", "New", ex)
            Return JsonConvert.SerializeObject(New With {.error = "An error occurred", .message = ex.Message})
        End Try
    End Function

    'Social Media work
    '----------------------------------------------------------------------------------------
#Region "PopulateChannelsGrid"

    <Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function PopulateChannelsGrid() As String
        Dim dt As New DataTable
        Dim ds = New DataSet()

        Try
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                Using com As New SqlCommand("SP_PopulateChannelsGrid", sqlCon)
                    com.CommandType = CommandType.StoredProcedure
                    com.Parameters.AddWithValue("@GroupId", HttpContext.Current.Session("GroupId").ToString())
                    Dim objDA As New SqlDataAdapter
                    objDA.SelectCommand = com

                    objDA.Fill(ds)
                    sqlCon.Close()
                End Using
            End Using
            For Each tabl In ds.Tables
                dt.Merge(tabl)
            Next

            'Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            '    sqlCon.Open()

            '    Using com As New SqlCommand("SP_PopulateChannelsGrid", sqlCon)
            '        com.CommandType = CommandType.StoredProcedure

            '        com.Parameters.AddWithValue("@GroupId", HttpContext.Current.Session("GroupId").ToString())
            '        Dim Reader As SqlDataReader = com.ExecuteReader()

            '        While Reader.Read() OrElse (Reader.NextResult() And Reader.Read())
            '            For i As Integer = 0 To Reader.FieldCount - 1
            '                dt.Load(Reader)
            '            Next
            '        End While


            '        Reader.Close()
            '    End Using
            '    sqlCon.Close()

            'End Using
            'Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            '    sqlCon.Open()
            '    Try
            '        Using com As New SqlCommand("SP_PopulateChannelsGrid", sqlCon)
            '            com.CommandType = CommandType.StoredProcedure
            '            Dim objDA As New SqlDataAdapter
            '            objDA.SelectCommand = com
            '            com.Parameters.AddWithValue("@GroupId", HttpContext.Current.Session("GroupId").ToString())
            '            objDA.Fill(dt)
            '        End Using
            '    Finally
            '        sqlCon.Close()
            '    End Try
            'End Using
            Dim records As String = JsonConvert.SerializeObject(dt)
            'Logger.logActivity(Session("UserID").tostring,"Dashboard", "Workcodes", "WorkcodesCount: " & dt.Rows.Count)
            Return records
        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("UserID").ToString, "PopulateChannelsGrid", "New", ex)
            Dim records As String = JsonConvert.SerializeObject(dt)
            'Logger.logActivity(Session("UserID").tostring,"Dashboard", "Workcodes", "WorkcodesCount: " & dt.Rows.Count)
            Return records
        End Try
    End Function
#End Region

#Region "Workcodes Records"

    <Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function WokcodesRecords() As String
        Dim dt As New DataTable
        Try
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("Sp_WorkcodesSocialMedia", sqlCon)
                        com.CommandType = CommandType.StoredProcedure
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@GroupId", HttpContext.Current.Session("GroupId").ToString())
                        objDA.Fill(dt)
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using
            Dim records As String = JsonConvert.SerializeObject(dt)
            'Logger.logActivity(Session("UserID").tostring,"Dashboard", "Workcodes", "WorkcodesCount: " & dt.Rows.Count)
            Return records
        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("UserID").ToString, "Workcodes", "New", ex)
            Return Nothing
        End Try
    End Function

#End Region

#Region "Top 5 Agent"

    <Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function TopAgents() As String
        Dim dt As New DataTable
        Try

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("Sp_Top3AgentsSocialMedia", sqlCon)
                        com.CommandType = CommandType.StoredProcedure
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@GroupId", HttpContext.Current.Session("GroupId").ToString())
                        objDA.Fill(dt)
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using
            dt = obj_dashboard.ReturnTopThree(dt)
            Dim records As String = JsonConvert.SerializeObject(dt)

            Return records
        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("UserID").ToString, "TopAgents", "New", ex)
            Return Nothing
        End Try
    End Function
#End Region

#Region "Top 5 Workcodes"

    <Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function TopFiveWorkcodes() As String
        Dim dt As New DataTable
        Try

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("Sp_Top5WorkcodesSocialMedia", sqlCon)
                        com.CommandType = CommandType.StoredProcedure
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@GroupId", HttpContext.Current.Session("GroupId").ToString())
                        objDA.Fill(dt)
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using
            dt = obj_dashboard.ReturnTopFive(dt)
            Dim records As String = JsonConvert.SerializeObject(dt)
            Return records
        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("UserID").ToString, "TopWorkcodes", "New", ex)
            Return Nothing
        End Try
    End Function

#End Region

    <WebMethod()>
    Public Shared Function WhatsAppAverageReply() As String
        Dim dt As New DataTable()
        Try
            Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("Sp_TotalAvgSocialMedia", sqlCon)
                        com.CommandType = CommandType.StoredProcedure
                        com.Parameters.AddWithValue("@GroupId", HttpContext.Current.Session("GroupId").ToString())

                        Dim objDA As New SqlDataAdapter(com)
                        objDA.Fill(dt)
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using
            dt = obj_dashboard.ReturnTopFive(dt)
            Dim records As String = JsonConvert.SerializeObject(dt)
            Return records

        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("User  ID").ToString, "AvgReply", "New", ex)
            Return JsonConvert.SerializeObject(New With {.error = "An error occurred", .message = ex.Message})
        End Try
    End Function


    <WebMethod()>
    Public Shared Function fetchtop5Customers() As String
        Dim dt As New DataTable()
        Try
            Using SqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                Using cmd = New SqlCommand("Sp_Top5CustomerWebchat", SqlCon)
                    SqlCon.Open()
                    cmd.CommandType = CommandType.StoredProcedure
                    Dim objDA As New SqlDataAdapter(cmd)
                    objDA.Fill(dt)
                End Using
            End Using
            dt = obj_dashboard.ReturnTopFive(dt)
            Dim records As String = JsonConvert.SerializeObject(dt)

            Return records

        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("UserID").ToString, "top5Customers", "New", ex)
            Return JsonConvert.SerializeObject(New With {.error = "An error occurred", .message = ex.Message})
        End Try
    End Function

    <WebMethod()>
    Public Shared Function fetchtop5CustomersWA() As String
        Dim dt As New DataTable()
        Try
            Using SqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                Using cmd = New SqlCommand("Sp_Top5CustomerWhatsapp", SqlCon)
                    SqlCon.Open()
                    cmd.CommandType = CommandType.StoredProcedure
                    Dim objDA As New SqlDataAdapter(cmd)
                    objDA.Fill(dt)
                End Using
            End Using
            dt = obj_dashboard.ReturnTopFive(dt)
            Dim records As String = JsonConvert.SerializeObject(dt)
            Return records

        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("UserID").ToString, "fetchtop5CustomersWA", "New", ex)
            Return JsonConvert.SerializeObject(New With {.error = "An error occurred", .message = ex.Message})
        End Try
    End Function



End Class