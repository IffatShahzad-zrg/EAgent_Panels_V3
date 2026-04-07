Imports System.Data.SqlClient

Public Class PasswordPolicies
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


                Dim ChannelLi As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("PasswordPoliciesLi")
                ChannelLi.Attributes.Add("class", "active")

            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "Channels", "PageLoad", ex)
        End Try
    End Sub


    Protected Sub btnAddPassPolicy_Click(sender As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(policyname.Text) OrElse
           String.IsNullOrWhiteSpace(value.Text) OrElse
           String.IsNullOrWhiteSpace(description.Text) Then

            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please fill in all required fields.');", True)
            Return
        End If

        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using com As New SqlCommand("INSERT INTO [PasswordPolicies] (PasswordPolicyName, PasswordPolicyValue, Description, AddedOn, AddedBy) VALUES (@PasswordPolicyName, @PasswordPolicyValue, @Description, @dt, @userId)", sqlCon)

                com.Parameters.AddWithValue("@PasswordPolicyName", policyname.Text.Trim())
                com.Parameters.AddWithValue("@PasswordPolicyValue", value.Text.Trim())
                com.Parameters.AddWithValue("@Description", description.Text.Trim())
                com.Parameters.AddWithValue("@dt", DateTime.Now)
                com.Parameters.AddWithValue("@userId", Session("UserID").ToString)

                Try
                    com.ExecuteNonQuery()
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickSuccess'); }", True)
                    policyname.Text = ""
                    value.Text = ""
                    description.Text = ""

                Catch ex As Exception
                End Try
            End Using
        End Using
    End Sub


    Protected Sub ShowData()
        Dim dt = _clsDBAccess.getDatatable("SELECT * FROM PasswordPolicies")

        If dt.Rows.Count > 0 Then
            Session("dtPassPolicy") = dt
            gv.DataSource = dt
            gv.DataBind()
        End If

        Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
        lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count
    End Sub


    Protected Sub gv_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gv.PageIndex = e.NewPageIndex
        gv.DataSource = Session("dtPassPolicy")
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
        ShowData()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)
    End Sub
    Protected Sub gv_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim txtppValue As TextBox = CType(gv.Rows(e.RowIndex).FindControl("txtppValue"), TextBox)
        Dim txtppDescription As TextBox = CType(gv.Rows(e.RowIndex).FindControl("txtppDescription"), TextBox)
        Dim lblppId As Label = CType(gv.Rows(e.RowIndex).FindControl("lblppId"), Label)

        If lblppId IsNot Nothing Then
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("UPDATE PasswordPolicies SET PasswordPolicyValue = @Value, Description = @Description, UpdatedOn = @dt, UpdatedBy = @userId WHERE PasswordPolicyId = @PasswordPolicyId", sqlCon)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@userId", Session("UserID").ToString())
                    com.Parameters.AddWithValue("@Value", txtppValue.Text)
                    com.Parameters.AddWithValue("@Description", txtppDescription.Text)
                    com.Parameters.AddWithValue("@PasswordPolicyId", lblppId.Text)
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
        ShowData()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickCancel'); }", True)

    End Sub






End Class