Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraBars

Public Class User_Maintenance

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
    Private Sub SetRepositoryUserGroup()
        Dim LocalDt As DataTable
        Dim strSQL As String = ""
        strSQL = "SELECT [Group Code],Description FROM [IISILOC_Access_Maintenance] WHERE [Group Code] <> 'DEFAULT' GROUP BY [Group Code],Description "
        Dim clsDA As New clsDataAccess
        LocalDt = clsDA.ExecuteQuery(strSQL).Tables(0)
        RepositoryGroupCode.DataSource = LocalDt
        RepositoryGroupCode.DisplayMember = "Group Code"
        RepositoryGroupCode.ValueMember = "Group Code"

    End Sub

    Private Sub RefreshList()
        Dim LocalDt As DataTable
        Dim strSQL As String = ""
        strSQL = "SELECT [User ID],[Fullname],[Password],[Group Code],[User Status] FROM [IISILOC_User_Maintenance]"
        Dim clsDA As New clsDataAccess
        LocalDt = clsDA.ExecuteQuery(strSQL).Tables(0)
        GridControlWayOrderItems.DataSource = LocalDt
        GridView1.BestFitColumns()
        GridView1.OptionsView.ColumnAutoWidth = False
        Dim Index As Integer
        For Index = 0 To 4
            GridView1.Columns(Index).AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
            GridView1.Columns(Index).AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
            GridView1.Columns(Index).OptionsColumn.ReadOnly = True
        Next

        Dim LeftAlign() As Integer = {0, 1}
        For Each LeftAlignCol As Integer In LeftAlign
            GridView1.Columns(LeftAlignCol).AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Next


        Dim Editable() As Integer = {2, 3, 4}
        For Each EditableCol As Integer In Editable
            GridView1.Columns(EditableCol).OptionsColumn.ReadOnly = False
        Next


        Dim PasswordRepoSirtory As New RepositoryItemTextEdit
        PasswordRepoSirtory.PasswordChar = "*"

        GridView1.Columns(2).OptionsColumn.ReadOnly = False
        GridView1.Columns(2).ColumnEdit = PasswordRepoSirtory
        GridView1.Columns(2).ColumnEdit.NullText = ""



        Dim UserStatusRepoSitory As New RepositoryItemComboBox
        UserStatusRepoSitory.Items.Add("Active")
        UserStatusRepoSitory.Items.Add("Inactive")

        GridView1.Columns(4).OptionsColumn.ReadOnly = False
        GridView1.Columns(4).ColumnEdit = UserStatusRepoSitory
        GridView1.Columns(4).ColumnEdit.NullText = ""

        SetRepositoryUserGroup()
        GridView1.Columns(3).OptionsColumn.ReadOnly = False
        GridView1.Columns(3).ColumnEdit = RepositoryGroupCode
        GridView1.Columns(3).OptionsFilter.FilterBySortField = DevExpress.Utils.DefaultBoolean.True
        GridView1.Columns(3).ColumnEdit.NullText = ""

        For i As Integer = 0 To GridView1.DataRowCount - 1
            GridView1.SetRowCellValue(i, GridView1.Columns("Password"), Decrypt(GridView1.GetRowCellValue(i, "Password").ToString()))
            GridView1.UpdateCurrentRow()
        Next
    End Sub

    Private Sub RefreshUser()
        gStrSql = "EXEC [IISILOC_Refresh_GPUser]"
        Dim clsDA As New clsDataAccess
        clsDA.ExecuteNonQuery(gStrSql)
        RefreshList()
        ShowInfoMsg("Process Successfully Completed")
    End Sub

#End Region

#Region "Form Methods"
    Private Sub BarButtonItem1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick
        Dim clsDA As New clsDataAccess
        Try
            clsDA.BeginTrans()
            For i As Integer = 0 To GridView1.DataRowCount - 1
                gStrSql = " UPDATE [IISILOC_User_Maintenance]"
                gStrSql &= " SET [Password] = '" & Encrypt(ReplaceSpecialChar(GridView1.GetRowCellValue(i, "Password").ToString())) & "'"
                gStrSql &= " ,[Group Code] = '" & ReplaceSpecialChar(GridView1.GetRowCellValue(i, "Group Code").ToString()) & "'"
                gStrSql &= " ,[User Status] = '" & ReplaceSpecialChar(GridView1.GetRowCellValue(i, "User Status").ToString()) & "'"
                gStrSql &= " WHERE [User ID] = '" & ReplaceSpecialChar(GridView1.GetRowCellValue(i, "User ID").ToString()) & "'"
                clsDA.ExecuteNonQuery(gStrSql)
            Next
            clsDA.CommitTrans()
            ShowInfoMsg(gSavedSucessPrompt)
            RefreshList()
        Catch ex As Exception
            clsDA.RollBackTrans()
            ShowErrorMsg(ex.Message.ToString)
        End Try
    End Sub
    Private Sub User_Maintenance_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RefreshList()
        Me.Icon = My.Resources.Icon
    End Sub

    Private Sub BarButtonItem6_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem6.ItemClick
        RefreshUser()
    End Sub
#End Region

End Class