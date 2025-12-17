<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class menuSuporte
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(menuSuporte))
        Me.PanelEsquerdo = New System.Windows.Forms.Panel()
        Me.logo = New System.Windows.Forms.PictureBox()
        Me.btn_voltar = New Guna.UI.WinForms.GunaButton()
        Me.btn_cadastroCredencial = New Guna.UI.WinForms.GunaButton()
        Me.txt_bem_vindo = New System.Windows.Forms.Label()
        Me.txt_titulo = New System.Windows.Forms.Label()
        Me.PanelEsquerdo.SuspendLayout()
        CType(Me.logo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PanelEsquerdo
        '
        Me.PanelEsquerdo.BackColor = System.Drawing.Color.DarkRed
        Me.PanelEsquerdo.Controls.Add(Me.logo)
        Me.PanelEsquerdo.Location = New System.Drawing.Point(-5, -1)
        Me.PanelEsquerdo.Name = "PanelEsquerdo"
        Me.PanelEsquerdo.Size = New System.Drawing.Size(402, 521)
        Me.PanelEsquerdo.TabIndex = 0
        '
        'logo
        '
        Me.logo.Image = CType(resources.GetObject("logo.Image"), System.Drawing.Image)
        Me.logo.Location = New System.Drawing.Point(-73, 0)
        Me.logo.Name = "logo"
        Me.logo.Size = New System.Drawing.Size(472, 515)
        Me.logo.TabIndex = 0
        Me.logo.TabStop = False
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
        Me.btn_voltar.Location = New System.Drawing.Point(656, 449)
        Me.btn_voltar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btn_voltar.Name = "btn_voltar"
        Me.btn_voltar.OnHoverBaseColor = System.Drawing.Color.DarkRed
        Me.btn_voltar.OnHoverBorderColor = System.Drawing.Color.Black
        Me.btn_voltar.OnHoverForeColor = System.Drawing.Color.White
        Me.btn_voltar.OnHoverImage = Nothing
        Me.btn_voltar.OnPressedColor = System.Drawing.Color.Black
        Me.btn_voltar.Radius = 15
        Me.btn_voltar.Size = New System.Drawing.Size(148, 36)
        Me.btn_voltar.TabIndex = 6
        Me.btn_voltar.Text = "Voltar"
        Me.btn_voltar.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btn_cadastroCredencial
        '
        Me.btn_cadastroCredencial.AnimationHoverSpeed = 0.07!
        Me.btn_cadastroCredencial.AnimationSpeed = 0.03!
        Me.btn_cadastroCredencial.BackColor = System.Drawing.Color.Transparent
        Me.btn_cadastroCredencial.BaseColor = System.Drawing.Color.DarkRed
        Me.btn_cadastroCredencial.BorderColor = System.Drawing.Color.Black
        Me.btn_cadastroCredencial.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_cadastroCredencial.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btn_cadastroCredencial.FocusedColor = System.Drawing.Color.Empty
        Me.btn_cadastroCredencial.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.btn_cadastroCredencial.ForeColor = System.Drawing.Color.White
        Me.btn_cadastroCredencial.Image = Nothing
        Me.btn_cadastroCredencial.ImageSize = New System.Drawing.Size(20, 20)
        Me.btn_cadastroCredencial.Location = New System.Drawing.Point(507, 254)
        Me.btn_cadastroCredencial.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btn_cadastroCredencial.Name = "btn_cadastroCredencial"
        Me.btn_cadastroCredencial.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btn_cadastroCredencial.OnHoverBorderColor = System.Drawing.Color.Black
        Me.btn_cadastroCredencial.OnHoverForeColor = System.Drawing.Color.White
        Me.btn_cadastroCredencial.OnHoverImage = Nothing
        Me.btn_cadastroCredencial.OnPressedColor = System.Drawing.Color.Black
        Me.btn_cadastroCredencial.Radius = 15
        Me.btn_cadastroCredencial.Size = New System.Drawing.Size(200, 36)
        Me.btn_cadastroCredencial.TabIndex = 5
        Me.btn_cadastroCredencial.Text = "Cadastro Credenciais"
        Me.btn_cadastroCredencial.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txt_bem_vindo
        '
        Me.txt_bem_vindo.AutoSize = True
        Me.txt_bem_vindo.Font = New System.Drawing.Font("Microsoft Sans Serif", 23.0!)
        Me.txt_bem_vindo.Location = New System.Drawing.Point(501, 85)
        Me.txt_bem_vindo.Name = "txt_bem_vindo"
        Me.txt_bem_vindo.Size = New System.Drawing.Size(206, 35)
        Me.txt_bem_vindo.TabIndex = 0
        Me.txt_bem_vindo.Text = "Bem vindo(a)!"
        '
        'txt_titulo
        '
        Me.txt_titulo.AutoSize = True
        Me.txt_titulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!)
        Me.txt_titulo.Location = New System.Drawing.Point(522, 123)
        Me.txt_titulo.Name = "txt_titulo"
        Me.txt_titulo.Size = New System.Drawing.Size(151, 15)
        Me.txt_titulo.TabIndex = 2
        Me.txt_titulo.Text = "Responsável pelo Suporte"
        '
        'menuSuporte
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(824, 512)
        Me.ControlBox = False
        Me.Controls.Add(Me.btn_voltar)
        Me.Controls.Add(Me.btn_cadastroCredencial)
        Me.Controls.Add(Me.txt_bem_vindo)
        Me.Controls.Add(Me.PanelEsquerdo)
        Me.Controls.Add(Me.txt_titulo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.MinimizeBox = False
        Me.Name = "menuSuporte"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "menuSuporte"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelEsquerdo.ResumeLayout(False)
        CType(Me.logo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PanelEsquerdo As Panel
    Friend WithEvents txt_bem_vindo As Label
    Friend WithEvents txt_titulo As Label
    Friend WithEvents btn_cadastroCredencial As Guna.UI.WinForms.GunaButton
    Friend WithEvents btn_voltar As Guna.UI.WinForms.GunaButton
    Friend WithEvents logo As PictureBox
End Class
