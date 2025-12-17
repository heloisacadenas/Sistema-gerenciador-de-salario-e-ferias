Public Class visualizarFuncionarios_dp

    Private Sub visualizarFuncionarios_dp_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        conectar_banco()
        Carregar_dadosUsuario()
    End Sub

    Private Sub visualizarFuncionarios_dp_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        PanelCima.Dock = DockStyle.Top
        PanelCima.Width = Me.ClientSize.Width * 0.6
        visualizar.Font = New Font("Heavitas", 23)

        dgv_funcionarios.Width = Me.ClientSize.Width * 1.2
        dgv_funcionarios.Height = Me.ClientSize.Height * 0.9


    End Sub

    Private Sub btn_voltar_Click(sender As Object, e As EventArgs) Handles btn_voltar.Click
        menuDP.Show()
        Me.Hide()
    End Sub

    Private Sub dgv_funcionarios_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_funcionarios.CellContentClick
        Try
            With dgv_funcionarios
                If .CurrentRow.Cells(10).Selected = True Then
                    aux_cpf = .CurrentRow.Cells(4).Value
                    resp = MsgBox("Deseja realmente excluir o funcionário?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Atenção")
                    If resp = MsgBoxResult.Yes Then
                        sql = $"delete from tb_clientes where cpf='{aux_cpf}'"
                        rs = db.Execute(sql)
                        Carregar_dadosUsuario()
                    End If
                Else
                    Exit Sub
                End If
            End With
        Catch ex As Exception
            MsgBox("Erro de processamento!", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Atenção!")
        End Try
    End Sub
    Private Sub btn_buscarNome_Click(sender As Object, e As EventArgs) Handles btn_buscarNome.Click
        Try
            sql = $"SELECT nome, email, rg, cpf, cep, data_nasc, data_admis, foto, nivel_prof, departamento " &
              "FROM tb_funcionarios " &
              "WHERE nome LIKE '" & txt_filtronome.Text & "%'"

            rs = db.Execute(sql)
            dgv_funcionarios.Rows.Clear()

            Do While Not rs.EOF
                dgv_funcionarios.Rows.Add(
                cont,
                rs.Fields("nome").Value.ToString(),
                rs.Fields("email").Value.ToString(),
                rs.Fields("rg").Value.ToString(),
                rs.Fields("cpf").Value.ToString(),
                rs.Fields("cep").Value.ToString(),
                rs.Fields("data_nasc").Value.ToString(),
                rs.Fields("data_admis").Value.ToString(),
                rs.Fields("nivel_prof").Value.ToString(),
                rs.Fields("departamento").Value.ToString()
            )
                cont += 1
                rs.MoveNext()
            Loop
        Catch ex As Exception
            MsgBox("Erro ao carregar: " & ex.Message, MsgBoxStyle.Critical, "Erro")
        End Try
    End Sub

    Private Sub btn_buscarData_Click(sender As Object, e As EventArgs) Handles btn_buscarData.Click
        Try
            sql = $"SELECT nome, email, rg, cpf, cep, data_nasc, data_admis, foto, nivel_prof, departamento " &
              "FROM tb_funcionarios " &
              "WHERE data_admis LIKE '" & txt_filtrodata.Text & "%'"

            rs = db.Execute(sql)
            dgv_funcionarios.Rows.Clear()

            Do While Not rs.EOF
                dgv_funcionarios.Rows.Add(
                cont,
                rs.Fields("nome").Value.ToString(),
                rs.Fields("email").Value.ToString(),
                rs.Fields("rg").Value.ToString(),
                rs.Fields("cpf").Value.ToString(),
                rs.Fields("cep").Value.ToString(),
                rs.Fields("data_nasc").Value.ToString(),
                rs.Fields("data_admis").Value.ToString(),
                rs.Fields("nivel_prof").Value.ToString(),
                rs.Fields("departamento").Value.ToString()
            )
                cont += 1
                rs.MoveNext()
            Loop
        Catch ex As Exception
            MsgBox("Erro ao carregar: " & ex.Message, MsgBoxStyle.Critical, "Erro")
        End Try
    End Sub

    Private Sub btn_buscarDepartamento_Click(sender As Object, e As EventArgs) Handles btn_buscarDepartamento.Click
        Try
            sql = $"SELECT nome, email, rg, cpf, cep, data_nasc, data_admis, foto, nivel_prof, departamento " &
              "FROM tb_funcionarios " &
              "WHERE departamento LIKE '" & txt_filtrodepartamento.Text & "%'"

            rs = db.Execute(sql)
            dgv_funcionarios.Rows.Clear()

            Do While Not rs.EOF
                dgv_funcionarios.Rows.Add(
                cont,
                rs.Fields("nome").Value.ToString(),
                rs.Fields("email").Value.ToString(),
                rs.Fields("rg").Value.ToString(),
                rs.Fields("cpf").Value.ToString(),
                rs.Fields("cep").Value.ToString(),
                rs.Fields("data_nasc").Value.ToString(),
                rs.Fields("data_admis").Value.ToString(),
                rs.Fields("nivel_prof").Value.ToString(),
                rs.Fields("departamento").Value.ToString()
            )
                cont += 1
                rs.MoveNext()
            Loop
        Catch ex As Exception
            MsgBox("Erro ao carregar: " & ex.Message, MsgBoxStyle.Critical, "Erro")
        End Try
    End Sub

    Private Sub btn_buscarNivel_Click(sender As Object, e As EventArgs) Handles btn_buscarNivel.Click
        Try
            sql = $"SELECT nome, email, rg, cpf, cep, data_nasc, data_admis, foto, nivel_prof, departamento " &
              "FROM tb_funcionarios " &
              "WHERE nivel_prof LIKE '" & txt_filtronivel.Text & "%'"

            rs = db.Execute(sql)
            dgv_funcionarios.Rows.Clear()

            Do While Not rs.EOF
                dgv_funcionarios.Rows.Add(
                cont,
                rs.Fields("nome").Value.ToString(),
                rs.Fields("email").Value.ToString(),
                rs.Fields("rg").Value.ToString(),
                rs.Fields("cpf").Value.ToString(),
                rs.Fields("cep").Value.ToString(),
                rs.Fields("data_nasc").Value.ToString(),
                rs.Fields("data_admis").Value.ToString(),
                rs.Fields("nivel_prof").Value.ToString(),
                rs.Fields("departamento").Value.ToString()
            )
                cont += 1
                rs.MoveNext()
            Loop
        Catch ex As Exception
            MsgBox("Erro ao carregar: " & ex.Message, MsgBoxStyle.Critical, "Erro")
        End Try
    End Sub

    Private Sub txt_filtronome_DoubleClick(sender As Object, e As EventArgs) Handles txt_filtronome.DoubleClick
        txt_filtronome.Clear()
        Carregar_dadosUsuario()
    End Sub
    Private Sub txt_filtrodata_DoubleClick(sender As Object, e As EventArgs) Handles txt_filtrodata.DoubleClick
        txt_filtrodata.Clear()
        Carregar_dadosUsuario()
    End Sub

    Private Sub txt_filtrodepartamento_DoubleClick(sender As Object, e As EventArgs) Handles txt_filtrodepartamento.DoubleClick
        txt_filtrodepartamento.Clear()
        Carregar_dadosUsuario()
    End Sub
    Private Sub txt_filtronivel_DoubleClick(sender As Object, e As EventArgs) Handles txt_filtronivel.DoubleClick
        txt_filtronivel.Clear()
        Carregar_dadosUsuario()
    End Sub

End Class