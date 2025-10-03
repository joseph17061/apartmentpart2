Imports System.Drawing.Drawing2D
Public Class FormDashboard
    Private Sub MakeRounded(panel As Panel)
        Dim gp As New GraphicsPath()
        gp.AddArc(0, 0, 20, 20, 180, 90)
        gp.AddArc(panel.Width - 20, 0, 20, 20, 270, 90)
        gp.AddArc(panel.Width - 20, panel.Height - 20, 20, 20, 0, 90)
        gp.AddArc(0, panel.Height - 20, 20, 20, 90, 90)
        gp.CloseAllFigures()
        panel.Region = New Region(gp)
    End Sub
    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class