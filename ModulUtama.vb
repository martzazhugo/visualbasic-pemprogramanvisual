Imports Npgsql ' Memanggil library database

Module ModulUtama
    ' MATERI 7: Konstanta (Constant)
    Public Const NAMA_KAMPUS As String = "UNIVERSITAS SIBER ASIA"

    ' MATERI 7: Enumeration (Enum) untuk status kelulusan
    Public Enum StatusMahasiswa
        Lulus = 1
        Gagal = 0
    End Enum

    ' MATERI 15: Konfigurasi Koneksi Database PostgreSQL
    Public connString As String = "Host=localhost;Username=postgres;Password=sysop;Database=db_akademik"

    ' Variabel Global untuk koneksi
    Public conn As NpgsqlConnection
End Module