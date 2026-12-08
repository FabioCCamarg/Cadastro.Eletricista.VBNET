Public Class EEletricista
    Private Sub EEletricista_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'CadastroDataSet.Eletricista' table. You can move, or remove it, as needed.
        Me.EletricistaTableAdapter.Fill(Me.CadastroDataSet.Eletricista)

    End Sub

    Private Sub BtnEditarEle_Click(sender As Object, e As EventArgs) Handles BtnEditarEle.Click
        Me.Validate()
        Me.EletricistaBindingSource.EndEdit()
        Me.EletricistaTableAdapter.Update(Me.CadastroDataSet.Eletricista)
        Me.CadastroDataSet.AcceptChanges()

        MessageBox.Show("Registro Atualizado! Feche e abra a janela novamente", "Atualizado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
    End Sub

    Private Sub BtnExcluirEle_Click(sender As Object, e As EventArgs) Handles BtnExcluirEle.Click
        Me.Validate()
        Me.EletricistaBindingSource.EndEdit()
        Me.EletricistaTableAdapter.DeleteEletricista(ECodEle.Text)
        Me.CadastroDataSet.AcceptChanges()

        MessageBox.Show("Registro Excluido! Feche e abra a janela novamente", "Excluido", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
    End Sub

    Private Sub BtnSairEle_Click(sender As Object, e As EventArgs) Handles BtnSairEle.Click
        Close()
    End Sub
End Class









