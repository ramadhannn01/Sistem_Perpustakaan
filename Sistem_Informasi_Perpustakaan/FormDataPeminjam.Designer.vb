<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDataPeminjam
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        PanelSidebar = New Panel()
        btnDetailTransaksi = New Button()
        btnDataPeminjam = New Button()
        btnDataBuku = New Button()
        btnDashboard = New Button()
        lblLibrarySystem = New Label()
        lblJudulPeminjam = New Label()
        Button1 = New Button()
        dgvDataPeminjam = New DataGridView()
        NamaPeminjam = New DataGridViewTextBoxColumn()
        NoTelepon = New DataGridViewTextBoxColumn()
        Alamat = New DataGridViewTextBoxColumn()
        JenisKelamin = New DataGridViewTextBoxColumn()
        ProgramStudi = New DataGridViewTextBoxColumn()
        Aksi = New DataGridViewTextBoxColumn()
        PanelSidebar.SuspendLayout()
        CType(dgvDataPeminjam, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PanelSidebar
        ' 
        PanelSidebar.BackColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        PanelSidebar.Controls.Add(btnDetailTransaksi)
        PanelSidebar.Controls.Add(btnDataPeminjam)
        PanelSidebar.Controls.Add(btnDataBuku)
        PanelSidebar.Controls.Add(btnDashboard)
        PanelSidebar.Controls.Add(lblLibrarySystem)
        PanelSidebar.Dock = DockStyle.Left
        PanelSidebar.Location = New Point(0, 0)
        PanelSidebar.Name = "PanelSidebar"
        PanelSidebar.Size = New Size(250, 644)
        PanelSidebar.TabIndex = 2
        ' 
        ' btnDetailTransaksi
        ' 
        btnDetailTransaksi.BackColor = Color.White
        btnDetailTransaksi.FlatStyle = FlatStyle.Flat
        btnDetailTransaksi.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDetailTransaksi.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnDetailTransaksi.Location = New Point(21, 432)
        btnDetailTransaksi.Name = "btnDetailTransaksi"
        btnDetailTransaksi.Size = New Size(210, 45)
        btnDetailTransaksi.TabIndex = 4
        btnDetailTransaksi.Text = "Detail Transaksi"
        btnDetailTransaksi.UseVisualStyleBackColor = False
        ' 
        ' btnDataPeminjam
        ' 
        btnDataPeminjam.BackColor = Color.FromArgb(CByte(243), CByte(198), CByte(216))
        btnDataPeminjam.FlatStyle = FlatStyle.Flat
        btnDataPeminjam.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDataPeminjam.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnDataPeminjam.Location = New Point(21, 332)
        btnDataPeminjam.Name = "btnDataPeminjam"
        btnDataPeminjam.Size = New Size(210, 45)
        btnDataPeminjam.TabIndex = 3
        btnDataPeminjam.Text = "Data Peminjam "
        btnDataPeminjam.UseVisualStyleBackColor = False
        ' 
        ' btnDataBuku
        ' 
        btnDataBuku.BackColor = Color.White
        btnDataBuku.FlatStyle = FlatStyle.Flat
        btnDataBuku.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDataBuku.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnDataBuku.Location = New Point(21, 240)
        btnDataBuku.Name = "btnDataBuku"
        btnDataBuku.Size = New Size(210, 45)
        btnDataBuku.TabIndex = 2
        btnDataBuku.Text = "Data Buku"
        btnDataBuku.UseVisualStyleBackColor = False
        ' 
        ' btnDashboard
        ' 
        btnDashboard.BackColor = Color.White
        btnDashboard.FlatStyle = FlatStyle.Flat
        btnDashboard.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDashboard.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnDashboard.Location = New Point(21, 151)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(210, 45)
        btnDashboard.TabIndex = 1
        btnDashboard.Text = "Dashboard"
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' lblLibrarySystem
        ' 
        lblLibrarySystem.AutoSize = True
        lblLibrarySystem.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblLibrarySystem.ForeColor = Color.White
        lblLibrarySystem.Location = New Point(0, 52)
        lblLibrarySystem.Name = "lblLibrarySystem"
        lblLibrarySystem.Size = New Size(246, 38)
        lblLibrarySystem.TabIndex = 0
        lblLibrarySystem.Text = "LIBRARY SYSTEM"
        ' 
        ' lblJudulPeminjam
        ' 
        lblJudulPeminjam.AutoSize = True
        lblJudulPeminjam.Font = New Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulPeminjam.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblJudulPeminjam.Location = New Point(280, 21)
        lblJudulPeminjam.Name = "lblJudulPeminjam"
        lblJudulPeminjam.Size = New Size(323, 54)
        lblJudulPeminjam.TabIndex = 3
        lblJudulPeminjam.Text = "Data Peminjam "
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.ForeColor = Color.White
        Button1.Location = New Point(986, 35)
        Button1.Name = "Button1"
        Button1.Size = New Size(180, 40)
        Button1.TabIndex = 4
        Button1.Text = "+ Tambah Peminjam"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' dgvDataPeminjam
        ' 
        dgvDataPeminjam.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvDataPeminjam.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvDataPeminjam.ColumnHeadersHeight = 40
        dgvDataPeminjam.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvDataPeminjam.Columns.AddRange(New DataGridViewColumn() {NamaPeminjam, NoTelepon, Alamat, JenisKelamin, ProgramStudi, Aksi})
        dgvDataPeminjam.Location = New Point(280, 100)
        dgvDataPeminjam.Name = "dgvDataPeminjam"
        dgvDataPeminjam.RowHeadersWidth = 62
        dgvDataPeminjam.Size = New Size(880, 540)
        dgvDataPeminjam.TabIndex = 5
        ' 
        ' NamaPeminjam
        ' 
        NamaPeminjam.HeaderText = "Nama Peminjam"
        NamaPeminjam.MinimumWidth = 8
        NamaPeminjam.Name = "NamaPeminjam"
        NamaPeminjam.ReadOnly = True
        ' 
        ' NoTelepon
        ' 
        NoTelepon.HeaderText = "No.Telepon"
        NoTelepon.MinimumWidth = 8
        NoTelepon.Name = "NoTelepon"
        NoTelepon.ReadOnly = True
        ' 
        ' Alamat
        ' 
        Alamat.HeaderText = "Alamat"
        Alamat.MinimumWidth = 8
        Alamat.Name = "Alamat"
        Alamat.ReadOnly = True
        ' 
        ' JenisKelamin
        ' 
        JenisKelamin.HeaderText = "Jenis Kelamin"
        JenisKelamin.MinimumWidth = 8
        JenisKelamin.Name = "JenisKelamin"
        JenisKelamin.ReadOnly = True
        ' 
        ' ProgramStudi
        ' 
        ProgramStudi.HeaderText = "Program Studi"
        ProgramStudi.MinimumWidth = 8
        ProgramStudi.Name = "ProgramStudi"
        ProgramStudi.ReadOnly = True
        ' 
        ' Aksi
        ' 
        Aksi.HeaderText = "Aksi"
        Aksi.MinimumWidth = 8
        Aksi.Name = "Aksi"
        Aksi.ReadOnly = True
        ' 
        ' FormDataPeminjam
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(249), CByte(251))
        ClientSize = New Size(1178, 644)
        Controls.Add(dgvDataPeminjam)
        Controls.Add(Button1)
        Controls.Add(lblJudulPeminjam)
        Controls.Add(PanelSidebar)
        Name = "FormDataPeminjam"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form Data Peminjam"
        PanelSidebar.ResumeLayout(False)
        PanelSidebar.PerformLayout()
        CType(dgvDataPeminjam, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PanelSidebar As Panel
    Friend WithEvents btnDetailTransaksi As Button
    Friend WithEvents btnDataPeminjam As Button
    Friend WithEvents btnDataBuku As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents lblLibrarySystem As Label
    Friend WithEvents lblJudulPeminjam As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents dgvDataPeminjam As DataGridView
    Friend WithEvents NamaPeminjam As DataGridViewTextBoxColumn
    Friend WithEvents NoTelepon As DataGridViewTextBoxColumn
    Friend WithEvents Alamat As DataGridViewTextBoxColumn
    Friend WithEvents JenisKelamin As DataGridViewTextBoxColumn
    Friend WithEvents ProgramStudi As DataGridViewTextBoxColumn
    Friend WithEvents Aksi As DataGridViewTextBoxColumn
End Class
