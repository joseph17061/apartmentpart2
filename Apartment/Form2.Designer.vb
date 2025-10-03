<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormTenant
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
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        Button5 = New Button()
        Button6 = New Button()
        DataGridView1 = New DataGridView()
        lgout = New Button()
        Button4 = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.Red
        Button1.FlatStyle = FlatStyle.Popup
        Button1.Font = New Font("Cascadia Code SemiBold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.ForeColor = SystemColors.Control
        Button1.Location = New Point(40, 104)
        Button1.Name = "Button1"
        Button1.Size = New Size(158, 50)
        Button1.TabIndex = 1
        Button1.Text = "Dashboard"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.Red
        Button2.FlatStyle = FlatStyle.Popup
        Button2.Font = New Font("Cascadia Code SemiBold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button2.ForeColor = SystemColors.Control
        Button2.Location = New Point(40, 175)
        Button2.Name = "Button2"
        Button2.Size = New Size(158, 50)
        Button2.TabIndex = 2
        Button2.Text = "Tenant"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.Red
        Button3.FlatStyle = FlatStyle.Popup
        Button3.Font = New Font("Cascadia Code SemiBold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button3.ForeColor = SystemColors.Control
        Button3.Location = New Point(40, 244)
        Button3.Name = "Button3"
        Button3.Size = New Size(158, 50)
        Button3.TabIndex = 3
        Button3.Text = "Reports"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Button5
        ' 
        Button5.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        Button5.Enabled = False
        Button5.FlatStyle = FlatStyle.Popup
        Button5.Location = New Point(1, 0)
        Button5.Name = "Button5"
        Button5.Size = New Size(250, 598)
        Button5.TabIndex = 5
        Button5.UseVisualStyleBackColor = False
        ' 
        ' Button6
        ' 
        Button6.BackColor = Color.FromArgb(CByte(120), CByte(122), CByte(148))
        Button6.Enabled = False
        Button6.FlatStyle = FlatStyle.Popup
        Button6.Location = New Point(248, 0)
        Button6.Name = "Button6"
        Button6.Size = New Size(675, 93)
        Button6.TabIndex = 6
        Button6.UseVisualStyleBackColor = False
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(266, 121)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(646, 461)
        DataGridView1.TabIndex = 7
        ' 
        ' lgout
        ' 
        lgout.BackColor = Color.Red
        lgout.FlatStyle = FlatStyle.Popup
        lgout.Font = New Font("Cascadia Code SemiBold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lgout.ForeColor = SystemColors.Control
        lgout.Location = New Point(49, 513)
        lgout.Name = "lgout"
        lgout.Size = New Size(134, 50)
        lgout.TabIndex = 8
        lgout.Text = "Log out"
        lgout.UseVisualStyleBackColor = False
        ' 
        ' Button4
        ' 
        Button4.BackColor = Color.Red
        Button4.FlatStyle = FlatStyle.Popup
        Button4.Font = New Font("Cascadia Code SemiBold", 7.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button4.ForeColor = SystemColors.Control
        Button4.Location = New Point(813, 33)
        Button4.Name = "Button4"
        Button4.Size = New Size(99, 34)
        Button4.TabIndex = 9
        Button4.Text = "Add Tenant"
        Button4.UseVisualStyleBackColor = False
        ' 
        ' FormTenant
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(924, 595)
        Controls.Add(Button4)
        Controls.Add(lgout)
        Controls.Add(DataGridView1)
        Controls.Add(Button6)
        Controls.Add(Button2)
        Controls.Add(Button3)
        Controls.Add(Button1)
        Controls.Add(Button5)
        Name = "FormTenant"
        Text = "Tenant"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents lgout As Button
    Friend WithEvents Button4 As Button
End Class
