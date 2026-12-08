<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EEletricista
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EEletricista))
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.BtnLimparEle = New System.Windows.Forms.Button()
        Me.BtnNovoEle = New System.Windows.Forms.Button()
        Me.RichTextBox1 = New System.Windows.Forms.RichTextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.ECodEle = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.EPhone2Ele = New System.Windows.Forms.MaskedTextBox()
        Me.EPhone1Ele = New System.Windows.Forms.MaskedTextBox()
        Me.ECNPJEle = New System.Windows.Forms.MaskedTextBox()
        Me.ECPFEle = New System.Windows.Forms.MaskedTextBox()
        Me.EEmailEle = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.EEndEle = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.ECREAEle = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.ENomeEle = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.BtnSalvarEle = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!)
        Me.Label12.Location = New System.Drawing.Point(291, 30)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(365, 31)
        Me.Label12.TabIndex = 20
        Me.Label12.Text = "Alterar dados de Consultores"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(851, 238)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(31, 16)
        Me.Label11.TabIndex = 19
        Me.Label11.Text = "Sair"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(851, 174)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(46, 16)
        Me.Label10.TabIndex = 18
        Me.Label10.Text = "Excluir"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(851, 105)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(42, 16)
        Me.Label9.TabIndex = 17
        Me.Label9.Text = "Editar"
        '
        'BtnLimparEle
        '
        Me.BtnLimparEle.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnLimparEle.Font = New System.Drawing.Font("Webdings", 20.0!)
        Me.BtnLimparEle.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.BtnLimparEle.Location = New System.Drawing.Point(851, 190)
        Me.BtnLimparEle.Name = "BtnLimparEle"
        Me.BtnLimparEle.Size = New System.Drawing.Size(48, 45)
        Me.BtnLimparEle.TabIndex = 16
        Me.BtnLimparEle.Text = "Ó"
        Me.BtnLimparEle.UseVisualStyleBackColor = True
        '
        'BtnNovoEle
        '
        Me.BtnNovoEle.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnNovoEle.Font = New System.Drawing.Font("Wingdings", 20.0!)
        Me.BtnNovoEle.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.BtnNovoEle.Location = New System.Drawing.Point(851, 48)
        Me.BtnNovoEle.Name = "BtnNovoEle"
        Me.BtnNovoEle.Size = New System.Drawing.Size(48, 54)
        Me.BtnNovoEle.TabIndex = 14
        Me.BtnNovoEle.Text = "?"
        Me.BtnNovoEle.UseVisualStyleBackColor = True
        '
        'RichTextBox1
        '
        Me.RichTextBox1.Location = New System.Drawing.Point(570, 64)
        Me.RichTextBox1.Name = "RichTextBox1"
        Me.RichTextBox1.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical
        Me.RichTextBox1.Size = New System.Drawing.Size(255, 171)
        Me.RichTextBox1.TabIndex = 13
        Me.RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.ECodEle)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.EPhone2Ele)
        Me.GroupBox1.Controls.Add(Me.EPhone1Ele)
        Me.GroupBox1.Controls.Add(Me.ECNPJEle)
        Me.GroupBox1.Controls.Add(Me.ECPFEle)
        Me.GroupBox1.Controls.Add(Me.EEmailEle)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.EEndEle)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.ECREAEle)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.ENomeEle)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(203, 55)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(360, 180)
        Me.GroupBox1.TabIndex = 12
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Eletricista"
        Me.GroupBox1.UseCompatibleTextRendering = True
        '
        'ECodEle
        '
        Me.ECodEle.Enabled = False
        Me.ECodEle.Location = New System.Drawing.Point(51, 16)
        Me.ECodEle.Name = "ECodEle"
        Me.ECodEle.Size = New System.Drawing.Size(41, 22)
        Me.ECodEle.TabIndex = 16
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(10, 22)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(35, 16)
        Me.Label13.TabIndex = 15
        Me.Label13.Text = "Cod."
        '
        'EPhone2Ele
        '
        Me.EPhone2Ele.Location = New System.Drawing.Point(251, 128)
        Me.EPhone2Ele.Mask = "(00)0000-0000"
        Me.EPhone2Ele.Name = "EPhone2Ele"
        Me.EPhone2Ele.Size = New System.Drawing.Size(100, 22)
        Me.EPhone2Ele.TabIndex = 7
        '
        'EPhone1Ele
        '
        Me.EPhone1Ele.Location = New System.Drawing.Point(75, 128)
        Me.EPhone1Ele.Mask = "(00)0000-0000"
        Me.EPhone1Ele.Name = "EPhone1Ele"
        Me.EPhone1Ele.Size = New System.Drawing.Size(100, 22)
        Me.EPhone1Ele.TabIndex = 7
        '
        'ECNPJEle
        '
        Me.ECNPJEle.Location = New System.Drawing.Point(236, 44)
        Me.ECNPJEle.Mask = "00.000.000/0000-00"
        Me.ECNPJEle.Name = "ECNPJEle"
        Me.ECNPJEle.Size = New System.Drawing.Size(118, 22)
        Me.ECNPJEle.TabIndex = 4
        '
        'ECPFEle
        '
        Me.ECPFEle.Location = New System.Drawing.Point(75, 41)
        Me.ECPFEle.Mask = "000.000.000-00"
        Me.ECPFEle.Name = "ECPFEle"
        Me.ECPFEle.Size = New System.Drawing.Size(116, 22)
        Me.ECPFEle.TabIndex = 3
        '
        'EEmailEle
        '
        Me.EEmailEle.Location = New System.Drawing.Point(75, 154)
        Me.EEmailEle.Name = "EEmailEle"
        Me.EEmailEle.Size = New System.Drawing.Size(279, 22)
        Me.EEmailEle.TabIndex = 8
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(12, 160)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(45, 16)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "E-mail"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(188, 135)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(56, 16)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "Phone 2"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(6, 135)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(59, 16)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = " Phone 1"
        '
        'EEndEle
        '
        Me.EEndEle.Location = New System.Drawing.Point(75, 100)
        Me.EEndEle.Name = "EEndEle"
        Me.EEndEle.Size = New System.Drawing.Size(279, 22)
        Me.EEndEle.TabIndex = 6
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(3, 100)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(66, 16)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Endereço"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(197, 47)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(42, 16)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "CNPJ"
        '
        'ECREAEle
        '
        Me.ECREAEle.Location = New System.Drawing.Point(74, 72)
        Me.ECREAEle.Name = "ECREAEle"
        Me.ECREAEle.Size = New System.Drawing.Size(100, 22)
        Me.ECREAEle.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(21, 72)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 16)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "CREA"
        '
        'ENomeEle
        '
        Me.ENomeEle.Location = New System.Drawing.Point(163, 16)
        Me.ENomeEle.Name = "ENomeEle"
        Me.ENomeEle.Size = New System.Drawing.Size(191, 22)
        Me.ENomeEle.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(32, 47)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(33, 16)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "CPF"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(113, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(44, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Nome"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(22, 55)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(171, 180)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 11
        Me.PictureBox1.TabStop = False
        '
        'BtnSalvarEle
        '
        Me.BtnSalvarEle.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnSalvarEle.Font = New System.Drawing.Font("Webdings", 20.0!)
        Me.BtnSalvarEle.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.BtnSalvarEle.Location = New System.Drawing.Point(851, 124)
        Me.BtnSalvarEle.Name = "BtnSalvarEle"
        Me.BtnSalvarEle.Size = New System.Drawing.Size(48, 47)
        Me.BtnSalvarEle.TabIndex = 15
        Me.BtnSalvarEle.Text = "?"
        Me.BtnSalvarEle.UseVisualStyleBackColor = True
        '
        'EEletricista
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ClientSize = New System.Drawing.Size(920, 284)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.BtnLimparEle)
        Me.Controls.Add(Me.BtnSalvarEle)
        Me.Controls.Add(Me.BtnNovoEle)
        Me.Controls.Add(Me.RichTextBox1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.PictureBox1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "EEletricista"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Alterar Cadastro"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents BtnLimparEle As Button
    Friend WithEvents BtnNovoEle As Button
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents EPhone2Ele As MaskedTextBox
    Friend WithEvents EPhone1Ele As MaskedTextBox
    Friend WithEvents ECNPJEle As MaskedTextBox
    Friend WithEvents ECPFEle As MaskedTextBox
    Friend WithEvents EEmailEle As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents EEndEle As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents ECREAEle As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents ENomeEle As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents BtnSalvarEle As Button
    Friend WithEvents ECodEle As TextBox
    Friend WithEvents Label13 As Label
End Class
