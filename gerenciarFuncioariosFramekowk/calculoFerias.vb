Imports System.Runtime.ConstrainedExecution

Public Class calculoFerias

    Private Sub calculoFerias_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        conectar_banco()
        carregarCombo()
        cmb_nome.DrawMode = DrawMode.OwnerDrawFixed
        cmb_nome.ItemHeight = 40   ' altura da lista

        txt_status.ReadOnly = True
        txt_periodo.ReadOnly = True
        txt_dias.ReadOnly = True

        txt_dias.Text = ""
        txt_status.Text = ""
        txt_periodo.Text = ""
    End Sub
    Private Sub carregarCombo()
        sql = "SELECT id_funcionario, nome FROM tb_funcionarios"
        rs = db.Execute(sql)

        cmb_nome.Items.Clear()

        Do While Not rs.EOF
            ' Adiciona o item exibido (nome) e o id como valor
            cmb_nome.Items.Add(New With {.Nome = rs.Fields("nome").Value, .ID = rs.Fields("id_funcionario").Value})
            rs.MoveNext()
        Loop

        ' Define o que aparece e qual é o valor
        cmb_nome.DisplayMember = "Nome"
        cmb_nome.ValueMember = "ID"
    End Sub

    Private Sub btn_gravar_Click(sender As Object, e As EventArgs) Handles btn_gravar.Click
        Try
            If cmb_nome.SelectedItem Is Nothing Then
                MsgBox("Por favor, selecione um funcionário.", MsgBoxStyle.Exclamation, "Erro de Validação")
                Exit Sub
            End If

            Dim idFuncionario As Integer = CInt(cmb_nome.SelectedItem.ID)
            Dim dataLimiteFerias As Date = DateTime.Parse(txt_periodo.Text)

            If cmb_data_fim.Value <= cmb_data_inicio.Value Then
                MsgBox("A data final deve ser maior que a inicial.", MsgBoxStyle.Information, "Informação")
                Exit Sub
            End If

            Dim dias As Integer = (cmb_data_fim.Value - cmb_data_inicio.Value).Days + 1

            If dias < 5 Then
                MsgBox("Cada período deve ter pelo menos 5 dias.", MsgBoxStyle.Information, "Informação")
                Exit Sub
            End If


            If cmb_data_inicio.Value < dataLimiteFerias Then
                MsgBox("Funcionário não tem direito a férias nesta data.", MsgBoxStyle.Information, "Informação")
                Exit Sub
            End If

            Dim dataFerias As String = dataLimiteFerias.ToString("yyyy-MM-dd")
            Dim dataAdmis As String = cmb_data_adms.Value.ToString("yyyy-MM-dd")
            Dim dataInicioFerias As String = cmb_data_inicio.Value.ToString("yyyy-MM-dd")
            Dim dataFimFerias As String = cmb_data_fim.Value.ToString("yyyy-MM-dd")
            Dim status As String = txt_status.Text



            Dim recordExists As Boolean = False

            sql = $"select id_funcionario from tb_ferias where id_funcionario='{idFuncionario}'"
            rs = db.Execute(sql)

            If Not rs.EOF Then
                recordExists = True
            End If


            If recordExists Then

                Dim result As MsgBoxResult = MsgBox("Férias já cadastradas para este funcionário! Deseja alterar o registro existente com os dados atuais?",
                                              MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Registro Encontrado")

                If result = MsgBoxResult.No Then

                    Exit Sub
                End If

                sql = $"UPDATE tb_ferias SET 
                   nome = '{cmb_nome.Text}', 
                   data_admis = '{dataAdmis}', 
                   periodo_ferias = '{dataFerias}', 
                   data_inicio_ferias = '{dataInicioFerias}', 
                   data_fim_ferias = '{dataFimFerias}', 
                   status = '{status}'
                   WHERE id_funcionario = '{idFuncionario}'"

                db.Execute(sql)
                MsgBox("Registro de férias alterado com sucesso!", MsgBoxStyle.Information, "Informação")

            Else
                sql = $"INSERT INTO tb_ferias (id_funcionario, nome, data_admis, periodo_ferias, data_inicio_ferias, data_fim_ferias, status) VALUES
                   ('{idFuncionario}', '{cmb_nome.Text}', '{dataAdmis}', '{dataFerias}','{dataInicioFerias}', '{dataFimFerias}', '{status}')"

                db.Execute(sql)
                MsgBox("Registro de férias gravado com sucesso!", MsgBoxStyle.Information, "Informação")
            End If

            txt_periodo.Clear()
            txt_status.Clear()
            txt_dias.Clear()
            cmb_nome.SelectedIndex = -1
            cmb_data_adms.Value = Date.Today
            cmb_data_inicio.Value = Date.Today
            cmb_data_fim.Value = Date.Today

        Catch ex As Exception
            MsgBox("Erro no cadastro de férias!" & vbCrLf & ex.Message, MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Aviso")
        End Try
    End Sub
    Private Sub calcularDias()
        If cmb_nome.SelectedIndex = -1 Then
            txt_dias.Text = ""
            Exit Sub
        End If

        If cmb_data_inicio.Value > cmb_data_fim.Value Then
            txt_dias.Text = ""
            Exit Sub
        End If

        Dim dias As Integer = (cmb_data_fim.Value - cmb_data_inicio.Value).Days + 1
        txt_dias.Text = dias.ToString()
    End Sub

    Private Sub calcularStatus()
        If cmb_nome.SelectedIndex = -1 Then
            txt_status.Text = ""
            Exit Sub
        End If

        Dim hoje As Date = Date.Now
        Dim inicio As Date = cmb_data_inicio.Value
        Dim fim As Date = cmb_data_fim.Value

        If hoje < inicio Then
            txt_status.Text = "Programadas"
        ElseIf hoje >= inicio AndAlso hoje <= fim Then
            txt_status.Text = "Em andamento"
        ElseIf hoje > fim Then
            txt_status.Text = "Concluídas"
        End If
    End Sub
    Private Sub preencherTexto()
        If cmb_nome.SelectedItem Is Nothing Then
            cmb_data_adms.Value = Date.Today
            txt_periodo.Text = ""
            Exit Sub
        End If

        Dim idFuncionario As Integer = cmb_nome.SelectedItem.ID

        sql = $"SELECT data_admis FROM tb_funcionarios WHERE id_funcionario='{idFuncionario}'"
        rs = db.Execute(sql)

        If Not rs.EOF Then
            cmb_data_adms.Value = rs.Fields("data_admis").Value
        End If
    End Sub

    Private Sub cmb_nome_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmb_nome.SelectedIndexChanged
        preencherTexto()

        ''cálculo de período_ferias
        dataAdmissao = cmb_data_adms.Value
        dataFerias = dataAdmissao.AddYears(1)

        txt_periodo.Text = dataFerias.ToShortDateString()
    End Sub

    Private Sub btn_voltar_Click(sender As Object, e As EventArgs) Handles btn_voltar.Click
        menuDP.Show()
        Me.Hide()
    End Sub

    Private Sub calculoFerias_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        PanelCima.Dock = DockStyle.Top
        PanelCima.Width = Me.ClientSize.Width * 0.5
        PanelCentral.Width = Me.ClientSize.Width * 0.8
        PanelCentral.Height = Me.ClientSize.Width * 0.4

        calculodeferias.Left = (Me.ClientSize.Width - calculodeferias.Width) \ 2
        calculodeferias.Font = New Font("Heavitas", 23)

        Dim controlWidth As Integer = 130
        Dim controlHeight As Integer = 40
        Dim spacing As Integer = 35

        cmb_nome.Width = controlWidth
        cmb_nome.Height = controlHeight
        cmb_nome.Radius = 10

        cmb_data_adms.Width = controlWidth
        cmb_data_adms.Height = controlHeight
        cmb_data_adms.Radius = 20

        txt_periodo.Width = controlWidth
        txt_periodo.Height = controlHeight
        txt_periodo.Radius = 20

        cmb_data_inicio.Width = controlWidth
        cmb_data_inicio.Height = controlHeight
        cmb_data_inicio.Radius = 20

        cmb_data_fim.Width = controlWidth
        cmb_data_fim.Height = controlHeight
        cmb_data_fim.Radius = 20

        txt_dias.Width = 80
        txt_dias.Height = controlHeight
        txt_dias.Radius = 20

        txt_status.Width = 100
        txt_status.Height = controlHeight
        txt_status.Radius = 20

        Dim topLinha1 As Integer = 100
        Dim topLinha2 As Integer = topLinha1 + controlHeight + 50

        Dim totalWidthLinha1 As Integer = (controlWidth * 3) + (spacing * 2)
        Dim startX As Integer = (Me.ClientSize.Width - totalWidthLinha1) \ 2


        cmb_nome.Left = startX
        cmb_nome.Top = topLinha1
        nome.Left = cmb_nome.Left
        nome.Top = cmb_nome.Top - 30


        cmb_data_adms.Left = cmb_nome.Left + cmb_nome.Width + spacing
        cmb_data_adms.Top = topLinha1
        dataadm.Left = cmb_data_adms.Left
        dataadm.Top = cmb_data_adms.Top - 30

        txt_periodo.Left = cmb_data_adms.Left + cmb_data_adms.Width + spacing
        txt_periodo.Top = topLinha1
        periodoferias.Left = txt_periodo.Left
        periodoferias.Top = txt_periodo.Top - 30


        Dim totalWidthLinha2 As Integer = (controlWidth * 2) + (txt_dias.Width) + (txt_status.Width) + (spacing * 3)
        startX = (Me.ClientSize.Width - totalWidthLinha2) \ 2


        cmb_data_inicio.Left = startX
        cmb_data_inicio.Top = topLinha2
        GunaLabel2.Left = cmb_data_inicio.Left
        GunaLabel2.Top = cmb_data_inicio.Top - 30


        cmb_data_fim.Left = cmb_data_inicio.Left + cmb_data_inicio.Width + spacing
        cmb_data_fim.Top = topLinha2
        GunaLabel3.Left = cmb_data_fim.Left
        GunaLabel3.Top = cmb_data_fim.Top - 30


        txt_dias.Left = cmb_data_fim.Left + cmb_data_fim.Width + spacing
        txt_dias.Top = topLinha2
        GunaLabel1.Left = txt_dias.Left
        GunaLabel1.Top = txt_dias.Top - 30

        Dim extraSpacing As Integer = 45
        txt_status.Left = txt_dias.Left + txt_dias.Width + extraSpacing
        txt_status.Top = topLinha2
        status.Left = txt_status.Left
        status.Top = txt_status.Top - 30


        btn_voltar.Width = 140
        btn_voltar.Height = 40
        btn_voltar.Radius = 20

        btn_gravar.Width = 150
        btn_gravar.Height = 40
        btn_gravar.Radius = 20

        Dim topBotoes As Integer = topLinha2 + controlHeight + 50

        btn_voltar.Top = topBotoes
        btn_gravar.Top = topBotoes


        Dim centroBotoes As Integer = (totalWidthLinha2 - btn_voltar.Width - btn_gravar.Width - 20) / 2
        btn_voltar.Left = startX + centroBotoes
        btn_gravar.Left = btn_voltar.Left + btn_voltar.Width + 20

    End Sub
    Private Sub txt_periodo_Enter(sender As Object, e As EventArgs) Handles txt_periodo.Enter
        If txt_periodo.Text = "Período de Férias" Then
            txt_periodo.Text = ""
            txt_periodo.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txt_periodo_Leave(sender As Object, e As EventArgs) Handles txt_periodo.Leave
        If txt_periodo.Text.Trim() = "" Then
            txt_periodo.Text = "Período de Férias"
            txt_periodo.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txt_status_Enter(sender As Object, e As EventArgs) Handles txt_status.Enter
        If txt_status.Text = "Status" Then
            txt_status.Text = ""
            txt_status.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txt_status_Leave(sender As Object, e As EventArgs) Handles txt_status.Leave
        If txt_status.Text.Trim() = "" Then
            txt_status.Text = "Status"
            txt_status.ForeColor = Color.Gray
        End If
    End Sub
    Private Sub cmb_data_inicio_ValueChanged(sender As Object, e As EventArgs) Handles cmb_data_inicio.ValueChanged
        calcularDias()
    End Sub
    Private Sub cmb_data_fim_ValueChanged(sender As Object, e As EventArgs) Handles cmb_data_fim.ValueChanged
        calcularDias()
        calcularStatus()
    End Sub
End Class