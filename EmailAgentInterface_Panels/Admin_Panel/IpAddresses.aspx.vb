Imports System.Data.SqlClient
Imports System.Web.Services

Public Class IpAddresses
    Inherits System.Web.UI.Page
    Shared _clsDBAccess As New ClsDbAccess
    Shared _ClsSettings As New ClsSettings
    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionSuperAdmin("1")
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then

                ShowData()


                Dim ChannelLi As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("AllowedIpAddressesLi")
                ChannelLi.Attributes.Add("class", "active")

            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "Channels", "PageLoad", ex)
        End Try
    End Sub


    <WebMethod()>
    Public Shared Function CheckExistIp(ipAddress As String) As Boolean
        Using con As New SqlConnection(_clsDBAccess.DecryptedConnection)
            con.Open()
            Using cmd As New SqlCommand("select count(*) from IpAddresses where IpAddress = @ipaddress", con)
                cmd.Parameters.AddWithValue("@ipaddress", ipAddress)
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using
        End Using
    End Function

    <WebMethod()>
    Public Shared Function AddIpAddresses(ipAddress As String) As Boolean
        Dim userId As String = HttpContext.Current.Session("UserID")
        Using con As New SqlConnection(_clsDBAccess.DecryptedConnection)
            con.Open()
            Using cmd As New SqlCommand("Insert into IpAddresses (IpAddress,AddedOn, AddedBy) Values(@ipaddress, @dt,@userid)", con)
                cmd.Parameters.AddWithValue("@ipaddress", ipAddress)
                cmd.Parameters.AddWithValue("@dt", DateTime.Now)
                cmd.Parameters.AddWithValue("@userid", userId)
                cmd.ExecuteNonQuery()
                Return True
            End Using
        End Using
    End Function


    'Protected Sub ShowData()
    '    Dim dt = _clsDBAccess.getDatatable("SELECT * FROM IpAddresses")

    '    If dt.Rows.Count > 0 Then
    '        Session("dtIpAddress") = dt
    '        gv.DataSource = dt
    '        gv.DataBind()
    '    End If

    '    Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
    '    lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count
    'End Sub
    Protected Sub ShowData()
        Dim dt = _clsDBAccess.getDatatable("SELECT * FROM IpAddresses")

        Session("dtIpAddress") = dt
        Session("SearchResult") = dt

        gv.DataSource = dt
        gv.DataBind()

        Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
        lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count
    End Sub

    Protected Sub gv_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gv.PageIndex = e.NewPageIndex
        gv.DataSource = Session("dtIpAddress")
        gv.DataBind()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickTab'); }", True)

    End Sub

    Protected Sub gv_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        'If e.Row.RowType = DataControlRowType.Header OrElse e.Row.RowType = DataControlRowType.DataRow Then
        '    e.Row.Cells(1).Style.Add(HtmlTextWriterStyle.Display, "none")
        'End If
    End Sub

    Protected Sub gv_RowEditing(sender As Object, e As GridViewEditEventArgs)
        gv.EditIndex = e.NewEditIndex
        gv.DataSource = Session("SearchResult")
        gv.DataBind()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)

    End Sub
    Protected Sub gv_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim txtipAddress As TextBox = CType(gv.Rows(e.RowIndex).FindControl("txtipAddress"), TextBox)
        Dim ipId As Label = CType(gv.Rows(e.RowIndex).FindControl("ipId"), Label)

        If ipId IsNot Nothing Then
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("UPDATE IpAddresses SET IpAddress = @ipAddress, UpdatedOn = @dt, UpdatedBy = @userId WHERE Id = @Id", sqlCon)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@userId", Session("UserID").ToString())
                    com.Parameters.AddWithValue("@ipAddress", txtipAddress.Text)
                    com.Parameters.AddWithValue("@Id", ipId.Text)
                    com.ExecuteNonQuery()
                End Using
            End Using
        End If

        gv.EditIndex = -1
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickSuccess'); }", True)
        ShowData()
    End Sub




    Protected Sub gv_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        gv.EditIndex = -1
        gv.DataSource = Session("SearchResult")
        gv.DataBind()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickCancel'); }", True)

    End Sub

    'Protected Sub btnSearch_Click(sender As Object, e As EventArgs)
    '    Try

    '        If txtIpAddress.Text = "*" Then

    '            gv.DataSource = Session("dtIpAddress")
    '            gv.DataBind()

    '        Else

    '            Dim dt As New DataTable
    '            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '                sqlCon.Open()
    '                Using com As New SqlCommand("SELECT * FROM IpAddresses where ipaddress like @ipaddress order by ipaddress", sqlCon)
    '                    Dim objDA As New SqlDataAdapter
    '                    objDA.SelectCommand = com
    '                    com.Parameters.AddWithValue("@ipaddress", "%" + txtIpAddress.Text + "%")
    '                    objDA.Fill(dt)
    '                End Using
    '                sqlCon.Close()
    '            End Using

    '            If dt.Rows.Count > 0 Then
    '                gv.DataSource = dt
    '                gv.DataBind()

    '            End If
    '        End If
    '    Catch ex As Exception


    '        Logger.catchFunc(Session("LoginName").ToString, "ipaddresses", "btnSearch_Click", ex)
    '    End Try

    'End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs)
        Try
            Dim dt As DataTable

            If txtIpAddress.Text = "*" OrElse String.IsNullOrEmpty(txtIpAddress.Text) Then
                dt = Session("dtChannels")
            Else
                dt = _clsDBAccess.getDatatable("SELECT * FROM IpAddresses where ipaddress like '" & txtIpAddress.Text & "' order by ipaddress")
            End If

            Session("SearchResult") = dt
            gv.EditIndex = -1
            gv.DataSource = dt
            gv.DataBind()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "ipaddresses", "btnSearch_Click", ex)
        End Try
    End Sub




End Class