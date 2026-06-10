<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_produtos
    Inherits System.Windows.Forms.Form

    'Descartar substituições de formulário para limpar a lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Exigido pelo Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'OBSERVAÇÃO: o procedimento a seguir é exigido pelo Windows Form Designer
    'Pode ser modificado usando o Windows Form Designer.  
    'Não o modifique usando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_produtos))
        Me.txt_nome = New System.Windows.Forms.TextBox()
        Me.txt_preco = New System.Windows.Forms.TextBox()
        Me.txt_estoque = New System.Windows.Forms.TextBox()
        Me.dgv_produtos = New System.Windows.Forms.DataGridView()
        Me.cb_categoria = New System.Windows.Forms.ComboBox()
        Me.btn_excluir = New System.Windows.Forms.Button()
        Me.btn_novo = New System.Windows.Forms.Button()
        Me.btn_gravar = New System.Windows.Forms.Button()
        Me.txt_buscar = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        CType(Me.dgv_produtos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txt_nome
        '
        Me.txt_nome.Location = New System.Drawing.Point(69, 133)
        Me.txt_nome.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txt_nome.Name = "txt_nome"
        Me.txt_nome.Size = New System.Drawing.Size(82, 20)
        Me.txt_nome.TabIndex = 0
        '
        'txt_preco
        '
        Me.txt_preco.Location = New System.Drawing.Point(69, 235)
        Me.txt_preco.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txt_preco.Name = "txt_preco"
        Me.txt_preco.Size = New System.Drawing.Size(68, 20)
        Me.txt_preco.TabIndex = 1
        '
        'txt_estoque
        '
        Me.txt_estoque.Location = New System.Drawing.Point(69, 294)
        Me.txt_estoque.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txt_estoque.Name = "txt_estoque"
        Me.txt_estoque.Size = New System.Drawing.Size(68, 20)
        Me.txt_estoque.TabIndex = 2
        '
        'dgv_produtos
        '
        Me.dgv_produtos.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.dgv_produtos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_produtos.Location = New System.Drawing.Point(163, 103)
        Me.dgv_produtos.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.dgv_produtos.Name = "dgv_produtos"
        Me.dgv_produtos.RowTemplate.Height = 28
        Me.dgv_produtos.Size = New System.Drawing.Size(369, 185)
        Me.dgv_produtos.TabIndex = 3
        '
        'cb_categoria
        '
        Me.cb_categoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cb_categoria.FormattingEnabled = True
        Me.cb_categoria.Items.AddRange(New Object() {"Pão ", "Hamburguer", "Queijo", "Adicional ", "Acompanhamento ", "Bebida"})
        Me.cb_categoria.Location = New System.Drawing.Point(69, 178)
        Me.cb_categoria.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.cb_categoria.Name = "cb_categoria"
        Me.cb_categoria.Size = New System.Drawing.Size(82, 21)
        Me.cb_categoria.TabIndex = 4
        '
        'btn_excluir
        '
        Me.btn_excluir.Location = New System.Drawing.Point(467, 21)
        Me.btn_excluir.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btn_excluir.Name = "btn_excluir"
        Me.btn_excluir.Size = New System.Drawing.Size(75, 29)
        Me.btn_excluir.TabIndex = 5
        Me.btn_excluir.Text = "EXCLUIR"
        Me.btn_excluir.UseVisualStyleBackColor = True
        '
        'btn_novo
        '
        Me.btn_novo.Location = New System.Drawing.Point(310, 21)
        Me.btn_novo.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btn_novo.Name = "btn_novo"
        Me.btn_novo.Size = New System.Drawing.Size(75, 29)
        Me.btn_novo.TabIndex = 6
        Me.btn_novo.Text = "NOVO"
        Me.btn_novo.UseVisualStyleBackColor = True
        '
        'btn_gravar
        '
        Me.btn_gravar.Location = New System.Drawing.Point(389, 21)
        Me.btn_gravar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btn_gravar.Name = "btn_gravar"
        Me.btn_gravar.Size = New System.Drawing.Size(75, 29)
        Me.btn_gravar.TabIndex = 7
        Me.btn_gravar.Text = "GRAVAR"
        Me.btn_gravar.UseVisualStyleBackColor = True
        '
        'txt_buscar
        '
        Me.txt_buscar.Location = New System.Drawing.Point(163, 82)
        Me.txt_buscar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txt_buscar.Name = "txt_buscar"
        Me.txt_buscar.Size = New System.Drawing.Size(138, 20)
        Me.txt_buscar.TabIndex = 8
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(161, 65)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(83, 13)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "Buscar Produto:"
        '
        'frm_produtos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(550, 352)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txt_buscar)
        Me.Controls.Add(Me.btn_gravar)
        Me.Controls.Add(Me.btn_novo)
        Me.Controls.Add(Me.btn_excluir)
        Me.Controls.Add(Me.cb_categoria)
        Me.Controls.Add(Me.dgv_produtos)
        Me.Controls.Add(Me.txt_estoque)
        Me.Controls.Add(Me.txt_preco)
        Me.Controls.Add(Me.txt_nome)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "frm_produtos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "PRODUTOS"
        CType(Me.dgv_produtos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txt_nome As TextBox
    Friend WithEvents txt_preco As TextBox
    Friend WithEvents txt_estoque As TextBox
    Friend WithEvents dgv_produtos As DataGridView
    Friend WithEvents cb_categoria As ComboBox
    Friend WithEvents btn_excluir As Button
    Friend WithEvents btn_novo As Button
    Friend WithEvents btn_gravar As Button
    Friend WithEvents txt_buscar As TextBox
    Friend WithEvents Label1 As Label
End Class
