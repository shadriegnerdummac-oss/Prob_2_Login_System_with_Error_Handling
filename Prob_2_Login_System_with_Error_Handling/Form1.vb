Public Class Form1
    Public Class EmptyFieldException
        Inherits ApplicationException

        Public Sub New(message As String)
            MyBase.New(message)
        End Sub
    End Class
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try
            ' Get input from TextBoxes
            Dim username As String = txtUsername.Text.Trim()
            Dim password As String = txtPassword.Text.Trim()

            ' Throw custom exception if any field is empty
            If String.IsNullOrEmpty(username) Then
                Throw New EmptyFieldException("Username cannot be empty.")
            End If

            If String.IsNullOrEmpty(password) Then
                Throw New EmptyFieldException("Password cannot be empty.")
            End If

            ' Check credentials (hardcoded)
            If username = "admin" And password = "1234" Then
                lblMessage.ForeColor = Color.Green
                lblMessage.Text = "Login successful!"
            Else
                lblMessage.ForeColor = Color.Red
                lblMessage.Text = "Invalid username or password."
            End If

        Catch ex As EmptyFieldException
            lblMessage.ForeColor = Color.Red
            lblMessage.Text = "Error: " & ex.Message

        Catch ex As Exception
            lblMessage.ForeColor = Color.Red
            lblMessage.Text = "An unexpected error occurred: " & ex.Message
        End Try
    End Sub
End Class
