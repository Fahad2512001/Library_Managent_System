Public Class Form4
    Private Sub BBookBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles BBookBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.BBookBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.FYP_DBDataSet1)

    End Sub

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'FYP_DBDataSet1.BBook' table. You can move, or remove it, as needed.
        Me.BBookTableAdapter.Fill(Me.FYP_DBDataSet1.BBook)

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Form7.ShowDialog()

    End Sub
End Class