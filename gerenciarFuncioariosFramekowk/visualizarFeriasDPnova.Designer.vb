<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class visualizarFeriasDPnova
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(visualizarFeriasDPnova))
        Me.dgv_ferias = New ns1.BunifuCustomDataGrid()
        Me.visualizarfuncionarios = New Guna.UI.WinForms.GunaLabel()
        Me.PanelCima = New System.Windows.Forms.Panel()
        Me.btn_voltar = New System.Windows.Forms.PictureBox()
        Me.logo = New System.Windows.Forms.PictureBox()
        Me.número = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nome = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dataInicioFérias = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.fimFerias = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.status = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.dgv_ferias, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelCima.SuspendLayout()
        CType(Me.btn_voltar, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.logo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgv_ferias
        '
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.dgv_ferias.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgv_ferias.BackgroundColor = System.Drawing.Color.Gainsboro
        Me.dgv_ferias.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgv_ferias.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgv_ferias.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgv_ferias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_ferias.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.número, Me.nome, Me.dataInicioFérias, Me.fimFerias, Me.status})
        Me.dgv_ferias.DoubleBuffered = True
        Me.dgv_ferias.EnableHeadersVisualStyles = False
        Me.dgv_ferias.HeaderBgColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.dgv_ferias.HeaderForeColor = System.Drawing.Color.White
        Me.dgv_ferias.Location = New System.Drawing.Point(-1, 0)
        Me.dgv_ferias.Margin = New System.Windows.Forms.Padding(2)
        Me.dgv_ferias.Name = "dgv_ferias"
        Me.dgv_ferias.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgv_ferias.RowHeadersWidth = 62
        Me.dgv_ferias.RowTemplate.Height = 28
        Me.dgv_ferias.Size = New System.Drawing.Size(810, 514)
        Me.dgv_ferias.TabIndex = 16
        '
        'visualizarfuncionarios
        '
        Me.visualizarfuncionarios.AutoSize = True
        Me.visualizarfuncionarios.BackColor = System.Drawing.Color.Transparent
        Me.visualizarfuncionarios.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!)
        Me.visualizarfuncionarios.ForeColor = System.Drawing.Color.White
        Me.visualizarfuncionarios.Location = New System.Drawing.Point(3, 44)
        Me.visualizarfuncionarios.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.visualizarfuncionarios.Name = "visualizarfuncionarios"
        Me.visualizarfuncionarios.Size = New System.Drawing.Size(289, 24)
        Me.visualizarfuncionarios.TabIndex = 19
        Me.visualizarfuncionarios.Text = "Visualizar Funcionários de Férias"
        '
        'PanelCima
        '
        Me.PanelCima.BackColor = System.Drawing.Color.DarkRed
        Me.PanelCima.Controls.Add(Me.visualizarfuncionarios)
        Me.PanelCima.Controls.Add(Me.btn_voltar)
        Me.PanelCima.Controls.Add(Me.logo)
        Me.PanelCima.Location = New System.Drawing.Point(810, 0)
        Me.PanelCima.Name = "PanelCima"
        Me.PanelCima.Size = New System.Drawing.Size(366, 514)
        Me.PanelCima.TabIndex = 20
        '
        'btn_voltar
        '
        Me.btn_voltar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_voltar.Image = CType(resources.GetObject("btn_voltar.Image"), System.Drawing.Image)
        Me.btn_voltar.Location = New System.Drawing.Point(25, 450)
        Me.btn_voltar.Name = "btn_voltar"
        Me.btn_voltar.Size = New System.Drawing.Size(54, 50)
        Me.btn_voltar.TabIndex = 20
        Me.btn_voltar.TabStop = False
        '
        'logo
        '
        Me.logo.Image = CType(resources.GetObject("logo.Image"), System.Drawing.Image)
        Me.logo.Location = New System.Drawing.Point(-78, 21)
        Me.logo.Name = "logo"
        Me.logo.Size = New System.Drawing.Size(473, 432)
        Me.logo.TabIndex = 21
        Me.logo.TabStop = False
        '
        'número
        '
        Me.número.HeaderText = "N°"
        Me.número.MinimumWidth = 8
        Me.número.Name = "número"
        Me.número.Width = 150
        '
        'nome
        '
        Me.nome.HeaderText = "Nome"
        Me.nome.MinimumWidth = 8
        Me.nome.Name = "nome"
        Me.nome.Width = 150
        '
        'dataInicioFérias
        '
        Me.dataInicioFérias.HeaderText = "Início das férias"
        Me.dataInicioFérias.MinimumWidth = 8
        Me.dataInicioFérias.Name = "dataInicioFérias"
        Me.dataInicioFérias.Width = 150
        '
        'fimFerias
        '
        Me.fimFerias.HeaderText = "Fim das férias"
        Me.fimFerias.MinimumWidth = 8
        Me.fimFerias.Name = "fimFerias"
        Me.fimFerias.Width = 150
        '
        'status
        '
        Me.status.HeaderText = "Status"
        Me.status.MinimumWidth = 8
        Me.status.Name = "status"
        Me.status.Width = 150
        '
        'visualizarFeriasDPnova
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Gainsboro
        Me.ClientSize = New System.Drawing.Size(1172, 512)
        Me.ControlBox = False
        Me.Controls.Add(Me.PanelCima)
        Me.Controls.Add(Me.dgv_ferias)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.MinimizeBox = False
        Me.Name = "visualizarFeriasDPnova"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "visualizarFeriasDPnova"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.dgv_ferias, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelCima.ResumeLayout(False)
        Me.PanelCima.PerformLayout()
        CType(Me.btn_voltar, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.logo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents dgv_ferias As ns1.BunifuCustomDataGrid
    Friend WithEvents visualizarfuncionarios As Guna.UI.WinForms.GunaLabel
    Friend WithEvents PanelCima As Panel
    Friend WithEvents btn_voltar As PictureBox
    Friend WithEvents logo As PictureBox
    Friend WithEvents número As DataGridViewTextBoxColumn
    Friend WithEvents nome As DataGridViewTextBoxColumn
    Friend WithEvents dataInicioFérias As DataGridViewTextBoxColumn
    Friend WithEvents fimFerias As DataGridViewTextBoxColumn
    Friend WithEvents status As DataGridViewTextBoxColumn
End Class
