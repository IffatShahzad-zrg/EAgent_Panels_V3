Imports System.Data.SqlClient

Public Class ShowPriorityItem
    Inherits System.Web.UI.Page
    Shared _clsDBAccess As New ClsDbAccess
    Dim _Cls_CSRF = New ClsSecurity

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionSuperAdmin("2")
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim PriorityTextId As String = ""
            Dim PriorityTextName As String = ""
            Dim PriorityTextValue As String = ""

            If Not Page.IsPostBack Then
                strlogtkn.Value = _Cls_CSRF.GenerateToken()

                If Request.QueryString("priorityTextId") IsNot Nothing Then
                    'Logger.logActivity(Session("LoginName").ToString, "ShowPriorityItem", "Page_Load", "PriorityTextId Received" + Request.QueryString("PriorityTextId"))
                    PriorityTextId = Request.QueryString("priorityTextId")

                    Dim dt As New DataTable


                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("select * from PriorityText where PriorityTextId =  @PriorityTextId", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@PriorityTextId", PriorityTextId)
                            objDA.Fill(dt)
                        End Using
                        sqlCon.Close()
                    End Using
                    If dt.Rows.Count > 0 Then
                        lblPriorityTextId.Text = dt.Rows(0)("PriorityTextId").ToString
                        lblKeyText.Text = dt.Rows(0)("KeyText").ToString
                        chkActive.Checked = dt.Rows(0)("Status").ToString
                        lblPriorityLevel.Text = dt.Rows(0)("PriorityLevel").ToString
                    End If

                End If
            End If

        Catch ex As Exception

            Logger.catchFunc("", "ShowPriorityItem", "Page_Load", ex)
            Dim script = "alert('" & ex.Message & "'); location.href = 'ManagePriorities.aspx'; "
            ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", script, True)
        End Try
    End Sub

    <System.Web.Services.WebMethod(EnableSession:=True)>
    Public Shared Function ShowPriorityItem(PriorityTextId As String, KeyText As String, PriorityLevel As String, Active As String) As String
        Dim context As HttpContext = HttpContext.Current
        Dim rtn As String = ""

        Try
            Dim _HeaderToken As String = context.Request.Headers("slogToken")
            Dim tknResponce As String = ClsSecurity.ValidateToken(_HeaderToken)
            If tknResponce.ToString().Trim().ToLower() = "ok" Then

                Dim bool As Boolean = False
                Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                    sqlCon.Open()
                    Using com As New SqlCommand("Update PriorityText Set KeyText = @KeyText, Status =@Active, PriorityLevel =@PriorityLevel, UpdatedOn = @UpdatedOn, UpdatedBy = @UpdatedBy where PriorityTextId = @PriorityTextId", sqlCon)
                        com.Parameters.AddWithValue("@KeyText", KeyText)
                        com.Parameters.AddWithValue("@UpdatedOn", DateTime.Now)
                        com.Parameters.AddWithValue("@UpdatedBy", context.Session("UserID").ToString)
                        com.Parameters.AddWithValue("@PriorityTextId", PriorityTextId)
                        com.Parameters.AddWithValue("@Active", Active)
                        com.Parameters.AddWithValue("@PriorityLevel", PriorityLevel)
                        bool = com.ExecuteNonQuery()
                    End Using
                    sqlCon.Close()
                End Using

                If bool = False Then
                    Logger.logActivity(context.Session("LoginName").ToString, "ShowPriorityItem", "ShowPriorityItem", "PriorityText not updated")
                    Return "PriorityText not updated"
                Else
                    Logger.logActivity(context.Session("LoginName").ToString, "ShowPriorityItem", "ShowPriorityItem", "PriorityText updated successfully")
                    Return "PriorityText updated successfully"
                End If
            Else
                Logger.logActivity(context.Session("LoginName").ToString, "ShowPriorityItem", "ShowPriorityItem", "Not authorized")
                Return "ERROR: Not authorized."
            End If

        Catch ex As Exception

            Logger.catchFunc(context.Session("LoginName").ToString, "ShowPriorityItem", "ShowPriorityItem", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function
End Class