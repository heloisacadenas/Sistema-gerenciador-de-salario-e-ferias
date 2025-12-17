Imports System.Data.Odbc
Imports System.Diagnostics.Eventing.Reader
Imports System.Runtime.Remoting.Channels
Imports System.Security.Cryptography

Module Module1
    Public db As New ADODB.Connection
    Public rs As New ADODB.Recordset
    Public diretorio, sql, aux_cpf, aux_usuario, resp, departamento As String
    Public cont As Integer
    Public dir_banco = Application.StartupPath & "\banco\cadastro.mdb"
    Public status As Integer
    Public salarioFinal As Double
    Public dataAdmissao, dataFerias As DateTime

    Sub Carregar_dadosUsuario()
        With visualizarFuncionarios_dp.dgv_funcionarios
            sql = "select * from tb_funcionarios order by nome asc"
            rs = db.Execute(sql)
            cont = 1
            .Rows.Clear()
            Do While rs.EOF = False
                .Rows.Add(cont, rs.Fields(1).Value, rs.Fields(2).Value, rs.Fields(3).Value, rs.Fields(4).Value, rs.Fields(5).Value, rs.Fields(6).Value, rs.Fields(7).Value, rs.Fields(9).Value, rs.Fields(10).Value)
                rs.MoveNext()
                cont = cont + 1
            Loop
        End With
    End Sub

    Sub Carregar_dadosFerias()
        With visualizarFeriasDPnova.dgv_ferias
            sql = "select * from tb_ferias order by nome asc"
            rs = db.Execute(sql)
            cont = 1
            .Rows.Clear()
            Do While rs.EOF = False
                .Rows.Add(cont, rs.Fields(0).Value, rs.Fields(3).Value, rs.Fields(4).Value, rs.Fields(5).Value)
                rs.MoveNext()
                cont = cont + 1
            Loop
        End With
    End Sub

    Sub carregar_dadosSalarios()
        With visualizarSalario_dr.dgv_salarios
            sql = "select * from tb_salarios"
            rs = db.Execute(sql)
            .Rows.Clear()
            Do While rs.EOF = False
                .Rows.Add(rs.Fields(8).Value, rs.Fields(0).Value, rs.Fields(3).Value, rs.Fields(4).Value, rs.Fields(5).Value, rs.Fields(6).Value, rs.Fields(7).Value)
                rs.MoveNext()
            Loop
        End With
    End Sub

    Sub conectar_banco()
        Try
            db = CreateObject("ADODB.Connection")
            db.Open("DRIVER={MySQL ODBC 3.51 Driver};SERVER=localhost;DATABASE=gerenciamentofuncionarios;UID=root;PWD=usbw;port=3307;option=3;")
        Catch ex As Exception
            MsgBox("Erro ao conectar!", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Erro")
        End Try
    End Sub
End Module
