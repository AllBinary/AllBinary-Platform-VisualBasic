' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class ImageJ2SERotationUtil
        Public f_imageUtil As ImageUtil
        Public f_imageJ2SEUtil As ImageJ2SEUtil
        Public f_TWO_PIE As Double
        Public Shared f_instance As ImageJ2SERotationUtil

        Shared Sub New()
            ImageJ2SERotationUtil.f_instance = New ImageJ2SERotationUtil()
        End Sub

        Private Sub jfields_ImageJ2SERotationUtil()
            Me.f_imageUtil = ImageUtil.getInstance()
            Me.f_imageJ2SEUtil = ImageJ2SEUtil.getInstance()
            Me.f_TWO_PIE = 2 * JMath.f_PI
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageJ2SERotationUtil
        Return ImageJ2SERotationUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ImageJ2SERotationUtil()
        End Sub
    

        Public Overridable Overloads Function getRotatedImage(ByVal bufferedImage As Image, ByVal totalAngle As Integer) As BufferedImage
        Return Me.getRotatedImageRadians(bufferedImage, (Me.f_TWO_PIE * totalAngle) / 360)
        End Function
    

        Public Overridable Overloads Function getRotatedImageRadians(ByVal bufferedImage As Image, ByVal radians As Double) As BufferedImage
        Dim newBufferedImage As BufferedImage = Me.f_imageUtil.create(bufferedImage.getWidth(Nothing), bufferedImage.getHeight(Nothing))
        Return Me.drawRotatedImageRadians(bufferedImage, newBufferedImage, newBufferedImage.createGraphics(), radians)
        End Function
    

        Public Overloads Function drawRotatedImageRadians(ByVal bufferedImage As Image, ByVal newBufferedImage As BufferedImage, ByVal g As Graphics2D, ByVal radians As Double) As BufferedImage
        g.rotate(radians, newBufferedImage.getWidth(Nothing) \ 2, newBufferedImage.getHeight(Nothing) \ 2)
        g.drawImage(bufferedImage, 0, 0, bufferedImage.getWidth(Nothing), bufferedImage.getHeight(Nothing), Nothing)
        g.dispose()
        Return newBufferedImage
        End Function
    

        Public Overridable Overloads Function rotateImage(ByVal bufferedImage As Image, ByVal newBufferedImage As BufferedImage, ByVal totalAngle As Integer) As BufferedImage
        Dim g As Graphics2D = newBufferedImage.createGraphics()
        g.setBackground(Me.f_imageJ2SEUtil.f_TRANSPARENT_COLOR)
        g.clearRect(0, 0, newBufferedImage.getWidth(), newBufferedImage.getHeight())
        Return Me.drawRotatedImageRadians(bufferedImage, newBufferedImage, g, (Me.f_TWO_PIE * totalAngle) / 360)
        End Function
    

        Public Overridable Overloads Function createRotatedImage(ByVal bufferedImage As Image, ByVal newBufferedImage As BufferedImage, ByVal totalAngle As Integer) As BufferedImage
        Dim g As Graphics2D = newBufferedImage.createGraphics()
        Return Me.drawRotatedImageRadians(bufferedImage, newBufferedImage, g, (Me.f_TWO_PIE * totalAngle) / 360)
        End Function
    

        Public Overridable Overloads Function getRotatedImages(ByVal bufferedImage As Image, ByVal numberOfFrames As Integer, ByVal totalAngle As Integer) As BufferedImage()
        Dim bufferedImageArray As BufferedImage() = New BufferedImage((numberOfFrames) - 1) {}
        Dim arc As Double = ((Me.f_TWO_PIE) * totalAngle) / 360
        Dim size As Integer = bufferedImageArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim radians As Double = (arc / size) * index
            bufferedImageArray(index) = Me.getRotatedImageRadians(bufferedImage, radians)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return bufferedImageArray
        End Function
    

        Public Overridable Overloads Function createSpriteImage(ByVal bufferedImageArray As BufferedImage()) As BufferedImage
        Dim columns As Integer = 9
        Dim rows As Integer = 0
        Dim size As Integer = bufferedImageArray.Length
        If size < columns Then
            columns = size
        End If
        rows = (size \ columns)
        If (size Mod columns) <> 0 Then
            rows += 1
        End If
        Dim firstBufferedImage As BufferedImage = bufferedImageArray(0)
        Dim bufferedImage As BufferedImage = Me.f_imageUtil.create(firstBufferedImage.getWidth(Nothing) * columns, firstBufferedImage.getHeight(Nothing) * rows)
        Dim g As Graphics2D = bufferedImage.createGraphics()
        Dim columnIndex As Integer = 0
        Dim rowIndex As Integer = 0
        Dim nextBufferedImage As BufferedImage = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            If ((index \ 9) <> 0) AndAlso ((index Mod 9) = 0) Then
                rowIndex += 1
                columnIndex = 0
            End If
            nextBufferedImage = bufferedImageArray(index)
            g.drawImage(nextBufferedImage, nextBufferedImage.getWidth(Nothing) * columnIndex, nextBufferedImage.getHeight(Nothing) * rowIndex, nextBufferedImage.getWidth(Nothing), nextBufferedImage.getHeight(Nothing), Nothing)
            columnIndex += 1
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        g.dispose()
        Return bufferedImage
        End Function
    End Class

End Namespace

