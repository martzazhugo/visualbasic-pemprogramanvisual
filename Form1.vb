Imports System.IO
Imports Npgsql

Public Class Form1

    ' MATERI 13: Method (Procedure) untuk menampilkan data ke DataGridView
    Private Sub TampilData()
        Try
            Using koneksi As New NpgsqlConnection(connString)
                koneksi.Open()
                Dim query As String = "SELECT * FROM mahasiswa ORDER BY nim ASC"
                Dim da As New NpgsqlDataAdapter(query, koneksi)
                Dim dt As New DataTable
                da.Fill(dt)
                dgvMahasiswa.DataSource = dt
            End Using
        Catch ex As Exception
            MsgBox("Gagal memuat data: " & ex.Message)
        End Try
    End Sub

    ' MATERI 4: Event Handling (Saat tombol simpan diklik)
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        ' MATERI 10: Debugging (Menggunakan Try...Catch untuk menangani error)
        Try
            ' MATERI 11: Working with Data Types & Variabel
            Dim nim As String = txtNIM.Text
            Dim nama As String = txtNama.Text
            Dim nTugas As Double = Val(txtTugas.Text)
            Dim nUTS As Double = Val(txtUTS.Text)
            Dim nUAS As Double = Val(txtUAS.Text)
            Dim nAkhir As Double
            Dim grade As String

            ' MATERI 9: Condition (Validasi Input)
            If nim = "" Or nama = "" Then
                MsgBox("NIM dan Nama tidak boleh kosong!", MsgBoxStyle.Exclamation)
                Return
            End If

            ' MATERI 7: Operator Aritmatika (Menghitung Nilai Akhir)
            ' Rumus: 20% Tugas, 30% UTS, 50% UAS
            nAkhir = (nTugas * 0.2) + (nUTS * 0.3) + (nUAS * 0.5)

            ' MATERI 9: Condition (Menentukan Grade)
            If nAkhir >= 80 Then
                grade = "A"
            ElseIf nAkhir >= 70 Then
                grade = "B"
            ElseIf nAkhir >= 60 Then
                grade = "C"
            Else
                grade = "E"
            End If

            ' MATERI 15: Database Connection (Simpan ke PostgreSQL)
            Using koneksi As New NpgsqlConnection(connString)
                koneksi.Open()
                Dim sql As String = "INSERT INTO mahasiswa (nim, nama, nilai_tugas, nilai_uts, nilai_uas, nilai_akhir, grade) " &
                                   "VALUES (@nim, @nama, @tgs, @uts, @uas, @akhir, @grade)"

                Using cmd As New NpgsqlCommand(sql, koneksi)
                    cmd.Parameters.AddWithValue("@nim", nim)
                    cmd.Parameters.AddWithValue("@nama", nama)
                    cmd.Parameters.AddWithValue("@tgs", nTugas)
                    cmd.Parameters.AddWithValue("@uts", nUTS)
                    cmd.Parameters.AddWithValue("@uas", nUAS)
                    cmd.Parameters.AddWithValue("@akhir", nAkhir)
                    cmd.Parameters.AddWithValue("@grade", grade)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MsgBox("Data Mahasiswa " & nama & " berhasil disimpan!", MsgBoxStyle.Information)

            ' Refresh tabel setelah simpan
            TampilData()

        Catch ex As Exception
            ' MATERI 10: Menampilkan pesan error jika terjadi masalah
            MsgBox("Terjadi kesalahan: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    ' Event saat Form pertama kali dibuka (Materi 4)
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = NAMA_KAMPUS ' Mengambil konstanta dari modul
        TampilData()
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        ' MATERI 5: Control dan Dialog (SaveFileDialog)
        Dim sfd As New SaveFileDialog
        sfd.Filter = "Text Files (*.txt)|*.txt"
        sfd.Title = "Simpan Laporan Nilai"

        If sfd.ShowDialog() = DialogResult.OK Then
            ' MATERI 10: Debugging
            Try
                ' MATERI 14: Working with Files (StreamWriter)
                Using sw As New StreamWriter(sfd.FileName)
                    sw.WriteLine("=== LAPORAN NILAI MAHASISWA ===")
                    sw.WriteLine("Institusi: " & NAMA_KAMPUS) ' Pakai Konstanta dari Modul
                    sw.WriteLine("Tanggal: " & DateTime.Now.ToString())
                    sw.WriteLine("-----------------------------------")

                    ' MATERI 3 & 14: Looping pada Control DataGridView
                    For Each row As DataGridViewRow In dgvMahasiswa.Rows
                        If Not row.IsNewRow Then
                            Dim info As String = $"NIM: {row.Cells("nim").Value} | " &
                                               $"Nama: {row.Cells("nama").Value} | " &
                                               $"Grade: {row.Cells("grade").Value}"
                            sw.WriteLine(info)
                        End If
                    Next
                End Using

                MsgBox("Laporan berhasil diekspor ke file TXT!", MsgBoxStyle.Information)

            Catch ex As Exception
                MsgBox("Gagal ekspor file: " & ex.Message, MsgBoxStyle.Critical)
            End Try
        End If
    End Sub
End Class