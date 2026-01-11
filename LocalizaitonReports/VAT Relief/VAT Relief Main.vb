Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraGrid.Columns
Imports System.IO
Imports DevExpress.XtraGrid.Views.Base

Public Class VAT_Relief_Main
#Region "Variables"
    Dim CurrentVATReliefType As LocalizationClass.VATReliefType
    Dim CurrentDateFrom, CurrentDateTo As Date
    Dim CurrentDataTblHeader, CurrentDataTblLines, CurrentOtherInfo As DataTable
    Dim DATFilename, DATFilePath, DATData As String
    Dim ShowFooter As Boolean
    Public fs As FileStream
    Dim sw As StreamWriter
    Dim sr As StreamReader
#End Region
#Region "Functions"
    Public Sub New(ByVal pVatReliefType As LocalizationClass.VATReliefType)
        InitializeComponent()
        CurrentVATReliefType = pVatReliefType
        Me.Text = Replace(pVatReliefType.ToString, "_", " ")
        InitMonthAndYear()
        ShowFooter = True
        EnableButtons(False)
        txtDATPath.Text = My.Settings.DATPath
        Me.Icon = My.Resources.Icon
        LayoutControlGroup5.Expanded = False
        GridControlOtherDetails.DataSource = Nothing

        If pVatReliefType = LocalizationClass.VATReliefType.Purchases Then
            LayoutControlItem6.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always
            txtNonCreditable.Text = 0
        Else
            LayoutControlItem6.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never
        End If

    End Sub
    Private Sub EnableButtons(ByVal pEnable As Boolean)
        BarButtonItem2.Enabled = pEnable
        BarButtonItem3.Enabled = pEnable
        BarButtonItem4.Enabled = pEnable
        BarButtonItem9.Enabled = pEnable
    End Sub
    Private Sub InitMonthAndYear()
        Dim strSQL As String = ""
        Dim dt As DataTable
        Dim clsDA As New clsDataAccess

        strSQL = "WITH months(MonthNumber,Month) AS"
        strSQL &= " ("
        strSQL &= " SELECT 1 ,DateName( month , DateAdd( month ,1, -1 ) )"
        strSQL &= " UNION ALL"
        strSQL &= " SELECT MonthNumber+1,DateName( month , DateAdd( month ,MonthNumber+1, -1 ) )"
        strSQL &= " FROM months"
        strSQL &= " WHERE MonthNumber < 12"
        strSQL &= " )"
        strSQL &= " select * from months"
        dt = clsDA.ExecuteQuery(strSQL).Tables(0)
        cmbMonth.Properties.SearchMode = SearchMode.OnlyInPopup
        cmbMonth.Properties.HeaderClickMode = HeaderClickMode.AutoSearch
        cmbMonth.Properties.Columns.Add(New DevExpress.XtraEditors.Controls.LookUpColumnInfo("MonthNumber"))
        cmbMonth.Properties.Columns.Add(New DevExpress.XtraEditors.Controls.LookUpColumnInfo("Month"))
        cmbMonth.Properties.DataSource = dt
        cmbMonth.Properties.DisplayMember = "Month"
        cmbMonth.Properties.ValueMember = "MonthNumber"
        cmbMonth.Properties.Columns("MonthNumber").Visible = False

        strSQL = "with yearlist as "
        strSQL &= " ("
        strSQL &= "  select (DATEPART(Year,getdate())-10) as [Year]"
        strSQL &= " union all"
        strSQL &= " select yl.year + 1 as [Year]"
        strSQL &= " from yearlist yl"
        strSQL &= " where yl.[Year] + 1 <= Year(GetDate())"
        strSQL &= " )"
        strSQL &= " select RTRIM(Year) [Year] from yearlist order by Year desc"
        dt = clsDA.ExecuteQuery(strSQL).Tables(0)
        cmbYear.Properties.DataSource = dt
        cmbYear.Properties.DisplayMember = "Year"
        cmbYear.Properties.ValueMember = "Year"
    End Sub
    Public Sub GenerateFileName(ByVal pTINOfOwner As String, ByVal myType As String, ByVal myDateFrom As Date)
        DATFilename = Trim(pTINOfOwner)
        DATFilename = DATFilename & myType
        DATFilename = DATFilename & Month(myDateFrom).ToString("00")
        DATFilename = DATFilename & Year(myDateFrom).ToString("0000")
        DATFilename = DATFilename & ".dat"
    End Sub

    Public Function GenerateFileNameExcel(ByVal pTINOfOwner As String, ByVal myType As String, ByVal myDateFrom As Date)
        Dim FileName As String = ""
        FileName = Trim(pTINOfOwner)
        FileName = FileName & myType
        FileName = FileName & Month(myDateFrom).ToString("00")
        FileName = FileName & Year(myDateFrom).ToString("0000")
        Return FileName
    End Function

    Public Sub CreateFile(ByVal FileName As String)
        DATFilePath = txtDATPath.Text
        If Not System.IO.Directory.Exists(DATFilePath) Then
            System.IO.Directory.CreateDirectory(DATFilePath)
        End If
        fs = New FileStream(DATFilePath & "\" & FileName, FileMode.Create, FileAccess.Write)
        sw = New StreamWriter(fs)
    End Sub
    Public Sub CloseFile()
        sw.Close()
        sw.Dispose()
        fs.Dispose()
    End Sub
    Public Function FormatData(ByVal dr As DataRow, ByVal colName As String) As String
        Dim strReturn As String
        Select Case colName
            Case "TaxableMonth", "Assessment Date", "Date of VAT Payment", "Taxable Month"
                strReturn = Format(CDate(dr(colName)), "MM/dd/yyyy")
            Case "TINofOwner", "TINofVendor", "TINofSupplier", "RegisteredName", "LastName", "FirstName", "MiddleName", "TradeName", "Address1", "Address2", "RDOCode" _
                 , "Company TIN", "Company Name", "Import Entry Number", "RDO Code"
                strReturn = Trim(CStr(dr(colName)))
                strReturn = Replace(strReturn, "&", "/")
                Dim i As Integer
                Dim strspcchar As String = "!@#$%^*()_=+}{';[]"":?><.,"
                Dim strspcchar1 As String = "Ññ"
                Dim strspcchar2 As String = "Nn"
                For i = 1 To Len(strspcchar)
                    strReturn = Replace(strReturn, Mid(strspcchar, i, 1), "")
                    strReturn = Replace(strReturn, Mid(strspcchar1, i, 1), Mid(strspcchar2, i, 1))
                Next
                If colName = "RDOCode" Or colName = "RDO Code" Then
                    strReturn = Format(CInt(strReturn), "000")
                End If
            Case "ExemptPurchases", "ZeroRatedPurchases", "TaxablePurchases", "Services", "GoodsOtherThanCapitalGoods", "InputTax", "CreditableInputTax", "ExemptSales", "ZeroRatedSales", "TaxableSales", "OutputTax", "CapitalGoods" _
                , "Total Landed Cost", "Dutiable Value", "All Charges Before Release", "Exempt Amount", "Taxable Goods", "VAT Amount" _
                , "Total Dutiable Value", "Total All Charges Before Release", "Total Exempt", "Total Taxable Goods", "Total VAT Amount"
                'If InStr(CStr(dr(colName)), ".00") <> 0 Then
                '    strReturn = Left(Trim(CStr(dr(colName))), Len(Trim(CStr(dr(colName)))) - 3)
                If IsDBNull(dr(colName)) Then
                    strReturn = "0"
                ElseIf dr(colName) = 0 Then
                    strReturn = "0"
                Else
                    strReturn = Trim(CStr(dr(colName)))
                End If
            Case Else
                strReturn = Trim(CStr(dr(colName)))
        End Select
        Return strReturn
    End Function

    'Private Sub GridViewOtherDetails_CustomColumnDisplayText(ByVal sender As Object, ByVal e As CustomColumnDisplayTextEventArgs) Handles GridViewOtherDetails.CustomColumnDisplayText
    '    Dim CurrentColumnList() As String = {"Exempt Purchases", "Zero Rated Purchases", "Services", "Capital Goods", "Goods Other Than Capital Goods", "Input Tax"}
    '    If CurrentColumnList.Contains(e.Column.FieldName) Then
    '        If Decimal.Parse(IIf(IsDBNull(e.Value), 0, e.Value)) = 0 Then
    '            e.DisplayText = "0.00"
    '        End If
    '    End If
    'End Sub


    'Dim CurrExempt, CurZeroRated, CurrServices, CurrCapitalGoods, CurrGoodsOther, CurrInputTax As Decimal
    '            CurrExempt = Decimal.Parse(GridViewOtherDetails.GetRowCellValue(i, "Exempt Purchases").ToString())
    '            CurZeroRated = Decimal.Parse(GridViewOtherDetails.GetRowCellValue(i, "Zero Rated Purchases").ToString())
    '            CurrServices = Decimal.Parse(GridViewOtherDetails.GetRowCellValue(i, "Services").ToString())
    '            CurrCapitalGoods = Decimal.Parse(GridViewOtherDetails.GetRowCellValue(i, "Capital Goods").ToString())
    '            CurrGoodsOther = Decimal.Parse(GridViewOtherDetails.GetRowCellValue(i, "Goods Other Than Capital Goods").ToString())
    '            CurrInputTax = Decimal.Parse(GridViewOtherDetails.GetRowCellValue(i, "Input Tax").ToString())



#End Region

#Region "Purchases Functions"
    Private Sub ExtractData_Purchase()
        Dim ClsDa As New clsDataAccess
        Dim Index As Integer
        Dim SummaryColumn() As String
        Try
            ClsDa.BeginUseDynamicsDB(False)
            EnableButtons(True)
            SplashScreenManager1.ShowWaitForm()
            SplashScreenManager1.SetWaitFormCaption("Extracting Purchases Data")
            gStrSql = "EXEC " & LoggedCompanyID & "..[IISILOC_VATRELIEF_Purchases] '" & LoggedCompanyID & "', '" & LoggedMachineName & "' ,'" & CurrentDateFrom & "','" & CurrentDateTo & "'    "
            ClsDa.ExecuteNonQuery(gStrSql)

            'Header
            gStrSql = "SELECT RecordType" '0
            gStrSql &= " ,TransactionType" '1
            gStrSql &= " ,CAST(REPLACE(TINofOwner,'-','') as char(9)) TINofOwner" '2
            gStrSql &= " ,RegisteredName" '3
            gStrSql &= " ,LastName" '4
            gStrSql &= " ,FirstName" '5
            gStrSql &= " ,MiddleName" '6
            gStrSql &= " ,TradeName" '7
            gStrSql &= " ,Address1" '8
            gStrSql &= " ,Address2" '9
            gStrSql &= " ,ExemptPurchases" '10
            gStrSql &= " ,ZeroRatedPurchases" '11
            gStrSql &= " ,Services" '12
            gStrSql &= " ,CapitalGoods" '13
            gStrSql &= " ,OtherthanCapitalGoods GoodsOtherThanCapitalGoods" '14
            gStrSql &= " ,InputTax" '15
            gStrSql &= " ,0 CreditableInputTax" '16
            gStrSql &= " ," & txtNonCreditable.Text.Trim & " NonCreditableInputTax" '17
            gStrSql &= " ,RDOCode" '18
            gStrSql &= " ,TaxableMonth  " '19
            gStrSql &= " ,(SELECT MONTH(MAX(LSTFSCDY)) FROM SY40101) as [End of Fiscal Month] " '20
            gStrSql &= " FROM " + LoggedCompanyID + "..IISILOC_VATRELIEF_PurchasesHeader where ExemptPurchases +  ZeroRatedPurchases + InputTax <> 0 AND MachineName = '" & LoggedMachineName & "' "
            CurrentDataTblHeader = ClsDa.ExecuteQuery(gStrSql).Tables(0)
            GridControlHeader.DataSource = CurrentDataTblHeader
            For i = 0 To CurrentDataTblHeader.Rows.Count - 1
                For x = 0 To CurrentDataTblHeader.Rows(i).ItemArray.Length - 1
                    If Trim(CurrentDataTblHeader.Rows(i).Item("TINofOwner")) = "" Then
                        CurrentDataTblHeader.Rows(i).SetColumnError("TINofOwner", "TIN of Owner is empty")
                    End If
                    If Trim(CurrentDataTblHeader.Rows(i).Item("Address1")) = "" Then
                        CurrentDataTblHeader.Rows(i).SetColumnError("Address1", "Must Have 1 Address")
                    End If
                Next
            Next
            ResetGridColumns()
            RecomputeCreditable()
            GridLeftAlignColumn = {"RegisteredName", "LastName", "MiddleName", "TradeName", "Address1", "Address2"}
            GridCurrencyColumn = {"ExemptPurchases", "ZeroRatedPurchases", "Services", "CapitalGoods", "GoodsOtherThanCapitalGoods", "InputTax", "CreditableInputTax", "NonCreditableInputTax"}
            SetDevExpressGrid(GridViewHeader)

            If GridViewHeader.RowCount = 0 Then
                ShowErrorMsg("No record(s) found!")
                EnableButtons(False)
            Else
                'Lines
                gStrSql = "SELECT RecordType" '0
                gStrSql &= " ,TransactionType" '1
                gStrSql &= " ,CAST(REPLACE(TINofVendor,'-','') as char(9)) TINofVendor" '2
                gStrSql &= " ,[BranchCode]" '3
                gStrSql &= " ,RegisteredName" '3
                gStrSql &= " ,LastName" '4
                gStrSql &= " ,FirstName" '5
                gStrSql &= " ,MiddleName" '6
                gStrSql &= " ,Address1" '7
                gStrSql &= " ,Address2" '8
                gStrSql &= " ,SUM(ExemptPurchases) ExemptPurchases" '9
                gStrSql &= " ,SUM(ZeroRatedPurchases) ZeroRatedPurchases" '10
                gStrSql &= " ,SUM(Services) Services" '11
                gStrSql &= " ,SUM(CapitalGoods) CapitalGoods" '12
                gStrSql &= " ,SUM(GoodsOtherThanCapitalGoods) GoodsOtherThanCapitalGoods" '13
                gStrSql &= " ,SUM(InputTax) InputTax" '14
                gStrSql &= " ,CAST(REPLACE(TINofOwner,'-','') as char(9)) TINofOwner" '15
                gStrSql &= " ,TaxableMonth " '16
                gStrSql &= " FROM  " & LoggedCompanyID & "..IISILOC_VATRELIEF_PurchasesDetail "
                gStrSql &= " WHERE MachineName = '" & LoggedMachineName & "'"
                gStrSql &= " GROUP BY RecordType,TransactionType,TINofVendor,BranchCode,RegisteredName, LastName, FirstName, MiddleName, Address1, Address2,TINofOwner,TaxableMonth  "
                gStrSql &= " HAVING SUM(GoodsOtherThanCapitalGoods) + SUM(Services) + SUM(ZeroRatedPurchases) + SUM(CapitalGoods) + SUM(ExemptPurchases) + sum(InputTax) <> 0"
                CurrentDataTblLines = ClsDa.ExecuteQuery(gStrSql).Tables(0)
                For i = 0 To CurrentDataTblLines.Rows.Count - 1
                    For x = 0 To CurrentDataTblLines.Rows(i).ItemArray.Length - 1
                        If Trim(CurrentDataTblLines.Rows(i).Item("TINofVendor")) = "" Then
                            CurrentDataTblLines.Rows(i).SetColumnError("TINofVendor", "TIN of Vendor is empty")
                        End If
                    Next
                Next
                GridControlDetails.DataSource = CurrentDataTblLines

                ResetGridColumns()
                GridLeftAlignColumn = {"RegisteredName", "LastName", "MiddleName", "Address1", "Address2"}
                GridCurrencyColumn = {"ExemptPurchases", "ZeroRatedPurchases", "Services", "CapitalGoods", "GoodsOtherThanCapitalGoods", "InputTax"}
                GridNotPrintableColumn = {"RecordType", "TransactionType", "TINofOwner", "TaxableMonth"}
                SetDevExpressGrid(GridViewDetails)


                'If ShowFooter Then
                '    SummaryColumn = {"ExemptPurchases", "ZeroRatedPurchases", "Services", "CapitalGoods", "GoodsOtherThanCapitalGoods", "InputTax"}
                '    For Each SumCol As String In SummaryColumn
                '        GridViewDetails.Columns(SumCol).Summary.Add(DevExpress.Data.SummaryItemType.Sum, SumCol, "{0:n2}")
                '    Next
                'End If
                'GridViewDetails.BestFitColumns()

                If CurrentDataTblHeader.HasErrors Or CurrentDataTblLines.HasErrors Then
                    ShowErrorMsg("Some record(s) has/have error(s)!")
                    EnableButtons(False)
                End If
                LayoutControlGroup5.Expanded = False
                LayoutControlGroup3.Expanded = True
            End If
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        Finally
            ShowFooter = False
            SplashScreenManager1.CloseWaitForm()
        End Try
    End Sub
    Private Sub GenerateDAT_Purchases()
        Try
            SplashScreenManager1.ShowWaitForm()
            SplashScreenManager1.SetWaitFormCaption("Generating .DAT File")
            For Each drH As DataRow In CurrentDataTblHeader.Rows
                GenerateFileName(Trim(drH("TINofOwner")), "P", CurrentDateFrom)
                CreateFile(DATFilename)
                DATData = ""
                For Each columnHead As DataColumn In CurrentDataTblHeader.Columns
                    DATData = DATData & FormatData(drH, columnHead.ColumnName) & ","
                Next
                DATData = DATData.Substring(0, Len(DATData) - 1)
                sw.WriteLine(DATData)
            Next
            For Each drLine As DataRow In CurrentDataTblLines.Rows
                DATData = ""
                For Each columnLine As DataColumn In CurrentDataTblLines.Columns
                    If columnLine.ColumnName <> "BranchCode" Then
                        DATData = DATData & FormatData(drLine, columnLine.ColumnName) & ","
                    End If
                Next
                DATData = DATData.Substring(0, Len(DATData) - 1)
                sw.WriteLine(DATData)
            Next
            CloseFile()
            ShowInfoMsg("The system successfully generated BIR Purchases file for the month of " & cmbMonth.Text & " " & cmbYear.Text & vbCrLf & "File Location: " & DATFilePath & "\" & DATFilename)
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        Finally
            SplashScreenManager1.CloseWaitForm()
        End Try

    End Sub

    Private Sub ImportOther_Purchases()
        UpdateZeroValue()
        ResetGridColumns()
        GridCurrencyColumn = {"Exempt Purchases", "Zero Rated Purchases", "Services", "Capital Goods", "Goods Other Than Capital Goods", "Input Tax"}
        SetDevExpressGrid(GridViewOtherDetails)
        BarButtonItem9.Enabled = ValidateOtherInfoData()
    End Sub


    Private Sub MergeData_Purchases()
        Try
            SplashScreenManager1.ShowWaitForm()
            SplashScreenManager1.SetWaitFormCaption("Merging Purchases Data")
            For i As Integer = 0 To GridViewOtherDetails.DataRowCount - 1
                Dim CurrTINofVendor, CurrBranhCode, CurrRegName, CurrLName, CurrFname, CurrMname, CurrAdd1, CurrAdd2, CurrTinOfOwnder, CurrTaxableMonth As String
                CurrTINofVendor = GridViewOtherDetails.GetRowCellValue(i, "TI Nof Vendor").ToString()
                CurrBranhCode = GridViewOtherDetails.GetRowCellValue(i, "Branch Code").ToString()
                CurrentVendorTIN = CurrTINofVendor
                CurrentVendorBranchCode = CurrBranhCode
                CurrRegName = CompareVendorInfo(GridViewOtherDetails.GetRowCellValue(i, "Registered Name").ToString(), "Name")
                CurrLName = CompareVendorInfo(GridViewOtherDetails.GetRowCellValue(i, "Last Name").ToString(), "Last Name")
                CurrFname = CompareVendorInfo(GridViewOtherDetails.GetRowCellValue(i, "First Name").ToString(), "First Name")
                CurrMname = CompareVendorInfo(GridViewOtherDetails.GetRowCellValue(i, "Middle Name").ToString(), "Middle Name")
                CurrAdd1 = CompareVendorInfo(GridViewOtherDetails.GetRowCellValue(i, "Address1").ToString(), "Address 1")
                CurrAdd2 = CompareVendorInfo(GridViewOtherDetails.GetRowCellValue(i, "Address2").ToString(), "Address 2")
                'CurrTinOfOwnder = GridViewOtherDetails.GetRowCellValue(i, "TI Nof Owner").ToString()
                'CurrTaxableMonth = GridViewOtherDetails.GetRowCellValue(i, "Taxable Month").ToString()

                Dim VendorData() As String
                VendorData = {CurrRegName, CurrLName, CurrFname, CurrMname, CurrAdd1, CurrAdd2}
                UpdateVendorInfo(VendorData)

                Dim CurrExempt, CurZeroRated, CurrServices, CurrCapitalGoods, CurrGoodsOther, CurrInputTax As Decimal
                CurrExempt = Decimal.Parse(GridViewOtherDetails.GetRowCellValue(i, "Exempt Purchases").ToString())
                CurZeroRated = Decimal.Parse(GridViewOtherDetails.GetRowCellValue(i, "Zero Rated Purchases").ToString())
                CurrServices = Decimal.Parse(GridViewOtherDetails.GetRowCellValue(i, "Services").ToString())
                CurrCapitalGoods = Decimal.Parse(GridViewOtherDetails.GetRowCellValue(i, "Capital Goods").ToString())
                CurrGoodsOther = Decimal.Parse(GridViewOtherDetails.GetRowCellValue(i, "Goods Other Than Capital Goods").ToString())
                CurrInputTax = Decimal.Parse(GridViewOtherDetails.GetRowCellValue(i, "Input Tax").ToString())

                Dim SelectQuery As String
                SelectQuery = "TINofVendor = '" & CurrTINofVendor & "'"
                SelectQuery &= " AND BranchCode = '" & CurrBranhCode & "'"
                SelectQuery &= " AND RegisteredName = '" & CurrRegName & "'"
                SelectQuery &= " AND LastName = '" & CurrLName & "'"
                SelectQuery &= " AND FirstName = '" & CurrFname & "'"
                SelectQuery &= " AND MiddleName = '" & CurrMname & "'"
                SelectQuery &= " AND Address1 = '" & CurrAdd1 & "'"
                SelectQuery &= " AND Address2 = '" & CurrAdd2 & "'"
                'SelectQuery &= " AND TINofOwner = '" & CurrTinOfOwnder & "'"
                'SelectQuery &= " AND TaxableMonth = '" & CurrTaxableMonth & "'"
                Dim result() As DataRow = CurrentDataTblLines.Select(SelectQuery)
                If result.Count > 0 Then
                    For Each row As DataRow In result
                        row("ExemptPurchases") += CurrExempt
                        row("ZeroRatedPurchases") += CurZeroRated
                        row("Services") += CurrServices
                        row("CapitalGoods") += CurrCapitalGoods
                        row("GoodsOtherThanCapitalGoods") += CurrGoodsOther
                        row("InputTax") += CurrInputTax
                    Next
                Else
                    Dim NewRow As DataRow = CurrentDataTblLines.NewRow
                    NewRow("RecordType") = CurrentDataTblLines.Rows(0).Item("RecordType").ToString
                    NewRow("TransactionType") = CurrentDataTblLines.Rows(0).Item("TransactionType").ToString
                    NewRow("TINofVendor") = CurrTINofVendor
                    NewRow("BranchCode") = CurrBranhCode
                    NewRow("RegisteredName") = CurrRegName
                    NewRow("LastName") = CurrLName
                    NewRow("FirstName") = CurrFname
                    NewRow("MiddleName") = CurrMname
                    NewRow("Address1") = CurrAdd1
                    NewRow("Address2") = CurrAdd2
                    NewRow("ExemptPurchases") = CurrExempt
                    NewRow("ZeroRatedPurchases") = CurZeroRated
                    NewRow("Services") = CurrServices
                    NewRow("CapitalGoods") = CurrCapitalGoods
                    NewRow("GoodsOtherThanCapitalGoods") = CurrGoodsOther
                    NewRow("InputTax") = CurrInputTax
                    NewRow("TINofOwner") = CurrentDataTblLines.Rows(0).Item("TINofOwner").ToString
                    NewRow("TaxableMonth") = CurrentDataTblLines.Rows(0).Item("TaxableMonth").ToString
                    CurrentDataTblLines.Rows.Add(NewRow)
                End If
            Next
            RecomputeHeader_Purchases()
            GridControlOtherDetails.DataSource = Nothing
            LayoutControlGroup5.Expanded = False
            LayoutControlGroup3.Expanded = True
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        Finally
            SplashScreenManager1.CloseWaitForm()
            GridViewDetails.BestFitColumns()
        End Try
    End Sub


    Private Sub RecomputeCreditable()
        CurrentDataTblHeader.Rows(0).Item("CreditableInputTax") = Decimal.Parse(CurrentDataTblHeader.Rows(0).Item("InputTax").ToString) - Decimal.Parse(CurrentDataTblHeader.Rows(0).Item("NonCreditableInputTax").ToString)
    End Sub

    Private Sub RecomputeHeader_Purchases()
        Dim ResetAmount As Boolean = True
        Dim result() As DataRow = CurrentDataTblHeader.Select()
        If result.Count > 0 Then
            For Each row As DataRow In result
                If ResetAmount Then
                    row("ExemptPurchases") = 0
                    row("ZeroRatedPurchases") = 0
                    row("Services") = 0
                    row("CapitalGoods") = 0
                    row("GoodsOtherThanCapitalGoods") = 0
                    row("InputTax") = 0
                    row("CreditableInputTax") = 0
                    ResetAmount = False
                End If
                For i As Integer = 0 To GridViewDetails.DataRowCount - 1
                    row("ExemptPurchases") += Decimal.Parse(GridViewDetails.GetRowCellValue(i, "ExemptPurchases").ToString())
                    row("ZeroRatedPurchases") += Decimal.Parse(GridViewDetails.GetRowCellValue(i, "ZeroRatedPurchases").ToString())
                    row("Services") += Decimal.Parse(GridViewDetails.GetRowCellValue(i, "Services").ToString())
                    row("CapitalGoods") += Decimal.Parse(GridViewDetails.GetRowCellValue(i, "CapitalGoods").ToString())
                    row("GoodsOtherThanCapitalGoods") += Decimal.Parse(GridViewDetails.GetRowCellValue(i, "GoodsOtherThanCapitalGoods").ToString())
                    row("InputTax") += Decimal.Parse(GridViewDetails.GetRowCellValue(i, "InputTax").ToString())
                    row("CreditableInputTax") += Decimal.Parse(GridViewDetails.GetRowCellValue(i, "InputTax").ToString())
                Next

            Next
            RecomputeCreditable()
        End If
    End Sub


#End Region

#Region "Sales Functions"
    Private Sub ExtractData_Sales()
        Dim ClsDa As New clsDataAccess
        Dim Index As Integer
        Dim SummaryColumn() As String
        Try
            ClsDa.BeginUseDynamicsDB(False)
            EnableButtons(True)
            SplashScreenManager1.ShowWaitForm()
            SplashScreenManager1.SetWaitFormCaption("Extracting Sales Data")
            gStrSql = "EXEC " & LoggedCompanyID & "..[IISILOC_VATRELIEF_Sales] '" & LoggedCompanyID & "', '" & LoggedMachineName & "' ,'" & CurrentDateFrom & "','" & CurrentDateTo & "'    "
            ClsDa.ExecuteNonQuery(gStrSql)

            'Header
            gStrSql = "SELECT RecordType" '0
            gStrSql &= " ,TransactionType" '1
            gStrSql &= " ,CAST(REPLACE(TINofOwner,'-','') as char(9)) TINofOwner" '2
            gStrSql &= " ,RegisteredName" '3
            gStrSql &= " ,LastName" '4
            gStrSql &= " ,FirstName" '5
            gStrSql &= " ,MiddleName" '6
            gStrSql &= " ,TradeName" '7
            gStrSql &= " ,Address1" '8
            gStrSql &= " ,Address2" '9
            gStrSql &= " ,ExemptSales" '10
            gStrSql &= " ,ZeroRatedSales" '11
            gStrSql &= " ,TaxableSales" '12
            gStrSql &= " ,OutputTax" '13
            gStrSql &= " ,RDOCode" '14
            gStrSql &= " ,TaxableMonth  " '19
            gStrSql &= " ,(SELECT MONTH(MAX(LSTFSCDY)) FROM SY40101) [End of Fiscal Month]" '15
            gStrSql &= " FROM " + LoggedCompanyID + "..IISILOC_VATRELIEF_SalesHeader where (ZEroRatedSales + TaxableSales + ExemptSales + OutputTax) <> 0 AND MachineName = '" & LoggedMachineName & "' "
            CurrentDataTblHeader = ClsDa.ExecuteQuery(gStrSql).Tables(0)
            For i = 0 To CurrentDataTblHeader.Rows.Count - 1
                For x = 0 To CurrentDataTblHeader.Rows(i).ItemArray.Length - 1
                    If Trim(CurrentDataTblHeader.Rows(i).Item("TINofOwner")) = "" Then
                        CurrentDataTblHeader.Rows(i).SetColumnError("TINofOwner", "TIN of Owner is empty")
                    End If
                    If Trim(CurrentDataTblHeader.Rows(i).Item("Address1")) = "" Then
                        CurrentDataTblHeader.Rows(i).SetColumnError("Address1", "Must Have 1 Address")
                    End If
                Next
            Next
            GridControlHeader.DataSource = CurrentDataTblHeader
            ResetGridColumns()
            GridLeftAlignColumn = {"RegisteredName", "LastName", "MiddleName", "TradeName", "Address1", "Address2"}
            GridCurrencyColumn = {"ExemptSales", "ZeroRatedSales", "TaxableSales", "OutputTax"}
            SetDevExpressGrid(GridViewHeader)


            If GridViewHeader.RowCount = 0 Then
                ShowErrorMsg("No record(s) found!")
                EnableButtons(False)
            Else
                'Lines
                gStrSql = "SELECT RecordType" '0
                gStrSql &= " ,TransactionType" '1
                gStrSql &= " ,CAST(REPLACE(TINofCustomer,'-','') as char(9)) TINofCustomer" '2
                gStrSql &= " ,RegisteredName" '3
                gStrSql &= " ,LastName" '4
                gStrSql &= " ,FirstName" '5
                gStrSql &= " ,MiddleName" '6
                gStrSql &= " ,Address1" '7
                gStrSql &= " ,Address2" '8
                gStrSql &= " ,SUM(ExemptSales) ExemptSales" '9
                gStrSql &= " ,SUM(ZeroRatedSales) ZeroRatedSales" '10
                gStrSql &= " ,SUM(TaxableSales) TaxableSales" '11
                gStrSql &= " ,SUM(OutputTax) OutputTax" '12
                gStrSql &= " ,CAST(REPLACE(TINofOwner,'-','') as char(9)) TINofOwner" '13
                gStrSql &= " ,TaxableMonth " '14
                gStrSql &= " FROM  " & LoggedCompanyID & "..IISILOC_VATRELIEF_SalesDetail "
                gStrSql &= " WHERE MachineName = '" & LoggedMachineName & "'"
                gStrSql &= " GROUP BY RecordType,TransactionType,TINofCustomer,RegisteredName, LastName, FirstName, MiddleName, Address1, Address2,TINofOwner,TaxableMonth  "
                gStrSql &= " HAVING (SUM(ExemptSales) + SUM(ZeroRatedSales) + SUM(TaxableSales) + sum(OutputTax)) <> 0"
                CurrentDataTblLines = ClsDa.ExecuteQuery(gStrSql).Tables(0)
                GridControlDetails.DataSource = CurrentDataTblLines
                'For i = 0 To CurrentDataTblLines.Rows.Count - 1
                '    For x = 0 To CurrentDataTblLines.Rows(i).ItemArray.Length - 1
                '        If Trim(CurrentDataTblLines.Rows(i).Item("TINofCustomer")) = "" Then
                '            CurrentDataTblLines.Rows(i).SetColumnError("TINofCustomer", "TIN of Customer is empty")
                '        End If
                '    Next
                'Next

                ResetGridColumns()
                GridLeftAlignColumn = {"RegisteredName", "LastName", "MiddleName", "Address1", "Address2"}
                GridCurrencyColumn = {"ExemptSales", "ZeroRatedSales", "TaxableSales", "OutputTax"}
                GridNotPrintableColumn = {"RecordType", "TransactionType", "TINofOwner", "TaxableMonth"}
                SetDevExpressGrid(GridViewDetails)

                'If ShowFooter Then
                '    SummaryColumn = {"ExemptSales", "ZeroRatedSales", "TaxableSales", "OutputTax"}
                '    For Each SumCol As String In SummaryColumn
                '        GridViewDetails.Columns(SumCol).Summary.Add(DevExpress.Data.SummaryItemType.Sum, SumCol, "{0:n2}")
                '    Next
                'End If
                GridViewDetails.BestFitColumns()

                If CurrentDataTblHeader.HasErrors Or CurrentDataTblLines.HasErrors Then
                    ShowErrorMsg("Some record(s) has/have error(s)!")
                    EnableButtons(False)
                End If
            End If
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        Finally
            ShowFooter = False
            SplashScreenManager1.CloseWaitForm()
        End Try
    End Sub
    Private Sub GenerateDAT_Sales()
        Try
            SplashScreenManager1.ShowWaitForm()
            SplashScreenManager1.SetWaitFormCaption("Generating .DAT File")
            For Each drH As DataRow In CurrentDataTblHeader.Rows
                GenerateFileName(Trim(drH("TINofOwner")), "S", CurrentDateFrom)
                CreateFile(DATFilename)
                DATData = ""
                For Each columnHead As DataColumn In CurrentDataTblHeader.Columns
                    DATData = DATData & FormatData(drH, columnHead.ColumnName) & ","
                Next
                DATData = DATData.Substring(0, Len(DATData) - 1)
                sw.WriteLine(DATData)
            Next
            For Each drLine As DataRow In CurrentDataTblLines.Rows
                DATData = ""
                For Each columnLine As DataColumn In CurrentDataTblLines.Columns
                    DATData = DATData & FormatData(drLine, columnLine.ColumnName) & ","
                Next
                DATData = DATData.Substring(0, Len(DATData) - 1)
                sw.WriteLine(DATData)
            Next
            CloseFile()
            ShowInfoMsg("The system successfully generated BIR Purchases file for the month of " & cmbMonth.Text & " " & cmbYear.Text & vbCrLf & "File Location: " & DATFilePath & "\" & DATFilename)
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        Finally
            SplashScreenManager1.CloseWaitForm()
        End Try

    End Sub

    Private Sub ImportOther_Sales()
        UpdateZeroValue()
        ResetGridColumns()
        GridCurrencyColumn = {"Exempt Sales", "Zero Rated Sales", "Taxable Sales", "Output Tax"}
        SetDevExpressGrid(GridViewOtherDetails)
    End Sub

    Private Sub MergeData_Sales()
        Try
            SplashScreenManager1.ShowWaitForm()
            SplashScreenManager1.SetWaitFormCaption("Merging Sales Data")
            For i As Integer = 0 To GridViewOtherDetails.DataRowCount - 1
                Dim CurrTINofCust, CurrRegName, CurrLName, CurrFname, CurrMname, CurrAdd1, CurrAdd2 As String
                CurrTINofCust = GridViewOtherDetails.GetRowCellValue(i, "TI Nof Customer").ToString()
                CurrRegName = GridViewOtherDetails.GetRowCellValue(i, "Registered Name").ToString()
                CurrLName = GridViewOtherDetails.GetRowCellValue(i, "Last Name").ToString()
                CurrFname = GridViewOtherDetails.GetRowCellValue(i, "First Name").ToString()
                CurrMname = GridViewOtherDetails.GetRowCellValue(i, "Middle Name").ToString()
                CurrAdd1 = GridViewOtherDetails.GetRowCellValue(i, "Address1").ToString()
                CurrAdd2 = GridViewOtherDetails.GetRowCellValue(i, "Address2").ToString()

                Dim CurrExempt, CurZeroRated, CurrTaxable, CurrOutputTax As Decimal
                CurrExempt = Decimal.Parse(GridViewOtherDetails.GetRowCellValue(i, "Exempt Sales").ToString())
                CurZeroRated = Decimal.Parse(GridViewOtherDetails.GetRowCellValue(i, "Zero Rated Sales").ToString())
                CurrTaxable = Decimal.Parse(GridViewOtherDetails.GetRowCellValue(i, "Taxable Sales").ToString())
                CurrOutputTax = Decimal.Parse(GridViewOtherDetails.GetRowCellValue(i, "Output Tax").ToString())
                
                Dim SelectQuery As String
                SelectQuery = "TINofCustomer = '" & CurrTINofCust & "'"
                SelectQuery &= " AND RegisteredName = '" & CurrRegName & "'"
                SelectQuery &= " AND LastName = '" & CurrLName & "'"
                SelectQuery &= " AND FirstName = '" & CurrFname & "'"
                SelectQuery &= " AND MiddleName = '" & CurrMname & "'"
                SelectQuery &= " AND Address1 = '" & CurrAdd1 & "'"
                SelectQuery &= " AND Address2 = '" & CurrAdd2 & "'"
                Dim result() As DataRow = CurrentDataTblLines.Select(SelectQuery)
                If result.Count > 0 Then
                    For Each row As DataRow In result
                        row("ExemptSales") += CurrExempt
                        row("ZeroRatedSales") += CurZeroRated
                        row("TaxableSales") += CurrTaxable
                        row("OutputTax") += CurrOutputTax
                    Next
                Else
                    Dim NewRow As DataRow = CurrentDataTblLines.NewRow
                    NewRow("RecordType") = CurrentDataTblLines.Rows(0).Item("RecordType").ToString
                    NewRow("TransactionType") = CurrentDataTblLines.Rows(0).Item("TransactionType").ToString
                    NewRow("TINofCustomer") = CurrTINofCust
                    NewRow("RegisteredName") = CurrRegName
                    NewRow("LastName") = CurrLName
                    NewRow("FirstName") = CurrFname
                    NewRow("MiddleName") = CurrMname
                    NewRow("Address1") = CurrAdd1
                    NewRow("Address2") = CurrAdd2
                    NewRow("ExemptSales") = CurrExempt
                    NewRow("ZeroRatedSales") = CurZeroRated
                    NewRow("TaxableSales") = CurrTaxable
                    NewRow("OutputTax") = CurrOutputTax
                    NewRow("TINofOwner") = CurrentDataTblLines.Rows(0).Item("TINofOwner").ToString
                    NewRow("TaxableMonth") = CurrentDataTblLines.Rows(0).Item("TaxableMonth").ToString
                    CurrentDataTblLines.Rows.Add(NewRow)
                End If
            Next
            RecomputeHeader_Sales()
            GridControlOtherDetails.DataSource = Nothing
            LayoutControlGroup5.Expanded = False
            LayoutControlGroup3.Expanded = True
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        Finally
            SplashScreenManager1.CloseWaitForm()
            GridViewDetails.BestFitColumns()
        End Try
    End Sub

    Private Sub RecomputeHeader_Sales()
        Dim ResetAmount As Boolean = True
        Dim result() As DataRow = CurrentDataTblHeader.Select()
        If result.Count > 0 Then
            For Each row As DataRow In result
                If ResetAmount Then
                    row("ExemptSales") = 0
                    row("ZeroRatedSales") = 0
                    row("TaxableSales") = 0
                    row("OutputTax") = 0
                    ResetAmount = False
                End If
                For i As Integer = 0 To GridViewDetails.DataRowCount - 1
                    row("ExemptSales") += Decimal.Parse(GridViewDetails.GetRowCellValue(i, "ExemptSales").ToString())
                    row("ZeroRatedSales") += Decimal.Parse(GridViewDetails.GetRowCellValue(i, "ZeroRatedSales").ToString())
                    row("TaxableSales") += Decimal.Parse(GridViewDetails.GetRowCellValue(i, "TaxableSales").ToString())
                    row("OutputTax") += Decimal.Parse(GridViewDetails.GetRowCellValue(i, "OutputTax").ToString())
                Next

            Next
        End If
    End Sub
#End Region

#Region "Importation Functions"
    Private Sub ExtractData_Importation()
        Dim ClsDa As New clsDataAccess
        Dim Index As Integer
        Dim SummaryColumn() As String
        Try
            ClsDa.BeginUseDynamicsDB(False)
            EnableButtons(True)
            SplashScreenManager1.ShowWaitForm()
            SplashScreenManager1.SetWaitFormCaption("Extracting Importation Data")
            gStrSql = "EXEC " & LoggedCompanyID & "..[IISILOC_VATRELIEF_Importation] '" & LoggedCompanyID & "', '" & LoggedMachineName & "' ,'" & CurrentDateFrom & "','" & CurrentDateTo & "'    "
            ClsDa.ExecuteNonQuery(gStrSql)

            'Header
            gStrSql = "SELECT [Record Type]" '0
            gStrSql &= " ,[Transaction Type]" '1
            gStrSql &= " ,CAST(REPLACE([Company TIN],'-','') as char(9)) TINofOwner" '2
            gStrSql &= " ,[Company Name]" '3
            gStrSql &= " ,[Last Name]" '4
            gStrSql &= " ,[First Name]" '5
            gStrSql &= " ,[Middle Name]" '6
            gStrSql &= " ,[Trade Name]" '7
            gStrSql &= " ,[Address1]" '8
            gStrSql &= " ,Address2" '9
            gStrSql &= " ,[Total Dutiable Value]" '10
            gStrSql &= " ,[Total All Charges Before Release]" '11
            gStrSql &= " ,[Total Exempt]" '12
            gStrSql &= " ,[Total Taxable Goods]" '13
            gStrSql &= " ,[Total VAT Amount]" '14
            gStrSql &= " ,[RDO Code]" '15
            gStrSql &= " ,[Taxable Month]" '16
            gStrSql &= " ,(SELECT MONTH(MAX(LSTFSCDY)) FROM SY40101) [Fiscal Month End]" '17
            gStrSql &= " FROM " + LoggedCompanyID + "..IISILOC_VATRELIEF_ImportationHeader WHERE MachineName = '" & LoggedMachineName & "' "
            CurrentDataTblHeader = ClsDa.ExecuteQuery(gStrSql).Tables(0)
            For i = 0 To CurrentDataTblHeader.Rows.Count - 1
                For x = 0 To CurrentDataTblHeader.Rows(i).ItemArray.Length - 1
                    If Trim(CurrentDataTblHeader.Rows(i).Item("TINofOwner")) = "" Then
                        CurrentDataTblHeader.Rows(i).SetColumnError("TINofOwner", "TIN of Owner is empty")
                    End If
                    If Trim(CurrentDataTblHeader.Rows(i).Item("Address1")) = "" Then
                        CurrentDataTblHeader.Rows(i).SetColumnError("Address1", "Must Have 1 Address")
                    End If
                Next
            Next
            GridControlHeader.DataSource = CurrentDataTblHeader
            ResetGridColumns()
            GridLeftAlignColumn = {"Company Name", "Last Name", "First Name", "Middle Name", "Trade Name", "Address1", "Address2"}
            GridCurrencyColumn = {"Total Dutiable Value", "Total All Charges Before Release", "Total Exempt", "Total Taxable Goods", "Total VAT Amount"}
            SetDevExpressGrid(GridViewHeader)


            'GridViewHeader.OptionsView.ColumnAutoWidth = False
            'GridViewHeader.BestFitColumns()
            'For Index = 0 To 17
            '    GridViewHeader.Columns(Index).AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
            '    GridViewHeader.Columns(Index).AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
            '    GridViewHeader.Columns(Index).OptionsColumn.ReadOnly = True
            'Next
            'Dim LeftAlign() As Integer = {3, 4, 5, 6, 7, 8, 9}
            'For Each LeftAlignCol As Integer In LeftAlign
            '    GridViewHeader.Columns(LeftAlignCol).AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
            'Next
            'Dim CurrencyColum() As Integer = {10, 11, 12, 13, 14}
            'For Each CurrencyColumInx As Integer In CurrencyColum
            '    GridViewHeader.Columns(CurrencyColumInx).DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
            '    GridViewHeader.Columns(CurrencyColumInx).DisplayFormat.FormatString = "{0:n2}"
            'Next

            If GridViewHeader.RowCount = 0 Then
                ShowErrorMsg("No record(s) found!")
                EnableButtons(False)
            Else
                'Lines
                gStrSql = "SELECT [Record Type]" '0
                gStrSql &= " ,[Transaction Type]" '1
                gStrSql &= " ,[Import Entry Number]" '2
                gStrSql &= " ,[Assessment Date]" '3
                gStrSql &= " ,[Name of Seller]" '4 
                gStrSql &= " ,[Date of Importation]" '5
                gStrSql &= " ,[Country of Origin]" '6
                gStrSql &= " ,[Total Landed Cost]" '7
                gStrSql &= " ,[Dutiable Value]" '8
                gStrSql &= " ,[All Charges Before Release]" '9
                gStrSql &= " ,[Exempt Amount] Exempt" '10
                gStrSql &= " ,[Taxable Goods]" '11
                gStrSql &= " ,[VAT Amount]" '12
                gStrSql &= " ,[OR Number]" '13
                gStrSql &= " ,[Date of VAT Payment]" '14
                gStrSql &= " ,[Taxable Month] " '15
                gStrSql &= " FROM  " & LoggedCompanyID & "..IISILOC_VATRELIEF_ImportationDetail "
                gStrSql &= " WHERE MachineName = '" & LoggedMachineName & "'"
                CurrentDataTblLines = ClsDa.ExecuteQuery(gStrSql).Tables(0)
                GridControlDetails.DataSource = CurrentDataTblLines
                ResetGridColumns()
                GridLeftAlignColumn = {"Name of Seller"}
                GridCurrencyColumn = {"Total Landed Cost", "Dutiable Value", "Total Exempt", "All Charges Before Release", "Exempt", "Taxable Goods", "VAT Amount"}
                SetDevExpressGrid(GridViewDetails)


                'GridViewDetails.OptionsView.ColumnAutoWidth = False
                'For Index = 0 To 15
                '    GridViewDetails.Columns(Index).AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
                '    GridViewDetails.Columns(Index).AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
                '    GridViewDetails.Columns(Index).OptionsColumn.ReadOnly = True
                'Next
                'LeftAlign = {4}
                'For Each LeftAlignCol As Integer In LeftAlign
                '    GridViewDetails.Columns(LeftAlignCol).AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
                'Next
                'CurrencyColum = {6, 7, 8, 9, 10, 11, 12}
                'For Each CurrencyColumInx As Integer In CurrencyColum
                '    GridViewDetails.Columns(CurrencyColumInx).DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                '    GridViewDetails.Columns(CurrencyColumInx).DisplayFormat.FormatString = "{0:n2}"
                'Next
                If ShowFooter Then
                    SummaryColumn = {"Total Landed Cost", "Dutiable Value", "All Charges Before Release", "Exempt", "Taxable Goods", "VAT Amount"}
                    For Each SumCol As String In SummaryColumn
                        GridViewDetails.Columns(SumCol).Summary.Add(DevExpress.Data.SummaryItemType.Sum, SumCol, "{0:n2}")
                    Next
                End If
                GridViewDetails.BestFitColumns()

                If CurrentDataTblHeader.HasErrors Or CurrentDataTblLines.HasErrors Then
                    ShowErrorMsg("Some record(s) has/have error(s)!")
                    EnableButtons(False)
                End If
            End If
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        Finally
            ShowFooter = False
            SplashScreenManager1.CloseWaitForm()
        End Try
    End Sub
    Private Sub GenerateDAT_Importation()
        Try
            SplashScreenManager1.ShowWaitForm()
            SplashScreenManager1.SetWaitFormCaption("Generating .DAT File")
            For Each drH As DataRow In CurrentDataTblHeader.Rows
                GenerateFileName(Trim(drH("TINofOwner")), "I", CurrentDateFrom)
                CreateFile(DATFilename)
                DATData = ""
                For Each columnHead As DataColumn In CurrentDataTblHeader.Columns
                    DATData = DATData & FormatData(drH, columnHead.ColumnName) & ","
                Next
                DATData = DATData.Substring(0, Len(DATData) - 1)
                sw.WriteLine(DATData)
            Next
            For Each drLine As DataRow In CurrentDataTblLines.Rows
                DATData = ""
                For Each columnLine As DataColumn In CurrentDataTblLines.Columns
                    DATData = DATData & FormatData(drLine, columnLine.ColumnName) & ","
                Next
                DATData = DATData.Substring(0, Len(DATData) - 1)
                sw.WriteLine(DATData)
            Next
            CloseFile()
            ShowInfoMsg("The system successfully generated BIR Purchases file for the month of " & cmbMonth.Text & " " & cmbYear.Text & vbCrLf & "File Location: " & DATFilePath & "\" & DATFilename)
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        Finally
            SplashScreenManager1.CloseWaitForm()
        End Try

    End Sub
#End Region

#Region "Form Method"
    Private Sub BarButtonItem1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick
        Dim GenerateFile As Boolean = True
        DxErrorProvider1.SetError(cmbMonth, "")
        DxErrorProvider1.SetError(cmbYear, "")
        If cmbMonth.Text = "" Then
            DxErrorProvider1.SetError(cmbMonth, "Please select a month.")
            GenerateFile = False
        End If
        If cmbYear.Text = "" Then
            DxErrorProvider1.SetError(cmbYear, "Please select a year.")
            GenerateFile = False
        End If

        If GenerateFile Then
            CurrentDateFrom = CDate(cmbMonth.EditValue & "/1/" & cmbYear.EditValue)
            CurrentDateTo = DateAdd(DateInterval.Day, -1, DateAdd(DateInterval.Month, 1, CDate(cmbMonth.EditValue & "/1/" & cmbYear.EditValue)))

            If CurrentVATReliefType = LocalizationClass.VATReliefType.Purchases Then
                ExtractData_Purchase()
            ElseIf CurrentVATReliefType = LocalizationClass.VATReliefType.Sales Then
                ExtractData_Sales()
            ElseIf CurrentVATReliefType = LocalizationClass.VATReliefType.Importation Then
                ExtractData_Importation()
            End If

        End If
    End Sub
    Private Sub BarButtonItem2_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem2.ItemClick
        If CurrentVATReliefType = LocalizationClass.VATReliefType.Purchases Then
            GenerateDAT_Purchases()
        ElseIf CurrentVATReliefType = LocalizationClass.VATReliefType.Sales Then
            GenerateDAT_Sales()
        ElseIf CurrentVATReliefType = LocalizationClass.VATReliefType.Importation Then
            GenerateDAT_Importation()
        End If
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        My.Settings.DATPath = txtDATPath.Text
        My.Settings.Save()
        ShowInfoMsg(gSavedSucessPrompt)
    End Sub
    Private Sub BarButtonItem4_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem4.ItemClick
        Try
            Dim path As String = Application.StartupPath & "\Vat Relief Files"
            If CurrentVATReliefType = LocalizationClass.VATReliefType.Purchases Then
                path = path & "\Purchases\"
                CreatePath(path)
                path = GenerateFileNameExcel(CurrentDataTblHeader.Rows(0).Item("TINofOwner").ToString, "P", CurrentDateFrom) & ".xlsx"
            ElseIf CurrentVATReliefType = LocalizationClass.VATReliefType.Sales Then
                path = path & "\Sales\"
                CreatePath(path)
                path = GenerateFileNameExcel(CurrentDataTblHeader.Rows(0).Item("TINofOwner").ToString, "S", CurrentDateFrom) & ".xlsx"
            ElseIf CurrentVATReliefType = LocalizationClass.VATReliefType.Importation Then
                path = path & "\Importation\"
                CreatePath(path)
                path = GenerateFileNameExcel(CurrentDataTblHeader.Rows(0).Item("TINofOwner").ToString, "I", CurrentDateFrom) & ".xlsx"
            End If
            GridControlDetails.ExportToXlsx(path)
            Process.Start(path)
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        End Try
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
                If CurrentVATReliefType = LocalizationClass.VATReliefType.Purchases Then
                    ImportOther_Purchases()
                ElseIf CurrentVATReliefType = LocalizationClass.VATReliefType.Sales Then
                    ImportOther_Sales()
                End If
                LayoutControlGroup5.Expanded = True
                LayoutControlGroup3.Expanded = False
                GridViewOtherDetails.BestFitColumns()
            End If

        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        End Try

    End Sub
    Private Function ValidateOtherInfoData()
        Dim oResult As Boolean = True

        For i = 0 To CurrentOtherInfo.Rows.Count - 1
            For x = 0 To CurrentOtherInfo.Rows(i).ItemArray.Length - 1
                If CurrentVATReliefType = LocalizationClass.VATReliefType.Purchases Then
                    If IIf(IsDBNull(CurrentOtherInfo.Rows(i).Item("TI Nof Vendor").ToString), "", CurrentOtherInfo.Rows(i).Item("TI Nof Vendor").ToString) = "" Then
                        CurrentOtherInfo.Rows(i).SetColumnError("TI Nof Vendor", "TIN of Vendor is empty")
                        oResult = False
                    End If
                    If IIf(IsDBNull(CurrentOtherInfo.Rows(i).Item("Branch Code").ToString), "", CurrentOtherInfo.Rows(i).Item("Branch Code").ToString) = "" Then
                        CurrentOtherInfo.Rows(i).SetColumnError("Branch Code", "Branch Code is empty")
                        oResult = False
                    End If
                End If
            Next
        Next
        Return oResult
    End Function

    Private Sub UpdateZeroValue()
        Dim CurrentColumnList() As String
        If CurrentVATReliefType = LocalizationClass.VATReliefType.Purchases Then
            CurrentColumnList = {"Exempt Purchases", "Zero Rated Purchases", "Services", "Capital Goods", "Goods Other Than Capital Goods", "Input Tax"}
        ElseIf CurrentVATReliefType = LocalizationClass.VATReliefType.Sales Then
            CurrentColumnList = {"Exempt Sales", "Zero Rated Sales", "Taxable Sales", "Output Tax"}
        End If
        For i As Integer = 0 To GridViewOtherDetails.DataRowCount - 1
            For Each col As String In CurrentColumnList
                If GridViewOtherDetails.GetRowCellValue(i, col).ToString() = "0" Or GridViewOtherDetails.GetRowCellValue(i, col).ToString() = "" Then
                    GridViewOtherDetails.SetRowCellValue(i, GridViewOtherDetails.Columns(col), 0)
                End If
            Next
        Next
    End Sub
    Private Sub BarButtonItem9_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem9.ItemClick
        If CurrentVATReliefType = LocalizationClass.VATReliefType.Purchases Then
            MergeData_Purchases()
        ElseIf CurrentVATReliefType = LocalizationClass.VATReliefType.Sales Then
            mergedata_sales()
        End If

    End Sub
#End Region







    Private Sub VAT_Relief_Main_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class