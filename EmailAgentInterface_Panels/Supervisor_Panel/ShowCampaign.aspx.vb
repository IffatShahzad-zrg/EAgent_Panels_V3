Imports System.Data.SqlClient
Imports Newtonsoft.Json

Public Class ShowCampaign
    Inherits System.Web.UI.Page
    Shared _clsDBAccess As New ClsDbAccess
    Dim _Cls_CSRF = New ClsSecurity

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Dim _ClsSession As New ClsSession
        _ClsSession.checkSessionSuperAdmin("2")
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim CampaignId As String = ""

            If Not Page.IsPostBack Then
                strlogtkn.Value = _Cls_CSRF.GenerateToken()

                If Request.QueryString("CampaignId") IsNot Nothing Then
                    CampaignId = Request.QueryString("CampaignId")

                    Dim dt As New DataTable


                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("select CampaignId,CampaignName,CampaignStatus,Description,MaxTries,CampaignType,Channel,OperationEndTime,OperationStartTime,
Convert(varchar, StartDate, 105) As StartDate,Convert(varchar, EndDate, 105) As EndDate,Convert(varchar, ExpireDate, 105) As ExpireDate,[Status]
 from Campaigns where CampaignId =  @CampaignId", sqlCon)
                            Dim objDA As New SqlDataAdapter
                            objDA.SelectCommand = com
                            com.Parameters.AddWithValue("@CampaignId", CampaignId)
                            objDA.Fill(dt)
                        End Using
                        sqlCon.Close()
                    End Using
                    If dt.Rows.Count > 0 Then
                        lblCampaignId.Text = dt.Rows(0)("CampaignId").ToString
                        lblCampaignName.Text = dt.Rows(0)("CampaignName").ToString
                        lblDesc.Text = dt.Rows(0)("Description").ToString
                        lblMaxTries.Text = dt.Rows(0)("MaxTries").ToString
                        lblType.Text = dt.Rows(0)("CampaignType").ToString
                        lblChannel.Text = dt.Rows(0)("Channel").ToString
                        lblEndDate.Text = dt.Rows(0)("EndDate").ToString
                        lblEndTime.Text = dt.Rows(0)("OperationEndTime").ToString
                        lblExpireDate.Text = dt.Rows(0)("ExpireDate").ToString
                        lblStartDate.Text = dt.Rows(0)("StartDate").ToString
                        lblStartTime.Text = dt.Rows(0)("OperationStartTime").ToString
                        chkStatus.Checked = dt.Rows(0)("Status").ToString
                    End If

                End If
            End If

        Catch ex As Exception

            Logger.catchFunc("", "ShowCampaign", "Page_Load", ex)
            Dim script = "alert(""" & ex.Message & """); location.href = 'Campaigns.aspx'; "
            ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "pop", script, True)
        End Try
    End Sub

    <System.Web.Services.WebMethod>
    <System.Web.Script.Services.ScriptMethod()>
    Public Shared Function UploadSheetDataIntoDB(ByVal CampaignID As String, Media As String, ByVal excelData As Object) As String
        Dim sResponse As New StringBuilder

        Try
            Dim dtExcelData As DataTable = JsonConvert.DeserializeObject(Of DataTable)(excelData.ToString)
            'copy row rejection

            If dtExcelData.Rows.Count <= 0 Then
                sResponse.Append("ERROR^No data found in file")
                GoTo DoNothing
            End If
            dtExcelData = dtExcelData.AsEnumerable().Where(Function(row) row.ItemArray.Any(Function(col) Not String.IsNullOrEmpty(col.ToString))).CopyToDataTable


            Dim query As String = "select Status
              from Campaigns where CampaignId =@CampaignId"
            Dim dt As New DataTable
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand(query, sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@CampaignId", CampaignID)
                        objDA.Fill(dt)
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using

            '= objUDG.getdataFromGridSQl(CampaignID)
            Dim statusFlag As String = String.Empty

            statusFlag = loadCampaignDataJson(dtExcelData, dt.Rows(0)("Status"), CampaignID, Media, "")
            Dim resultPacket As String() = statusFlag.Split("^")
            If resultPacket(0) <> "fail" Then
                If resultPacket(0).ToLower() = "true" Then
                    sResponse.Append("OK^" & resultPacket(1) & "^" & resultPacket(2) & "^" & dtExcelData.Rows.Count)
                    'ObjectClassLogs.DebugLog("Page:AddNewCampaign.aspx.vb", "Method:UploadSheetDataIntoDB", "dataUploaded-TotalRecord:" + (dtExcelData.Rows.Count).ToString + " RecordLoad:" + (resultPacket(2)).ToString + " RecordRejected:" + (dtExcelData.Rows.Count - Integer.Parse(resultPacket(2))).ToString + "")

                    HttpContext.Current.Session.Remove("DataFileName")
                Else
                    'on false condition
                    sResponse.Append("ERROR^Camparing Column Name was not found in Sheet.")
                    'ObjectClassLogs.DebugLog("Page:AddNewCampaign.aspx.vb", "Method:UploadSheetDataIntoDB", "Camparing column name was not found in ExcelSheet")
                    GoTo DoNothing
                End If
            Else
                sResponse.Append("ERROR^Something is incorrect in uploaded Sheet")
                'ObjectClassLogs.DebugLog("Page:AddNewCampaign.aspx.vb", "Method:UploadSheetDataIntoDB", "Something is incorrect in ExcelSheet")

                GoTo DoNothing
            End If



            GoTo DoNothing

DoNothing:
        Catch ex As Exception
            sResponse.Append("ERROR^" & ex.Message)
            'ObjectClassLogs.ErrorLog("Page:AddNewCampaign.aspx.vb", "Method:UploadSheetDataIntoDB", ex.Message)

        End Try
        Return sResponse.ToString
    End Function

    Public Shared Function loadCampaignDataJson(ByVal excelData As DataTable, ByVal CampaignStatus As String, ByVal CampaignID As String, Media As String, ByVal datasetname As String) As String

        Dim Successfull As String
        Try
            Dim objSqlBulkCopy As SqlBulkCopy = New SqlBulkCopy(_clsDBAccess.DecryptedConnection)
            'for copied data avoid within sheet
            excelData = excelData.AsEnumerable().GroupBy(Function(i) i.Field(Of String)("TargetContact").Trim).Select(Function(g) g?.First).CopyToDataTable
            'for avoid empty rows within sheet
            excelData = excelData.AsEnumerable().Where(Function(row) row.ItemArray.Any(Function(col) Not String.IsNullOrEmpty(col.ToString))).CopyToDataTable
            Dim CopyTable As DataTable
            CopyTable = excelData.Clone
            Dim query As String = "select * from CampaignData where campaignid=@campaignid"
            Dim QueueData As New DataTable
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Try
                    Using com As New SqlCommand(query, sqlCon)
                        Dim objDA As New SqlDataAdapter
                        objDA.SelectCommand = com
                        com.Parameters.AddWithValue("@campaignid", CampaignID)
                        objDA.Fill(QueueData)
                    End Using
                Finally
                    sqlCon.Close()
                End Try
            End Using


            If QueueData.Rows.Count > 0 Then
                For Each _excelrow As DataRow In excelData.Rows
                    Dim IsAddable As Boolean = False
                    For Each _Queuerow As DataRow In QueueData.Rows
                        If _Queuerow("CampaignId") = CampaignID Then
                            If _Queuerow("AdditionalInfo1") <> _excelrow("TargetContact") Then
                                IsAddable = True
                            Else
                                IsAddable = False
                                'recordReject = +1
                                Exit For
                            End If
                        End If
                    Next
                    If IsAddable = True Then
                        CopyTable.Rows.Add(_excelrow.ItemArray)
                    End If
                Next
            Else
                CopyTable = excelData.Copy
            End If
            Dim Temptable As New DataTable
            Temptable.Columns.Add("JsonSourceData")
            Temptable.Columns.Add("Status")
            Temptable.Columns.Add("LoadedOn")
            Temptable.Columns.Add("CampaignId", GetType(Integer))
            Temptable.Columns.Add("TargetContact")
            Temptable.Columns.Add("TargetName")
            Temptable.Columns.Add("Media")
            Temptable.Columns.Add("AttemptsDone")
            Temptable.Columns.Add("CampaignStatus")
            Temptable.Columns.Add("SenderAddress")
            Temptable.Columns.Add("Type")
            Temptable.Columns.Add("DataBody")
            If CopyTable.Rows.Count > 0 Then
                Dim Jsondata As String = JsonConvert.SerializeObject(CopyTable)
                Jsondata = Jsondata.Replace("},", "}^").Replace("]", "").Replace("[", "")
                For Each _data As String In Jsondata.Split("^")
                    Temptable.Rows.Add(_data)
                Next

                For _rowData As Integer = 0 To CopyTable.Rows.Count - 1
                    Temptable(_rowData)("TargetContact") = excelData(_rowData)("TargetContact")
                    Temptable(_rowData)("TargetName") = excelData(_rowData)("TargetName")
                    Temptable(_rowData)("SenderAddress") = excelData(_rowData)("SenderAddress")
                    Temptable(_rowData)("Type") = excelData(_rowData)("Type")
                    Temptable(_rowData)("DataBody") = excelData(_rowData)("DataBody")
                Next

                'Bulk Insertion
                For Each rows In Temptable.Rows
                    rows("CampaignId") = CampaignID.ToString()
                    rows("LoadedOn") = DateTime.Now().ToString()
                    rows("Status") = "Unattempted"
                    rows("AttemptsDone") = "0"
                    rows("Media") = Media
                    rows("CampaignStatus") = CampaignStatus

                Next
                If Temptable.Rows.Count > 0 Then
                    objSqlBulkCopy.DestinationTableName = "CampaignData"
                    objSqlBulkCopy.ColumnMappings.Add("CampaignId", "CampaignId")
                    objSqlBulkCopy.ColumnMappings.Add("LoadedOn", "LoadedOn")
                    objSqlBulkCopy.ColumnMappings.Add("Status", "Status")
                    objSqlBulkCopy.ColumnMappings.Add("JsonSourceData", "JsonSourceData")
                    objSqlBulkCopy.ColumnMappings.Add("TargetContact", "AdditionalInfo1")
                    objSqlBulkCopy.ColumnMappings.Add("TargetContact", "TargetContact")
                    objSqlBulkCopy.ColumnMappings.Add("TargetName", "AdditionalInfo2")
                    objSqlBulkCopy.ColumnMappings.Add("TargetName", "TargetName")
                    objSqlBulkCopy.ColumnMappings.Add("AttemptsDone", "AttemptsDone")
                    objSqlBulkCopy.ColumnMappings.Add("Media", "Media")
                    objSqlBulkCopy.ColumnMappings.Add("CampaignStatus", "CampaignStatus")
                    objSqlBulkCopy.ColumnMappings.Add("SenderAddress", "SenderAddress")
                    objSqlBulkCopy.ColumnMappings.Add("Type", "Type")
                    objSqlBulkCopy.ColumnMappings.Add("DataBody", "DataBody")
                    objSqlBulkCopy.WriteToServer(Temptable)
                    '' Dim JsonString As String = JsonConvert.SerializeObject(Temptable)
                    Successfull = "True^Data uploaded successfully^" & Temptable.Rows.Count.ToString()

                    Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                        sqlCon.Open()
                        Using com As New SqlCommand("Update Campaigns set CampaignStatus='Loaded', Updatedon =@dt,UpdatedBy = @userid where CampaignId = @CampaignId ", sqlCon)
                            com.Parameters.AddWithValue("@userid", HttpContext.Current.Session("UserID").ToString())
                            com.Parameters.AddWithValue("@dt", DateTime.Now)
                            com.Parameters.AddWithValue("@CampaignId", CampaignID)
                            com.ExecuteNonQuery()
                        End Using
                        sqlCon.Close()
                    End Using
                    Return Successfull
                End If
            Else
                Successfull = "True^Data already exist^0"
                Return Successfull
            End If
        Catch ex As Exception
            'Log.ErrorLog("Page:LoadDataScreen", "Method:loadSalesData", ex.Message)
            Successfull = "fail"
            Return Successfull
        End Try
    End Function

    <System.Web.Services.WebMethod(EnableSession:=vbTrue)>
    Public Shared Function Save(desc As String, maxTries As String, active As String, CampaignID As String) As String

        Try
            Dim bool As Boolean = 0
            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Update [Campaigns] set Status =@Status,Description= @Description,MaxTries = @MaxTries,UpdatedOn = @dt,UpdatedBy = @userId where CampaignID = @CampaignID", sqlCon)


                    com.Parameters.AddWithValue("@Description", desc)
                    com.Parameters.AddWithValue("@Status", active)
                    com.Parameters.AddWithValue("@dt", DateTime.Now)
                    com.Parameters.AddWithValue("@MaxTries", maxTries)
                    com.Parameters.AddWithValue("@userId", HttpContext.Current.Session("UserID").ToString)
                    com.Parameters.AddWithValue("@CampaignId", CampaignID)
                    bool = com.ExecuteNonQuery()

                End Using
                sqlCon.Close()
            End Using

            Using sqlCon = New SqlConnection(_clsDBAccess.DecryptedConnection)
                sqlCon.Open()
                Using com As New SqlCommand("Update [CampaignData] set CampaignStatus =@Status where CampaignID = @CampaignID", sqlCon)

                    com.Parameters.AddWithValue("@Status", active)
                    com.Parameters.AddWithValue("@CampaignId", CampaignID)
                    bool = com.ExecuteNonQuery()

                End Using
                sqlCon.Close()
            End Using

            If bool = 0 Then
                Logger.logActivity(HttpContext.Current.Session("LoginName").ToString, "ShowCampaign", "Save", "Campaign not updated")
                Return "Campaign not updated"
            Else
                Logger.logActivity(HttpContext.Current.Session("LoginName").ToString, "ShowCampaign", "Save", "Campaign updated successfully")
                Return "Campaign updated successfully"
            End If
        Catch ex As Exception

            Logger.catchFunc(HttpContext.Current.Session("LoginName").ToString, "ShowCampaign", "Save", ex)
            Return "Exception: " & ex.Message
        End Try

    End Function


End Class