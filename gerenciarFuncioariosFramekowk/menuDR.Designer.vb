<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class menuDR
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(menuDR))
        Me.btn_visualizar_salarios = New Guna.UI.WinForms.GunaButton()
        Me.btn_calcular_salarios = New Guna.UI.WinForms.GunaButton()
        Me.responsavel = New Guna.UI.WinForms.GunaLabel()
        Me.bemvindo = New Guna.UI.WinForms.GunaLabel()
        Me.PanelEsquerdo = New System.Windows.Forms.Panel()
        Me.logo = New System.Windows.Forms.PictureBox()
        Me.PanelCentral = New System.Windows.Forms.Panel()
        Me.btn_voltar = New Guna.UI.WinForms.GunaButton()
        Me.PanelEsquerdo.SuspendLayout()
        CType(Me.logo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelCentral.SuspendLayout()
        Me.SuspendLayout()
        '
        'btn_visualizar_salarios
        '
        Me.btn_visualizar_salarios.AnimationHoverSpeed = 0.07!
        Me.btn_visualizar_salarios.AnimationSpeed = 0.03!
        Me.btn_visualizar_salarios.BackColor = System.Drawing.Color.Transparent
        Me.btn_visualizar_salarios.BaseColor = System.Drawing.Color.DarkRed
        Me.btn_visualizar_salarios.BorderColor = System.Drawing.Color.Black
        Me.btn_visualizar_salarios.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_visualizar_salarios.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btn_visualizar_salarios.FocusedColor = System.Drawing.Color.Empty
        Me.btn_visualizar_salarios.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btn_visualizar_salarios.ForeColor = System.Drawing.Color.White
        Me.btn_visualizar_salarios.Image = Nothing
        Me.btn_visualizar_salarios.ImageSize = New System.Drawing.Size(20, 20)
        Me.btn_visualizar_salarios.Location = New System.Drawing.Point(66, 196)
        Me.btn_visualizar_salarios.Margin = New System.Windows.Forms.Padding(2)
        Me.btn_visualizar_salarios.Name = "btn_visualizar_salarios"
        Me.btn_visualizar_salarios.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btn_visualizar_salarios.OnHoverBorderColor = System.Drawing.Color.Black
        Me.btn_visualizar_salarios.OnHoverForeColor = System.Drawing.Color.White
        Me.btn_visualizar_salarios.OnHoverImage = Nothing
        Me.btn_visualizar_salarios.OnPressedColor = System.Drawing.Color.Black
        Me.btn_visualizar_salarios.Radius = 15
        Me.btn_visualizar_salarios.Size = New System.Drawing.Size(156, 39)
        Me.btn_visualizar_salarios.TabIndex = 7
        Me.btn_visualizar_salarios.Text = "Visualizar Salários"
        Me.btn_visualizar_salarios.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btn_calcular_salarios
        '
        Me.btn_calcular_salarios.AnimationHoverSpeed = 0.07!
        Me.btn_calcular_salarios.AnimationSpeed = 0.03!
        Me.btn_calcular_salarios.BackColor = System.Drawing.Color.Transparent
        Me.btn_calcular_salarios.BaseColor = System.Drawing.Color.DarkRed
        Me.btn_calcular_salarios.BorderColor = System.Drawing.Color.Black
        Me.btn_calcular_salarios.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_calcular_salarios.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btn_calcular_salarios.FocusedColor = System.Drawing.Color.Empty
        Me.btn_calcular_salarios.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btn_calcular_salarios.ForeColor = System.Drawing.Color.White
        Me.btn_calcular_salarios.Image = Nothing
        Me.btn_calcular_salarios.ImageSize = New System.Drawing.Size(20, 20)
        Me.btn_calcular_salarios.Location = New System.Drawing.Point(66, 141)
        Me.btn_calcular_salarios.Margin = New System.Windows.Forms.Padding(2)
        Me.btn_calcular_salarios.Name = "btn_calcular_salarios"
        Me.btn_calcular_salarios.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btn_calcular_salarios.OnHoverBorderColor = System.Drawing.Color.Black
        Me.btn_calcular_salarios.OnHoverForeColor = System.Drawing.Color.White
        Me.btn_calcular_salarios.OnHoverImage = Nothing
        Me.btn_calcular_salarios.OnPressedColor = System.Drawing.Color.Black
        Me.btn_calcular_salarios.Radius = 15
        Me.btn_calcular_salarios.Size = New System.Drawing.Size(156, 39)
        Me.btn_calcular_salarios.TabIndex = 6
        Me.btn_calcular_salarios.Text = "Calcular Salários"
        Me.btn_calcular_salarios.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'responsavel
        '
        Me.responsavel.AutoSize = True
        Me.responsavel.BackColor = System.Drawing.Color.Transparent
        Me.responsavel.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.responsavel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.responsavel.Location = New System.Drawing.Point(2, 86)
        Me.responsavel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.responsavel.Name = "responsavel"
        Me.responsavel.Size = New System.Drawing.Size(296, 19)
        Me.responsavel.TabIndex = 16
        Me.responsavel.Text = "Responsável pelo Departamento Remunerativo"
        '
        'bemvindo
        '
        Me.bemvindo.AutoSize = True
        Me.bemvindo.BackColor = System.Drawing.Color.Transparent
        Me.bemvindo.Font = New System.Drawing.Font("Microsoft Sans Serif", 23.0!)
        Me.bemvindo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.bemvindo.Location = New System.Drawing.Point(47, 48)
        Me.bemvindo.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.bemvindo.Name = "bemvindo"
        Me.bemvindo.Size = New System.Drawing.Size(206, 35)
        Me.bemvindo.TabIndex = 15
        Me.bemvindo.Text = "Bem vindo(a)!"
        '
        'PanelEsquerdo
        '
        Me.PanelEsquerdo.BackColor = System.Drawing.Color.DarkRed
        Me.PanelEsquerdo.Controls.Add(Me.logo)
        Me.PanelEsquerdo.Location = New System.Drawing.Point(0, -1)
        Me.PanelEsquerdo.Name = "PanelEsquerdo"
        Me.PanelEsquerdo.Size = New System.Drawing.Size(436, 513)
        Me.PanelEsquerdo.TabIndex = 18
        '
        'logo
        '
        Me.logo.Image = CType(resources.GetObject("logo.Image"), System.Drawing.Image)
        Me.logo.Location = New System.Drawing.Point(-57, -3)
        Me.logo.Name = "logo"
        Me.logo.Size = New System.Drawing.Size(465, 513)
        Me.logo.TabIndex = 0
        Me.logo.TabStop = False
        '
        'PanelCentral
        '
        Me.PanelCentral.Controls.Add(Me.btn_voltar)
        Me.PanelCentral.Controls.Add(Me.btn_calcular_salarios)
        Me.PanelCentral.Controls.Add(Me.btn_visualizar_salarios)
        Me.PanelCentral.Controls.Add(Me.bemvindo)
        Me.PanelCentral.Controls.Add(Me.responsavel)
        Me.PanelCentral.Location = New System.Drawing.Point(488, 75)
        Me.PanelCentral.Name = "PanelCentral"
        Me.PanelCentral.Size = New System.Drawing.Size(336, 437)
        Me.PanelCentral.TabIndex = 19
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
        Me.btn_voltar.Location = New System.Drawing.Point(188, 401)
        Me.btn_voltar.Margin = New System.Windows.Forms.Padding(2)
        Me.btn_voltar.Name = "btn_voltar"
        Me.btn_voltar.OnHoverBaseColor = System.Drawing.Color.DarkRed
        Me.btn_voltar.OnHoverBorderColor = System.Drawing.Color.Black
        Me.btn_voltar.OnHoverForeColor = System.Drawing.Color.White
        Me.btn_voltar.OnHoverImage = Nothing
        Me.btn_voltar.OnPressedColor = System.Drawing.Color.Black
        Me.btn_voltar.Radius = 15
        Me.btn_voltar.Size = New System.Drawing.Size(148, 36)
        Me.btn_voltar.TabIndex = 17
        Me.btn_voltar.Text = "Voltar"
        Me.btn_voltar.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'menuDR
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(824, 512)
        Me.ControlBox = False
        Me.Controls.Add(Me.PanelCentral)
        Me.Controls.Add(Me.PanelEsquerdo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.MinimizeBox = False
        Me.Name = "menuDR"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "menuDR"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelEsquerdo.ResumeLayout(False)
        CType(Me.logo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelCentral.ResumeLayout(False)
        Me.PanelCentral.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btn_visualizar_salarios As Guna.UI.WinForms.GunaButton
    Friend WithEvents btn_calcular_salarios As Guna.UI.WinForms.GunaButton
    Friend WithEvents responsavel As Guna.UI.WinForms.GunaLabel
    Friend WithEvents bemvindo As Guna.UI.WinForms.GunaLabel
    Friend WithEvents PanelEsquerdo As Panel
    Friend WithEvents PanelCentral As Panel
    Friend WithEvents logo As PictureBox
    Friend WithEvents btn_voltar As Guna.UI.WinForms.GunaButton
End Class
