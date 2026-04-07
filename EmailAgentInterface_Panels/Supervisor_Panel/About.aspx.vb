Public Class About
    Inherits System.Web.UI.Page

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
            SubmenuDashboard.Attributes.Add("class", "submenu")
            SubmenuMy.Attributes.Add("class", "submenu")
            SubmenuAll.Attributes.Add("class", "submenu")
        End If
    End Sub

End Class