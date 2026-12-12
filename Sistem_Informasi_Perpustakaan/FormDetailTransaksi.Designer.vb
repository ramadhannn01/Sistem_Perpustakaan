<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDetailTransaksi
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
        lblJudulTransaksi = New Label()
        lblIDPeminjaman = New Label()
        txtIDPeminjaman = New TextBox()
        lblNamaPeminjam = New Label()
        cmbNamaPeminjam = New ComboBox()
        lblPilihBuku = New Label()
        cmbPilihBuku = New ComboBox()
        lblTanggalPeminjam = New Label()
        dtpTanggalPeminjaman = New DateTimePicker()
        lblTanggalPengembalian = New Label()
        dtpTanggalPengembalian = New DateTimePicker()
        btnSimpanPeminjaman = New Button()
        btnReset = New Button()
        dgvDetailTransaksi = New DataGridView()
        IDPeminjaman = New DataGridViewTextBoxColumn()
        NamaPeminjaman = New DataGridViewTextBoxColumn()
        JudulBuku = New DataGridViewTextBoxColumn()
        TanggalPinjam = New DataGridViewTextBoxColumn()
        TanggalKembali = New DataGridViewTextBoxColumn()
        Status = New DataGridViewTextBoxColumn()
        PanelSidebar.SuspendLayout()
        CType(dgvDetailTransaksi, ComponentModel.ISupportInitialize).BeginInit()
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
        PanelSidebar.TabIndex = 3
        ' 
        ' btnDetailTransaksi
        ' 
        btnDetailTransaksi.BackColor = Color.FromArgb(CByte(243), CByte(198), CByte(216))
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
        btnDataPeminjam.BackColor = Color.White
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
        ' lblJudulTransaksi
        ' 
        lblJudulTransaksi.AutoSize = True
        lblJudulTransaksi.Font = New Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulTransaksi.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblJudulTransaksi.Location = New Point(280, 25)
        lblJudulTransaksi.Name = "lblJudulTransaksi"
        lblJudulTransaksi.Size = New Size(330, 54)
        lblJudulTransaksi.TabIndex = 4
        lblJudulTransaksi.Text = "Detail Transaksi "
        ' 
        ' lblIDPeminjaman
        ' 
        lblIDPeminjaman.AutoSize = True
        lblIDPeminjaman.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblIDPeminjaman.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblIDPeminjaman.Location = New Point(280, 103)
        lblIDPeminjaman.Name = "lblIDPeminjaman"
        lblIDPeminjaman.Size = New Size(188, 32)
        lblIDPeminjaman.TabIndex = 6
        lblIDPeminjaman.Text = "ID Peminjaman"
        ' 
        ' txtIDPeminjaman
        ' 
        txtIDPeminjaman.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtIDPeminjaman.Location = New Point(280, 138)
        txtIDPeminjaman.Name = "txtIDPeminjaman"
        txtIDPeminjaman.ReadOnly = True
        txtIDPeminjaman.Size = New Size(300, 34)
        txtIDPeminjaman.TabIndex = 7
        txtIDPeminjaman.Text = "Auto-generate..."
        ' 
        ' lblNamaPeminjam
        ' 
        lblNamaPeminjam.AutoSize = True
        lblNamaPeminjam.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNamaPeminjam.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblNamaPeminjam.Location = New Point(280, 191)
        lblNamaPeminjam.Name = "lblNamaPeminjam"
        lblNamaPeminjam.Size = New Size(201, 32)
        lblNamaPeminjam.TabIndex = 8
        lblNamaPeminjam.Text = "Nama Peminjam"
        ' 
        ' cmbNamaPeminjam
        ' 
        cmbNamaPeminjam.DropDownStyle = ComboBoxStyle.DropDownList
        cmbNamaPeminjam.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbNamaPeminjam.FormattingEnabled = True
        cmbNamaPeminjam.Location = New Point(280, 226)
        cmbNamaPeminjam.Name = "cmbNamaPeminjam"
        cmbNamaPeminjam.Size = New Size(300, 36)
        cmbNamaPeminjam.TabIndex = 9
        ' 
        ' lblPilihBuku
        ' 
        lblPilihBuku.AutoSize = True
        lblPilihBuku.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPilihBuku.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblPilihBuku.Location = New Point(280, 276)
        lblPilihBuku.Name = "lblPilihBuku"
        lblPilihBuku.Size = New Size(129, 32)
        lblPilihBuku.TabIndex = 10
        lblPilihBuku.Text = "Pilih Buku"
        ' 
        ' cmbPilihBuku
        ' 
        cmbPilihBuku.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPilihBuku.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbPilihBuku.FormattingEnabled = True
        cmbPilihBuku.Location = New Point(280, 311)
        cmbPilihBuku.Name = "cmbPilihBuku"
        cmbPilihBuku.Size = New Size(300, 36)
        cmbPilihBuku.TabIndex = 11
        ' 
        ' lblTanggalPeminjam
        ' 
        lblTanggalPeminjam.AutoSize = True
        lblTanggalPeminjam.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTanggalPeminjam.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblTanggalPeminjam.Location = New Point(280, 359)
        lblTanggalPeminjam.Name = "lblTanggalPeminjam"
        lblTanggalPeminjam.Size = New Size(224, 32)
        lblTanggalPeminjam.TabIndex = 12
        lblTanggalPeminjam.Text = "Tanggal Peminjam"
        ' 
        ' dtpTanggalPeminjaman
        ' 
        dtpTanggalPeminjaman.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpTanggalPeminjaman.Format = DateTimePickerFormat.Short
        dtpTanggalPeminjaman.Location = New Point(280, 404)
        dtpTanggalPeminjaman.Name = "dtpTanggalPeminjaman"
        dtpTanggalPeminjaman.Size = New Size(300, 34)
        dtpTanggalPeminjaman.TabIndex = 13
        ' 
        ' lblTanggalPengembalian
        ' 
        lblTanggalPengembalian.AutoSize = True
        lblTanggalPengembalian.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTanggalPengembalian.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblTanggalPengembalian.Location = New Point(280, 455)
        lblTanggalPengembalian.Name = "lblTanggalPengembalian"
        lblTanggalPengembalian.Size = New Size(273, 32)
        lblTanggalPengembalian.TabIndex = 14
        lblTanggalPengembalian.Text = "Tanggal Pengembalian"
        ' 
        ' dtpTanggalPengembalian
        ' 
        dtpTanggalPengembalian.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpTanggalPengembalian.Format = DateTimePickerFormat.Short
        dtpTanggalPengembalian.Location = New Point(280, 499)
        dtpTanggalPengembalian.Name = "dtpTanggalPengembalian"
        dtpTanggalPengembalian.Size = New Size(300, 34)
        dtpTanggalPengembalian.TabIndex = 15
        ' 
        ' btnSimpanPeminjaman
        ' 
        btnSimpanPeminjaman.FlatStyle = FlatStyle.Flat
        btnSimpanPeminjaman.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSimpanPeminjaman.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnSimpanPeminjaman.Location = New Point(280, 563)
        btnSimpanPeminjaman.Name = "btnSimpanPeminjaman"
        btnSimpanPeminjaman.Size = New Size(242, 45)
        btnSimpanPeminjaman.TabIndex = 16
        btnSimpanPeminjaman.Text = "Simpan Peminjaman"
        btnSimpanPeminjaman.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.BackColor = Color.FromArgb(CByte(243), CByte(198), CByte(216))
        btnReset.FlatStyle = FlatStyle.Flat
        btnReset.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnReset.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnReset.Location = New Point(553, 563)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(180, 45)
        btnReset.TabIndex = 17
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = False
        ' 
        ' dgvDetailTransaksi
        ' 
        dgvDetailTransaksi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvDetailTransaksi.ColumnHeadersHeight = 40
        dgvDetailTransaksi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvDetailTransaksi.Columns.AddRange(New DataGridViewColumn() {IDPeminjaman, NamaPeminjaman, JudulBuku, TanggalPinjam, TanggalKembali, Status})
        dgvDetailTransaksi.Location = New Point(616, 83)
        dgvDetailTransaksi.Name = "dgvDetailTransaksi"
        dgvDetailTransaksi.RowHeadersWidth = 62
        dgvDetailTransaksi.Size = New Size(550, 450)
        dgvDetailTransaksi.TabIndex = 18
        ' 
        ' IDPeminjaman
        ' 
        IDPeminjaman.HeaderText = "ID Peminjaman"
        IDPeminjaman.MinimumWidth = 8
        IDPeminjaman.Name = "IDPeminjaman"
        IDPeminjaman.ReadOnly = True
        ' 
        ' NamaPeminjaman
        ' 
        NamaPeminjaman.HeaderText = "Nama Peminjaman"
        NamaPeminjaman.MinimumWidth = 8
        NamaPeminjaman.Name = "NamaPeminjaman"
        NamaPeminjaman.ReadOnly = True
        ' 
        ' JudulBuku
        ' 
        JudulBuku.HeaderText = "Judul Buku"
        JudulBuku.MinimumWidth = 8
        JudulBuku.Name = "JudulBuku"
        JudulBuku.ReadOnly = True
        ' 
        ' TanggalPinjam
        ' 
        TanggalPinjam.HeaderText = "Tanggal Peminjaman"
        TanggalPinjam.MinimumWidth = 8
        TanggalPinjam.Name = "TanggalPinjam"
        TanggalPinjam.ReadOnly = True
        ' 
        ' TanggalKembali
        ' 
        TanggalKembali.HeaderText = "Tanggal Pengembalian"
        TanggalKembali.MinimumWidth = 8
        TanggalKembali.Name = "TanggalKembali"
        TanggalKembali.ReadOnly = True
        ' 
        ' Status
        ' 
        Status.HeaderText = "Status"
        Status.MinimumWidth = 8
        Status.Name = "Status"
        Status.ReadOnly = True
        ' 
        ' FormDetailTransaksi
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1178, 644)
        Controls.Add(dgvDetailTransaksi)
        Controls.Add(btnReset)
        Controls.Add(btnSimpanPeminjaman)
        Controls.Add(dtpTanggalPengembalian)
        Controls.Add(lblTanggalPengembalian)
        Controls.Add(dtpTanggalPeminjaman)
        Controls.Add(lblTanggalPeminjam)
        Controls.Add(cmbPilihBuku)
        Controls.Add(lblPilihBuku)
        Controls.Add(cmbNamaPeminjam)
        Controls.Add(lblNamaPeminjam)
        Controls.Add(txtIDPeminjaman)
        Controls.Add(lblIDPeminjaman)
        Controls.Add(lblJudulTransaksi)
        Controls.Add(PanelSidebar)
        Name = "FormDetailTransaksi"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Detail Transaksi"
        PanelSidebar.ResumeLayout(False)
        PanelSidebar.PerformLayout()
        CType(dgvDetailTransaksi, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PanelSidebar As Panel
    Friend WithEvents btnDetailTransaksi As Button
    Friend WithEvents btnDataPeminjam As Button
    Friend WithEvents btnDataBuku As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents lblLibrarySystem As Label
    Friend WithEvents lblJudulTransaksi As Label
    Friend WithEvents lblInfoPeminjaman As Label
    Friend WithEvents lblIDPeminjaman As Label
    Friend WithEvents txtIDPeminjaman As TextBox
    Friend WithEvents lblNamaPeminjam As Label
    Friend WithEvents cmbNamaPeminjam As ComboBox
    Friend WithEvents lblPilihBuku As Label
    Friend WithEvents cmbPilihBuku As ComboBox
    Friend WithEvents lblTanggalPeminjam As Label
    Friend WithEvents dtpTanggalPeminjaman As DateTimePicker
    Friend WithEvents lblTanggalPengembalian As Label
    Friend WithEvents dtpTanggalPengembalian As DateTimePicker
    Friend WithEvents btnSimpanPeminjaman As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents dgvDetailTransaksi As DataGridView
    Friend WithEvents IDPeminjaman As DataGridViewTextBoxColumn
    Friend WithEvents NamaPeminjaman As DataGridViewTextBoxColumn
    Friend WithEvents JudulBuku As DataGridViewTextBoxColumn
    Friend WithEvents TanggalPinjam As DataGridViewTextBoxColumn
    Friend WithEvents TanggalKembali As DataGridViewTextBoxColumn
    Friend WithEvents Status As DataGridViewTextBoxColumn
End Class
