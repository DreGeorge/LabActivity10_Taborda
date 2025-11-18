Imports System.IO
Imports System.Linq
Imports System.Collections.Generic

Public Class Form1

    Private numbers As New List(Of Integer)

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim num As Integer

        If Integer.TryParse(txtNumber.Text, num) Then
            numbers.Add(num)
            lstNumbers.Items.Add(num)
            Console.WriteLine("Added: " & num)
            txtNumber.Clear()
            txtNumber.Focus()
        Else
            MessageBox.Show("Please enter a valid number.")
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim filePath As String = "numbers.txt"

        Using writer As New StreamWriter(filePath, False)
            For Each n In numbers
                writer.WriteLine(n)
            Next
        End Using

        Console.WriteLine("Numbers saved to numbers.txt")
        MessageBox.Show("Numbers saved.")
    End Sub

    Private Sub btnSort_Click(sender As Object, e As EventArgs) Handles btnSort.Click
        Dim filePath As String = "numbers.txt"

        If Not File.Exists(filePath) Then
            MessageBox.Show("numbers.txt not found.")
            Exit Sub
        End If

        Dim fileNumbers As New List(Of Integer)

        Using reader As New StreamReader(filePath)
            While Not reader.EndOfStream
                Dim line As String = reader.ReadLine()
                Dim num As Integer
                If Integer.TryParse(line, num) Then
                    fileNumbers.Add(num)
                End If
            End While
        End Using

        Dim sorted As List(Of Integer) = fileNumbers.OrderBy(Function(x) x).ToList()

        lstNumbers.Items.Clear()
        For Each n In sorted
            lstNumbers.Items.Add(n)
        Next

        Console.WriteLine("Sorted Numbers:")
        For Each n In sorted
            Console.WriteLine(n)
        Next

        MessageBox.Show("Sorting complete.")
    End Sub

End Class
