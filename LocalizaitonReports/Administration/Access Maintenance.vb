Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraBars

Public Class Access_Maintenance
#Region "Variables"
    Public RefreshList As Boolean
#End Region

#Region "Constructor"
    Public Sub New(ByVal pGroupCode As String)
        InitializeComponent()
        SetData(pGroupCode)
        Me.Icon = My.Resources.Icon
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
#End Region

#Region "Functions"
    Private Sub SetData(ByVal pGrpCode As String)
        Try
            Dim _clsDA As New clsDataAccess
            gStrSql = "SELECT * FROM [IISILOC_Access_Maintenance] WHERE [Group Code] = '" & pGrpCode & "'"
            gDT = _clsDA.ExecuteQuery(gStrSql).Tables(0)
            If gDT.Rows.Count <> 0 Then
                gDataRow = gDT.Rows(0)
                txtGroupCode.ReadOnly = True
                txtGroupCode.Text = pGrpCode
                txtDescription.Text = IIf(IsDBNull(gDataRow("Description")), "", gDataRow("Description"))
            Else
                txtGroupCode.ReadOnly = False
                txtGroupCode.Text = ""
            End If
            cmbGroupName.Text = "All"
            ShowItems(pGrpCode)
        Catch ex As Exception
            ShowErrorMsg(ex.ToString)
        End Try
    End Sub
    Private Sub ShowItems(ByVal pGrpCode As String)
        Dim LocalDt As DataTable
        If pGrpCode = "" Then
            pGrpCode = "DEFAULT"
        End If
        gStrSql = " SELECT (CASE WHEN [Group Code] = 'DEFAULT' THEN '' ELSE [Group Code] END) [Group Code]" '0
        gStrSql &= " ,[Description]" '1
        gStrSql &= " ,[Form ID]" '2
        gStrSql &= " ,[Form Name]" '3
        gStrSql &= " ,[Menu Group ID]" '4
        gStrSql &= " ,[Menu Group Name]" '5
        gStrSql &= " ,CAST([View] AS BIT) [View]" '6
        gStrSql &= " ,CAST([Insert/Modify] AS BIT) [Insert/Modify]" '6
        gStrSql &= " ,CAST([Delete] AS BIT) [Delete]"
        gStrSql &= " FROM [dbo].[IISILOC_Access_Maintenance] WHERE [Group Code] = '" & pGrpCode & "' "
        If cmbGroupName.Text <> "All" Then
            gStrSql &= " AND [Menu Group Name] = '" & cmbGroupName.Text & "' "
        End If
        Dim clsDA As New clsDataAccess
        LocalDt = clsDA.ExecuteQuery(gStrSql).Tables(0)
        GridControlWayOrderItems.DataSource = LocalDt
        GridView1.BestFitColumns()
        GridView1.OptionsView.ColumnAutoWidth = False
        Dim LeftAlign() As String = {"Description"}
        For Each LeftAlignCol As String In LeftAlign
            GridView1.Columns(LeftAlignCol).AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Next
        Dim Editable() As String = {"View", "Insert/Modify", "Delete"}
        For Each EditableCol As String In Editable
            GridView1.Columns(EditableCol).OptionsColumn.ReadOnly = False
        Next

        Dim HideColum() As String = {"Group Code", "Description", "Form ID", "Menu Group ID"}
        For Each HideColumnIndex As String In HideColum
            GridView1.Columns(HideColumnIndex).Visible = False
        Next

    End Sub

    Private Function ValidateGroupCode() As Boolean
        Dim Result As Boolean = False
        Dim clsDA As New clsDataAccess
        Try
            gStrSql = "SELECT * FROM [IISILOC_Access_Maintenance] WHERE [Group Code] = '" & txtGroupCode.Text & "'"
            gDT = clsDA.ExecuteQuery(gStrSql).Tables(0)
            If gDT.Rows.Count <> 0 Then
                ShowErrorMsg("Group Code " & txtGroupCode.Text & " already exists.")
                Result = True
            End If
        Catch ex As Exception
            ShowErrorMsg(ex.ToString)
        End Try
        Return Result
    End Function

    Private Function DeleteData()
        Dim Result As Boolean = False
        Dim clsDA As New clsDataAccess
        Try
            gStrSql = "SELECT * FROM [IISILOC_User_Maintenance] WHERE [Group Code] = '" & txtGroupCode.Text & "'"
            gDT = clsDA.ExecuteQuery(gStrSql).Tables(0)
            If gDT.Rows.Count <> 0 Then
                ShowErrorMsg("Cannot delete " & txtGroupCode.Text & " because it is being used.")
                Return Result
            End If
            clsDA.BeginTrans()
            gStrSql = " DELETE FROM [dbo].[Access IISILOC_Access_Maintenance] WHERE [Group Code] = '" & ReplaceSpecialChar(txtGroupCode.Text) & "' "
            clsDA.ExecuteNonQuery(gStrSql)

            clsDA.CommitTrans()
            Result = True
            RefreshList = True
            Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Catch ex As Exception
            ShowErrorMsg(ex.ToString)
            clsDA.RollBackTrans()
        End Try
        Return Result
    End Function

    Private Function SaveData(ByVal pClose As Boolean)
        Dim Result As Boolean = False


        If txtGroupCode.Text = "" Then
            DxErrorProvider1.SetError(txtGroupCode, "Group Code is required")
            Result = False
            Return Result
        Else
            DxErrorProvider1.SetError(txtGroupCode, "")
        End If


        Dim clsDA As New clsDataAccess
        Try
            clsDA.BeginTrans()

            gStrSql = " DELETE FROM [dbo].[IISILOC_Access_Maintenance] WHERE [Group Code] = '" & ReplaceSpecialChar(txtGroupCode.Text) & "' "
            If cmbGroupName.Text <> "All" Then
                gStrSql &= " AND [Menu Group Name] = '" & cmbGroupName.Text & "' "
            End If
            clsDA.ExecuteNonQuery(gStrSql)

            For i As Integer = 0 To GridView1.DataRowCount - 1
                gStrSql = "  INSERT INTO [dbo].[IISILOC_Access_Maintenance]"
                gStrSql &= " ([Group Code]"
                gStrSql &= " ,[Description]"
                gStrSql &= " ,[Form ID]"
                gStrSql &= " ,[Form Name]"
                gStrSql &= " ,[Menu Group ID]"
                gStrSql &= " ,[Menu Group Name]"
                gStrSql &= " ,[View]"
                gStrSql &= " ,[Insert/Modify]"
                gStrSql &= " ,[Delete])"
                gStrSql &= " VALUES("
                gStrSql &= " '" & ReplaceSpecialChar(txtGroupCode.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(txtDescription.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar((GridView1.GetRowCellValue(i, "Form ID").ToString())) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar((GridView1.GetRowCellValue(i, "Form Name").ToString())) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar((GridView1.GetRowCellValue(i, "Menu Group ID").ToString())) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar((GridView1.GetRowCellValue(i, "Menu Group Name").ToString())) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(IIf(GridView1.GetRowCellValue(i, "View").ToString() = "True", 1, 0)) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(IIf(GridView1.GetRowCellValue(i, "Insert/Modify").ToString() = "True", 1, 0)) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(IIf(GridView1.GetRowCellValue(i, "Delete").ToString() = "True", 1, 0)) & "')"
                clsDA.ExecuteNonQuery(gStrSql)
            Next i
            clsDA.CommitTrans()
            Result = True
            If pClose Then
                RefreshList = True
                Me.DialogResult = System.Windows.Forms.DialogResult.OK
            End If
        Catch ex As Exception
            ShowErrorMsg(ex.ToString)
            clsDA.RollBackTrans()
        End Try
        Return Result
    End Function


#End Region

#Region "Form Methods"
    Private Sub BarButtonItem1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick
        If XtraMessageBox.Show("Do you want to save this group?", "Confirmation", MessageBoxButtons.YesNo) = System.Windows.Forms.DialogResult.Yes Then
            txtDescription.Focus()
            If SaveData(True) Then
                ShowInfoMsg(gSavedSucessPrompt)
            End If
        End If
    End Sub

    Private Sub BarButtonItem2_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem2.ItemClick
        If XtraMessageBox.Show("Do you want to delete this Group?", "Confirmation", MessageBoxButtons.YesNo) = System.Windows.Forms.DialogResult.Yes Then
            If DeleteData() Then
                ShowInfoMsg(gDeletedSucessPrompt)
            End If
        End If
    End Sub

    Private Sub cmbGroupName_SelectedValueChanged(sender As Object, e As EventArgs) Handles cmbGroupName.SelectedValueChanged
        If Not txtGroupCode.ReadOnly Then
            ShowItems("")
        Else
            ShowItems(txtGroupCode.Text)
        End If

    End Sub
    Private Sub txtGroupCode_Validated(sender As Object, e As EventArgs) Handles txtGroupCode.Validated
        If Not txtGroupCode.ReadOnly And txtGroupCode.Text <> "" Then
            If ValidateGroupCode() Then
                txtGroupCode.Text = ""
            End If
        End If

    End Sub
#End Region


End Class