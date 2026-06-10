Public Class frm_principal
    Private Sub btn_funcionarios_Click(sender As Object, e As EventArgs) Handles btn_funcionarios.Click
        If Module1.cargo_usuario.ToUpper = "admin" Then
            MsgBox("Acesso negado! Apenas Administradores podem acessar esta tela.", MsgBoxStyle.Critical)
        Else
            frm_funcionarios.Show()
        End If
    End Sub
    Private Sub btn_produtos_Click(sender As Object, e As EventArgs) Handles btn_produtos.Click
        frm_produtos.ShowDialog()
    End Sub

    Private Sub btn_totem_Click(sender As Object, e As EventArgs) Handles btn_totem.Click
        frm_totem_pedidos.ShowDialog()
    End Sub

    Private Sub btn_sair_Click(sender As Object, e As EventArgs) Handles btn_sair.Click

        cargo_usuario = ""


        frm_login.txt_usuario.Clear()
        frm_login.txt_senha.Clear()


        frm_login.txt_usuario.Focus()


        frm_login.Show()


        Me.Close()
    End Sub
End Class