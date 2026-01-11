Imports DevExpress.XtraEditors
Imports DevExpress.XtraBars

Public Class Vendor
#Region "Variables"
    Public RefreshList As Boolean
    Dim NewRecord As Boolean
    Dim OldBranchCode As String
    Dim CurrentID As Integer
#End Region

    Public Sub New(ByVal pID As Integer)
        ' This call is required by the designer.
        InitializeComponent()
        Me.Icon = My.Resources.Icon
        CurrentID = pID
        SetData(CurrentID)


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
    Private Sub SetData(ByVal pID As String)
        Try
            Dim _clsDA As New clsDataAccess
            gStrSql = "SELECT * FROM [IISILOC_OtherVendor] WHERE [ID] = " & pID & ""
            gDT = _clsDA.ExecuteQuery(gStrSql).Tables(0)
            If gDT.Rows.Count <> 0 Then
                gDataRow = gDT.Rows(0)
                txtTIN.ReadOnly = True
                txtBranchCode.ReadOnly = True
                txtTIN.Text = gDataRow("TIN")
                txtBranchCode.Text = gDataRow("Branch Code")
                txtName.Text = gDataRow("Name")
                txtFName.Text = gDataRow("First Name")
                txtMName.Text = gDataRow("Middle Name")
                txtLName.Text = gDataRow("Last Name")
                txtAddress1.Text = gDataRow("Address 1")
                txtAddress2.Text = gDataRow("Address 2")
                NewRecord = False
            Else
                txtTIN.ReadOnly = False
                NewRecord = True
            End If
        Catch ex As Exception
            ShowErrorMsg(ex.ToString)
        Finally
            txtBranchCode.ReadOnly = False
        End Try
    End Sub


    Private Function ValidateTINandBranch() As Boolean
        Dim Result As Boolean = False
        Dim clsDA As New clsDataAccess
        Try
            gStrSql = "SELECT * FROM [IISILOC_OtherVendor] WHERE [TIN] = '" & txtTIN.Text.Trim & "' AND [Branch Code] = '" & txtBranchCode.Text.Trim & "' AND [ID] <> " & CurrentID & " "
            gDT = clsDA.ExecuteQuery(gStrSql).Tables(0)
            If gDT.Rows.Count <> 0 Then
                ShowErrorMsg("TIN " & txtTIN.Text & " and Branch Code" & txtBranchCode.Text.Trim & " already exists.")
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
            clsDA.BeginTrans()
            gStrSql = " DELETE FROM [IISILOC_OtherVendor] WHERE [ID] = " & CurrentID & ""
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

    Private Function ValidateBranch() As Boolean
        If txtBranchCode.Text.Length < 4 Then
            DxErrorProvider1.SetError(txtBranchCode, "Branch Code must have atleast 4 characters")
            ValidateBranch = False
        Else
            DxErrorProvider1.SetError(txtBranchCode, "")
            ValidateBranch = True
        End If
    End Function

    Private Function ValidateTIN() As Boolean
        If txtTIN.Text.Length <> 9 Then
            DxErrorProvider1.SetError(txtTIN, "TIN must be 9 characters")
            ValidateTIN = False
        Else
            DxErrorProvider1.SetError(txtTIN, "")
            ValidateTIN = True
        End If
    End Function

    Private Function SaveData()
        Dim _Result As Boolean
        Dim clsDA As New clsDataAccess
        Try
            clsDA.BeginTrans()
            If NewRecord Then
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
                gStrSql &= " '" & ReplaceSpecialChar(txtTIN.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(txtBranchCode.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(txtName.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(txtLName.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(txtFName.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(txtMName.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(txtAddress1.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(txtAddress2.Text) & "')"
                NewRecord = False
            Else
                gStrSql = "UPDATE [dbo].[IISILOC_OtherVendor] SET [Name]= '" & ReplaceSpecialChar(txtName.Text) & "' "
                gStrSql &= " , [Last Name]= '" & ReplaceSpecialChar(txtLName.Text) & "'"
                gStrSql &= " , [First Name]= '" & ReplaceSpecialChar(txtFName.Text) & "'"
                gStrSql &= " , [Middle Name]= '" & ReplaceSpecialChar(txtMName.Text) & "'"
                gStrSql &= " , [Address 1]= '" & ReplaceSpecialChar(txtAddress1.Text) & "'"
                gStrSql &= " , [Address 2]= '" & ReplaceSpecialChar(txtAddress2.Text) & "'"
                gStrSql &= " , [Branch Code]= '" & ReplaceSpecialChar(txtBranchCode.Text) & "'"
                gStrSql &= " WHERE [ID] = " & CurrentID & " "
            End If
            clsDA.ExecuteNonQuery(gStrSql)
            clsDA.CommitTrans()
            _Result = True
            RefreshList = True
            Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
            clsDA.RollBackTrans()
        End Try
        Return _Result
    End Function


#End Region

#Region "Form Events"
    Private Sub BarButtonItem1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick

        'If txtTIN.Text = "" Then
        '    DxErrorProvider1.SetError(txtTIN, "TIN is required")
        '    Exit Sub
        'Else
        '    DxErrorProvider1.SetError(txtTIN, "")
        'End If

        'If txtBranchCode.Text = "" Then
        '    DxErrorProvider1.SetError(txtBranchCode, "Branch Code is required")
        '    Exit Sub
        'Else
        '    DxErrorProvider1.SetError(txtBranchCode, "")
        'End If

        'If txtTIN.Text.Length <> 9 Then
        '    DxErrorProvider1.SetError(txtTIN, "TIN must be 9 characters")
        '    Exit Sub
        'Else
        '    DxErrorProvider1.SetError(txtTIN, "")
        'End If

        'If txtBranchCode.Text.Length < 4 Then
        '    DxErrorProvider1.SetError(txtBranchCode, "Branch Code must have atleast 4 characters")
        '    Exit Sub
        'Else
        '    DxErrorProvider1.SetError(txtBranchCode, "")
        'End If
        If Not ValidateBranch() Or Not ValidateTIN() Then
            Exit Sub
        End If

        If XtraMessageBox.Show("Do you want to save the data?", "Confirmation", MessageBoxButtons.YesNo) = System.Windows.Forms.DialogResult.Yes Then
            If SaveData() Then
                XtraMessageBox.Show(gSavedSucessPrompt)
            End If
        End If
    End Sub
    Private Sub BarButtonItem2_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem2.ItemClick
        If XtraMessageBox.Show("Do you want to delete the data?", "Confirmation", MessageBoxButtons.YesNo) = System.Windows.Forms.DialogResult.Yes Then
            If DeleteData() Then
                XtraMessageBox.Show(gDeletedSucessPrompt)
            End If
        End If
    End Sub
    Private Sub txtTIN_Validated(sender As Object, e As EventArgs) Handles txtTIN.Validated
        If Not txtTIN.ReadOnly And txtTIN.Text <> "" Then
            'If txtTIN.Text.Length <> 9 Then
            '    DxErrorProvider1.SetError(txtTIN, "TIN must be 9 characters")
            '    Exit Sub
            'Else
            '    DxErrorProvider1.SetError(txtTIN, "")
            'End If
            If Not ValidateTIN() Then
                Exit Sub
            End If
            If ValidateTINandBranch() Then
                txtTIN.Text = ""
            End If
        End If
    End Sub

    Private Sub txtBranchCode_Validated(sender As Object, e As EventArgs) Handles txtBranchCode.Validated
        'If txtBranchCode.Text.Length < 4 Then
        '    DxErrorProvider1.SetError(txtBranchCode, "Branch Code must have atleast 4 characters")
        '    Exit Sub
        'Else
        '    DxErrorProvider1.SetError(txtBranchCode, "")
        'End If
        If Not ValidateBranch() Then
            Exit Sub
        End If
        If Not txtBranchCode.ReadOnly And txtBranchCode.Text <> "" Then
            If ValidateTINandBranch() Then
                txtBranchCode.Text = ""
            End If
        End If
    End Sub
#End Region





    Private Sub Vendor_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class