Imports System.Drawing.Drawing2D
Imports System.Windows.Forms.VisualStyles
Imports StaxRip.UI

Public Class CheckBoxRendererEx

    Public Shared Sub DrawCheckBox(g As Graphics, glyphLocation As Point, state As CheckBoxState)
        DrawCheckBox(g, New Rectangle(glyphLocation, GetGlyphSize(g, state)), state)
    End Sub

    Public Shared Sub DrawCheckBox(g As Graphics, rect As Rectangle, state As CheckBoxState)
        If ThemeManager.CurrentTheme.UsesSystemColors OrElse DesignHelp.IsDesignMode Then
            CheckBoxRenderer.DrawCheckBox(g, rect.Location, state)
            Return
        End If

        Dim oldSmoothing = g.SmoothingMode
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim theme = ThemeManager.CurrentTheme.General.Controls.CheckBox

        ' Determine the current interaction state
        Dim isChecked = state = CheckBoxState.CheckedNormal OrElse
                        state = CheckBoxState.CheckedHot OrElse
                        state = CheckBoxState.CheckedPressed OrElse
                        state = CheckBoxState.CheckedDisabled

        Dim isHot = state = CheckBoxState.CheckedHot OrElse state = CheckBoxState.UncheckedHot
        Dim isPressed = state = CheckBoxState.CheckedPressed OrElse state = CheckBoxState.UncheckedPressed
        Dim isDisabled = state = CheckBoxState.CheckedDisabled OrElse state = CheckBoxState.UncheckedDisabled

        ' Pick base colors from the active theme
        Dim backColor = If(isChecked, theme.BoxCheckedColor, theme.BoxColor)
        Dim borderColor = If(isChecked, theme.BorderCheckedColor, theme.BorderColor)
        Dim checkColor = theme.CheckmarkColor

        ' Adjust colors for interaction feedback (Disabled, Pressed, Hover)
        If isDisabled Then
            backColor = Color.FromArgb(110, backColor)
            borderColor = Color.FromArgb(110, borderColor)
            checkColor = Color.FromArgb(130, checkColor)
        ElseIf isPressed Then
            backColor = ControlPaint.Dark(backColor, 0.08F)
            borderColor = ControlPaint.Light(borderColor, 0.15F)
        ElseIf isHot Then
            backColor = ControlPaint.Light(backColor, 0.12F)
            borderColor = ControlPaint.Light(borderColor, 0.25F)
        End If

        ' Inset the bounds slightly so the border stroke is not clipped on the edges
        Dim boxRect = New RectangleF(rect.X + 0.5F, rect.Y + 0.5F, rect.Width - 1.0F, rect.Height - 1.0F)
        Dim cornerRadius = Math.Max(2.0F, rect.Width / 5.0F)

        ' 1. Draw the rounded background and border
        Using path = CreateRoundedRect(boxRect, cornerRadius)
            Using brush As New SolidBrush(backColor)
                g.FillPath(brush, path)
            End Using

            Using pen As New Pen(borderColor, 1.5F)
                g.DrawPath(pen, path)
            End Using
        End Using

        ' 2. Draw the checkmark as a single continuous path
        If isChecked Then
            Dim checkPoints As PointF() = {
                New PointF(rect.Left + rect.Width * 0.24F, rect.Top + rect.Height * 0.52F),
                New PointF(rect.Left + rect.Width * 0.43F, rect.Top + rect.Height * 0.72F),
                New PointF(rect.Left + rect.Width * 0.78F, rect.Top + rect.Height * 0.28F)
            }

            Dim strokeWidth = Math.Max(1.6F, rect.Width / 6.0F)

            Using pen As New Pen(checkColor, strokeWidth)
                pen.StartCap = LineCap.Round
                pen.EndCap = LineCap.Round
                pen.LineJoin = LineJoin.Round
                g.DrawLines(pen, checkPoints)
            End Using
        End If

        g.SmoothingMode = oldSmoothing
    End Sub

    Public Shared Function GetGlyphSize(g As Graphics, state As CheckBoxState) As Size
        Dim defaultSize = CheckBoxRenderer.GetGlyphSize(g, state)
        Return New Size(CInt(defaultSize.Width * s.UIScaleFactor), CInt(defaultSize.Height * s.UIScaleFactor))
    End Function

    Private Shared Function CreateRoundedRect(bounds As RectangleF, radius As Single) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim diameter = radius * 2.0F

        If diameter <= 0 Then
            path.AddRectangle(bounds)
            Return path
        End If

        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90)
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90)
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90)
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90)
        path.CloseFigure()

        Return path
    End Function

End Class
