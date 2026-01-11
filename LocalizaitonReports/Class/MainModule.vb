Imports Microsoft.Win32
Imports System.Data.SqlClient
Imports System.Text
Imports DevExpress.XtraEditors


Module MainModule

#Region " Global Varibles "

    Public CompanyName As String = "PSACC"
    Public ApplicationName As String = "Philippine Taxation Reports"
    Public Const gMsgRequiredFields As String = "Please fill-up required all fields."

    Public LoggedUserID As String = "KEVIN"
    Public LoggedUserLevel As String


    Public LoggedMachineName As String = Environment.MachineName

    Public gServerName As String
    Public gDatabase As String
    Public gUserID As String
    Public gPassword As String

    Public SqlConn As SqlConnection
    Public gCmd As SqlCommand
    Public gDataRow As DataRow
    Public gDR As SqlDataReader
    Public gDT As New DataTable
    Public gClsDa As New clsDataAccess
    Public gStrSql As String


    Public gSavedSucessPrompt = "Saved Sucessfully"
    Public gDeletedSucessPrompt = "Deleted Sucessfully"
    'Public SuperAdmin As String = "SUPERUSER"
    'Public SuperAdminPwd As String = "P@ssw0rd898"

    Public DefaultUserLevel = "*DEFAULT-ADMIN*"
#End Region

#Region "Company Details"
    Public LoggedCompanyID As String = "EKSI"
    Public LoggedCompanyName As String
    Public LoggedCompanyTIN As String
    Public LoggedCompanyBranch As String
    Public LoggedCompanyRDO As String
    Public loggedCompanyAdress As String
    Public loggedCompanyZipCode As String
    Public loggedSignatoryName As String
    Public loggedSignatoryPosition As String
    Public loggedSignatoryTIN As String

    Public Sub SetCompanyInformation(ByVal pCompanyID As String)
        Try
            Dim _clsDA As New clsDataAccess
            gStrSql = "SELECT CMPNYNAM,LEFT(REPLACE(TAXREGTN,'-',''),9) AS [TIN],UDCOSTR1,UDCOSTR2,RTRIM(ADDRESS1) + ' ' + RTRIM(ADDRESS2) + ' ' + RTRIM(ADDRESS3) + RTRIM(CITY) CompanyAddress,ZIPCODE FROM [SY01500] WHERE [INTERID] = '" & pCompanyID & "'"
            gDT = _clsDA.ExecuteQuery(gStrSql).Tables(0)
            If gDT.Rows.Count <> 0 Then
                gDataRow = gDT.Rows(0)
                LoggedCompanyID = pCompanyID
                LoggedCompanyName = gDataRow("CMPNYNAM").ToString.Trim
                LoggedCompanyTIN = gDataRow("TIN").ToString.Trim
                LoggedCompanyBranch = gDataRow("UDCOSTR1").ToString.Trim
                LoggedCompanyRDO = gDataRow("UDCOSTR2").ToString.Trim
                loggedCompanyAdress = gDataRow("CompanyAddress").ToString.Trim
                loggedCompanyZipCode = gDataRow("ZIPCODE").ToString.Trim
               
            End If
        Catch ex As Exception
            ShowErrorMsg(ex.ToString)
        End Try
    End Sub
    Public Sub SetPhilTaxCompanyInformation()
        Try
            Dim _clsDA As New clsDataAccess
            gStrSql = "SELECT * FROM IISILOC_PhilTax_Setup"
            gDT = _clsDA.ExecuteQuery(gStrSql).Tables(0)
            If gDT.Rows.Count <> 0 Then
                gDataRow = gDT.Rows(0)
                loggedSignatoryName = gDataRow("Signatory Name").ToString.Trim
                loggedSignatoryPosition = gDataRow("Signatory Position").ToString.Trim
                loggedSignatoryTIN = gDataRow("Signatory TIN").ToString.Trim
            End If
        Catch ex As Exception
            ShowErrorMsg(ex.ToString)
        End Try
    End Sub
#End Region

#Region " Functions "
    Public Function Confirm(ByVal strMessage As String) As Boolean
        Return MsgBox(strMessage, MsgBoxStyle.YesNo + MsgBoxStyle.Question, ApplicationName) = MsgBoxResult.Yes
    End Function
    Public Sub ShowErrorMsg(ByVal strErrorMsg As String)
        XtraMessageBox.Show(strErrorMsg, ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error)
        'MsgBox("" & ex.Message, MsgBoxStyle.Critical, ApplicationName)
    End Sub
    Public Sub ShowInfoMsg(ByVal pMsg As String)
        XtraMessageBox.Show(pMsg, ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Information)
        'MsgBox(pMsg, MsgBoxStyle.Information, ApplicationName)
    End Sub

    Public Function ReplaceSpecialChar(ByVal pString As String, ByVal PLen As Integer)
        Dim newString As String = Mid(pString, 1, PLen)
        newString = Replace(newString, "'", "''")
        newString = Replace(newString, ",", "")
        newString = Replace(newString, "&", "")
        newString = Replace(newString, ".", "")
        newString = Replace(newString, ":", "")
        Return newString

    End Function

    Public Function ReplaceSpecialChar(ByVal pString As String)
        Dim newString As String = pString
        newString = Replace(newString, "'", "''")
        newString = Replace(newString, ",", "")
        newString = Replace(newString, "&", "")
        Return newString
    End Function

    Public Function ReplaceSpecialCharMAP(ByVal pString As String)
        Dim newString As String = pString
        newString = Replace(newString, "&", "AND")
        newString = Replace(newString, ",", "")
        newString = Replace(newString, "Ñ", "N")
        newString = Replace(newString, "ñ", "n")
        newString = Replace(newString, "!", "")
        newString = Replace(newString, "@", "")
        Return newString
    End Function

    Public Sub GetConnectionSettings()

        gServerName = My.Settings.Servername
        gDatabase = My.Settings.Databasename
        gUserID = My.Settings.Username
        gPassword = My.Settings.Password
      
        'Try
        '    Dim LSectionName As String = "Connection Settings"
        '    Dim regKey As RegistryKey
        '    regKey = Registry.LocalMachine.OpenSubKey("SOFTWARE", True)
        '    regKey.CreateSubKey(CompanyName)
        '    regKey.Close()

        '    regKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\" & CompanyName, True)
        '    regKey.CreateSubKey(ApplicationName)
        '    regKey.Close()

        '    regKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\" & CompanyName & "\" & ApplicationName, True)
        '    regKey.CreateSubKey(LSectionName)
        '    regKey.Close()

        '    regKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\" & CompanyName & "\" & ApplicationName & "\" & LSectionName, True)
        '    If pMethod = "GET" Then
        '        gServerName = regKey.GetValue("Server", "Server")
        '        gDatabase = regKey.GetValue("Database", "Database")
        '        gUserID = regKey.GetValue("User", "User")
        '        gPassword = regKey.GetValue("Password", "Password")

        '        gServerNameNAV = regKey.GetValue("NAV Server", "Server")
        '        gDatabaseNAV = regKey.GetValue("NAV Database", "Database")
        '        gUserIDNAV = regKey.GetValue("NAV User", "User")
        '        gPasswordNAV = regKey.GetValue("NAV Password", "Password")
        '        gNAVCompanyName = regKey.GetValue("NAV Company", "")
        '    Else
        '        If pSource = "ALL" Or pSource = "PTOP" Then
        '            regKey.SetValue("Server", gServerName)
        '            regKey.SetValue("Database", gDatabase)
        '            regKey.SetValue("User", gUserID)
        '            regKey.SetValue("Password", gPassword)
        '        ElseIf pSource = "ALL" Or pSource = "NAV" Then

        '            regKey.SetValue("NAV Server", gServerNameNAV)
        '            regKey.SetValue("NAV Database", gDatabaseNAV)
        '            regKey.SetValue("NAV User", gUserIDNAV)
        '            regKey.SetValue("NAV Password", gPasswordNAV)
        '            regKey.SetValue("NAV Company", gNAVCompanyName)
        '        End If

        '    End If
        '    regKey.Close()
        '    SaveGetSettings = True
        'Catch ex As Exception

        '    SaveGetSettings = False
        'End Try
    End Sub


    Public Function connect(ByVal pUseDynamicsDB As Boolean) As Boolean
        Try
            If pUseDynamicsDB Then
                SqlConn = New SqlConnection("DATA SOURCE=" & Trim(gServerName) & _
                         ";INITIAL CATALOG=" & Trim(gDatabase) & _
                         ";PERSIST SECURITY INFO=FALSE" & _
                         ";UID=" & Trim(gUserID) & ";PASSWORD=" & Trim(gPassword) & ";")
            Else
                SqlConn = New SqlConnection("DATA SOURCE=" & Trim(gServerName) & _
                         ";INITIAL CATALOG=" & Trim(LoggedCompanyID) & _
                         ";PERSIST SECURITY INFO=FALSE" & _
                         ";UID=" & Trim(gUserID) & ";PASSWORD=" & Trim(gPassword) & ";")
            End If
            
            SqlConn.Open()
            connect = True
        Catch ex As Exception
            MsgBox("Error Occured: " & ex.Message, MsgBoxStyle.Critical, ApplicationName)
            connect = False
        End Try
    End Function

    Public Sub SetGridDisplay(ByVal grd As DataGridView, ByVal isReadOnly As Boolean, Optional ByVal Columns As String() = Nothing, Optional ByVal ColumnCaptions As String() = Nothing, Optional ByVal ColumnWidths As Integer() = Nothing)
        grd.RowHeadersVisible = False
        grd.ReadOnly = isReadOnly

        If Not (Columns Is Nothing) Then
            Dim i As Integer
            For i = 0 To grd.ColumnCount - 1
                grd.Columns(i).Visible = False
            Next
            For i = 0 To Columns.Length - 1
                If grd.Columns.Contains(Columns(i)) Then grd.Columns(Columns(i)).Visible = True
                If Not (ColumnCaptions Is Nothing) Then
                    If Not (ColumnCaptions.Length < i) Then
                        If grd.Columns.Contains(Columns(i)) Then grd.Columns(Columns(i)).HeaderText = ColumnCaptions(i)
                    End If
                End If

                If Not (ColumnWidths Is Nothing) Then
                    If Not (ColumnWidths.Length < i) Then
                        If grd.Columns.Contains(Columns(i)) Then grd.Columns(Columns(i)).Width = ColumnWidths(i)
                    End If
                End If

            Next
        End If

        grd.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Raised
        grd.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue
        grd.BackgroundColor = Color.FromKnownColor(KnownColor.Window)
        grd.GridColor = Color.FromKnownColor(KnownColor.WhiteSmoke)
    End Sub

    Public Sub SetReadOnlyColumns(ByVal grd As DataGridView, ByVal Columns As String())
        If Not grd.ReadOnly Then
            Dim i As Integer
            For i = 0 To grd.Columns.Count - 1
                grd.Columns(i).ReadOnly = False
            Next

            For i = 0 To Columns.Length - 1
                grd.Columns(Columns(i)).ReadOnly = True
            Next
        End If
    End Sub

    Public Function Encrypt(ByVal strText As String) As String
        Try
            Return Convert.ToBase64String(Encoding.Unicode.GetBytes(strText)).ToString
        Catch ex As Exception
            Return ""
        End Try
    End Function

    Public Function Decrypt(ByVal strText As String) As String
        Try
            Return Encoding.Unicode.GetString(Convert.FromBase64String(strText))
        Catch ex As Exception
            Return ""
        End Try
    End Function

    Public Sub ClearForm(ByVal Container As Control)
        Dim ctrl As Control
        For Each ctrl In Container.Controls
            If ctrl.Controls.Count <> 0 Then
                ClearForm(ctrl)
            Else
                Select Case ctrl.GetType.ToString
                    Case GetType(TextBox).ToString
                        CType(ctrl, TextBox).Text = ""
                        CType(ctrl, TextBox).Tag = ""
                    Case GetType(ComboBox).ToString
                        CType(ctrl, ComboBox).SelectedIndex = -1
                End Select
            End If
        Next
    End Sub

    Public Function RequiredFields(ByVal Container As Control) As Boolean
        Try
            Dim ctrl As Control
            Dim bValid As Boolean = True
            For Each ctrl In Container.Controls
                If ctrl.Controls.Count <> 0 Then
                    RequiredFields(ctrl)
                Else
                    Select Case ctrl.GetType().ToString
                        Case GetType(TextBox).ToString
                            If CType(ctrl, TextBox).Font.Bold And CType(ctrl, TextBox).Text = "" Then
                                bValid = False

                            End If
                        Case GetType(ComboBox).ToString
                            If CType(ctrl, ComboBox).Font.Bold And CType(ctrl, ComboBox).SelectedIndex = -1 Then
                                bValid = False

                            End If
                        Case GetType(Button).ToString
                            If CType(ctrl, Button).Font.Bold And CType(ctrl, Button).Text = "" Then
                                bValid = False

                            End If
                    End Select
                End If
            Next
            Return bValid
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Function GetScreenAccess(ByVal pScreenID As String, ByVal pMenuID As String, ByVal pAccessField As String)
        Dim pAccess As Boolean = False
        If LoggedUserLevel = DefaultUserLevel Then
            pAccess = True
        Else
            gStrSql = "SELECT MAX([" & pAccessField & "])  [" & pAccessField & "] FROM [IISILOC_Access_Maintenance] WHERE [Group Code] = '" & LoggedUserLevel & "' "
            If pScreenID <> "" Then
                gStrSql &= " AND [Form ID] = '" & pScreenID & "'"
            End If
            If pMenuID <> "" Then
                gStrSql &= " AND [Menu Group ID] = '" & pMenuID & "' "
            End If
            gDT = gClsDa.ExecuteQuery(gStrSql).Tables(0)
            If gDT.Rows.Count <> 0 Then
                gDataRow = gDT.Rows(0)
                If gDataRow(pAccessField) = 1 Then
                    pAccess = True
                End If
            End If
        End If

        Return pAccess
    End Function

#End Region

#Region "Dev Express Grid"
    Public GridLeftAlignColumn, GridCurrencyColumn, GridHideColumn, GridEditableColumn, GridNotPrintableColumn, GridDateColumn As String()
    Public Sub SetDevExpressGrid(ByVal DevGrid As DevExpress.XtraGrid.Views.Grid.GridView)

        DevGrid.OptionsView.ColumnAutoWidth = False

        Dim Index As Integer
        For Index = 0 To DevGrid.Columns.Count - 1
            DevGrid.Columns(Index).AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
            DevGrid.Columns(Index).AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
            DevGrid.Columns(Index).OptionsColumn.ReadOnly = True
        Next
        If Not GridLeftAlignColumn Is Nothing Then
            For Each col As String In GridLeftAlignColumn
                DevGrid.Columns(col).AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
            Next
        End If
        If Not GridCurrencyColumn Is Nothing Then
            For Each col As String In GridCurrencyColumn
                DevGrid.Columns(col).AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
                DevGrid.Columns(col).DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                DevGrid.Columns(col).DisplayFormat.FormatString = "{0:n2}"
            Next
        End If
        If Not GridHideColumn Is Nothing Then
            For Each col As String In GridHideColumn
                DevGrid.Columns(col).Visible = False
            Next
        End If
        If Not GridEditableColumn Is Nothing Then
            For Each col As String In GridEditableColumn
                DevGrid.Columns(col).OptionsColumn.ReadOnly = False
            Next
        End If
        If Not GridNotPrintableColumn Is Nothing Then
            For Each col As String In GridNotPrintableColumn
                DevGrid.Columns(col).OptionsColumn.Printable = DevExpress.Utils.DefaultBoolean.False
            Next
        End If
        If Not GridDateColumn Is Nothing Then
            For Each col As String In GridDateColumn
                DevGrid.Columns(col).DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
                DevGrid.Columns(col).DisplayFormat.FormatString = "MM/dd/yyyy"
            Next
        End If
        DevGrid.BestFitColumns()
    End Sub

    Public Sub SetDevExpressGridBackup(ByVal DevGrid As DevExpress.XtraGrid.Views.Grid.GridView _
                                           , Optional ByVal LeftAlignColumn As String() = Nothing _
                                           , Optional ByVal CurrencyColumn As String() = Nothing _
                                           , Optional ByVal HideColumn As String() = Nothing _
                                           , Optional ByVal EditableColumn As String() = Nothing _
                                           , Optional ByVal NotPrintableColumn As String() = Nothing _
                                           , Optional ByVal DateColumn As String() = Nothing)

        DevGrid.OptionsView.ColumnAutoWidth = False
        DevGrid.BestFitColumns()
        Dim Index As Integer
        For Index = 0 To DevGrid.Columns.Count - 1
            DevGrid.Columns(Index).AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
            DevGrid.Columns(Index).AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
            DevGrid.Columns(Index).OptionsColumn.ReadOnly = True
        Next
        If Not LeftAlignColumn Is Nothing Then
            For Each col As String In LeftAlignColumn
                DevGrid.Columns(col).AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
            Next
        End If
        If Not CurrencyColumn Is Nothing Then
            For Each col As String In CurrencyColumn
                DevGrid.Columns(col).AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
                DevGrid.Columns(col).DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                DevGrid.Columns(col).DisplayFormat.FormatString = "{0:n2}"
            Next
        End If
        If Not HideColumn Is Nothing Then
            For Each col As String In HideColumn
                DevGrid.Columns(col).Visible = False
            Next
        End If
        If Not EditableColumn Is Nothing Then
            For Each col As String In EditableColumn
                DevGrid.Columns(col).OptionsColumn.ReadOnly = False
            Next
        End If
        If Not NotPrintableColumn Is Nothing Then
            For Each col As String In NotPrintableColumn
                DevGrid.Columns(col).OptionsColumn.Printable = DevExpress.Utils.DefaultBoolean.False
            Next
        End If
        If Not DateColumn Is Nothing Then
            For Each col As String In DateColumn
                DevGrid.Columns(col).DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
                DevGrid.Columns(col).DisplayFormat.FormatString = "MM/dd/yyyy"
            Next
        End If
    End Sub

    Public GlobalSelectedRowList As New ArrayList
    Public Function GetSelectedGridViewFilter(ByVal DevGrid As DevExpress.XtraGrid.Views.Grid.GridView, ByVal pColumn As String)
        Dim ConsolidatedData As String = ""
        GlobalSelectedRowList = New ArrayList
        Dim selectedRowHandles As Int32()
        selectedRowHandles = DevGrid.GetSelectedRows()
        Dim i As Integer
        For i = 0 To selectedRowHandles.Length - 1
            Dim selectedRowHandle As Int32 = selectedRowHandles(i)
            If selectedRowHandle >= 0 Then
                GlobalSelectedRowList.Add(DevGrid.GetDataRow(selectedRowHandle))
                Dim row As DataRow = CType(DevGrid.GetDataRow(selectedRowHandle), DataRow)
                If ConsolidatedData = "" Then
                    ConsolidatedData = "'" & row(pColumn) & "'"
                Else
                    ConsolidatedData = ConsolidatedData & "," & "'" & row(pColumn) & "'"
                End If

            End If
        Next
        Return ConsolidatedData
    End Function

    Public CurrentVendorTIN, CurrentVendorBranchCode As String
    Public Sub UpdateVendorInfo(ByVal pData() As String)
        Try
            Dim clsDA As New clsDataAccess
            gStrSql = "SELECT TOP 1 TIN FROM [IISILOC_OtherVendor] WHERE [TIN] = '" & CurrentVendorTIN & "' AND [Branch Code] = '" & CurrentVendorBranchCode & "' "
            gDT = clsDA.ExecuteQuery(gStrSql).Tables(0)
            If gDT.Rows.Count = 0 Then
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
                gStrSql &= " '" & CurrentVendorTIN & "'"
                gStrSql &= " ,'" & CurrentVendorBranchCode & "'"
                gStrSql &= " ,'" & pData(0).ToString.Trim & "'"
                gStrSql &= " ,'" & pData(1).ToString.Trim & "'"
                gStrSql &= " ,'" & pData(2).ToString.Trim & "'"
                gStrSql &= " ,'" & pData(3).ToString.Trim & "'"
                gStrSql &= " ,'" & pData(4).ToString.Trim & "'"
                gStrSql &= " ,'" & pData(5).ToString.Trim & "')"
                clsDA.ExecuteNonQuery(gStrSql)
                clsDA.CommitTrans()
            Else
                clsDA.BeginTrans()
                gStrSql = "UPDATE [dbo].[IISILOC_OtherVendor] SET [Name]= '" & pData(0) & "' "
                gStrSql &= " , [Last Name]= '" & pData(1).ToString.Trim & "'"
                gStrSql &= " , [First Name]= '" & pData(2).ToString.Trim & "'"
                gStrSql &= " , [Middle Name]= '" & pData(3).ToString.Trim & "'"
                gStrSql &= " , [Address 1]= '" & pData(4).ToString.Trim & "'"
                gStrSql &= " , [Address 2]= '" & pData(5).ToString.Trim & "'"
                gStrSql &= " WHERE [Branch Code]= '" & CurrentVendorBranchCode & "' AND [TIN] = '" & CurrentVendorTIN & "'"
                clsDA.CommitTrans()
            End If
        Catch ex As Exception
            ShowErrorMsg(ex.ToString)
        End Try

    End Sub

    Public Function CompareVendorInfo(ByVal pData As String, ByVal pColumn As String)
        Dim oString As String = pData
        If oString <> "" Then
            Return oString.Trim
        End If
        Try
            Dim clsDA As New clsDataAccess
            gStrSql = "SELECT TOP 1 [" & pColumn & "] as OutputColumn FROM [IISILOC_OtherVendor] WHERE [TIN] = '" & CurrentVendorTIN & "' AND [Branch Code] = '" & CurrentVendorBranchCode & "' "
            gDT = clsDA.ExecuteQuery(gStrSql).Tables(0)
            If gDT.Rows.Count <> 0 Then
                gDataRow = gDT.Rows(0)
                oString = gDataRow("OutputColumn").ToString.Trim
            End If
        Catch ex As Exception
            ShowErrorMsg(ex.ToString)
        End Try
        Return oString
    End Function
    Public Sub ResetGridColumns()
        GridLeftAlignColumn = Nothing
        GridCurrencyColumn = Nothing
        GridHideColumn = Nothing
        GridEditableColumn = Nothing
        GridNotPrintableColumn = Nothing
        GridDateColumn = Nothing
    End Sub

    Public Sub CreatePath(ByVal pPathFile As String)
        Try
            If (Not System.IO.Directory.Exists(pPathFile)) Then
                System.IO.Directory.CreateDirectory(pPathFile)
            End If
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        Finally
        End Try
    End Sub
#End Region


End Module
