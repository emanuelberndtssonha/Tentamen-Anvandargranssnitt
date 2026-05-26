Public Class Form1
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim employeecode As String
        Dim password As String

        employeecode = TextBox1.Text
        password = TextBox2.Text

        Dim correctemployeecode As String
        Dim correctpassword As String

        correctemployeecode = "IT25-XX"
        correctpassword = "umbrella"

        If correctemployeecode = employeecode And correctpassword = password Then
            GroupBox1.SendToBack()
            GroupBox2.BringToFront()
            GroupBox2.Visible = True
            GroupBox1.Visible = False
        Else
            MessageBox.Show("Incorrect employee code or password. Please try again.")
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        GroupBox1.BringToFront()
        GroupBox1.Visible = True
        GroupBox2.Visible = False
        GroupBox2.SendToBack()
        TextBox1.Clear()
        TextBox2.Clear()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form2.Show()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Form3.Show()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Form4.Show()
    End Sub
End Class
