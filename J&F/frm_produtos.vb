Imports System.Data.SqlClient

Public Class frm_produtos : Inherits Form

    Private id_selecionado As Integer = 0

    Private Sub frm_produtos_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ConectarBanco()
        carregar_produtos()
    End Sub


    Sub carregar_produtos()
        Try
            SQL = "SELECT * FROM Produtos ORDER BY nome_produto ASC"
            comando = New SqlCommand(SQL, conexao)
            leitor = comando.ExecuteReader()

            With dgv_produtos
                .Columns.Clear()
                .Columns.Add("id", "Cód")
                .Columns.Add("nome", "Nome do Produto")
                .Columns.Add("categoria", "Categoria")
                .Columns.Add("preco", "Preço")
                .Columns.Add("estoque", "Estoque")

                .Columns(0).Width = 50
                .Columns(1).Width = 200

                .Rows.Clear()

                While leitor.Read()
                    .Rows.Add(leitor("id_produto"), leitor("nome_produto"), leitor("categoria"), leitor("preco"), leitor("estoque"))
                End While
            End With

            leitor.Close()
        Catch ex As Exception
            MsgBox("Erro ao carregar os dados: " & ex.Message, MsgBoxStyle.Critical, "ERRO")
            If leitor IsNot Nothing AndAlso Not leitor.IsClosed Then leitor.Close()
        End Try
    End Sub


    Sub limpar_campos()
        txt_nome.Clear()
        cb_categoria.SelectedIndex = -1
        txt_preco.Clear()
        txt_estoque.Clear()
        id_selecionado = 0
        txt_nome.Focus()
    End Sub

    Private Sub btn_novo_Click(sender As Object, e As EventArgs) Handles btn_novo.Click
        limpar_campos()
    End Sub

    Private Sub btn_gravar_Click(sender As Object, e As EventArgs) Handles btn_gravar.Click
        Try
            If txt_nome.Text = "" Or cb_categoria.Text = "" Or txt_preco.Text = "" Then
                MsgBox("Preencha pelo menos o Nome, a Categoria e o Preço!", MsgBoxStyle.Exclamation, "AVISO")
                Exit Sub
            End If


            Dim precoFormatado As String = txt_preco.Text.Replace(",", ".")
            Dim estoque_valor As String = If(txt_estoque.Text = "", "0", txt_estoque.Text)

            If id_selecionado = 0 Then

                SQL = $"INSERT INTO Produtos (nome_produto, categoria, preco, estoque) VALUES ('{txt_nome.Text}', '{cb_categoria.Text}', {precoFormatado}, {estoque_valor})"
                comando = New SqlCommand(SQL, conexao)
                comando.ExecuteNonQuery()
                MsgBox("Produto cadastrado com sucesso!", MsgBoxStyle.Information, "SUCESSO")
            Else

                SQL = $"UPDATE Produtos SET nome_produto='{txt_nome.Text}', categoria='{cb_categoria.Text}', preco={precoFormatado}, estoque={estoque_valor} WHERE id_produto={id_selecionado}"
                comando = New SqlCommand(SQL, conexao)
                comando.ExecuteNonQuery()
                MsgBox("Produto atualizado com sucesso!", MsgBoxStyle.Information, "SUCESSO")
            End If

            limpar_campos()
            carregar_produtos()
        Catch ex As Exception
            MsgBox("Erro ao gravar: " & ex.Message, MsgBoxStyle.Critical, "ERRO")
        End Try
    End Sub

    Private Sub btn_excluir_Click(sender As Object, e As EventArgs) Handles btn_excluir.Click
        Try
            If id_selecionado = 0 Then
                MsgBox("Selecione um produto na lista com um clique duplo para excluir.", MsgBoxStyle.Exclamation, "AVISO")
                Exit Sub
            End If

            Dim resp As MsgBoxResult = MsgBox("Deseja realmente excluir este item?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "EXCLUIR")
            If resp = MsgBoxResult.Yes Then
                SQL = $"DELETE FROM Produtos WHERE id_produto={id_selecionado}"
                comando = New SqlCommand(SQL, conexao)
                comando.ExecuteNonQuery()

                MsgBox("Item excluído!", MsgBoxStyle.Information, "SUCESSO")
                limpar_campos()
                carregar_produtos()
            End If
        Catch ex As Exception
            MsgBox("Erro ao excluir: " & ex.Message, MsgBoxStyle.Critical, "ERRO")
        End Try
    End Sub


    Private Sub dgv_produtos_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_produtos.CellDoubleClick
        Try
            If e.RowIndex >= 0 Then
                id_selecionado = Convert.ToInt32(dgv_produtos.Rows(e.RowIndex).Cells(0).Value)
                txt_nome.Text = dgv_produtos.Rows(e.RowIndex).Cells(1).Value.ToString()
                cb_categoria.Text = dgv_produtos.Rows(e.RowIndex).Cells(2).Value.ToString()
                txt_preco.Text = dgv_produtos.Rows(e.RowIndex).Cells(3).Value.ToString()
                txt_estoque.Text = dgv_produtos.Rows(e.RowIndex).Cells(4).Value.ToString()
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub txt_buscar_TextChanged(sender As Object, e As EventArgs) Handles txt_buscar.TextChanged
        Try

            SQL = $"SELECT * FROM Produtos WHERE nome_produto LIKE '%{txt_buscar.Text}%' ORDER BY nome_produto ASC"
            comando = New SqlCommand(SQL, conexao)
            leitor = comando.ExecuteReader()

            With dgv_produtos
                .Rows.Clear()

                While leitor.Read()
                    .Rows.Add(leitor("id_produto"), leitor("nome_produto"), leitor("categoria"), leitor("preco"), leitor("estoque"))
                End While
            End With

            leitor.Close()

        Catch ex As Exception

            If leitor IsNot Nothing AndAlso Not leitor.IsClosed Then leitor.Close()
        End Try
    End Sub
End Class