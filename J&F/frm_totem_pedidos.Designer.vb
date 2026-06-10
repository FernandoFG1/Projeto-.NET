<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm_totem_pedidos
    Inherits System.Windows.Forms.Form

    'Descartar substituições de formulário para limpar a lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_totem_pedidos))
		Me.lbl_total = New System.Windows.Forms.Label()
		Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
		Me.btn_avancar = New System.Windows.Forms.Button()
		Me.btn_voltar = New System.Windows.Forms.Button()
		Me.TabPage5 = New System.Windows.Forms.TabPage()
		Me.Label7 = New System.Windows.Forms.Label()
		Me.Label4 = New System.Windows.Forms.Label()
		Me.RadioButton4 = New System.Windows.Forms.RadioButton()
		Me.RadioButton3 = New System.Windows.Forms.RadioButton()
		Me.RadioButton2 = New System.Windows.Forms.RadioButton()
		Me.RadioButton1 = New System.Windows.Forms.RadioButton()
		Me.lst_resumo = New System.Windows.Forms.ListBox()
		Me.TabPage4 = New System.Windows.Forms.TabPage()
		Me.Label6 = New System.Windows.Forms.Label()
		Me.cb_bebida = New System.Windows.Forms.ComboBox()
		Me.TabPage3 = New System.Windows.Forms.TabPage()
		Me.Label5 = New System.Windows.Forms.Label()
		Me.cb_acompanhamento = New System.Windows.Forms.ComboBox()
		Me.TabPage2 = New System.Windows.Forms.TabPage()
		Me.Label9 = New System.Windows.Forms.Label()
		Me.clb_adicionais = New System.Windows.Forms.CheckedListBox()
		Me.Montagem = New System.Windows.Forms.TabPage()
		Me.Label3 = New System.Windows.Forms.Label()
		Me.Label2 = New System.Windows.Forms.Label()
		Me.Label1 = New System.Windows.Forms.Label()
		Me.cb_queijo = New System.Windows.Forms.ComboBox()
		Me.cb_hamburguer = New System.Windows.Forms.ComboBox()
		Me.cb_pao = New System.Windows.Forms.ComboBox()
		Me.TabControl1 = New System.Windows.Forms.TabControl()
		Me.TabPage5.SuspendLayout()
		Me.TabPage4.SuspendLayout()
		Me.TabPage3.SuspendLayout()
		Me.TabPage2.SuspendLayout()
		Me.Montagem.SuspendLayout()
		Me.TabControl1.SuspendLayout()
		Me.SuspendLayout()
		'
		'lbl_total
		'
		Me.lbl_total.AutoSize = True
		Me.lbl_total.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.lbl_total.ForeColor = System.Drawing.Color.Red
		Me.lbl_total.Location = New System.Drawing.Point(550, 783)
		Me.lbl_total.Name = "lbl_total"
		Me.lbl_total.Size = New System.Drawing.Size(123, 47)
		Me.lbl_total.TabIndex = 0
		Me.lbl_total.Text = "Total:"
		'
		'btn_avancar
		'
		Me.btn_avancar.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
		Me.btn_avancar.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btn_avancar.ForeColor = System.Drawing.Color.Red
		Me.btn_avancar.Location = New System.Drawing.Point(320, 777)
		Me.btn_avancar.Name = "btn_avancar"
		Me.btn_avancar.Size = New System.Drawing.Size(206, 75)
		Me.btn_avancar.TabIndex = 1
		Me.btn_avancar.Text = "AVANÇAR"
		Me.btn_avancar.UseVisualStyleBackColor = False
		'
		'btn_voltar
		'
		Me.btn_voltar.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
		Me.btn_voltar.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btn_voltar.ForeColor = System.Drawing.Color.Red
		Me.btn_voltar.Location = New System.Drawing.Point(69, 777)
		Me.btn_voltar.Name = "btn_voltar"
		Me.btn_voltar.Size = New System.Drawing.Size(206, 75)
		Me.btn_voltar.TabIndex = 2
		Me.btn_voltar.Text = "VOLTAR"
		Me.btn_voltar.UseVisualStyleBackColor = False
		Me.btn_voltar.Visible = False
		'
		'TabPage5
		'
		Me.TabPage5.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
		Me.TabPage5.Controls.Add(Me.Label7)
		Me.TabPage5.Controls.Add(Me.Label4)
		Me.TabPage5.Controls.Add(Me.RadioButton4)
		Me.TabPage5.Controls.Add(Me.RadioButton3)
		Me.TabPage5.Controls.Add(Me.RadioButton2)
		Me.TabPage5.Controls.Add(Me.RadioButton1)
		Me.TabPage5.Controls.Add(Me.lst_resumo)
		Me.TabPage5.Location = New System.Drawing.Point(4, 29)
		Me.TabPage5.Name = "TabPage5"
		Me.TabPage5.Size = New System.Drawing.Size(985, 750)
		Me.TabPage5.TabIndex = 4
		Me.TabPage5.Text = "Resumo"
		'
		'Label7
		'
		Me.Label7.AutoSize = True
		Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label7.ForeColor = System.Drawing.Color.Red
		Me.Label7.Location = New System.Drawing.Point(12, 17)
		Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
		Me.Label7.Name = "Label7"
		Me.Label7.Size = New System.Drawing.Size(297, 37)
		Me.Label7.TabIndex = 6
		Me.Label7.Text = "Resumo do Pedido:"
		'
		'Label4
		'
		Me.Label4.AutoSize = True
		Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label4.ForeColor = System.Drawing.Color.Red
		Me.Label4.Location = New System.Drawing.Point(610, 23)
		Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
		Me.Label4.Name = "Label4"
		Me.Label4.Size = New System.Drawing.Size(352, 29)
		Me.Label4.TabIndex = 5
		Me.Label4.Text = "Escolha a forma de pagamento:"
		'
		'RadioButton4
		'
		Me.RadioButton4.AutoSize = True
		Me.RadioButton4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.RadioButton4.ForeColor = System.Drawing.Color.Red
		Me.RadioButton4.Location = New System.Drawing.Point(717, 183)
		Me.RadioButton4.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
		Me.RadioButton4.Name = "RadioButton4"
		Me.RadioButton4.Size = New System.Drawing.Size(188, 33)
		Me.RadioButton4.TabIndex = 4
		Me.RadioButton4.TabStop = True
		Me.RadioButton4.Text = "Vale Refeição"
		Me.RadioButton4.UseVisualStyleBackColor = True
		'
		'RadioButton3
		'
		Me.RadioButton3.AutoSize = True
		Me.RadioButton3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.RadioButton3.ForeColor = System.Drawing.Color.Red
		Me.RadioButton3.Location = New System.Drawing.Point(717, 148)
		Me.RadioButton3.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
		Me.RadioButton3.Name = "RadioButton3"
		Me.RadioButton3.Size = New System.Drawing.Size(109, 33)
		Me.RadioButton3.TabIndex = 3
		Me.RadioButton3.TabStop = True
		Me.RadioButton3.Text = "Débito"
		Me.RadioButton3.UseVisualStyleBackColor = True
		'
		'RadioButton2
		'
		Me.RadioButton2.AutoSize = True
		Me.RadioButton2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.RadioButton2.ForeColor = System.Drawing.Color.Red
		Me.RadioButton2.Location = New System.Drawing.Point(717, 112)
		Me.RadioButton2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
		Me.RadioButton2.Name = "RadioButton2"
		Me.RadioButton2.Size = New System.Drawing.Size(117, 33)
		Me.RadioButton2.TabIndex = 2
		Me.RadioButton2.TabStop = True
		Me.RadioButton2.Text = "Crédito"
		Me.RadioButton2.UseVisualStyleBackColor = True
		'
		'RadioButton1
		'
		Me.RadioButton1.AutoSize = True
		Me.RadioButton1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.RadioButton1.ForeColor = System.Drawing.Color.Red
		Me.RadioButton1.Location = New System.Drawing.Point(717, 77)
		Me.RadioButton1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
		Me.RadioButton1.Name = "RadioButton1"
		Me.RadioButton1.Size = New System.Drawing.Size(77, 33)
		Me.RadioButton1.TabIndex = 1
		Me.RadioButton1.TabStop = True
		Me.RadioButton1.Text = "PIX"
		Me.RadioButton1.UseVisualStyleBackColor = True
		'
		'lst_resumo
		'
		Me.lst_resumo.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
		Me.lst_resumo.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.lst_resumo.ForeColor = System.Drawing.Color.Red
		Me.lst_resumo.FormattingEnabled = True
		Me.lst_resumo.ItemHeight = 37
		Me.lst_resumo.Location = New System.Drawing.Point(20, 60)
		Me.lst_resumo.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
		Me.lst_resumo.Name = "lst_resumo"
		Me.lst_resumo.Size = New System.Drawing.Size(566, 633)
		Me.lst_resumo.TabIndex = 0
		'
		'TabPage4
		'
		Me.TabPage4.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
		Me.TabPage4.Controls.Add(Me.Label6)
		Me.TabPage4.Controls.Add(Me.cb_bebida)
		Me.TabPage4.Location = New System.Drawing.Point(4, 29)
		Me.TabPage4.Name = "TabPage4"
		Me.TabPage4.Size = New System.Drawing.Size(985, 750)
		Me.TabPage4.TabIndex = 3
		Me.TabPage4.Text = "Bebida"
		'
		'Label6
		'
		Me.Label6.AutoSize = True
		Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label6.ForeColor = System.Drawing.Color.Red
		Me.Label6.Location = New System.Drawing.Point(206, 182)
		Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
		Me.Label6.Name = "Label6"
		Me.Label6.Size = New System.Drawing.Size(309, 37)
		Me.Label6.TabIndex = 2
		Me.Label6.Text = "Escolha sua Bebida:"
		'
		'cb_bebida
		'
		Me.cb_bebida.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cb_bebida.FormattingEnabled = True
		Me.cb_bebida.Location = New System.Drawing.Point(141, 245)
		Me.cb_bebida.Name = "cb_bebida"
		Me.cb_bebida.Size = New System.Drawing.Size(516, 45)
		Me.cb_bebida.TabIndex = 1
		'
		'TabPage3
		'
		Me.TabPage3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
		Me.TabPage3.Controls.Add(Me.Label5)
		Me.TabPage3.Controls.Add(Me.cb_acompanhamento)
		Me.TabPage3.Location = New System.Drawing.Point(4, 29)
		Me.TabPage3.Name = "TabPage3"
		Me.TabPage3.Size = New System.Drawing.Size(985, 750)
		Me.TabPage3.TabIndex = 2
		Me.TabPage3.Text = "Acompanhamentos"
		'
		'Label5
		'
		Me.Label5.AutoSize = True
		Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label5.ForeColor = System.Drawing.Color.Red
		Me.Label5.Location = New System.Drawing.Point(170, 194)
		Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
		Me.Label5.Name = "Label5"
		Me.Label5.Size = New System.Drawing.Size(461, 37)
		Me.Label5.TabIndex = 1
		Me.Label5.Text = "Escolha um acompanhamento:"
		'
		'cb_acompanhamento
		'
		Me.cb_acompanhamento.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cb_acompanhamento.FormattingEnabled = True
		Me.cb_acompanhamento.Location = New System.Drawing.Point(111, 254)
		Me.cb_acompanhamento.Name = "cb_acompanhamento"
		Me.cb_acompanhamento.Size = New System.Drawing.Size(598, 45)
		Me.cb_acompanhamento.TabIndex = 0
		'
		'TabPage2
		'
		Me.TabPage2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
		Me.TabPage2.Controls.Add(Me.Label9)
		Me.TabPage2.Controls.Add(Me.clb_adicionais)
		Me.TabPage2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
		Me.TabPage2.Location = New System.Drawing.Point(4, 29)
		Me.TabPage2.Name = "TabPage2"
		Me.TabPage2.Padding = New System.Windows.Forms.Padding(3, 3, 3, 3)
		Me.TabPage2.Size = New System.Drawing.Size(985, 750)
		Me.TabPage2.TabIndex = 1
		Me.TabPage2.Text = "Adicionais"
		'
		'Label9
		'
		Me.Label9.AutoSize = True
		Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label9.ForeColor = System.Drawing.Color.Red
		Me.Label9.Location = New System.Drawing.Point(182, 52)
		Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
		Me.Label9.Name = "Label9"
		Me.Label9.Size = New System.Drawing.Size(327, 37)
		Me.Label9.TabIndex = 2
		Me.Label9.Text = "Escolha seu adicional"
		'
		'clb_adicionais
		'
		Me.clb_adicionais.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
		Me.clb_adicionais.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.clb_adicionais.ForeColor = System.Drawing.Color.Red
		Me.clb_adicionais.Location = New System.Drawing.Point(140, 94)
		Me.clb_adicionais.Name = "clb_adicionais"
		Me.clb_adicionais.Size = New System.Drawing.Size(562, 524)
		Me.clb_adicionais.TabIndex = 0
		'
		'Montagem
		'
		Me.Montagem.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
		Me.Montagem.Controls.Add(Me.Label3)
		Me.Montagem.Controls.Add(Me.Label2)
		Me.Montagem.Controls.Add(Me.Label1)
		Me.Montagem.Controls.Add(Me.cb_queijo)
		Me.Montagem.Controls.Add(Me.cb_hamburguer)
		Me.Montagem.Controls.Add(Me.cb_pao)
		Me.Montagem.Location = New System.Drawing.Point(4, 29)
		Me.Montagem.Name = "Montagem"
		Me.Montagem.Padding = New System.Windows.Forms.Padding(3, 3, 3, 3)
		Me.Montagem.Size = New System.Drawing.Size(985, 750)
		Me.Montagem.TabIndex = 0
		Me.Montagem.Text = "Montagem"
		'
		'Label3
		'
		Me.Label3.AutoSize = True
		Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label3.ForeColor = System.Drawing.Color.Red
		Me.Label3.Location = New System.Drawing.Point(268, 395)
		Me.Label3.Name = "Label3"
		Me.Label3.Size = New System.Drawing.Size(234, 37)
		Me.Label3.TabIndex = 5
		Me.Label3.Text = "Tipo de Queijo:"
		'
		'Label2
		'
		Me.Label2.AutoSize = True
		Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label2.ForeColor = System.Drawing.Color.Red
		Me.Label2.Location = New System.Drawing.Point(268, 275)
		Me.Label2.Name = "Label2"
		Me.Label2.Size = New System.Drawing.Size(321, 37)
		Me.Label2.TabIndex = 4
		Me.Label2.Text = "Tipo de Hamburguer:"
		'
		'Label1
		'
		Me.Label1.AutoSize = True
		Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label1.ForeColor = System.Drawing.Color.Red
		Me.Label1.Location = New System.Drawing.Point(268, 149)
		Me.Label1.Name = "Label1"
		Me.Label1.Size = New System.Drawing.Size(199, 37)
		Me.Label1.TabIndex = 3
		Me.Label1.Text = "Tipo de Pão:"
		'
		'cb_queijo
		'
		Me.cb_queijo.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cb_queijo.ForeColor = System.Drawing.Color.Red
		Me.cb_queijo.FormattingEnabled = True
		Me.cb_queijo.Location = New System.Drawing.Point(220, 454)
		Me.cb_queijo.Name = "cb_queijo"
		Me.cb_queijo.Size = New System.Drawing.Size(403, 45)
		Me.cb_queijo.TabIndex = 2
		'
		'cb_hamburguer
		'
		Me.cb_hamburguer.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cb_hamburguer.ForeColor = System.Drawing.Color.Red
		Me.cb_hamburguer.FormattingEnabled = True
		Me.cb_hamburguer.Location = New System.Drawing.Point(220, 325)
		Me.cb_hamburguer.Name = "cb_hamburguer"
		Me.cb_hamburguer.Size = New System.Drawing.Size(403, 45)
		Me.cb_hamburguer.TabIndex = 1
		'
		'cb_pao
		'
		Me.cb_pao.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cb_pao.ForeColor = System.Drawing.Color.Red
		Me.cb_pao.FormattingEnabled = True
		Me.cb_pao.Location = New System.Drawing.Point(220, 189)
		Me.cb_pao.Name = "cb_pao"
		Me.cb_pao.Size = New System.Drawing.Size(403, 45)
		Me.cb_pao.TabIndex = 0
		'
		'TabControl1
		'
		Me.TabControl1.Controls.Add(Me.Montagem)
		Me.TabControl1.Controls.Add(Me.TabPage2)
		Me.TabControl1.Controls.Add(Me.TabPage3)
		Me.TabControl1.Controls.Add(Me.TabPage4)
		Me.TabControl1.Controls.Add(Me.TabPage5)
		Me.TabControl1.Location = New System.Drawing.Point(-8, -3)
		Me.TabControl1.Name = "TabControl1"
		Me.TabControl1.SelectedIndex = 0
		Me.TabControl1.Size = New System.Drawing.Size(993, 783)
		Me.TabControl1.TabIndex = 0
		'
		'frm_totem_pedidos
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
		Me.ClientSize = New System.Drawing.Size(980, 869)
		Me.Controls.Add(Me.btn_voltar)
		Me.Controls.Add(Me.lbl_total)
		Me.Controls.Add(Me.btn_avancar)
		Me.Controls.Add(Me.TabControl1)
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.Name = "frm_totem_pedidos"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		Me.Text = "PEDIDOS"
		Me.TabPage5.ResumeLayout(False)
		Me.TabPage5.PerformLayout()
		Me.TabPage4.ResumeLayout(False)
		Me.TabPage4.PerformLayout()
		Me.TabPage3.ResumeLayout(False)
		Me.TabPage3.PerformLayout()
		Me.TabPage2.ResumeLayout(False)
		Me.TabPage2.PerformLayout()
		Me.Montagem.ResumeLayout(False)
		Me.Montagem.PerformLayout()
		Me.TabControl1.ResumeLayout(False)
		Me.ResumeLayout(False)
		Me.PerformLayout()

	End Sub
	Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents TabPage5 As TabPage
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents cb_bebida As ComboBox
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents cb_acompanhamento As ComboBox
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents clb_adicionais As CheckedListBox
    Friend WithEvents Montagem As TabPage
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents cb_queijo As ComboBox
    Friend WithEvents cb_hamburguer As ComboBox
    Friend WithEvents cb_pao As ComboBox
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents lst_resumo As ListBox
    Friend WithEvents Label4 As Label
    Friend WithEvents RadioButton4 As RadioButton
    Friend WithEvents RadioButton3 As RadioButton
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents lbl_total As Label
    Friend WithEvents btn_avancar As Button
    Friend WithEvents btn_voltar As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents Label9 As Label
End Class
