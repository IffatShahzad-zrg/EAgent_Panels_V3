Imports System.Data.SqlClient
Imports System.Web.Services

Public Class AIData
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

                Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
                lblTotalEntries.Style.Add("display", "none")

                Dim AILi As HtmlGenericControl = Me.Page.Master.FindControl("topUl").FindControl("AILi")
                AILi.Attributes.Add("class", "active")

            End If
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "AIData", "PageLoad", ex)
        End Try
    End Sub
    Protected Sub ShowData()
        LoadTones()
        LoadTypes()
        LoadEmotions()
        LoadPrompts()
    End Sub
    Protected Sub LoadTones()
        Dim dt = _clsDBAccess.getDatatable("select * from CustomerTones order by CustomerTone")

        Session("dtTones") = dt
        Session("SearchResult") = dt

        gvTone.DataSource = dt
        gvTone.DataBind()

        Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
        lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count

    End Sub
    Protected Sub LoadTypes()
        'Try
        '    Dim dt = _clsDBAccess.getDatatable("select * from EmailTypes order by EmailType")

        '    If dt.Rows.Count > 0 Then
        '        Session("dtTypes") = dt
        '        gvType.DataSource = dt
        '        gvType.DataBind()
        '    End If
        'Catch ex As Exception
        '    Logger.catchFunc(Session("LoginName").ToString, "AIData", "LoadTypes", ex)
        'End Try

        Dim dt = _clsDBAccess.getDatatable("select * from EmailTypes order by EmailType")

        Session("dtTypes") = dt
        Session("SearchResult") = dt

        gvType.DataSource = dt
        gvType.DataBind()

        Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
        lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count

    End Sub
    Protected Sub LoadEmotions()
        'Try
        '    Dim dt = _clsDBAccess.getDatatable("select * from CustomerEmotions order by CustomerEmotion")

        '    If dt.Rows.Count > 0 Then
        '        Session("dtEmotions") = dt
        '        gvFeel.DataSource = dt
        '        gvFeel.DataBind()
        '    End If
        'Catch ex As Exception
        '    Logger.catchFunc(Session("LoginName").ToString, "AIData", "LoadEmotions", ex)
        'End Try

        Dim dt = _clsDBAccess.getDatatable("select * from CustomerEmotions order by CustomerEmotion")

        Session("dtEmotions") = dt
        Session("SearchResult") = dt

        gvFeel.DataSource = dt
        gvFeel.DataBind()

        Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
        lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count

    End Sub
    Protected Sub LoadPrompts()
        'Try
        '    Dim dt = _clsDBAccess.getDatatable("select * from AI_Prompts order by PromptName")

        '    If dt.Rows.Count > 0 Then
        '        Session("dtPrompts") = dt
        '        gvPrompt.DataSource = dt
        '        gvPrompt.DataBind()
        '    End If
        'Catch ex As Exception
        '    Logger.catchFunc(Session("LoginName").ToString, "AIData", "LoadPrompts", ex)
        'End Try

        Dim dt = _clsDBAccess.getDatatable("select * from AI_Prompts order by PromptName")

        Session("dtPrompts") = dt
        Session("SearchResult") = dt

        gvPrompt.DataSource = dt
        gvPrompt.DataBind()

        Dim lblTotalEntries As Label = Me.Page.Master.FindControl("lblTotalEntries")
        lblTotalEntries.Text = "Total Entries: " & dt.Rows.Count

    End Sub

    Protected Sub gv_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.Header Then
            e.Row.Cells(1).Style.Add(HtmlTextWriterStyle.Display, "none")
        End If

        If e.Row.RowType = DataControlRowType.DataRow Then
            e.Row.Cells(1).Style.Add(HtmlTextWriterStyle.Display, "none")
        End If
    End Sub

    'Protected Sub btnAddTone_Click(sender As Object, e As EventArgs)
    '    Try
    '        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '            sqlCon.Open()
    '            Try
    '                Using com As New SqlCommand("Insert into CustomerTones (customertone,active) values (@tone, 1)", sqlCon)
    '                    com.Parameters.AddWithValue("@tone", txtAddTone.Text)
    '                    com.ExecuteNonQuery()
    '                End Using
    '            Finally
    '                sqlCon.Close()
    '            End Try
    '        End Using
    '        LoadTones()
    '    Catch ex As Exception
    '        Logger.catchFunc(Session("LoginName").ToString, "AIData", "AddTone", ex)
    '    End Try
    'End Sub


    <WebMethod()>
    Public Shared Function AddTone(emailToneValue As String) As Boolean
        Try
            Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using cmd As New SqlCommand("INSERT INTO CustomerTones (CustomerTone, Status) VALUES (@tone, 1)", sqlCon)
                    cmd.Parameters.AddWithValue("@tone", emailToneValue)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            Return True
        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("LoginName").ToString(), "AIData", "AddType", ex)
            Return False
        End Try
    End Function

    <WebMethod()>
    Public Shared Function CheckEmailTone(emailToneValue As String) As Boolean
        Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using cmd As New SqlCommand("SELECT COUNT(*) FROM CustomerTones WHERE CustomerTone = @tone", sqlCon)
                cmd.Parameters.AddWithValue("@tone", emailToneValue)
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using
        End Using
    End Function

    Protected Sub btnSearchTone_Click(sender As Object, e As EventArgs)
        Try
            Dim dt As DataTable

            If txtToneSearch.Text = "*" OrElse String.IsNullOrEmpty(txtToneSearch.Text) Then
                dt = Session("dtTones")
            Else
                dt = _clsDBAccess.getDatatable("select * from CustomerTones where CustomerTone like '" & txtToneSearch.Text & "' order by CustomerTone")
            End If

            Session("SearchResult") = dt
            gvTone.EditIndex = -1
            gvTone.DataSource = dt
            gvTone.DataBind()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "AIData", "btnSearch", ex)
        End Try


    End Sub
    Protected Sub gvTone_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvTone.PageIndex = e.NewPageIndex
        gvTone.DataSource = Session("dtTones")
        gvTone.DataBind()
        gvTone.SelectedIndex = e.NewPageIndex
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickTab'); }", True)

    End Sub
    Protected Sub gvTone_RowEditing(sender As Object, e As GridViewEditEventArgs)
        gvTone.EditIndex = e.NewEditIndex
        LoadTones()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)

        'gvTone.EditIndex = e.NewEditIndex
        'gvTone.DataSource = Session("SearchResult")
        'gvTone.DataBind()
    End Sub
    Protected Sub gvTone_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Try
            Dim ID As Label = gvTone.Rows(e.RowIndex).FindControl("Id")
            Dim txt_Tone As TextBox = gvTone.Rows(e.RowIndex).FindControl("txt_Tone")
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("Update CustomerTones set CustomerTone=@tone where Id=@id", sqlCon)
                        com.Parameters.AddWithValue("@tone", txt_Tone.Text)
                        com.Parameters.AddWithValue("@id", ID.Text)
                        com.ExecuteNonQuery()
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using


            gvTone.EditIndex = -1
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickSuccess'); }", True)
            LoadTones()

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "AIData", "UpdateTone", ex)
        End Try
    End Sub
    Protected Sub gvTone_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        gvTone.EditIndex = -1
        gvTone.DataSource = Session("SearchResult")
        gvTone.DataBind()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickCancel'); }", True)
    End Sub


    'Protected Sub btnAddType_Click(sender As Object, e As EventArgs)
    '    Try
    '        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '            sqlCon.Open()
    '            Try
    '                Using com As New SqlCommand("Insert into EmailTypes (EmailType,active) values (@type, 1)", sqlCon)
    '                    com.Parameters.AddWithValue("@type", txtAddType.Text)
    '                    com.ExecuteNonQuery()
    '                End Using
    '            Finally
    '                sqlCon.Close()
    '            End Try
    '        End Using
    '        LoadTypes()
    '    Catch ex As Exception
    '        Logger.catchFunc(Session("LoginName").ToString, "AIData", "AddType", ex)
    '    End Try
    'End Sub

    <WebMethod()>
    Public Shared Function AddEmailType(emailTypeValue As String) As Boolean
        Try
            Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using cmd As New SqlCommand("INSERT INTO EmailTypes (EmailType, Status) VALUES (@type, 1)", sqlCon)
                    cmd.Parameters.AddWithValue("@type", emailTypeValue)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            Return True
        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("LoginName").ToString(), "AIData", "AddType", ex)
            Return False
        End Try
    End Function


    <WebMethod>
    Public Shared Function CheckEmailType(emailTypeValue As String) As Boolean
        Using sqlCon As New SqlConnection(_clsDBAccess.DecryptedConnection)
            sqlCon.Open()
            Using cmd As New SqlCommand("SELECT COUNT(*) FROM EmailTypes WHERE EmailType = @type", sqlCon)
                cmd.Parameters.AddWithValue("@type", emailTypeValue)
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using
        End Using
    End Function

    Protected Sub btnSearchType_Click(sender As Object, e As EventArgs)
        'Try
        '    If txtTypeSearch.Text = "*" Then
        '        gvType.DataSource = Session("dtTypes")
        '        gvType.DataBind()
        '    Else
        '        Dim dt = _clsDBAccess.getDatatable("select * from EmailTypes where EmailType like '%" & txtTypeSearch.Text & "%' order by EmailType")

        '        If dt.Rows.Count > 0 Then
        '            gvType.DataSource = dt
        '            gvType.DataBind()
        '        End If
        '    End If
        'Catch ex As Exception
        '    Logger.catchFunc(Session("LoginName").ToString, "AIData", "btnSearchType", ex)
        'End Try

        Try
            Dim dt As DataTable

            If txtTypeSearch.Text = "*" OrElse String.IsNullOrEmpty(txtTypeSearch.Text) Then
                dt = Session("dtTypes")
            Else
                dt = _clsDBAccess.getDatatable("select * from EmailTypes where EmailType like '" & txtTypeSearch.Text & "' order by EmailType")
            End If

            Session("SearchResult") = dt
            gvType.EditIndex = -1
            gvType.DataSource = dt
            gvType.DataBind()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "AIData", "btnSearch", ex)
        End Try

    End Sub

    Protected Sub gvType_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvType.PageIndex = e.NewPageIndex
        gvType.DataSource = Session("dtTypes")
        gvType.DataBind()
        gvType.SelectedIndex = e.NewPageIndex
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickTab'); }", True)

    End Sub

    Protected Sub gvType_RowEditing(sender As Object, e As GridViewEditEventArgs)
        gvType.EditIndex = e.NewEditIndex
        LoadTypes()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)

        'gvType.EditIndex = e.NewEditIndex
        'gvType.DataSource = Session("SearchResult")
        'gvType.DataBind()
    End Sub

    Protected Sub gvType_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim ID As Label = gvType.Rows(e.RowIndex).FindControl("Id")
        Dim txt_Type As TextBox = gvType.Rows(e.RowIndex).FindControl("txt_Type")
        _clsDBAccess.ExecuteNonQuery("Update EmailTypes set EmailType='" + txt_Type.Text + "' where Id='" & ID.Text & "'")
        gvType.EditIndex = -1
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickSuccess'); }", True)
        LoadTypes()

    End Sub

    Protected Sub gvType_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        'gvType.EditIndex = -1
        'LoadTypes()
        gvType.EditIndex = -1
        gvType.DataSource = Session("SearchResult")
        gvType.DataBind()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickCancel'); }", True)
    End Sub



    'Protected Sub btnAddFeel_Click(sender As Object, e As EventArgs)
    '    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '        sqlCon.Open()
    '        Try
    '            Using com As New SqlCommand("Insert into CustomerEmotions (CustomerEmotion,active) values (@feel, 1)", sqlCon)
    '                com.Parameters.AddWithValue("@feel", txtAddFeel.Text)
    '                com.ExecuteNonQuery()
    '            End Using
    '        Finally
    '            sqlCon.Close()
    '        End Try
    '    End Using
    '    LoadTones()
    'End Sub

    <WebMethod()>
    Public Shared Function AddFeel(emailfeelvalue As String) As Boolean
        Try
            Using con As New SqlConnection(_clsDBAccess.DecryptedConnection)
                con.Open()
                Using cmd As New SqlCommand("Insert into CustomerEmotions (CustomerEmotion,Status) Values (@emotion, 1)", con)
                    cmd.Parameters.AddWithValue("@emotion", emailfeelvalue)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            Return True
        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("LoginName").ToString(), "AIData", "AddFeel", ex)
            Return False
        End Try
    End Function


    <WebMethod()>
    Public Shared Function CheckEmailFeel(emailfeelvalue As String) As Boolean
        Using con As New SqlConnection(_clsDBAccess.DecryptedConnection)
            con.Open()
            Using cmd As New SqlCommand("select count(*) from CustomerEmotions where CustomerEmotion = @emotion", con)
                cmd.Parameters.AddWithValue("@emotion", emailfeelvalue)
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using
        End Using
    End Function


    Protected Sub btnSearchFeel_Click(sender As Object, e As EventArgs)
        'Try
        '    If txtFeelSearch.Text = "*" Then
        '        gvFeel.DataSource = Session("dtEmotions")
        '        gvFeel.DataBind()
        '    Else
        '        Dim dt = _clsDBAccess.getDatatable("select * from CustomerEmotions where CustomerEmotion like '%" & txtFeelSearch.Text & "%' order by CustomerEmotion")

        '        If dt.Rows.Count > 0 Then
        '            gvFeel.DataSource = dt
        '            gvFeel.DataBind()
        '        End If
        '    End If
        'Catch ex As Exception
        '    Logger.catchFunc(Session("LoginName").ToString, "AIData", "btnSearchFeel", ex)
        'End Try

        Try
            Dim dt As DataTable

            If txtFeelSearch.Text = "*" OrElse String.IsNullOrEmpty(txtFeelSearch.Text) Then
                dt = Session("dtEmotions")
            Else
                dt = _clsDBAccess.getDatatable("select * from CustomerEmotions where CustomerEmotion like '" & txtFeelSearch.Text & "' order by CustomerEmotion")
            End If

            Session("SearchResult") = dt
            gvFeel.EditIndex = -1
            gvFeel.DataSource = dt
            gvFeel.DataBind()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "AIData", "btnSearch", ex)
        End Try

    End Sub

    Protected Sub gvFeel_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvFeel.PageIndex = e.NewPageIndex
        gvFeel.DataSource = Session("dtEmotions")
        gvFeel.DataBind()
        gvFeel.SelectedIndex = e.NewPageIndex
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickTab'); }", True)

    End Sub
    Protected Sub gvFeel_RowEditing(sender As Object, e As GridViewEditEventArgs)
        gvFeel.EditIndex = e.NewEditIndex
        LoadEmotions()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)

        'gvFeel.EditIndex = e.NewEditIndex
        'gvFeel.DataSource = Session("SearchResult")
        'gvFeel.DataBind()
    End Sub
    Protected Sub gvFeel_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim ID As Label = gvFeel.Rows(e.RowIndex).FindControl("Id")
        Dim txt_Feel As TextBox = gvFeel.Rows(e.RowIndex).FindControl("txt_Feel")
        _clsDBAccess.ExecuteNonQuery("Update CustomerEmotions set CustomerEmotion='" + txt_Feel.Text + "' where Id='" & ID.Text & "'")
        gvFeel.EditIndex = -1
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickSuccess'); }", True)
        LoadEmotions()

    End Sub
    Protected Sub gvFeel_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        'gvFeel.EditIndex = -1
        'LoadEmotions()
        gvFeel.EditIndex = -1
        gvFeel.DataSource = Session("SearchResult")
        gvFeel.DataBind()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickCancel'); }", True)

    End Sub


    Protected Sub btnSearchPrompt_Click(sender As Object, e As EventArgs)
        'Try
        '    If txtToneSearch.Text = "*" Then
        '        gvPrompt.DataSource = Session("dtPrompts")
        '        gvPrompt.DataBind()
        '    Else
        '        Dim dt = _clsDBAccess.getDatatable("select * from AI_Prompts where PromptName like '%" & txtPromptSearch.Text & "%' order by PromptName")

        '        If dt.Rows.Count > 0 Then
        '            gvPrompt.DataSource = dt
        '            gvPrompt.DataBind()
        '        End If
        '    End If
        'Catch ex As Exception
        '    Logger.catchFunc(Session("LoginName").ToString, "AIData", "SearchPrompt", ex)
        'End Try

        Try
            Dim dt As DataTable

            If txtPromptSearch.Text = "*" OrElse String.IsNullOrEmpty(txtPromptSearch.Text) Then
                dt = Session("dtPrompts")
            Else
                dt = _clsDBAccess.getDatatable("select * from AI_Prompts where PromptName like '" & txtPromptSearch.Text & "' order by PromptName")
            End If

            Session("SearchResult") = dt
            gvPrompt.EditIndex = -1
            gvPrompt.DataSource = dt
            gvPrompt.DataBind()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)

        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "AIData", "btnSearch", ex)
        End Try

    End Sub

    Protected Sub gvPrompt_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvPrompt.PageIndex = e.NewPageIndex
        gvPrompt.DataSource = Session("dtPrompts")
        gvPrompt.DataBind()
        gvPrompt.SelectedIndex = e.NewPageIndex
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickTab'); }", True)

    End Sub

    Protected Sub gvPrompt_RowEditing(sender As Object, e As GridViewEditEventArgs)
        'gvPrompt.EditIndex = e.NewEditIndex
        'LoadPrompts()
        gvPrompt.EditIndex = e.NewEditIndex
        gvPrompt.DataSource = Session("SearchResult")
        gvPrompt.DataBind()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickOk'); }", True)
    End Sub

    Protected Sub gvPrompt_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Try
            Dim lbl_PromptName As Label = gvPrompt.Rows(e.RowIndex).FindControl("lbl_PromptName")
            Dim txt_PromptText As TextBox = gvPrompt.Rows(e.RowIndex).FindControl("txt_PromptText")
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand("Update AI_Prompts set PromptText=@text where PromptName=@name", sqlCon)
                        com.Parameters.AddWithValue("@text", txt_PromptText.Text)
                        com.Parameters.AddWithValue("@name", lbl_PromptName.Text)
                        com.ExecuteNonQuery()
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using


            gvPrompt.EditIndex = -1
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickSuccess'); }", True)
            LoadPrompts()
        Catch ex As Exception
            Logger.catchFunc(Session("LoginName").ToString, "AIData", "UpdatePrompt", ex)
        End Try
    End Sub

    Protected Sub gvPrompt_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        'gvPrompt.EditIndex = -1
        'LoadPrompts()
        gvPrompt.EditIndex = -1
        gvPrompt.DataSource = Session("SearchResult")
        gvPrompt.DataBind()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "playUpdateSound", "if (typeof playAudio === 'function') { playAudio('clickCancel'); }", True)

    End Sub

    'Protected Sub btnAddPrompt_Click(sender As Object, e As EventArgs)
    '    Try
    '        Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
    '            sqlCon.Open()
    '            Try
    '                Using com As New SqlCommand("Insert into AI_Prompts (promptname,prompttext) values (@name, @text)", sqlCon)
    '                    com.Parameters.AddWithValue("@name", txtPromptName.Text)
    '                    com.Parameters.AddWithValue("@text", txtPromptText.Text)
    '                    com.ExecuteNonQuery()
    '                End Using
    '            Finally
    '                sqlCon.Close()
    '            End Try
    '        End Using
    '        LoadTones()
    '    Catch ex As Exception
    '        Logger.catchFunc(Session("LoginName").ToString, "AIData", "AddPrompt", ex)
    '    End Try
    'End Sub

    <WebMethod()>
    Public Shared Function CheckPromptName(promptName As String) As Boolean
        Using con As New SqlConnection(_clsDBAccess.DecryptedConnection)
            con.Open()
            Using cmd As New SqlCommand("SELECT COUNT(*) FROM AI_Prompts WHERE PromptName = @promptname", con)
                cmd.Parameters.AddWithValue("@promptname", promptName)
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using
        End Using
    End Function

    <WebMethod()>
    Public Shared Function AddPrompts(promptName As String, promptText As String) As Boolean
        Try
            Using con As New SqlConnection(_clsDBAccess.DecryptedConnection)
                con.Open()
                Using cmd As New SqlCommand("Insert into AI_Prompts (PromptName,PromptText) Values (@promptName,@promptText)", con)
                    cmd.Parameters.AddWithValue("@promptName", promptName)
                    cmd.Parameters.AddWithValue("@promptText", promptText)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            Return True
        Catch ex As Exception
            Logger.catchFunc(HttpContext.Current.Session("LoginName").ToString(), "AIData", "Add AI Prompts", ex)
        End Try
    End Function



End Class