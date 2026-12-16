Public Class books

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

    End Sub

    Private Sub btnManageCopies_Click(sender As Object, e As EventArgs) Handles btnManageCopies.Click
        bookcopies.ShowDialog(Me)
    End Sub
End Class