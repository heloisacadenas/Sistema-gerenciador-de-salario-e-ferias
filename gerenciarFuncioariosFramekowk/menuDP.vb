Public Class menuDP

    Private Sub GunaButton1_Click(sender As Object, e As EventArgs) Handles GunaButton1.Click
        cadastroFuncionarios_dp.Show()
    End Sub

    Private Sub GunaButton2_Click(sender As Object, e As EventArgs) Handles GunaButton2.Click
        visualizarFuncionarios_dp.Show()
    End Sub

    Private Sub GunaButton3_Click(sender As Object, e As EventArgs) Handles GunaButton3.Click
        visualizarFeriasDPnova.Show()

    End Sub

    Private Sub menuDP_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        formularioLogin.Hide()

    End Sub

    Private Sub btn_sair_Click_1(sender As Object, e As EventArgs)
        Application.Exit()
    End Sub

    Private Sub GunaButton5_Click(sender As Object, e As EventArgs) Handles GunaButton5.Click
        calculoFerias.Show()
    End Sub

    Private Sub menuDP_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        PanelCentral.Width = Me.ClientSize.Width * 0.5
        PanelCentral.Height = Me.ClientSize.Height * 0.7
        PanelEsquerdo.Dock = DockStyle.Left
        PanelEsquerdo.Width = Me.ClientSize.Width * 0.5
        PanelCentral.Left = 780
        PanelCentral.Top = 200

        txt_bem_vindo.Font = New Font("Heavitas", 24)
        txt_respo.Font = New Font("Heavitas", 8)
        logo.Left = (PanelEsquerdo.Width - logo.Width) \ 2
        logo.Top = 200

        btn_voltar.Left = 300
        btn_voltar.Top = 420

    End Sub

    Private Sub btn_voltar_Click(sender As Object, e As EventArgs) Handles btn_voltar.Click
        formularioLogin.Show()
        Me.Hide()
    End Sub
End Class
