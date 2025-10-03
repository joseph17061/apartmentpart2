<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        Button1 = New Button()
        TextBox1 = New TextBox()
        txtUsername = New TextBox()
        TextBox4 = New TextBox()
        btnLogin = New Button()
        txtPassword = New TextBox()
        Label1 = New Label()
        CheckBox1 = New CheckBox()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        Button1.Enabled = False
        Button1.FlatStyle = FlatStyle.Popup
        Button1.Location = New Point(220, 150)
        Button1.Name = "Button1"
        Button1.Size = New Size(477, 306)
        Button1.TabIndex = 0
        Button1.UseVisualStyleBackColor = False
        ' 
        ' TextBox1
        ' 
        TextBox1.BackColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        TextBox1.BorderStyle = BorderStyle.None
        TextBox1.Font = New Font("Cascadia Code", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        TextBox1.ForeColor = SystemColors.Window
        TextBox1.Location = New Point(277, 256)
        TextBox1.Name = "TextBox1"
        TextBox1.ReadOnly = True
        TextBox1.Size = New Size(75, 18)
        TextBox1.TabIndex = 2
        TextBox1.Text = "Username"
        ' 
        ' txtUsername
        ' 
        txtUsername.BorderStyle = BorderStyle.FixedSingle
        txtUsername.Font = New Font("Cascadia Code", 10.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtUsername.Location = New Point(277, 282)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(346, 28)
        txtUsername.TabIndex = 3
        ' 
        ' TextBox4
        ' 
        TextBox4.BackColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        TextBox4.BorderStyle = BorderStyle.None
        TextBox4.Font = New Font("Cascadia Code", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        TextBox4.ForeColor = SystemColors.Window
        TextBox4.Location = New Point(277, 328)
        TextBox4.Name = "TextBox4"
        TextBox4.Size = New Size(75, 18)
        TextBox4.TabIndex = 5
        TextBox4.Text = "Password"
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.Red
        btnLogin.FlatStyle = FlatStyle.Popup
        btnLogin.Font = New Font("Cascadia Code SemiBold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogin.ForeColor = SystemColors.Control
        btnLogin.Location = New Point(404, 410)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(94, 29)
        btnLogin.TabIndex = 6
        btnLogin.Text = "LOG IN"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' txtPassword
        ' 
        txtPassword.BorderStyle = BorderStyle.FixedSingle
        txtPassword.Font = New Font("Cascadia Code", 10.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPassword.Location = New Point(277, 354)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(346, 28)
        txtPassword.TabIndex = 7
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Red
        Label1.Font = New Font("Cascadia Code SemiBold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.Control
        Label1.Location = New Point(277, 178)
        Label1.Name = "Label1"
        Label1.Size = New Size(350, 51)
        Label1.TabIndex = 8
        Label1.Text = "Apartment Expenses Splitter System"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.BackColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        CheckBox1.Font = New Font("Cascadia Code SemiBold", 7.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        CheckBox1.ForeColor = SystemColors.Control
        CheckBox1.Location = New Point(277, 400)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(62, 21)
        CheckBox1.TabIndex = 9
        CheckBox1.Text = "Hide"
        CheckBox1.TextAlign = ContentAlignment.MiddleCenter
        CheckBox1.UseVisualStyleBackColor = False
        ' 
        ' form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        ClientSize = New Size(924, 595)
        Controls.Add(CheckBox1)
        Controls.Add(Label1)
        Controls.Add(txtPassword)
        Controls.Add(btnLogin)
        Controls.Add(TextBox4)
        Controls.Add(txtUsername)
        Controls.Add(TextBox1)
        Controls.Add(Button1)
        ForeColor = SystemColors.ControlDarkDark
        Name = "form1"
        Text = "Log In"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents CheckBox1 As CheckBox

End Class
