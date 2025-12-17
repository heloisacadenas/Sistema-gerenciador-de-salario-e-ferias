<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class formularioLogin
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(formularioLogin))
        Me.txt_usuario = New Guna.UI.WinForms.GunaTextBox()
        Me.btn_entrar = New Guna.UI.WinForms.GunaButton()
        Me.txt_bem_vido = New Guna.UI.WinForms.GunaLabel()
        Me.txt_senha = New Guna.UI.WinForms.GunaTextBox()
        Me.txt_porfavor = New Guna.UI.WinForms.GunaLabel()
        Me.usuario = New Guna.UI.WinForms.GunaLabel()
        Me.senha = New Guna.UI.WinForms.GunaLabel()
        Me.PanelLogin = New System.Windows.Forms.Panel()
        Me.btn_sair = New Guna.UI.WinForms.GunaButton()
        Me.pic_eye = New System.Windows.Forms.PictureBox()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.ImageList2 = New System.Windows.Forms.ImageList(Me.components)
        Me.PanelLateral = New System.Windows.Forms.Panel()
        Me.logo = New System.Windows.Forms.PictureBox()
        Me.PanelLogin.SuspendLayout()
        CType(Me.pic_eye, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelLateral.SuspendLayout()
        CType(Me.logo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txt_usuario
        '
        Me.txt_usuario.BackColor = System.Drawing.Color.Transparent
        Me.txt_usuario.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_usuario.BorderColor = System.Drawing.Color.Silver
        Me.txt_usuario.BorderSize = 1
        Me.txt_usuario.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_usuario.FocusedBaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_usuario.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_usuario.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_usuario.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_usuario.Location = New System.Drawing.Point(0, 166)
        Me.txt_usuario.Name = "txt_usuario"
        Me.txt_usuario.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_usuario.Radius = 12
        Me.txt_usuario.SelectedText = ""
        Me.txt_usuario.Size = New System.Drawing.Size(372, 52)
        Me.txt_usuario.TabIndex = 1
        Me.txt_usuario.Text = """"""
        '
        'btn_entrar
        '
        Me.btn_entrar.AnimationHoverSpeed = 0.07!
        Me.btn_entrar.AnimationSpeed = 0.03!
        Me.btn_entrar.BackColor = System.Drawing.Color.Transparent
        Me.btn_entrar.BaseColor = System.Drawing.Color.DarkRed
        Me.btn_entrar.BorderColor = System.Drawing.Color.Black
        Me.btn_entrar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_entrar.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btn_entrar.FocusedColor = System.Drawing.Color.Empty
        Me.btn_entrar.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.btn_entrar.ForeColor = System.Drawing.Color.White
        Me.btn_entrar.Image = Nothing
        Me.btn_entrar.ImageSize = New System.Drawing.Size(20, 20)
        Me.btn_entrar.Location = New System.Drawing.Point(40, 337)
        Me.btn_entrar.Name = "btn_entrar"
        Me.btn_entrar.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btn_entrar.OnHoverBorderColor = System.Drawing.Color.Black
        Me.btn_entrar.OnHoverForeColor = System.Drawing.Color.White
        Me.btn_entrar.OnHoverImage = Nothing
        Me.btn_entrar.OnPressedColor = System.Drawing.Color.Black
        Me.btn_entrar.Radius = 15
        Me.btn_entrar.Size = New System.Drawing.Size(300, 55)
        Me.btn_entrar.TabIndex = 4
        Me.btn_entrar.Text = "Entrar"
        Me.btn_entrar.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txt_bem_vido
        '
        Me.txt_bem_vido.AutoSize = True
        Me.txt_bem_vido.BackColor = System.Drawing.Color.Transparent
        Me.txt_bem_vido.Font = New System.Drawing.Font("Microsoft Sans Serif", 23.0!)
        Me.txt_bem_vido.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_bem_vido.Location = New System.Drawing.Point(44, 28)
        Me.txt_bem_vido.Name = "txt_bem_vido"
        Me.txt_bem_vido.Size = New System.Drawing.Size(310, 53)
        Me.txt_bem_vido.TabIndex = 5
        Me.txt_bem_vido.Text = "Bem vindo(a)!"
        '
        'txt_senha
        '
        Me.txt_senha.BackColor = System.Drawing.Color.Transparent
        Me.txt_senha.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_senha.BorderColor = System.Drawing.Color.Silver
        Me.txt_senha.BorderSize = 1
        Me.txt_senha.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_senha.FocusedBaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_senha.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_senha.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_senha.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_senha.Location = New System.Drawing.Point(0, 245)
        Me.txt_senha.Name = "txt_senha"
        Me.txt_senha.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_senha.Radius = 12
        Me.txt_senha.SelectedText = ""
        Me.txt_senha.Size = New System.Drawing.Size(372, 52)
        Me.txt_senha.TabIndex = 6
        '
        'txt_porfavor
        '
        Me.txt_porfavor.AutoSize = True
        Me.txt_porfavor.BackColor = System.Drawing.Color.Transparent
        Me.txt_porfavor.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txt_porfavor.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_porfavor.Location = New System.Drawing.Point(48, 95)
        Me.txt_porfavor.Name = "txt_porfavor"
        Me.txt_porfavor.Size = New System.Drawing.Size(315, 28)
        Me.txt_porfavor.TabIndex = 7
        Me.txt_porfavor.Text = "Por favor, informe suas credenciais."
        '
        'usuario
        '
        Me.usuario.AutoSize = True
        Me.usuario.BackColor = System.Drawing.Color.Transparent
        Me.usuario.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.usuario.ForeColor = System.Drawing.SystemColors.ControlText
        Me.usuario.Location = New System.Drawing.Point(12, 142)
        Me.usuario.Name = "usuario"
        Me.usuario.Size = New System.Drawing.Size(79, 28)
        Me.usuario.TabIndex = 9
        Me.usuario.Text = "Usuário"
        '
        'senha
        '
        Me.senha.AutoSize = True
        Me.senha.BackColor = System.Drawing.Color.Transparent
        Me.senha.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.senha.ForeColor = System.Drawing.SystemColors.ControlText
        Me.senha.Location = New System.Drawing.Point(12, 222)
        Me.senha.Name = "senha"
        Me.senha.Size = New System.Drawing.Size(65, 28)
        Me.senha.TabIndex = 10
        Me.senha.Text = "Senha"
        '
        'PanelLogin
        '
        Me.PanelLogin.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.PanelLogin.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PanelLogin.Controls.Add(Me.btn_sair)
        Me.PanelLogin.Controls.Add(Me.pic_eye)
        Me.PanelLogin.Controls.Add(Me.txt_usuario)
        Me.PanelLogin.Controls.Add(Me.senha)
        Me.PanelLogin.Controls.Add(Me.txt_porfavor)
        Me.PanelLogin.Controls.Add(Me.btn_entrar)
        Me.PanelLogin.Controls.Add(Me.usuario)
        Me.PanelLogin.Controls.Add(Me.txt_bem_vido)
        Me.PanelLogin.Controls.Add(Me.txt_senha)
        Me.PanelLogin.Location = New System.Drawing.Point(18, 146)
        Me.PanelLogin.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.PanelLogin.Name = "PanelLogin"
        Me.PanelLogin.Size = New System.Drawing.Size(382, 491)
        Me.PanelLogin.TabIndex = 11
        '
        'btn_sair
        '
        Me.btn_sair.AnimationHoverSpeed = 0.07!
        Me.btn_sair.AnimationSpeed = 0.03!
        Me.btn_sair.BackColor = System.Drawing.Color.Transparent
        Me.btn_sair.BaseColor = System.Drawing.Color.DarkRed
        Me.btn_sair.BorderColor = System.Drawing.Color.Black
        Me.btn_sair.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_sair.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btn_sair.FocusedColor = System.Drawing.Color.Empty
        Me.btn_sair.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.btn_sair.ForeColor = System.Drawing.Color.White
        Me.btn_sair.Image = Nothing
        Me.btn_sair.ImageSize = New System.Drawing.Size(20, 20)
        Me.btn_sair.Location = New System.Drawing.Point(75, 415)
        Me.btn_sair.Name = "btn_sair"
        Me.btn_sair.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btn_sair.OnHoverBorderColor = System.Drawing.Color.Black
        Me.btn_sair.OnHoverForeColor = System.Drawing.Color.White
        Me.btn_sair.OnHoverImage = Nothing
        Me.btn_sair.OnPressedColor = System.Drawing.Color.Black
        Me.btn_sair.Radius = 15
        Me.btn_sair.Size = New System.Drawing.Size(222, 55)
        Me.btn_sair.TabIndex = 14
        Me.btn_sair.Text = "Sair"
        Me.btn_sair.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'pic_eye
        '
        Me.pic_eye.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pic_eye.Image = CType(resources.GetObject("pic_eye.Image"), System.Drawing.Image)
        Me.pic_eye.Location = New System.Drawing.Point(318, 252)
        Me.pic_eye.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.pic_eye.Name = "pic_eye"
        Me.pic_eye.Size = New System.Drawing.Size(34, 45)
        Me.pic_eye.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pic_eye.TabIndex = 13
        Me.pic_eye.TabStop = False
        '
        'ImageList1
        '
        Me.ImageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit
        Me.ImageList1.ImageSize = New System.Drawing.Size(16, 16)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        '
        'ImageList2
        '
        Me.ImageList2.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit
        Me.ImageList2.ImageSize = New System.Drawing.Size(16, 16)
        Me.ImageList2.TransparentColor = System.Drawing.Color.Transparent
        '
        'PanelLateral
        '
        Me.PanelLateral.BackColor = System.Drawing.Color.DarkRed
        Me.PanelLateral.Controls.Add(Me.logo)
        Me.PanelLateral.Dock = System.Windows.Forms.DockStyle.Right
        Me.PanelLateral.Location = New System.Drawing.Point(603, 0)
        Me.PanelLateral.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.PanelLateral.Name = "PanelLateral"
        Me.PanelLateral.Size = New System.Drawing.Size(633, 788)
        Me.PanelLateral.TabIndex = 12
        '
        'logo
        '
        Me.logo.Image = CType(resources.GetObject("logo.Image"), System.Drawing.Image)
        Me.logo.Location = New System.Drawing.Point(-81, 23)
        Me.logo.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.logo.Name = "logo"
        Me.logo.Size = New System.Drawing.Size(702, 668)
        Me.logo.TabIndex = 0
        Me.logo.TabStop = False
        '
        'formularioLogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(1236, 788)
        Me.ControlBox = False
        Me.Controls.Add(Me.PanelLateral)
        Me.Controls.Add(Me.PanelLogin)
        Me.ForeColor = System.Drawing.SystemColors.Control
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.MinimizeBox = False
        Me.Name = "formularioLogin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "login"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelLogin.ResumeLayout(False)
        Me.PanelLogin.PerformLayout()
        CType(Me.pic_eye, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelLateral.ResumeLayout(False)
        CType(Me.logo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents txt_usuario As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents btn_entrar As Guna.UI.WinForms.GunaButton
    Friend WithEvents txt_bem_vido As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txt_senha As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents txt_porfavor As Guna.UI.WinForms.GunaLabel
    Friend WithEvents usuario As Guna.UI.WinForms.GunaLabel
    Friend WithEvents senha As Guna.UI.WinForms.GunaLabel
    Friend WithEvents PanelLogin As Panel
    Friend WithEvents ImageList1 As ImageList
    Friend WithEvents ImageList2 As ImageList
    Friend WithEvents PanelLateral As Panel
    Friend WithEvents pic_eye As PictureBox
    Friend WithEvents logo As PictureBox
    Friend WithEvents btn_sair As Guna.UI.WinForms.GunaButton
End Class
