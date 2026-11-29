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

    Public Class MirrorImageUtil
        Public f_logUtil As LogUtil
        Public f_imageUtil As ImageUtil
        Public Shared f_instance As MirrorImageUtil

        Shared Sub New()
            MirrorImageUtil.f_instance = New MirrorImageUtil()
        End Sub

        Private Sub jfields_MirrorImageUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_imageUtil = ImageUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As MirrorImageUtil
        Return MirrorImageUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_MirrorImageUtil()
        End Sub
    

        Public Overridable Overloads Function getImage(ByVal bufferedImage As BufferedImage, ByVal verticle As Boolean, ByVal horizontal As Boolean) As BufferedImage
        Me.f_logUtil.putF("Starting", Me, "getImage")
        Dim newBufferedImage As BufferedImage = Me.f_imageUtil.create(bufferedImage.getWidth(Nothing), bufferedImage.getHeight(Nothing))
        Dim g As Graphics2D = newBufferedImage.createGraphics()
        If verticle Then
            Dim tx As AffineTransform = AffineTransform.getScaleInstance(1, -1)
            tx.translate(0, -(bufferedImage.getHeight(Nothing)))
            Dim op As AffineTransformOp = New AffineTransformOp(tx, AffineTransformOp.f_TYPE_NEAREST_NEIGHBOR)
            bufferedImage = op.filter(bufferedImage, Nothing)
        End If
        If horizontal Then
            Dim tx As AffineTransform = AffineTransform.getScaleInstance(-1, 1)
            tx.translate(-(bufferedImage.getWidth(Nothing)), 0)
            Dim op As AffineTransformOp = New AffineTransformOp(tx, AffineTransformOp.f_TYPE_NEAREST_NEIGHBOR)
            bufferedImage = op.filter(bufferedImage, Nothing)
        End If
        g.drawImage(bufferedImage, 0, 0, bufferedImage.getWidth(Nothing), bufferedImage.getHeight(Nothing), Nothing)
        g.dispose()
        Return newBufferedImage
        End Function
    

        Public Overridable Overloads Function getImages(ByVal bufferedImage As BufferedImage, ByVal verticle As Boolean, ByVal horizontal As Boolean) As BufferedImage()
        Dim width As Integer = bufferedImage.getWidth()
        Dim height As Integer = bufferedImage.getHeight()
        Dim cellHeight As Integer = height
        Dim cellWidth As Integer = height
        Dim numberOfFramesPerOrientation As Integer = width \ cellWidth
        Dim numberOfFrames As Integer = numberOfFramesPerOrientation
        If verticle Then
        numberOfFrames = numberOfFrames * 2
        End If
        If horizontal Then
        numberOfFrames = numberOfFrames * 2
        End If
        Me.f_logUtil.putF("numberOfFramesPerOrientation: " & JR.str(numberOfFramesPerOrientation) & " numberOfFrames: " & JR.str(numberOfFrames), Me, "getImages")
        Dim bufferedImageArray As BufferedImage() = New BufferedImage((numberOfFrames) - 1) {}
        Dim y As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index < numberOfFramesPerOrientation
            Dim x As Integer = index * cellWidth
            bufferedImageArray(index) = bufferedImage.getSubimage(x, y, cellWidth, cellHeight)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        If True Then
        Dim index As Integer = 0
        Do While index < numberOfFramesPerOrientation
            bufferedImageArray(index + numberOfFramesPerOrientation) = Me.getImage(bufferedImageArray(index), verticle, horizontal)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return bufferedImageArray
        End Function
    End Class

End Namespace

