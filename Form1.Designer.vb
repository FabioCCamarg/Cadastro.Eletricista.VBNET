<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.EditarConsultorToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RelatórioToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EletricistaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.CodEle = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Phone2Ele = New System.Windows.Forms.MaskedTextBox()
        Me.Phone1Ele = New System.Windows.Forms.MaskedTextBox()
        Me.CNPJEle = New System.Windows.Forms.MaskedTextBox()
        Me.CPFEle = New System.Windows.Forms.MaskedTextBox()
        Me.EmailEle = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.EndEle = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.CREAEle = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.NomeEle = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.RichTextBox1 = New System.Windows.Forms.RichTextBox()
        Me.BtnNovoEle = New System.Windows.Forms.Button()
        Me.BtnSalvarEle = New System.Windows.Forms.Button()
        Me.BtnLimparEle = New System.Windows.Forms.Button()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.EletricistaBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CadastroDataSet = New Eletricista.CadastroDataSet()
        Me.EletricistaTableAdapter = New Eletricista.CadastroDataSetTableAdapters.EletricistaTableAdapter()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MenuStrip1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.EletricistaBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CadastroDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(12, 52)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(171, 180)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'MenuStrip1
        '
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.EditarConsultorToolStripMenuItem, Me.RelatórioToolStripMenuItem, Me.EletricistaToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(917, 28)
        Me.MenuStrip1.TabIndex = 1
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'EditarConsultorToolStripMenuItem
        '
        Me.EditarConsultorToolStripMenuItem.Name = "EditarConsultorToolStripMenuItem"
        Me.EditarConsultorToolStripMenuItem.Size = New System.Drawing.Size(129, 24)
        Me.EditarConsultorToolStripMenuItem.Text = "Editar Consultor"
        '
        'RelatórioToolStripMenuItem
        '
        Me.RelatórioToolStripMenuItem.Name = "RelatórioToolStripMenuItem"
        Me.RelatórioToolStripMenuItem.Size = New System.Drawing.Size(84, 24)
        Me.RelatórioToolStripMenuItem.Text = "Relatório"
        '
        'EletricistaToolStripMenuItem
        '
        Me.EletricistaToolStripMenuItem.Name = "EletricistaToolStripMenuItem"
        Me.EletricistaToolStripMenuItem.Size = New System.Drawing.Size(87, 24)
        Me.EletricistaToolStripMenuItem.Text = "Eletricista"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.CodEle)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.Phone2Ele)
        Me.GroupBox1.Controls.Add(Me.Phone1Ele)
        Me.GroupBox1.Controls.Add(Me.CNPJEle)
        Me.GroupBox1.Controls.Add(Me.CPFEle)
        Me.GroupBox1.Controls.Add(Me.EmailEle)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.EndEle)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.CREAEle)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.NomeEle)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(193, 52)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(360, 180)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Eletricista"
        Me.GroupBox1.UseCompatibleTextRendering = True
        '
        'CodEle
        '
        Me.CodEle.Enabled = False
        Me.CodEle.Location = New System.Drawing.Point(51, 16)
        Me.CodEle.Name = "CodEle"
        Me.CodEle.Size = New System.Drawing.Size(49, 22)
        Me.CodEle.TabIndex = 16
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(12, 22)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(35, 16)
        Me.Label13.TabIndex = 15
        Me.Label13.Text = "Cod."
        '
        'Phone2Ele
        '
        Me.Phone2Ele.Location = New System.Drawing.Point(251, 128)
        Me.Phone2Ele.Mask = "(00)0000-0000"
        Me.Phone2Ele.Name = "Phone2Ele"
        Me.Phone2Ele.Size = New System.Drawing.Size(100, 22)
        Me.Phone2Ele.TabIndex = 7
        '
        'Phone1Ele
        '
        Me.Phone1Ele.Location = New System.Drawing.Point(75, 128)
        Me.Phone1Ele.Mask = "(00)0000-0000"
        Me.Phone1Ele.Name = "Phone1Ele"
        Me.Phone1Ele.Size = New System.Drawing.Size(100, 22)
        Me.Phone1Ele.TabIndex = 7
        '
        'CNPJEle
        '
        Me.CNPJEle.Location = New System.Drawing.Point(236, 44)
        Me.CNPJEle.Mask = "00.000.000/0000-00"
        Me.CNPJEle.Name = "CNPJEle"
        Me.CNPJEle.Size = New System.Drawing.Size(118, 22)
        Me.CNPJEle.TabIndex = 4
        '
        'CPFEle
        '
        Me.CPFEle.Location = New System.Drawing.Point(75, 41)
        Me.CPFEle.Mask = "000.000.000-00"
        Me.CPFEle.Name = "CPFEle"
        Me.CPFEle.Size = New System.Drawing.Size(116, 22)
        Me.CPFEle.TabIndex = 3
        '
        'EmailEle
        '
        Me.EmailEle.Location = New System.Drawing.Point(75, 154)
        Me.EmailEle.Name = "EmailEle"
        Me.EmailEle.Size = New System.Drawing.Size(279, 22)
        Me.EmailEle.TabIndex = 8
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
        'EndEle
        '
        Me.EndEle.Location = New System.Drawing.Point(75, 100)
        Me.EndEle.Name = "EndEle"
        Me.EndEle.Size = New System.Drawing.Size(279, 22)
        Me.EndEle.TabIndex = 6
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
        'CREAEle
        '
        Me.CREAEle.Location = New System.Drawing.Point(74, 72)
        Me.CREAEle.Name = "CREAEle"
        Me.CREAEle.Size = New System.Drawing.Size(100, 22)
        Me.CREAEle.TabIndex = 5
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
        'NomeEle
        '
        Me.NomeEle.Location = New System.Drawing.Point(168, 16)
        Me.NomeEle.Name = "NomeEle"
        Me.NomeEle.Size = New System.Drawing.Size(186, 22)
        Me.NomeEle.TabIndex = 2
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
        Me.Label1.Location = New System.Drawing.Point(118, 18)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(44, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Nome"
        '
        'RichTextBox1
        '
        Me.RichTextBox1.Location = New System.Drawing.Point(560, 61)
        Me.RichTextBox1.Name = "RichTextBox1"
        Me.RichTextBox1.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical
        Me.RichTextBox1.Size = New System.Drawing.Size(255, 171)
        Me.RichTextBox1.TabIndex = 3
        Me.RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        '
        'BtnNovoEle
        '
        Me.BtnNovoEle.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnNovoEle.Font = New System.Drawing.Font("Wingdings", 20.0!)
        Me.BtnNovoEle.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.BtnNovoEle.Location = New System.Drawing.Point(841, 45)
        Me.BtnNovoEle.Name = "BtnNovoEle"
        Me.BtnNovoEle.Size = New System.Drawing.Size(48, 54)
        Me.BtnNovoEle.TabIndex = 4
        Me.BtnNovoEle.Text = "2"
        Me.BtnNovoEle.UseVisualStyleBackColor = True
        '
        'BtnSalvarEle
        '
        Me.BtnSalvarEle.Enabled = False
        Me.BtnSalvarEle.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnSalvarEle.Font = New System.Drawing.Font("Wingdings", 20.0!)
        Me.BtnSalvarEle.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.BtnSalvarEle.Location = New System.Drawing.Point(841, 121)
        Me.BtnSalvarEle.Name = "BtnSalvarEle"
        Me.BtnSalvarEle.Size = New System.Drawing.Size(48, 47)
        Me.BtnSalvarEle.TabIndex = 5
        Me.BtnSalvarEle.Text = "="
        Me.BtnSalvarEle.UseVisualStyleBackColor = True
        '
        'BtnLimparEle
        '
        Me.BtnLimparEle.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnLimparEle.Font = New System.Drawing.Font("Webdings", 20.0!)
        Me.BtnLimparEle.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.BtnLimparEle.Location = New System.Drawing.Point(841, 187)
        Me.BtnLimparEle.Name = "BtnLimparEle"
        Me.BtnLimparEle.Size = New System.Drawing.Size(48, 45)
        Me.BtnLimparEle.TabIndex = 6
        Me.BtnLimparEle.Text = "r"
        Me.BtnLimparEle.UseVisualStyleBackColor = True
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(841, 102)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(40, 16)
        Me.Label9.TabIndex = 7
        Me.Label9.Text = "Novo"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(841, 171)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(46, 16)
        Me.Label10.TabIndex = 8
        Me.Label10.Text = "Salvar"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(841, 235)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(48, 16)
        Me.Label11.TabIndex = 9
        Me.Label11.Text = "Limpar"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!)
        Me.Label12.Location = New System.Drawing.Point(281, 27)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(315, 31)
        Me.Label12.TabIndex = 10
        Me.Label12.Text = "Cadastro de Consultores"
        '
        'EletricistaBindingSource
        '
        Me.EletricistaBindingSource.DataMember = "Eletricista"
        Me.EletricistaBindingSource.DataSource = Me.CadastroDataSet
        '
        'CadastroDataSet
        '
        Me.CadastroDataSet.DataSetName = "CadastroDataSet"
        Me.CadastroDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'EletricistaTableAdapter
        '
        Me.EletricistaTableAdapter.ClearBeforeFill = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ClientSize = New System.Drawing.Size(917, 275)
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
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cadastro de Profissional"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.EletricistaBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CadastroDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents EditarConsultorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RelatórioToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents NomeEle As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents CREAEle As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents EndEle As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents EmailEle As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents CNPJEle As MaskedTextBox
    Friend WithEvents CPFEle As MaskedTextBox
    Friend WithEvents Phone2Ele As MaskedTextBox
    Friend WithEvents Phone1Ele As MaskedTextBox
    Friend WithEvents BtnNovoEle As Button
    Friend WithEvents BtnSalvarEle As Button
    Friend WithEvents BtnLimparEle As Button
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents CodEle As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents EletricistaBindingSource As BindingSource
    Friend WithEvents CadastroDataSet As CadastroDataSet
    Friend WithEvents EletricistaTableAdapter As CadastroDataSetTableAdapters.EletricistaTableAdapter
    Friend WithEvents EletricistaToolStripMenuItem As ToolStripMenuItem
End Class
