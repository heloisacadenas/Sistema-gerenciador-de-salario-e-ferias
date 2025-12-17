<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class calculoFerias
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
        Me.calculodeferias = New Guna.UI.WinForms.GunaLabel()
        Me.nome = New Guna.UI.WinForms.GunaLabel()
        Me.dataadm = New Guna.UI.WinForms.GunaLabel()
        Me.periodoferias = New Guna.UI.WinForms.GunaLabel()
        Me.txt_periodo = New Guna.UI.WinForms.GunaTextBox()
        Me.status = New Guna.UI.WinForms.GunaLabel()
        Me.txt_status = New Guna.UI.WinForms.GunaTextBox()
        Me.cmb_nome = New Guna.UI.WinForms.GunaComboBox()
        Me.cmb_data_adms = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.btn_voltar = New Guna.UI.WinForms.GunaButton()
        Me.PanelCima = New System.Windows.Forms.Panel()
        Me.PanelCentral = New System.Windows.Forms.Panel()
        Me.cmb_data_fim = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.GunaLabel3 = New Guna.UI.WinForms.GunaLabel()
        Me.GunaLabel2 = New Guna.UI.WinForms.GunaLabel()
        Me.cmb_data_inicio = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.GunaLabel1 = New Guna.UI.WinForms.GunaLabel()
        Me.txt_dias = New Guna.UI.WinForms.GunaTextBox()
        Me.PanelCima.SuspendLayout()
        Me.PanelCentral.SuspendLayout()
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
        Me.btn_gravar.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.btn_gravar.ForeColor = System.Drawing.Color.White
        Me.btn_gravar.Image = Nothing
        Me.btn_gravar.ImageSize = New System.Drawing.Size(20, 20)
        Me.btn_gravar.Location = New System.Drawing.Point(301, 179)
        Me.btn_gravar.Margin = New System.Windows.Forms.Padding(2)
        Me.btn_gravar.Name = "btn_gravar"
        Me.btn_gravar.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btn_gravar.OnHoverBorderColor = System.Drawing.Color.Black
        Me.btn_gravar.OnHoverForeColor = System.Drawing.Color.White
        Me.btn_gravar.OnHoverImage = Nothing
        Me.btn_gravar.OnPressedColor = System.Drawing.Color.Black
        Me.btn_gravar.Radius = 15
        Me.btn_gravar.Size = New System.Drawing.Size(163, 37)
        Me.btn_gravar.TabIndex = 29
        Me.btn_gravar.Text = "Gravar"
        Me.btn_gravar.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'calculodeferias
        '
        Me.calculodeferias.AutoSize = True
        Me.calculodeferias.BackColor = System.Drawing.Color.DarkRed
        Me.calculodeferias.Font = New System.Drawing.Font("Microsoft Sans Serif", 23.0!)
        Me.calculodeferias.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.calculodeferias.Location = New System.Drawing.Point(317, 68)
        Me.calculodeferias.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.calculodeferias.Name = "calculodeferias"
        Me.calculodeferias.Size = New System.Drawing.Size(254, 35)
        Me.calculodeferias.TabIndex = 30
        Me.calculodeferias.Text = "Cálculo de Férias"
        '
        'nome
        '
        Me.nome.AutoSize = True
        Me.nome.BackColor = System.Drawing.Color.Transparent
        Me.nome.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.nome.ForeColor = System.Drawing.SystemColors.ControlText
        Me.nome.Location = New System.Drawing.Point(37, 14)
        Me.nome.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.nome.Name = "nome"
        Me.nome.Size = New System.Drawing.Size(50, 20)
        Me.nome.TabIndex = 32
        Me.nome.Text = "Nome"
        '
        'dataadm
        '
        Me.dataadm.AutoSize = True
        Me.dataadm.BackColor = System.Drawing.Color.Transparent
        Me.dataadm.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.dataadm.ForeColor = System.Drawing.SystemColors.ControlText
        Me.dataadm.Location = New System.Drawing.Point(298, 17)
        Me.dataadm.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.dataadm.Name = "dataadm"
        Me.dataadm.Size = New System.Drawing.Size(110, 20)
        Me.dataadm.TabIndex = 34
        Me.dataadm.Text = "Data Admissão"
        '
        'periodoferias
        '
        Me.periodoferias.AutoSize = True
        Me.periodoferias.BackColor = System.Drawing.Color.Transparent
        Me.periodoferias.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.periodoferias.ForeColor = System.Drawing.SystemColors.ControlText
        Me.periodoferias.Location = New System.Drawing.Point(459, 14)
        Me.periodoferias.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.periodoferias.Name = "periodoferias"
        Me.periodoferias.Size = New System.Drawing.Size(123, 20)
        Me.periodoferias.TabIndex = 36
        Me.periodoferias.Text = "Período de Férias"
        '
        'txt_periodo
        '
        Me.txt_periodo.BackColor = System.Drawing.Color.Transparent
        Me.txt_periodo.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_periodo.BorderColor = System.Drawing.Color.Silver
        Me.txt_periodo.BorderSize = 1
        Me.txt_periodo.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_periodo.FocusedBaseColor = System.Drawing.Color.White
        Me.txt_periodo.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_periodo.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_periodo.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_periodo.Location = New System.Drawing.Point(452, 36)
        Me.txt_periodo.Margin = New System.Windows.Forms.Padding(2)
        Me.txt_periodo.Name = "txt_periodo"
        Me.txt_periodo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_periodo.Radius = 12
        Me.txt_periodo.SelectedText = ""
        Me.txt_periodo.Size = New System.Drawing.Size(235, 34)
        Me.txt_periodo.TabIndex = 35
        '
        'status
        '
        Me.status.AutoSize = True
        Me.status.BackColor = System.Drawing.Color.Transparent
        Me.status.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.status.ForeColor = System.Drawing.SystemColors.ControlText
        Me.status.Location = New System.Drawing.Point(544, 86)
        Me.status.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.status.Name = "status"
        Me.status.Size = New System.Drawing.Size(49, 20)
        Me.status.TabIndex = 38
        Me.status.Text = "Status"
        '
        'txt_status
        '
        Me.txt_status.BackColor = System.Drawing.Color.Transparent
        Me.txt_status.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_status.BorderColor = System.Drawing.Color.Silver
        Me.txt_status.BorderSize = 1
        Me.txt_status.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_status.FocusedBaseColor = System.Drawing.Color.White
        Me.txt_status.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_status.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_status.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_status.Location = New System.Drawing.Point(536, 108)
        Me.txt_status.Margin = New System.Windows.Forms.Padding(2)
        Me.txt_status.Name = "txt_status"
        Me.txt_status.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_status.Radius = 12
        Me.txt_status.SelectedText = ""
        Me.txt_status.Size = New System.Drawing.Size(134, 34)
        Me.txt_status.TabIndex = 37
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
        Me.cmb_nome.Location = New System.Drawing.Point(37, 36)
        Me.cmb_nome.Margin = New System.Windows.Forms.Padding(2)
        Me.cmb_nome.Name = "cmb_nome"
        Me.cmb_nome.OnHoverItemBaseColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmb_nome.OnHoverItemForeColor = System.Drawing.Color.White
        Me.cmb_nome.Radius = 12
        Me.cmb_nome.Size = New System.Drawing.Size(227, 26)
        Me.cmb_nome.TabIndex = 50
        '
        'cmb_data_adms
        '
        Me.cmb_data_adms.BackColor = System.Drawing.Color.Transparent
        Me.cmb_data_adms.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.cmb_data_adms.BorderColor = System.Drawing.Color.Silver
        Me.cmb_data_adms.BorderSize = 1
        Me.cmb_data_adms.CustomFormat = Nothing
        Me.cmb_data_adms.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right
        Me.cmb_data_adms.FocusedColor = System.Drawing.Color.DarkRed
        Me.cmb_data_adms.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmb_data_adms.ForeColor = System.Drawing.Color.Black
        Me.cmb_data_adms.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.cmb_data_adms.Location = New System.Drawing.Point(301, 39)
        Me.cmb_data_adms.Margin = New System.Windows.Forms.Padding(2)
        Me.cmb_data_adms.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.cmb_data_adms.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.cmb_data_adms.Name = "cmb_data_adms"
        Me.cmb_data_adms.OnHoverBaseColor = System.Drawing.Color.White
        Me.cmb_data_adms.OnHoverBorderColor = System.Drawing.Color.DarkRed
        Me.cmb_data_adms.OnHoverForeColor = System.Drawing.Color.DarkRed
        Me.cmb_data_adms.OnPressedColor = System.Drawing.Color.Black
        Me.cmb_data_adms.Radius = 12
        Me.cmb_data_adms.Size = New System.Drawing.Size(123, 24)
        Me.cmb_data_adms.TabIndex = 51
        Me.cmb_data_adms.Text = "17/11/2025"
        Me.cmb_data_adms.Value = New Date(2025, 11, 17, 9, 8, 26, 817)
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
        Me.btn_voltar.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.btn_voltar.ForeColor = System.Drawing.Color.White
        Me.btn_voltar.Image = Nothing
        Me.btn_voltar.ImageSize = New System.Drawing.Size(20, 20)
        Me.btn_voltar.Location = New System.Drawing.Point(96, 179)
        Me.btn_voltar.Margin = New System.Windows.Forms.Padding(2)
        Me.btn_voltar.Name = "btn_voltar"
        Me.btn_voltar.OnHoverBaseColor = System.Drawing.Color.DarkRed
        Me.btn_voltar.OnHoverBorderColor = System.Drawing.Color.Black
        Me.btn_voltar.OnHoverForeColor = System.Drawing.Color.White
        Me.btn_voltar.OnHoverImage = Nothing
        Me.btn_voltar.OnPressedColor = System.Drawing.Color.Black
        Me.btn_voltar.Radius = 15
        Me.btn_voltar.Size = New System.Drawing.Size(85, 29)
        Me.btn_voltar.TabIndex = 52
        Me.btn_voltar.Text = "Voltar"
        Me.btn_voltar.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'PanelCima
        '
        Me.PanelCima.BackColor = System.Drawing.Color.DarkRed
        Me.PanelCima.Controls.Add(Me.calculodeferias)
        Me.PanelCima.Location = New System.Drawing.Point(0, -3)
        Me.PanelCima.Name = "PanelCima"
        Me.PanelCima.Size = New System.Drawing.Size(824, 157)
        Me.PanelCima.TabIndex = 53
        '
        'PanelCentral
        '
        Me.PanelCentral.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PanelCentral.Controls.Add(Me.cmb_data_fim)
        Me.PanelCentral.Controls.Add(Me.GunaLabel3)
        Me.PanelCentral.Controls.Add(Me.GunaLabel2)
        Me.PanelCentral.Controls.Add(Me.cmb_data_inicio)
        Me.PanelCentral.Controls.Add(Me.GunaLabel1)
        Me.PanelCentral.Controls.Add(Me.txt_dias)
        Me.PanelCentral.Controls.Add(Me.cmb_nome)
        Me.PanelCentral.Controls.Add(Me.btn_gravar)
        Me.PanelCentral.Controls.Add(Me.btn_voltar)
        Me.PanelCentral.Controls.Add(Me.nome)
        Me.PanelCentral.Controls.Add(Me.cmb_data_adms)
        Me.PanelCentral.Controls.Add(Me.dataadm)
        Me.PanelCentral.Controls.Add(Me.txt_periodo)
        Me.PanelCentral.Controls.Add(Me.status)
        Me.PanelCentral.Controls.Add(Me.periodoferias)
        Me.PanelCentral.Controls.Add(Me.txt_status)
        Me.PanelCentral.Location = New System.Drawing.Point(74, 205)
        Me.PanelCentral.Name = "PanelCentral"
        Me.PanelCentral.Size = New System.Drawing.Size(701, 251)
        Me.PanelCentral.TabIndex = 54
        '
        'cmb_data_fim
        '
        Me.cmb_data_fim.BackColor = System.Drawing.Color.Transparent
        Me.cmb_data_fim.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.cmb_data_fim.BorderColor = System.Drawing.Color.Silver
        Me.cmb_data_fim.BorderSize = 1
        Me.cmb_data_fim.CustomFormat = Nothing
        Me.cmb_data_fim.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right
        Me.cmb_data_fim.FocusedColor = System.Drawing.Color.DarkRed
        Me.cmb_data_fim.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmb_data_fim.ForeColor = System.Drawing.Color.Black
        Me.cmb_data_fim.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.cmb_data_fim.Location = New System.Drawing.Point(197, 108)
        Me.cmb_data_fim.Margin = New System.Windows.Forms.Padding(2)
        Me.cmb_data_fim.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.cmb_data_fim.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.cmb_data_fim.Name = "cmb_data_fim"
        Me.cmb_data_fim.OnHoverBaseColor = System.Drawing.Color.White
        Me.cmb_data_fim.OnHoverBorderColor = System.Drawing.Color.DarkRed
        Me.cmb_data_fim.OnHoverForeColor = System.Drawing.Color.DarkRed
        Me.cmb_data_fim.OnPressedColor = System.Drawing.Color.Black
        Me.cmb_data_fim.Radius = 12
        Me.cmb_data_fim.Size = New System.Drawing.Size(123, 24)
        Me.cmb_data_fim.TabIndex = 58
        Me.cmb_data_fim.Text = "17/11/2025"
        Me.cmb_data_fim.Value = New Date(2025, 11, 17, 9, 8, 26, 817)
        '
        'GunaLabel3
        '
        Me.GunaLabel3.AutoSize = True
        Me.GunaLabel3.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel3.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.GunaLabel3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.GunaLabel3.Location = New System.Drawing.Point(193, 86)
        Me.GunaLabel3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.GunaLabel3.Name = "GunaLabel3"
        Me.GunaLabel3.Size = New System.Drawing.Size(100, 20)
        Me.GunaLabel3.TabIndex = 57
        Me.GunaLabel3.Text = "Fim das férias"
        '
        'GunaLabel2
        '
        Me.GunaLabel2.AutoSize = True
        Me.GunaLabel2.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel2.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.GunaLabel2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.GunaLabel2.Location = New System.Drawing.Point(27, 86)
        Me.GunaLabel2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.GunaLabel2.Name = "GunaLabel2"
        Me.GunaLabel2.Size = New System.Drawing.Size(112, 20)
        Me.GunaLabel2.TabIndex = 56
        Me.GunaLabel2.Text = "Início das férias"
        '
        'cmb_data_inicio
        '
        Me.cmb_data_inicio.BackColor = System.Drawing.Color.Transparent
        Me.cmb_data_inicio.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.cmb_data_inicio.BorderColor = System.Drawing.Color.Silver
        Me.cmb_data_inicio.BorderSize = 1
        Me.cmb_data_inicio.CustomFormat = Nothing
        Me.cmb_data_inicio.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right
        Me.cmb_data_inicio.FocusedColor = System.Drawing.Color.DarkRed
        Me.cmb_data_inicio.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmb_data_inicio.ForeColor = System.Drawing.Color.Black
        Me.cmb_data_inicio.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.cmb_data_inicio.Location = New System.Drawing.Point(27, 108)
        Me.cmb_data_inicio.Margin = New System.Windows.Forms.Padding(2)
        Me.cmb_data_inicio.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.cmb_data_inicio.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.cmb_data_inicio.Name = "cmb_data_inicio"
        Me.cmb_data_inicio.OnHoverBaseColor = System.Drawing.Color.White
        Me.cmb_data_inicio.OnHoverBorderColor = System.Drawing.Color.DarkRed
        Me.cmb_data_inicio.OnHoverForeColor = System.Drawing.Color.DarkRed
        Me.cmb_data_inicio.OnPressedColor = System.Drawing.Color.Black
        Me.cmb_data_inicio.Radius = 12
        Me.cmb_data_inicio.Size = New System.Drawing.Size(123, 24)
        Me.cmb_data_inicio.TabIndex = 55
        Me.cmb_data_inicio.Text = "17/11/2025"
        Me.cmb_data_inicio.Value = New Date(2025, 11, 17, 9, 8, 26, 817)
        '
        'GunaLabel1
        '
        Me.GunaLabel1.AutoSize = True
        Me.GunaLabel1.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel1.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.GunaLabel1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.GunaLabel1.Location = New System.Drawing.Point(350, 86)
        Me.GunaLabel1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.GunaLabel1.Name = "GunaLabel1"
        Me.GunaLabel1.Size = New System.Drawing.Size(112, 20)
        Me.GunaLabel1.TabIndex = 54
        Me.GunaLabel1.Text = "Dias calculados"
        '
        'txt_dias
        '
        Me.txt_dias.BackColor = System.Drawing.Color.Transparent
        Me.txt_dias.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_dias.BorderColor = System.Drawing.Color.Silver
        Me.txt_dias.BorderSize = 1
        Me.txt_dias.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_dias.FocusedBaseColor = System.Drawing.Color.White
        Me.txt_dias.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_dias.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_dias.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_dias.Location = New System.Drawing.Point(354, 108)
        Me.txt_dias.Margin = New System.Windows.Forms.Padding(2)
        Me.txt_dias.Name = "txt_dias"
        Me.txt_dias.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_dias.Radius = 12
        Me.txt_dias.SelectedText = ""
        Me.txt_dias.Size = New System.Drawing.Size(148, 34)
        Me.txt_dias.TabIndex = 53
        '
        'calculoFerias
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
        Me.Name = "calculoFerias"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "calculoFerias"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelCima.ResumeLayout(False)
        Me.PanelCima.PerformLayout()
        Me.PanelCentral.ResumeLayout(False)
        Me.PanelCentral.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btn_gravar As Guna.UI.WinForms.GunaButton
    Friend WithEvents calculodeferias As Guna.UI.WinForms.GunaLabel
    Friend WithEvents nome As Guna.UI.WinForms.GunaLabel
    Friend WithEvents dataadm As Guna.UI.WinForms.GunaLabel
    Friend WithEvents periodoferias As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txt_periodo As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents status As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txt_status As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents cmb_nome As Guna.UI.WinForms.GunaComboBox
    Friend WithEvents cmb_data_adms As Guna.UI.WinForms.GunaDateTimePicker
    Friend WithEvents btn_voltar As Guna.UI.WinForms.GunaButton
    Friend WithEvents PanelCima As Panel
    Friend WithEvents PanelCentral As Panel
    Friend WithEvents txt_dias As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents GunaLabel1 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents cmb_data_inicio As Guna.UI.WinForms.GunaDateTimePicker
    Friend WithEvents GunaLabel2 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents GunaLabel3 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents cmb_data_fim As Guna.UI.WinForms.GunaDateTimePicker
End Class
