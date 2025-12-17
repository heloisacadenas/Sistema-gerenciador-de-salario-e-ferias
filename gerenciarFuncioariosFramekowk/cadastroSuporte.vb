Public Class cadastroSuporte
    Private Sub btn_cadastrar_Click(sender As Object, e As EventArgs) Handles btn_cadastrar.Click
        Try
            sql = $"select * from tb_credenciais where usuario='{txt_usuario.Text}'"
            rs = db.Execute(sql)
            If rs.EOF = False Then 'se existir o usuario na tabela
                sql = $"update tb_credenciais set email='{txt_email.Text}',
                                               senha='{txt_senha.Text}',
                                               departamento='{txt_departamento.Text}' where usuario='{txt_usuario.Text}'"
                rs = db.Execute(UCase(sql))
                MsgBox("Funcionário já cadastrado... Dados alterados com sucesso!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Informação")
            Else
                sql = $"insert into tb_credenciais (usuario, email, senha, departamento) values
                      ('{txt_usuario.Text}', '{txt_email.Text}', '{txt_senha.text}', 
                      '{txt_departamento.Text}')"
                rs = db.Execute(UCase(sql))
                MsgBox("Dados gravados com sucesso!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Informação")
            End If
            txt_usuario.Clear()
            txt_senha.Clear()
            txt_email.Clear()
            txt_departamento.Clear()
            txt_usuario.Focus()

        Catch ex As Exception
            MsgBox("Erro ao gravar!", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Erro")
            txt_usuario.Clear()
            txt_senha.Clear()
            txt_email.Clear()
            txt_departamento.Clear()
            txt_usuario.Focus()
        End Try
    End Sub

    Private Sub cadastroSuporte_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        conectar_banco()
    End Sub

    Private Sub cadastroSuporte_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        PanelCadastro.Width = Me.ClientSize.Width * 0.4
        PanelCadastro.Height = Me.ClientSize.Height * 0.8
        PanelCadastro.Left = 50
        PanelCadastro.Top = 40
        PanelDireito.Dock = DockStyle.Right
        PanelDireito.Width = Me.ClientSize.Width * 0.5

        txt_cadastro_sup.Font = New Font("Heavitas", 24)
        txt_cadastro_sup.Top = 145
        txt_cadastro_sup.Left = 50

        usuario.Top = txt_cadastro_sup.Bottom + 25
        usuario.Left = 51

        email.Top = txt_usuario.Bottom + 10
        email.Left = 51

        senha.Top = txt_email.Bottom + 10
        senha.Left = 51

        departamento.Top = txt_senha.Bottom + 10
        departamento.Left = 51

        txt_usuario.Width = PanelCadastro.Width - 100
        txt_usuario.Height = 45
        txt_usuario.Radius = 20
        txt_usuario.Left = 50
        txt_usuario.Top = 230

        txt_email.Width = PanelCadastro.Width - 100
        txt_email.Left = 50
        txt_email.Height = 45
        txt_email.Radius = 20
        txt_email.Top = 300

        txt_senha.Width = PanelCadastro.Width - 100
        txt_senha.Left = 50
        txt_senha.Height = 45
        txt_senha.Radius = 20
        txt_senha.Top = 370

        txt_departamento.Width = PanelCadastro.Width - 100
        txt_departamento.Left = 50
        txt_departamento.Height = 45
        txt_departamento.Radius = 20
        txt_departamento.Top = 440

        btn_cadastrar.Width = 200
        btn_cadastrar.Top = 510
        btn_cadastrar.Left = 170

        btn_voltar.Width = 100
        btn_voltar.Top = 510
        btn_voltar.Left = 50

        logo.Left = (PanelDireito.Width - logo.Width) \ 2
        logo.Top = 130

        pic_eye.Top = txt_senha.Top + 10
        pic_eye.Left = txt_senha.Right - pic_eye.Width - 10
    End Sub

    Private senhaVisivel As Boolean = False
    Private Sub pic_eye_Click(sender As Object, e As EventArgs) Handles pic_eye.Click
        If senhaVisivel = False Then

            txt_senha.UseSystemPasswordChar = False
            pic_eye.Image = My.Resources.eye_open
            senhaVisivel = True
        Else

            txt_senha.UseSystemPasswordChar = True
            pic_eye.Image = My.Resources.eye_close
            senhaVisivel = False
        End If
    End Sub

    Private Sub txt_senha_TextChanged(sender As Object, e As EventArgs) Handles txt_senha.TextChanged
        txt_senha.UseSystemPasswordChar = True
    End Sub
    Private Sub txt_usuario_Enter(sender As Object, e As EventArgs) Handles txt_usuario.Enter
        If txt_usuario.Text = "Usuário" Then
            txt_usuario.Text = ""
            txt_usuario.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txt_usuario_Leave(sender As Object, e As EventArgs) Handles txt_usuario.Leave
        If txt_usuario.Text.Trim() = "" Then
            txt_usuario.Text = "Usuário"
            txt_usuario.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txt_senha_Enter(sender As Object, e As EventArgs) Handles txt_senha.Enter
        If txt_senha.Text = "Senha" Then
            txt_senha.Text = ""
            txt_senha.ForeColor = Color.Black
            txt_senha.PasswordChar = "●"
        End If
    End Sub

    Private Sub txt_senha_Leave(sender As Object, e As EventArgs) Handles txt_senha.Leave
        If txt_senha.Text.Trim() = "" Then
            txt_senha.ForeColor = Color.Gray
            txt_senha.PasswordChar = ""
        End If
    End Sub


    Private Sub txt_email_Enter(sender As Object, e As EventArgs) Handles txt_email.Enter
        If txt_usuario.Text = "Email" Then
            txt_usuario.Text = ""
            txt_usuario.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txt_email_Leave(sender As Object, e As EventArgs) Handles txt_email.Leave
        If txt_usuario.Text.Trim() = "" Then
            txt_usuario.Text = "Email"
            txt_usuario.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txt_departamento_Enter(sender As Object, e As EventArgs) Handles txt_departamento.Enter
        If txt_usuario.Text = "Departamento" Then
            txt_usuario.Text = ""
            txt_usuario.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txt_departamento_Leave(sender As Object, e As EventArgs) Handles txt_departamento.Leave
        If txt_usuario.Text.Trim() = "" Then
            txt_usuario.Text = "Departamento"
            txt_usuario.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub btn_voltar_Click(sender As Object, e As EventArgs) Handles btn_voltar.Click
        menuSuporte.Show()
        Me.Close()
    End Sub
End Class