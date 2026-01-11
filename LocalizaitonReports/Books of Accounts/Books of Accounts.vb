Public Class Books_of_Accounts 
    Dim ReportType As LocalizationClass.ReportType
    Public Sub New(ByVal pBookType As LocalizationClass.ReportType)

        InitializeComponent()
        Me.Text = Replace(pBookType.ToString, "_", " ")
        ReportType = pBookType

        'DTStartDate.Text = "03/01/2019"
        'DTEnddate.Text = "03/31/2019"
        Me.Icon = My.Resources.Icon
    End Sub

    Private Sub BarButtonItem1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick
        Dim frm As New Report_Viewer(ReportType, DTStartDate.Text, DTEnddate.Text)
        'frm.MdiParent = Hompage
        frm.Show()
    End Sub

    Private Sub RibbonControl_Click(sender As Object, e As EventArgs) Handles RibbonControl.Click

    End Sub
End Class