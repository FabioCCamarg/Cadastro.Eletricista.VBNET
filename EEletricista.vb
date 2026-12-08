Public Class EEletricista
    Private Sub EEletricista_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'CadastroDataSet.Eletricista' table. You can move, or remove it, as needed.
        Me.EletricistaTableAdapter.Fill(Me.CadastroDataSet.Eletricista)

    End Sub

    Private Sub BtnNovoEle_Click(sender As Object, e As EventArgs) Handles BtnNovoEle.Click
        Me.Validate()
        Me.EletricistaBindingSource.EndEdit()
        Me.EletricistaTableAdapter.Update(Me.CadastroDataSet.Eletricista)
        Me.CadastroDataSet.AcceptChanges()

        MessageBox.Show("Registro Atualizad! Feche e abra a janela novamente.", "Atualizado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
    End Sub
End Class