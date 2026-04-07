Public Class ClsSecurity
    Public Function GenerateToken() As String
        Dim sKey As String = "CSRFToken:" & HttpContext.Current.Session.SessionID
        Dim strlogtknValue = Guid.NewGuid().ToString()
        HttpContext.Current.Session(sKey) = strlogtknValue
        Return strlogtknValue
    End Function

    Public Shared Function ValidateToken(ByVal TokenVal As String) As String
        Dim context As HttpContext = HttpContext.Current

        Try

            If context IsNot Nothing Then
                Dim _HeaderToken As String = TokenVal

                If _HeaderToken IsNot Nothing Then

                    If String.IsNullOrEmpty(_HeaderToken) Then
                        Logger.logActivity("", "Cls_CSRF.vb", "ValidateToken", "Security token is missing NullOrEmpty")
                        Return "ERROR: User authentication failed"
                    End If
                Else
                    Logger.logActivity("", "Cls_CSRF.vb", "ValidateToken", "Security token is missing ,_HeaderToken is nothing")
                    Return "ERROR: User authentication failed"
                End If

                Dim sKey As String = "CSRFToken:" & context.Session.SessionID
                Dim _ServerToken As String = Convert.ToString(context.Session(sKey))


            Else
                Logger.logActivity("", "Cls_CSRF.vb", "ValidateToken", "Not authorized context is nothing")
                Return "ERROR: Not authorized."
            End If

        Catch EX As Exception
            Logger.catchFunc("", "Cls_CSRF.vb", "ValidateToken", EX)
            Return "ERROR: " & EX.Message
        End Try

        Return "OK"
    End Function

    Public Shared Function CheckXSS(ByVal StringData As String, ByVal ToDoAction As String) As String

        Dim RegexObjScript As New Regex("<script>(.*)</script>|<script>|</script>", RegexOptions.Singleline Or RegexOptions.IgnoreCase)
        Dim RegexObjScript1 As New Regex("<base target=""_self"" href=(.*)>", RegexOptions.Singleline Or RegexOptions.IgnoreCase)

        Dim MatchResultsScript As Match = RegexObjScript.Match(StringData)
        Dim MatchResultsScript1 As Match = RegexObjScript1.Match(StringData)
        While MatchResultsScript.Success
            If ToDoAction = "Replace" Then
                StringData = StringData.Replace(MatchResultsScript.Value, "")
                MatchResultsScript = MatchResultsScript.NextMatch()
            Else
                Return "Invalid Input"
            End If
        End While
        While MatchResultsScript1.Success
            If ToDoAction = "Replace" Then
                StringData = StringData.Replace(MatchResultsScript1.Value, "")
                MatchResultsScript1 = MatchResultsScript1.NextMatch()
            Else
                Return "Invalid Input"
            End If
        End While
        Return StringData
    End Function
End Class
