Public Class WebForm1
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try



            ' Dummy Data - Replace with database query
            Dim cases As New List(Of CaseData) From {
            New CaseData("Ahsan Raza", "Hi", "10 Feb, 16:07", "chat"),
            New CaseData("Syed Tauheed", "Please visit this link for LPG details.", "2 Feb, 16:56", "email"),
            New CaseData("Mazhar Farooq", "Thank you for contacting us.", "2 Feb, 16:05", "chat")
        }

            rptCases.DataSource = cases
            rptCases.DataBind()


        Catch ex As Exception
            'Logger.catchFunc(Session("LoginName").ToString, ModuleName, "Page_Load", ex)
        End Try
    End Sub
    ' Helper functions for styling
    Public Function GetAvatarColor(name As String) As String
        Dim colors As String() = {"#3498db", "#e74c3c", "#2ecc71", "#f1c40f"}
        Dim hash As Integer = name.Length Mod colors.Length
        Return colors(hash)
    End Function

    Public Function GetMessageIcon(source As String) As String
        Select Case source.ToLower()
            Case "chat"
                Return "<i class='fa fa-comments'></i>"
            Case "email"
                Return "<i class='fa fa-envelope'></i>"
            Case "whatsapp"
                Return "<i class='fa fa-whatsapp'></i>"
            Case Else
                Return "<i class='fa fa-info-circle'></i>"
        End Select
    End Function

    ' Class to store case data
    Private Class CaseData
        Public Property Name As String
        Public Property Message As String
        Public Property Timestamp As String
        Public Property Source As String

        Public Sub New(name As String, message As String, timestamp As String, source As String)
            Me.Name = name
            Me.Message = message
            Me.Timestamp = timestamp
            Me.Source = source
        End Sub
    End Class

End Class