Imports System.Data.SqlClient
Imports System.IO
Imports System.Threading
Imports System.Web.SessionState


Public Class Global_asax
    Inherits System.Web.HttpApplication

    Sub Application_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires when the application is started
    End Sub

    Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires when the session is started
    End Sub

    Sub Application_BeginRequest(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires at the beginning of each request
    End Sub

    Sub Application_AuthenticateRequest(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires upon attempting to authenticate the use
    End Sub

    Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)

        'If TypeOf (Context.Error.GetBaseException) Is System.Data.SqlClient.SqlException Then

        'Dim ex As System.Data.SqlClient.SqlException = Context.Error.GetBaseException

        '    If (ex.Errors.Count = 1 And ex.Number = -2) Then

        '        Server.ClearError()

        '        Response.Redirect(Context.Request.Url.ToString() & "?error=MessageHere")

        '    End If


        'End If


        Dim ex1 = Server.GetLastError()
        Dim ex2 = ex1.InnerException

        Dim lastErrorWrapper As HttpException = CType(Server.GetLastError(), HttpException)
        'Dim HttpException = ex As HttpException ?? ex.InnerException As HttpException
        'If HttpException Is Nothing Then Return

        'If ((System.Web.HttpException)httpException.InnerException).WebEventCode = System.Web.Management.WebEventCodes.RuntimeErrorPostTooLarge

        'handle the error
        '        Response.Write("Too big a file, dude") 'For example
        'End If

        Dim lastError As Exception = lastErrorWrapper
        If lastErrorWrapper.InnerException IsNot Nothing Then
            lastError = lastErrorWrapper.InnerException
        End If

        Dim lastErrorTypeName As String = lastError.GetType().ToString()
        Dim lastErrorMessage As String = lastError.Message
        Dim lastErrorStackTrace As String = lastError.StackTrace
        Server.ClearError()

        Logger.logException("", "Global.asax", "Application_Error", ex1.ToString())

        If TypeOf ex1 Is HttpRequestValidationException Then
            Response.Redirect("~/RequestValidationError.aspx", False)
        End If










    End Sub

    Sub Session_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires when the session ends
    End Sub

    Sub Application_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires when the application ends
    End Sub

End Class