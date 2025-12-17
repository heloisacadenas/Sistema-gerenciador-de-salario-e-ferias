<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class visualizarSalario_dr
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(visualizarSalario_dr))
        Me.visualizarsalarios = New Guna.UI.WinForms.GunaLabel()
        Me.dgv_salarios = New ns1.BunifuCustomDataGrid()
        Me.id_funcionario = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Nome = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.competencia = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.horasTrab = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.valorHora = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.salarioFinal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Status = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PanelCima = New System.Windows.Forms.Panel()
        Me.btn_voltar = New System.Windows.Forms.PictureBox()
        Me.PanelDireito = New System.Windows.Forms.Panel()
        Me.usuario = New Guna.UI.WinForms.GunaLabel()
        Me.GunaLabel1 = New Guna.UI.WinForms.GunaLabel()
        Me.txt_buscar = New Guna.UI.WinForms.GunaTextBox()
        Me.txt_buscar2 = New Guna.UI.WinForms.GunaTextBox()
        Me.btn_buscar = New System.Windows.Forms.Button()
        Me.btn_buscar2 = New System.Windows.Forms.Button()
        CType(Me.dgv_salarios, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelCima.SuspendLayout()
        CType(Me.btn_voltar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'visualizarsalarios
        '
        Me.visualizarsalarios.AutoSize = True
        Me.visualizarsalarios.BackColor = System.Drawing.Color.Transparent
        Me.visualizarsalarios.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!)
        Me.visualizarsalarios.ForeColor = System.Drawing.Color.White
        Me.visualizarsalarios.Location = New System.Drawing.Point(432, 68)
        Me.visualizarsalarios.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.visualizarsalarios.Name = "visualizarsalarios"
        Me.visualizarsalarios.Size = New System.Drawing.Size(282, 37)
        Me.visualizarsalarios.TabIndex = 24
        Me.visualizarsalarios.Text = "Visualizar Salários"
        '
        'dgv_salarios
        '
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.dgv_salarios.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle3
        Me.dgv_salarios.BackgroundColor = System.Drawing.Color.Gainsboro
        Me.dgv_salarios.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgv_salarios.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgv_salarios.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.dgv_salarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_salarios.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.id_funcionario, Me.Nome, Me.competencia, Me.horasTrab, Me.valorHora, Me.salarioFinal, Me.Status})
        Me.dgv_salarios.DoubleBuffered = True
        Me.dgv_salarios.EnableHeadersVisualStyles = False
        Me.dgv_salarios.HeaderBgColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.dgv_salarios.HeaderForeColor = System.Drawing.Color.White
        Me.dgv_salarios.Location = New System.Drawing.Point(0, 159)
        Me.dgv_salarios.Margin = New System.Windows.Forms.Padding(2)
        Me.dgv_salarios.Name = "dgv_salarios"
        Me.dgv_salarios.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgv_salarios.RowHeadersWidth = 62
        Me.dgv_salarios.RowTemplate.Height = 28
        Me.dgv_salarios.Size = New System.Drawing.Size(1254, 359)
        Me.dgv_salarios.TabIndex = 23
        '
        'id_funcionario
        '
        Me.id_funcionario.HeaderText = "id_funcionario"
        Me.id_funcionario.Name = "id_funcionario"
        Me.id_funcionario.Visible = False
        '
        'Nome
        '
        Me.Nome.HeaderText = "Nome"
        Me.Nome.MinimumWidth = 8
        Me.Nome.Name = "Nome"
        Me.Nome.Width = 150
        '
        'competencia
        '
        Me.competencia.HeaderText = "Mês/ano"
        Me.competencia.MinimumWidth = 8
        Me.competencia.Name = "competencia"
        Me.competencia.Width = 150
        '
        'horasTrab
        '
        Me.horasTrab.HeaderText = "Horas Trabalhadas"
        Me.horasTrab.MinimumWidth = 8
        Me.horasTrab.Name = "horasTrab"
        Me.horasTrab.Width = 150
        '
        'valorHora
        '
        Me.valorHora.HeaderText = "Valor Hora"
        Me.valorHora.MinimumWidth = 8
        Me.valorHora.Name = "valorHora"
        Me.valorHora.Width = 150
        '
        'salarioFinal
        '
        Me.salarioFinal.HeaderText = "Salário Final"
        Me.salarioFinal.MinimumWidth = 8
        Me.salarioFinal.Name = "salarioFinal"
        Me.salarioFinal.Width = 150
        '
        'Status
        '
        Me.Status.HeaderText = "Status"
        Me.Status.Name = "Status"
        '
        'PanelCima
        '
        Me.PanelCima.BackColor = System.Drawing.Color.DarkRed
        Me.PanelCima.Controls.Add(Me.btn_voltar)
        Me.PanelCima.Controls.Add(Me.visualizarsalarios)
        Me.PanelCima.Location = New System.Drawing.Point(0, -1)
        Me.PanelCima.Name = "PanelCima"
        Me.PanelCima.Size = New System.Drawing.Size(1262, 155)
        Me.PanelCima.TabIndex = 25
        '
        'btn_voltar
        '
        Me.btn_voltar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_voltar.Image = CType(resources.GetObject("btn_voltar.Image"), System.Drawing.Image)
        Me.btn_voltar.Location = New System.Drawing.Point(244, 55)
        Me.btn_voltar.Name = "btn_voltar"
        Me.btn_voltar.Size = New System.Drawing.Size(58, 50)
        Me.btn_voltar.TabIndex = 25
        Me.btn_voltar.TabStop = False
        '
        'PanelDireito
        '
        Me.PanelDireito.BackColor = System.Drawing.Color.DarkRed
        Me.PanelDireito.Location = New System.Drawing.Point(1260, 2)
        Me.PanelDireito.Name = "PanelDireito"
        Me.PanelDireito.Size = New System.Drawing.Size(208, 512)
        Me.PanelDireito.TabIndex = 26
        '
        'usuario
        '
        Me.usuario.AutoSize = True
        Me.usuario.BackColor = System.Drawing.Color.DarkRed
        Me.usuario.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.usuario.ForeColor = System.Drawing.Color.White
        Me.usuario.Location = New System.Drawing.Point(975, 173)
        Me.usuario.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.usuario.Name = "usuario"
        Me.usuario.Size = New System.Drawing.Size(154, 19)
        Me.usuario.TabIndex = 27
        Me.usuario.Text = "Competência (mês/ano)"
        '
        'GunaLabel1
        '
        Me.GunaLabel1.AutoSize = True
        Me.GunaLabel1.BackColor = System.Drawing.Color.DarkRed
        Me.GunaLabel1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.GunaLabel1.ForeColor = System.Drawing.Color.White
        Me.GunaLabel1.Location = New System.Drawing.Point(975, 252)
        Me.GunaLabel1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.GunaLabel1.Name = "GunaLabel1"
        Me.GunaLabel1.Size = New System.Drawing.Size(121, 19)
        Me.GunaLabel1.TabIndex = 28
        Me.GunaLabel1.Text = "Nome Funcionário"
        '
        'txt_buscar
        '
        Me.txt_buscar.BackColor = System.Drawing.Color.Transparent
        Me.txt_buscar.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_buscar.BorderColor = System.Drawing.Color.Black
        Me.txt_buscar.BorderSize = 1
        Me.txt_buscar.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_buscar.FocusedBaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_buscar.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_buscar.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_buscar.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_buscar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_buscar.Location = New System.Drawing.Point(979, 203)
        Me.txt_buscar.Margin = New System.Windows.Forms.Padding(2)
        Me.txt_buscar.Name = "txt_buscar"
        Me.txt_buscar.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_buscar.Radius = 12
        Me.txt_buscar.SelectedText = ""
        Me.txt_buscar.Size = New System.Drawing.Size(201, 34)
        Me.txt_buscar.TabIndex = 29
        '
        'txt_buscar2
        '
        Me.txt_buscar2.BackColor = System.Drawing.Color.Transparent
        Me.txt_buscar2.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_buscar2.BorderColor = System.Drawing.Color.Black
        Me.txt_buscar2.BorderSize = 1
        Me.txt_buscar2.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_buscar2.FocusedBaseColor = System.Drawing.Color.Gainsboro
        Me.txt_buscar2.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_buscar2.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_buscar2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_buscar2.Location = New System.Drawing.Point(979, 286)
        Me.txt_buscar2.Margin = New System.Windows.Forms.Padding(2)
        Me.txt_buscar2.Name = "txt_buscar2"
        Me.txt_buscar2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_buscar2.Radius = 12
        Me.txt_buscar2.SelectedText = ""
        Me.txt_buscar2.Size = New System.Drawing.Size(201, 34)
        Me.txt_buscar2.TabIndex = 30
        '
        'btn_buscar
        '
        Me.btn_buscar.BackColor = System.Drawing.Color.Gainsboro
        Me.btn_buscar.FlatAppearance.BorderSize = 0
        Me.btn_buscar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke
        Me.btn_buscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_buscar.Image = CType(resources.GetObject("btn_buscar.Image"), System.Drawing.Image)
        Me.btn_buscar.Location = New System.Drawing.Point(1194, 194)
        Me.btn_buscar.Name = "btn_buscar"
        Me.btn_buscar.Size = New System.Drawing.Size(36, 35)
        Me.btn_buscar.TabIndex = 31
        Me.btn_buscar.UseVisualStyleBackColor = False
        '
        'btn_buscar2
        '
        Me.btn_buscar2.BackColor = System.Drawing.Color.Gainsboro
        Me.btn_buscar2.FlatAppearance.BorderSize = 0
        Me.btn_buscar2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.WhiteSmoke
        Me.btn_buscar2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_buscar2.Image = CType(resources.GetObject("btn_buscar2.Image"), System.Drawing.Image)
        Me.btn_buscar2.Location = New System.Drawing.Point(1194, 277)
        Me.btn_buscar2.Name = "btn_buscar2"
        Me.btn_buscar2.Size = New System.Drawing.Size(36, 35)
        Me.btn_buscar2.TabIndex = 32
        Me.btn_buscar2.UseVisualStyleBackColor = False
        '
        'visualizarSalario_dr
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1080, 512)
        Me.ControlBox = False
        Me.Controls.Add(Me.btn_buscar2)
        Me.Controls.Add(Me.btn_buscar)
        Me.Controls.Add(Me.txt_buscar2)
        Me.Controls.Add(Me.txt_buscar)
        Me.Controls.Add(Me.GunaLabel1)
        Me.Controls.Add(Me.usuario)
        Me.Controls.Add(Me.PanelDireito)
        Me.Controls.Add(Me.PanelCima)
        Me.Controls.Add(Me.dgv_salarios)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.MinimizeBox = False
        Me.Name = "visualizarSalario_dr"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "visualizarSalario_dr"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.dgv_salarios, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelCima.ResumeLayout(False)
        Me.PanelCima.PerformLayout()
        CType(Me.btn_voltar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents visualizarsalarios As Guna.UI.WinForms.GunaLabel
    Friend WithEvents dgv_salarios As ns1.BunifuCustomDataGrid
    Friend WithEvents PanelCima As Panel
    Friend WithEvents btn_voltar As PictureBox
    Friend WithEvents PanelDireito As Panel
    Friend WithEvents usuario As Guna.UI.WinForms.GunaLabel
    Friend WithEvents GunaLabel1 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txt_buscar As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents txt_buscar2 As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents btn_buscar As Button
    Friend WithEvents btn_buscar2 As Button
    Friend WithEvents id_funcionario As DataGridViewTextBoxColumn
    Friend WithEvents Nome As DataGridViewTextBoxColumn
    Friend WithEvents competencia As DataGridViewTextBoxColumn
    Friend WithEvents horasTrab As DataGridViewTextBoxColumn
    Friend WithEvents valorHora As DataGridViewTextBoxColumn
    Friend WithEvents salarioFinal As DataGridViewTextBoxColumn
    Friend WithEvents Status As DataGridViewTextBoxColumn
End Class
