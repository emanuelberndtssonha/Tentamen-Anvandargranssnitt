Public Class Form2

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        DataGridView1.Rows.Clear()
        DataGridView1.Rows.Add("24.05.2023", "06.35", "USER LOGIN", "IT22-07", "RED HOOD", "CLEAR")
        DataGridView1.Rows.Add("23.05.2023", "23.45", "USER LOGOUT", "IT22-09", "THE PUNISHER", "CLEAR")
        DataGridView1.Rows.Add("23.05.2023", "22.03", "RESEARCH ENTRY", "IT22-03", "ASTERIX", "CLEAR")
        DataGridView1.Rows.Add("23.05.2025", "21.37", "CONNECTION OPENED", "IT22-13", "LOKI", "CLEAR")
        DataGridView1.Rows.Add("23.05.2023", "20.55", "NEW RESEARCH OBJECT", "IT22-21", "JOKER", "CLEAR")
        DataGridView1.Rows.Add("23.05.2025", "20.12", "SAVED GOTHAM", "IT22-01", "BATMAN", "CLEAR")


    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

End Class