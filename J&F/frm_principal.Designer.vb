<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_principal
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_principal))
        Me.btn_produtos = New System.Windows.Forms.Button()
        Me.btn_totem = New System.Windows.Forms.Button()
        Me.btn_funcionarios = New System.Windows.Forms.Button()
        Me.btn_sair = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btn_produtos
        '
        Me.btn_produtos.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btn_produtos.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_produtos.ForeColor = System.Drawing.Color.Red
        Me.btn_produtos.Location = New System.Drawing.Point(11, 18)
        Me.btn_produtos.Margin = New System.Windows.Forms.Padding(2)
        Me.btn_produtos.Name = "btn_produtos"
        Me.btn_produtos.Size = New System.Drawing.Size(238, 110)
        Me.btn_produtos.TabIndex = 0
        Me.btn_produtos.Text = "Cadastro de Produtos"
        Me.btn_produtos.UseVisualStyleBackColor = False
        '
        'btn_totem
        '
        Me.btn_totem.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btn_totem.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_totem.ForeColor = System.Drawing.Color.Red
        Me.btn_totem.Location = New System.Drawing.Point(11, 254)
        Me.btn_totem.Margin = New System.Windows.Forms.Padding(2)
        Me.btn_totem.Name = "btn_totem"
        Me.btn_totem.Size = New System.Drawing.Size(238, 110)
        Me.btn_totem.TabIndex = 1
        Me.btn_totem.Text = "Totem de Autoatendimento"
        Me.btn_totem.UseVisualStyleBackColor = False
        '
        'btn_funcionarios
        '
        Me.btn_funcionarios.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btn_funcionarios.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_funcionarios.ForeColor = System.Drawing.Color.Red
        Me.btn_funcionarios.Location = New System.Drawing.Point(442, 18)
        Me.btn_funcionarios.Margin = New System.Windows.Forms.Padding(2)
        Me.btn_funcionarios.Name = "btn_funcionarios"
        Me.btn_funcionarios.Size = New System.Drawing.Size(238, 110)
        Me.btn_funcionarios.TabIndex = 2
        Me.btn_funcionarios.Text = "Gerenciar Funcionarios"
        Me.btn_funcionarios.UseVisualStyleBackColor = False
        '
        'btn_sair
        '
        Me.btn_sair.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btn_sair.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_sair.ForeColor = System.Drawing.Color.Red
        Me.btn_sair.Location = New System.Drawing.Point(442, 254)
        Me.btn_sair.Margin = New System.Windows.Forms.Padding(2)
        Me.btn_sair.Name = "btn_sair"
        Me.btn_sair.Size = New System.Drawing.Size(238, 110)
        Me.btn_sair.TabIndex = 3
        Me.btn_sair.Text = "SAIR"
        Me.btn_sair.UseVisualStyleBackColor = False
        '
        'frm_principal
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(700, 375)
        Me.Controls.Add(Me.btn_sair)
        Me.Controls.Add(Me.btn_funcionarios)
        Me.Controls.Add(Me.btn_totem)
        Me.Controls.Add(Me.btn_produtos)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "frm_principal"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "PRINCIPAL"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btn_produtos As Button
    Friend WithEvents btn_totem As Button
    Friend WithEvents btn_funcionarios As Button
    Friend WithEvents btn_sair As Button
End Class
