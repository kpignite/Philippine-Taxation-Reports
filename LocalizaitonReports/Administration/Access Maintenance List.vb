Imports DevExpress.XtraEditors
Imports DevExpress.XtraBars

Public Class Access_Maintenance_List

#Region "Functions"
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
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

    Private Sub RefreshList()
        Dim LocalDt As DataTable
        Dim strSQL As String = ""
        strSQL = "SELECT DISTINCT [Group Code],Description FROM [IISILOC_Access_Maintenance] WHERE [Group Code] <> 'DEFAULT'"
        Dim clsDA As New clsDataAccess
        LocalDt = clsDA.ExecuteQuery(strSQL).Tables(0)
        gridControl.DataSource = LocalDt
        GridView1.BestFitColumns()
        Dim Index As Integer
        For Index = 0 To 1
            GridView1.Columns(Index).AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
            GridView1.Columns(Index).AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Next
    End Sub
    Private Sub OpenCard(ByVal pKey1 As String)
        If BarButtonItem1.Enabled Then
            Dim frm As New Access_Maintenance(pKey1)
            If frm.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                If frm.RefreshList Then
                    RefreshList()
                End If
            End If
        End If     
    End Sub


#End Region

#Region "Form Events"
    Private Sub Picklist_List_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RefreshList()
        Me.Icon = My.Resources.Icon
    End Sub

    Private Sub BarButtonItem2_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem2.ItemClick
        OpenCard("")
    End Sub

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
                        gStrSql = "SELECT * FROM [User Maintenance] WHERE [Group Code] = '" & ReplaceSpecialChar(row("Group Code").ToString) & "'"
                        gDT = clsDA.ExecuteQuery(gStrSql).Tables(0)
                        If gDT.Rows.Count <> 0 Then
                            ShowErrorMsg("Cannot delete " & ReplaceSpecialChar(row("Group Code").ToString) & " because it is being used.")
                        Else
                            clsDA.BeginTrans()
                            gStrSql = " DELETE FROM [dbo].[Access Maintenance] WHERE [Group Code] = '" & ReplaceSpecialChar(row("Group Code").ToString) & "' "
                            clsDA.ExecuteNonQuery(gStrSql)
                            clsDA.CommitTrans()
                        End If
                    Next
                    RefreshList()
                Catch ex As Exception
                    XtraMessageBox.Show(ex.ToString)
                    clsDA.RollBackTrans()
                End Try
            End If
        End If
    End Sub

    Private Sub BarButtonItem1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick
        OpenCard(GridView1.GetRowCellValue(GridView1.FocusedRowHandle, GridView1.Columns("Group Code")))
    End Sub

    Private Sub BarButtonItem5_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem5.ItemClick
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
                        gStrSql = "SELECT * FROM [User Maintenance] WHERE [Group Code] = '" & ReplaceSpecialChar(row("Group Code").ToString) & "'"
                        gDT = clsDA.ExecuteQuery(gStrSql).Tables(0)
                        If gDT.Rows.Count <> 0 Then
                            ShowErrorMsg("Cannot delete " & ReplaceSpecialChar(row("Group Code").ToString) & " because it is being used.")
                        Else
                            clsDA.BeginTrans()
                            gStrSql = " DELETE FROM [dbo].[Access Maintenance] WHERE [Group Code] = '" & ReplaceSpecialChar(row("Group Code").ToString) & "' "
                            clsDA.ExecuteNonQuery(gStrSql)
                            clsDA.CommitTrans()
                        End If
                    Next
                    RefreshList()
                Catch ex As Exception
                    XtraMessageBox.Show(ex.ToString)
                    clsDA.RollBackTrans()
                End Try
            End If
        End If
    End Sub
    Private Sub gridControl_DoubleClick(sender As Object, e As EventArgs) Handles gridControl.DoubleClick

        OpenCard(GridView1.GetRowCellValue(GridView1.FocusedRowHandle, GridView1.Columns("Group Code")))
    End Sub
    Private Sub BarButtonItem6_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem6.ItemClick
        RefreshList()
    End Sub
#End Region


End Class