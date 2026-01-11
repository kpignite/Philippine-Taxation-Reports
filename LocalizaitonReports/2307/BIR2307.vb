Imports DevExpress.XtraEditors.Controls

Public Class BIR2307

#Region "Constructor"
    Public Sub New()

        InitializeComponent()

        InitMonth()
        InitYear(cmbYearMontly)
        InitYear(cmbYearQuartely)
        InitVendors()
        ExpandGroup()
        Me.Icon = My.Resources.Icon
    End Sub
#End Region
#Region "Functions"
    Private Sub InitMonth()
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




    End Sub
    Private Sub InitYear(cmb As DevExpress.XtraEditors.LookUpEdit)
        Dim strSQL As String = ""
        Dim dt As DataTable
        Dim clsDA As New clsDataAccess

        strSQL = "WITH YEARLIST(Year) AS"
        strSQL &= " ("
        strSQL &= " SELECT 2004 AS YEAR"
        strSQL &= " UNION ALL"
        strSQL &= " SELECT Y1.Year + 1 AS YEAR"
        strSQL &= " FROM YEARLIST Y1"
        strSQL &= " WHERE Y1.Year + 1 <= YEAR(GetDate())"
        strSQL &= " )"
        strSQL &= " SELECT * FROM YEARLIST ORDER BY Year DESC"
        dt = clsDA.ExecuteQuery(strSQL).Tables(0)
        cmb.Properties.SearchMode = SearchMode.OnlyInPopup
        cmb.Properties.HeaderClickMode = HeaderClickMode.AutoSearch
        cmb.Properties.Columns.Add(New DevExpress.XtraEditors.Controls.LookUpColumnInfo("Year"))
        cmb.Properties.DataSource = dt
        cmb.Properties.DisplayMember = "Year"
        cmb.Properties.ValueMember = "Year"



    End Sub

    Private Sub InitVendors()
        Dim clsDA As New clsDataAccess
        clsDA.BeginUseDynamicsDB(False)
        gStrSql = "SELECT RTRIM(VENDORID) [Vendor ID],RTRIM(VENDNAME) [Vendor Name] FROM PM00200 ORDER BY VENDNAME"
        gDT = clsDA.ExecuteQuery(gStrSql).Tables(0)
        cmbVendorID.Properties.DataSource = gDT
        cmbVendorID.Properties.DisplayMember = "Vendor Name"
        cmbVendorID.Properties.ValueMember = "Vendor ID"
    End Sub

    Private Sub InitVoucherNos()
        Dim clsDA As New clsDataAccess
        clsDA.BeginUseDynamicsDB(False)
        gStrSql = " SELECT [Invoice No/Payment No],[Document No] ,[Document Type], [Document Date] FROM ("
        gStrSql &= " SELECT A.VCHRNMBR [Invoice No/Payment No],A.DOCNUMBR [Document No],CASE A.DOCTYPE WHEN 1 THEN 'Invoice' ELSE 'Payment' END [Document Type], A.DOCDATE [Document Date] FROM PM20000 A INNER JOIN EWTPM200 B ON A.VCHRNMBR = B.VCHRNMBR AND A.DOCTYPE = B.DOCTYPE WHERE A.VENDORID = '" & cmbVendorID.EditValue & "' AND A.DOCTYPE IN (1,6) AND B.EWTAMNT <> 0 "
        gStrSql &= " UNION "
        gStrSql &= " SELECT A.VCHRNMBR [Invoice No/Payment No],A.DOCNUMBR [Document No],CASE A.DOCTYPE WHEN 1 THEN 'Invoice' ELSE 'Payment' END [Document Type], A.DOCDATE [Document Date] FROM PM30200 A INNER JOIN EWTPM320 B ON A.VCHRNMBR = B.VCHRNMBR AND A.DOCTYPE = B.DOCTYPE WHERE A.VENDORID = '" & cmbVendorID.EditValue & "' AND A.DOCTYPE IN (1,6) AND B.EWTAMNT <> 0 "
        gStrSql &= " UNION "
        gStrSql &= " SELECT A.VCHRNMBR [Invoice No/Payment No],A.VNDDOCNM [Document No], 'Invoice' [Document Type], A.receiptdate [Document Date] FROM POP30300 A INNER JOIN EWTPO332 B ON A.POPRCTNM = B.POPRCTNM WHERE A.VENDORID = '" & cmbVendorID.EditValue & "' GROUP BY A.VCHRNMBR,A.receiptdate,A.VNDDOCNM HAVING SUM(B.EWTAMNT) > 0"
        gStrSql &= " ) TBLTRANS  ORDER BY [Document Date] DESC "
        gDT = clsDA.ExecuteQuery(gStrSql).Tables(0)
        cmbInvoice.Properties.DataSource = gDT
        cmbInvoice.Properties.DisplayMember = "Invoice No/Payment No"
        cmbInvoice.Properties.ValueMember = "Invoice No/Payment No" '"Document Type"
        cmbInvoice.Text = ""
    End Sub

    Private Sub InitApplication()
        Dim LocalDt As DataTable
        Dim clsDA As New clsDataAccess
        clsDA.BeginUseDynamicsDB(False)
        gStrSql = " SELECT RTRIM(APTVCHNM) [Invoice No] ,RTRIM(APTODCNM) [Document No./Check No.],([APTODCDT]) [Document Date] FROM PM30300 WHERE VCHRNMBR = '" & cmbInvoice.Text & "' "
        gStrSql &= " UNION"
        gStrSql &= " SELECT RTRIM(APTVCHNM) [Invoice No] ,RTRIM(APTODCNM) [Document No./Check No.],([APTODCDT]) [Document Date] FROM PM10200 WHERE VCHRNMBR = '" & cmbInvoice.Text & "'"
        LocalDt = clsDA.ExecuteQuery(gStrSql).Tables(0)
        GridControlDetails.DataSource = LocalDt

        ResetGridColumns()
        GridDateColumn = {"Document Date"}
        SetDevExpressGrid(GridViewDetails)
        'GridViewDetails.SelectAll()

    End Sub

    Private Sub ExpandGroup()
        LCGInvoice.Expanded = False
        LCGMonth.Expanded = False
        LCGYear.Expanded = False
        If cmbType.SelectedIndex = 0 Then
            LCGInvoice.Expanded = True
        ElseIf cmbType.SelectedIndex = 1 Then
            LCGMonth.Expanded = True
        ElseIf cmbType.SelectedIndex = 2 Then
            LCGYear.Expanded = True
        End If
    End Sub

    'Private Sub ValidateVendor()

    '    Dim strSQL As String = ""
    '    Dim dt As DataTable
    '    Dim _DataRow As DataRow
    '    strSQL = "SELECT Area,Cluster FROM [" & gNAVCompanyName & "$Location] WHERE Code = '" & ReplaceSpecialChar(cmbTransferTo.EditValue.ToString) & "'"
    '    Dim clsDA As New clsDataAccessNAV
    '    dt = clsDA.ExecuteQuery(strSQL).Tables(0)
    '    If dt.Rows.Count <> 0 Then
    '        _DataRow = dt.Rows(0)
    '        cmbArea.EditValue = _DataRow("Area")
    '        cmbCluster.EditValue = _DataRow("Cluster")
    '    End If
    'End Sub
#End Region
#Region "Form Events"
    Private Sub cmbType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbType.SelectedIndexChanged
        ExpandGroup()
    End Sub
    Private Sub cmbVendorID_EditValueChanged(sender As Object, e As EventArgs) Handles cmbVendorID.EditValueChanged
        InitVoucherNos()
    End Sub
    Private Sub cmbInvoice_EditValueChanged(sender As Object, e As EventArgs) Handles cmbInvoice.EditValueChanged
        InitApplication()
    End Sub
    Private Sub BarButtonItem1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick
        Dim PrintReport As Boolean = True
        If cmbVendorID.Text = "" Then
            ShowErrorMsg("Please select a vendor")
        ElseIf cmbType.Text = "" Then
            ShowErrorMsg("Please select a Report Type")
        ElseIf cmbType.SelectedIndex = 0 And cmbInvoice.Text = "" Then
            ShowErrorMsg("Please select an Invoice")
        ElseIf cmbType.SelectedIndex = 1 And cmbMonth.Text = "" Then
            ShowErrorMsg("Please select a Month")
        ElseIf cmbType.SelectedIndex = 2 And cmbQuarter.Text = "" Then
            ShowErrorMsg("Please select a Quarter")
        ElseIf loggedCompanyAdress = "" Then
            ShowErrorMsg("Company Address is empty")
        ElseIf loggedCompanyZipCode = "" Then
            ShowErrorMsg("Company ZIP Code is empty")
        Else
            Dim Parameters2307() As String
            Dim PaymentNos As String = "''"
            If cmbType.SelectedIndex = 0 Then
                PaymentNos = GetSelectedGridViewFilter(GridViewDetails, "Invoice No")
            End If
            If PaymentNos = "" Then
                'If GridViewDetails.RowCount > 0 Then
                '    ShowErrorMsg("Please select an Invoice.")
                '    PrintReport = False
                'Else
                PaymentNos = "''"
                'End If
            End If
            If PrintReport Then
                Parameters2307 = {cmbType.SelectedIndex + 1, cmbInvoice.Text, PaymentNos, cmbMonth.EditValue, cmbQuarter.SelectedIndex + 1, cmbVendorID.EditValue, cmbYearMontly.EditValue, cmbYearQuartely.EditValue}
                Dim frm As New Report_Viewer(LocalizationClass.ReportType.BIR2307, Today.Date, Today.Date, Parameters2307)
                frm.Show()
            End If
        End If


    End Sub
#End Region

   
    Private Sub BIR2307_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Dim frm As New Report_Viewer(LocalizationClass.ReportType.BIR2307)
        'frm.Show()
    End Sub

    Private Sub BarButtonItem2_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem2.ItemClick
        Try
            InitVoucherNos()
            ShowInfoMsg("Done")
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        End Try

    End Sub
End Class