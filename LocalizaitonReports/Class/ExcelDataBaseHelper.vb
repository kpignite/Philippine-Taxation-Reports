Imports Microsoft.VisualBasic
Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Text
Imports System.IO
Imports System.Data.OleDb
Imports System.Data

Public Class ExcelDataBaseHelper
    Public Shared Function OpenFile(ByVal fileName As String, ByVal pSheetName As String) As Object
        'Dim fullFileName = String.Format("{0}\{1}", Directory.GetCurrentDirectory(), fileName)
        'If (Not File.Exists(fullFileName)) Then
        '    System.Windows.Forms.MessageBox.Show("File not found")
        '    Return Nothing
        'End If
        Try
            'conn = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + excel + ";Extended Properties='Excel 8.0;;HDR=YES;IMEX=1';")
            Dim connectionString As String = String.Format("Provider=Microsoft.ACE.OLEDB.12.0; data source={0}; Extended Properties=Excel 8.0;", fileName)
            Dim adapter = New OleDbDataAdapter("select * from [" & pSheetName & "$]", connectionString)
            Dim ds = New DataSet()
            Dim tableName As String = "excelData"
            adapter.Fill(ds, tableName)
            Dim data As DataTable = ds.Tables(tableName)
            Return data
        Catch ex As Exception
            ShowErrorMsg(ex.Message.ToString)
        End Try

    End Function
End Class
