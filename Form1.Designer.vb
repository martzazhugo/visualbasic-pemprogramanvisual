<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        txtNIM = New TextBox()
        txtNama = New TextBox()
        txtTugas = New TextBox()
        txtUTS = New TextBox()
        txtUAS = New TextBox()
        btnSimpan = New Button()
        btnExport = New Button()
        dgvMahasiswa = New DataGridView()
        Label6 = New Label()
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(43, 46)
        Label1.Name = "Label1"
        Label1.Size = New Size(30, 15)
        Label1.TabIndex = 0
        Label1.Text = "NIM"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(43, 76)
        Label2.Name = "Label2"
        Label2.Size = New Size(100, 15)
        Label2.TabIndex = 1
        Label2.Text = "Nama Mahasiswa"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(43, 111)
        Label3.Name = "Label3"
        Label3.Size = New Size(66, 15)
        Label3.TabIndex = 2
        Label3.Text = "Nilai Tugas"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(43, 143)
        Label4.Name = "Label4"
        Label4.Size = New Size(55, 15)
        Label4.TabIndex = 3
        Label4.Text = "Nilai UTS"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(43, 172)
        Label5.Name = "Label5"
        Label5.Size = New Size(56, 15)
        Label5.TabIndex = 4
        Label5.Text = "Nilai UAS"
        ' 
        ' txtNIM
        ' 
        txtNIM.Location = New Point(171, 38)
        txtNIM.Name = "txtNIM"
        txtNIM.Size = New Size(331, 23)
        txtNIM.TabIndex = 5
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(171, 68)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(331, 23)
        txtNama.TabIndex = 6
        ' 
        ' txtTugas
        ' 
        txtTugas.Location = New Point(171, 103)
        txtTugas.Name = "txtTugas"
        txtTugas.Size = New Size(331, 23)
        txtTugas.TabIndex = 7
        ' 
        ' txtUTS
        ' 
        txtUTS.Location = New Point(171, 135)
        txtUTS.Name = "txtUTS"
        txtUTS.Size = New Size(331, 23)
        txtUTS.TabIndex = 8
        ' 
        ' txtUAS
        ' 
        txtUAS.Location = New Point(171, 164)
        txtUAS.Name = "txtUAS"
        txtUAS.Size = New Size(331, 23)
        txtUAS.TabIndex = 9
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Location = New Point(43, 211)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(134, 23)
        btnSimpan.TabIndex = 10
        btnSimpan.Text = "HITUNG dan SIMPAN"
        btnSimpan.UseVisualStyleBackColor = True
        ' 
        ' btnExport
        ' 
        btnExport.Location = New Point(196, 211)
        btnExport.Name = "btnExport"
        btnExport.Size = New Size(134, 23)
        btnExport.TabIndex = 11
        btnExport.Text = "EXPORT KE TXT"
        btnExport.UseVisualStyleBackColor = True
        ' 
        ' dgvMahasiswa
        ' 
        dgvMahasiswa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvMahasiswa.Location = New Point(43, 253)
        dgvMahasiswa.Name = "dgvMahasiswa"
        dgvMahasiswa.Size = New Size(723, 305)
        dgvMahasiswa.TabIndex = 12
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(43, 9)
        Label6.Name = "Label6"
        Label6.Size = New Size(312, 15)
        Label6.TabIndex = 13
        Label6.Text = "SISTEM AKADEMIK MAHASISWA UNIVERSITAS SIBER ASIA"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(794, 599)
        Controls.Add(Label6)
        Controls.Add(dgvMahasiswa)
        Controls.Add(btnExport)
        Controls.Add(btnSimpan)
        Controls.Add(txtUAS)
        Controls.Add(txtUTS)
        Controls.Add(txtTugas)
        Controls.Add(txtNama)
        Controls.Add(txtNIM)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtNIM As TextBox
    Friend WithEvents txtNama As TextBox
    Friend WithEvents txtTugas As TextBox
    Friend WithEvents txtUTS As TextBox
    Friend WithEvents txtUAS As TextBox
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnExport As Button
    Friend WithEvents dgvMahasiswa As DataGridView
    Friend WithEvents Label6 As Label

End Class
