Imports System.Data.SqlClient

Public Class frm_funcionarios

    Private Sub frm_funcionarios_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Module1.cargo_usuario.Trim().ToUpper() <> "ADMIN" Then
            MsgBox("Acesso negado!", MsgBoxStyle.Critical)
            Me.Close()
        Else
            CarregarGrid()
        End If
    End Sub

    Public Sub CarregarGrid()
        Try

            SQL = "SELECT nome_usuario, email, senha, cargo, status_conta FROM Usuarios"
            comando = New SqlCommand(SQL, conexao)
            Dim da As New SqlDataAdapter(comando)
            Dim dt As New DataTable
            da.Fill(dt)
            dgv_usuarios.DataSource = dt
        Catch ex As Exception
            MsgBox("Erro ao carregar: " & ex.Message)
        End Try
    End Sub


    Private Sub dgv_usuarios_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_usuarios.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgv_usuarios.Rows(e.RowIndex)
            txt_usuario.Text = row.Cells(0).Value.ToString()
            txt_email.Text = row.Cells(1).Value.ToString()
            txt_senha.Text = row.Cells(2).Value.ToString()
            cmb_cargo.Text = row.Cells(3).Value.ToString()
            cmb_status.Text = row.Cells(4).Value.ToString()
        End If
    End Sub


    Private Sub btn_salvar_Click(sender As Object, e As EventArgs) Handles btn_salvar.Click
        Try

            SQL = $"SELECT COUNT(*) FROM Usuarios WHERE nome_usuario = '{txt_usuario.Text}'"
            comando = New SqlCommand(SQL, conexao)

            If Convert.ToInt32(comando.ExecuteScalar()) > 0 Then
                SQL = $"UPDATE Usuarios SET email = '{txt_email.Text}', senha = '{txt_senha.Text}', cargo = '{cmb_cargo.Text}', status_conta = '{cmb_status.Text}' WHERE nome_usuario = '{txt_usuario.Text}'"
            Else
                SQL = $"INSERT INTO Usuarios (nome_usuario, email, senha, cargo, status_conta) VALUES ('{txt_usuario.Text}', '{txt_email.Text}', '{txt_senha.Text}', '{cmb_cargo.Text}', '{cmb_status.Text}')"
            End If

            comando = New SqlCommand(SQL, conexao)
            comando.ExecuteNonQuery()

            CarregarGrid()
            MsgBox("Dados salvos com sucesso!")
        Catch ex As Exception
            MsgBox("Erro ao salvar: " & ex.Message)
        End Try
    End Sub
    Private Sub btn_novo_Click(sender As Object, e As EventArgs) Handles btn_novo.Click

        txt_usuario.Clear()
        txt_email.Clear()
        txt_senha.Clear()

        If cmb_cargo.Items.Count > 0 Then cmb_cargo.SelectedIndex = 0
        If cmb_status.Items.Count > 0 Then cmb_status.SelectedIndex = 0

        txt_usuario.Focus()
    End Sub
    Private Sub btn_excluir_Click(sender As Object, e As EventArgs) Handles btn_excluir.Click

        If txt_usuario.Text = "" Then
            MsgBox("Selecione um usuário na lista ou digite o nome para excluir.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If


        Dim resposta As MsgBoxResult = MsgBox("Tem certeza que deseja excluir o usuário: " & txt_usuario.Text & "?", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Confirmar Exclusão")

        If resposta = MsgBoxResult.Yes Then
            Try

                SQL = $"DELETE FROM Usuarios WHERE nome_usuario = '{txt_usuario.Text}'"
                comando = New SqlCommand(SQL, conexao)
                comando.ExecuteNonQuery()

                MsgBox("Usuário excluído com sucesso!", MsgBoxStyle.Information)


                btn_novo.PerformClick()
                CarregarGrid()
            Catch ex As Exception
                MsgBox("Erro ao excluir: " & ex.Message, MsgBoxStyle.Critical)
            End Try
        End If
    End Sub
    Private Sub txt_pesquisa_TextChanged(sender As Object, e As EventArgs) Handles txt_pesquisa.TextChanged
        Try

            SQL = "SELECT nome_usuario, email, senha, cargo, status_conta FROM Usuarios " &
                  "WHERE nome_usuario LIKE '%" & txt_pesquisa.Text & "%'"

            comando = New SqlCommand(SQL, conexao)
            Dim da As New SqlDataAdapter(comando)
            Dim dt As New DataTable
            da.Fill(dt)

            dgv_usuarios.DataSource = dt
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class