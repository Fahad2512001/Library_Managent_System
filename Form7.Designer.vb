<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form7
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form7))
        Dim BookNameLabel As System.Windows.Forms.Label
        Dim BookAuthorLabel As System.Windows.Forms.Label
        Dim BookPublisherLabel As System.Windows.Forms.Label
        Dim Label1 As System.Windows.Forms.Label
        Me.FYP_DBDataSet4 = New Final_Year_Project.FYP_DBDataSet4()
        Me.BookRequestBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.BookRequestTableAdapter = New Final_Year_Project.FYP_DBDataSet4TableAdapters.BookRequestTableAdapter()
        Me.TableAdapterManager = New Final_Year_Project.FYP_DBDataSet4TableAdapters.TableAdapterManager()
        Me.BookRequestBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorDeleteItem = New System.Windows.Forms.ToolStripButton()
        Me.BookRequestBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.BookRequestDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BookNameTextBox = New System.Windows.Forms.TextBox()
        Me.BookAuthorTextBox = New System.Windows.Forms.TextBox()
        Me.BookPublisherTextBox = New System.Windows.Forms.TextBox()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        BookNameLabel = New System.Windows.Forms.Label()
        BookAuthorLabel = New System.Windows.Forms.Label()
        BookPublisherLabel = New System.Windows.Forms.Label()
        Label1 = New System.Windows.Forms.Label()
        CType(Me.FYP_DBDataSet4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BookRequestBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BookRequestBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BookRequestBindingNavigator.SuspendLayout()
        CType(Me.BookRequestDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'FYP_DBDataSet4
        '
        Me.FYP_DBDataSet4.DataSetName = "FYP_DBDataSet4"
        Me.FYP_DBDataSet4.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'BookRequestBindingSource
        '
        Me.BookRequestBindingSource.DataMember = "BookRequest"
        Me.BookRequestBindingSource.DataSource = Me.FYP_DBDataSet4
        '
        'BookRequestTableAdapter
        '
        Me.BookRequestTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.BookRequestTableAdapter = Me.BookRequestTableAdapter
        Me.TableAdapterManager.UpdateOrder = Final_Year_Project.FYP_DBDataSet4TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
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
        Me.BookRequestBindingNavigator.Size = New System.Drawing.Size(903, 25)
        Me.BookRequestBindingNavigator.TabIndex = 0
        Me.BookRequestBindingNavigator.Text = "BindingNavigator1"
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
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(35, 22)
        Me.BindingNavigatorCountItem.Text = "of {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator"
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
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 25)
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
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorDeleteItem.Text = "Delete"
        '
        'BookRequestBindingNavigatorSaveItem
        '
        Me.BookRequestBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BookRequestBindingNavigatorSaveItem.Image = CType(resources.GetObject("BookRequestBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.BookRequestBindingNavigatorSaveItem.Name = "BookRequestBindingNavigatorSaveItem"
        Me.BookRequestBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.BookRequestBindingNavigatorSaveItem.Text = "Save Data"
        '
        'BookRequestDataGridView
        '
        Me.BookRequestDataGridView.AutoGenerateColumns = False
        Me.BookRequestDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.BookRequestDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3})
        Me.BookRequestDataGridView.DataSource = Me.BookRequestBindingSource
        Me.BookRequestDataGridView.Location = New System.Drawing.Point(205, 250)
        Me.BookRequestDataGridView.Name = "BookRequestDataGridView"
        Me.BookRequestDataGridView.Size = New System.Drawing.Size(345, 220)
        Me.BookRequestDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "BookName"
        Me.DataGridViewTextBoxColumn1.HeaderText = "BookName"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "BookAuthor"
        Me.DataGridViewTextBoxColumn2.HeaderText = "BookAuthor"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "BookPublisher"
        Me.DataGridViewTextBoxColumn3.HeaderText = "BookPublisher"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'BookNameLabel
        '
        BookNameLabel.AutoSize = True
        BookNameLabel.Location = New System.Drawing.Point(255, 146)
        BookNameLabel.Name = "BookNameLabel"
        BookNameLabel.Size = New System.Drawing.Size(66, 13)
        BookNameLabel.TabIndex = 2
        BookNameLabel.Text = "Book Name:"
        '
        'BookNameTextBox
        '
        Me.BookNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.BookRequestBindingSource, "BookName", True))
        Me.BookNameTextBox.Location = New System.Drawing.Point(342, 143)
        Me.BookNameTextBox.Name = "BookNameTextBox"
        Me.BookNameTextBox.Size = New System.Drawing.Size(100, 20)
        Me.BookNameTextBox.TabIndex = 3
        '
        'BookAuthorLabel
        '
        BookAuthorLabel.AutoSize = True
        BookAuthorLabel.Location = New System.Drawing.Point(255, 172)
        BookAuthorLabel.Name = "BookAuthorLabel"
        BookAuthorLabel.Size = New System.Drawing.Size(69, 13)
        BookAuthorLabel.TabIndex = 4
        BookAuthorLabel.Text = "Book Author:"
        '
        'BookAuthorTextBox
        '
        Me.BookAuthorTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.BookRequestBindingSource, "BookAuthor", True))
        Me.BookAuthorTextBox.Location = New System.Drawing.Point(342, 169)
        Me.BookAuthorTextBox.Name = "BookAuthorTextBox"
        Me.BookAuthorTextBox.Size = New System.Drawing.Size(100, 20)
        Me.BookAuthorTextBox.TabIndex = 5
        '
        'BookPublisherLabel
        '
        BookPublisherLabel.AutoSize = True
        BookPublisherLabel.Location = New System.Drawing.Point(255, 198)
        BookPublisherLabel.Name = "BookPublisherLabel"
        BookPublisherLabel.Size = New System.Drawing.Size(81, 13)
        BookPublisherLabel.TabIndex = 6
        BookPublisherLabel.Text = "Book Publisher:"
        '
        'BookPublisherTextBox
        '
        Me.BookPublisherTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.BookRequestBindingSource, "BookPublisher", True))
        Me.BookPublisherTextBox.Location = New System.Drawing.Point(342, 195)
        Me.BookPublisherTextBox.Name = "BookPublisherTextBox"
        Me.BookPublisherTextBox.Size = New System.Drawing.Size(100, 20)
        Me.BookPublisherTextBox.TabIndex = 7
        '
        'btnAdd
        '
        Me.btnAdd.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Location = New System.Drawing.Point(283, 221)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(183, 23)
        Me.btnAdd.TabIndex = 13
        Me.btnAdd.Text = "Submit the book request"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'PictureBox3
        '
        Me.PictureBox3.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), System.Drawing.Image)
        Me.PictureBox3.Location = New System.Drawing.Point(4, 32)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(178, 90)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox3.TabIndex = 114
        Me.PictureBox3.TabStop = False
        '
        'Label1
        '
        Label1.AutoSize = True
        Label1.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Label1.Location = New System.Drawing.Point(188, 41)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(527, 46)
        Label1.TabIndex = 113
        Label1.Text = "Library Management System" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Form7
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.ClientSize = New System.Drawing.Size(903, 516)
        Me.Controls.Add(Me.PictureBox3)
        Me.Controls.Add(Label1)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(BookNameLabel)
        Me.Controls.Add(Me.BookNameTextBox)
        Me.Controls.Add(BookAuthorLabel)
        Me.Controls.Add(Me.BookAuthorTextBox)
        Me.Controls.Add(BookPublisherLabel)
        Me.Controls.Add(Me.BookPublisherTextBox)
        Me.Controls.Add(Me.BookRequestDataGridView)
        Me.Controls.Add(Me.BookRequestBindingNavigator)
        Me.Name = "Form7"
        Me.Text = "Form7"
        CType(Me.FYP_DBDataSet4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BookRequestBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BookRequestBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BookRequestBindingNavigator.ResumeLayout(False)
        Me.BookRequestBindingNavigator.PerformLayout()
        CType(Me.BookRequestDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents FYP_DBDataSet4 As FYP_DBDataSet4
    Friend WithEvents BookRequestBindingSource As BindingSource
    Friend WithEvents BookRequestTableAdapter As FYP_DBDataSet4TableAdapters.BookRequestTableAdapter
    Friend WithEvents TableAdapterManager As FYP_DBDataSet4TableAdapters.TableAdapterManager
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
    Friend WithEvents BookRequestDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents BookNameTextBox As TextBox
    Friend WithEvents BookAuthorTextBox As TextBox
    Friend WithEvents BookPublisherTextBox As TextBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents PictureBox3 As PictureBox
End Class
