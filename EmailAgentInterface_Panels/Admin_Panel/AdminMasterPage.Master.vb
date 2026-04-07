Imports System.ServiceProcess
Public Class AdminMasterPage
    Inherits System.Web.UI.MasterPage
    Shared _clsDBAccess As New ClsDbAccess
    Shared _ClsSettings As New ClsSettings
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            lblUserNameNavBar.Text = MyBase.Session("UserName")
            If Not Session("RoleTitle") = "Admin" Then
                GroupsLi.Visible = False
                WorkcodesLi.Visible = False
                MailboxesLi.Visible = False
                QuickRepliesLi.Visible = False
                SettingsLi.Visible = False
                PasswordPoliciesLi.Visible = False
                EscalationLi.Visible = False
            End If

            If Not Page.IsPostBack Then

                lblAppTitle.Text = _ClsSettings.GetSettingValue("AppTitle")
                'lblAppTitle1.Text = _ClsSettings.GetSettingValue("AppTitle")

                AILi.Visible = _ClsSettings.GetSettingValue("ShowAITab")
                IntelligentRoutingLi.Visible = _ClsSettings.GetSettingValue("ShowIntelligentRouting")
                PriorityTextLi.Visible = _ClsSettings.GetSettingValue("ShowKeyText")

            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "AdminMasterPage", "Page_Load", ex)
        End Try
    End Sub
End Class