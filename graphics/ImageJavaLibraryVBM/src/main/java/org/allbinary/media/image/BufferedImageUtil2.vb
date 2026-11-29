' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class BufferedImageUtil2
        Public f_imageUtil As ImageUtil
        Public Shared f_instance As BufferedImageUtil2

        Shared Sub New()
            BufferedImageUtil2.f_instance = New BufferedImageUtil2()
        End Sub

        Public Sub New()
            Me.jfields_BufferedImageUtil2()
        End Sub

        Private Sub jfields_BufferedImageUtil2()
            Me.f_imageUtil = ImageUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As BufferedImageUtil2
        Return BufferedImageUtil2.f_instance
        End Function
    

        Public Overridable Overloads Function createSpriteImage(ByVal bufferedImageArray As BufferedImage()) As BufferedImage
        Dim columns As Integer = bufferedImageArray.Length
        Dim max As Integer = columns
        Dim rows As Integer = 0
        If bufferedImageArray.Length < columns Then
            columns = bufferedImageArray.Length
        End If
        rows = (bufferedImageArray.Length \ columns)
        If (bufferedImageArray.Length Mod columns) <> 0 Then
            rows += 1
        End If
        Dim bufferedImage As BufferedImage = Me.f_imageUtil.create(bufferedImageArray(0).getWidth(Nothing) * columns, bufferedImageArray(0).getHeight(Nothing) * rows)
        Dim g As Graphics2D = bufferedImage.createGraphics()
        Dim columnIndex As Integer = 0
        Dim rowIndex As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index < bufferedImageArray.Length
            If ((index \ max) <> 0) AndAlso ((index Mod max) = 0) Then
                rowIndex += 1
                columnIndex = 0
            End If
            g.drawImage(bufferedImageArray(index), bufferedImageArray(index).getWidth(Nothing) * columnIndex, bufferedImageArray(index).getHeight(Nothing) * rowIndex, bufferedImageArray(index).getWidth(Nothing), bufferedImageArray(index).getHeight(Nothing), Nothing)
            columnIndex += 1
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        g.dispose()
        Return bufferedImage
        End Function
    End Class

End Namespace

