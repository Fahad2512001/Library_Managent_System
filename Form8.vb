Public Class Form8
    Private Sub AfterBookReturnedBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles AfterBookReturnedBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.AfterBookReturnedBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.FYP_DBDataSet5)

    End Sub

    Private Sub Form8_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'FYP_DBDataSet5.AfterBookReturned' table. You can move, or remove it, as needed.
        Me.AfterBookReturnedTableAdapter.Fill(Me.FYP_DBDataSet5.AfterBookReturned)

    End Sub
End Class