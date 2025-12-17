<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class cadastroSuporte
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(cadastroSuporte))
        Me.btn_cadastrar = New Guna.UI.WinForms.GunaButton()
        Me.usuario = New Guna.UI.WinForms.GunaLabel()
        Me.txt_usuario = New Guna.UI.WinForms.GunaTextBox()
        Me.txt_senha = New Guna.UI.WinForms.GunaTextBox()
        Me.senha = New Guna.UI.WinForms.GunaLabel()
        Me.email = New Guna.UI.WinForms.GunaLabel()
        Me.txt_email = New Guna.UI.WinForms.GunaTextBox()
        Me.departamento = New Guna.UI.WinForms.GunaLabel()
        Me.txt_departamento = New Guna.UI.WinForms.GunaTextBox()
        Me.txt_cadastro_sup = New Guna.UI.WinForms.GunaLabel()
        Me.PanelDireito = New System.Windows.Forms.Panel()
        Me.logo = New System.Windows.Forms.PictureBox()
        Me.PanelCadastro = New System.Windows.Forms.Panel()
        Me.btn_voltar = New Guna.UI.WinForms.GunaButton()
        Me.pic_eye = New System.Windows.Forms.PictureBox()
        Me.PanelDireito.SuspendLayout()
        CType(Me.logo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelCadastro.SuspendLayout()
        CType(Me.pic_eye, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btn_cadastrar
        '
        Me.btn_cadastrar.AnimationHoverSpeed = 0.07!
        Me.btn_cadastrar.AnimationSpeed = 0.03!
        Me.btn_cadastrar.BackColor = System.Drawing.Color.Transparent
        Me.btn_cadastrar.BaseColor = System.Drawing.Color.DarkRed
        Me.btn_cadastrar.BorderColor = System.Drawing.Color.Black
        Me.btn_cadastrar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_cadastrar.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btn_cadastrar.FocusedColor = System.Drawing.Color.Empty
        Me.btn_cadastrar.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.btn_cadastrar.ForeColor = System.Drawing.Color.White
        Me.btn_cadastrar.Image = Nothing
        Me.btn_cadastrar.ImageSize = New System.Drawing.Size(20, 20)
        Me.btn_cadastrar.Location = New System.Drawing.Point(46, 313)
        Me.btn_cadastrar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btn_cadastrar.Name = "btn_cadastrar"
        Me.btn_cadastrar.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btn_cadastrar.OnHoverBorderColor = System.Drawing.Color.Black
        Me.btn_cadastrar.OnHoverForeColor = System.Drawing.Color.White
        Me.btn_cadastrar.OnHoverImage = Nothing
        Me.btn_cadastrar.OnPressedColor = System.Drawing.Color.Black
        Me.btn_cadastrar.Radius = 15
        Me.btn_cadastrar.Size = New System.Drawing.Size(151, 35)
        Me.btn_cadastrar.TabIndex = 8
        Me.btn_cadastrar.Text = "Cadastrar"
        Me.btn_cadastrar.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'usuario
        '
        Me.usuario.AutoSize = True
        Me.usuario.BackColor = System.Drawing.Color.Transparent
        Me.usuario.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.usuario.ForeColor = System.Drawing.SystemColors.ControlText
        Me.usuario.Location = New System.Drawing.Point(8, 47)
        Me.usuario.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.usuario.Name = "usuario"
        Me.usuario.Size = New System.Drawing.Size(47, 13)
        Me.usuario.TabIndex = 11
        Me.usuario.Text = "Usuário"
        '
        'txt_usuario
        '
        Me.txt_usuario.BackColor = System.Drawing.Color.Transparent
        Me.txt_usuario.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_usuario.BorderColor = System.Drawing.Color.Silver
        Me.txt_usuario.BorderSize = 1
        Me.txt_usuario.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_usuario.FocusedBaseColor = System.Drawing.Color.White
        Me.txt_usuario.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_usuario.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_usuario.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_usuario.Location = New System.Drawing.Point(0, 62)
        Me.txt_usuario.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txt_usuario.Name = "txt_usuario"
        Me.txt_usuario.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_usuario.Radius = 12
        Me.txt_usuario.SelectedText = ""
        Me.txt_usuario.Size = New System.Drawing.Size(248, 34)
        Me.txt_usuario.TabIndex = 10
        '
        'txt_senha
        '
        Me.txt_senha.BackColor = System.Drawing.Color.Transparent
        Me.txt_senha.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_senha.BorderColor = System.Drawing.Color.Silver
        Me.txt_senha.BorderSize = 1
        Me.txt_senha.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_senha.FocusedBaseColor = System.Drawing.Color.White
        Me.txt_senha.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_senha.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_senha.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_senha.Location = New System.Drawing.Point(0, 187)
        Me.txt_senha.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txt_senha.Name = "txt_senha"
        Me.txt_senha.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_senha.Radius = 12
        Me.txt_senha.SelectedText = ""
        Me.txt_senha.Size = New System.Drawing.Size(248, 34)
        Me.txt_senha.TabIndex = 12
        '
        'senha
        '
        Me.senha.AutoSize = True
        Me.senha.BackColor = System.Drawing.Color.Transparent
        Me.senha.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.senha.ForeColor = System.Drawing.SystemColors.ControlText
        Me.senha.Location = New System.Drawing.Point(8, 172)
        Me.senha.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.senha.Name = "senha"
        Me.senha.Size = New System.Drawing.Size(39, 13)
        Me.senha.TabIndex = 13
        Me.senha.Text = "Senha"
        '
        'email
        '
        Me.email.AutoSize = True
        Me.email.BackColor = System.Drawing.Color.Transparent
        Me.email.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.email.ForeColor = System.Drawing.SystemColors.ControlText
        Me.email.Location = New System.Drawing.Point(8, 111)
        Me.email.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.email.Name = "email"
        Me.email.Size = New System.Drawing.Size(34, 13)
        Me.email.TabIndex = 15
        Me.email.Text = "Email"
        '
        'txt_email
        '
        Me.txt_email.BackColor = System.Drawing.Color.Transparent
        Me.txt_email.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_email.BorderColor = System.Drawing.Color.Silver
        Me.txt_email.BorderSize = 1
        Me.txt_email.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_email.FocusedBaseColor = System.Drawing.Color.White
        Me.txt_email.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_email.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_email.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_email.Location = New System.Drawing.Point(0, 126)
        Me.txt_email.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txt_email.Name = "txt_email"
        Me.txt_email.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_email.Radius = 12
        Me.txt_email.SelectedText = ""
        Me.txt_email.Size = New System.Drawing.Size(248, 34)
        Me.txt_email.TabIndex = 14
        '
        'departamento
        '
        Me.departamento.AutoSize = True
        Me.departamento.BackColor = System.Drawing.Color.Transparent
        Me.departamento.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.departamento.ForeColor = System.Drawing.SystemColors.ControlText
        Me.departamento.Location = New System.Drawing.Point(8, 236)
        Me.departamento.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.departamento.Name = "departamento"
        Me.departamento.Size = New System.Drawing.Size(81, 13)
        Me.departamento.TabIndex = 17
        Me.departamento.Text = "Departamento"
        '
        'txt_departamento
        '
        Me.txt_departamento.BackColor = System.Drawing.Color.Transparent
        Me.txt_departamento.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_departamento.BorderColor = System.Drawing.Color.Silver
        Me.txt_departamento.BorderSize = 1
        Me.txt_departamento.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_departamento.FocusedBaseColor = System.Drawing.Color.White
        Me.txt_departamento.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_departamento.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_departamento.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_departamento.Location = New System.Drawing.Point(0, 251)
        Me.txt_departamento.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txt_departamento.Name = "txt_departamento"
        Me.txt_departamento.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_departamento.Radius = 12
        Me.txt_departamento.SelectedText = ""
        Me.txt_departamento.Size = New System.Drawing.Size(248, 34)
        Me.txt_departamento.TabIndex = 16
        '
        'txt_cadastro_sup
        '
        Me.txt_cadastro_sup.AutoSize = True
        Me.txt_cadastro_sup.BackColor = System.Drawing.Color.Transparent
        Me.txt_cadastro_sup.Font = New System.Drawing.Font("Microsoft Sans Serif", 23.0!)
        Me.txt_cadastro_sup.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_cadastro_sup.Location = New System.Drawing.Point(3, 3)
        Me.txt_cadastro_sup.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.txt_cadastro_sup.Name = "txt_cadastro_sup"
        Me.txt_cadastro_sup.Size = New System.Drawing.Size(256, 35)
        Me.txt_cadastro_sup.TabIndex = 19
        Me.txt_cadastro_sup.Text = "Cadastro Suporte"
        '
        'PanelDireito
        '
        Me.PanelDireito.BackColor = System.Drawing.Color.DarkRed
        Me.PanelDireito.Controls.Add(Me.logo)
        Me.PanelDireito.Location = New System.Drawing.Point(412, -2)
        Me.PanelDireito.Name = "PanelDireito"
        Me.PanelDireito.Size = New System.Drawing.Size(415, 517)
        Me.PanelDireito.TabIndex = 20
        '
        'logo
        '
        Me.logo.Image = CType(resources.GetObject("logo.Image"), System.Drawing.Image)
        Me.logo.Location = New System.Drawing.Point(-61, 0)
        Me.logo.Name = "logo"
        Me.logo.Size = New System.Drawing.Size(466, 514)
        Me.logo.TabIndex = 0
        Me.logo.TabStop = False
        '
        'PanelCadastro
        '
        Me.PanelCadastro.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.PanelCadastro.Controls.Add(Me.btn_voltar)
        Me.PanelCadastro.Controls.Add(Me.pic_eye)
        Me.PanelCadastro.Controls.Add(Me.txt_departamento)
        Me.PanelCadastro.Controls.Add(Me.btn_cadastrar)
        Me.PanelCadastro.Controls.Add(Me.txt_cadastro_sup)
        Me.PanelCadastro.Controls.Add(Me.txt_usuario)
        Me.PanelCadastro.Controls.Add(Me.departamento)
        Me.PanelCadastro.Controls.Add(Me.usuario)
        Me.PanelCadastro.Controls.Add(Me.txt_senha)
        Me.PanelCadastro.Controls.Add(Me.email)
        Me.PanelCadastro.Controls.Add(Me.senha)
        Me.PanelCadastro.Controls.Add(Me.txt_email)
        Me.PanelCadastro.Location = New System.Drawing.Point(68, 70)
        Me.PanelCadastro.Name = "PanelCadastro"
        Me.PanelCadastro.Size = New System.Drawing.Size(254, 442)
        Me.PanelCadastro.TabIndex = 21
        '
        'btn_voltar
        '
        Me.btn_voltar.AnimationHoverSpeed = 0.07!
        Me.btn_voltar.AnimationSpeed = 0.03!
        Me.btn_voltar.BackColor = System.Drawing.Color.Transparent
        Me.btn_voltar.BaseColor = System.Drawing.Color.DarkRed
        Me.btn_voltar.BorderColor = System.Drawing.Color.Black
        Me.btn_voltar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_voltar.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btn_voltar.FocusedColor = System.Drawing.Color.Empty
        Me.btn_voltar.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.btn_voltar.ForeColor = System.Drawing.Color.White
        Me.btn_voltar.Image = Nothing
        Me.btn_voltar.ImageSize = New System.Drawing.Size(20, 20)
        Me.btn_voltar.Location = New System.Drawing.Point(46, 364)
        Me.btn_voltar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btn_voltar.Name = "btn_voltar"
        Me.btn_voltar.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btn_voltar.OnHoverBorderColor = System.Drawing.Color.Black
        Me.btn_voltar.OnHoverForeColor = System.Drawing.Color.White
        Me.btn_voltar.OnHoverImage = Nothing
        Me.btn_voltar.OnPressedColor = System.Drawing.Color.Black
        Me.btn_voltar.Radius = 15
        Me.btn_voltar.Size = New System.Drawing.Size(151, 35)
        Me.btn_voltar.TabIndex = 21
        Me.btn_voltar.Text = "Voltar"
        Me.btn_voltar.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'pic_eye
        '
        Me.pic_eye.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pic_eye.Image = CType(resources.GetObject("pic_eye.Image"), System.Drawing.Image)
        Me.pic_eye.Location = New System.Drawing.Point(216, 188)
        Me.pic_eye.Name = "pic_eye"
        Me.pic_eye.Size = New System.Drawing.Size(23, 29)
        Me.pic_eye.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_eye.TabIndex = 20
        Me.pic_eye.TabStop = False
        '
        'cadastroSuporte
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(824, 512)
        Me.ControlBox = False
        Me.Controls.Add(Me.PanelCadastro)
        Me.Controls.Add(Me.PanelDireito)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "cadastroSuporte"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "cadastroSuporte"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelDireito.ResumeLayout(False)
        CType(Me.logo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelCadastro.ResumeLayout(False)
        Me.PanelCadastro.PerformLayout()
        CType(Me.pic_eye, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btn_cadastrar As Guna.UI.WinForms.GunaButton
    Friend WithEvents usuario As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txt_usuario As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents txt_senha As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents senha As Guna.UI.WinForms.GunaLabel
    Friend WithEvents email As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txt_email As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents departamento As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txt_departamento As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents txt_cadastro_sup As Guna.UI.WinForms.GunaLabel
    Friend WithEvents PanelDireito As Panel
    Friend WithEvents PanelCadastro As Panel
    Friend WithEvents pic_eye As PictureBox
    Friend WithEvents logo As PictureBox
    Friend WithEvents btn_voltar As Guna.UI.WinForms.GunaButton
End Class
