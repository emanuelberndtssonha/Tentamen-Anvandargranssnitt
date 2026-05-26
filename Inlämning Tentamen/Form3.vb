Imports System.Drawing

Public Class Form3
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DataGridView1.Rows.Clear()
        Dim idx1 As Integer = DataGridView1.Rows.Add("UNAUTHORIZED MOVEMENT IN SECTOR 12G", "23.05.2023", "09:32", "HIGH RISK", "CONFIRM")
        DataGridView1.Rows(idx1).Cells(3).Style.BackColor = Color.Orange
        Dim idx2 As Integer = DataGridView1.Rows.Add("CONTAINMENT BREACH LABORATORY 213", "23.05.2023", "08:55", "MODERATE RISK", "CONFIRM")
        DataGridView1.Rows(idx2).Cells(3).Style.BackColor = Color.Yellow
        Dim idx3 As Integer = DataGridView1.Rows.Add("VENTILATION FAILURE URBORUS STORAGE", "23.05.2023", "08:12", "LOW RISK", "CONFIRM")
        DataGridView1.Rows(idx3).Cells(3).Style.BackColor = Color.Green
        Dim idx4 As Integer = DataGridView1.Rows.Add("VIRAL EXPOSURE LEVEL 5 SOCIAL AREA", "23.05.2023", "07:49", "VERY HIGH RISK", "CONFIRM")
        DataGridView1.Rows(idx4).Cells(3).Style.BackColor = Color.Red

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.ColumnIndex = 4 Then
            Dim selectedRow As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            selectedRow.Cells(3).Style.BackColor = Color.LightGray
        End If
    End Sub
End Class