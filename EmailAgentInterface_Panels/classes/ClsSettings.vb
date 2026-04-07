Public Class ClsSettings
    Shared _clsDBAccess As New ClsDbAccess
    Public Function LoadSystemSettings() As Dictionary(Of String, String)
        Dim systemSettings As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        Dim dtSetting As New DataTable
        dtSetting = _clsDBAccess.getDatatable("Select settingname,Lower(settingvalue) settingvalue from Settings")

        systemSettings = New Dictionary(Of String, String)()

        For Each row As DataRow In dtSetting.Rows
            systemSettings.Add(row.Item("SettingName").tolower(), row.Item("SettingValue"))
        Next
        Return systemSettings
    End Function

    Public Function GetSettingValue(settingName As String) As String
        Dim settingValue = _clsDBAccess.GetScalar("select settingvalue from settings where settingname = '" & settingName & "'")
        Return settingValue
    End Function

    Public Function GetSetting(ByVal key As String, systemSettings As Dictionary(Of String, String)) As String
        If systemSettings IsNot Nothing AndAlso systemSettings.ContainsKey(key) Then
            Return systemSettings(key)
        End If
        Return String.Empty
    End Function
End Class
