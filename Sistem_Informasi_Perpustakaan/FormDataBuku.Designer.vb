<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDataBuku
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
        btnTransaksi = New Button()
        btnPeminjam = New Button()
        btnDataBuku = New Button()
        btnDashboard = New Button()
        lblJudul = New Label()
        Panel1 = New Panel()
        PanelSidebar.SuspendLayout()
        SuspendLayout()
        ' 
        ' PanelSidebar
        ' 
        PanelSidebar.BackColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        PanelSidebar.Controls.Add(btnTransaksi)
        PanelSidebar.Controls.Add(btnPeminjam)
        PanelSidebar.Controls.Add(btnDataBuku)
        PanelSidebar.Controls.Add(btnDashboard)
        PanelSidebar.Controls.Add(lblJudul)
        PanelSidebar.Dock = DockStyle.Left
        PanelSidebar.Location = New Point(0, 0)
        PanelSidebar.Name = "PanelSidebar"
        PanelSidebar.Size = New Size(240, 644)
        PanelSidebar.TabIndex = 15
        ' 
        ' btnTransaksi
        ' 
        btnTransaksi.BackColor = Color.White
        btnTransaksi.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnTransaksi.Location = New Point(21, 518)
        btnTransaksi.Name = "btnTransaksi"
        btnTransaksi.Size = New Size(200, 45)
        btnTransaksi.TabIndex = 1
        btnTransaksi.Text = "Detail Transaksi"
        btnTransaksi.UseVisualStyleBackColor = False
        ' 
        ' btnPeminjam
        ' 
        btnPeminjam.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnPeminjam.Location = New Point(21, 426)
        btnPeminjam.Name = "btnPeminjam"
        btnPeminjam.Size = New Size(200, 45)
        btnPeminjam.TabIndex = 1
        btnPeminjam.Text = "Data Peminjam"
        btnPeminjam.UseVisualStyleBackColor = True
        ' 
        ' btnDataBuku
        ' 
        btnDataBuku.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnDataBuku.Location = New Point(21, 339)
        btnDataBuku.Name = "btnDataBuku"
        btnDataBuku.Size = New Size(200, 45)
        btnDataBuku.TabIndex = 1
        btnDataBuku.Text = "Data Buku"
        btnDataBuku.UseVisualStyleBackColor = True
        ' 
        ' btnDashboard
        ' 
        btnDashboard.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnDashboard.Location = New Point(21, 245)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(200, 45)
        btnDashboard.TabIndex = 1
        btnDashboard.Text = "Dashboard"
        btnDashboard.UseVisualStyleBackColor = True
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudul.ForeColor = Color.White
        lblJudul.Location = New Point(0, 103)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(246, 38)
        lblJudul.TabIndex = 0
        lblJudul.Text = "LIBRARY SYSTEM"
        ' 
        ' Panel1
        ' 
        Panel1.Location = New Point(252, 87)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(300, 150)
        Panel1.TabIndex = 2
        ' 
        ' FormDataBuku
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(249), CByte(251))
        ClientSize = New Size(1178, 644)
        Controls.Add(Panel1)
        Controls.Add(PanelSidebar)
        Name = "FormDataBuku"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Data Buku"
        PanelSidebar.ResumeLayout(False)
        PanelSidebar.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents PanelSidebar As Panel
    Friend WithEvents btnTransaksi As Button
    Friend WithEvents btnPeminjam As Button
    Friend WithEvents btnDataBuku As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents lblJudul As Label
    Friend WithEvents Panel1 As Panel
End Class
