Public Class Form5
    Private Sub BookRequestBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles BookRequestBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.BookRequestBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.FYP_DBDataSet3)

    End Sub

    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'FYP_DBDataSet4.BookRequest' table. You can move, or remove it, as needed.
        Me.BookRequestTableAdapter1.Fill(Me.FYP_DBDataSet4.BookRequest)
        'TODO: This line of code loads data into the 'FYP_DBDataSet3.BookRequest' table. You can move, or remove it, as needed.
        Me.BookRequestTableAdapter.Fill(Me.FYP_DBDataSet3.BookRequest)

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
            sqlquery.CommandText = "INSERT INTO BookRequest( [BookName], [BookAuthor], [ID], [FirstName], [LastName])VALUES( @BookName, @BookAuthor, @ID, @FirstName, @LastName)"
            sqlquery.Parameters.AddWithValue("@BookName", BookNameTextBox.Text)
            sqlquery.Parameters.AddWithValue("@BookAuthor", BookAuthorTextBox.Text)
            sqlquery.Parameters.AddWithValue("@BookPublisher", BookPublisherTextBox.Text)
            sqlquery.Parameters.AddWithValue("@FirstName", FirstNameTextBox.Text)
            sqlquery.Parameters.AddWithValue("@LastName", LastNameTextBox.Text)
















            sqlquery.ExecuteNonQuery()
            sqlconn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
End Class