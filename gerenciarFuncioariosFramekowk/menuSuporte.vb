Public Class menuSuporte
    Private Sub menuSuporte_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        PanelEsquerdo.Width = Me.ClientSize.Width * 0.5
        PanelEsquerdo.Height = Me.ClientSize.Height
        PanelEsquerdo.Left = 0
        PanelEsquerdo.Top = 0

        txt_bem_vindo.Left = 860
        txt_bem_vindo.Top = 200
        txt_titulo.Left = 890
        txt_titulo.Top = txt_bem_vindo.Bottom + 12
        btn_cadastroCredencial.Left = 870
        btn_cadastroCredencial.Top = txt_bem_vindo.Bottom + 90
        btn_voltar.Left = 895
        btn_voltar.Top = btn_cadastroCredencial.Bottom + 30
        txt_bem_vindo.Font = New Font("Heavitas", 24)
        txt_titulo.Font = New Font("Heavitas", 9)

        logo.Left = 50
        logo.Top = 120
    End Sub
    Private Sub btn_cadastroCredencial_Click_1(sender As Object, e As EventArgs) Handles btn_cadastroCredencial.Click
        cadastroSuporte.Show()
    End Sub

    Private Sub btn_voltar_Click(sender As Object, e As EventArgs) Handles btn_voltar.Click
        formularioLogin.Show()
        Me.Close()
    End Sub

    Private Sub menuSuporte_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
    End Sub
End Class