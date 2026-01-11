Imports DevExpress.XtraNavBar

Public Class Hompage
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        If My.Settings.DATPath = "" Then
            My.Settings.DATPath = My.Application.Info.DirectoryPath & "\Text Files"
            My.Settings.Save()
        End If
        Me.Icon = My.Resources.Icon
        Me.Text = ApplicationName
        NavBarControl1.ActiveGroup = navgrp_philtax
        GetConnectionSettings()
        If Not connect(True) Then
            ShowErrorMsg("Connection Failed")
            Exit Sub
        Else
            SetCompanyInformation(My.Settings.TempAppDB)
            SetPhilTaxCompanyInformation()
            lblLoggedUser.Caption = "User: " & LoggedUserID
            lblLoggedUserGroup.Caption = "User Group: " & LoggedUserLevel
            cmdLoggedConpany.Caption = "Company: " & LoggedCompanyName & "(" & LoggedCompanyID & ")"
        End If

        If LoggedUserLevel <> DefaultUserLevel Then
            CheckUserAccess()
        End If
    End Sub
    Private Sub NavBarItem1_LinkClicked(sender As Object, e As DevExpress.XtraNavBar.NavBarLinkEventArgs) Handles NavBarItem1.LinkClicked
        Dim frm As New Books_of_Accounts(LocalizationClass.ReportType.Sales_Journal)
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub NavBarItem2_LinkClicked(sender As Object, e As DevExpress.XtraNavBar.NavBarLinkEventArgs) Handles NavBarItem2.LinkClicked
        Dim frm As New Books_of_Accounts(LocalizationClass.ReportType.Purchase_Journal)
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub NavBarItem3_LinkClicked(sender As Object, e As DevExpress.XtraNavBar.NavBarLinkEventArgs) Handles NavBarItem3.LinkClicked
        Dim frm As New Books_of_Accounts(LocalizationClass.ReportType.Cash_Receipt_Books)
        frm.MdiParent = Me
        frm.Show()
    End Sub


    Private Sub NavBarItem4_LinkClicked(sender As Object, e As DevExpress.XtraNavBar.NavBarLinkEventArgs) Handles NavBarItem4.LinkClicked
        Dim frm As New Books_of_Accounts(LocalizationClass.ReportType.Cash_Disbursement)
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub NavBarItem5_LinkClicked(sender As Object, e As DevExpress.XtraNavBar.NavBarLinkEventArgs) Handles NavBarItem5.LinkClicked
        Dim frm As New Books_of_Accounts(LocalizationClass.ReportType.General_Journal)
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub NavBarItem6_LinkClicked(sender As Object, e As DevExpress.XtraNavBar.NavBarLinkEventArgs) Handles NavBarItem6.LinkClicked
        Dim frm As New Books_of_Accounts(LocalizationClass.ReportType.General_Ledger)
        frm.MdiParent = Me
        frm.Show()
    End Sub



    Private Sub NavBarItem7_LinkClicked(sender As Object, e As DevExpress.XtraNavBar.NavBarLinkEventArgs) Handles NavBarItem7.LinkClicked
        Dim frm As New VAT_Relief_Main(LocalizationClass.VATReliefType.Purchases)
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub NavBarItem8_LinkClicked(sender As Object, e As DevExpress.XtraNavBar.NavBarLinkEventArgs) Handles NavBarItem8.LinkClicked
        Dim frm As New VAT_Relief_Main(LocalizationClass.VATReliefType.Sales)
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub NavBarItem9_LinkClicked(sender As Object, e As DevExpress.XtraNavBar.NavBarLinkEventArgs) Handles NavBarItem9.LinkClicked
        Dim frm As New VAT_Relief_Main(LocalizationClass.VATReliefType.Importation)
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub NavBarItem10_LinkClicked(sender As Object, e As DevExpress.XtraNavBar.NavBarLinkEventArgs) Handles NavBarItem10.LinkClicked
        Dim frm As New Philppine_Taxation_Setup
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub NavBarItem11_LinkClicked(sender As Object, e As DevExpress.XtraNavBar.NavBarLinkEventArgs) Handles NavBarItem11.LinkClicked
        Dim frm As New Access_Maintenance_List
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub NavBarItem12_LinkClicked(sender As Object, e As DevExpress.XtraNavBar.NavBarLinkEventArgs) Handles NavBarItem12.LinkClicked
        Dim frm As New User_Maintenance
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub NavBarItem13_LinkClicked(sender As Object, e As DevExpress.XtraNavBar.NavBarLinkEventArgs) Handles NavBarItem13.LinkClicked
        Dim frm As New MAP_Quarter
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub NavBarItem14_LinkClicked(sender As Object, e As DevExpress.XtraNavBar.NavBarLinkEventArgs) Handles NavBarItem14.LinkClicked
        Dim frm As New MAP_Semi_Annual
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub NavBarItem15_LinkClicked(sender As Object, e As DevExpress.XtraNavBar.NavBarLinkEventArgs) Handles NavBarItem15.LinkClicked
        Dim frm As New MAP_Annually
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub NavBarItem16_LinkClicked(sender As Object, e As DevExpress.XtraNavBar.NavBarLinkEventArgs) Handles NavBarItem16.LinkClicked
        Dim frm As New BIR2307
        frm.MdiParent = Me
        frm.Show()
    End Sub



    Private Sub NavBarItem18_LinkClicked(sender As Object, e As DevExpress.XtraNavBar.NavBarLinkEventArgs) Handles NavBarItem18.LinkClicked
        Dim frm As New Vendor_List
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub CheckUserAccess()
        Dim I As Integer
        For I = 0 To NavBarControl1.Items.Count - 1
            Dim Item As NavBarItem = NavBarControl1.Items(I)
            If Item.Tag <> "" Then
                Dim OutPutArray As String() = Item.Tag.Split({";"}, StringSplitOptions.None)
                If OutPutArray.Length > 0 Then
                    Item.Visible = GetScreenAccess(OutPutArray(0), OutPutArray(1), OutPutArray(2))
                End If
            Else
                Item.Visible = True
            End If
        Next
        NavBarControl1.ActiveGroup = navgrp_philtax
        navgrp_philtax.Visible = GetScreenAccess("", "Menu1", "View")
        navgrp_2307.Visible = GetScreenAccess("", "Menu2", "View")
        navgrp_vatrelief.Visible = GetScreenAccess("", "Menu3", "View")
        navgrp_map.Visible = GetScreenAccess("", "Menu4", "View")
        navgrp_boa.Visible = GetScreenAccess("", "Menu5", "View")
        navgrp_admin.Visible = GetScreenAccess("", "Menu6", "View")
    End Sub

    Private Sub BarButtonItem1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick
        Me.Hide()
        Dim frm As New Login
        frm.ShowDialog()

    End Sub

    Private Sub Hompage_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub NavBarControl1_Click(sender As Object, e As EventArgs) Handles NavBarControl1.Click

    End Sub

    Private Sub NavBarItem17_LinkClicked(sender As Object, e As NavBarLinkEventArgs) Handles NavBarItem17.LinkClicked
        Dim frm As New Books_of_Accounts(LocalizationClass.ReportType.Purchase_Journal_v2)
        frm.MdiParent = Me
        frm.Show()
    End Sub
End Class