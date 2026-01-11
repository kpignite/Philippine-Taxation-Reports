Imports Microsoft.Reporting.WinForms

Public Class Report_Viewer
    Dim ReportType As LocalizationClass.ReportType
    Dim StartDate, EndDate As Date
    Dim Parameter2307 As String()
    Sub New(ByVal pReportType As LocalizationClass.ReportType, Optional ByVal pStartDate As Date = Nothing, Optional ByVal pEndDate As Date = Nothing, Optional ByVal p2307Parameter As String() = Nothing)


        InitializeComponent()
        Me.Text = Replace(pReportType.ToString, "_", " ") & " Preview"
        ReportType = pReportType
        StartDate = pStartDate
        EndDate = pEndDate
        Parameter2307 = p2307Parameter
        Me.Icon = My.Resources.Icon
    End Sub

    Private Sub Report_Viewer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'BOA_SalesJournal.IISILOC_BOA_SalesJournal' table. You can move, or remove it, as needed.
      
        Dim clsDA As New clsDataAccess
        clsDA.BeginUseDynamicsDB(False)
        If ReportType = LocalizationClass.ReportType.Sales_Journal Then
            gStrSql = "EXEC [IISILOC_BOA_SalesJournal] '" & StartDate & "' , '" & EndDate & "' "
            ReportViewer1.LocalReport.ReportEmbeddedResource = "LocalizaitonReports.SalesJournal.rdlc"
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(New ReportDataSource("BOA_SalesJournal", clsDA.ExecuteQuery(gStrSql).Tables(0)))
            ' MsgBox(clsDA.ExecuteQuery(gStrSql).Tables(0).Rows.Count)
            Dim myParam As New ReportParameter("UserID", LoggedUserID)
            ReportViewer1.LocalReport.SetParameters(myParam)
        ElseIf ReportType = LocalizationClass.ReportType.Purchase_Journal Then
            gStrSql = "EXEC [IISILOC_BOA__PurchaseJournal] '" & StartDate & "' , '" & EndDate & "' "
            ReportViewer1.LocalReport.ReportEmbeddedResource = "LocalizaitonReports.PurchaseJournal.rdlc"
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(New ReportDataSource("BOA_PurchaseJournal", clsDA.ExecuteQuery(gStrSql).Tables(0)))
            Dim myParam As New ReportParameter("UserID", LoggedUserID)
            ReportViewer1.LocalReport.SetParameters(myParam)

            Dim myParamStartDate As New ReportParameter("StartDate", StartDate)
            ReportViewer1.LocalReport.SetParameters(myParamStartDate)

            Dim myParamEndDate As New ReportParameter("EndDate", EndDate)
            ReportViewer1.LocalReport.SetParameters(myParamEndDate)
        ElseIf ReportType = LocalizationClass.ReportType.Purchase_Journal_v2 Then
            gStrSql = "EXEC [IISILOC_BOA__PurchaseJournal_v2] '" & StartDate & "' , '" & EndDate & "' "
            ReportViewer1.LocalReport.ReportEmbeddedResource = "LocalizaitonReports.PurchaseJournalv2.rdlc"
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(New ReportDataSource("BOA_PurchaseJournal_v2", clsDA.ExecuteQuery(gStrSql).Tables(0)))
            Dim myParam As New ReportParameter("UserID", LoggedUserID)
            ReportViewer1.LocalReport.SetParameters(myParam)

            Dim myParamStartDate As New ReportParameter("StartDate", StartDate)
            ReportViewer1.LocalReport.SetParameters(myParamStartDate)

            Dim myParamEndDate As New ReportParameter("EndDate", EndDate)
            ReportViewer1.LocalReport.SetParameters(myParamEndDate)
        ElseIf ReportType = LocalizationClass.ReportType.Cash_Receipt_Books Then
            gStrSql = "EXEC [IISILOC_BOA__CashReceipt] '" & StartDate & "' , '" & EndDate & "' "
            ReportViewer1.LocalReport.ReportEmbeddedResource = "LocalizaitonReports.CashReceiptJournal.rdlc"
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(New ReportDataSource("BOA_CashReceipt", clsDA.ExecuteQuery(gStrSql).Tables(0)))
            Dim myParam As New ReportParameter("UserID", LoggedUserID)
            ReportViewer1.LocalReport.SetParameters(myParam)

            Dim myParamStartDate As New ReportParameter("StartDate", StartDate)
            ReportViewer1.LocalReport.SetParameters(myParamStartDate)

            Dim myParamEndDate As New ReportParameter("EndDate", EndDate)
            ReportViewer1.LocalReport.SetParameters(myParamEndDate)
        ElseIf ReportType = LocalizationClass.ReportType.Cash_Disbursement Then
            gStrSql = "EXEC [IISILOC_BOA_CashDisbursement] '" & StartDate & "' , '" & EndDate & "' "
            ReportViewer1.LocalReport.ReportEmbeddedResource = "LocalizaitonReports.CashDisbursementJournal.rdlc"
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(New ReportDataSource("BOA_CashDisbursement", clsDA.ExecuteQuery(gStrSql).Tables(0)))
            Dim myParam As New ReportParameter("UserID", LoggedUserID)
            ReportViewer1.LocalReport.SetParameters(myParam)

            Dim myParamStartDate As New ReportParameter("StartDate", StartDate)
            ReportViewer1.LocalReport.SetParameters(myParamStartDate)

            Dim myParamEndDate As New ReportParameter("EndDate", EndDate)
            ReportViewer1.LocalReport.SetParameters(myParamEndDate)
        ElseIf ReportType = LocalizationClass.ReportType.General_Journal Then
            gStrSql = "EXEC [IISILOC_BOA_GeneralJournal] '" & StartDate & "' , '" & EndDate & "' "
            ReportViewer1.LocalReport.ReportEmbeddedResource = "LocalizaitonReports.GeneralJournal.rdlc"
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(New ReportDataSource("BOA_GeneralJournal", clsDA.ExecuteQuery(gStrSql).Tables(0)))
            Dim myParam As New ReportParameter("UserID", LoggedUserID)
            ReportViewer1.LocalReport.SetParameters(myParam)

            Dim myParamStartDate As New ReportParameter("StartDate", StartDate)
            ReportViewer1.LocalReport.SetParameters(myParamStartDate)

            Dim myParamEndDate As New ReportParameter("EndDate", EndDate)
            ReportViewer1.LocalReport.SetParameters(myParamEndDate)
        ElseIf ReportType = LocalizationClass.ReportType.General_Ledger Then
            gStrSql = "EXEC [IISILOC_BOA_GeneralLedger] '" & StartDate & "' , '" & EndDate & "' "
            ReportViewer1.LocalReport.ReportEmbeddedResource = "LocalizaitonReports.GeneralLedger.rdlc"
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(New ReportDataSource("BOA_GeneralLedger", clsDA.ExecuteQuery(gStrSql).Tables(0)))
            Dim myParam As New ReportParameter("UserID", LoggedUserID)
            ReportViewer1.LocalReport.SetParameters(myParam)

            Dim myParamStartDate As New ReportParameter("StartDate", StartDate)
            ReportViewer1.LocalReport.SetParameters(myParamStartDate)

            Dim myParamEndDate As New ReportParameter("EndDate", EndDate)
            ReportViewer1.LocalReport.SetParameters(myParamEndDate)
        ElseIf ReportType = LocalizationClass.ReportType.BIR2307 Then
            Dim ReportOption, MonthOption, YearOption, YearOptionQtr, QuarterOption As Integer
            Dim InvoiceNos, PaymentNos, VendorID As String
            If Not Parameter2307 Is Nothing Then
                ReportOption = Parameter2307(0)
                InvoiceNos = Parameter2307(1)
                PaymentNos = Parameter2307(2)
                MonthOption = Parameter2307(3)
                QuarterOption = Parameter2307(4)
                VendorID = Parameter2307(5)
                YearOption = Parameter2307(6)
                YearOptionQtr = Parameter2307(7)
                'MsgBox(ReportOption + "|" + InvoiceNos + "|" + PaymentNos + "|" + MonthOption + "|" + QuarterOption)
            End If

            If ReportOption = 1 Then
                If PaymentNos <> "''" Then
                    gStrSql = "SELECT * FROM [IISILOC_2307] WHERE AppliedPaymentNo = '" & InvoiceNos & "' AND VCHRNMBR  IN (" & PaymentNos & ")"
                Else
                    gStrSql = "SELECT * FROM [IISILOC_2307] WHERE VCHRNMBR = '" & InvoiceNos & "' "
                End If

            ElseIf ReportOption = 2 Then
                gStrSql = "SELECT * FROM [IISILOC_2307] WHERE Transaction_Year = '" & YearOption & "' AND Transaction_Month = '" & MonthOption & "' AND AppliedPaymentNo = '' AND VENDORID = '" & VendorID & "'"
            ElseIf ReportOption = 3 Then
                gStrSql = "SELECT * FROM [IISILOC_2307] WHERE Transaction_Year = '" & YearOptionQtr & "' AND Transaction_Quarter = '" & QuarterOption & "' AND AppliedPaymentNo = '' AND VENDORID = '" & VendorID & "'"
            End If

            ReportViewer1.LocalReport.ReportEmbeddedResource = "LocalizaitonReports.BIR2307.rdlc"
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
            ReportViewer1.LocalReport.DataSources.Clear()
            ReportViewer1.LocalReport.DataSources.Add(New ReportDataSource("BIR2307", clsDA.ExecuteQuery(gStrSql).Tables(0)))

            Dim myParam As New ReportParameter("ReportOption", ReportOption)
            ReportViewer1.LocalReport.SetParameters(myParam)

            Dim myParamTin As New ReportParameter("CompanyTin", Replace(LoggedCompanyTIN + LoggedCompanyBranch, "-", ""))
            ReportViewer1.LocalReport.SetParameters(myParamTin)

            Dim myParamName As New ReportParameter("CompanyName", LoggedCompanyName)
            ReportViewer1.LocalReport.SetParameters(myParamName)

            Dim myParamAddress As New ReportParameter("CompanyAddress", loggedCompanyAdress)
            ReportViewer1.LocalReport.SetParameters(myParamAddress)

            Dim myParamZip As New ReportParameter("CompanyZip", loggedCompanyZipCode)
            ReportViewer1.LocalReport.SetParameters(myParamZip)

            Dim myParamSignatory As New ReportParameter("Signatory", loggedSignatoryName + " / " + loggedSignatoryPosition + " / " + loggedSignatoryTIN)
            ReportViewer1.LocalReport.SetParameters(myParamSignatory)

        End If

        If ReportType = LocalizationClass.ReportType.BIR2307 Then
            'ReportViewer1.PaperSize = New System.Drawing.Printing.PaperSize("Paper Size Name", paperWidth, paperHeight)
            ReportViewer1.SetDisplayMode(DisplayMode.PrintLayout)
            ReportViewer1.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.Percent
            ReportViewer1.ZoomPercent = 150
        Else
            ReportViewer1.SetDisplayMode(DisplayMode.Normal)
        End If

        ReportViewer1.LocalReport.Refresh()
        Me.ReportViewer1.RefreshReport()


    End Sub
End Class