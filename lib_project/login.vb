
Public Class login

    Private Sub login_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        txtUsername.Clear()
        txtPassword.Clear()

        txtPassword.UseSystemPasswordChar = True
        chkShowPassword.Checked = False

        Me.AcceptButton = btnLogin
        Me.CancelButton = btnExit

        btnLogin.Cursor = Cursors.Hand
        btnExit.Cursor = Cursors.Hand
        chkShowPassword.Cursor = Cursors.Hand

        Me.ActiveControl = txtUsername

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click


        If String.IsNullOrWhiteSpace(txtUsername.Text) Then

            MessageBox.Show("Please enter your username.",
                            "Required Field",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)

            txtUsername.Focus()
            Return

        End If


        If String.IsNullOrWhiteSpace(txtPassword.Text) Then

            MessageBox.Show("Please enter your password.",
                            "Required Field",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)

            txtPassword.Focus()
            Return

        End If


        If txtUsername.Text.Trim() = "admin" AndAlso
           txtPassword.Text = "1234" Then

            txtPassword.Clear()
            chkShowPassword.Checked = False

            dashboard.Show()
            Me.Hide()

        Else

            MessageBox.Show("Invalid username or password.",
                            "Login Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

            txtPassword.Clear()
            txtPassword.Focus()

        End If

    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged

        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to exit?",
                                 "Exit Application",
                                 MessageBoxButtons.YesNo,
                                 MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Application.Exit()
        End If

    End Sub

    Private Sub pnlLogin_Paint(sender As Object, e As PaintEventArgs) Handles pnlLogin.Paint

    End Sub

    Private Sub txtUsername_TextChanged(sender As Object, e As EventArgs) Handles txtUsername.TextChanged

    End Sub

    Private Sub pnlLeft_Paint(sender As Object, e As PaintEventArgs) Handles pnlLeft.Paint

    End Sub
End Class
