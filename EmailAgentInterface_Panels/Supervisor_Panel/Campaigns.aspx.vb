Imports System.Data.SqlClient

Public Class Campaigns
    Inherits System.Web.UI.Page
    Shared _clsDBAccess As New ClsDbAccess
    Dim _ClsEncryption As New ClsEncryption
    Shared _ClsSettings As New ClsSettings

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then

                Dim dt As New DataTable
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Try
                        Using com As New SqlCommand("select AdditionalInfo,CampaignId,CampaignName,Description,CampaignType,Channel,case when [CampaignStatus] = 'Loaded' then 'Data uploaded' else 'Data not uploaded' end as [CampaignStatus],case when [status] = 0 then 'Disabled' else 'Enabled' end as [Status] 
from Campaigns order by AddedOn desc", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            objDA.Fill(dt)
                        End Using
                    Finally
                        sqlCon.Close()
                    End Try
                End Using

                If dt.Rows.Count > 0 Then
                    Session("dtCampaigns") = dt
                    gvCampaigns.DataSource = dt
                    gvCampaigns.DataBind()
                End If

                Dim filterDiv As HtmlGenericControl = Me.Page.Master.FindControl("filterDiv")
                filterDiv.Attributes.Add("style", "display: none;")

                Dim topUI = Master.FindControl("topUl")
                Dim SubmenuDashboard As HtmlGenericControl = topUI.FindControl("SubmenuDashboard")
                Dim SubmenuAll As HtmlGenericControl = topUI.FindControl("SubmenuAll")
                Dim SubmenuMy As HtmlGenericControl = topUI.FindControl("SubmenuMy")
                Dim CampaignsLi As HtmlGenericControl = topUI.FindControl("CampaignsLi")

                CampaignsLi.Attributes.Add("class", "active")
                SubmenuDashboard.Attributes.Add("class", "submenu")
                SubmenuMy.Attributes.Add("class", "submenu")
                SubmenuAll.Attributes.Add("class", "submenu")
            End If
        Catch ex As Exception

            Logger.catchFunc(Session("LoginName").ToString, "Campaigns", "Page_Load", ex)
        End Try
    End Sub

    Protected Sub gvCampaigns_RowDataBound(sender As Object, e As GridViewRowEventArgs)

    End Sub

    Protected Sub gvCampaigns_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvCampaigns.PageIndex = e.NewPageIndex
        gvCampaigns.DataSource = Session("dtCampaigns")
        gvCampaigns.DataBind()
        gvCampaigns.SelectedIndex = e.NewPageIndex
    End Sub
End Class