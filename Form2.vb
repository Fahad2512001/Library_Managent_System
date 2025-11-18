Imports System.Data.OleDb
Public Class Form2
    Dim conn As New OleDbConnection
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        Dim conn As New OleDbConnection("Provider= Microsoft.ACE.OLEDB.12.0;Data Source= C:\Users\FAHAD TAHIR\Desktop\Final Year Project\FYP DB.accdb")
        Dim cmdlog As OleDbCommand = New OleDbCommand("select * from Login where [UserName]='" & txtUsername.Text & "'and [Password]='" & txtPassword.Text & "'", conn)
        conn.Open()
        Dim drlog As OleDbDataReader = cmdlog.ExecuteReader
        If (drlog.Read() = True) Then
            Me.Hide()
            Form1.Show()
            MsgBox("login successfully")
        Else
            MsgBox("login failed")
            conn.Close()
        End If
    End Sub
End Class