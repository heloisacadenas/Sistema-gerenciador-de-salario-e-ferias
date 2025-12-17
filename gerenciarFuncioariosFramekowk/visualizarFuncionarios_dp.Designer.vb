<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class visualizarFuncionarios_dp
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(visualizarFuncionarios_dp))
        Me.dgv_funcionarios = New ns1.BunifuCustomDataGrid()
        Me.número = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nome = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.email = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.rg = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CPF = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CEP = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dataNascimento = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dataAdmissao = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nivelProf = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.departamento = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.excluir = New System.Windows.Forms.DataGridViewImageColumn()
        Me.visualizar = New Guna.UI.WinForms.GunaLabel()
        Me.PanelCima = New System.Windows.Forms.Panel()
        Me.btn_voltar = New System.Windows.Forms.PictureBox()
        Me.txt_filtronome = New Guna.UI.WinForms.GunaTextBox()
        Me.usuario = New Guna.UI.WinForms.GunaLabel()
        Me.btn_buscarNome = New System.Windows.Forms.Button()
        Me.txt_filtrodata = New Guna.UI.WinForms.GunaTextBox()
        Me.btn_buscarData = New System.Windows.Forms.Button()
        Me.GunaLabel1 = New Guna.UI.WinForms.GunaLabel()
        Me.GunaLabel2 = New Guna.UI.WinForms.GunaLabel()
        Me.btn_buscarNivel = New System.Windows.Forms.Button()
        Me.txt_filtronivel = New Guna.UI.WinForms.GunaTextBox()
        Me.GunaLabel3 = New Guna.UI.WinForms.GunaLabel()
        Me.btn_buscarDepartamento = New System.Windows.Forms.Button()
        Me.txt_filtrodepartamento = New Guna.UI.WinForms.GunaTextBox()
        CType(Me.dgv_funcionarios, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelCima.SuspendLayout()
        CType(Me.btn_voltar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgv_funcionarios
        '
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.dgv_funcionarios.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgv_funcionarios.BackgroundColor = System.Drawing.Color.Gainsboro
        Me.dgv_funcionarios.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgv_funcionarios.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgv_funcionarios.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgv_funcionarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_funcionarios.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.número, Me.nome, Me.email, Me.rg, Me.CPF, Me.CEP, Me.dataNascimento, Me.dataAdmissao, Me.nivelProf, Me.departamento, Me.excluir})
        Me.dgv_funcionarios.DoubleBuffered = True
        Me.dgv_funcionarios.EnableHeadersVisualStyles = False
        Me.dgv_funcionarios.HeaderBgColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.dgv_funcionarios.HeaderForeColor = System.Drawing.Color.White
        Me.dgv_funcionarios.Location = New System.Drawing.Point(-191, 152)
        Me.dgv_funcionarios.Margin = New System.Windows.Forms.Padding(2)
        Me.dgv_funcionarios.Name = "dgv_funcionarios"
        Me.dgv_funcionarios.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgv_funcionarios.RowHeadersWidth = 62
        Me.dgv_funcionarios.RowTemplate.Height = 28
        Me.dgv_funcionarios.Size = New System.Drawing.Size(1653, 354)
        Me.dgv_funcionarios.TabIndex = 20
        '
        'número
        '
        Me.número.HeaderText = "N°"
        Me.número.MinimumWidth = 8
        Me.número.Name = "número"
        Me.número.ToolTipText = "N°"
        Me.número.Width = 150
        '
        'nome
        '
        Me.nome.HeaderText = "Nome "
        Me.nome.MinimumWidth = 8
        Me.nome.Name = "nome"
        Me.nome.Width = 150
        '
        'email
        '
        Me.email.HeaderText = "E-mail"
        Me.email.MinimumWidth = 8
        Me.email.Name = "email"
        Me.email.Width = 150
        '
        'rg
        '
        Me.rg.HeaderText = "RG"
        Me.rg.MinimumWidth = 8
        Me.rg.Name = "rg"
        Me.rg.Width = 150
        '
        'CPF
        '
        Me.CPF.HeaderText = "CPF"
        Me.CPF.MinimumWidth = 8
        Me.CPF.Name = "CPF"
        Me.CPF.Width = 150
        '
        'CEP
        '
        Me.CEP.HeaderText = "CEP"
        Me.CEP.MinimumWidth = 8
        Me.CEP.Name = "CEP"
        Me.CEP.Width = 150
        '
        'dataNascimento
        '
        Me.dataNascimento.HeaderText = "Data Nascimento"
        Me.dataNascimento.MinimumWidth = 8
        Me.dataNascimento.Name = "dataNascimento"
        Me.dataNascimento.Width = 150
        '
        'dataAdmissao
        '
        Me.dataAdmissao.HeaderText = "Data Admissão"
        Me.dataAdmissao.MinimumWidth = 8
        Me.dataAdmissao.Name = "dataAdmissao"
        Me.dataAdmissao.Width = 150
        '
        'nivelProf
        '
        Me.nivelProf.HeaderText = "Nível Profissional"
        Me.nivelProf.MinimumWidth = 8
        Me.nivelProf.Name = "nivelProf"
        Me.nivelProf.Width = 150
        '
        'departamento
        '
        Me.departamento.HeaderText = "Departamento"
        Me.departamento.MinimumWidth = 8
        Me.departamento.Name = "departamento"
        Me.departamento.Width = 150
        '
        'excluir
        '
        Me.excluir.HeaderText = ""
        Me.excluir.Image = CType(resources.GetObject("excluir.Image"), System.Drawing.Image)
        Me.excluir.Name = "excluir"
        '
        'visualizar
        '
        Me.visualizar.AutoSize = True
        Me.visualizar.BackColor = System.Drawing.Color.Transparent
        Me.visualizar.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!)
        Me.visualizar.ForeColor = System.Drawing.Color.White
        Me.visualizar.Location = New System.Drawing.Point(472, 61)
        Me.visualizar.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.visualizar.Name = "visualizar"
        Me.visualizar.Size = New System.Drawing.Size(351, 37)
        Me.visualizar.TabIndex = 22
        Me.visualizar.Text = "Visualizar Funcionários"
        '
        'PanelCima
        '
        Me.PanelCima.BackColor = System.Drawing.Color.DarkRed
        Me.PanelCima.Controls.Add(Me.btn_voltar)
        Me.PanelCima.Controls.Add(Me.visualizar)
        Me.PanelCima.Location = New System.Drawing.Point(27, 1)
        Me.PanelCima.Name = "PanelCima"
        Me.PanelCima.Size = New System.Drawing.Size(1401, 169)
        Me.PanelCima.TabIndex = 23
        '
        'btn_voltar
        '
        Me.btn_voltar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_voltar.Image = CType(resources.GetObject("btn_voltar.Image"), System.Drawing.Image)
        Me.btn_voltar.Location = New System.Drawing.Point(52, 51)
        Me.btn_voltar.Name = "btn_voltar"
        Me.btn_voltar.Size = New System.Drawing.Size(58, 50)
        Me.btn_voltar.TabIndex = 23
        Me.btn_voltar.TabStop = False
        '
        'txt_filtronome
        '
        Me.txt_filtronome.BackColor = System.Drawing.Color.Transparent
        Me.txt_filtronome.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_filtronome.BorderColor = System.Drawing.Color.Black
        Me.txt_filtronome.BorderSize = 1
        Me.txt_filtronome.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_filtronome.FocusedBaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_filtronome.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_filtronome.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_filtronome.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_filtronome.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_filtronome.Location = New System.Drawing.Point(36, 582)
        Me.txt_filtronome.Margin = New System.Windows.Forms.Padding(2)
        Me.txt_filtronome.Name = "txt_filtronome"
        Me.txt_filtronome.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_filtronome.Radius = 12
        Me.txt_filtronome.SelectedText = ""
        Me.txt_filtronome.Size = New System.Drawing.Size(201, 26)
        Me.txt_filtronome.TabIndex = 30
        '
        'usuario
        '
        Me.usuario.AutoSize = True
        Me.usuario.BackColor = System.Drawing.Color.Gainsboro
        Me.usuario.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.usuario.ForeColor = System.Drawing.SystemColors.ControlText
        Me.usuario.Location = New System.Drawing.Point(32, 551)
        Me.usuario.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.usuario.Name = "usuario"
        Me.usuario.Size = New System.Drawing.Size(46, 19)
        Me.usuario.TabIndex = 31
        Me.usuario.Text = "Nome"
        '
        'btn_buscarNome
        '
        Me.btn_buscarNome.BackColor = System.Drawing.Color.Gainsboro
        Me.btn_buscarNome.FlatAppearance.BorderSize = 0
        Me.btn_buscarNome.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke
        Me.btn_buscarNome.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_buscarNome.Image = CType(resources.GetObject("btn_buscarNome.Image"), System.Drawing.Image)
        Me.btn_buscarNome.Location = New System.Drawing.Point(243, 573)
        Me.btn_buscarNome.Name = "btn_buscarNome"
        Me.btn_buscarNome.Size = New System.Drawing.Size(36, 35)
        Me.btn_buscarNome.TabIndex = 32
        Me.btn_buscarNome.UseVisualStyleBackColor = False
        '
        'txt_filtrodata
        '
        Me.txt_filtrodata.BackColor = System.Drawing.Color.Transparent
        Me.txt_filtrodata.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_filtrodata.BorderColor = System.Drawing.Color.Black
        Me.txt_filtrodata.BorderSize = 1
        Me.txt_filtrodata.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_filtrodata.FocusedBaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_filtrodata.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_filtrodata.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_filtrodata.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_filtrodata.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_filtrodata.Location = New System.Drawing.Point(352, 582)
        Me.txt_filtrodata.Margin = New System.Windows.Forms.Padding(2)
        Me.txt_filtrodata.Name = "txt_filtrodata"
        Me.txt_filtrodata.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_filtrodata.Radius = 12
        Me.txt_filtrodata.SelectedText = ""
        Me.txt_filtrodata.Size = New System.Drawing.Size(201, 26)
        Me.txt_filtrodata.TabIndex = 33
        '
        'btn_buscarData
        '
        Me.btn_buscarData.BackColor = System.Drawing.Color.Gainsboro
        Me.btn_buscarData.FlatAppearance.BorderSize = 0
        Me.btn_buscarData.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke
        Me.btn_buscarData.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_buscarData.Image = CType(resources.GetObject("btn_buscarData.Image"), System.Drawing.Image)
        Me.btn_buscarData.Location = New System.Drawing.Point(568, 573)
        Me.btn_buscarData.Name = "btn_buscarData"
        Me.btn_buscarData.Size = New System.Drawing.Size(36, 35)
        Me.btn_buscarData.TabIndex = 34
        Me.btn_buscarData.UseVisualStyleBackColor = False
        '
        'GunaLabel1
        '
        Me.GunaLabel1.AutoSize = True
        Me.GunaLabel1.BackColor = System.Drawing.Color.Gainsboro
        Me.GunaLabel1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.GunaLabel1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.GunaLabel1.Location = New System.Drawing.Point(359, 551)
        Me.GunaLabel1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.GunaLabel1.Name = "GunaLabel1"
        Me.GunaLabel1.Size = New System.Drawing.Size(120, 19)
        Me.GunaLabel1.TabIndex = 35
        Me.GunaLabel1.Text = "Data de Admissão"
        '
        'GunaLabel2
        '
        Me.GunaLabel2.AutoSize = True
        Me.GunaLabel2.BackColor = System.Drawing.Color.Gainsboro
        Me.GunaLabel2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.GunaLabel2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.GunaLabel2.Location = New System.Drawing.Point(686, 551)
        Me.GunaLabel2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.GunaLabel2.Name = "GunaLabel2"
        Me.GunaLabel2.Size = New System.Drawing.Size(112, 19)
        Me.GunaLabel2.TabIndex = 38
        Me.GunaLabel2.Text = "Nível Profissional"
        '
        'btn_buscarNivel
        '
        Me.btn_buscarNivel.BackColor = System.Drawing.Color.Gainsboro
        Me.btn_buscarNivel.FlatAppearance.BorderSize = 0
        Me.btn_buscarNivel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke
        Me.btn_buscarNivel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_buscarNivel.Image = CType(resources.GetObject("btn_buscarNivel.Image"), System.Drawing.Image)
        Me.btn_buscarNivel.Location = New System.Drawing.Point(895, 573)
        Me.btn_buscarNivel.Name = "btn_buscarNivel"
        Me.btn_buscarNivel.Size = New System.Drawing.Size(36, 35)
        Me.btn_buscarNivel.TabIndex = 37
        Me.btn_buscarNivel.UseVisualStyleBackColor = False
        '
        'txt_filtronivel
        '
        Me.txt_filtronivel.BackColor = System.Drawing.Color.Transparent
        Me.txt_filtronivel.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_filtronivel.BorderColor = System.Drawing.Color.Black
        Me.txt_filtronivel.BorderSize = 1
        Me.txt_filtronivel.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_filtronivel.FocusedBaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_filtronivel.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_filtronivel.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_filtronivel.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_filtronivel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_filtronivel.Location = New System.Drawing.Point(679, 582)
        Me.txt_filtronivel.Margin = New System.Windows.Forms.Padding(2)
        Me.txt_filtronivel.Name = "txt_filtronivel"
        Me.txt_filtronivel.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_filtronivel.Radius = 12
        Me.txt_filtronivel.SelectedText = ""
        Me.txt_filtronivel.Size = New System.Drawing.Size(201, 26)
        Me.txt_filtronivel.TabIndex = 36
        '
        'GunaLabel3
        '
        Me.GunaLabel3.AutoSize = True
        Me.GunaLabel3.BackColor = System.Drawing.Color.Gainsboro
        Me.GunaLabel3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.GunaLabel3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.GunaLabel3.Location = New System.Drawing.Point(1000, 551)
        Me.GunaLabel3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.GunaLabel3.Name = "GunaLabel3"
        Me.GunaLabel3.Size = New System.Drawing.Size(98, 19)
        Me.GunaLabel3.TabIndex = 41
        Me.GunaLabel3.Text = "Departamento"
        '
        'btn_buscarDepartamento
        '
        Me.btn_buscarDepartamento.BackColor = System.Drawing.Color.Gainsboro
        Me.btn_buscarDepartamento.FlatAppearance.BorderSize = 0
        Me.btn_buscarDepartamento.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke
        Me.btn_buscarDepartamento.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_buscarDepartamento.Image = CType(resources.GetObject("btn_buscarDepartamento.Image"), System.Drawing.Image)
        Me.btn_buscarDepartamento.Location = New System.Drawing.Point(1209, 573)
        Me.btn_buscarDepartamento.Name = "btn_buscarDepartamento"
        Me.btn_buscarDepartamento.Size = New System.Drawing.Size(36, 35)
        Me.btn_buscarDepartamento.TabIndex = 40
        Me.btn_buscarDepartamento.UseVisualStyleBackColor = False
        '
        'txt_filtrodepartamento
        '
        Me.txt_filtrodepartamento.BackColor = System.Drawing.Color.Transparent
        Me.txt_filtrodepartamento.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_filtrodepartamento.BorderColor = System.Drawing.Color.Black
        Me.txt_filtrodepartamento.BorderSize = 1
        Me.txt_filtrodepartamento.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_filtrodepartamento.FocusedBaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_filtrodepartamento.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_filtrodepartamento.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_filtrodepartamento.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_filtrodepartamento.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_filtrodepartamento.Location = New System.Drawing.Point(993, 582)
        Me.txt_filtrodepartamento.Margin = New System.Windows.Forms.Padding(2)
        Me.txt_filtrodepartamento.Name = "txt_filtrodepartamento"
        Me.txt_filtrodepartamento.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_filtrodepartamento.Radius = 12
        Me.txt_filtrodepartamento.SelectedText = ""
        Me.txt_filtrodepartamento.Size = New System.Drawing.Size(201, 26)
        Me.txt_filtrodepartamento.TabIndex = 39
        '
        'visualizarFuncionarios_dp
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(1498, 717)
        Me.ControlBox = False
        Me.Controls.Add(Me.GunaLabel3)
        Me.Controls.Add(Me.btn_buscarDepartamento)
        Me.Controls.Add(Me.txt_filtrodepartamento)
        Me.Controls.Add(Me.GunaLabel2)
        Me.Controls.Add(Me.btn_buscarNivel)
        Me.Controls.Add(Me.txt_filtronivel)
        Me.Controls.Add(Me.GunaLabel1)
        Me.Controls.Add(Me.btn_buscarData)
        Me.Controls.Add(Me.txt_filtrodata)
        Me.Controls.Add(Me.btn_buscarNome)
        Me.Controls.Add(Me.usuario)
        Me.Controls.Add(Me.txt_filtronome)
        Me.Controls.Add(Me.dgv_funcionarios)
        Me.Controls.Add(Me.PanelCima)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.MinimizeBox = False
        Me.Name = "visualizarFuncionarios_dp"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "visualizarFuncionarios_dp"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.dgv_funcionarios, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelCima.ResumeLayout(False)
        Me.PanelCima.PerformLayout()
        CType(Me.btn_voltar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgv_funcionarios As ns1.BunifuCustomDataGrid
    Friend WithEvents visualizar As Guna.UI.WinForms.GunaLabel
    Friend WithEvents PanelCima As Panel
    Friend WithEvents btn_voltar As PictureBox
    Friend WithEvents número As DataGridViewTextBoxColumn
    Friend WithEvents nome As DataGridViewTextBoxColumn
    Friend WithEvents email As DataGridViewTextBoxColumn
    Friend WithEvents rg As DataGridViewTextBoxColumn
    Friend WithEvents CPF As DataGridViewTextBoxColumn
    Friend WithEvents CEP As DataGridViewTextBoxColumn
    Friend WithEvents dataNascimento As DataGridViewTextBoxColumn
    Friend WithEvents dataAdmissao As DataGridViewTextBoxColumn
    Friend WithEvents nivelProf As DataGridViewTextBoxColumn
    Friend WithEvents departamento As DataGridViewTextBoxColumn
    Friend WithEvents excluir As DataGridViewImageColumn
    Friend WithEvents txt_filtronome As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents usuario As Guna.UI.WinForms.GunaLabel
    Friend WithEvents btn_buscarNome As Button
    Friend WithEvents txt_filtrodata As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents btn_buscarData As Button
    Friend WithEvents GunaLabel1 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents GunaLabel2 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents btn_buscarNivel As Button
    Friend WithEvents txt_filtronivel As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents GunaLabel3 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents btn_buscarDepartamento As Button
    Friend WithEvents txt_filtrodepartamento As Guna.UI.WinForms.GunaTextBox
End Class
