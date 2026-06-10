Imports System.Data.SqlClient

Public Class frm_totem_pedidos

    Private Sub frm_totem_pedidos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConectarBanco()

        CarregarCategoria("Pão", cb_pao)
        CarregarCategoria("Hamburguer", cb_hamburguer)
        CarregarCategoria("Queijo", cb_queijo)
        CarregarCategoria("Acompanhamento", cb_acompanhamento)
        CarregarCategoria("Bebida", cb_bebida)
        CarregarAdicionais()
    End Sub

    Sub CarregarCategoria(categoria As String, cb As ComboBox)
        Try
            SQL = $"SELECT nome_produto FROM Produtos WHERE categoria = '{categoria}' ORDER BY nome_produto ASC"
            comando = New SqlCommand(SQL, conexao)
            leitor = comando.ExecuteReader()

            cb.Items.Clear()
            While leitor.Read()
                cb.Items.Add(leitor("nome_produto").ToString())
            End While
            leitor.Close()

        Catch ex As Exception
            MsgBox("Erro ao carregar cardápio: " & ex.Message)
            If leitor IsNot Nothing AndAlso Not leitor.IsClosed Then leitor.Close()
        End Try
    End Sub

    Sub CarregarAdicionais()
        Try
            SQL = "SELECT nome_produto FROM Produtos WHERE categoria = 'Adicional'"
            comando = New SqlCommand(SQL, conexao)
            leitor = comando.ExecuteReader()

            clb_adicionais.Items.Clear()
            While leitor.Read()
                clb_adicionais.Items.Add(leitor("nome_produto").ToString())
            End While
            leitor.Close()
        Catch ex As Exception
            If leitor IsNot Nothing AndAlso Not leitor.IsClosed Then leitor.Close()
        End Try
    End Sub

    Private Sub btn_voltar_Click(sender As Object, e As EventArgs) Handles btn_voltar.Click
        If TabControl1.SelectedIndex > 0 Then
            TabControl1.SelectedIndex -= 1
        End If
    End Sub

    Private Sub TabControl1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabControl1.SelectedIndexChanged
        If TabControl1.SelectedIndex = 0 Then
            btn_voltar.Visible = False
        Else
            btn_voltar.Visible = True
        End If

        If TabControl1.SelectedIndex = TabControl1.TabCount - 1 Then
            btn_avancar.Text = "FINALIZAR PEDIDO"
        Else
            btn_avancar.Text = "AVANÇAR"
        End If

        If TabControl1.SelectedIndex = 4 Then
            AtualizarResumo()
        End If
    End Sub

    Private Sub btn_avancar_Click(sender As Object, e As EventArgs) Handles btn_avancar.Click
        If TabControl1.SelectedIndex = TabControl1.TabCount - 1 Then
            SalvarPedido()
        Else
            TabControl1.SelectedIndex += 1
        End If
    End Sub

    Private Sub SalvarPedido()
        Try
            SQL = $"INSERT INTO Pedidos (valor_total) VALUES ({lbl_total.Text.Replace("R$", "").Replace(",", ".")}); SELECT SCOPE_IDENTITY();"
            comando = New SqlCommand(SQL, conexao)
            Dim id_novo_pedido As Integer = Convert.ToInt32(comando.ExecuteScalar())

            Dim itens As New List(Of String) From {cb_pao.Text, cb_hamburguer.Text, cb_queijo.Text, cb_acompanhamento.Text, cb_bebida.Text}
            For Each item In itens
                If item <> "" Then
                    SQL = $"INSERT INTO ItensPedido (id_pedido, nome_produto) VALUES ({id_novo_pedido}, '{item}')"
                    comando = New SqlCommand(SQL, conexao)
                    comando.ExecuteNonQuery()
                End If
            Next

            For Each item In clb_adicionais.CheckedItems
                SQL = $"INSERT INTO ItensPedido (id_pedido, nome_produto) VALUES ({id_novo_pedido}, '{item}')"
                comando = New SqlCommand(SQL, conexao)
                comando.ExecuteNonQuery()
            Next

            MsgBox("Pedido #" & id_novo_pedido & " confirmado com sucesso!" & vbCrLf & "Aguarde ser chamado pelo painel.", MsgBoxStyle.Information, "Concluído")

            ' AQUI ESTÁ A MÁGICA: Em vez de Me.Close(), chamamos a rotina de limpeza
            ResetarTotem()

        Catch ex As Exception
            MsgBox("Erro ao salvar pedido: " & ex.Message)
        End Try
    End Sub

    ' NOVA SUBROTINA PARA LIMPAR O TOTEM
    Private Sub ResetarTotem()
        ' 1. Limpa todas as seleções dos ComboBoxes
        cb_pao.SelectedIndex = -1
        cb_hamburguer.SelectedIndex = -1
        cb_queijo.SelectedIndex = -1
        cb_acompanhamento.SelectedIndex = -1
        cb_bebida.SelectedIndex = -1

        ' 2. Desmarca todos os itens de adicionais (Checkboxes)
        For i As Integer = 0 To clb_adicionais.Items.Count - 1
            clb_adicionais.SetItemChecked(i, False)
        Next

        ' 3. Limpa a lista de resumo final
        lst_resumo.Items.Clear()

        ' 4. Zera o total visível (a subrotina CalcularTotal fará isso automaticamente via os eventos, mas garantimos aqui)
        lbl_total.Text = "R$ 0,00"

        ' 5. Devolve o usuário para a primeira tela (Página 1) silenciosamente
        TabControl1.SelectedIndex = 0
    End Sub

    Function BuscarPreco(nome_produto As String) As Decimal
        Try
            If String.IsNullOrEmpty(nome_produto) Then Return 0

            SQL = $"SELECT preco FROM Produtos WHERE nome_produto = '{nome_produto}'"
            comando = New SqlCommand(SQL, conexao)
            Dim resultado = comando.ExecuteScalar()

            If resultado IsNot Nothing AndAlso Not IsDBNull(resultado) Then
                Return Convert.ToDecimal(resultado)
            End If
        Catch ex As Exception
        End Try
        Return 0
    End Function

    Sub CalcularTotal()
        Dim total As Decimal = 0
        total += BuscarPreco(cb_pao.Text)
        total += BuscarPreco(cb_hamburguer.Text)
        total += BuscarPreco(cb_queijo.Text)
        total += BuscarPreco(cb_acompanhamento.Text)
        total += BuscarPreco(cb_bebida.Text)

        For Each item In clb_adicionais.CheckedItems
            total += BuscarPreco(item.ToString())
        Next

        lbl_total.Text = total.ToString("C2")
    End Sub

    Private Sub cb_pao_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cb_pao.SelectedIndexChanged
        CalcularTotal()
    End Sub

    Private Sub cb_hamburguer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cb_hamburguer.SelectedIndexChanged
        CalcularTotal()
    End Sub

    Private Sub cb_queijo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cb_queijo.SelectedIndexChanged
        CalcularTotal()
    End Sub

    Private Sub cb_bebida_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cb_bebida.SelectedIndexChanged
        CalcularTotal()
    End Sub

    Private Sub cb_acompanhamento_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cb_acompanhamento.SelectedIndexChanged
        CalcularTotal()
    End Sub

    Private Sub clb_adicionais_ItemCheck(sender As Object, e As ItemCheckEventArgs) Handles clb_adicionais.ItemCheck
        Me.BeginInvoke(New MethodInvoker(AddressOf CalcularTotal))
    End Sub

    Sub AtualizarResumo()
        lst_resumo.Items.Clear()
        If cb_pao.Text <> "" Then lst_resumo.Items.Add("Pão: " & cb_pao.Text)
        If cb_hamburguer.Text <> "" Then lst_resumo.Items.Add("Carne: " & cb_hamburguer.Text)
        If cb_queijo.Text <> "" Then lst_resumo.Items.Add("Queijo: " & cb_queijo.Text)
        If cb_acompanhamento.Text <> "" Then lst_resumo.Items.Add("Acomp: " & cb_acompanhamento.Text)
        If cb_bebida.Text <> "" Then lst_resumo.Items.Add("Bebida: " & cb_bebida.Text)
        For Each item In clb_adicionais.CheckedItems
            lst_resumo.Items.Add("+ " & item.ToString())
        Next
    End Sub

    Private Sub TabPage4_Click(sender As Object, e As EventArgs) Handles TabPage4.Click
    End Sub

    Private Sub Label8_Click(sender As Object, e As EventArgs)
    End Sub

End Class