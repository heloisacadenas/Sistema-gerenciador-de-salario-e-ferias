Public Class menuDR

    Private Sub menuDR_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        formularioLogin.Hide()
    End Sub

    Private Sub btn_sair_Click(sender As Object, e As EventArgs)
        Application.Exit()
    End Sub

    Private Sub menuDR_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        PanelCentral.Width = Me.ClientSize.Width * 0.5
        PanelCentral.Height = Me.ClientSize.Height * 0.7
        PanelEsquerdo.Dock = DockStyle.Left
        PanelEsquerdo.Width = Me.ClientSize.Width * 0.5
        PanelCentral.Left = 780
        PanelCentral.Top = 200

        bemvindo.Top = 40
        bemvindo.Left = 100
        bemvindo.Font = New Font("Heavitas", 24)
        responsavel.Font = New Font("Heavitas", 8)
        responsavel.Left = 100
        logo.Top = 120
        logo.Left = (PanelEsquerdo.Width - logo.Width) \ 2
        btn_calcular_salarios.Left = responsavel.Left + 30
        btn_visualizar_salarios.Left = responsavel.Left + 30
        btn_voltar.Left = 300
        btn_voltar.Top = btn_visualizar_salarios.Bottom + 200

    End Sub

    Private Sub btn_voltar_Click(sender As Object, e As EventArgs) Handles btn_voltar.Click
        formularioLogin.Show()
        Me.Close()
    End Sub

    Private Sub btn_calcular_salarios_Click(sender As Object, e As EventArgs) Handles btn_calcular_salarios.Click
        calculoSalarios_dr.Show()
        Me.Hide()
    End Sub

    Private Sub btn_visualizar_salarios_Click(sender As Object, e As EventArgs) Handles btn_visualizar_salarios.Click
        visualizarSalario_dr.Show()
        Me.Hide()
    End Sub
End Class