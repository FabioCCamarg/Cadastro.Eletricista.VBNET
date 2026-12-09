Imports Microsoft.Reporting.WinForms

Public Class RelEletricista
    Private Sub RelEletricista_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load
        Dim relatorioDataSet As New CadastroDataSet()

        Using adapter As New CadastroDataSetTableAdapters.EletricistaTableAdapter()
            adapter.Fill(relatorioDataSet.Eletricista)
        End Using

        ReportViewer.LocalReport.ReportEmbeddedResource = "Eletricista.RelEletricista.rdlc"
        ReportViewer.LocalReport.DataSources.Clear()
        ReportViewer.LocalReport.DataSources.Add(
            New ReportDataSource(
                "DSEletricista",
                CType(relatorioDataSet.Eletricista, System.Data.DataTable)))
        ReportViewer.RefreshReport()
    End Sub

    Private Sub ReportViewer_Load(sender As Object, e As EventArgs) Handles ReportViewer.Load

    End Sub
End Class
