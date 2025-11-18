Public Class Form6
    Private Sub LibraryBookBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles LibraryBookBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.LibraryBookBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.FYP_DBDataSet)

    End Sub

    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'FYP_DBDataSet.LibraryBook' table. You can move, or remove it, as needed.
        Me.LibraryBookTableAdapter.Fill(Me.FYP_DBDataSet.LibraryBook)

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim sqlconn As New OleDb.OleDbConnection
            Dim sqlquery As New OleDb.OleDbCommand
            Dim connString As String
            connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\FAHAD TAHIR\Desktop\Final Year Project\FYP DB.accdb"
            sqlconn.ConnectionString = connString
            sqlquery.Connection = sqlconn
            sqlconn.Open()
            sqlquery.CommandText = "INSERT INTO LibraryBook( [Title], [FirstName], [LastName], [Address1], [Address2], [PostCode], [DOB], [CustomerID])VALUES(@Title, @FirstName, @LastName, @Adress1, @Address2, @PostCode, @DOB, @CustomerID)"
            sqlquery.Parameters.AddWithValue("@Title", TitleTextBox.Text)
            sqlquery.Parameters.AddWithValue("@FirstName", FirstNameTextBox.Text)
            sqlquery.Parameters.AddWithValue("@LastName", LastNameTextBox.Text)
            sqlquery.Parameters.AddWithValue("@Address1", Address1TextBox.Text)
            sqlquery.Parameters.AddWithValue("@Address2", Address2TextBox.Text)
            sqlquery.Parameters.AddWithValue("@PostCode", PostCodeTextBox.Text)
            sqlquery.Parameters.AddWithValue("@DOB", DOBTextBox.Text)
            sqlquery.Parameters.AddWithValue("@CustomerID", CustomerIDTextBox.Text)


            sqlquery.ExecuteNonQuery()
            sqlconn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub CustomerIDLabel_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub CustomerIDTextBox_TextChanged(sender As Object, e As EventArgs) Handles CustomerIDTextBox.TextChanged

    End Sub

    Private Sub DOBLabel_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub DOBTextBox_TextChanged(sender As Object, e As EventArgs) Handles DOBTextBox.TextChanged

    End Sub

    Private Sub PostCodeLabel_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub PostCodeTextBox_TextChanged(sender As Object, e As EventArgs) Handles PostCodeTextBox.TextChanged

    End Sub

    Private Sub Address2Label_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Address2TextBox_TextChanged(sender As Object, e As EventArgs) Handles Address2TextBox.TextChanged

    End Sub

    Private Sub Address1Label_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Address1TextBox_TextChanged(sender As Object, e As EventArgs) Handles Address1TextBox.TextChanged

    End Sub

    Private Sub LastNameLabel_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub LastNameTextBox_TextChanged(sender As Object, e As EventArgs) Handles LastNameTextBox.TextChanged

    End Sub

    Private Sub FirstNameLabel_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub FirstNameTextBox_TextChanged(sender As Object, e As EventArgs) Handles FirstNameTextBox.TextChanged

    End Sub
End Class