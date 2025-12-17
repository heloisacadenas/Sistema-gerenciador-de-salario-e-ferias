Public Class visualizarFeriasDPnova

    Private Sub visualizarFeriasDPnova_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        menuDP.Hide()
        conectar_banco()
        Carregar_dadosFerias()
    End Sub

    Private Sub visualizarFeriasDPnova_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        PanelCima.Dock = DockStyle.Right
        PanelCima.Width = Me.ClientSize.Width * 0.42
        visualizarfuncionarios.Font = New Font("Heavitas", 14)
        visualizarfuncionarios.Left = (Me.ClientSize.Width - visualizarfuncionarios.Width) \ 2

        dgv_ferias.Width = Me.ClientSize.Width * 0.6
        dgv_ferias.Height = Me.ClientSize.Height * 0.9

        logo.Left = (PanelCima.Width - logo.Width) \ 2
        logo.Top = 50
        btn_voltar.Left = 50
        btn_voltar.Top = logo.Bottom + 150
        visualizarfuncionarios.Left = (PanelCima.Width - visualizarfuncionarios.Width) \ 2
    End Sub

    Private Sub btn_voltar_Click(sender As Object, e As EventArgs) Handles btn_voltar.Click
        menuDP.Show()
        Me.Hide()
    End Sub

    Private Sub dgv_ferias_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgv_ferias.CellFormatting

        Const NOME_COLUNA_STATUS As String = "status"
        Dim dgv As DataGridView = CType(sender, DataGridView)

        If e.RowIndex >= 0 AndAlso dgv.Rows(e.RowIndex).Cells(NOME_COLUNA_STATUS).Value IsNot Nothing Then

            If dgv.Columns(e.ColumnIndex).Name = NOME_COLUNA_STATUS Then

                Dim status As String = dgv.Rows(e.RowIndex).Cells(NOME_COLUNA_STATUS).Value.ToString()


                Select Case status
                    Case "Concluídas"
                        e.CellStyle.BackColor = Color.LightGreen
                        e.CellStyle.ForeColor = Color.DarkGreen

                    Case "Em andamento"
                        e.CellStyle.BackColor = Color.LightYellow
                        e.CellStyle.ForeColor = Color.Black

                    Case "Programadas"
                        e.CellStyle.BackColor = Color.LightSkyBlue
                        e.CellStyle.ForeColor = Color.DarkBlue

                    Case Else
                        e.CellStyle.BackColor = Color.White
                        e.CellStyle.ForeColor = Color.Black
                End Select
            End If
        End If
    End Sub
End Class