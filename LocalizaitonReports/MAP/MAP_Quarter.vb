Imports System.IO

Public Class MAP_Quarter

#Region "Variables"
    Dim DataTBL1st, DataTBL2nd, DataTBL3rd, CurrentOtherInfo As DataTable
    Dim Months As String(,) = {{"00", "01", "02", "03"}, {"00", "04", "05", "06"}, {"00", "07", "08", "09"}, {"00", "10", "11", "12"}}
    Dim AlphalistType As String() = {"1601EQ", "1601FQ"}
#End Region
#Region "Constructor"
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()
        SetData()
        Me.Icon = My.Resources.Icon
    End Sub
#End Region
#Region "Functions"
    Private Sub SetData()
        txtDATPath.Text = My.Settings.QAP_DATPath
        txtExcelPath.Text = My.Settings.QAP_ExcelPath

        cmbAlphalistType.SelectedIndex = 0
        cmbQuarter.SelectedIndex = 0
        txtCompanyName.Text = LoggedCompanyName
        txtCompanyTIN.Text = LoggedCompanyTIN
        txtCompanyBranch.Text = LoggedCompanyBranch
        txtCompanyRDO.Text = LoggedCompanyRDO
        EnableButtons(False)
        Dim clsDA As New clsDataAccess
        Dim dt As DataTable
        gStrSql = "with yearlist as "
        gStrSql &= " ("
        gStrSql &= "  select (DATEPART(Year,getdate())-10) as [Year]"
        gStrSql &= " union all"
        gStrSql &= " select yl.year + 1 as [Year]"
        gStrSql &= " from yearlist yl"
        gStrSql &= " where yl.[Year] + 1 <= Year(GetDate())"
        gStrSql &= " )"
        gStrSql &= " select RTRIM(Year) [Year] from yearlist order by Year desc"
        dt = clsDA.ExecuteQuery(gStrSql).Tables(0)
        cmbYear.Properties.DataSource = dt
        cmbYear.Properties.DisplayMember = "Year"
        cmbYear.Properties.ValueMember = "Year"

    End Sub

    Private Sub EnableButtons(ByVal pEnable As Boolean)
        BarButtonItem5.Enabled = pEnable
        BarButtonItem2.Enabled = pEnable
        BarButtonItem3.Enabled = pEnable
        BarButtonItem11.Enabled = pEnable
        BarButtonItem12.Enabled = pEnable
    End Sub
    Public Sub ShowDetailedInformation(ByVal DevGrid As DevExpress.XtraGrid.Views.Grid.GridView, ByVal pRow As Integer)
        txtSequenceNo.Text = DevGrid.GetRowCellValue(pRow, "INDEX").ToString
        txtTINNumber.Text = DevGrid.GetRowCellValue(pRow, "TIN").ToString
        txtRegisteredName.Text = DevGrid.GetRowCellValue(pRow, "VENDOR COMPANY NAME").ToString
        txtATCDescription.Text = DevGrid.GetRowCellValue(pRow, "ATC DESC").ToString
        txtATCCode.Text = DevGrid.GetRowCellValue(pRow, "ATC CODE").ToString
        txtTaxBase.Text = DevGrid.GetRowCellValue(pRow, "TAX BASE").ToString
        txtTaxRate.Text = DevGrid.GetRowCellValue(pRow, "PERCENTAGE (%)").ToString
        txtTaxWithheld.Text = DevGrid.GetRowCellValue(pRow, "EWT AMOUNT").ToString
    End Sub
    Public Sub TabControl()

        If GridView1st.RowCount = 0 And GridView2nd.RowCount = 0 And GridView3rd.RowCount = 0 Then
            ShowErrorMsg("Empty Datasets.")
        Else
            If GridView1st.RowCount <> 0 Then
                XtraTabControl1.SelectedTabPage = XtraTabPage1
                ShowDetailedInformation(GridView1st, 0)
            ElseIf GridView2nd.RowCount <> 0 Then
                XtraTabControl1.SelectedTabPage = XtraTabPage2
                ShowDetailedInformation(GridView2nd, 0)
            Else
                XtraTabControl1.SelectedTabPage = XtraTabPage2
                ShowDetailedInformation(GridView3rd, 0)
            End If
            If BarButtonItem5.Enabled Then
                ShowInfoMsg("Successfully Generated.")
            Else
                ShowErrorMsg("Successfully Generated but with error(s)" & vbCrLf & "Please see data with error icon and tab with red color.")
            End If

        End If
    End Sub

    Private Sub LoadGrid(ByVal DevGridControl As DevExpress.XtraGrid.GridControl, ByVal DevGrid As DevExpress.XtraGrid.Views.Grid.GridView, ByVal DevTab As DevExpress.XtraTab.XtraTabPage, ByVal pDataTBL As DataTable, Optional pQuery As String = "")
        Dim strSQL As String = ""
        Dim clsDA As New clsDataAccess
        clsDA.BeginUseDynamicsDB(False)
        If pQuery = "" Then
            strSQL = "SELECT ROW_NUMBER() OVER(ORDER BY [ATC CODE] ASC) AS [INDEX],[SELECTED],'" & LoggedCompanyName & "' AS [COMPANY NAME],[TIN],[BRANCH CODE],[VENDOR NAME],[ATC CODE],[PERCENTAGE (%)],[TAX BASE],[EWT AMOUNT],[VENDOR COMPANY NAME],[FIRST NAME],[MIDDLE NAME],[LAST NAME] FROM [IISILOC_MAP_1601E] WHERE [SELECTED] =0"
        Else
            strSQL = pQuery
        End If
        pDataTBL = clsDA.ExecuteQuery(strSQL).Tables(0)
        DevGridControl.DataSource = pDataTBL
        If DevGridControl.Name = "GridControl1st" Then
            DataTBL1st = pDataTBL
        ElseIf DevGridControl.Name = "GridControl2nd" Then
            DataTBL2nd = pDataTBL
        ElseIf DevGridControl.Name = "GridControl3rd" Then
            DataTBL3rd = pDataTBL
        End If

        For i = 0 To pDataTBL.Rows.Count - 1
            For x = 0 To pDataTBL.Rows(i).ItemArray.Length - 1
                If Trim(pDataTBL.Rows(i).Item("TIN")) = "" Then
                    pDataTBL.Rows(i).SetColumnError("TIN", "TIN of Vendor is empty")
                End If
                If Trim(pDataTBL.Rows(i).Item("BRANCH CODE")) = "" Then
                    pDataTBL.Rows(i).SetColumnError("BRANCH CODE", "Branch Code of Vendor is empty")
                End If
            Next
        Next
        If pDataTBL.HasErrors Then
            DevTab.Appearance.Header.BackColor = Color.Red
            EnableButtons(False)
        Else
            DevTab.Appearance.Header.BackColor = Color.Transparent
        End If
        SetDevExpressGrid(DevGrid)


    End Sub

    Private Sub GenerateData()
        Cursor = Cursors.WaitCursor
        Try
            EnableButtons(True)
            SplashScreenManager1.ShowWaitForm()
            SplashScreenManager1.SetWaitFormCaption("Generating Data..")
            Dim MainCmd As String
            Dim strCmd_1601E As String = "SELECT ROW_NUMBER() OVER(ORDER BY [ATC CODE] ASC) AS [INDEX],[SELECTED],'" & LoggedCompanyName & "' AS [COMPANY NAME],[TIN],[BRANCH CODE],[ATC CODE],[PERCENTAGE (%)],[TAX BASE],[EWT AMOUNT],[VENDOR COMPANY NAME],[FIRST NAME],[MIDDLE NAME], [LAST NAME],[ATC DESC] FROM [IISILOC_MAP_1601E] WHERE [PERIOD] = '"
            Dim strCmd_1601F As String = "SELECT ROW_NUMBER() OVER(ORDER BY [ATC CODE] ASC) AS [INDEX],[SELECTED],'" & LoggedCompanyName & "' AS [COMPANY NAME],[TIN],[BRANCH CODE],[ATC CODE],[PERCENTAGE (%)],[TAX BASE],[EWT AMOUNT],[VENDOR COMPANY NAME],[FIRST NAME],[MIDDLE NAME], [LAST NAME],[ATC DESC] FROM IISILOC_MAP_1601F WHERE [PERIOD] = '"

            If cmbAlphalistType.SelectedIndex = 0 Then
                MainCmd = strCmd_1601E
            Else
                MainCmd = strCmd_1601F
            End If

            ResetGridColumns()
            GridCurrencyColumn = {"PERCENTAGE (%)", "TAX BASE", "EWT AMOUNT"}
            GridHideColumn = {"ATC DESC"}
            GridNotPrintableColumn = {"INDEX", "SELECTED", "ATC DESC", "COMPANY NAME"}
            LoadGrid(GridControl1st, GridView1st, XtraTabPage1, DataTBL1st, MainCmd & cmbQuarter.Text & "' AND [DOCYEAR] = '" & cmbYear.Text & "' AND [DOCMONTH] IN (1,4,7,10)")

            ResetGridColumns()
            GridCurrencyColumn = {"PERCENTAGE (%)", "TAX BASE", "EWT AMOUNT"}
            GridHideColumn = {"ATC DESC"}
            GridNotPrintableColumn = {"INDEX", "SELECTED", "ATC DESC", "COMPANY NAME"}
            LoadGrid(GridControl2nd, GridView2nd, XtraTabPage2, DataTBL2nd, MainCmd & cmbQuarter.Text & "' AND [DOCYEAR] = '" & cmbYear.Text & "' AND [DOCMONTH] IN (2,5,8,11)")
            
            ResetGridColumns()
            GridCurrencyColumn = {"PERCENTAGE (%)", "TAX BASE", "EWT AMOUNT"}
            GridHideColumn = {"ATC DESC"}
            GridNotPrintableColumn = {"INDEX", "SELECTED", "ATC DESC", "COMPANY NAME"}
            LoadGrid(GridControl3rd, GridView3rd, XtraTabPage3, DataTBL3rd, MainCmd & cmbQuarter.Text & "' AND [DOCYEAR] = '" & cmbYear.Text & "' AND [DOCMONTH] IN (3,6,9,12)")
         

            TabControl()
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        Finally
            SplashScreenManager1.CloseWaitForm()
            Cursor = Cursors.Default
        End Try
    End Sub
    Private Sub ClearData()
        LoadGrid(GridControl1st, GridView1st, XtraTabPage1, DataTBL1st)
        LoadGrid(GridControl2nd, GridView2nd, XtraTabPage2, DataTBL2nd)
        LoadGrid(GridControl3rd, GridView3rd, XtraTabPage3, DataTBL3rd)
        txtSequenceNo.Text = ""
        txtTINNumber.Text = ""
        txtRegisteredName.Text = ""
        txtATCDescription.Text = ""
        txtATCCode.Text = ""
        txtTaxBase.Text = ""
        txtTaxRate.Text = ""
        txtTaxWithheld.Text = ""
        'txtErrorLogs.Text = ""
    End Sub
    Private Sub CreateDat()
        Try   
            Cursor = Cursors.WaitCursor
            SplashScreenManager1.ShowWaitForm()
            SplashScreenManager1.SetWaitFormCaption("Creating .DAT File")

            CreateDataTable(GridView1st, GetFileName(1), 1)
            CreateDataTable(GridView2nd, GetFileName(2), 2)
            CreateDataTable(GridView3rd, GetFileName(3), 3)
            ShowInfoMsg("DAT File(s) are successfully generated.")
            OpenDATFolder()
        Catch ex As Exception

        Finally
            Cursor = Cursors.Default
            SplashScreenManager1.CloseWaitForm()
        End Try
    End Sub

    Private Sub CreateDataTable(ByVal DevGrid As DevExpress.XtraGrid.Views.Grid.GridView, Filename As String, ByVal pMonth As Integer)
        Try

            Dim writer As TextWriter = New StreamWriter(txtDATPath.Text & "\" & Filename.ToString & ".dat")
            writer.WriteLine("HQAP" & _
                        "," & "H" & AlphalistType(cmbAlphalistType.SelectedIndex) & _
                        "," & ReplaceSpecialCharMAP(txtCompanyTIN.Text.Trim) & _
                        "," & ReplaceSpecialCharMAP(txtCompanyBranch.Text.Trim) & _
                        "," & ReplaceSpecialCharMAP(txtCompanyName.Text.Trim) & _
                        "," & Months(cmbQuarter.SelectedIndex, pMonth) & "/" & Trim(cmbYear.Text.Trim) & _
                        "," & ReplaceSpecialCharMAP(txtCompanyRDO.Text.Trim))

            Dim TotalBase, TotalEWT As Decimal
            For i As Integer = 0 To DevGrid.DataRowCount - 1
                writer.WriteLine("D1" & _
                                "," & AlphalistType(cmbAlphalistType.SelectedIndex) & _
                                "," & DevGrid.GetRowCellValue(i, "INDEX").ToString() & _
                                "," & DevGrid.GetRowCellValue(i, "TIN").ToString() & _
                                "," & DevGrid.GetRowCellValue(i, "BRANCH CODE").ToString() & _
                                "," & ReplaceSpecialCharMAP(DevGrid.GetRowCellValue(i, "VENDOR COMPANY NAME").ToString()) & _
                                "," & ReplaceSpecialCharMAP(DevGrid.GetRowCellValue(i, "LAST NAME").ToString()) & _
                                "," & ReplaceSpecialCharMAP(DevGrid.GetRowCellValue(i, "FIRST NAME").ToString()) & _
                                "," & ReplaceSpecialCharMAP(DevGrid.GetRowCellValue(i, "MIDDLE NAME").ToString()) & _
                                "," & Months(cmbQuarter.SelectedIndex, pMonth) & "/" & Trim(cmbYear.Text) & _
                                "," & DevGrid.GetRowCellValue(i, "ATC CODE").ToString() & _
                                "," & "" & _
                                "," & DevGrid.GetRowCellValue(i, "PERCENTAGE (%)").ToString() & _
                                "," & DevGrid.GetRowCellValue(i, "TAX BASE").ToString() & _
                                "," & DevGrid.GetRowCellValue(i, "EWT AMOUNT").ToString())

                TotalBase += Decimal.Parse(DevGrid.GetRowCellValue(i, "TAX BASE").ToString())
                TotalEWT += Decimal.Parse(DevGrid.GetRowCellValue(i, "EWT AMOUNT").ToString())
            Next
            writer.WriteLine("C1" & _
                      "," & AlphalistType(cmbAlphalistType.SelectedIndex) & _
                      "," & txtCompanyTIN.Text.Trim & _
                      "," & txtCompanyBranch.Text.Trim & _
                      "," & Months(cmbQuarter.SelectedIndex, pMonth) & "/" & Trim(cmbYear.Text.Trim) & _
                      "," & TotalBase & _
                      "," & TotalEWT)
            writer.Close()
        Catch ex As Exception
            Exit Sub
        End Try

    End Sub

    Private Function GetFileName(ByVal pMonthNo As Integer)
        Return txtCompanyTIN.Text & txtCompanyBranch.Text & Months(cmbQuarter.SelectedIndex, pMonthNo) & cmbYear.Text & AlphalistType(cmbAlphalistType.SelectedIndex)
    End Function
    Private Sub OpenDATFolder()
        Dim result As DialogResult = MessageBox.Show("Do you want to open the DAT files folder?", ApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        If result = System.Windows.Forms.DialogResult.Yes Then
            Try
                Process.Start("explorer.exe", txtDATPath.Text)
            Catch ex As Exception
                ShowErrorMsg(ex.Message.ToString)
            End Try
        End If
    End Sub

    Private Sub ImportOther()
        UpdateZeroValue()
        ResetGridColumns()
        GridCurrencyColumn = {"TAX BASE", "EWT AMOUNT"}
        SetDevExpressGrid(GridViewOtherDetails)
    End Sub

    Private Sub UpdateZeroValue()
        Dim CurrentColumnList() As String
        CurrentColumnList = {"TAX BASE", "EWT AMOUNT"}
        For i As Integer = 0 To GridViewOtherDetails.DataRowCount - 1
            For Each col As String In CurrentColumnList
                If GridViewOtherDetails.GetRowCellValue(i, col).ToString() = "0" Or GridViewOtherDetails.GetRowCellValue(i, col).ToString() = "" Then
                    GridViewOtherDetails.SetRowCellValue(i, GridViewOtherDetails.Columns(col), 0)
                End If
            Next
        Next
    End Sub

  
    Private Sub MergeData(ByVal pDataTable As DataTable, ByVal DevGrid As DevExpress.XtraGrid.Views.Grid.GridView)
        Try
            SplashScreenManager1.ShowWaitForm()
            SplashScreenManager1.SetWaitFormCaption("Merging Data")
            For i As Integer = 0 To GridViewOtherDetails.DataRowCount - 1
                Dim CurrTIN, CurrBranhCode, CurrATCode, CurrPercent, CurrRegName, CurrLName, CurrFname, CurrMname As String
                CurrTIN = GridViewOtherDetails.GetRowCellValue(i, "TIN").ToString()
                CurrBranhCode = GridViewOtherDetails.GetRowCellValue(i, "BRANCH CODE").ToString()
                CurrentVendorTIN = CurrTIN
                CurrentVendorBranchCode = CurrBranhCode
                CurrRegName = CompareVendorInfo(GridViewOtherDetails.GetRowCellValue(i, "VENDOR COMPANY NAME").ToString(), "Name")
                CurrLName = CompareVendorInfo(GridViewOtherDetails.GetRowCellValue(i, "LAST NAME").ToString(), "Last Name")
                CurrFname = CompareVendorInfo(GridViewOtherDetails.GetRowCellValue(i, "FIRST NAME").ToString(), "First Name")
                CurrMname = CompareVendorInfo(GridViewOtherDetails.GetRowCellValue(i, "MIDDLE NAME").ToString(), "Middle Name")
                CurrATCode = GridViewOtherDetails.GetRowCellValue(i, "ATC CODE").ToString()
                CurrPercent = GridViewOtherDetails.GetRowCellValue(i, "PERCENTAGE (%)").ToString()
                Dim VendorData() As String
                VendorData = {CurrRegName, CurrLName, CurrFname, CurrMname, "", ""}
                UpdateVendorInfo(VendorData)

                Dim CurrTaxBase, CurrEWTAmount As Decimal
                CurrTaxBase = Decimal.Parse(GridViewOtherDetails.GetRowCellValue(i, "TAX BASE").ToString())
                CurrEWTAmount = Decimal.Parse(GridViewOtherDetails.GetRowCellValue(i, "EWT AMOUNT").ToString())

                '                Dim strCmd_1601E As String = "SELECT ROW_NUMBER() OVER(ORDER BY [ATC CODE] ASC) AS [INDEX],[SELECTED]
                '           ,'" & LoggedCompanyName & "' "
                'AS [COMPANY NAME],[TIN],[BRANCH CODE],[ATC CODE],[PERCENTAGE (%)],[TAX BASE],[EWT AMOUNT],[VENDOR COMPANY NAME],[FIRST NAME],[MIDDLE NAME], [LAST NAME],[ATC DESC] FROM [IISILOC_MAP_1601E] WHERE [PERIOD] = '"


                Dim SelectQuery As String
                SelectQuery = "[TIN] = '" & CurrTIN & "'"
                SelectQuery &= " AND [BRANCH CODE] = '" & CurrBranhCode & "'"
                SelectQuery &= " AND [ATC CODE] = '" & CurrATCode & "'"
                SelectQuery &= " AND [PERCENTAGE (%)] = '" & CurrPercent & "'"
                Dim result() As DataRow = pDataTable.Select(SelectQuery)
                If result.Count > 0 Then
                    For Each row As DataRow In result
                        row("TAX BASE") += CurrTaxBase
                        row("EWT AMOUNT") += CurrEWTAmount
                    Next
                Else
                    Dim NewRow As DataRow = pDataTable.NewRow
                    NewRow("INDEX") = pDataTable.Rows.Count + 1
                    NewRow("SELECTED") = pDataTable.Rows(0).Item("SELECTED").ToString
                    NewRow("COMPANY NAME") = pDataTable.Rows(0).Item("COMPANY NAME").ToString
                    NewRow("TIN") = CurrTIN
                    NewRow("BRANCH CODE") = CurrBranhCode
                    NewRow("ATC CODE") = CurrATCode
                    NewRow("PERCENTAGE (%)") = CurrPercent
                    NewRow("TAX BASE") = CurrTaxBase
                    NewRow("EWT AMOUNT") = CurrEWTAmount
                    NewRow("VENDOR COMPANY NAME") = CurrRegName
                    NewRow("FIRST NAME") = CurrFname
                    NewRow("MIDDLE NAME") = CurrMname
                    NewRow("LAST NAME") = CurrLName
                    NewRow("ATC DESC") = ""
                    pDataTable.Rows.Add(NewRow)
                End If
            Next
            GridControlOtherDetails.DataSource = Nothing
            LayoutControlGroup5.Expanded = False
            LayoutControlGroup3.Expanded = True
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        Finally
            SplashScreenManager1.CloseWaitForm()
            DevGrid.BestFitColumns()
        End Try
    End Sub
#End Region
#Region "Form Method"
    Private Sub BarButtonItem1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick
        If cmbAlphalistType.SelectedIndex < 0 Then
            ShowErrorMsg("Please select Aphalist Type")
        ElseIf cmbQuarter.SelectedIndex < 0 Then
            ShowErrorMsg("Please select valid Quarter")
        ElseIf cmbYear.Text = "" Then
            ShowErrorMsg("Please select valid Year")
        Else
            GenerateData()
        End If
    End Sub
    Private Sub BarButtonItem2_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem2.ItemClick
        ClearData()
    End Sub
    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        My.Settings.QAP_DATPath = txtDATPath.Text
        My.Settings.Save()
        ShowInfoMsg(gSavedSucessPrompt)
    End Sub

    Private Sub SimpleButton2_Click(sender As Object, e As EventArgs) Handles SimpleButton2.Click
        My.Settings.QAP_ExcelPath = txtExcelPath.Text
        My.Settings.Save()
        ShowInfoMsg(gSavedSucessPrompt)
    End Sub

    Private Sub BarButtonItem4_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem4.ItemClick


    End Sub
    Private Sub BarButtonItem5_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem5.ItemClick
        Try
            If (Not System.IO.Directory.Exists(txtDATPath.Text)) Then
                System.IO.Directory.CreateDirectory(txtDATPath.Text)
            End If
            CreateDat()
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        Finally
        End Try
    End Sub
    Private Sub cmbAlphalistType_KeyPress(sender As Object, e As KeyPressEventArgs) Handles cmbAlphalistType.KeyPress
        e.Handled = True
    End Sub

    Private Sub cmbQuarter_KeyPress(sender As Object, e As KeyPressEventArgs) Handles cmbQuarter.KeyPress
        e.Handled = True
    End Sub
    Private Sub BarButtonItem11_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem11.ItemClick
        Try
            If txtExcelPath.Text = "" Then
                ShowErrorMsg("Excel Path is invalid.")
                Exit Sub
            End If

            Dim path As String = ""
            Select Case XtraTabControl1.SelectedTabPageIndex
                Case 0
                    path = txtExcelPath.Text & "\" & GetFileName(1) & ".xlsx"
                    GridControl1st.ExportToXlsx(path)
                Case 1
                    path = txtExcelPath.Text & "\" & GetFileName(2) & ".xlsx"
                    GridControl2nd.ExportToXlsx(path)
                Case 2
                    path = txtExcelPath.Text & "\" & GetFileName(3) & ".xlsx"
                    GridControl3rd.ExportToXlsx(path)
            End Select
            Process.Start(path)
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        End Try
    End Sub
#End Region




    Private Sub GridView1st_RowCellClick(sender As Object, e As DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs) Handles GridView1st.RowCellClick
        If GridView1st.RowCount <> 0 Then
            ShowDetailedInformation(GridView1st, GridView1st.RowCount - 1)
        End If
    End Sub




    Private Sub BarButtonItem3_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem3.ItemClick
        Try
            Dim MyFilePath As String
            Dim openExcelFileDialog As New OpenFileDialog()
            openExcelFileDialog.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*"
            openExcelFileDialog.FilterIndex = 0
            openExcelFileDialog.RestoreDirectory = True
            If openExcelFileDialog.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                MyFilePath = openExcelFileDialog.FileName
                GridControlOtherDetails.DataSource = ExcelDataBaseHelper.OpenFile(MyFilePath, "Sheet")
                CurrentOtherInfo = GridControlOtherDetails.DataSource
                ImportOther()
                LayoutControlGroup8.Expanded = True
            End If

        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        End Try
    End Sub

    Private Sub MAP_Quarter_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub BarButtonItem12_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem12.ItemClick
        Select Case XtraTabControl1.SelectedTabPageIndex
            Case 0
                MergeData(DataTBL1st, GridView1st)
            Case 1
                MergeData(DataTBL2nd, GridView2nd)
            Case 2
                MergeData(DataTBL3rd, GridView3rd)
        End Select

    End Sub
End Class