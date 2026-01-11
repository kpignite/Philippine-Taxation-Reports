Public Class Login
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        GetConnectionSettings()
        If Not connect(True) Then
            Application.Exit()
        End If
        Me.Icon = My.Resources.Icon
        Me.Text = ApplicationName
        RibbonControl.Minimized = True
        RibbonControl.Enabled = False
        GetCompanies()
        If My.Settings.LastCompany <> "" Then
            cmbCompany.EditValue = My.Settings.LastCompany
            CheckEdit1.Checked = True
        End If
    End Sub

#Region "Functions"
    Private Sub GetCompanies()
        Dim clsDA As New clsDataAccess
        gStrSql = "SELECT RTRIM(INTERID) [Company ID],RTRIM(CMPNYNAM) [Company Name] FROM SY01500"
        gDT = clsDA.ExecuteQuery(gStrSql).Tables(0)
        cmbCompany.Properties.DataSource = gDT
        cmbCompany.Properties.DisplayMember = "Company Name"
        cmbCompany.Properties.ValueMember = "Company ID"
    End Sub
    Private Function Login() As Boolean
        Try
            Dim _clsDA As New clsDataAccess
            gStrSql = "SELECT [User ID],[Fullname],[Password],[Group Code],[User Status] FROM [dbo].[IISILOC_User_Maintenance] WHERE [User ID] = '" & txtUserID.Text & "' AND Password = '" & Encrypt(txtPassword.Text) & "' "
            gDT = _clsDA.ExecuteQuery(gStrSql).Tables(0)
            If gDT.Rows.Count <> 0 Then
                gDataRow = gDT.Rows(0)
                If gDataRow("User Status") = "Inactive" Then
                    ShowErrorMsg("User ID is inactive.Please contact your Administrator.")
                    Login = False
                Else
                    LoggedUserID = txtUserID.Text
                    LoggedUserLevel = IIf(IsDBNull(gDataRow("Group Code")), "", gDataRow("Group Code"))
                    Login = True
                End If
            Else
                If txtUserID.Text = My.Settings.Username And txtPassword.Text = My.Settings.Password Then
                    LoggedUserID = txtUserID.Text
                    LoggedUserLevel = DefaultUserLevel
                    Login = True
                    
                Else
                    ShowErrorMsg("User ID/Password is incorrect")
                    Login = False
                End If
            End If
        Catch ex As Exception
            ShowErrorMsg(ex.ToString)
            Login = False
        Finally
            If Login Then
                LoggedCompanyName = cmbCompany.Text
                LoggedCompanyID = cmbCompany.EditValue
                If CheckEdit1.Checked Then
                    My.Settings.LastCompany = cmbCompany.EditValue
                Else
                    My.Settings.LastCompany = ""
                End If
                My.Settings.Save()
            End If
            'Login = True
        End Try
    End Function

#End Region
#Region "Form Events"
    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        If Login() Then
            Me.Hide()
            Dim frm As New Hompage
            frm.ShowDialog()
        End If
    End Sub
#End Region
    
    Private Sub txtUserID_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUserID.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextKeydown()
        End If
    End Sub


    Private Sub TextKeydown()
        If txtUserID.Text <> "" And txtPassword.Text <> "" Then
            SimpleButton1_Click(Nothing, Nothing)
        Else
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txtPassword_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPassword.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextKeydown()
        End If
    End Sub
End Class