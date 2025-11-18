<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form5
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
        Dim Label1 As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form5))
        Dim BookNameLabel As System.Windows.Forms.Label
        Dim BookAuthorLabel As System.Windows.Forms.Label
        Dim BookPublisherLabel As System.Windows.Forms.Label
        Dim FirstNameLabel As System.Windows.Forms.Label
        Dim LastNameLabel As System.Windows.Forms.Label
        Me.FYP_DBDataSet3 = New Final_Year_Project.FYP_DBDataSet3()
        Me.BookRequestBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.BookRequestTableAdapter = New Final_Year_Project.FYP_DBDataSet3TableAdapters.BookRequestTableAdapter()
        Me.TableAdapterManager = New Final_Year_Project.FYP_DBDataSet3TableAdapters.TableAdapterManager()
        Me.BookRequestBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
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
        Me.BookRequestBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.FYP_DBDataSet4 = New Final_Year_Project.FYP_DBDataSet4()
        Me.BookRequestBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.BookRequestTableAdapter1 = New Final_Year_Project.FYP_DBDataSet4TableAdapters.BookRequestTableAdapter()
        Me.TableAdapterManager1 = New Final_Year_Project.FYP_DBDataSet4TableAdapters.TableAdapterManager()
        Me.BookNameTextBox = New System.Windows.Forms.TextBox()
        Me.BookAuthorTextBox = New System.Windows.Forms.TextBox()
        Me.BookPublisherTextBox = New System.Windows.Forms.TextBox()
        Me.FirstNameTextBox = New System.Windows.Forms.TextBox()
        Me.LastNameTextBox = New System.Windows.Forms.TextBox()
        Label1 = New System.Windows.Forms.Label()
        BookNameLabel = New System.Windows.Forms.Label()
        BookAuthorLabel = New System.Windows.Forms.Label()
        BookPublisherLabel = New System.Windows.Forms.Label()
        FirstNameLabel = New System.Windows.Forms.Label()
        LastNameLabel = New System.Windows.Forms.Label()
        CType(Me.FYP_DBDataSet3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BookRequestBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BookRequestBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BookRequestBindingNavigator.SuspendLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FYP_DBDataSet4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BookRequestBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Label1.AutoSize = True
        Label1.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Label1.Location = New System.Drawing.Point(185, 36)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(527, 46)
        Label1.TabIndex = 111
        Label1.Text = "Library Management System" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'FYP_DBDataSet3
        '
        Me.FYP_DBDataSet3.DataSetName = "FYP_DBDataSet3"
        Me.FYP_DBDataSet3.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'BookRequestBindingSource
        '
        Me.BookRequestBindingSource.DataMember = "BookRequest"
        Me.BookRequestBindingSource.DataSource = Me.FYP_DBDataSet3
        '
        'BookRequestTableAdapter
        '
        Me.BookRequestTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.BookRequestTableAdapter = Me.BookRequestTableAdapter
        Me.TableAdapterManager.UpdateOrder = Final_Year_Project.FYP_DBDataSet3TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'BookRequestBindingNavigator
        '
        Me.BookRequestBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.BookRequestBindingNavigator.BindingSource = Me.BookRequestBindingSource
        Me.BookRequestBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.BookRequestBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.BookRequestBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.BookRequestBindingNavigatorSaveItem})
        Me.BookRequestBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.BookRequestBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.BookRequestBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.BookRequestBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.BookRequestBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.BookRequestBindingNavigator.Name = "BookRequestBindingNavigator"
        Me.BookRequestBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.BookRequestBindingNavigator.Size = New System.Drawing.Size(1045, 25)
        Me.BookRequestBindingNavigator.TabIndex = 0
        Me.BookRequestBindingNavigator.Text = "BindingNavigator1"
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
        'BookRequestBindingNavigatorSaveItem
        '
        Me.BookRequestBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BookRequestBindingNavigatorSaveItem.Image = CType(resources.GetObject("BookRequestBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.BookRequestBindingNavigatorSaveItem.Name = "BookRequestBindingNavigatorSaveItem"
        Me.BookRequestBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.BookRequestBindingNavigatorSaveItem.Text = "Save Data"
        '
        'btnAdd
        '
        Me.btnAdd.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Location = New System.Drawing.Point(337, 318)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(183, 23)
        Me.btnAdd.TabIndex = 12
        Me.btnAdd.Text = "Submit the book request"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'PictureBox3
        '
        Me.PictureBox3.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), System.Drawing.Image)
        Me.PictureBox3.Location = New System.Drawing.Point(1, 27)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(178, 90)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox3.TabIndex = 112
        Me.PictureBox3.TabStop = False
        '
        'FYP_DBDataSet4
        '
        Me.FYP_DBDataSet4.DataSetName = "FYP_DBDataSet4"
        Me.FYP_DBDataSet4.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'BookRequestBindingSource1
        '
        Me.BookRequestBindingSource1.DataMember = "BookRequest"
        Me.BookRequestBindingSource1.DataSource = Me.FYP_DBDataSet4
        '
        'BookRequestTableAdapter1
        '
        Me.BookRequestTableAdapter1.ClearBeforeFill = True
        '
        'TableAdapterManager1
        '
        Me.TableAdapterManager1.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager1.BookRequestTableAdapter = Me.BookRequestTableAdapter1
        Me.TableAdapterManager1.UpdateOrder = Final_Year_Project.FYP_DBDataSet4TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'BookNameLabel
        '
        BookNameLabel.AutoSize = True
        BookNameLabel.Location = New System.Drawing.Point(323, 187)
        BookNameLabel.Name = "BookNameLabel"
        BookNameLabel.Size = New System.Drawing.Size(66, 13)
        BookNameLabel.TabIndex = 112
        BookNameLabel.Text = "Book Name:"
        '
        'BookNameTextBox
        '
        Me.BookNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.BookRequestBindingSource1, "BookName", True))
        Me.BookNameTextBox.Location = New System.Drawing.Point(410, 184)
        Me.BookNameTextBox.Name = "BookNameTextBox"
        Me.BookNameTextBox.Size = New System.Drawing.Size(100, 20)
        Me.BookNameTextBox.TabIndex = 113
        '
        'BookAuthorLabel
        '
        BookAuthorLabel.AutoSize = True
        BookAuthorLabel.Location = New System.Drawing.Point(323, 213)
        BookAuthorLabel.Name = "BookAuthorLabel"
        BookAuthorLabel.Size = New System.Drawing.Size(69, 13)
        BookAuthorLabel.TabIndex = 114
        BookAuthorLabel.Text = "Book Author:"
        '
        'BookAuthorTextBox
        '
        Me.BookAuthorTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.BookRequestBindingSource1, "BookAuthor", True))
        Me.BookAuthorTextBox.Location = New System.Drawing.Point(410, 210)
        Me.BookAuthorTextBox.Name = "BookAuthorTextBox"
        Me.BookAuthorTextBox.Size = New System.Drawing.Size(100, 20)
        Me.BookAuthorTextBox.TabIndex = 115
        '
        'BookPublisherLabel
        '
        BookPublisherLabel.AutoSize = True
        BookPublisherLabel.Location = New System.Drawing.Point(323, 239)
        BookPublisherLabel.Name = "BookPublisherLabel"
        BookPublisherLabel.Size = New System.Drawing.Size(81, 13)
        BookPublisherLabel.TabIndex = 116
        BookPublisherLabel.Text = "Book Publisher:"
        '
        'BookPublisherTextBox
        '
        Me.BookPublisherTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.BookRequestBindingSource1, "BookPublisher", True))
        Me.BookPublisherTextBox.Location = New System.Drawing.Point(410, 236)
        Me.BookPublisherTextBox.Name = "BookPublisherTextBox"
        Me.BookPublisherTextBox.Size = New System.Drawing.Size(100, 20)
        Me.BookPublisherTextBox.TabIndex = 117
        '
        'FirstNameLabel
        '
        FirstNameLabel.AutoSize = True
        FirstNameLabel.Location = New System.Drawing.Point(323, 265)
        FirstNameLabel.Name = "FirstNameLabel"
        FirstNameLabel.Size = New System.Drawing.Size(60, 13)
        FirstNameLabel.TabIndex = 118
        FirstNameLabel.Text = "First Name:"
        '
        'FirstNameTextBox
        '
        Me.FirstNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.BookRequestBindingSource1, "FirstName", True))
        Me.FirstNameTextBox.Location = New System.Drawing.Point(410, 262)
        Me.FirstNameTextBox.Name = "FirstNameTextBox"
        Me.FirstNameTextBox.Size = New System.Drawing.Size(100, 20)
        Me.FirstNameTextBox.TabIndex = 119
        '
        'LastNameLabel
        '
        LastNameLabel.AutoSize = True
        LastNameLabel.Location = New System.Drawing.Point(323, 291)
        LastNameLabel.Name = "LastNameLabel"
        LastNameLabel.Size = New System.Drawing.Size(61, 13)
        LastNameLabel.TabIndex = 120
        LastNameLabel.Text = "Last Name:"
        '
        'LastNameTextBox
        '
        Me.LastNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.BookRequestBindingSource1, "LastName", True))
        Me.LastNameTextBox.Location = New System.Drawing.Point(410, 288)
        Me.LastNameTextBox.Name = "LastNameTextBox"
        Me.LastNameTextBox.Size = New System.Drawing.Size(100, 20)
        Me.LastNameTextBox.TabIndex = 121
        '
        'Form5
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.ClientSize = New System.Drawing.Size(1045, 594)
        Me.Controls.Add(BookNameLabel)
        Me.Controls.Add(Me.BookNameTextBox)
        Me.Controls.Add(BookAuthorLabel)
        Me.Controls.Add(Me.BookAuthorTextBox)
        Me.Controls.Add(BookPublisherLabel)
        Me.Controls.Add(Me.BookPublisherTextBox)
        Me.Controls.Add(FirstNameLabel)
        Me.Controls.Add(Me.FirstNameTextBox)
        Me.Controls.Add(LastNameLabel)
        Me.Controls.Add(Me.LastNameTextBox)
        Me.Controls.Add(Me.PictureBox3)
        Me.Controls.Add(Label1)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.BookRequestBindingNavigator)
        Me.Name = "Form5"
        Me.Text = "Form5"
        CType(Me.FYP_DBDataSet3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BookRequestBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BookRequestBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BookRequestBindingNavigator.ResumeLayout(False)
        Me.BookRequestBindingNavigator.PerformLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FYP_DBDataSet4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BookRequestBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents FYP_DBDataSet3 As FYP_DBDataSet3
    Friend WithEvents BookRequestBindingSource As BindingSource
    Friend WithEvents BookRequestTableAdapter As FYP_DBDataSet3TableAdapters.BookRequestTableAdapter
    Friend WithEvents TableAdapterManager As FYP_DBDataSet3TableAdapters.TableAdapterManager
    Friend WithEvents BookRequestBindingNavigator As BindingNavigator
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
    Friend WithEvents BookRequestBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents btnAdd As Button
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents FYP_DBDataSet4 As FYP_DBDataSet4
    Friend WithEvents BookRequestBindingSource1 As BindingSource
    Friend WithEvents BookRequestTableAdapter1 As FYP_DBDataSet4TableAdapters.BookRequestTableAdapter
    Friend WithEvents TableAdapterManager1 As FYP_DBDataSet4TableAdapters.TableAdapterManager
    Friend WithEvents BookNameTextBox As TextBox
    Friend WithEvents BookAuthorTextBox As TextBox
    Friend WithEvents BookPublisherTextBox As TextBox
    Friend WithEvents FirstNameTextBox As TextBox
    Friend WithEvents LastNameTextBox As TextBox
End Class
