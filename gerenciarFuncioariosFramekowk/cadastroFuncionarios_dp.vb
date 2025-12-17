Imports Microsoft.VisualBasic.Logging

Public Class cadastroFuncionarios_dp
    Private Sub cadastroFuncionarios_dp_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        menuDP.Hide()
        conectar_banco()
        img_usuario.SizeMode = PictureBoxSizeMode.Zoom
    End Sub

    Private Sub btn_voltar_Click(sender As Object, e As EventArgs) Handles btn_voltar.Click
        menuDP.Show()
        Me.Hide()
    End Sub

    Private Sub btn_alterar_Click(sender As Object, e As EventArgs) Handles btn_alterar.Click
        sql = $"select * from tb_funcionarios where cpf='{txt_cpf.Text}'"
        If String.IsNullOrEmpty(txt_cep.Text) Or String.IsNullOrEmpty(txt_email.Text) Or String.IsNullOrEmpty(txt_nome.Text) Or String.IsNullOrEmpty(txt_nivel_prof.Text) Or String.IsNullOrEmpty(txt_departamento.Text) Or
           String.IsNullOrEmpty(txt_rg.Text) Then
            MsgBox("Preencha todos os campos", vbExclamation, "Atenção")
        End If
        rs = db.Execute(sql)

        If rs.EOF Then
            MsgBox("CPF não encontrado. Cadastre o funcionário.", vbExclamation, "Atenção")
            Exit Sub
        End If

        sql = $"update tb_funcionarios set nome='{txt_nome.Text}',
                                           email='{txt_email.Text}',
                                           rg='{txt_rg.Text}',
                                           cep='{txt_cep.Text}',
                                           data_nasc='{cmb_data_nasc.Value.ToShortDateString()}',
                                           data_admis='{cmb_data_adms.Value.ToShortDateString()}',
                                           foto='{diretorio}',
                                           nivel_prof='{txt_nivel_prof.Text}',
                                           departamento='{txt_departamento.Text}'
                                           where cpf='{txt_cpf.Text}'"

        rs = db.Execute(sql)
        MsgBox("Dados alterados com sucesso!", vbInformation, "Informação")

        txt_cpf.Clear()
        txt_cep.Clear()
        cmb_data_adms.Value = Now
        cmb_data_nasc.Value = Now
        txt_departamento.Clear()
        txt_email.Clear()
        txt_nivel_prof.Clear()
        txt_nome.Clear()
        txt_rg.Clear()
        img_usuario.Load(Application.StartupPath & "\fotos\imagemCarregue.png")
        txt_nome.Focus()
    End Sub

    Private Sub btn_cadastrar_Click(sender As Object, e As EventArgs) Handles btn_cadastrar.Click
        Try
            sql = $"select * from tb_funcionarios where cpf='{txt_cpf.Text}'"
            rs = db.Execute(sql)
            If rs.EOF = False Then
                MsgBox("Funcionário já cadastrado. Deseja alterar o cadastro?", MsgBoxStyle.YesNo, "Aviso")
                If resp = vbYes Then
                    sql = $"update tb_funcionarios set nome='{txt_nome.Text}',
                                                       email='{txt_email.Text}',
                                                       rg='{txt_rg.Text}',    
                                                       cep='{txt_cep.Text}',
                                                       data_nasc='{cmb_data_nasc.Value.ToShortDateString}',   
                                                       data_admis='{cmb_data_adms.Value.ToShortDateString}',
                                                       foto='{diretorio}',  
                                                       nivel_prof='{txt_nivel_prof.Text}',    
                                                       departamento='{txt_departamento.Text}' where cpf='{txt_cpf.Text}'"
                    rs = db.Execute(UCase(sql))
                    MsgBox("Dados alterados com sucesso!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Informação")
                Else
                    MsgBox("Cadastre um novo funcionário.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Informação")
                End If
            Else
                sql = $"insert into tb_funcionarios (nome, email, cpf, rg, cep, data_nasc, data_admis, foto, nivel_prof, departamento) values
                                               ('{txt_nome.Text}',
                                                '{txt_email.Text}',
                                                '{txt_cpf.Text}',
                                                '{txt_rg.Text}',
                                                '{txt_cep.Text}',
                                                '{cmb_data_nasc.Value.ToShortDateString}',
                                                '{cmb_data_adms.Value.ToShortDateString}',
                                                '{diretorio}',
                                                '{txt_nivel_prof.Text}',
                                                '{txt_departamento.Text}')"
                rs = db.Execute(UCase(sql))
                MsgBox("Dados gravados com sucesso!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Informação")
            End If

            limparCampos()

        Catch ex As Exception
            MsgBox("Erro ao cadastrar funcionário!" & vbCrLf & ex.Message, MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "AVISO")
        End Try
    End Sub

    Private Sub Img_usuario_Click(sender As Object, e As EventArgs) Handles img_usuario.Click
        Try
            With OpenFileDialog1
                .Title = "Selecione uma foto"
                .Filter = "Arquivos de Imagem|*.jpg;*.jpeg;*.png"
                .InitialDirectory = Application.StartupPath & "\fotos\"
                .ShowDialog()
                diretorio = .FileName
                diretorio = diretorio.Replace("\", "/")
                img_usuario.Load(diretorio)
            End With
        Catch ex As Exception
            Exit Sub
        End Try
    End Sub

    Private Sub btn_excluir_Click(sender As Object, e As EventArgs) Handles btn_excluir.Click
        Try
            sql = $"delete from tb_funcionarios where cpf='{txt_cpf.Text}'"
            rs = db.Execute(sql)
            MsgBox("Funcionário excluído com sucesso!", MsgBoxStyle.Information, "Informação")

            limparCampos()

        Catch ex As Exception
            MsgBox("Erro ao excluir funcionário!" & vbCrLf & ex.Message, MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Erro")
        End Try
    End Sub
    Private Sub limparCampos()
        txt_cpf.Clear()
        txt_cep.Clear()
        cmb_data_adms.Value = Now
        cmb_data_nasc.Value = Now
        txt_departamento.Clear()
        txt_email.Clear()
        txt_nivel_prof.Clear()
        txt_nome.Clear()
        txt_rg.Clear()
        img_usuario.Load(Application.StartupPath & "\fotos\imagemCarregue.png")
        txt_nome.Focus()
    End Sub

    Private Sub txt_cpf_LostFocus(sender As Object, e As EventArgs) Handles txt_cpf.LostFocus
        If txt_cpf.Text.Trim() = "" Then
            Exit Sub
        End If

        sql = $"select * from tb_funcionarios where cpf = '{txt_cpf.Text}'"
        rs = db.Execute(sql)

        If rs.EOF = False Then
            txt_nome.Text = rs.Fields("nome").Value
            txt_email.Text = rs.Fields("email").Value
            txt_rg.Text = rs.Fields("rg").Value
            txt_cep.Text = rs.Fields("cep").Value
            cmb_data_nasc.Value = rs.Fields("data_nasc").Value
            cmb_data_adms.Value = rs.Fields("data_admis").Value
            txt_nivel_prof.Text = rs.Fields("nivel_prof").Value
            txt_departamento.Text = rs.Fields("departamento").Value
            img_usuario.Load(rs.Fields("foto").Value)
        End If
    End Sub

    Private Sub cadastroFuncionarios_dp_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        PanelDireito.Dock = DockStyle.Right
        PanelDireito.Width = Me.ClientSize.Width * 0.4
        PanelCentral.Width = Me.ClientSize.Width * 0.5
        PanelCentral.Height = Me.ClientSize.Height * 0.6

        cad_funcionarios.Font = New Font("Heavitas", 24)

        img_usuario.Left = txt_departamento.Left + 150
        img_usuario.Top = 20

        PanelCentral.Left = 80
        PanelCentral.Top = 120

        txt_nome.Width = 300
        txt_nome.Height = 45
        txt_nome.Radius = 20
        nome.Left = txt_nome.Left
        nome.Top = txt_nome.Top - 20

        txt_nivel_prof.Width = 300
        txt_nivel_prof.Height = 45
        txt_nivel_prof.Radius = 20
        txt_nivel_prof.Left = txt_nome.Left + 350
        txt_nivel_prof.Top = nivelprof.Top + 23
        nivelprof.Left = txt_email.Left
        nivelprof.Top = txt_email.Bottom + 10

        txt_cep.Left = txt_rg.Left + 80
        cep.Left = txt_cep.Left
        txt_cep.Top = Top + 215
        cep.Top = nivelprof.Top + 10

        txt_cpf.Top = Top + 215
        cpf.Top = nivelprof.Top + 10
        cpf.Left = txt_nome.Left

        txt_rg.Left = txt_nome.Left + 95
        txt_rg.Top = Top + 215
        rg.Top = nivelprof.Top + 10

        txt_email.Width = 300
        txt_email.Height = 45
        txt_email.Radius = 20
        txt_email.Left = txt_nome.Left + 350
        email.Left = txt_email.Left
        email.Top = txt_email.Top - 20

        txt_departamento.Width = 300
        txt_departamento.Height = 45
        txt_departamento.Radius = 20
        txt_departamento.Left = txt_nome.Left + 350
        departamento.Left = txt_email.Left
        departamento.Top = txt_nivel_prof.Bottom + 10
        txt_departamento.Top = txt_nivel_prof.Bottom + 30


        cmb_data_adms.Width = 130
        cmb_data_adms.Height = 40
        cmb_data_adms.Radius = 20
        cmb_data_adms.Top = txt_departamento.Top
        dataadm.Top = departamento.Top

        cmb_data_nasc.Width = 130
        cmb_data_nasc.Height = 40
        cmb_data_nasc.Radius = 20
        cmb_data_nasc.Top = txt_departamento.Top
        datanasc.Top = departamento.Top

        btn_alterar.Width = 130
        btn_alterar.Height = 40
        btn_alterar.Radius = 20
        btn_alterar.Left = txt_departamento.Left + 150
        btn_alterar.Top = txt_departamento.Bottom + 40

        btn_cadastrar.Width = 130
        btn_cadastrar.Height = 40
        btn_cadastrar.Radius = 20
        btn_cadastrar.Left = btn_alterar.Left - 150
        btn_cadastrar.Top = txt_departamento.Bottom + 40

        btn_excluir.Width = 130
        btn_excluir.Height = 40
        btn_excluir.Radius = 20
        btn_excluir.Left = btn_cadastrar.Left - 150
        btn_excluir.Top = txt_departamento.Bottom + 40

        btn_voltar.Width = 120
        btn_voltar.Height = 40
        btn_voltar.Radius = 20
        btn_voltar.Left = txt_nome.Left
        btn_voltar.Top = txt_departamento.Bottom + 40

        logo.Left = (PanelDireito.Width - logo.Width) \ 2
        logo.Top = 100

    End Sub


    Private Sub txt_nome_Enter(sender As Object, e As EventArgs) Handles txt_nome.Enter
        If txt_nome.Text = "Nome" Then
            txt_nome.Text = ""
            txt_nome.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txt_nome_Leave(sender As Object, e As EventArgs) Handles txt_nome.Leave
        If txt_nome.Text.Trim() = "" Then
            txt_nome.Text = "Nome"
            txt_nome.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txt_email_Enter(sender As Object, e As EventArgs) Handles txt_email.Enter
        If txt_email.Text = "Email" Then
            txt_email.Text = ""
            txt_email.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txt_email_Leave(sender As Object, e As EventArgs) Handles txt_email.Leave
        If txt_email.Text.Trim() = "" Then
            txt_email.Text = "Email"
            txt_email.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txt_nivel_prof_Enter(sender As Object, e As EventArgs) Handles txt_nivel_prof.Enter
        If txt_nivel_prof.Text = "Nível Profissional" Then
            txt_nivel_prof.Text = ""
            txt_nivel_prof.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txt_nivel_prof_Leave(sender As Object, e As EventArgs) Handles txt_nivel_prof.Leave
        If txt_nivel_prof.Text.Trim() = "" Then
            txt_nivel_prof.Text = "Nível Profissional"
            txt_nivel_prof.ForeColor = Color.Gray
        End If
    End Sub


    Private Sub txt_departamento_Enter(sender As Object, e As EventArgs) Handles txt_departamento.Enter
        If txt_departamento.Text = "Departamento" Then
            txt_departamento.Text = ""
            txt_departamento.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txt_departamento_Leave(sender As Object, e As EventArgs) Handles txt_departamento.Leave
        If txt_departamento.Text.Trim() = "" Then
            txt_departamento.Text = "Departamento"
            txt_departamento.ForeColor = Color.Gray
        End If
    End Sub
End Class