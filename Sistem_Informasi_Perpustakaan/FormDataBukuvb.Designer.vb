<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDataBukuvb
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
        lblJudulDataBuku = New Label()
        btnTambahBuku = New Button()
        dgvDataBuku = New DataGridView()
        KodeBuku = New DataGridViewTextBoxColumn()
        JudulBuku = New DataGridViewTextBoxColumn()
        Penulis = New DataGridViewTextBoxColumn()
        Penerbit = New DataGridViewTextBoxColumn()
        TahunTerbit = New DataGridViewTextBoxColumn()
        Stok = New DataGridViewTextBoxColumn()
        Aksi = New DataGridViewTextBoxColumn()
        PanelSidebar.SuspendLayout()
        CType(dgvDataBuku, ComponentModel.ISupportInitialize).BeginInit()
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
        PanelSidebar.TabIndex = 1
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
        btnDataBuku.BackColor = Color.FromArgb(CByte(243), CByte(198), CByte(216))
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
        ' lblJudulDataBuku
        ' 
        lblJudulDataBuku.AutoSize = True
        lblJudulDataBuku.Font = New Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulDataBuku.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblJudulDataBuku.Location = New Point(280, 36)
        lblJudulDataBuku.Name = "lblJudulDataBuku"
        lblJudulDataBuku.Size = New Size(220, 54)
        lblJudulDataBuku.TabIndex = 2
        lblJudulDataBuku.Text = "Data Buku"
        ' 
        ' btnTambahBuku
        ' 
        btnTambahBuku.BackColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnTambahBuku.FlatStyle = FlatStyle.Flat
        btnTambahBuku.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTambahBuku.ForeColor = Color.White
        btnTambahBuku.Location = New Point(952, 85)
        btnTambahBuku.Name = "btnTambahBuku"
        btnTambahBuku.Size = New Size(198, 40)
        btnTambahBuku.TabIndex = 3
        btnTambahBuku.Text = "+ Tambah Buku"
        btnTambahBuku.UseVisualStyleBackColor = False
        ' 
        ' dgvDataBuku
        ' 
        dgvDataBuku.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvDataBuku.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvDataBuku.ColumnHeadersHeight = 40
        dgvDataBuku.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvDataBuku.Columns.AddRange(New DataGridViewColumn() {KodeBuku, JudulBuku, Penulis, Penerbit, TahunTerbit, Stok, Aksi})
        dgvDataBuku.Location = New Point(280, 152)
        dgvDataBuku.Name = "dgvDataBuku"
        dgvDataBuku.RowHeadersWidth = 62
        dgvDataBuku.Size = New Size(880, 480)
        dgvDataBuku.TabIndex = 4
        ' 
        ' KodeBuku
        ' 
        KodeBuku.HeaderText = "Kode Buku"
        KodeBuku.MinimumWidth = 8
        KodeBuku.Name = "KodeBuku"
        KodeBuku.ReadOnly = True
        ' 
        ' JudulBuku
        ' 
        JudulBuku.HeaderText = "Judul Buku"
        JudulBuku.MinimumWidth = 8
        JudulBuku.Name = "JudulBuku"
        JudulBuku.ReadOnly = True
        ' 
        ' Penulis
        ' 
        Penulis.HeaderText = "Penulis"
        Penulis.MinimumWidth = 8
        Penulis.Name = "Penulis"
        Penulis.ReadOnly = True
        ' 
        ' Penerbit
        ' 
        Penerbit.HeaderText = "Penerbit"
        Penerbit.MinimumWidth = 8
        Penerbit.Name = "Penerbit"
        Penerbit.ReadOnly = True
        ' 
        ' TahunTerbit
        ' 
        TahunTerbit.HeaderText = "Tahun "
        TahunTerbit.MinimumWidth = 8
        TahunTerbit.Name = "TahunTerbit"
        TahunTerbit.ReadOnly = True
        ' 
        ' Stok
        ' 
        Stok.HeaderText = "Stok"
        Stok.MinimumWidth = 8
        Stok.Name = "Stok"
        Stok.ReadOnly = True
        ' 
        ' Aksi
        ' 
        Aksi.HeaderText = "Aksi"
        Aksi.MinimumWidth = 8
        Aksi.Name = "Aksi"
        Aksi.ReadOnly = True
        ' 
        ' FormDataBukuvb
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1178, 644)
        Controls.Add(dgvDataBuku)
        Controls.Add(btnTambahBuku)
        Controls.Add(lblJudulDataBuku)
        Controls.Add(PanelSidebar)
        Name = "FormDataBukuvb"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form Data Buku"
        PanelSidebar.ResumeLayout(False)
        PanelSidebar.PerformLayout()
        CType(dgvDataBuku, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PanelSidebar As Panel
    Friend WithEvents btnDetailTransaksi As Button
    Friend WithEvents btnDataPeminjam As Button
    Friend WithEvents btnDataBuku As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents lblLibrarySystem As Label
    Friend WithEvents lblJudulDataBuku As Label
    Friend WithEvents btnTambahBuku As Button
    Friend WithEvents dgvDataBuku As DataGridView
    Friend WithEvents KodeBuku As DataGridViewTextBoxColumn
    Friend WithEvents JudulBuku As DataGridViewTextBoxColumn
    Friend WithEvents Penulis As DataGridViewTextBoxColumn
    Friend WithEvents Penerbit As DataGridViewTextBoxColumn
    Friend WithEvents TahunTerbit As DataGridViewTextBoxColumn
    Friend WithEvents Stok As DataGridViewTextBoxColumn
    Friend WithEvents Aksi As DataGridViewTextBoxColumn
End Class
