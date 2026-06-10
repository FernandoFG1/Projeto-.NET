Imports System.Data.SqlClient

Public Class frm_login

    Private Sub frm_login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConectarBanco()
    End Sub

    Private Sub btn_entrar_Click(sender As Object, e As EventArgs) Handles btn_entrar.Click
        Try

            If txt_usuario.Text = "" Or txt_senha.Text = "" Then
                MsgBox("Por favor, preencha o usuário e a senha!", MsgBoxStyle.Exclamation, "AVISO")
                Exit Sub
            End If


            SQL = $"SELECT * FROM Usuarios WHERE nome_usuario = '{txt_usuario.Text}' AND senha = '{txt_senha.Text}'"
            comando = New SqlCommand(SQL, conexao)
            leitor = comando.ExecuteReader()


            If leitor.HasRows Then
                leitor.Read()

                If leitor("status_conta").ToString().Trim() = "BLOQUEADO" Then
                    MsgBox("Acesso negado: Sua conta está bloqueada. Contate um administrador.", MsgBoxStyle.Critical, "CONTA BLOQUEADA")
                Else

                    cargo_usuario = leitor("cargo").ToString().Trim()
                    MsgBox("Login efetuado com sucesso!", MsgBoxStyle.Information, "BEM-VINDO")
                    frm_principal.Show()
                    Me.Hide()
                End If
            Else

                MsgBox("Usuário ou senha incorretos!", MsgBoxStyle.Critical, "ACESSO NEGADO")
                txt_senha.Clear()
                txt_usuario.Focus()
            End If

            leitor.Close()

        Catch ex As Exception
            MsgBox("Erro ao tentar fazer login: " & ex.Message, MsgBoxStyle.Critical, "ERRO")

            If leitor IsNot Nothing AndAlso Not leitor.IsClosed Then leitor.Close()
        End Try
    End Sub

End Class