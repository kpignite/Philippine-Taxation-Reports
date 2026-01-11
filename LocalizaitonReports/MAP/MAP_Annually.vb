Imports System.IO

Public Class MAP_Annually

#Region "Variables"
    Dim DataTBL1st, DataTBL2nd, DataTBL3rd, CurrentOtherInfo As DataTable
    Dim Months As String(,) = {{"00", "01", "02", "03"}, {"00", "04", "05", "06"}, {"00", "07", "08", "09"}, {"00", "10", "11", "12"}}
    Dim AlphalistType As String() = {"1601E", "1601F"}
#End Region
#Region "Constructor"
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()
        SetData()
        lblDetailsArea2.Caption = ""
        cmAmendedReturn.SelectedIndex = 0
        txtNoOfSheets.Text = "0"
        Me.Icon = My.Resources.Icon
        txtDATPath.Text = My.Settings.AAP_DATPath
        txtExcelPath.Text = My.Settings.AAP_ExcelPath

        LayoutControlGroup4.Expanded = False
    End Sub
#End Region
#Region "Functions"
    Private Sub ResetDetailsArea()
        If dateAsOf.Text <> "" Then
            Dim clsDA As New clsDataAccess
            Dim dt As DataTable
            gStrSql = "Select CAST(DATEADD(month, -11,DATEADD(m, DATEDIFF(m, 0, '" & CDate(dateAsOf.Text).ToString("M/dd/yyyy") & "'), 0)) AS DATE )  AS datefrom "
            dt = clsDA.ExecuteQuery(gStrSql).Tables(0)
            If dt.Rows.Count <> 0 Then
                gDataRow = dt.Rows(0)
                lblDetailsArea2.Caption = "*DETAILS AREA FOR SEMI-ANNUALLY ALPHALIST FROM " & CDate(gDataRow("datefrom").ToString.Trim).ToString("M/dd/yyyy") & " TO " & CDate(dateAsOf.Text).ToString("M/dd/yyyy")
            End If
        End If
    End Sub
    Private Sub SetData()
        EnableButtons(False)
        txtDATPath.Text = My.Settings.AAP_DATPath
        txtExcelPath.Text = My.Settings.AAP_ExcelPath

        cmbAlphalistType.SelectedIndex = 0
        txtCompanyName.Text = LoggedCompanyName
        txtCompanyTIN.Text = LoggedCompanyTIN
        txtCompanyBranch.Text = LoggedCompanyBranch
        txtCompanyRDO.Text = LoggedCompanyRDO
        ResetDetailsArea()
        BarButtonItem16.Enabled = False

        dateAsOf.Text = Today
    End Sub
    Private Sub EnableButtons(ByVal pEnable As Boolean)
        BarButtonItem13.Enabled = pEnable
        BarButtonItem16.Enabled = pEnable
        BarButtonItem15.Enabled = pEnable
        BarButtonItem14.Enabled = pEnable
        BarButtonItem6.Enabled = pEnable
    End Sub
    Public Sub ShowDetailedInformation(ByVal DevGrid As DevExpress.XtraGrid.Views.Grid.GridView, ByVal pRow As Integer)
        txtSequenceNo.Text = DevGrid.GetRowCellValue(pRow, "INDEX").ToString
        txtTINNumber.Text = DevGrid.GetRowCellValue(pRow, "TIN").ToString
        txtRegisteredName.Text = DevGrid.GetRowCellValue(pRow, "COMPANY NAME").ToString
        txtATCDescription.Text = DevGrid.GetRowCellValue(pRow, "ATC DESC").ToString
        txtATCCode.Text = DevGrid.GetRowCellValue(pRow, "ATC CODE").ToString
        txtTaxBase.Text = DevGrid.GetRowCellValue(pRow, "TAX BASE").ToString
        txtTaxRate.Text = DevGrid.GetRowCellValue(pRow, "PERCENTAGE (%)").ToString
        txtTaxWithheld.Text = DevGrid.GetRowCellValue(pRow, "EWT AMOUNT").ToString
    End Sub
    Public Sub TabControl()

        If GridView1st.RowCount = 0 Then
            ShowErrorMsg("Empty Datasets.")
        Else
            If GridView1st.RowCount <> 0 Then
                XtraTabControl1.SelectedTabPage = XtraTabPage1
                ShowDetailedInformation(GridView1st, 0)
            End If
            If BarButtonItem16.Enabled Then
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
            strSQL = "SELECT ROW_NUMBER() OVER(ORDER BY [ATC CODE] ASC) AS [INDEX],[SELECTED],'" & LoggedCompanyName & "' AS [COMPANY NAME],[TIN],'" & LoggedCompanyBranch & "' AS [BRANCH CODE],[VENDOR NAME],[ATC CODE],[PERCENTAGE (%)],[TAX BASE],[EWT AMOUNT],[VENDOR COMPANY NAME],[FIRST NAME],[MIDDLE NAME],[LAST NAME] FROM IISILOC_MAP_1604 WHERE [SELECTED] =0"
        Else
            strSQL = pQuery
        End If
        pDataTBL = clsDA.ExecuteQuery(strSQL).Tables(0)
        DevGridControl.DataSource = pDataTBL
        DataTBL1st = pDataTBL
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
            Dim startDate As String = dateAsOf.Text
            ResetDetailsArea()
            MainCmd = "SELECT ROW_NUMBER() OVER(ORDER BY [ATC CODE] ASC) AS [INDEX],[SELECTED],'" & LoggedCompanyName & "' AS [COMPANY NAME],[TIN],[BRANCH CODE],[VENDOR NAME],[ATC CODE],[PERCENTAGE (%)],SUM([TAX BASE]) AS [TAX BASE], SUM([EWT AMOUNT]) AS [EWT AMOUNT],[VENDOR COMPANY NAME],[FIRST NAME],[MIDDLE NAME], [LAST NAME],[ATC DESC] FROM IISILOC_MAP_1604 "
            MainCmd &= " WHERE [DOCDATE] BETWEEN CAST(DATEADD(month, -11,DATEADD(m, DATEDIFF(m, 0, '" & dateAsOf.Text & "'), 0))AS DATE )  AND '" & dateAsOf.Text & "'"
            MainCmd &= " GROUP BY [SELECTED], [TIN],[BRANCH CODE],[VENDOR NAME],[ATC CODE],[PERCENTAGE (%)],[ATC DESC],[FIRST NAME],[MIDDLE NAME], [LAST NAME],[VENDOR COMPANY NAME]"

            ResetGridColumns()
            GridLeftAlignColumn = Nothing
            GridCurrencyColumn = {"PERCENTAGE (%)", "TAX BASE", "EWT AMOUNT"}
            GridHideColumn = {"ATC DESC"}
            GridEditableColumn = Nothing
            GridNotPrintableColumn = {"INDEX", "SELECTED", "ATC DESC", "COMPANY NAME"}
            LoadGrid(GridControl1st, GridView1st, XtraTabPage1, DataTBL1st, MainCmd)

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
            CreateDataTable(GridView1st, GetFileName)
            ShowInfoMsg("DAT File(s) are successfully generated.")
            OpenDATFolder()
        Catch ex As Exception
            ShowErrorMsg(ex.Message)
        Finally
            Cursor = Cursors.Default
            SplashScreenManager1.CloseWaitForm()
        End Try
    End Sub

    Private Sub CreateDataTable(ByVal DevGrid As DevExpress.XtraGrid.Views.Grid.GridView, Filename As String)
        Try

            Dim writer As TextWriter = New StreamWriter(txtDATPath.Text & "\" & Filename.ToString & ".dat")
            writer.WriteLine("H1604E" & _
                        "," & txtCompanyTIN.Text.Trim & _
                        "," & ReplaceSpecialCharMAP(txtCompanyBranch.Text.Trim) & _
                        "," & CDate(dateAsOf.Text).ToString("MM/dd/yyyy") & _
                        "," & cmAmendedReturn.Text & _
                        "," & txtNoOfSheets.Text & _
                        "," & txtCompanyRDO.Text.Trim)

            Dim TotalBase, TotalEWT As Decimal
            For i As Integer = 0 To DevGrid.DataRowCount - 1
                writer.WriteLine("D4" & _
                                "," & "1604E" & _
                                "," & LoggedCompanyTIN & _
                                "," & LoggedCompanyBranch & _
                                "," & CDate(dateAsOf.Text).ToString("MM/dd/yyyy") & _
                                "," & DevGrid.GetRowCellValue(i, "INDEX").ToString() & _
                                "," & DevGrid.GetRowCellValue(i, "TIN").ToString() & _
                                "," & DevGrid.GetRowCellValue(i, "BRANCH CODE").ToString() & _
                                "," & ReplaceSpecialCharMAP(DevGrid.GetRowCellValue(i, "VENDOR COMPANY NAME").ToString()) & _
                                "," & ReplaceSpecialCharMAP(DevGrid.GetRowCellValue(i, "LAST NAME").ToString()) & _
                                "," & ReplaceSpecialCharMAP(DevGrid.GetRowCellValue(i, "FIRST NAME").ToString()) & _
                                "," & ReplaceSpecialCharMAP(DevGrid.GetRowCellValue(i, "MIDDLE NAME").ToString()) & _
                                "," & DevGrid.GetRowCellValue(i, "ATC CODE").ToString() & _
                                "," & DevGrid.GetRowCellValue(i, "TAX BASE").ToString() & _
                                "," & DevGrid.GetRowCellValue(i, "PERCENTAGE (%)").ToString() & _
                                "," & DevGrid.GetRowCellValue(i, "EWT AMOUNT").ToString())

                TotalBase += Decimal.Parse(DevGrid.GetRowCellValue(i, "TAX BASE").ToString())
                TotalEWT += Decimal.Parse(DevGrid.GetRowCellValue(i, "EWT AMOUNT").ToString())
            Next
            writer.WriteLine("C4" & _
                            "," & "1604E" & _
                            "," & txtCompanyTIN.Text.Trim & _
                            "," & txtCompanyBranch.Text.Trim & _
                            "," & CDate(dateAsOf.Text).ToString("MM/dd/yyyy") & _
                             "," & TotalEWT)
            writer.Close()
        Catch ex As Exception
            ShowErrorMsg(ex.Message)
            Exit Sub
        End Try

    End Sub

    Private Function GetFileName()
        Dim Month As String = CDate(dateAsOf.Text).ToString("MM")
        Dim Day As String = CDate(dateAsOf.Text).ToString("dd")
        Dim Year As String = CDate(dateAsOf.Text).ToString("yyyy")

        Return txtCompanyTIN.Text & txtCompanyBranch.Text & Month & Day & Year & "1604E"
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
            LayoutControlGroup4.Expanded = False
         Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        Finally
            SplashScreenManager1.CloseWaitForm()
            DevGrid.BestFitColumns()
        End Try
    End Sub
#End Region

#Region "Form Method"
    Private Sub BarButtonItem12_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem12.ItemClick
        If cmbAlphalistType.SelectedIndex < 0 Then
            ShowErrorMsg("Please select Aphalist Type")
        Else
            GenerateData()
        End If
    End Sub
    Private Sub BarButtonItem13_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem13.ItemClick
        ClearData()
        lblDetailsArea2.Caption = ""
    End Sub
    Private Sub BarButtonItem16_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem16.ItemClick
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

    Private Sub BarButtonItem15_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem15.ItemClick
        Try
            If txtExcelPath.Text = "" Then
                ShowErrorMsg("Excel Path is invalid.")
                Exit Sub
            End If

            Dim path As String = ""
            path = txtExcelPath.Text & "\" & GetFileName() & ".xlsx"
            GridControl1st.ExportToXlsx(path)
            Process.Start(path)
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        End Try
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        My.Settings.AAP_DATPath = txtDATPath.Text
        My.Settings.Save()
        ShowInfoMsg(gSavedSucessPrompt)
    End Sub

    Private Sub SimpleButton2_Click(sender As Object, e As EventArgs) Handles SimpleButton2.Click
        My.Settings.AAP_ExcelPath = txtExcelPath.Text
        My.Settings.Save()
        ShowInfoMsg(gSavedSucessPrompt)
    End Sub
#End Region

   

    Private Sub BarButtonItem14_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem14.ItemClick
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
                LayoutControlGroup4.Expanded = True
            End If

        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        End Try
    End Sub

    Private Sub BarButtonItem6_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem6.ItemClick
        MergeData(DataTBL1st, GridView1st)
    End Sub
End Class