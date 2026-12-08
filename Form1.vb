Public Class Form1
    Private Sub EletricistaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EletricistaToolStripMenuItem.Click
        Dim Form = New EEletricista
        Form.Show()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'CadastroDataSet.Eletricista' table. You can move, or remove it, as needed.
        Me.EletricistaTableAdapter.Fill(Me.CadastroDataSet.Eletricista)

    End Sub
End Class
