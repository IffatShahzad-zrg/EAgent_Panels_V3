Imports System.Data.SqlClient
Imports System.IO

Public Class AddCampaign
    Inherits System.Web.UI.Page

    Shared _clsDBAccess As New ClsDbAccess
    Dim _Cls_CSRF = New ClsSecurity

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionSuperAdmin("2")
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            strlogtkn.Value = _Cls_CSRF.GenerateToken()


        End If
    End Sub

    <System.Web.Services.WebMethod(EnableSession:=vbTrue)>
    Public Shared Function Add(name, desc, type, startDate, endDate, startTime, endTime,
                               maxTries, channel, expireDate, FileBytes, FileName) As String

        Try
            Dim bytes() As Byte = Convert.FromBase64String(FileBytes)
            Dim fileExt = IO.Path.GetExtension(FileName)
            Dim FinalFileName As String = Format(Now, "yyyyMMddHHmmssfff") & fileExt
            Dim mimeType = MimeMapping.GetMimeMapping(FinalFileName)
            If Not Directory.Exists(ConfigurationManager.AppSettings("EMSChatFilesPath").ToString() & "\Whatsapp\Campaign") Then
                Directory.CreateDirectory(ConfigurationManager.AppSettings("EMSChatFilesPath").ToString() & "\Whatsapp\Campaign")
            End If
            File.WriteAllBytes(ConfigurationManager.AppSettings("EMSChatFilesPath").ToString() & "\Whatsapp\Campaign\" & FinalFileName, bytes)

            Dim Body As String = ConfigurationManager.AppSettings("AttachmentsURL").ToString & "Whatsapp/Campaign/" & FinalFileName
            Dim campaignid = ""
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Insert into [Campaigns] (AdditionalInfo,CampaignStatus,Status,CampaignName,Description,CampaignType,StartDate,EndDate,OperationStartTime,
    OperationEndTime,MaxTries,ExpireDate,Successful,Fail,Attempts,AddedOn,AddedBy,Channel)   output INSERTED.Campaignid
values (@AdditionalInfo,'Added',0,@CampaignName,@Description,@CampaignType,@StartDate,@EndDate,@StartTime,@EndTime,@MaxTries,@ExpireDate,0,0,0,@dt,@userId,@channel )", sqlCon)
                    com.Parameters.AddWithValue("@AdditionalInfo", Body)
                    com.Parameters.AddWithValue("@CampaignName", name)
                    com.Parameters.AddWithValue("@Description", desc)
                    com.Parameters.AddWithValue("@CampaignType", type)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@StartDate", startDate)
                    com.Parameters.AddWithValue("@EndDate", endDate)
                    com.Parameters.AddWithValue("@StartTime", startTime)
                    com.Parameters.AddWithValue("@EndTime", endTime)
                    com.Parameters.AddWithValue("@ExpireDate", expireDate)
                    com.Parameters.AddWithValue("@MaxTries", maxTries)
                    com.Parameters.AddWithValue("@userId", HttpContext.Current.Session("UserID").ToString)
                    com.Parameters.AddWithValue("@channel", channel)

                    campaignid = com.ExecuteNonQuery()

                End Using
                sqlCon.Close()
            End Using

            If campaignid = "" Then
                Logger.logActivity(HttpContext.Current.Session("LoginName").ToString, "AddCampaign", "SaveCampaign", "Campaign not added")
                Return "Fail_Campaign not added"
            Else
                Logger.logActivity(HttpContext.Current.Session("LoginName").ToString, "AddCampaign", "SaveCampaign", "Campaign added successfully")
                Return campaignid
            End If
        Catch ex As Exception

            Logger.catchFunc(HttpContext.Current.Session("LoginName").ToString, "AddCampaign", "SaveCampaign", ex)
            Return "Fail_Exception: " & ex.Message
        End Try

    End Function


End Class