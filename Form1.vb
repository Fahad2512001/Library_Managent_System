Public Class Form1
    Dim BookLoan As Short



    Private Sub LibraryBookBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles LibraryBookBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.LibraryBookBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.FYP_DBDataSet)

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'FYP_DBDataSet.LibraryBook' table. You can move, or remove it, as needed.
        Me.LibraryBookTableAdapter.Fill(Me.FYP_DBDataSet.LibraryBook)
        txtCurrentDate.Text = Today
        txtDateBorrowed.Text = Today
        cmbSearch.Items.Add("BookID")
        cmbSearch.Items.Add("BookTitle")
        cmbSearch.Items.Add("Author")


    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btBorrowed.Click
        Dim BookDueDate As Date
        txtCurrentDate.Text = Today
        txtDateBorrowed.Text = Today
        Select Case NumericUpDown1.Value
            Case 0
                BookLoan = 1
            Case 1
                BookLoan = 3
            Case 2
                BookLoan = 5
            Case 3
                BookLoan = 10
            Case 4
                BookLoan = 15
            Case 5
                BookLoan = 20
            Case 6
                BookLoan = 25
            Case 7
                BookLoan = 30
        End Select
        BookDueDate = Today.AddDays(BookLoan)
        txtDateDueBack.Text = Format(BookDueDate, "dddd dd MMMM yyyy")





    End Sub

    Private Sub btnDateReturned_Click(sender As Object, e As EventArgs) Handles btnDateReturned.Click
        Dim DateDueBack As Date

        Dim DaysOverDue As Short
        Dim FineRate As Decimal
        Dim Fine As Decimal
        DateDueBack = txtDateDueBack.Text

        DaysOverDue = DateDiff("d", DateDueBack, txtDateReturned.Text)
        '===============

        Select Case NumericUpDown1.Value
            Case 0
                BookLoan = 1
                FineRate = 2.0
            Case 1
                BookLoan = 3
                FineRate = 4.0
            Case 2
                BookLoan = 10
                FineRate = 5.0
            Case 3
                BookLoan = 30
                FineRate = 7.0
            Case 4
                BookLoan = 40
                FineRate = 8.0
            Case 5
                BookLoan = 10
                FineRate = 10.0
            Case 6
                BookLoan = 50
                FineRate = 12.0
            Case 7
                BookLoan = 60
                FineRate = 15.0
        End Select
        '===============
        If DaysOverDue <= 0 Then
            DaysOverDue = 0
        End If
        If DaysOverDue > 0 Then

            Fine = FineRate * DaysOverDue
        End If

        txtDaysOverdue.Text = DaysOverDue & "days overdue"
        txtLateReturnFine.Text = "Fine of" & Format(Fine, "Currency") & " to pay "

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim Library As String
        Library = cmbSearch.Text

        Select Case Library
            Case "BookID"
                Me.LibraryBookBindingSource.Filter = "BookID = '" & txtSearch.Text & "'"
            Case "BookTitle"
                Me.LibraryBookBindingSource.Filter = "BookTitle = '" & txtSearch.Text & "'"
            Case "Author"
                Me.LibraryBookBindingSource.Filter = "Author = '" & txtSearch.Text & "'"
        End Select


    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click

        Try
            Dim sqlconn As New OleDb.OleDbConnection
            Dim sqlquery As New OleDb.OleDbCommand
            Dim connString As String
            connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\FAHAD TAHIR\Desktop\Final Year Project\FYP DB.accdb"
            sqlconn.ConnectionString = connString
            sqlquery.Connection = sqlconn
            sqlconn.Open()
            sqlquery.CommandText = "INSERT INTO AfterBookReturned([ID], [BookID],[BookTitle], [Author], [RRP], [SellingPrice], [Title], [FirstName], [LastName], [Address1], [Address2], [PostCode], [CustomerID], [DateBorrowed], [DateReturned], [DateDueBack], [CurrentDate], [LateReturnFine], [Status], [DaysOverDue])VALUES(@ID, @BookID,@BookTitle, @Author, @RRP, @SellingPrice, @Title, @FirstName, @LastName, @Adress1, @Address2, @PostCode, @CustomerID, @DateBorrowed, @DateReturned, @DateDueBack, @CurrentDate,  @LateReturnFine, @Status, @DaysOverDue)"
            sqlquery.Parameters.AddWithValue("@ID", txtID.Text)
            sqlquery.Parameters.AddWithValue("@BookID", txtBookID.Text)
            sqlquery.Parameters.AddWithValue("@BookTitle", BookTitleTextBox.Text)
            sqlquery.Parameters.AddWithValue("@Author", AuthorTextBox.Text)
            sqlquery.Parameters.AddWithValue("@RRP", RRPTextBox.Text)
            sqlquery.Parameters.AddWithValue("@SellingPrice", SellingPriceTextBox.Text)
            sqlquery.Parameters.AddWithValue("@Title", TitleTextBox.Text)
            sqlquery.Parameters.AddWithValue("@FirstName", FirstNameTextBox.Text)
            sqlquery.Parameters.AddWithValue("@LastName", LastNameTextBox.Text)
            sqlquery.Parameters.AddWithValue("@Address1", Address1TextBox.Text)
            sqlquery.Parameters.AddWithValue("@Address2", Address2TextBox.Text)
            sqlquery.Parameters.AddWithValue("@PostCode", PostCodeTextBox.Text)
            sqlquery.Parameters.AddWithValue("@CustomerID", CustomerIDTextBox.Text)
            sqlquery.Parameters.AddWithValue("@DateBorrowed", txtDateBorrowed.Text)
            sqlquery.Parameters.AddWithValue("@DateReturned", txtDateReturned.Text)
            sqlquery.Parameters.AddWithValue("@DateDueBack", txtDateDueBack.Text)
            sqlquery.Parameters.AddWithValue("@DCurrentDate", txtCurrentDate.Text)
            sqlquery.Parameters.AddWithValue("@LateReturnFine", txtLateReturnFine.Text)
            sqlquery.Parameters.AddWithValue("@Status", txtstatus.Text)
            sqlquery.Parameters.AddWithValue("@DaysOverDue", txtDaysOverdue.Text)















            sqlquery.ExecuteNonQuery()
            sqlconn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        Try
            Dim sqlconn As New OleDb.OleDbConnection
            Dim sqlquery As New OleDb.OleDbCommand
            Dim connString As String
            connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\FAHAD TAHIR\Desktop\Final Year Project\FYP DB.accdb"
            sqlconn.ConnectionString = connString
            sqlquery.Connection = sqlconn
            sqlconn.Open()
            sqlquery.CommandText = "INSERT INTO LibraryBook([ID], [BookID],[BookTitle], [Author], [RRP], [SellingPrice], [Title], [FirstName], [LastName], [Address1], [Address2], [PostCode], [DOB], [CustomerID], [DateBorrowed], [DateReturned], [DateDueBack], [CurrentDate], [LateReturnFine], [Status], [DaysOverDue])VALUES(@ID, @BookID,@BookTitle, @Author, @RRP, @SellingPrice, @Title, @FirstName, @LastName, @Adress1, @Address2, @PostCode, @DOB, @CustomerID, @DateBorrowed, @DateReturned, @DateDueBack, @CurrentDate,  @LateReturnFine, @Status, @DaysOverDue)"
            sqlquery.Parameters.AddWithValue("@ID", txtID.Text)
            sqlquery.Parameters.AddWithValue("@BookID", txtBookID.Text)
            sqlquery.Parameters.AddWithValue("@BookTitle", BookTitleTextBox.Text)
            sqlquery.Parameters.AddWithValue("@Author", AuthorTextBox.Text)
            sqlquery.Parameters.AddWithValue("@RRP", RRPTextBox.Text)
            sqlquery.Parameters.AddWithValue("@SellingPrice", SellingPriceTextBox.Text)
            sqlquery.Parameters.AddWithValue("@Title", TitleTextBox.Text)
            sqlquery.Parameters.AddWithValue("@FirstName", FirstNameTextBox.Text)
            sqlquery.Parameters.AddWithValue("@LastName", LastNameTextBox.Text)
            sqlquery.Parameters.AddWithValue("@Address1", Address1TextBox.Text)
            sqlquery.Parameters.AddWithValue("@Address2", Address2TextBox.Text)
            sqlquery.Parameters.AddWithValue("@PostCode", PostCodeTextBox.Text)
            sqlquery.Parameters.AddWithValue("@PDOB", DOBTextBox.Text)
            sqlquery.Parameters.AddWithValue("@CustomerID", CustomerIDTextBox.Text)
            sqlquery.Parameters.AddWithValue("@DateBorrowed", txtDateBorrowed.Text)
            sqlquery.Parameters.AddWithValue("@DateReturned", txtDateReturned.Text)
            sqlquery.Parameters.AddWithValue("@DateDueBack", txtDateDueBack.Text)
            sqlquery.Parameters.AddWithValue("@DCurrentDate", txtCurrentDate.Text)
            sqlquery.Parameters.AddWithValue("@LateReturnFine", txtLateReturnFine.Text)
            sqlquery.Parameters.AddWithValue("@Status", txtstatus.Text)
            sqlquery.Parameters.AddWithValue("@DaysOverDue", txtDaysOverdue.Text)


            sqlquery.ExecuteNonQuery()
            sqlconn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
        Form6.ShowDialog()

    End Sub

    Private Sub ListBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBox1.SelectedIndexChanged

    End Sub

    Private Sub Label8_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Form8.ShowDialog()

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles btnIssue.Click

        Try
            Dim sqlconn As New OleDb.OleDbConnection
            Dim sqlquery As New OleDb.OleDbCommand
            Dim connString As String
            connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\FAHAD TAHIR\Desktop\Final Year Project\FYP DB.accdb"
            sqlconn.ConnectionString = connString
            sqlquery.Connection = sqlconn
            sqlconn.Open()
            sqlquery.CommandText = "INSERT INTO BookBorrowed([ID], [BookID],[BookTitle], [Author], [RRP], [SellingPrice], [Title], [FirstName], [LastName], [Address1], [Address2], [DOB], [PostCode], [CustomerID], [DateBorrowed],  [DateDueBack], [CurrentDate])VALUES(@ID, @BookID,@BookTitle, @Author, @RRP, @SellingPrice, @Title, @FirstName, @LastName, @Adress1, @Address2, @DOB, @PostCode, @CustomerID, @DateBorrowed, @DateDueBack, @CurrentDate)"
            sqlquery.Parameters.AddWithValue("@ID", txtID.Text)
            sqlquery.Parameters.AddWithValue("@BookID", txtBookID.Text)
            sqlquery.Parameters.AddWithValue("@BookTitle", BookTitleTextBox.Text)
            sqlquery.Parameters.AddWithValue("@Author", AuthorTextBox.Text)
            sqlquery.Parameters.AddWithValue("@RRP", RRPTextBox.Text)
            sqlquery.Parameters.AddWithValue("@SellingPrice", SellingPriceTextBox.Text)
            sqlquery.Parameters.AddWithValue("@Title", TitleTextBox.Text)
            sqlquery.Parameters.AddWithValue("@FirstName", FirstNameTextBox.Text)
            sqlquery.Parameters.AddWithValue("@LastName", LastNameTextBox.Text)
            sqlquery.Parameters.AddWithValue("@Address1", Address1TextBox.Text)
            sqlquery.Parameters.AddWithValue("@Address2", Address2TextBox.Text)
            sqlquery.Parameters.AddWithValue("@DOB", DOBTextBox.Text)
            sqlquery.Parameters.AddWithValue("@PostCode", PostCodeTextBox.Text)
            sqlquery.Parameters.AddWithValue("@CustomerID", CustomerIDTextBox.Text)
            sqlquery.Parameters.AddWithValue("@DateBorrowed", txtDateBorrowed.Text)
            sqlquery.Parameters.AddWithValue("@DateDueBack", txtDateDueBack.Text)
            sqlquery.Parameters.AddWithValue("@DCurrentDate", txtCurrentDate.Text)
















            sqlquery.ExecuteNonQuery()
            sqlconn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub Button4_Click_1(sender As Object, e As EventArgs) Handles Button4.Click
        Form9.ShowDialog()

    End Sub
End Class