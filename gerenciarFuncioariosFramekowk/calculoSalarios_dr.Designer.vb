<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class calculoSalarios_dr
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
        Me.btn_gravar = New Guna.UI.WinForms.GunaButton()
        Me.btn_voltar = New Guna.UI.WinForms.GunaButton()
        Me.calculosalarial = New Guna.UI.WinForms.GunaLabel()
        Me.nome = New Guna.UI.WinForms.GunaLabel()
        Me.nivel = New Guna.UI.WinForms.GunaLabel()
        Me.txt_nivel = New Guna.UI.WinForms.GunaTextBox()
        Me.departamento = New Guna.UI.WinForms.GunaLabel()
        Me.txt_departamento = New Guna.UI.WinForms.GunaTextBox()
        Me.horas = New Guna.UI.WinForms.GunaLabel()
        Me.txt_horas_trab = New Guna.UI.WinForms.GunaTextBox()
        Me.valor = New Guna.UI.WinForms.GunaLabel()
        Me.txt_valor_hora = New Guna.UI.WinForms.GunaTextBox()
        Me.total = New Guna.UI.WinForms.GunaLabel()
        Me.txt_total = New Guna.UI.WinForms.GunaTextBox()
        Me.txt_competencia = New Guna.UI.WinForms.GunaTextBox()
        Me.competencia = New Guna.UI.WinForms.GunaLabel()
        Me.cmb_nome = New Guna.UI.WinForms.GunaComboBox()
        Me.PanelCentral = New System.Windows.Forms.Panel()
        Me.PanelCima = New System.Windows.Forms.Panel()
        Me.PanelCentral.SuspendLayout()
        Me.PanelCima.SuspendLayout()
        Me.SuspendLayout()
        '
        'btn_gravar
        '
        Me.btn_gravar.AnimationHoverSpeed = 0.07!
        Me.btn_gravar.AnimationSpeed = 0.03!
        Me.btn_gravar.BackColor = System.Drawing.Color.Transparent
        Me.btn_gravar.BaseColor = System.Drawing.Color.DarkRed
        Me.btn_gravar.BorderColor = System.Drawing.Color.Black
        Me.btn_gravar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_gravar.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btn_gravar.FocusedColor = System.Drawing.Color.Empty
        Me.btn_gravar.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btn_gravar.ForeColor = System.Drawing.Color.White
        Me.btn_gravar.Image = Nothing
        Me.btn_gravar.ImageSize = New System.Drawing.Size(20, 20)
        Me.btn_gravar.Location = New System.Drawing.Point(328, 158)
        Me.btn_gravar.Margin = New System.Windows.Forms.Padding(2)
        Me.btn_gravar.Name = "btn_gravar"
        Me.btn_gravar.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btn_gravar.OnHoverBorderColor = System.Drawing.Color.Black
        Me.btn_gravar.OnHoverForeColor = System.Drawing.Color.White
        Me.btn_gravar.OnHoverImage = Nothing
        Me.btn_gravar.OnPressedColor = System.Drawing.Color.Black
        Me.btn_gravar.Radius = 15
        Me.btn_gravar.Size = New System.Drawing.Size(179, 36)
        Me.btn_gravar.TabIndex = 15
        Me.btn_gravar.Text = "Gravar"
        Me.btn_gravar.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btn_voltar
        '
        Me.btn_voltar.AnimationHoverSpeed = 0.07!
        Me.btn_voltar.AnimationSpeed = 0.03!
        Me.btn_voltar.BackColor = System.Drawing.Color.Transparent
        Me.btn_voltar.BaseColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btn_voltar.BorderColor = System.Drawing.Color.Black
        Me.btn_voltar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_voltar.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btn_voltar.FocusedColor = System.Drawing.Color.Empty
        Me.btn_voltar.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btn_voltar.ForeColor = System.Drawing.Color.White
        Me.btn_voltar.Image = Nothing
        Me.btn_voltar.ImageSize = New System.Drawing.Size(20, 20)
        Me.btn_voltar.Location = New System.Drawing.Point(0, 281)
        Me.btn_voltar.Margin = New System.Windows.Forms.Padding(2)
        Me.btn_voltar.Name = "btn_voltar"
        Me.btn_voltar.OnHoverBaseColor = System.Drawing.Color.DarkRed
        Me.btn_voltar.OnHoverBorderColor = System.Drawing.Color.Black
        Me.btn_voltar.OnHoverForeColor = System.Drawing.Color.White
        Me.btn_voltar.OnHoverImage = Nothing
        Me.btn_voltar.OnPressedColor = System.Drawing.Color.Black
        Me.btn_voltar.Radius = 15
        Me.btn_voltar.Size = New System.Drawing.Size(96, 30)
        Me.btn_voltar.TabIndex = 16
        Me.btn_voltar.Text = "Voltar"
        Me.btn_voltar.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'calculosalarial
        '
        Me.calculosalarial.AutoSize = True
        Me.calculosalarial.BackColor = System.Drawing.Color.DarkRed
        Me.calculosalarial.Font = New System.Drawing.Font("Microsoft Sans Serif", 23.0!)
        Me.calculosalarial.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.calculosalarial.Location = New System.Drawing.Point(322, 50)
        Me.calculosalarial.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.calculosalarial.Name = "calculosalarial"
        Me.calculosalarial.Size = New System.Drawing.Size(229, 35)
        Me.calculosalarial.TabIndex = 40
        Me.calculosalarial.Text = "Cálculo Salarial"
        '
        'nome
        '
        Me.nome.AutoSize = True
        Me.nome.BackColor = System.Drawing.Color.Transparent
        Me.nome.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.nome.ForeColor = System.Drawing.SystemColors.ControlText
        Me.nome.Location = New System.Drawing.Point(122, 5)
        Me.nome.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.nome.Name = "nome"
        Me.nome.Size = New System.Drawing.Size(46, 19)
        Me.nome.TabIndex = 43
        Me.nome.Text = "Nome"
        '
        'nivel
        '
        Me.nivel.AutoSize = True
        Me.nivel.BackColor = System.Drawing.Color.Transparent
        Me.nivel.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.nivel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.nivel.Location = New System.Drawing.Point(365, 5)
        Me.nivel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.nivel.Name = "nivel"
        Me.nivel.Size = New System.Drawing.Size(39, 19)
        Me.nivel.TabIndex = 45
        Me.nivel.Text = "Nível"
        '
        'txt_nivel
        '
        Me.txt_nivel.BackColor = System.Drawing.Color.Transparent
        Me.txt_nivel.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_nivel.BorderColor = System.Drawing.Color.Silver
        Me.txt_nivel.BorderSize = 1
        Me.txt_nivel.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_nivel.FocusedBaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_nivel.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_nivel.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_nivel.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_nivel.Location = New System.Drawing.Point(364, 24)
        Me.txt_nivel.Margin = New System.Windows.Forms.Padding(2)
        Me.txt_nivel.Name = "txt_nivel"
        Me.txt_nivel.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_nivel.Radius = 12
        Me.txt_nivel.ReadOnly = True
        Me.txt_nivel.SelectedText = ""
        Me.txt_nivel.Size = New System.Drawing.Size(143, 34)
        Me.txt_nivel.TabIndex = 44
        '
        'departamento
        '
        Me.departamento.AutoSize = True
        Me.departamento.BackColor = System.Drawing.Color.Transparent
        Me.departamento.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.departamento.ForeColor = System.Drawing.SystemColors.ControlText
        Me.departamento.Location = New System.Drawing.Point(525, 5)
        Me.departamento.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.departamento.Name = "departamento"
        Me.departamento.Size = New System.Drawing.Size(98, 19)
        Me.departamento.TabIndex = 47
        Me.departamento.Text = "Departamento"
        '
        'txt_departamento
        '
        Me.txt_departamento.BackColor = System.Drawing.Color.Transparent
        Me.txt_departamento.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_departamento.BorderColor = System.Drawing.Color.Silver
        Me.txt_departamento.BorderSize = 1
        Me.txt_departamento.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_departamento.FocusedBaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_departamento.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_departamento.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_departamento.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_departamento.Location = New System.Drawing.Point(523, 24)
        Me.txt_departamento.Margin = New System.Windows.Forms.Padding(2)
        Me.txt_departamento.Name = "txt_departamento"
        Me.txt_departamento.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_departamento.Radius = 12
        Me.txt_departamento.ReadOnly = True
        Me.txt_departamento.SelectedText = ""
        Me.txt_departamento.Size = New System.Drawing.Size(143, 34)
        Me.txt_departamento.TabIndex = 46
        '
        'horas
        '
        Me.horas.AutoSize = True
        Me.horas.BackColor = System.Drawing.Color.Transparent
        Me.horas.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.horas.ForeColor = System.Drawing.SystemColors.ControlText
        Me.horas.Location = New System.Drawing.Point(266, 70)
        Me.horas.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.horas.Name = "horas"
        Me.horas.Size = New System.Drawing.Size(121, 19)
        Me.horas.TabIndex = 49
        Me.horas.Text = "Horas Trabalhadas"
        '
        'txt_horas_trab
        '
        Me.txt_horas_trab.BackColor = System.Drawing.Color.Transparent
        Me.txt_horas_trab.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_horas_trab.BorderColor = System.Drawing.Color.Silver
        Me.txt_horas_trab.BorderSize = 1
        Me.txt_horas_trab.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_horas_trab.FocusedBaseColor = System.Drawing.Color.White
        Me.txt_horas_trab.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_horas_trab.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_horas_trab.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_horas_trab.Location = New System.Drawing.Point(261, 91)
        Me.txt_horas_trab.Margin = New System.Windows.Forms.Padding(2)
        Me.txt_horas_trab.Name = "txt_horas_trab"
        Me.txt_horas_trab.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_horas_trab.Radius = 12
        Me.txt_horas_trab.SelectedText = ""
        Me.txt_horas_trab.Size = New System.Drawing.Size(143, 34)
        Me.txt_horas_trab.TabIndex = 48
        '
        'valor
        '
        Me.valor.AutoSize = True
        Me.valor.BackColor = System.Drawing.Color.Transparent
        Me.valor.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.valor.ForeColor = System.Drawing.SystemColors.ControlText
        Me.valor.Location = New System.Drawing.Point(423, 70)
        Me.valor.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.valor.Name = "valor"
        Me.valor.Size = New System.Drawing.Size(93, 19)
        Me.valor.TabIndex = 51
        Me.valor.Text = "Valor da Hora"
        '
        'txt_valor_hora
        '
        Me.txt_valor_hora.BackColor = System.Drawing.Color.Transparent
        Me.txt_valor_hora.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_valor_hora.BorderColor = System.Drawing.Color.Silver
        Me.txt_valor_hora.BorderSize = 1
        Me.txt_valor_hora.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_valor_hora.FocusedBaseColor = System.Drawing.Color.White
        Me.txt_valor_hora.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_valor_hora.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_valor_hora.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_valor_hora.Location = New System.Drawing.Point(418, 91)
        Me.txt_valor_hora.Margin = New System.Windows.Forms.Padding(2)
        Me.txt_valor_hora.Name = "txt_valor_hora"
        Me.txt_valor_hora.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_valor_hora.Radius = 12
        Me.txt_valor_hora.SelectedText = ""
        Me.txt_valor_hora.Size = New System.Drawing.Size(143, 34)
        Me.txt_valor_hora.TabIndex = 50
        '
        'total
        '
        Me.total.AutoSize = True
        Me.total.BackColor = System.Drawing.Color.Transparent
        Me.total.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.total.ForeColor = System.Drawing.SystemColors.ControlText
        Me.total.Location = New System.Drawing.Point(585, 70)
        Me.total.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.total.Name = "total"
        Me.total.Size = New System.Drawing.Size(38, 19)
        Me.total.TabIndex = 53
        Me.total.Text = "Total"
        '
        'txt_total
        '
        Me.txt_total.BackColor = System.Drawing.Color.Transparent
        Me.txt_total.BaseColor = System.Drawing.Color.Silver
        Me.txt_total.BorderColor = System.Drawing.Color.Silver
        Me.txt_total.BorderSize = 1
        Me.txt_total.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_total.FocusedBaseColor = System.Drawing.Color.White
        Me.txt_total.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_total.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_total.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_total.Location = New System.Drawing.Point(586, 91)
        Me.txt_total.Margin = New System.Windows.Forms.Padding(2)
        Me.txt_total.Name = "txt_total"
        Me.txt_total.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_total.Radius = 12
        Me.txt_total.ReadOnly = True
        Me.txt_total.SelectedText = ""
        Me.txt_total.Size = New System.Drawing.Size(143, 34)
        Me.txt_total.TabIndex = 52
        '
        'txt_competencia
        '
        Me.txt_competencia.BackColor = System.Drawing.Color.Transparent
        Me.txt_competencia.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_competencia.BorderColor = System.Drawing.Color.Silver
        Me.txt_competencia.BorderSize = 1
        Me.txt_competencia.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_competencia.FocusedBaseColor = System.Drawing.Color.White
        Me.txt_competencia.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_competencia.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_competencia.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_competencia.Location = New System.Drawing.Point(75, 91)
        Me.txt_competencia.Margin = New System.Windows.Forms.Padding(2)
        Me.txt_competencia.Name = "txt_competencia"
        Me.txt_competencia.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_competencia.Radius = 12
        Me.txt_competencia.SelectedText = ""
        Me.txt_competencia.Size = New System.Drawing.Size(160, 34)
        Me.txt_competencia.TabIndex = 54
        '
        'competencia
        '
        Me.competencia.AutoSize = True
        Me.competencia.BackColor = System.Drawing.Color.Transparent
        Me.competencia.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.competencia.ForeColor = System.Drawing.SystemColors.ControlText
        Me.competencia.Location = New System.Drawing.Point(78, 70)
        Me.competencia.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.competencia.Name = "competencia"
        Me.competencia.Size = New System.Drawing.Size(157, 19)
        Me.competencia.TabIndex = 55
        Me.competencia.Text = "Competência (Mês/Ano)"
        '
        'cmb_nome
        '
        Me.cmb_nome.BackColor = System.Drawing.Color.Transparent
        Me.cmb_nome.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.cmb_nome.BorderColor = System.Drawing.Color.Silver
        Me.cmb_nome.BorderSize = 1
        Me.cmb_nome.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmb_nome.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_nome.FocusedColor = System.Drawing.Color.Empty
        Me.cmb_nome.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmb_nome.ForeColor = System.Drawing.Color.Black
        Me.cmb_nome.FormattingEnabled = True
        Me.cmb_nome.Location = New System.Drawing.Point(121, 26)
        Me.cmb_nome.Margin = New System.Windows.Forms.Padding(2)
        Me.cmb_nome.Name = "cmb_nome"
        Me.cmb_nome.OnHoverItemBaseColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmb_nome.OnHoverItemForeColor = System.Drawing.Color.WhiteSmoke
        Me.cmb_nome.Radius = 12
        Me.cmb_nome.Size = New System.Drawing.Size(231, 26)
        Me.cmb_nome.TabIndex = 56
        '
        'PanelCentral
        '
        Me.PanelCentral.Controls.Add(Me.txt_valor_hora)
        Me.PanelCentral.Controls.Add(Me.cmb_nome)
        Me.PanelCentral.Controls.Add(Me.btn_gravar)
        Me.PanelCentral.Controls.Add(Me.competencia)
        Me.PanelCentral.Controls.Add(Me.btn_voltar)
        Me.PanelCentral.Controls.Add(Me.txt_competencia)
        Me.PanelCentral.Controls.Add(Me.nome)
        Me.PanelCentral.Controls.Add(Me.total)
        Me.PanelCentral.Controls.Add(Me.txt_nivel)
        Me.PanelCentral.Controls.Add(Me.txt_total)
        Me.PanelCentral.Controls.Add(Me.nivel)
        Me.PanelCentral.Controls.Add(Me.valor)
        Me.PanelCentral.Controls.Add(Me.txt_departamento)
        Me.PanelCentral.Controls.Add(Me.departamento)
        Me.PanelCentral.Controls.Add(Me.horas)
        Me.PanelCentral.Controls.Add(Me.txt_horas_trab)
        Me.PanelCentral.Location = New System.Drawing.Point(0, 160)
        Me.PanelCentral.Name = "PanelCentral"
        Me.PanelCentral.Size = New System.Drawing.Size(825, 355)
        Me.PanelCentral.TabIndex = 57
        '
        'PanelCima
        '
        Me.PanelCima.BackColor = System.Drawing.Color.DarkRed
        Me.PanelCima.Controls.Add(Me.calculosalarial)
        Me.PanelCima.Location = New System.Drawing.Point(0, 0)
        Me.PanelCima.Name = "PanelCima"
        Me.PanelCima.Size = New System.Drawing.Size(825, 136)
        Me.PanelCima.TabIndex = 58
        '
        'calculoSalarios_dr
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(824, 512)
        Me.ControlBox = False
        Me.Controls.Add(Me.PanelCentral)
        Me.Controls.Add(Me.PanelCima)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.MinimizeBox = False
        Me.Name = "calculoSalarios_dr"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "calculoSalarios_dr"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelCentral.ResumeLayout(False)
        Me.PanelCentral.PerformLayout()
        Me.PanelCima.ResumeLayout(False)
        Me.PanelCima.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btn_gravar As Guna.UI.WinForms.GunaButton
    Friend WithEvents btn_voltar As Guna.UI.WinForms.GunaButton
    Friend WithEvents calculosalarial As Guna.UI.WinForms.GunaLabel
    Friend WithEvents nome As Guna.UI.WinForms.GunaLabel
    Friend WithEvents nivel As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txt_nivel As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents departamento As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txt_departamento As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents horas As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txt_horas_trab As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents valor As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txt_valor_hora As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents total As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txt_total As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents txt_competencia As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents competencia As Guna.UI.WinForms.GunaLabel
    Friend WithEvents cmb_nome As Guna.UI.WinForms.GunaComboBox
    Friend WithEvents PanelCentral As Panel
    Friend WithEvents PanelCima As Panel
End Class
