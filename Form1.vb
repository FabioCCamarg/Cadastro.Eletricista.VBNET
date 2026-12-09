
Public Class Form1
    Private Sub EletricistaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EletricistaToolStripMenuItem.Click
        Dim Form = New EEletricista
        Form.Show()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'CadastroDataSet.Eletricista' table. You can move, or remove it, as needed.
        Me.EletricistaTableAdapter.Fill(Me.CadastroDataSet.Eletricista)
    End Sub

    Private Sub BtnNovoEle_Click(sender As Object, e As EventArgs) Handles BtnNovoEle.Click
        Me.EletricistaBindingSource.AddNew()
        BtnSalvarEle.Enabled = True
        BtnNovoEle.Enabled = False
    End Sub

    Private Sub BtnSalvarEle_Click(sender As Object, e As EventArgs) Handles BtnSalvarEle.Click
        Me.Validate()
        Me.EletricistaBindingSource.EndEdit()
        Me.CadastroDataSet.AcceptChanges()
        Me.EletricistaTableAdapter.InsertEletricista(NomeEle.Text, CPFEle.Text,
                                                     CNPJEle.Text, CREAEle.Text,
                                                     EndEle.Text, Phone1Ele.Text,
                                                     Phone2Ele.Text, EmailEle.Text)
        LimparEle()
        BtnSalvarEle.Enabled = False
        BtnNovoEle.Enabled = True

        MessageBox.Show("Profissional cadastrado", "salvo", MessageBoxButtons.OK, MessageBoxIcon.Warning)

    End Sub

    Private Sub LimparEle()
        NomeEle.Clear()
        CPFEle.Clear()
        CNPJEle.Clear()
        CREAEle.Clear()
        EndEle.Clear()
        Phone1Ele.Clear()
        Phone2Ele.Clear()
        EmailEle.Clear()
    End Sub

    Private Sub BtnLimparEle_Click(sender As Object, e As EventArgs) Handles BtnLimparEle.Click
        LimparEle()
    End Sub

    Private Sub RelatórioToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RelatórioToolStripMenuItem.Click
        Dim Form = New RelEletricista
        Form.Show()
    End Sub
End Class
