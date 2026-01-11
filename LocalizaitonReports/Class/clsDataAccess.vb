#Region " Import(s) "

Imports System.Data
Imports System.Data.SqlClient

#End Region
Public Class clsDataAccess

#Region " Variable(s) "

    Private con As SqlClient.SqlConnection
    Private trans As SqlClient.SqlTransaction
    Private bIsTrans As Boolean = False
    Private cmd As SqlCommand
    Private UseDynamicsDB As Boolean = True
#End Region
    Public Sub BeginUseDynamicsDB(ByVal pUserDynamicsDB As Boolean)
        UseDynamicsDB = pUserDynamicsDB
    End Sub


    Public Sub BeginTrans()
        If connect(UseDynamicsDB) Then
            trans = SqlConn.BeginTransaction(IsolationLevel.Serializable)
            bIsTrans = True
        End If
    End Sub

    Public Sub CommitTrans()
        If bIsTrans Then
            trans.Commit()
            bIsTrans = False
            SqlConn.Close()
            trans = Nothing
        End If
    End Sub

    Public Sub RollBackTrans()
        If bIsTrans Then
            Try
                trans.Rollback()
                bIsTrans = False
                SqlConn.Close()
                trans = Nothing
            Catch ex As Exception
            End Try

        End If
    End Sub


    Public Function ExecuteQuery(ByVal SQLString As String) As DataSet
        Dim ds As New DataSet
        Try
            If bIsTrans Then
                Dim da As New SqlDataAdapter(SQLString, SqlConn)
                cmd = New SqlCommand(SQLString, SqlConn)
                cmd.Transaction = trans
                cmd.CommandTimeout = 0
                da.SelectCommand = cmd
                da.Fill(ds)
            Else
                If connect(UseDynamicsDB) Then
                    Dim da As New SqlDataAdapter(SQLString, SqlConn)
                    da.Fill(ds)
                    SqlConn.Close()
                End If
            End If
        Catch ex As Exception
            Throw ex
        End Try
        Return ds
    End Function

    Public Sub ExecuteNonQuery(ByVal SQLString As String)
        Try
            If bIsTrans Then
                cmd = New SqlCommand(SQLString, SqlConn)
                cmd.Transaction = trans
                cmd.ExecuteNonQuery()
            Else
                If connect(UseDynamicsDB) Then
                    cmd = New SqlCommand(SQLString, SqlConn)
                    cmd.ExecuteNonQuery()
                    SqlConn.Close()
                End If
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
End Class
