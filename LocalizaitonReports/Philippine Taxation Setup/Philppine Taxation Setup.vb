Imports DevExpress.XtraEditors
Imports DevExpress.XtraBars

Public Class Philppine_Taxation_Setup
#Region "Variables"
    Dim NewRecord As Boolean
#End Region

    Public Sub New()
        InitializeComponent()
        SetData()
        Me.Icon = My.Resources.Icon
        Dim I As Integer
        For I = 0 To RibbonControl.Items.Count - 1
            'Dim Item As BarButtonItem = RibbonControl.Items(I)
            'If Item.Tag <> "" Then
            '    Dim OutPutArray As String() = Item.Tag.Split({";"}, StringSplitOptions.None)
            '    If OutPutArray.Length > 0 Then
            '        Item.Enabled = GetScreenAccess(OutPutArray(0), OutPutArray(1), OutPutArray(2))
            '    End If
            'Else
            '    Item.Enabled = True
            ' End If
        Next

    End Sub

#Region "Functions"
    Private Sub SetData()
        Try
            txtGPCompnayName.Text = LoggedCompanyName
            txtGPAddress.Text = loggedCompanyAdress
            txtGPVATReg.Text = LoggedCompanyTIN
            Dim clsDA As New clsDataAccess
            gStrSql = "SELECT * FROM [IISILOC_PhilTax_Setup]"
            gDT = clsDA.ExecuteQuery(gStrSql).Tables(0)
            If gDT.Rows.Count <> 0 Then
                gDataRow = gDT.Rows(0)
                txtSPName.Text = gDataRow("Software Providers Name")
                txtSPAddress.Text = gDataRow("Software Providers Address")
                txtSPAddress2.Text = gDataRow("Software Providers Address 2")
                txtSPVATReg.Text = gDataRow("Software Providers TIN")
                txtSPPermittoUse.Text = gDataRow("Permit to Use No")
                txtSPProvision.Text = gDataRow("Provision for Accreditation No")
                txtSPSystemVersion.Text = gDataRow("System Name and Version")
                txtSPDateIssued.Text = gDataRow("Date Issued")
                txtSPValidUntil.Text = gDataRow("Valid Until")
                txtSignatoryName.Text = gDataRow("Signatory Name")
                txtSignatoryPosition.Text = gDataRow("Signatory Position")
                txtSignatoryTin.Text = gDataRow("Signatory TIN")
                NewRecord = False
            Else
                txtSPValidUntil.Text = Today
                txtSPDateIssued.Text = Today
                NewRecord = True
            End If
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        End Try
    End Sub

    Private Function SaveData()
        Dim Result As Boolean = False
        Dim clsDA As New clsDataAccess
        Try
            If NewRecord Then
                gStrSql = " INSERT INTO [dbo].[IISILOC_PhilTax_Setup]"
                gStrSql &= "  ([Software Providers Name]"
                gStrSql &= "  ,[Software Providers Address]"
                gStrSql &= "  ,[Software Providers Address 2]"
                gStrSql &= "  ,[Software Providers TIN]"
                gStrSql &= "  ,[Provision for Accreditation No]"
                gStrSql &= "  ,[System Name and Version]"
                gStrSql &= "  ,[Permit to Use No]"
                gStrSql &= "  ,[Date Issued]"
                gStrSql &= "  ,[Signatory Name]"
                gStrSql &= "  ,[Signatory Position]"
                gStrSql &= "  ,[Signatory TIN]"
                gStrSql &= "  ,[Valid Until])"
                gStrSql &= "   VALUES("
                gStrSql &= " '" & ReplaceSpecialChar(txtSPName.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(txtSPAddress.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(txtSPAddress2.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(txtSPVATReg.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(txtSPProvision.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(txtSPSystemVersion.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(txtSPPermittoUse.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(txtSPDateIssued.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(txtSignatoryName.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(txtSignatoryPosition.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(txtSignatoryTin.Text) & "'"
                gStrSql &= " ,'" & ReplaceSpecialChar(txtSPValidUntil.Text) & "')"
            Else
                gStrSql = "  Update [dbo].[IISILOC_PhilTax_Setup]"
                gStrSql &= "   SET [Software Providers Name] = '" & ReplaceSpecialChar(txtSPName.Text) & "'"
                gStrSql &= "  ,[Software Providers Address] = '" & ReplaceSpecialChar(txtSPAddress.Text) & "'"
                gStrSql &= "  ,[Software Providers Address 2] = '" & ReplaceSpecialChar(txtSPAddress2.Text) & "'"
                gStrSql &= "  ,[Software Providers TIN] = '" & ReplaceSpecialChar(txtSPVATReg.Text) & "'"
                gStrSql &= "  ,[Provision for Accreditation No] = '" & ReplaceSpecialChar(txtSPProvision.Text) & "'"
                gStrSql &= "  ,[System Name and Version] ='" & ReplaceSpecialChar(txtSPSystemVersion.Text) & "'"
                gStrSql &= "  ,[Permit to Use No] ='" & ReplaceSpecialChar(txtSPPermittoUse.Text) & "'"
                gStrSql &= "  ,[Date Issued] = '" & ReplaceSpecialChar(txtSPDateIssued.Text) & "'"
                gStrSql &= "  ,[Signatory Name] = '" & ReplaceSpecialChar(txtSignatoryName.Text) & "'"
                gStrSql &= "  ,[Signatory Position] = '" & ReplaceSpecialChar(txtSignatoryPosition.Text) & "'"
                gStrSql &= "  ,[Signatory TIN] = '" & ReplaceSpecialChar(txtSignatoryTin.Text) & "'"
                gStrSql &= "  ,[Valid Until] = '" & ReplaceSpecialChar(txtSPValidUntil.Text) & "'"
            End If
            clsDA.ExecuteNonQuery(gStrSql)
            NewRecord = False
            clsDA.CommitTrans()
            Result = True
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
            clsDA.RollBackTrans()
        End Try
        Return Result
    End Function


#End Region

#Region "Form Procedures"
    Private Sub BarButtonItem1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick
        If SaveData() Then
            ShowInfoMsg(gSavedSucessPrompt + vbCrLf + "Re-Open the application to apply changes.")
        End If
    End Sub
#End Region

    Private Sub Philppine_Taxation_Setup_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class