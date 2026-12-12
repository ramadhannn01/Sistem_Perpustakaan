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
        PanelSidebar = New Panel()
        lblLibrarySystem = New Label()
        btnDashboard = New Button()
        btnDataBuku = New Button()
        btnDataPeminjam = New Button()
        btnDetailTransaksi = New Button()
        PanelUtama = New Panel()
        lblJudulDashboard = New Label()
        PanelTotalBuku = New Panel()
        lblTotalBuku = New Label()
        lblAngkaBuku = New Label()
        PanelTotalPeminjam = New Panel()
        lblAngkaPeminjam = New Label()
        lblTotalPeminjam = New Label()
        PanelTotalTransaksi = New Panel()
        lblAngkaTransaksi = New Label()
        lblTotalTransaksi = New Label()
        lblAktivitasTerbaru = New Label()
        dgvAktivitas = New DataGridView()
        PanelSidebar.SuspendLayout()
        PanelUtama.SuspendLayout()
        PanelTotalBuku.SuspendLayout()
        PanelTotalPeminjam.SuspendLayout()
        PanelTotalTransaksi.SuspendLayout()
        CType(dgvAktivitas, ComponentModel.ISupportInitialize).BeginInit()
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
        PanelSidebar.TabIndex = 0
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
        ' btnDashboard
        ' 
        btnDashboard.BackColor = Color.FromArgb(CByte(243), CByte(198), CByte(216))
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
        ' PanelUtama
        ' 
        PanelUtama.Controls.Add(dgvAktivitas)
        PanelUtama.Controls.Add(lblAktivitasTerbaru)
        PanelUtama.Controls.Add(PanelTotalTransaksi)
        PanelUtama.Controls.Add(PanelTotalPeminjam)
        PanelUtama.Controls.Add(PanelTotalBuku)
        PanelUtama.Controls.Add(lblJudulDashboard)
        PanelUtama.Dock = DockStyle.Fill
        PanelUtama.Location = New Point(250, 0)
        PanelUtama.Name = "PanelUtama"
        PanelUtama.Size = New Size(928, 644)
        PanelUtama.TabIndex = 5
        ' 
        ' lblJudulDashboard
        ' 
        lblJudulDashboard.AutoSize = True
        lblJudulDashboard.Font = New Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulDashboard.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblJudulDashboard.Location = New Point(29, 40)
        lblJudulDashboard.Name = "lblJudulDashboard"
        lblJudulDashboard.Size = New Size(229, 54)
        lblJudulDashboard.TabIndex = 0
        lblJudulDashboard.Text = "Dashboard"
        ' 
        ' PanelTotalBuku
        ' 
        PanelTotalBuku.BackColor = Color.FromArgb(CByte(230), CByte(237), CByte(245))
        PanelTotalBuku.Controls.Add(lblAngkaBuku)
        PanelTotalBuku.Controls.Add(lblTotalBuku)
        PanelTotalBuku.Location = New Point(39, 135)
        PanelTotalBuku.Name = "PanelTotalBuku"
        PanelTotalBuku.Size = New Size(250, 130)
        PanelTotalBuku.TabIndex = 1
        ' 
        ' lblTotalBuku
        ' 
        lblTotalBuku.AutoSize = True
        lblTotalBuku.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotalBuku.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblTotalBuku.Location = New Point(61, 16)
        lblTotalBuku.Name = "lblTotalBuku"
        lblTotalBuku.Size = New Size(135, 32)
        lblTotalBuku.TabIndex = 0
        lblTotalBuku.Text = "Total buku"
        ' 
        ' lblAngkaBuku
        ' 
        lblAngkaBuku.AutoSize = True
        lblAngkaBuku.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAngkaBuku.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblAngkaBuku.Location = New Point(100, 48)
        lblAngkaBuku.Name = "lblAngkaBuku"
        lblAngkaBuku.Size = New Size(56, 65)
        lblAngkaBuku.TabIndex = 1
        lblAngkaBuku.Text = "0"
        ' 
        ' PanelTotalPeminjam
        ' 
        PanelTotalPeminjam.BackColor = Color.FromArgb(CByte(243), CByte(198), CByte(216))
        PanelTotalPeminjam.Controls.Add(lblAngkaPeminjam)
        PanelTotalPeminjam.Controls.Add(lblTotalPeminjam)
        PanelTotalPeminjam.Location = New Point(358, 135)
        PanelTotalPeminjam.Name = "PanelTotalPeminjam"
        PanelTotalPeminjam.Size = New Size(250, 130)
        PanelTotalPeminjam.TabIndex = 2
        ' 
        ' lblAngkaPeminjam
        ' 
        lblAngkaPeminjam.AutoSize = True
        lblAngkaPeminjam.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAngkaPeminjam.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblAngkaPeminjam.Location = New Point(100, 48)
        lblAngkaPeminjam.Name = "lblAngkaPeminjam"
        lblAngkaPeminjam.Size = New Size(56, 65)
        lblAngkaPeminjam.TabIndex = 1
        lblAngkaPeminjam.Text = "0"
        ' 
        ' lblTotalPeminjam
        ' 
        lblTotalPeminjam.AutoSize = True
        lblTotalPeminjam.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotalPeminjam.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblTotalPeminjam.Location = New Point(36, 16)
        lblTotalPeminjam.Name = "lblTotalPeminjam"
        lblTotalPeminjam.Size = New Size(190, 32)
        lblTotalPeminjam.TabIndex = 0
        lblTotalPeminjam.Text = "Total Peminjam"
        ' 
        ' PanelTotalTransaksi
        ' 
        PanelTotalTransaksi.BackColor = Color.FromArgb(CByte(230), CByte(237), CByte(245))
        PanelTotalTransaksi.Controls.Add(lblAngkaTransaksi)
        PanelTotalTransaksi.Controls.Add(lblTotalTransaksi)
        PanelTotalTransaksi.Location = New Point(655, 135)
        PanelTotalTransaksi.Name = "PanelTotalTransaksi"
        PanelTotalTransaksi.Size = New Size(250, 130)
        PanelTotalTransaksi.TabIndex = 2
        ' 
        ' lblAngkaTransaksi
        ' 
        lblAngkaTransaksi.AutoSize = True
        lblAngkaTransaksi.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAngkaTransaksi.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblAngkaTransaksi.Location = New Point(100, 48)
        lblAngkaTransaksi.Name = "lblAngkaTransaksi"
        lblAngkaTransaksi.Size = New Size(56, 65)
        lblAngkaTransaksi.TabIndex = 1
        lblAngkaTransaksi.Text = "0"
        ' 
        ' lblTotalTransaksi
        ' 
        lblTotalTransaksi.AutoSize = True
        lblTotalTransaksi.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotalTransaksi.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblTotalTransaksi.Location = New Point(35, 16)
        lblTotalTransaksi.Name = "lblTotalTransaksi"
        lblTotalTransaksi.Size = New Size(182, 32)
        lblTotalTransaksi.TabIndex = 0
        lblTotalTransaksi.Text = "Total Transaksi"
        ' 
        ' lblAktivitasTerbaru
        ' 
        lblAktivitasTerbaru.AutoSize = True
        lblAktivitasTerbaru.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAktivitasTerbaru.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblAktivitasTerbaru.Location = New Point(39, 306)
        lblAktivitasTerbaru.Name = "lblAktivitasTerbaru"
        lblAktivitasTerbaru.Size = New Size(240, 38)
        lblAktivitasTerbaru.TabIndex = 2
        lblAktivitasTerbaru.Text = "Aktivitas Terbaru"
        ' 
        ' dgvAktivitas
        ' 
        dgvAktivitas.AllowUserToAddRows = False
        dgvAktivitas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvAktivitas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvAktivitas.Location = New Point(39, 376)
        dgvAktivitas.Name = "dgvAktivitas"
        dgvAktivitas.ReadOnly = True
        dgvAktivitas.RowHeadersWidth = 62
        dgvAktivitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAktivitas.Size = New Size(850, 250)
        dgvAktivitas.TabIndex = 3
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(249), CByte(251))
        ClientSize = New Size(1178, 644)
        Controls.Add(PanelUtama)
        Controls.Add(PanelSidebar)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Dashboard - Library System"
        PanelSidebar.ResumeLayout(False)
        PanelSidebar.PerformLayout()
        PanelUtama.ResumeLayout(False)
        PanelUtama.PerformLayout()
        PanelTotalBuku.ResumeLayout(False)
        PanelTotalBuku.PerformLayout()
        PanelTotalPeminjam.ResumeLayout(False)
        PanelTotalPeminjam.PerformLayout()
        PanelTotalTransaksi.ResumeLayout(False)
        PanelTotalTransaksi.PerformLayout()
        CType(dgvAktivitas, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PanelSidebar As Panel
    Friend WithEvents lblLibrarySystem As Label
    Friend WithEvents btnDataPeminjam As Button
    Friend WithEvents btnDataBuku As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnDetailTransaksi As Button
    Friend WithEvents PanelUtama As Panel
    Friend WithEvents PanelTotalBuku As Panel
    Friend WithEvents lblTotalBuku As Label
    Friend WithEvents lblJudulDashboard As Label
    Friend WithEvents PanelTotalPeminjam As Panel
    Friend WithEvents lblAngkaPeminjam As Label
    Friend WithEvents lblTotalPeminjam As Label
    Friend WithEvents lblAngkaBuku As Label
    Friend WithEvents PanelTotalTransaksi As Panel
    Friend WithEvents lblAngkaTransaksi As Label
    Friend WithEvents lblTotalTransaksi As Label
    Friend WithEvents dgvAktivitas As DataGridView
    Friend WithEvents lblAktivitasTerbaru As Label

End Class
