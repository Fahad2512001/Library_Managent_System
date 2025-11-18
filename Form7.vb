Public Class Form7
    Private Sub BookRequestBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles BookRequestBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.BookRequestBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.FYP_DBDataSet4)

    End Sub

    Private Sub Form7_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'FYP_DBDataSet4.BookRequest' table. You can move, or remove it, as needed.
        Me.BookRequestTableAdapter.Fill(Me.FYP_DBDataSet4.BookRequest)

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            Dim sqlconn As New OleDb.OleDbConnection
            Dim sqlquery As New OleDb.OleDbCommand
            Dim connString As String
            connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\FAHAD TAHIR\Desktop\Final Year Project\FYP DB.accdb"
            sqlconn.ConnectionString = connString
            sqlquery.Connection = sqlconn
            sqlconn.Open()
            sqlquery.CommandText = "INSERT INTO BookRequest( [BookName], [BookAuthor], [BookPublisher])VALUES( @BookName, @BookAuthor, @BookPublisher)"
            sqlquery.Parameters.AddWithValue("@BookName", BookNameTextBox.Text)
            sqlquery.Parameters.AddWithValue("@BookAuthor", BookAuthorTextBox.Text)
            sqlquery.Parameters.AddWithValue("@BookPublisher", BookPublisherTextBox.Text)


            sqlquery.ExecuteNonQuery()
            sqlconn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
End Class