Public Class Form9
    Private Sub BookBorrowedBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles BookBorrowedBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.BookBorrowedBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.FYP_DBDataSet6)

    End Sub

    Private Sub Form9_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'FYP_DBDataSet6.BookBorrowed' table. You can move, or remove it, as needed.
        Me.BookBorrowedTableAdapter.Fill(Me.FYP_DBDataSet6.BookBorrowed)

    End Sub
End Class