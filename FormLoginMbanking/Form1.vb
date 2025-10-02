Public Class Form1
    Private Sub Norek_Click(sender As Object, e As EventArgs) Handles NomorRekening.Click

    End Sub

    Private Sub title_Click(sender As Object, e As EventArgs) Handles title.Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub norek_TextChanged(sender As Object, e As KeyPressEventArgs) Handles norek.KeyPress
        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub
    Private Sub pin_TextChanged(sender As Object, e As KeyPressEventArgs) Handles pin.KeyPress
        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim nr As String = norek.Text
        Dim pn As String = pin.Text

        If nr = "" Or pn = "" Then
            MessageBox.Show("Nomor Rekening dan PIN harus diisi", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not IsNumeric(nr) Then
            MessageBox.Show("Nomor Rekening harus berupa angka", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not IsNumeric(pn) Then
            MessageBox.Show("PIN harus berupa angka", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If pn.Length < 6 Then
            MessageBox.Show("PIN tidak lengkap", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If nr = "123456" And pn = "123456" Then
            MessageBox.Show("Login Berhasil. Selamat Datang di M-Banking!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Dim dashboard As New Form2
            dashboard.Show()
            Me.Hide()
        Else
            MessageBox.Show("Nomor Rekening atau PIN salah", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End If
    End Sub


End Class
