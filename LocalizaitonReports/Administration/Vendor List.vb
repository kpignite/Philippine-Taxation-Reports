Imports DevExpress.XtraEditors
Imports DevExpress.XtraBars

Public Class Vendor_List
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        Me.Icon = My.Resources.Icon
        RefreshList()

        Dim I As Integer
        For I = 0 To RibbonControl.Items.Count - 1
            Dim Item As BarButtonItem = RibbonControl.Items(I)
            If Item.Tag <> "" Then
                Dim OutPutArray As String() = Item.Tag.Split({";"}, StringSplitOptions.None)
                If OutPutArray.Length > 0 Then
                    Item.Enabled = GetScreenAccess(OutPutArray(0), OutPutArray(1), OutPutArray(2))
                End If
            Else
                Item.Enabled = True
            End If
        Next


    End Sub


#Region "Functions"

    Private Sub RefreshList()
        Dim LocalDt As DataTable
        Dim strSQL As String = ""
        strSQL = "SELECT ID,[TIN],[Branch Code],[Name],[Last Name],[First Name],[Middle Name],[Address 1],[Address 2] FROM [IISILOC_OtherVendor]"
        Dim clsDA As New clsDataAccess
        LocalDt = clsDA.ExecuteQuery(strSQL).Tables(0)
        gridControl.DataSource = LocalDt
        ResetGridColumns()
        GridLeftAlignColumn = {"Name", "Last Name", "First Name", "Middle Name", "Address 1", "Address 2"}
        GridHideColumn = {"ID"}
        SetDevExpressGrid(GridView1)
    End Sub
    Private Sub OpenCard(ByVal pKey1 As Integer)
        Dim frm As New Vendor(pKey1)
        If frm.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
            If frm.RefreshList Then
                RefreshList()
            End If
        End If
    End Sub


#End Region
#Region "Form Events"
    Private Sub BarButtonItem3_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem3.ItemClick
        Dim clsDA As New clsDataAccess
        Dim SelectedRowList As New ArrayList
        Dim selectedRowHandles As Int32() = GridView1.GetSelectedRows()
        Dim i As Integer
        For i = 0 To selectedRowHandles.Length - 1
            Dim selectedRowHandle As Int32 = selectedRowHandles(i)
            If selectedRowHandle >= 0 Then
                SelectedRowList.Add(GridView1.GetDataRow(selectedRowHandle))
            End If
        Next
        If SelectedRowList.Count <> 0 Then
            If XtraMessageBox.Show("Do you want to delete the data selected data?", "Confirmation", MessageBoxButtons.YesNo) = System.Windows.Forms.DialogResult.Yes Then
                Try
                    For x = 0 To SelectedRowList.Count - 1
                        Dim row As DataRow = CType(SelectedRowList(x), DataRow)
                        clsDA.BeginTrans()
                        gStrSql = " DELETE FROM [dbo].[IISILOC_OtherVendor] WHERE [TIN] = '" & ReplaceSpecialChar(row("TIN").ToString) & "' AND [Branch Code] = '" & ReplaceSpecialChar(row("Branch Code").ToString) & "' "
                        clsDA.ExecuteNonQuery(gStrSql)
                        clsDA.CommitTrans()
                    Next
                    RefreshList()
                Catch ex As Exception
                    ShowErrorMsg(ex.Message.ToString)
                    clsDA.RollBackTrans()
                End Try
            End If
        End If
    End Sub
    Private Sub BarButtonItem2_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem2.ItemClick
        OpenCard(GridView1.GetRowCellValue(GridView1.FocusedRowHandle, GridView1.Columns("ID")))
    End Sub

    Private Sub BarButtonItem1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick
        OpenCard(0)
    End Sub

    Private Sub BarButtonItem4_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem4.ItemClick
        RefreshList()
    End Sub
    Private Sub gridControl_DoubleClick(sender As Object, e As EventArgs) Handles gridControl.DoubleClick
        If BarButtonItem2.Enabled Then
            OpenCard(GridView1.GetRowCellValue(GridView1.FocusedRowHandle, GridView1.Columns("ID")))
        End If
    End Sub
    Private Sub BarButtonItem6_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem6.ItemClick
        Try
            Dim path As String = ""
            path = "Vendors.xlsx"
            gridControl.ExportToXlsx(path)
            Process.Start(path)
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        End Try
    End Sub
    Private Sub BarButtonItem5_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem5.ItemClick
        Dim MyFilePath As String
        Dim openExcelFileDialog As New OpenFileDialog()
        'openExcelFileDialog.InitialDirectory = "C:\"
        openExcelFileDialog.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*"
        openExcelFileDialog.FilterIndex = 0
        openExcelFileDialog.RestoreDirectory = True
        If openExcelFileDialog.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
            MyFilePath = openExcelFileDialog.FileName
            Dim frm As New Vendor_Importation(MyFilePath, "Sheet")
            If frm.ShowDialog = System.Windows.Forms.DialogResult.OK Then
                RefreshList()
            End If
        End If
    End Sub
#End Region





End Class