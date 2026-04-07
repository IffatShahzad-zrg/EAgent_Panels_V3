Imports Newtonsoft.Json
Imports System.Data.SqlClient
Public Class AgentView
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

            Refreshtime.InnerText = DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt")

            Dim topUI = Master.FindControl("topUl")
            Dim SubmenuDashboard As HtmlGenericControl = topUI.FindControl("SubmenuDashboard")
            Dim SubmenuAll As HtmlGenericControl = topUI.FindControl("SubmenuAll")
            Dim SubmenuMy As HtmlGenericControl = topUI.FindControl("SubmenuMy")
            Dim AgentViewLi As HtmlGenericControl = topUI.FindControl("AgentViewLi")

            AgentViewLi.Attributes.Add("class", "active")
            SubmenuDashboard.Attributes.Add("class", "submenu")
            SubmenuMy.Attributes.Add("class", "submenu")
            SubmenuAll.Attributes.Add("class", "submenu")
        End If
    End Sub



#Region "Get Agent Records"

    <Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function GetAgentRecords() As String
        Try
            Dim dt As New DataTable


            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("S_proc_AgentView", sqlCon)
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

            Dim rec As String = JsonConvert.SerializeObject(dt)
            'Logger.logActivity(Session("UserID").tostring,"AgentViewPage", "GetAgentRecords", "AgentCounts: " & dt.Rows.Count)
            Return rec
        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("LoginName").ToString, "AgentView", "GetAgentRecords", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function

#End Region

End Class