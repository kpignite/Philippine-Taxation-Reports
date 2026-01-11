Imports System.IO

Public Class MAP_Semi_Annual

#Region "Variables"
    Dim DataTBL1st, DataTBL2nd, DataTBL3rd As DataTable
    Dim Months As String(,) = {{"00", "01", "02", "03"}, {"00", "04", "05", "06"}, {"00", "07", "08", "09"}, {"00", "10", "11", "12"}}
    Dim AlphalistType As String() = {"1601E", "1601F"}
#End Region
#Region "Constructor"
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()
        SetData()
        Me.Icon = My.Resources.Icon
        lblDetailsArea.Caption = ""
    End Sub
#End Region
#Region "Functions"
    Private Sub ResetDetailsArea()
        If dateAsOf.Text <> "" Then
            Dim clsDA As New clsDataAccess
            Dim dt As DataTable
            gStrSql = "Select CAST(DATEADD(month, -5,DATEADD(m, DATEDIFF(m, 0, '" & CDate(dateAsOf.Text).ToString("M/dd/yyyy") & "'), 0)) AS DATE )  AS datefrom "
            dt = clsDA.ExecuteQuery(gStrSql).Tables(0)
            If dt.Rows.Count <> 0 Then
                gDataRow = dt.Rows(0)
                lblDetailsArea.Caption = "*DETAILS AREA FOR SEMI-ANNUALLY ALPHALIST FROM " & CDate(gDataRow("datefrom").ToString.Trim).ToString("M/dd/yyyy") & " TO " & CDate(dateAsOf.Text).ToString("M/dd/yyyy")
            End If
        End If
    End Sub
    Private Sub SetData()
        txtDATPath.Text = My.Settings.SAP_DATPath
        txtExcelPath.Text = My.Settings.SAP_ExcelPath

        cmbAlphalistType.SelectedIndex = 0
        txtCompanyName.Text = LoggedCompanyName
        txtCompanyTIN.Text = LoggedCompanyTIN
        txtCompanyBranch.Text = LoggedCompanyBranch
        txtCompanyRDO.Text = LoggedCompanyRDO
        ResetDetailsArea()
        dateAsOf.Text = Today
        BarButtonItem16.Enabled = False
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
            strSQL = "SELECT ROW_NUMBER() OVER(ORDER BY [ATC CODE] ASC) AS [INDEX],[SELECTED],'" & LoggedCompanyName & "' AS [COMPANY NAME],[TIN],'" & LoggedCompanyBranch & "' AS [BRANCH CODE],[VENDOR NAME],[ATC CODE],[PERCENTAGE (%)],[TAX BASE],[EWT AMOUNT],[VENDOR COMPANY NAME],[FIRST NAME],[MIDDLE NAME],[LAST NAME] FROM IISILOC_MAP_SRS WHERE [SELECTED] =0"
        Else
            strSQL = pQuery
        End If
        pDataTBL = clsDA.ExecuteQuery(strSQL).Tables(0)
        DevGridControl.DataSource = pDataTBL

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
            BarButtonItem16.Enabled = False
        Else
            DevTab.Appearance.Header.BackColor = Color.Transparent
        End If
        ResetGridColumns()
        SetDevExpressGrid(DevGrid)
    End Sub

    Private Sub GenerateData()
        Cursor = Cursors.WaitCursor
        Try
            BarButtonItem16.Enabled = True
            SplashScreenManager1.ShowWaitForm()
            SplashScreenManager1.SetWaitFormCaption("Generating Data..")
            Dim MainCmd As String
            Dim startDate As String = dateAsOf.Text
            ResetDetailsArea()
            MainCmd = "SELECT ROW_NUMBER() OVER(ORDER BY [ATC CODE] ASC) AS [INDEX],[SELECTED],'" & LoggedCompanyName & "' AS [COMPANY NAME],[TIN],[BRANCH CODE],[VENDOR NAME],[ATC CODE],[PERCENTAGE (%)],SUM([TAX BASE]) AS [TAX BASE], SUM([EWT AMOUNT]) AS [EWT AMOUNT],[VENDOR COMPANY NAME],[FIRST NAME],[MIDDLE NAME], [LAST NAME],[ATC DESC] FROM IISILOC_MAP_SRS "
            MainCmd &= " WHERE [DOCDATE] BETWEEN CAST(DATEADD(month, -5,DATEADD(m, DATEDIFF(m, 0, '" & dateAsOf.Text & "'), 0))AS DATE )  AND '" & dateAsOf.Text & "'"
            MainCmd &= " GROUP BY [SELECTED], [TIN],[BRANCH CODE],[VENDOR NAME],[ATC CODE],[PERCENTAGE (%)],[ATC DESC],[FIRST NAME],[MIDDLE NAME], [LAST NAME],[VENDOR COMPANY NAME]"

            GridLeftAlignColumn = Nothing
            GridCurrencyColumn = {"PERCENTAGE (%)", "TAX BASE", "EWT AMOUNT"}
            GridHideColumn = {"ATC DESC"}
            GridEditableColumn = Nothing
            GridNotPrintableColumn = {"INDEX", "SELECTED", "ATC DESC"}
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
            SplashScreenManager1.SetWaitFormCaption("Creating .CSV File")
            CreateDataTable(GridView1st, GetFileName)
            ShowInfoMsg("CSV File(s) are successfully generated.")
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

            Dim writer As TextWriter = New StreamWriter(txtDATPath.Text & "\" & Filename.ToString & ".csv")
            writer.WriteLine("SRS" & _
                        "," & txtCompanyTIN.Text.Trim & _
                        "," & txtCompanyBranch.Text.Trim & _
                        "," & CDate(dateAsOf.Text).ToString("MM/dd/yyyy"))

            Dim TotalBase, TotalEWT As Decimal
            For i As Integer = 0 To DevGrid.DataRowCount - 1
                writer.WriteLine("SRS" & _
                                "," & DevGrid.GetRowCellValue(i, "TIN").ToString() & _
                                "," & DevGrid.GetRowCellValue(i, "BRANCH CODE").ToString() & _
                                "," & CDate(dateAsOf.Text).ToString("MM/dd/yyyy") & _
                                "," & DevGrid.GetRowCellValue(i, "INDEX").ToString() & _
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
            'writer.WriteLine("CMAP" & _
            '          '"," & "C" & AlphalistType(cmbAlphalistType.SelectedIndex) & _
            '"," & txtCompanyTIN.Text.Trim & _
            '"," & txtCompanyBranch.Text.Trim & _
            '"," & Months(cmbQuarter.SelectedIndex, pMonth) & "/" & Trim(cmbYear.Text.Trim) & _
            '"," & TotalBase & _
            '"," & TotalEWT)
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

        Return txtCompanyTIN.Text & txtCompanyBranch.Text & Month & Day & Year & "SRS"
    End Function
    Private Sub OpenDATFolder()
        Dim result As DialogResult = MessageBox.Show("Do you want to open the CSV files folder?", ApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        If result = System.Windows.Forms.DialogResult.Yes Then
            Try
                Process.Start("explorer.exe", txtDATPath.Text)
            Catch ex As Exception
                ShowErrorMsg(ex.Message.ToString)
            End Try
        End If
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
        lblDetailsArea.Caption = ""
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
            Select Case XtraTabControl1.SelectedTabPageIndex
                Case 0
                    path = My.Settings.SAP_ExcelPath & "\" & GetFileName(1) & ".xlsx"
                    GridControl1st.ExportToXlsx(path)
            End Select
            Process.Start(path)
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        End Try

    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        My.Settings.SAP_DATPath = txtDATPath.Text
        My.Settings.Save()
        ShowInfoMsg(gSavedSucessPrompt)
    End Sub

    Private Sub SimpleButton2_Click(sender As Object, e As EventArgs) Handles SimpleButton2.Click
        My.Settings.SAP_ExcelPath = txtExcelPath.Text
        My.Settings.Save()
        ShowInfoMsg(gSavedSucessPrompt)
    End Sub
#End Region
    Private Sub MAP_Semi_Annual_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    
   
End Class