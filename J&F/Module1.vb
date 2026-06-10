Imports System.Data.SqlClient

Module Module1

    Public cargo_usuario As String ' "ADMIN" ou "COMUM"
    Public conexao As New SqlConnection
    Public comando As New SqlCommand
    Public leitor As SqlDataReader
    Public SQL As String

    Public Sub ConectarBanco()
        Try

            Dim string_conexao As String = "Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\banco_lanchonete.mdf;Integrated Security=True"

            If conexao.State = ConnectionState.Closed Then
                conexao.ConnectionString = string_conexao
                conexao.Open()
            End If

        Catch ex As Exception
            MsgBox("Erro ao ligar o banco de dados: " & vbCrLf & ex.Message, MsgBoxStyle.Critical, "ERRO FATAL")
        End Try
    End Sub

End Module