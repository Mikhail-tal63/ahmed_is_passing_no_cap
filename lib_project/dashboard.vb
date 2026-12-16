Public Class dashboard

    Private Sub btnQuickAddBook_Click(sender As Object, e As EventArgs) Handles btnQuickAddBook.Click
        books.ShowDialog(Me)
    End Sub

    Private Sub btnBooks_Click(sender As Object, e As EventArgs) Handles btnBooks.Click
        books.ShowDialog(Me)
    End Sub

    Private Sub btnCopies_Click(sender As Object, e As EventArgs) Handles btnCopies.Click
        bookcopies.ShowDialog(Me)
    End Sub

    Private Sub btnMembers_Click(sender As Object, e As EventArgs) Handles btnMembers.Click
        members.ShowDialog(Me)
    End Sub

    Private Sub btnQuickAddMember_Click(sender As Object, e As EventArgs) Handles btnQuickAddMember.Click

    End Sub

    Private Sub btnQuickBorrow_Click(sender As Object, e As EventArgs) Handles btnQuickBorrow.Click

    End Sub

    Private Sub lblTotalBooks_Click(sender As Object, e As EventArgs) Handles lblTotalBooks.Click

    End Sub

    Private Sub pnlTotalBooks_Paint(sender As Object, e As PaintEventArgs) Handles pnlTotalBooks.Paint

    End Sub

    Private Sub dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub pnlSidebar_Paint(sender As Object, e As PaintEventArgs) Handles pnlSidebar.Paint

    End Sub

    Private Sub pnlRecentBorrowings_Paint(sender As Object, e As PaintEventArgs) Handles pnlRecentBorrowings.Paint

    End Sub

    Private Sub dgvRecentBorrowings_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRecentBorrowings.CellContentClick

    End Sub
End Class