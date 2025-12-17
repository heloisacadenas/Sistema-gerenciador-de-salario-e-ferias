Imports System.Net.Security

Public Class formularioLogin
    Private Sub btn_entrar_Click(sender As Object, e As EventArgs) Handles btn_entrar.Click
        Try
            If txt_usuario.Text = "suporte" And txt_senha.Text = "suporte" Then
                menuSuporte.Show()
            Else
                conectar_banco()
                sql = $"select * from tb_credenciais where usuario = '{txt_usuario.Text}' and senha = '{txt_senha.Text}'"
                rs = db.Execute(sql)
                If rs.EOF = False Then
                    departamento = rs.Fields("departamento").Value.ToString().ToLower()
                    If departamento = "dp" Then
                        menuDP.Show()
                    ElseIf departamento = "dr" Then
                        menuDR.Show()
                    Else
                        MsgBox("Departamento não reconhecido.", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly)
                    End If
                Else
                    MsgBox("Usuário ou senha inválidos, tente novamente", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
                    txt_usuario.Clear()
                    txt_senha.Clear()
                End If
            End If
        Catch ex As Exception
            MsgBox("Usuário não tem acesso!, contate o admin", MsgBoxStyle.Information + MsgBoxStyle.OkOnly)
        End Try
    End Sub

    Private Sub formularioLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        formularioLogin_Resize(Nothing, Nothing)
        PanelLateral.Dock = DockStyle.Right

        txt_usuario.Text = "Usuário"
        txt_usuario.ForeColor = Color.Gray

        txt_senha.Text = ""
        txt_senha.ForeColor = Color.Gray

    End Sub

    Private Sub formularioLogin_Resize(sender As Object, e As EventArgs) Handles Me.Resize


        PanelLogin.Width = Me.ClientSize.Width * 0.4
        PanelLogin.Height = Me.ClientSize.Height * 0.7
        PanelLateral.Dock = DockStyle.Right
        PanelLateral.Width = Me.ClientSize.Width * 0.5

        txt_usuario.Width = PanelLogin.Width - 100
        txt_usuario.Height = 45
        txt_usuario.Radius = 20
        txt_usuario.Left = 50
        txt_usuario.Top = 230

        txt_senha.Width = PanelLogin.Width - 100
        txt_senha.Left = 50
        txt_senha.Height = 45
        txt_senha.Radius = 20
        txt_senha.Top = 300


        btn_entrar.Width = 200
        btn_entrar.Top = 370
        btn_entrar.Left = 170

        btn_sair.Width = 200
        btn_sair.Top = btn_entrar.Bottom + 20
        btn_sair.Left = 170
        txt_bem_vido.Left = (PanelLogin.Width - txt_bem_vido.Width) \ 2
        txt_bem_vido.Top = 100
        txt_porfavor.Left = (PanelLogin.Width - txt_porfavor.Width) \ 2
        txt_porfavor.Top = 150
        txt_bem_vido.Font = New Font("Heavitas", 24)
        txt_porfavor.Font = New Font("Heavitas", 8)
        usuario.Left = 50
        usuario.Top = 210
        senha.Left = 50
        senha.Top = 280

        logo.Left = (PanelLateral.Width - logo.Width) \ 2
        logo.Top = 100
        PanelLogin.Left = 50
        PanelLogin.Top = (Me.ClientSize.Height - PanelLogin.Height) \ 3

        pic_eye.Left = txt_senha.Right - pic_eye.Width - 10
        pic_eye.Top = txt_senha.Top + (txt_senha.Height - pic_eye.Height) \ 2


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

    Private Sub btn_sair_Click(sender As Object, e As EventArgs) Handles btn_sair.Click
        Application.Exit()
    End Sub

End Class