Public Class visualizarSalario_dr

    Private Sub visualizarSalario_dr_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        conectar_banco()
        carregar_dadosSalarios()
    End Sub

    Private Sub btn_voltar_Click_1(sender As Object, e As EventArgs) Handles btn_voltar.Click
        menuDR.Show()
        Me.Hide()
    End Sub

    Private Sub visualizarSalario_dr_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        PanelCima.Dock = DockStyle.Top
        PanelDireito.Dock = DockStyle.Right
        PanelDireito.Width = Me.ClientSize.Width * 0.35

        visualizarsalarios.Font = New Font("Heavitas", 23)

        dgv_salarios.Width = Me.ClientSize.Width * 1.2
        dgv_salarios.Height = Me.ClientSize.Height * 0.9
        dgv_salarios.Left = (Me.Width - dgv_salarios.Width) \ 2

    End Sub
    Private Sub btn_buscar_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click
        Try
            sql = $"SELECT nome, competencia, horas_trab, valor_hora, salario_final, status " &
              "FROM tb_salarios " &
              "WHERE competencia LIKE '" & txt_buscar.Text & "%'"

            rs = db.Execute(sql)
            dgv_salarios.Rows.Clear()

            Do While Not rs.EOF
                dgv_salarios.Rows.Add(
                cont,
                rs.Fields("nome").Value.ToString(),
                rs.Fields("competencia").Value.ToString(),
                rs.Fields("horas_trab").Value.ToString(),
                rs.Fields("valor_hora").Value.ToString(),
                rs.Fields("salario_final").Value.ToString(),
                rs.Fields("status").Value.ToString()
            )
                cont += 1
                rs.MoveNext()
            Loop
        Catch ex As Exception
            MsgBox("Erro ao carregar: " & ex.Message, "Aviso")
        End Try
    End Sub

    Private Sub btn_buscar2_Click(sender As Object, e As EventArgs) Handles btn_buscar2.Click
        Try
            sql = $"SELECT nome, competencia, horas_trab, valor_hora, salario_final, status " &
              "FROM tb_salarios " &
              "WHERE nome LIKE '" & txt_buscar2.Text & "%'"

            rs = db.Execute(sql)
            dgv_salarios.Rows.Clear()

            Do While Not rs.EOF
                dgv_salarios.Rows.Add(
                cont,
                rs.Fields("nome").Value.ToString(),
                rs.Fields("competencia").Value.ToString(),
                rs.Fields("horas_trab").Value.ToString(),
                rs.Fields("valor_hora").Value.ToString(),
                rs.Fields("salario_final").Value.ToString(),
                rs.Fields("status").Value.ToString()
            )
                cont += 1
                rs.MoveNext()
            Loop
        Catch ex As Exception
            MsgBox("Erro ao carregar: " & ex.Message, "Aviso")
        End Try
    End Sub

    Private Sub txt_buscar_DoubleClick(sender As Object, e As EventArgs) Handles txt_buscar.DoubleClick
        txt_buscar.Clear()
        carregar_dadosSalarios()
    End Sub

    Private Sub txt_buscar2_DoubleClick(sender As Object, e As EventArgs) Handles txt_buscar2.DoubleClick
        txt_buscar2.Clear()
        carregar_dadosSalarios()
    End Sub

    Private Sub dgv_salarios_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgv_salarios.CellFormatting

        Const NOME_COLUNA_STATUS As String = "Status"

        Dim dgv As DataGridView = CType(sender, DataGridView)

        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then

            If dgv.Columns(e.ColumnIndex).Name = NOME_COLUNA_STATUS Then

                If dgv.Rows(e.RowIndex).Cells(NOME_COLUNA_STATUS).Value Is Nothing Then Exit Sub

                Dim status As String = dgv.Rows(e.RowIndex).Cells(NOME_COLUNA_STATUS).Value.ToString().ToLower()

                Select Case status
                    Case "pago"
                        e.CellStyle.BackColor = Color.LightGreen
                        e.CellStyle.ForeColor = Color.DarkGreen

                    Case "a pagar"
                        e.CellStyle.BackColor = Color.LightSkyBlue
                        e.CellStyle.ForeColor = Color.DarkBlue
                End Select
            End If
        End If
    End Sub

    Private Sub dgv_salarios_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_salarios.CellDoubleClick
        Const COLUNA_ID_FUNCIONARIO As Integer = 0
        Const NOME_COLUNA_COMPETENCIA As String = "competencia"
        Const NOME_COLUNA_STATUS As String = "Status"
        Const NOME_CHAVE_PRIMARIA_DB As String = "id_funcionario"

        If e.RowIndex < 0 Then Exit Sub

        Dim dgv As DataGridView = CType(sender, DataGridView)
        Dim currentRow As DataGridViewRow = dgv.Rows(e.RowIndex)

        If dgv.Columns(e.ColumnIndex).Name <> NOME_COLUNA_STATUS Then Exit Sub

        Dim idFuncionario As Integer = CInt(currentRow.Cells(COLUNA_ID_FUNCIONARIO).Value)
        Dim competenciaRegistro As String = currentRow.Cells(NOME_COLUNA_COMPETENCIA).Value.ToString()
        Dim currentStatus As String = currentRow.Cells(NOME_COLUNA_STATUS).Value.ToString().ToLower()

        If currentStatus = "a pagar" Then

            Try
                Dim novoStatus As String = "PAGO"

                sql = $"UPDATE tb_salarios SET status = '{novoStatus}' " &
                  $"WHERE {NOME_CHAVE_PRIMARIA_DB} = '{idFuncionario}' AND competencia = '{competenciaRegistro}'"
                db.Execute(sql)

                currentRow.Cells(NOME_COLUNA_STATUS).Value = "PAGO"
                dgv.InvalidateRow(e.RowIndex)

                MsgBox($"Salário de ({competenciaRegistro}) marcado como 'Pago'!", MsgBoxStyle.Information)

            Catch ex As Exception
                MsgBox($"Erro ao marcar como pago. Detalhes: {ex.Message}", MsgBoxStyle.Critical)
            End Try

        ElseIf currentStatus = "pago" Then
            MsgBox("Este salário já está 'Pago'.", MsgBoxStyle.Information)
        End If
    End Sub
End Class