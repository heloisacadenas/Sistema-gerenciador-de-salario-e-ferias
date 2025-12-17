<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class cadastroFuncionarios_dp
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(cadastroFuncionarios_dp))
        Me.btn_cadastrar = New Guna.UI.WinForms.GunaButton()
        Me.btn_alterar = New Guna.UI.WinForms.GunaButton()
        Me.btn_voltar = New Guna.UI.WinForms.GunaButton()
        Me.nome = New Guna.UI.WinForms.GunaLabel()
        Me.email = New Guna.UI.WinForms.GunaLabel()
        Me.txt_email = New Guna.UI.WinForms.GunaTextBox()
        Me.cpf = New Guna.UI.WinForms.GunaLabel()
        Me.rg = New Guna.UI.WinForms.GunaLabel()
        Me.cep = New Guna.UI.WinForms.GunaLabel()
        Me.datanasc = New Guna.UI.WinForms.GunaLabel()
        Me.dataadm = New Guna.UI.WinForms.GunaLabel()
        Me.nivelprof = New Guna.UI.WinForms.GunaLabel()
        Me.txt_nivel_prof = New Guna.UI.WinForms.GunaTextBox()
        Me.departamento = New Guna.UI.WinForms.GunaLabel()
        Me.txt_departamento = New Guna.UI.WinForms.GunaTextBox()
        Me.cad_funcionarios = New Guna.UI.WinForms.GunaLabel()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.img_usuario = New Guna.UI.WinForms.GunaPictureBox()
        Me.btn_excluir = New Guna.UI.WinForms.GunaButton()
        Me.txt_cpf = New System.Windows.Forms.MaskedTextBox()
        Me.txt_rg = New System.Windows.Forms.MaskedTextBox()
        Me.txt_nome = New Guna.UI.WinForms.GunaTextBox()
        Me.cmb_data_adms = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.cmb_data_nasc = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.txt_cep = New System.Windows.Forms.MaskedTextBox()
        Me.PanelDireito = New System.Windows.Forms.Panel()
        Me.logo = New System.Windows.Forms.PictureBox()
        Me.PanelCentral = New System.Windows.Forms.Panel()
        CType(Me.img_usuario, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelDireito.SuspendLayout()
        CType(Me.logo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelCentral.SuspendLayout()
        Me.SuspendLayout()
        '
        'btn_cadastrar
        '
        Me.btn_cadastrar.AnimationHoverSpeed = 0.07!
        Me.btn_cadastrar.AnimationSpeed = 0.03!
        Me.btn_cadastrar.BackColor = System.Drawing.Color.Transparent
        Me.btn_cadastrar.BaseColor = System.Drawing.Color.Maroon
        Me.btn_cadastrar.BorderColor = System.Drawing.Color.Black
        Me.btn_cadastrar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_cadastrar.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btn_cadastrar.FocusedColor = System.Drawing.Color.Empty
        Me.btn_cadastrar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btn_cadastrar.ForeColor = System.Drawing.Color.White
        Me.btn_cadastrar.Image = Nothing
        Me.btn_cadastrar.ImageSize = New System.Drawing.Size(20, 20)
        Me.btn_cadastrar.Location = New System.Drawing.Point(167, 331)
        Me.btn_cadastrar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btn_cadastrar.Name = "btn_cadastrar"
        Me.btn_cadastrar.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btn_cadastrar.OnHoverBorderColor = System.Drawing.Color.Black
        Me.btn_cadastrar.OnHoverForeColor = System.Drawing.Color.White
        Me.btn_cadastrar.OnHoverImage = Nothing
        Me.btn_cadastrar.OnPressedColor = System.Drawing.Color.Black
        Me.btn_cadastrar.Radius = 15
        Me.btn_cadastrar.Size = New System.Drawing.Size(99, 31)
        Me.btn_cadastrar.TabIndex = 12
        Me.btn_cadastrar.Text = "Cadastrar"
        Me.btn_cadastrar.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btn_alterar
        '
        Me.btn_alterar.AnimationHoverSpeed = 0.07!
        Me.btn_alterar.AnimationSpeed = 0.03!
        Me.btn_alterar.BackColor = System.Drawing.Color.Transparent
        Me.btn_alterar.BaseColor = System.Drawing.Color.Maroon
        Me.btn_alterar.BorderColor = System.Drawing.Color.Black
        Me.btn_alterar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_alterar.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btn_alterar.FocusedColor = System.Drawing.Color.Empty
        Me.btn_alterar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btn_alterar.ForeColor = System.Drawing.Color.White
        Me.btn_alterar.Image = Nothing
        Me.btn_alterar.ImageSize = New System.Drawing.Size(20, 20)
        Me.btn_alterar.Location = New System.Drawing.Point(397, 331)
        Me.btn_alterar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btn_alterar.Name = "btn_alterar"
        Me.btn_alterar.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btn_alterar.OnHoverBorderColor = System.Drawing.Color.Black
        Me.btn_alterar.OnHoverForeColor = System.Drawing.Color.White
        Me.btn_alterar.OnHoverImage = Nothing
        Me.btn_alterar.OnPressedColor = System.Drawing.Color.Black
        Me.btn_alterar.Radius = 15
        Me.btn_alterar.Size = New System.Drawing.Size(99, 31)
        Me.btn_alterar.TabIndex = 13
        Me.btn_alterar.Text = "Alterar"
        Me.btn_alterar.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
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
        Me.btn_voltar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btn_voltar.ForeColor = System.Drawing.Color.White
        Me.btn_voltar.Image = Nothing
        Me.btn_voltar.ImageSize = New System.Drawing.Size(20, 20)
        Me.btn_voltar.Location = New System.Drawing.Point(4, 331)
        Me.btn_voltar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btn_voltar.Name = "btn_voltar"
        Me.btn_voltar.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btn_voltar.OnHoverBorderColor = System.Drawing.Color.Black
        Me.btn_voltar.OnHoverForeColor = System.Drawing.Color.White
        Me.btn_voltar.OnHoverImage = Nothing
        Me.btn_voltar.OnPressedColor = System.Drawing.Color.Black
        Me.btn_voltar.Radius = 15
        Me.btn_voltar.Size = New System.Drawing.Size(88, 31)
        Me.btn_voltar.TabIndex = 14
        Me.btn_voltar.Text = "Voltar"
        Me.btn_voltar.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'nome
        '
        Me.nome.AutoSize = True
        Me.nome.BackColor = System.Drawing.Color.Transparent
        Me.nome.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.nome.ForeColor = System.Drawing.SystemColors.ControlText
        Me.nome.Location = New System.Drawing.Point(4, 115)
        Me.nome.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.nome.Name = "nome"
        Me.nome.Size = New System.Drawing.Size(46, 19)
        Me.nome.TabIndex = 24
        Me.nome.Text = "Nome"
        '
        'email
        '
        Me.email.AutoSize = True
        Me.email.BackColor = System.Drawing.Color.Transparent
        Me.email.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.email.ForeColor = System.Drawing.SystemColors.ControlText
        Me.email.Location = New System.Drawing.Point(270, 115)
        Me.email.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.email.Name = "email"
        Me.email.Size = New System.Drawing.Size(41, 19)
        Me.email.TabIndex = 26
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
        Me.txt_email.Location = New System.Drawing.Point(262, 130)
        Me.txt_email.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txt_email.Name = "txt_email"
        Me.txt_email.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_email.Radius = 12
        Me.txt_email.SelectedText = ""
        Me.txt_email.Size = New System.Drawing.Size(233, 34)
        Me.txt_email.TabIndex = 25
        '
        'cpf
        '
        Me.cpf.AutoSize = True
        Me.cpf.BackColor = System.Drawing.Color.Transparent
        Me.cpf.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cpf.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cpf.Location = New System.Drawing.Point(4, 171)
        Me.cpf.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.cpf.Name = "cpf"
        Me.cpf.Size = New System.Drawing.Size(33, 19)
        Me.cpf.TabIndex = 28
        Me.cpf.Text = "CPF"
        '
        'rg
        '
        Me.rg.AutoSize = True
        Me.rg.BackColor = System.Drawing.Color.Transparent
        Me.rg.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rg.ForeColor = System.Drawing.SystemColors.ControlText
        Me.rg.Location = New System.Drawing.Point(94, 171)
        Me.rg.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.rg.Name = "rg"
        Me.rg.Size = New System.Drawing.Size(27, 19)
        Me.rg.TabIndex = 30
        Me.rg.Text = "RG"
        '
        'cep
        '
        Me.cep.AutoSize = True
        Me.cep.BackColor = System.Drawing.Color.Transparent
        Me.cep.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cep.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cep.Location = New System.Drawing.Point(358, 171)
        Me.cep.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.cep.Name = "cep"
        Me.cep.Size = New System.Drawing.Size(33, 19)
        Me.cep.TabIndex = 32
        Me.cep.Text = "CEP"
        '
        'datanasc
        '
        Me.datanasc.AutoSize = True
        Me.datanasc.BackColor = System.Drawing.Color.Transparent
        Me.datanasc.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.datanasc.ForeColor = System.Drawing.SystemColors.ControlText
        Me.datanasc.Location = New System.Drawing.Point(5, 237)
        Me.datanasc.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.datanasc.Name = "datanasc"
        Me.datanasc.Size = New System.Drawing.Size(114, 19)
        Me.datanasc.TabIndex = 34
        Me.datanasc.Text = "Data Nascimento"
        '
        'dataadm
        '
        Me.dataadm.AutoSize = True
        Me.dataadm.BackColor = System.Drawing.Color.Transparent
        Me.dataadm.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dataadm.ForeColor = System.Drawing.SystemColors.ControlText
        Me.dataadm.Location = New System.Drawing.Point(148, 243)
        Me.dataadm.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.dataadm.Name = "dataadm"
        Me.dataadm.Size = New System.Drawing.Size(101, 19)
        Me.dataadm.TabIndex = 36
        Me.dataadm.Text = "Data Admissão"
        '
        'nivelprof
        '
        Me.nivelprof.AutoSize = True
        Me.nivelprof.BackColor = System.Drawing.Color.Transparent
        Me.nivelprof.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.nivelprof.ForeColor = System.Drawing.SystemColors.ControlText
        Me.nivelprof.Location = New System.Drawing.Point(201, 171)
        Me.nivelprof.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.nivelprof.Name = "nivelprof"
        Me.nivelprof.Size = New System.Drawing.Size(112, 19)
        Me.nivelprof.TabIndex = 38
        Me.nivelprof.Text = "Nível Profissional"
        '
        'txt_nivel_prof
        '
        Me.txt_nivel_prof.BackColor = System.Drawing.Color.Transparent
        Me.txt_nivel_prof.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_nivel_prof.BorderColor = System.Drawing.Color.Silver
        Me.txt_nivel_prof.BorderSize = 1
        Me.txt_nivel_prof.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_nivel_prof.FocusedBaseColor = System.Drawing.Color.White
        Me.txt_nivel_prof.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_nivel_prof.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_nivel_prof.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_nivel_prof.Location = New System.Drawing.Point(193, 186)
        Me.txt_nivel_prof.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txt_nivel_prof.Name = "txt_nivel_prof"
        Me.txt_nivel_prof.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_nivel_prof.Radius = 12
        Me.txt_nivel_prof.SelectedText = ""
        Me.txt_nivel_prof.Size = New System.Drawing.Size(145, 34)
        Me.txt_nivel_prof.TabIndex = 37
        '
        'departamento
        '
        Me.departamento.AutoSize = True
        Me.departamento.BackColor = System.Drawing.Color.Transparent
        Me.departamento.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.departamento.ForeColor = System.Drawing.SystemColors.ControlText
        Me.departamento.Location = New System.Drawing.Point(309, 234)
        Me.departamento.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.departamento.Name = "departamento"
        Me.departamento.Size = New System.Drawing.Size(98, 19)
        Me.departamento.TabIndex = 40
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
        Me.txt_departamento.Location = New System.Drawing.Point(301, 249)
        Me.txt_departamento.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txt_departamento.Name = "txt_departamento"
        Me.txt_departamento.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_departamento.Radius = 12
        Me.txt_departamento.SelectedText = ""
        Me.txt_departamento.Size = New System.Drawing.Size(145, 34)
        Me.txt_departamento.TabIndex = 39
        '
        'cad_funcionarios
        '
        Me.cad_funcionarios.AutoSize = True
        Me.cad_funcionarios.BackColor = System.Drawing.Color.Transparent
        Me.cad_funcionarios.Font = New System.Drawing.Font("Microsoft Sans Serif", 23.0!)
        Me.cad_funcionarios.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cad_funcionarios.Location = New System.Drawing.Point(-2, 24)
        Me.cad_funcionarios.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.cad_funcionarios.Name = "cad_funcionarios"
        Me.cad_funcionarios.Size = New System.Drawing.Size(335, 35)
        Me.cad_funcionarios.TabIndex = 43
        Me.cad_funcionarios.Text = "Cadastrar Funcionários"
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'img_usuario
        '
        Me.img_usuario.BackColor = System.Drawing.Color.Transparent
        Me.img_usuario.BaseColor = System.Drawing.Color.Gainsboro
        Me.img_usuario.Cursor = System.Windows.Forms.Cursors.Hand
        Me.img_usuario.Image = CType(resources.GetObject("img_usuario.Image"), System.Drawing.Image)
        Me.img_usuario.Location = New System.Drawing.Point(404, 24)
        Me.img_usuario.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.img_usuario.Name = "img_usuario"
        Me.img_usuario.Radius = 10
        Me.img_usuario.Size = New System.Drawing.Size(102, 102)
        Me.img_usuario.TabIndex = 11
        Me.img_usuario.TabStop = False
        '
        'btn_excluir
        '
        Me.btn_excluir.AnimationHoverSpeed = 0.07!
        Me.btn_excluir.AnimationSpeed = 0.03!
        Me.btn_excluir.BackColor = System.Drawing.Color.Transparent
        Me.btn_excluir.BaseColor = System.Drawing.Color.Maroon
        Me.btn_excluir.BorderColor = System.Drawing.Color.Black
        Me.btn_excluir.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_excluir.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btn_excluir.FocusedColor = System.Drawing.Color.Empty
        Me.btn_excluir.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btn_excluir.ForeColor = System.Drawing.Color.White
        Me.btn_excluir.Image = Nothing
        Me.btn_excluir.ImageSize = New System.Drawing.Size(20, 20)
        Me.btn_excluir.Location = New System.Drawing.Point(281, 331)
        Me.btn_excluir.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btn_excluir.Name = "btn_excluir"
        Me.btn_excluir.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btn_excluir.OnHoverBorderColor = System.Drawing.Color.Black
        Me.btn_excluir.OnHoverForeColor = System.Drawing.Color.White
        Me.btn_excluir.OnHoverImage = Nothing
        Me.btn_excluir.OnPressedColor = System.Drawing.Color.Black
        Me.btn_excluir.Radius = 15
        Me.btn_excluir.Size = New System.Drawing.Size(99, 31)
        Me.btn_excluir.TabIndex = 49
        Me.btn_excluir.Text = "Excluir"
        Me.btn_excluir.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txt_cpf
        '
        Me.txt_cpf.BackColor = System.Drawing.Color.WhiteSmoke
        Me.txt_cpf.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_cpf.Location = New System.Drawing.Point(4, 186)
        Me.txt_cpf.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txt_cpf.Mask = "000.000.000-00"
        Me.txt_cpf.Name = "txt_cpf"
        Me.txt_cpf.Size = New System.Drawing.Size(81, 20)
        Me.txt_cpf.TabIndex = 51
        '
        'txt_rg
        '
        Me.txt_rg.BackColor = System.Drawing.Color.WhiteSmoke
        Me.txt_rg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_rg.Location = New System.Drawing.Point(97, 187)
        Me.txt_rg.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txt_rg.Mask = "00.000.000-0"
        Me.txt_rg.Name = "txt_rg"
        Me.txt_rg.Size = New System.Drawing.Size(67, 20)
        Me.txt_rg.TabIndex = 52
        '
        'txt_nome
        '
        Me.txt_nome.BackColor = System.Drawing.Color.Transparent
        Me.txt_nome.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.txt_nome.BorderColor = System.Drawing.Color.Silver
        Me.txt_nome.BorderSize = 1
        Me.txt_nome.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txt_nome.FocusedBaseColor = System.Drawing.Color.White
        Me.txt_nome.FocusedBorderColor = System.Drawing.Color.Black
        Me.txt_nome.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txt_nome.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txt_nome.Location = New System.Drawing.Point(4, 130)
        Me.txt_nome.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txt_nome.Name = "txt_nome"
        Me.txt_nome.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txt_nome.Radius = 12
        Me.txt_nome.SelectedText = ""
        Me.txt_nome.Size = New System.Drawing.Size(233, 34)
        Me.txt_nome.TabIndex = 55
        '
        'cmb_data_adms
        '
        Me.cmb_data_adms.BackColor = System.Drawing.Color.Transparent
        Me.cmb_data_adms.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.cmb_data_adms.BorderColor = System.Drawing.Color.Silver
        Me.cmb_data_adms.BorderSize = 1
        Me.cmb_data_adms.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmb_data_adms.CustomFormat = Nothing
        Me.cmb_data_adms.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right
        Me.cmb_data_adms.FocusedColor = System.Drawing.Color.DarkRed
        Me.cmb_data_adms.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmb_data_adms.ForeColor = System.Drawing.Color.Black
        Me.cmb_data_adms.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.cmb_data_adms.Location = New System.Drawing.Point(149, 258)
        Me.cmb_data_adms.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.cmb_data_adms.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.cmb_data_adms.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.cmb_data_adms.Name = "cmb_data_adms"
        Me.cmb_data_adms.OnHoverBaseColor = System.Drawing.Color.White
        Me.cmb_data_adms.OnHoverBorderColor = System.Drawing.Color.DarkRed
        Me.cmb_data_adms.OnHoverForeColor = System.Drawing.Color.DarkRed
        Me.cmb_data_adms.OnPressedColor = System.Drawing.Color.Black
        Me.cmb_data_adms.Radius = 12
        Me.cmb_data_adms.Size = New System.Drawing.Size(129, 24)
        Me.cmb_data_adms.TabIndex = 56
        Me.cmb_data_adms.Text = "17/11/2025"
        Me.cmb_data_adms.Value = New Date(2025, 11, 17, 9, 8, 26, 817)
        '
        'cmb_data_nasc
        '
        Me.cmb_data_nasc.BackColor = System.Drawing.Color.Transparent
        Me.cmb_data_nasc.BaseColor = System.Drawing.Color.WhiteSmoke
        Me.cmb_data_nasc.BorderColor = System.Drawing.Color.Silver
        Me.cmb_data_nasc.BorderSize = 1
        Me.cmb_data_nasc.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmb_data_nasc.CustomFormat = Nothing
        Me.cmb_data_nasc.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right
        Me.cmb_data_nasc.FocusedColor = System.Drawing.Color.DarkRed
        Me.cmb_data_nasc.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmb_data_nasc.ForeColor = System.Drawing.Color.Black
        Me.cmb_data_nasc.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.cmb_data_nasc.Location = New System.Drawing.Point(4, 258)
        Me.cmb_data_nasc.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.cmb_data_nasc.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.cmb_data_nasc.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.cmb_data_nasc.Name = "cmb_data_nasc"
        Me.cmb_data_nasc.OnHoverBaseColor = System.Drawing.Color.White
        Me.cmb_data_nasc.OnHoverBorderColor = System.Drawing.Color.DarkRed
        Me.cmb_data_nasc.OnHoverForeColor = System.Drawing.Color.DarkRed
        Me.cmb_data_nasc.OnPressedColor = System.Drawing.Color.Black
        Me.cmb_data_nasc.Radius = 12
        Me.cmb_data_nasc.Size = New System.Drawing.Size(127, 24)
        Me.cmb_data_nasc.TabIndex = 57
        Me.cmb_data_nasc.Text = "17/11/2025"
        Me.cmb_data_nasc.Value = New Date(2025, 11, 17, 9, 8, 26, 817)
        '
        'txt_cep
        '
        Me.txt_cep.BackColor = System.Drawing.Color.WhiteSmoke
        Me.txt_cep.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_cep.Location = New System.Drawing.Point(361, 187)
        Me.txt_cep.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txt_cep.Mask = "00000-000"
        Me.txt_cep.Name = "txt_cep"
        Me.txt_cep.Size = New System.Drawing.Size(67, 20)
        Me.txt_cep.TabIndex = 58
        '
        'PanelDireito
        '
        Me.PanelDireito.BackColor = System.Drawing.Color.DarkRed
        Me.PanelDireito.Controls.Add(Me.logo)
        Me.PanelDireito.Location = New System.Drawing.Point(539, -2)
        Me.PanelDireito.Name = "PanelDireito"
        Me.PanelDireito.Size = New System.Drawing.Size(294, 515)
        Me.PanelDireito.TabIndex = 59
        '
        'logo
        '
        Me.logo.Image = CType(resources.GetObject("logo.Image"), System.Drawing.Image)
        Me.logo.Location = New System.Drawing.Point(-130, -3)
        Me.logo.Name = "logo"
        Me.logo.Size = New System.Drawing.Size(529, 515)
        Me.logo.TabIndex = 0
        Me.logo.TabStop = False
        '
        'PanelCentral
        '
        Me.PanelCentral.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PanelCentral.Controls.Add(Me.img_usuario)
        Me.PanelCentral.Controls.Add(Me.cad_funcionarios)
        Me.PanelCentral.Controls.Add(Me.btn_cadastrar)
        Me.PanelCentral.Controls.Add(Me.txt_cep)
        Me.PanelCentral.Controls.Add(Me.btn_alterar)
        Me.PanelCentral.Controls.Add(Me.cmb_data_nasc)
        Me.PanelCentral.Controls.Add(Me.btn_voltar)
        Me.PanelCentral.Controls.Add(Me.cmb_data_adms)
        Me.PanelCentral.Controls.Add(Me.nome)
        Me.PanelCentral.Controls.Add(Me.txt_nome)
        Me.PanelCentral.Controls.Add(Me.txt_email)
        Me.PanelCentral.Controls.Add(Me.txt_rg)
        Me.PanelCentral.Controls.Add(Me.email)
        Me.PanelCentral.Controls.Add(Me.txt_cpf)
        Me.PanelCentral.Controls.Add(Me.cpf)
        Me.PanelCentral.Controls.Add(Me.btn_excluir)
        Me.PanelCentral.Controls.Add(Me.rg)
        Me.PanelCentral.Controls.Add(Me.cep)
        Me.PanelCentral.Controls.Add(Me.departamento)
        Me.PanelCentral.Controls.Add(Me.datanasc)
        Me.PanelCentral.Controls.Add(Me.txt_departamento)
        Me.PanelCentral.Controls.Add(Me.dataadm)
        Me.PanelCentral.Controls.Add(Me.nivelprof)
        Me.PanelCentral.Controls.Add(Me.txt_nivel_prof)
        Me.PanelCentral.Location = New System.Drawing.Point(12, 26)
        Me.PanelCentral.Name = "PanelCentral"
        Me.PanelCentral.Size = New System.Drawing.Size(526, 383)
        Me.PanelCentral.TabIndex = 60
        '
        'cadastroFuncionarios_dp
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(824, 512)
        Me.ControlBox = False
        Me.Controls.Add(Me.PanelCentral)
        Me.Controls.Add(Me.PanelDireito)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.MinimizeBox = False
        Me.Name = "cadastroFuncionarios_dp"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "cadastroFuncionarios_dp"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.img_usuario, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelDireito.ResumeLayout(False)
        CType(Me.logo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelCentral.ResumeLayout(False)
        Me.PanelCentral.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btn_cadastrar As Guna.UI.WinForms.GunaButton
    Friend WithEvents btn_alterar As Guna.UI.WinForms.GunaButton
    Friend WithEvents btn_voltar As Guna.UI.WinForms.GunaButton
    Friend WithEvents nome As Guna.UI.WinForms.GunaLabel
    Friend WithEvents email As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txt_email As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents cpf As Guna.UI.WinForms.GunaLabel
    Friend WithEvents rg As Guna.UI.WinForms.GunaLabel
    Friend WithEvents cep As Guna.UI.WinForms.GunaLabel
    Friend WithEvents datanasc As Guna.UI.WinForms.GunaLabel
    Friend WithEvents dataadm As Guna.UI.WinForms.GunaLabel
    Friend WithEvents nivelprof As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txt_nivel_prof As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents departamento As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txt_departamento As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents cad_funcionarios As Guna.UI.WinForms.GunaLabel
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents img_usuario As Guna.UI.WinForms.GunaPictureBox
    Friend WithEvents btn_excluir As Guna.UI.WinForms.GunaButton
    Friend WithEvents txt_cpf As MaskedTextBox
    Friend WithEvents txt_rg As MaskedTextBox
    Friend WithEvents txt_nome As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents cmb_data_adms As Guna.UI.WinForms.GunaDateTimePicker
    Friend WithEvents cmb_data_nasc As Guna.UI.WinForms.GunaDateTimePicker
    Friend WithEvents txt_cep As MaskedTextBox
    Friend WithEvents PanelDireito As Panel
    Friend WithEvents PanelCentral As Panel
    Friend WithEvents logo As PictureBox
End Class
