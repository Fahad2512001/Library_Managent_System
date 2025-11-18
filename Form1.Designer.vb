<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim Label6 As System.Windows.Forms.Label
        Dim DateBorrowedLabel As System.Windows.Forms.Label
        Dim DateReturnedLabel As System.Windows.Forms.Label
        Dim DateDueBackLabel As System.Windows.Forms.Label
        Dim Label5 As System.Windows.Forms.Label
        Dim lblTime As System.Windows.Forms.Label
        Dim Label4 As System.Windows.Forms.Label
        Dim Label3 As System.Windows.Forms.Label
        Dim Label2 As System.Windows.Forms.Label
        Dim Label1 As System.Windows.Forms.Label
        Dim IDLabel As System.Windows.Forms.Label
        Dim BookIDLabel As System.Windows.Forms.Label
        Dim BookTitleLabel As System.Windows.Forms.Label
        Dim AuthorLabel As System.Windows.Forms.Label
        Dim RRPLabel As System.Windows.Forms.Label
        Dim SellingPriceLabel As System.Windows.Forms.Label
        Dim TitleLabel As System.Windows.Forms.Label
        Dim FirstNameLabel As System.Windows.Forms.Label
        Dim LastNameLabel As System.Windows.Forms.Label
        Dim Address1Label As System.Windows.Forms.Label
        Dim Address2Label As System.Windows.Forms.Label
        Dim PostCodeLabel As System.Windows.Forms.Label
        Dim DOBLabel As System.Windows.Forms.Label
        Dim CustomerIDLabel As System.Windows.Forms.Label
        Dim Label8 As System.Windows.Forms.Label
        Dim Lable As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.FYP_DBDataSet = New Final_Year_Project.FYP_DBDataSet()
        Me.LibraryBookBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LibraryBookTableAdapter = New Final_Year_Project.FYP_DBDataSetTableAdapters.LibraryBookTableAdapter()
        Me.TableAdapterManager = New Final_Year_Project.FYP_DBDataSetTableAdapters.TableAdapterManager()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.txtLateReturnFine = New System.Windows.Forms.TextBox()
        Me.NumericUpDown1 = New System.Windows.Forms.NumericUpDown()
        Me.btnDateReturned = New System.Windows.Forms.Button()
        Me.btBorrowed = New System.Windows.Forms.Button()
        Me.txtDateBorrowed = New System.Windows.Forms.TextBox()
        Me.txtDateReturned = New System.Windows.Forms.TextBox()
        Me.txtDateDueBack = New System.Windows.Forms.TextBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.cmbSearch = New System.Windows.Forms.ComboBox()
        Me.txtCurrentDate = New System.Windows.Forms.TextBox()
        Me.ListBox1 = New System.Windows.Forms.ListBox()
        Me.txtID = New System.Windows.Forms.TextBox()
        Me.txtBookID = New System.Windows.Forms.TextBox()
        Me.BookTitleTextBox = New System.Windows.Forms.TextBox()
        Me.AuthorTextBox = New System.Windows.Forms.TextBox()
        Me.RRPTextBox = New System.Windows.Forms.TextBox()
        Me.SellingPriceTextBox = New System.Windows.Forms.TextBox()
        Me.TitleTextBox = New System.Windows.Forms.TextBox()
        Me.FirstNameTextBox = New System.Windows.Forms.TextBox()
        Me.LastNameTextBox = New System.Windows.Forms.TextBox()
        Me.Address1TextBox = New System.Windows.Forms.TextBox()
        Me.Address2TextBox = New System.Windows.Forms.TextBox()
        Me.PostCodeTextBox = New System.Windows.Forms.TextBox()
        Me.CustomerIDTextBox = New System.Windows.Forms.TextBox()
        Me.LibraryBookBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorDeleteItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.LibraryBookBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.LibraryBookDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn21 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.DOBTextBox = New System.Windows.Forms.TextBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.txtstatus = New System.Windows.Forms.TextBox()
        Me.txtDaysOverdue = New System.Windows.Forms.TextBox()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.btnIssue = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Label6 = New System.Windows.Forms.Label()
        DateBorrowedLabel = New System.Windows.Forms.Label()
        DateReturnedLabel = New System.Windows.Forms.Label()
        DateDueBackLabel = New System.Windows.Forms.Label()
        Label5 = New System.Windows.Forms.Label()
        lblTime = New System.Windows.Forms.Label()
        Label4 = New System.Windows.Forms.Label()
        Label3 = New System.Windows.Forms.Label()
        Label2 = New System.Windows.Forms.Label()
        Label1 = New System.Windows.Forms.Label()
        IDLabel = New System.Windows.Forms.Label()
        BookIDLabel = New System.Windows.Forms.Label()
        BookTitleLabel = New System.Windows.Forms.Label()
        AuthorLabel = New System.Windows.Forms.Label()
        RRPLabel = New System.Windows.Forms.Label()
        SellingPriceLabel = New System.Windows.Forms.Label()
        TitleLabel = New System.Windows.Forms.Label()
        FirstNameLabel = New System.Windows.Forms.Label()
        LastNameLabel = New System.Windows.Forms.Label()
        Address1Label = New System.Windows.Forms.Label()
        Address2Label = New System.Windows.Forms.Label()
        PostCodeLabel = New System.Windows.Forms.Label()
        DOBLabel = New System.Windows.Forms.Label()
        CustomerIDLabel = New System.Windows.Forms.Label()
        Label8 = New System.Windows.Forms.Label()
        Lable = New System.Windows.Forms.Label()
        CType(Me.FYP_DBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LibraryBookBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NumericUpDown1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LibraryBookBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.LibraryBookBindingNavigator.SuspendLayout()
        CType(Me.LibraryBookDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label6
        '
        Label6.AutoSize = True
        Label6.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Label6.Location = New System.Drawing.Point(644, 281)
        Label6.Name = "Label6"
        Label6.Size = New System.Drawing.Size(137, 18)
        Label6.TabIndex = 124
        Label6.Text = "Late Return Fine:"
        '
        'DateBorrowedLabel
        '
        DateBorrowedLabel.AutoSize = True
        DateBorrowedLabel.BackColor = System.Drawing.SystemColors.ControlDarkDark
        DateBorrowedLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DateBorrowedLabel.Location = New System.Drawing.Point(644, 207)
        DateBorrowedLabel.Name = "DateBorrowedLabel"
        DateBorrowedLabel.Size = New System.Drawing.Size(126, 18)
        DateBorrowedLabel.TabIndex = 113
        DateBorrowedLabel.Text = "Date Borrowed:"
        '
        'DateReturnedLabel
        '
        DateReturnedLabel.AutoSize = True
        DateReturnedLabel.BackColor = System.Drawing.SystemColors.ControlDarkDark
        DateReturnedLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DateReturnedLabel.Location = New System.Drawing.Point(655, 259)
        DateReturnedLabel.Name = "DateReturnedLabel"
        DateReturnedLabel.Size = New System.Drawing.Size(121, 18)
        DateReturnedLabel.TabIndex = 115
        DateReturnedLabel.Text = "Date Returned:"
        '
        'DateDueBackLabel
        '
        DateDueBackLabel.AutoSize = True
        DateDueBackLabel.BackColor = System.Drawing.SystemColors.ControlDarkDark
        DateDueBackLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DateDueBackLabel.Location = New System.Drawing.Point(650, 233)
        DateDueBackLabel.Name = "DateDueBackLabel"
        DateDueBackLabel.Size = New System.Drawing.Size(126, 18)
        DateDueBackLabel.TabIndex = 117
        DateDueBackLabel.Text = "Date Due Back:"
        '
        'Label5
        '
        Label5.AutoSize = True
        Label5.BackColor = System.Drawing.SystemColors.ButtonFace
        Label5.Location = New System.Drawing.Point(534, 7)
        Label5.Name = "Label5"
        Label5.Size = New System.Drawing.Size(70, 13)
        Label5.TabIndex = 109
        Label5.Text = "Current Date:"
        '
        'lblTime
        '
        lblTime.AutoSize = True
        lblTime.BackColor = System.Drawing.SystemColors.ControlDarkDark
        lblTime.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        lblTime.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        lblTime.Location = New System.Drawing.Point(956, 175)
        lblTime.Name = "lblTime"
        lblTime.Size = New System.Drawing.Size(0, 20)
        lblTime.TabIndex = 107
        '
        'Label4
        '
        Label4.AutoSize = True
        Label4.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Label4.ForeColor = System.Drawing.SystemColors.Control
        Label4.Location = New System.Drawing.Point(4, 179)
        Label4.Name = "Label4"
        Label4.Size = New System.Drawing.Size(176, 25)
        Label4.TabIndex = 106
        Label4.Text = "Library Member"
        '
        'Label3
        '
        Label3.AutoSize = True
        Label3.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Label3.Location = New System.Drawing.Point(658, 171)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(165, 24)
        Label3.TabIndex = 105
        Label3.Text = "Library Loan Info"
        '
        'Label2
        '
        Label2.AutoSize = True
        Label2.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Label2.Location = New System.Drawing.Point(354, 172)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(135, 24)
        Label2.TabIndex = 104
        Label2.Text = "Books Details"
        '
        'Label1
        '
        Label1.AutoSize = True
        Label1.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Label1.Location = New System.Drawing.Point(312, 28)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(527, 46)
        Label1.TabIndex = 103
        Label1.Text = "Library Management System" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'IDLabel
        '
        IDLabel.AutoSize = True
        IDLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        IDLabel.Location = New System.Drawing.Point(373, 207)
        IDLabel.Name = "IDLabel"
        IDLabel.Size = New System.Drawing.Size(29, 18)
        IDLabel.TabIndex = 74
        IDLabel.Text = "ID:"
        '
        'BookIDLabel
        '
        BookIDLabel.AutoSize = True
        BookIDLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        BookIDLabel.Location = New System.Drawing.Point(338, 231)
        BookIDLabel.Name = "BookIDLabel"
        BookIDLabel.Size = New System.Drawing.Size(74, 18)
        BookIDLabel.TabIndex = 76
        BookIDLabel.Text = "Book ID:"
        '
        'BookTitleLabel
        '
        BookTitleLabel.AutoSize = True
        BookTitleLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        BookTitleLabel.Location = New System.Drawing.Point(323, 260)
        BookTitleLabel.Name = "BookTitleLabel"
        BookTitleLabel.Size = New System.Drawing.Size(90, 18)
        BookTitleLabel.TabIndex = 78
        BookTitleLabel.Text = "Book Title:"
        '
        'AuthorLabel
        '
        AuthorLabel.AutoSize = True
        AuthorLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        AuthorLabel.Location = New System.Drawing.Point(338, 280)
        AuthorLabel.Name = "AuthorLabel"
        AuthorLabel.Size = New System.Drawing.Size(62, 18)
        AuthorLabel.TabIndex = 80
        AuthorLabel.Text = "Author:"
        '
        'RRPLabel
        '
        RRPLabel.AutoSize = True
        RRPLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        RRPLabel.Location = New System.Drawing.Point(355, 310)
        RRPLabel.Name = "RRPLabel"
        RRPLabel.Size = New System.Drawing.Size(48, 18)
        RRPLabel.TabIndex = 82
        RRPLabel.Text = "RRP:"
        '
        'SellingPriceLabel
        '
        SellingPriceLabel.AutoSize = True
        SellingPriceLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        SellingPriceLabel.Location = New System.Drawing.Point(323, 343)
        SellingPriceLabel.Name = "SellingPriceLabel"
        SellingPriceLabel.Size = New System.Drawing.Size(107, 18)
        SellingPriceLabel.TabIndex = 84
        SellingPriceLabel.Text = "Selling Price:"
        '
        'TitleLabel
        '
        TitleLabel.AutoSize = True
        TitleLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        TitleLabel.Location = New System.Drawing.Point(33, 239)
        TitleLabel.Name = "TitleLabel"
        TitleLabel.Size = New System.Drawing.Size(45, 18)
        TitleLabel.TabIndex = 86
        TitleLabel.Text = "Title:"
        '
        'FirstNameLabel
        '
        FirstNameLabel.AutoSize = True
        FirstNameLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        FirstNameLabel.Location = New System.Drawing.Point(4, 265)
        FirstNameLabel.Name = "FirstNameLabel"
        FirstNameLabel.Size = New System.Drawing.Size(96, 18)
        FirstNameLabel.TabIndex = 88
        FirstNameLabel.Text = "First Name:"
        '
        'LastNameLabel
        '
        LastNameLabel.AutoSize = True
        LastNameLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        LastNameLabel.Location = New System.Drawing.Point(4, 291)
        LastNameLabel.Name = "LastNameLabel"
        LastNameLabel.Size = New System.Drawing.Size(94, 18)
        LastNameLabel.TabIndex = 90
        LastNameLabel.Text = "Last Name:"
        '
        'Address1Label
        '
        Address1Label.AutoSize = True
        Address1Label.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Address1Label.Location = New System.Drawing.Point(4, 317)
        Address1Label.Name = "Address1Label"
        Address1Label.Size = New System.Drawing.Size(83, 18)
        Address1Label.TabIndex = 92
        Address1Label.Text = "Address1:"
        '
        'Address2Label
        '
        Address2Label.AutoSize = True
        Address2Label.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Address2Label.Location = New System.Drawing.Point(4, 343)
        Address2Label.Name = "Address2Label"
        Address2Label.Size = New System.Drawing.Size(83, 18)
        Address2Label.TabIndex = 94
        Address2Label.Text = "Address2:"
        '
        'PostCodeLabel
        '
        PostCodeLabel.AutoSize = True
        PostCodeLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        PostCodeLabel.Location = New System.Drawing.Point(4, 369)
        PostCodeLabel.Name = "PostCodeLabel"
        PostCodeLabel.Size = New System.Drawing.Size(93, 18)
        PostCodeLabel.TabIndex = 96
        PostCodeLabel.Text = "Post Code:"
        '
        'DOBLabel
        '
        DOBLabel.AutoSize = True
        DOBLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DOBLabel.Location = New System.Drawing.Point(29, 398)
        DOBLabel.Name = "DOBLabel"
        DOBLabel.Size = New System.Drawing.Size(49, 18)
        DOBLabel.TabIndex = 98
        DOBLabel.Text = "DOB:"
        '
        'CustomerIDLabel
        '
        CustomerIDLabel.AutoSize = True
        CustomerIDLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        CustomerIDLabel.Location = New System.Drawing.Point(4, 213)
        CustomerIDLabel.Name = "CustomerIDLabel"
        CustomerIDLabel.Size = New System.Drawing.Size(108, 18)
        CustomerIDLabel.TabIndex = 100
        CustomerIDLabel.Text = "Customer ID:"
        '
        'Label8
        '
        Label8.AutoSize = True
        Label8.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Label8.Location = New System.Drawing.Point(686, 312)
        Label8.Name = "Label8"
        Label8.Size = New System.Drawing.Size(61, 18)
        Label8.TabIndex = 137
        Label8.Text = "Status:"
        AddHandler Label8.Click, AddressOf Me.Label8_Click
        '
        'Lable
        '
        Lable.AutoSize = True
        Lable.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Lable.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Lable.Location = New System.Drawing.Point(654, 339)
        Lable.Name = "Lable"
        Lable.Size = New System.Drawing.Size(127, 18)
        Lable.TabIndex = 139
        Lable.Text = "Days Over Due:"
        '
        'FYP_DBDataSet
        '
        Me.FYP_DBDataSet.DataSetName = "FYP_DBDataSet"
        Me.FYP_DBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'LibraryBookBindingSource
        '
        Me.LibraryBookBindingSource.DataMember = "LibraryBook"
        Me.LibraryBookBindingSource.DataSource = Me.FYP_DBDataSet
        '
        'LibraryBookTableAdapter
        '
        Me.LibraryBookTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.LibraryBookTableAdapter = Me.LibraryBookTableAdapter
        Me.TableAdapterManager.UpdateOrder = Final_Year_Project.FYP_DBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(811, 4)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(145, 20)
        Me.txtSearch.TabIndex = 127
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(421, 384)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(168, 23)
        Me.Button1.TabIndex = 126
        Me.Button1.Text = "Add To DataBase"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'txtLateReturnFine
        '
        Me.txtLateReturnFine.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "LateReturnFine", True))
        Me.txtLateReturnFine.Location = New System.Drawing.Point(792, 283)
        Me.txtLateReturnFine.Name = "txtLateReturnFine"
        Me.txtLateReturnFine.Size = New System.Drawing.Size(200, 20)
        Me.txtLateReturnFine.TabIndex = 123
        '
        'NumericUpDown1
        '
        Me.NumericUpDown1.Location = New System.Drawing.Point(689, 371)
        Me.NumericUpDown1.Name = "NumericUpDown1"
        Me.NumericUpDown1.Size = New System.Drawing.Size(122, 20)
        Me.NumericUpDown1.TabIndex = 122
        '
        'btnDateReturned
        '
        Me.btnDateReturned.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDateReturned.Location = New System.Drawing.Point(837, 397)
        Me.btnDateReturned.Name = "btnDateReturned"
        Me.btnDateReturned.Size = New System.Drawing.Size(119, 23)
        Me.btnDateReturned.TabIndex = 121
        Me.btnDateReturned.Text = "Date Returned"
        Me.btnDateReturned.UseVisualStyleBackColor = True
        '
        'btBorrowed
        '
        Me.btBorrowed.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btBorrowed.Location = New System.Drawing.Point(837, 368)
        Me.btBorrowed.Name = "btBorrowed"
        Me.btBorrowed.Size = New System.Drawing.Size(119, 23)
        Me.btBorrowed.TabIndex = 120
        Me.btBorrowed.Text = "Borrowed"
        Me.btBorrowed.UseVisualStyleBackColor = True
        '
        'txtDateBorrowed
        '
        Me.txtDateBorrowed.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "DateBorrowed", True))
        Me.txtDateBorrowed.Location = New System.Drawing.Point(792, 207)
        Me.txtDateBorrowed.Name = "txtDateBorrowed"
        Me.txtDateBorrowed.Size = New System.Drawing.Size(200, 20)
        Me.txtDateBorrowed.TabIndex = 114
        '
        'txtDateReturned
        '
        Me.txtDateReturned.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "DateReturned", True))
        Me.txtDateReturned.Location = New System.Drawing.Point(792, 257)
        Me.txtDateReturned.Name = "txtDateReturned"
        Me.txtDateReturned.Size = New System.Drawing.Size(200, 20)
        Me.txtDateReturned.TabIndex = 116
        '
        'txtDateDueBack
        '
        Me.txtDateDueBack.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "DateDueBack", True))
        Me.txtDateDueBack.Location = New System.Drawing.Point(792, 233)
        Me.txtDateDueBack.Name = "txtDateDueBack"
        Me.txtDateDueBack.Size = New System.Drawing.Size(200, 20)
        Me.txtDateDueBack.TabIndex = 118
        '
        'btnSearch
        '
        Me.btnSearch.Location = New System.Drawing.Point(1148, 2)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(75, 23)
        Me.btnSearch.TabIndex = 112
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'cmbSearch
        '
        Me.cmbSearch.FormattingEnabled = True
        Me.cmbSearch.Location = New System.Drawing.Point(960, 3)
        Me.cmbSearch.Name = "cmbSearch"
        Me.cmbSearch.Size = New System.Drawing.Size(183, 21)
        Me.cmbSearch.TabIndex = 111
        '
        'txtCurrentDate
        '
        Me.txtCurrentDate.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "CurrentDate", True))
        Me.txtCurrentDate.Location = New System.Drawing.Point(605, 2)
        Me.txtCurrentDate.Name = "txtCurrentDate"
        Me.txtCurrentDate.Size = New System.Drawing.Size(200, 20)
        Me.txtCurrentDate.TabIndex = 110
        '
        'ListBox1
        '
        Me.ListBox1.DataSource = Me.LibraryBookBindingSource
        Me.ListBox1.DisplayMember = "BookTitle"
        Me.ListBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListBox1.FormattingEnabled = True
        Me.ListBox1.ItemHeight = 20
        Me.ListBox1.Location = New System.Drawing.Point(998, 69)
        Me.ListBox1.Name = "ListBox1"
        Me.ListBox1.Size = New System.Drawing.Size(201, 344)
        Me.ListBox1.TabIndex = 102
        '
        'txtID
        '
        Me.txtID.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "ID", True))
        Me.txtID.Location = New System.Drawing.Point(421, 203)
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(200, 20)
        Me.txtID.TabIndex = 75
        '
        'txtBookID
        '
        Me.txtBookID.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "BookID", True))
        Me.txtBookID.Location = New System.Drawing.Point(421, 233)
        Me.txtBookID.Name = "txtBookID"
        Me.txtBookID.Size = New System.Drawing.Size(200, 20)
        Me.txtBookID.TabIndex = 77
        '
        'BookTitleTextBox
        '
        Me.BookTitleTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "BookTitle", True))
        Me.BookTitleTextBox.Location = New System.Drawing.Point(421, 259)
        Me.BookTitleTextBox.Name = "BookTitleTextBox"
        Me.BookTitleTextBox.Size = New System.Drawing.Size(200, 20)
        Me.BookTitleTextBox.TabIndex = 79
        '
        'AuthorTextBox
        '
        Me.AuthorTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "Author", True))
        Me.AuthorTextBox.Location = New System.Drawing.Point(421, 281)
        Me.AuthorTextBox.Name = "AuthorTextBox"
        Me.AuthorTextBox.Size = New System.Drawing.Size(200, 20)
        Me.AuthorTextBox.TabIndex = 81
        '
        'RRPTextBox
        '
        Me.RRPTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "RRP", True))
        Me.RRPTextBox.Location = New System.Drawing.Point(421, 310)
        Me.RRPTextBox.Name = "RRPTextBox"
        Me.RRPTextBox.Size = New System.Drawing.Size(200, 20)
        Me.RRPTextBox.TabIndex = 83
        '
        'SellingPriceTextBox
        '
        Me.SellingPriceTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "SellingPrice", True))
        Me.SellingPriceTextBox.Location = New System.Drawing.Point(442, 343)
        Me.SellingPriceTextBox.Name = "SellingPriceTextBox"
        Me.SellingPriceTextBox.Size = New System.Drawing.Size(161, 20)
        Me.SellingPriceTextBox.TabIndex = 85
        '
        'TitleTextBox
        '
        Me.TitleTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "Title", True))
        Me.TitleTextBox.Location = New System.Drawing.Point(97, 239)
        Me.TitleTextBox.Name = "TitleTextBox"
        Me.TitleTextBox.Size = New System.Drawing.Size(200, 20)
        Me.TitleTextBox.TabIndex = 87
        '
        'FirstNameTextBox
        '
        Me.FirstNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "FirstName", True))
        Me.FirstNameTextBox.Location = New System.Drawing.Point(97, 265)
        Me.FirstNameTextBox.Name = "FirstNameTextBox"
        Me.FirstNameTextBox.Size = New System.Drawing.Size(200, 20)
        Me.FirstNameTextBox.TabIndex = 89
        '
        'LastNameTextBox
        '
        Me.LastNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "LastName", True))
        Me.LastNameTextBox.Location = New System.Drawing.Point(97, 291)
        Me.LastNameTextBox.Name = "LastNameTextBox"
        Me.LastNameTextBox.Size = New System.Drawing.Size(200, 20)
        Me.LastNameTextBox.TabIndex = 91
        '
        'Address1TextBox
        '
        Me.Address1TextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "Address1", True))
        Me.Address1TextBox.Location = New System.Drawing.Point(97, 317)
        Me.Address1TextBox.Name = "Address1TextBox"
        Me.Address1TextBox.Size = New System.Drawing.Size(197, 20)
        Me.Address1TextBox.TabIndex = 93
        '
        'Address2TextBox
        '
        Me.Address2TextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "Address2", True))
        Me.Address2TextBox.Location = New System.Drawing.Point(97, 343)
        Me.Address2TextBox.Name = "Address2TextBox"
        Me.Address2TextBox.Size = New System.Drawing.Size(200, 20)
        Me.Address2TextBox.TabIndex = 95
        '
        'PostCodeTextBox
        '
        Me.PostCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "PostCode", True))
        Me.PostCodeTextBox.Location = New System.Drawing.Point(97, 369)
        Me.PostCodeTextBox.Name = "PostCodeTextBox"
        Me.PostCodeTextBox.Size = New System.Drawing.Size(200, 20)
        Me.PostCodeTextBox.TabIndex = 97
        '
        'CustomerIDTextBox
        '
        Me.CustomerIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "CustomerID", True))
        Me.CustomerIDTextBox.Location = New System.Drawing.Point(118, 213)
        Me.CustomerIDTextBox.Name = "CustomerIDTextBox"
        Me.CustomerIDTextBox.Size = New System.Drawing.Size(179, 20)
        Me.CustomerIDTextBox.TabIndex = 101
        '
        'LibraryBookBindingNavigator
        '
        Me.LibraryBookBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.LibraryBookBindingNavigator.BindingSource = Me.LibraryBookBindingSource
        Me.LibraryBookBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.LibraryBookBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.LibraryBookBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.LibraryBookBindingNavigatorSaveItem})
        Me.LibraryBookBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.LibraryBookBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.LibraryBookBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.LibraryBookBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.LibraryBookBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.LibraryBookBindingNavigator.Name = "LibraryBookBindingNavigator"
        Me.LibraryBookBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.LibraryBookBindingNavigator.Size = New System.Drawing.Size(1370, 25)
        Me.LibraryBookBindingNavigator.TabIndex = 73
        Me.LibraryBookBindingNavigator.Text = "BindingNavigator1"
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorAddNewItem.Text = "Add new"
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(35, 22)
        Me.BindingNavigatorCountItem.Text = "of {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorDeleteItem.Text = "Delete"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveFirstItem.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMovePreviousItem.Text = "Move previous"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Position"
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 23)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Current position"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator1"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveNextItem.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveLastItem.Text = "Move last"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 25)
        '
        'LibraryBookBindingNavigatorSaveItem
        '
        Me.LibraryBookBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.LibraryBookBindingNavigatorSaveItem.Image = CType(resources.GetObject("LibraryBookBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.LibraryBookBindingNavigatorSaveItem.Name = "LibraryBookBindingNavigatorSaveItem"
        Me.LibraryBookBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.LibraryBookBindingNavigatorSaveItem.Text = "Save Data"
        '
        'LibraryBookDataGridView
        '
        Me.LibraryBookDataGridView.AutoGenerateColumns = False
        Me.LibraryBookDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.LibraryBookDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn16, Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn18, Me.DataGridViewTextBoxColumn19, Me.DataGridViewTextBoxColumn20, Me.DataGridViewTextBoxColumn21})
        Me.LibraryBookDataGridView.DataSource = Me.LibraryBookBindingSource
        Me.LibraryBookDataGridView.Location = New System.Drawing.Point(7, 509)
        Me.LibraryBookDataGridView.Name = "LibraryBookDataGridView"
        Me.LibraryBookDataGridView.Size = New System.Drawing.Size(1243, 220)
        Me.LibraryBookDataGridView.TabIndex = 140
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "ID"
        Me.DataGridViewTextBoxColumn1.HeaderText = "ID"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "BookID"
        Me.DataGridViewTextBoxColumn2.HeaderText = "BookID"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "BookTitle"
        Me.DataGridViewTextBoxColumn3.HeaderText = "BookTitle"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "Author"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Author"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "RRP"
        Me.DataGridViewTextBoxColumn5.HeaderText = "RRP"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "SellingPrice"
        Me.DataGridViewTextBoxColumn6.HeaderText = "SellingPrice"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "Title"
        Me.DataGridViewTextBoxColumn7.HeaderText = "Title"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "FirstName"
        Me.DataGridViewTextBoxColumn8.HeaderText = "FirstName"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "LastName"
        Me.DataGridViewTextBoxColumn9.HeaderText = "LastName"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "Address1"
        Me.DataGridViewTextBoxColumn10.HeaderText = "Address1"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "Address2"
        Me.DataGridViewTextBoxColumn11.HeaderText = "Address2"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "PostCode"
        Me.DataGridViewTextBoxColumn12.HeaderText = "PostCode"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "DOB"
        Me.DataGridViewTextBoxColumn13.HeaderText = "DOB"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "CustomerID"
        Me.DataGridViewTextBoxColumn14.HeaderText = "CustomerID"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "DateBorrowed"
        Me.DataGridViewTextBoxColumn15.HeaderText = "DateBorrowed"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "DateReturned"
        Me.DataGridViewTextBoxColumn16.HeaderText = "DateReturned"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        '
        'DataGridViewTextBoxColumn17
        '
        Me.DataGridViewTextBoxColumn17.DataPropertyName = "DateDueBack"
        Me.DataGridViewTextBoxColumn17.HeaderText = "DateDueBack"
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.DataPropertyName = "CurrentDate"
        Me.DataGridViewTextBoxColumn18.HeaderText = "CurrentDate"
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        '
        'DataGridViewTextBoxColumn19
        '
        Me.DataGridViewTextBoxColumn19.DataPropertyName = "LateReturnFine"
        Me.DataGridViewTextBoxColumn19.HeaderText = "LateReturnFine"
        Me.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19"
        '
        'DataGridViewTextBoxColumn20
        '
        Me.DataGridViewTextBoxColumn20.DataPropertyName = "Status"
        Me.DataGridViewTextBoxColumn20.HeaderText = "Status"
        Me.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20"
        '
        'DataGridViewTextBoxColumn21
        '
        Me.DataGridViewTextBoxColumn21.DataPropertyName = "DaysOverdue"
        Me.DataGridViewTextBoxColumn21.HeaderText = "DaysOverdue"
        Me.DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21"
        '
        'btnUpdate
        '
        Me.btnUpdate.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.Location = New System.Drawing.Point(422, 413)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(167, 23)
        Me.btnUpdate.TabIndex = 143
        Me.btnUpdate.Text = "Update DataBase"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'DOBTextBox
        '
        Me.DOBTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "DOB", True))
        Me.DOBTextBox.Location = New System.Drawing.Point(97, 400)
        Me.DOBTextBox.Name = "DOBTextBox"
        Me.DOBTextBox.Size = New System.Drawing.Size(200, 20)
        Me.DOBTextBox.TabIndex = 144
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(0, 28)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(194, 117)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 145
        Me.PictureBox1.TabStop = False
        '
        'Button2
        '
        Me.Button2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.Location = New System.Drawing.Point(198, 179)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(114, 23)
        Me.Button2.TabIndex = 146
        Me.Button2.Text = "Add New Member"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'txtstatus
        '
        Me.txtstatus.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "Status", True))
        Me.txtstatus.Location = New System.Drawing.Point(793, 310)
        Me.txtstatus.Name = "txtstatus"
        Me.txtstatus.Size = New System.Drawing.Size(200, 20)
        Me.txtstatus.TabIndex = 147
        '
        'txtDaysOverdue
        '
        Me.txtDaysOverdue.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LibraryBookBindingSource, "DaysOverdue", True))
        Me.txtDaysOverdue.Location = New System.Drawing.Point(792, 341)
        Me.txtDaysOverdue.Name = "txtDaysOverdue"
        Me.txtDaysOverdue.Size = New System.Drawing.Size(200, 20)
        Me.txtDaysOverdue.TabIndex = 148
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.Button3.Location = New System.Drawing.Point(279, 1)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(105, 24)
        Me.Button3.TabIndex = 149
        Me.Button3.Text = "Returned Books"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'btnIssue
        '
        Me.btnIssue.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnIssue.Location = New System.Drawing.Point(424, 442)
        Me.btnIssue.Name = "btnIssue"
        Me.btnIssue.Size = New System.Drawing.Size(165, 23)
        Me.btnIssue.TabIndex = 150
        Me.btnIssue.Text = "Issue the book"
        Me.btnIssue.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(390, 2)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(131, 23)
        Me.Button4.TabIndex = 151
        Me.Button4.Text = " Check Book Borrowed"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.ClientSize = New System.Drawing.Size(1370, 750)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.btnIssue)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.txtDaysOverdue)
        Me.Controls.Add(Me.txtstatus)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.DOBTextBox)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.LibraryBookDataGridView)
        Me.Controls.Add(Lable)
        Me.Controls.Add(Label8)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Label6)
        Me.Controls.Add(Me.txtLateReturnFine)
        Me.Controls.Add(Me.NumericUpDown1)
        Me.Controls.Add(Me.btnDateReturned)
        Me.Controls.Add(Me.btBorrowed)
        Me.Controls.Add(DateBorrowedLabel)
        Me.Controls.Add(Me.txtDateBorrowed)
        Me.Controls.Add(DateReturnedLabel)
        Me.Controls.Add(Me.txtDateReturned)
        Me.Controls.Add(DateDueBackLabel)
        Me.Controls.Add(Me.txtDateDueBack)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.cmbSearch)
        Me.Controls.Add(Label5)
        Me.Controls.Add(Me.txtCurrentDate)
        Me.Controls.Add(lblTime)
        Me.Controls.Add(Label4)
        Me.Controls.Add(Label3)
        Me.Controls.Add(Label2)
        Me.Controls.Add(Label1)
        Me.Controls.Add(Me.ListBox1)
        Me.Controls.Add(IDLabel)
        Me.Controls.Add(Me.txtID)
        Me.Controls.Add(BookIDLabel)
        Me.Controls.Add(Me.txtBookID)
        Me.Controls.Add(BookTitleLabel)
        Me.Controls.Add(Me.BookTitleTextBox)
        Me.Controls.Add(AuthorLabel)
        Me.Controls.Add(Me.AuthorTextBox)
        Me.Controls.Add(RRPLabel)
        Me.Controls.Add(Me.RRPTextBox)
        Me.Controls.Add(SellingPriceLabel)
        Me.Controls.Add(Me.SellingPriceTextBox)
        Me.Controls.Add(TitleLabel)
        Me.Controls.Add(Me.TitleTextBox)
        Me.Controls.Add(FirstNameLabel)
        Me.Controls.Add(Me.FirstNameTextBox)
        Me.Controls.Add(LastNameLabel)
        Me.Controls.Add(Me.LastNameTextBox)
        Me.Controls.Add(Address1Label)
        Me.Controls.Add(Me.Address1TextBox)
        Me.Controls.Add(Address2Label)
        Me.Controls.Add(Me.Address2TextBox)
        Me.Controls.Add(PostCodeLabel)
        Me.Controls.Add(Me.PostCodeTextBox)
        Me.Controls.Add(DOBLabel)
        Me.Controls.Add(CustomerIDLabel)
        Me.Controls.Add(Me.CustomerIDTextBox)
        Me.Controls.Add(Me.LibraryBookBindingNavigator)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.FYP_DBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LibraryBookBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NumericUpDown1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LibraryBookBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.LibraryBookBindingNavigator.ResumeLayout(False)
        Me.LibraryBookBindingNavigator.PerformLayout()
        CType(Me.LibraryBookDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents FYP_DBDataSet As FYP_DBDataSet
    Friend WithEvents LibraryBookBindingSource As BindingSource
    Friend WithEvents LibraryBookTableAdapter As FYP_DBDataSetTableAdapters.LibraryBookTableAdapter
    Friend WithEvents TableAdapterManager As FYP_DBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents txtLateReturnFine As TextBox
    Friend WithEvents NumericUpDown1 As NumericUpDown
    Friend WithEvents btnDateReturned As Button
    Friend WithEvents btBorrowed As Button
    Friend WithEvents txtDateBorrowed As TextBox
    Friend WithEvents txtDateReturned As TextBox
    Friend WithEvents txtDateDueBack As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents cmbSearch As ComboBox
    Friend WithEvents txtCurrentDate As TextBox
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents txtID As TextBox
    Friend WithEvents txtBookID As TextBox
    Friend WithEvents BookTitleTextBox As TextBox
    Friend WithEvents AuthorTextBox As TextBox
    Friend WithEvents RRPTextBox As TextBox
    Friend WithEvents SellingPriceTextBox As TextBox
    Friend WithEvents TitleTextBox As TextBox
    Friend WithEvents FirstNameTextBox As TextBox
    Friend WithEvents LastNameTextBox As TextBox
    Friend WithEvents Address1TextBox As TextBox
    Friend WithEvents Address2TextBox As TextBox
    Friend WithEvents PostCodeTextBox As TextBox
    Friend WithEvents CustomerIDTextBox As TextBox
    Friend WithEvents LibraryBookBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorAddNewItem As ToolStripButton
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorDeleteItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents LibraryBookBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents LibraryBookDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn20 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn21 As DataGridViewTextBoxColumn
    Friend WithEvents btnUpdate As Button
    Friend WithEvents DOBTextBox As TextBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Button2 As Button
    Friend WithEvents txtstatus As TextBox
    Friend WithEvents txtDaysOverdue As TextBox
    Friend WithEvents Button3 As Button
    Friend WithEvents btnIssue As Button
    Friend WithEvents Button4 As Button
End Class
