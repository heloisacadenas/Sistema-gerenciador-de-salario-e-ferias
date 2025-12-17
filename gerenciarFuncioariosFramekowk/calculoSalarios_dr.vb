Public Class calculoSalarios_dr
    Private Sub calculoSalarios_dr_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        conectar_banco()
        CarregarCombo()
    End Sub

    Private Sub btn_voltar_Click(sender As Object, e As EventArgs) Handles btn_voltar.Click
            menuDR.Show()
            Me.Hide()
        End Sub

    Private Sub CarregarCombo()
        sql = $"SELECT id_funcionario, nome FROM tb_funcionarios"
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
                MsgBox("Selecione um funcionário.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "AVISO")
                Exit Sub
            End If

            Dim idFuncionario As Integer = cmb_nome.SelectedItem.ID

            sql = $"select competencia from tb_salarios where id_funcionario = '{idFuncionario}'"
            rs = db.Execute(sql)

            If rs.EOF = False Then
                Dim competenciaExistente As String = rs.Fields("competencia").Value

                resp = MsgBox("Funcionário com cálculo de salário em: " & competenciaExistente & ". Deseja alterá-lo?", MsgBoxStyle.YesNo, "Confirmação")
                If resp = vbYes Then
                    sql = $"update tb_salarios set competencia = '{txt_competencia.Text}',
                                                    horas_trab = '{txt_horas_trab.Text}',
                                                    valor_hora = '{txt_valor_hora.Text}',
                                                    salario_final = '{txt_total.Text}'
                                                    where id_funcionario = '{idFuncionario}'"

                    rs = db.Execute(UCase(sql))
                    MsgBox("Dados alterados com sucesso!", MsgBoxStyle.Information, "Informação")

                Else
                    MsgBox("Nenhuma alteração realizada.", MsgBoxStyle.Information, "Informação")
                End If

            Else
                sql = $"insert into tb_salarios 
                    (id_funcionario, nome, nivel_prof, departamento, competencia, horas_trab, valor_hora, salario_final, status) 
                   values
                    ('{idFuncionario}',
                     '{cmb_nome.Text}',
                     '{txt_nivel.Text}',
                     '{txt_departamento.Text}',
                     '{txt_competencia.Text}',
                     '{txt_horas_trab.Text}',
                     '{txt_valor_hora.Text}',
                     '{txt_total.Text}', 'A pagar')"

                rs = db.Execute(UCase(sql))
                MsgBox("Salário cadastrado com sucesso!", MsgBoxStyle.Information, "Informação")
            End If

            cmb_nome.Items.Clear()
            txt_nivel.Clear()
            txt_departamento.Clear()
            txt_competencia.Clear()
            txt_horas_trab.Clear()
            txt_valor_hora.Clear()
            txt_total.Clear()
            CarregarCombo()

        Catch ex As Exception
            MsgBox("Erro ao cadastrar funcionário!" & vbCrLf & ex.Message, MsgBoxStyle.Critical, "Erro")
        End Try
    End Sub
    Private Sub preencherCampos()
        Dim idFuncionario As Integer = cmb_nome.SelectedItem.ID

        sql = $"SELECT nivel_prof, departamento FROM tb_funcionarios WHERE id_funcionario='{idFuncionario}'"
        rs = db.Execute(sql)

        If Not rs.EOF Then
            txt_nivel.Text = rs.Fields("nivel_prof").Value
            txt_departamento.Text = rs.Fields("departamento").Value
        End If
    End Sub

    Private Sub cmb_nome_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmb_nome.SelectedIndexChanged
        Dim idFuncionario As Integer = cmb_nome.SelectedItem.ID

        If cmb_nome.SelectedItem Is Nothing Then
            Exit Sub
        End If

        sql = $"SELECT * FROM tb_salarios WHERE id_funcionario='{idFuncionario}'"
        rs = db.Execute(sql)

        If rs.EOF = False Then
            txt_nivel.Text = rs.Fields("nivel_prof").Value
            txt_departamento.Text = rs.Fields("departamento").Value
            txt_competencia.Text = rs.Fields("competencia").Value
            txt_horas_trab.Text = rs.Fields("horas_trab").Value
            txt_valor_hora.Text = rs.Fields("valor_hora").Value
            txt_total.Text = rs.Fields("salario_final").Value
        Else
            preencherCampos()
        End If
    End Sub

    Private Sub txt_valor_hora_LostFocus(sender As Object, e As EventArgs) Handles txt_valor_hora.LostFocus
        'cálculo do salario
        salarioFinal = Val(txt_horas_trab.Text) * Val(txt_valor_hora.Text)
        txt_total.Text = salarioFinal.ToString("F2")
        MsgBox("Realizar o pagamento de R$" & txt_total.Text & " até o quinto dia útil do próximo mês.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Informação")
    End Sub

    Private Sub calculoSalarios_dr_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        PanelCima.Dock = DockStyle.Top
        PanelCima.Width = Me.ClientSize.Width * 0.5
        PanelCima.Height = Me.ClientSize.Height * 0.2
        PanelCentral.Width = Me.ClientSize.Width * 0.6
        PanelCentral.Height = Me.ClientSize.Width * 0.4

        calculosalarial.Font = New Font("Heavitas", 24)
        calculosalarial.Left = (Me.ClientSize.Width - calculosalarial.Width) \ 2
        PanelCentral.Left = (Me.ClientSize.Width - PanelCentral.Width) \ 2
        PanelCentral.Top = 250
        btn_gravar.Top = txt_horas_trab.Bottom + 100
        btn_gravar.Height = 40
        btn_voltar.Top = btn_gravar.Bottom + 30
        btn_voltar.Left = btn_gravar.Left + 44

    End Sub


    Private Sub txt_nivel_Enter(sender As Object, e As EventArgs) Handles txt_nivel.Enter
        If txt_nivel.Text = "Nível Profissional" Then
            txt_nivel.Text = ""
            txt_nivel.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txt_nivel_Leave(sender As Object, e As EventArgs) Handles txt_nivel.Leave
        If txt_nivel.Text.Trim() = "" Then
            txt_nivel.Text = "Nível Profissional"
            txt_nivel.ForeColor = Color.Gray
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

    Private Sub txt_competencia_Enter(sender As Object, e As EventArgs) Handles txt_competencia.Enter
        If txt_competencia.Text = "Competência" Then
            txt_competencia.Text = ""
            txt_competencia.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txt_competencia_Leave(sender As Object, e As EventArgs) Handles txt_competencia.Leave
        If txt_competencia.Text.Trim() = "" Then
            txt_competencia.Text = "Competencia"
            txt_competencia.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txt_horas_trab_Enter(sender As Object, e As EventArgs) Handles txt_horas_trab.Enter
        If txt_horas_trab.Text = "Horas Trabalhadas" Then
            txt_horas_trab.Text = ""
            txt_horas_trab.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txt_horas_trab_Leave(sender As Object, e As EventArgs) Handles txt_horas_trab.Leave
        If txt_horas_trab.Text.Trim() = "" Then
            txt_horas_trab.Text = "Horas Trabalhadas"
            txt_horas_trab.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txt_valor_hora_Enter(sender As Object, e As EventArgs) Handles txt_valor_hora.Enter
        If txt_valor_hora.Text = "Valor Hora" Then
            txt_valor_hora.Text = ""
            txt_valor_hora.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txt_valor_hora_Leave(sender As Object, e As EventArgs) Handles txt_valor_hora.Leave
        If txt_valor_hora.Text.Trim() = "" Then
            txt_valor_hora.Text = "Valor Hora"
            txt_valor_hora.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txt_total_Enter(sender As Object, e As EventArgs) Handles txt_total.Enter
        If txt_total.Text = "Total" Then
            txt_total.Text = ""
            txt_total.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txt_total_Leave(sender As Object, e As EventArgs) Handles txt_total.Leave
        If txt_total.Text.Trim() = "" Then
            txt_total.Text = "Total"
            txt_total.ForeColor = Color.Gray
        End If
    End Sub
End Class