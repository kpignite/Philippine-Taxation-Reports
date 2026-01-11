Imports DevExpress.XtraEditors

Public Class Vendor_Importation
    Dim FileName, SheetName As String
    Dim SplashFormOpened As Boolean

    Public Sub New(ByVal pFileName As String, ByVal pSheetName As String)

        ' This call is required by the designer.
        InitializeComponent()
        Me.Icon = My.Resources.Icon
        FileName = pFileName
        SheetName = pSheetName

    End Sub
#Region "Functions"
    Private Function ImportData()
        Dim Result As Boolean = False
        Dim clsDA As New clsDataAccess
        Dim TIN, BranchCode As String

        Try
            Me.Enabled = False
            If SheetName = "Sheet" Then
                If GridView1.DataRowCount <> 0 Then
                    LogStatus("", 1)

                    For i As Integer = 0 To GridView1.DataRowCount - 1
                        TIN = ReplaceSpecialChar(GridView1.GetRowCellValue(i, "TIN").ToString())
                        BranchCode = ReplaceSpecialChar(GridView1.GetRowCellValue(i, "Branch Code").ToString())
                        gStrSql = "SELECT TIN FROM [IISILOC_OtherVendor] WHERE [TIN] = '" & TIN & "'"
                        gStrSql &= " AND [Branch Code] = '" & BranchCode & "' "
                        gDT = clsDA.ExecuteQuery(gStrSql).Tables(0)
                        If gDT.Rows.Count <> 0 Then
                            clsDA.BeginTrans()
                            gStrSql = " UPDATE [dbo].[IISILOC_OtherVendor]"
                            gStrSql &= " SET [Name] = '" & ReplaceSpecialChar(GridView1.GetRowCellValue(i, "Name").ToString()) & "'"
                            gStrSql &= " ,[First Name] = '" & ReplaceSpecialChar(GridView1.GetRowCellValue(i, "First Name").ToString()) & "'"
                            gStrSql &= " ,[Middle Name] = '" & ReplaceSpecialChar(GridView1.GetRowCellValue(i, "Middle Name").ToString()) & "'"
                            gStrSql &= " ,[Last Name] = '" & ReplaceSpecialChar(GridView1.GetRowCellValue(i, "Last Name").ToString()) & "'"
                            gStrSql &= " ,[Address 1] = '" & ReplaceSpecialChar(GridView1.GetRowCellValue(i, "Address 1").ToString()) & "'"
                            gStrSql &= " ,[Address 2] = '" & ReplaceSpecialChar(GridView1.GetRowCellValue(i, "Address 2").ToString()) & "'"
                            gStrSql &= " WHERE [TIN] = '" & TIN & "'"
                            gStrSql &= " AND [Branch Code] = '" & BranchCode & "' "
                            clsDA.ExecuteNonQuery(gStrSql)
                            clsDA.CommitTrans()
                            LogStatus("Updating TIN " & TIN & " and Branch Code " & BranchCode, 2)
                        Else
                            clsDA.BeginTrans()
                            gStrSql = " INSERT INTO [dbo].[IISILOC_OtherVendor]"
                            gStrSql &= " ([TIN]"
                            gStrSql &= " ,[Branch Code]"
                            gStrSql &= " ,[Name]"
                            gStrSql &= " ,[Last Name]"
                            gStrSql &= " ,[First Name]"
                            gStrSql &= " ,[Middle Name]"
                            gStrSql &= " ,[Address 1]"
                            gStrSql &= " ,[Address 2])"
                            gStrSql &= " VALUES("
                            gStrSql &= " '" & ReplaceSpecialChar(TIN) & "'"
                            gStrSql &= " ,'" & ReplaceSpecialChar(BranchCode) & "'"
                            gStrSql &= " ,'" & ReplaceSpecialChar(GridView1.GetRowCellValue(i, "Name").ToString()) & "'"
                            gStrSql &= " ,'" & ReplaceSpecialChar(GridView1.GetRowCellValue(i, "Last Name").ToString()) & "'"
                            gStrSql &= " ,'" & ReplaceSpecialChar(GridView1.GetRowCellValue(i, "First Name").ToString()) & "'"
                            gStrSql &= " ,'" & ReplaceSpecialChar(GridView1.GetRowCellValue(i, "Middle Name").ToString()) & "'"
                            gStrSql &= " ,'" & ReplaceSpecialChar(GridView1.GetRowCellValue(i, "Address 1").ToString()) & "'"
                            gStrSql &= " ,'" & ReplaceSpecialChar(GridView1.GetRowCellValue(i, "Address 2").ToString()) & "')"
                            clsDA.ExecuteNonQuery(gStrSql)
                            clsDA.CommitTrans()
                            LogStatus("Inserting TIN " & TIN & " and Branch Code " & BranchCode, 2)
                        End If
                    Next i
                    LogStatus("", 3)
                    Result = True
                End If
            End If
        Catch ex As Exception
            clsDA.RollBackTrans()
            ShowErrorMsg(ex.Message.ToString)
            LogStatus("", 3)

        Finally
            LogStatus("", 3)
            Me.Enabled = True
        End Try

        Return Result
    End Function
    Private Sub LogStatus(ByVal pStatus As String, ByVal pShowState As Integer)
        If pShowState = 1 Then
            SplashScreenManager1.ShowWaitForm()
            SplashFormOpened = True
        ElseIf pShowState = 2 Then
            SplashScreenManager1.SetWaitFormCaption(pStatus)
        Else
            If SplashFormOpened Then
                SplashScreenManager1.CloseWaitForm()
                SplashFormOpened = False
            End If
        End If
    End Sub

#End Region
#Region "Form Events"
    Private Sub Vendor_Importation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        gridControl.DataSource = ExcelDataBaseHelper.OpenFile(FileName, SheetName)
    End Sub
    Private Sub BarButtonItem1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick
        If XtraMessageBox.Show("Do you want to apply all data?", "Confirmation", MessageBoxButtons.YesNo) = System.Windows.Forms.DialogResult.Yes Then
            If ImportData() Then
                ShowInfoMsg("Importation Done")
                Me.DialogResult = System.Windows.Forms.DialogResult.OK
            End If
        End If
    End Sub
#End Region


    
End Class