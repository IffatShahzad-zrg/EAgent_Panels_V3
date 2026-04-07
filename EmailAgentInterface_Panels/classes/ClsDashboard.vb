Public Class clsdashboard

    Public Function ReturnTopThree(ByVal dt As DataTable) As DataTable

        Dim Returndt As DataTable = New DataTable
        Try
            Returndt.Columns.Add("Data")
            Returndt.Columns.Add("Count")
            Dim c As Integer = 0
            Dim i As Integer = 0
            Do While (i <= (dt.Rows.Count - 1))
                Dim _dr As DataRow = Returndt.NewRow
                _dr("Data") = dt.Rows(i)("Data").ToString
                _dr("Count") = dt.Rows(i)("Count").ToString
                Returndt.Rows.Add(_dr)
                i = (i + 1)
            Loop
            c = (3 - dt.Rows.Count)
            If (dt.Rows.Count <= 3) Then
                Dim j As Integer = 0
                Do While (j <= (c - 1))
                    Dim _dr As DataRow = Returndt.NewRow
                    _dr("Data") = "N/A"
                    _dr("Count") = "0"
                    Returndt.Rows.Add(_dr)
                    j = (j + 1)
                Loop
            End If
        Catch ex As Exception
        End Try
        Return Returndt
    End Function


    Public Function ReturnTopFive(ByVal dt As DataTable) As DataTable

        Dim Returndt As DataTable = New DataTable
        Try
            Returndt.Columns.Add("Count")
            Returndt.Columns.Add("Data")
            Dim c As Integer = 0
            Dim i As Integer = 0
            Do While (i <= (dt.Rows.Count - 1))
                Dim _dr As DataRow = Returndt.NewRow
                _dr("Data") = dt.Rows(i)("Data").ToString
                _dr("Count") = dt.Rows(i)("Count").ToString
                Returndt.Rows.Add(_dr)
                i = (i + 1)
            Loop
            c = (5 - dt.Rows.Count)
            If (dt.Rows.Count <= 5) Then
                Dim j As Integer = 0
                Do While (j <= (c - 1))
                    Dim _dr As DataRow = Returndt.NewRow
                    _dr("Data") = "N/A"
                    _dr("Count") = "0"
                    Returndt.Rows.Add(_dr)
                    j = (j + 1)
                Loop
            End If
        Catch ex As Exception
        End Try
      Return Returndt
    End Function



    Public Function ReturnTopFour(ByVal dt As DataTable) As DataTable
        Dim Returndt As DataTable = New DataTable
        Try
            Returndt.Columns.Add("Data")
            Returndt.Columns.Add("Count")
            Returndt.Columns.Add("Percentage")

            Dim c As Integer = 0
            Dim i As Integer = 0

            Do While (i <= (dt.Rows.Count - 1))
                    Dim _dr As DataRow = Returndt.NewRow
                _dr("Data") = dt.Rows(i)("Data").ToString
                _dr("Count") = dt.Rows(i)("Count").ToString
                    _dr("Percentage") = dt.Rows(i)("Percentage").ToString
                    Returndt.Rows.Add(_dr)
                    i = (i + 1)
                Loop
                c = (5 - dt.Rows.Count)
            If (dt.Rows.Count <= 5) Then
                Dim j As Integer = 0
                Do While (j <= (c - 1))
                    Dim _dr As DataRow = Returndt.NewRow
                    _dr("Data") = "N/A"
                    _dr("Count") = "00"
                    _dr("Percentage") = "00.00"
                    Returndt.Rows.Add(_dr)
                    j = (j + 1)
                Loop
            End If
        Catch ex As Exception
        End Try
        Return Returndt
    End Function


    'Public Function ReturnTopFiveAverageReply(ByVal dt As DataTable) As DataTable
    '    Dim Returndt As DataTable = New DataTable
    '    Try
    '        Returndt.Columns.Add("AgentName")
    '        Returndt.Columns.Add("AvgActivityReply")

    '        Dim c As Integer = 0
    '        Dim i As Integer = 0

    '        Do While (i <= (dt.Rows.Count - 1))
    '            Dim _dr As DataRow = Returndt.NewRow
    '            _dr("AgentName") = dt.Rows(i)("AgentName").ToString()
    '            _dr("AvgActivityReply") = dt.Rows(i)("AvgActivityReply").ToString()
    '            Returndt.Rows.Add(_dr)
    '            i = (i + 1)
    '        Loop

    '        c = (3 - dt.Rows.Count)
    '        If (dt.Rows.Count <= 3) Then
    '            Dim j As Integer = 0
    '            Do While (j <= (c - 1))
    '                Dim _dr As DataRow = Returndt.NewRow
    '                _dr("AgentName") = "N/A"
    '                _dr("AvgActivityReply") = "00"
    '                Returndt.Rows.Add(_dr)
    '                j = (j + 1)
    '            Loop
    '        End If

    '    Catch ex As Exception
    '    End Try

    '    Return Returndt
    'End Function

End Class
