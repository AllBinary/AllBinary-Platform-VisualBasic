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

    Public Class AllBinaryHTMLImageRotationAnimation
        Inherits ImageBaseRotationAnimation
        Public f_imageRotationUtil As ImageRotationUtil
        Public f_imageModifierUtil As ImageModifierUtil
        Public f_originalImage As Image
        Public f_twoImages As Image()
        Public f_canvasSurfaceArray As Canvas()
        Public f_imageToShow As Image
        Public f_bufferedImageIndex As Integer
        Public f_alphaProcessor As AlphaBaseProcessor

        Private Sub jfields_AllBinaryHTMLImageRotationAnimation()
            Me.f_imageRotationUtil = ImageRotationUtil.getInstance()
            Me.f_imageModifierUtil = ImageModifierUtil.getInstanceOrCreate()
            Me.f_twoImages = New Image((2) - 1) {}
            Me.f_canvasSurfaceArray = New Canvas((2) - 1) {}
            Me.f_alphaProcessor = AlphaBaseProcessor.getInstance()
        End Sub
    

        Public Sub New(ByVal originalImage As Image, ByVal image_ As Image, ByVal angleInfo_ As AngleInfo, ByVal totalAngle As Short, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(image_, angleInfo_, totalAngle, animationBehavior_)
            Me.jfields_AllBinaryHTMLImageRotationAnimation()
        
        Me.f_originalImage = originalImage
        Me.f_imageToShow = image_
        Me.f_twoImages(0) = image_
        Me.f_twoImages(1) = ImageCopyUtil.getInstance().createImage(image_)
        Me.f_canvasSurfaceArray(0) = Me.getCanvasSurface(Me.f_twoImages(0))
        Me.f_canvasSurfaceArray(1) = Me.getCanvasSurface(Me.f_twoImages(1))
        End Sub
    

        Public Overridable Overloads Function getCanvasSurface(ByVal image_ As Image) As Canvas
        Dim htmlImage As PlaynMutableImage = CType(image_, PlaynMutableImage)
        Dim canvasImage As ImageImpl = CType(htmlImage.getImage(), ImageImpl)
        Dim playN As PlayN = PlayN.getInstance()
        Dim htmlGraphics As HtmlGraphics = CType(playN.graphics(), HtmlGraphics)
        Dim canvas_ As Canvas = htmlGraphics.[get](CType(canvasImage, HtmlImage))
        canvas_.translate(Me.f_originalImage.getWidth() \ 2, Me.f_originalImage.getHeight() \ 2)
        Return canvas_
        End Function
    

        Public Overloads Overrides Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        Dim changed As Boolean = False
        If (Me.getBasicColorP() Is Nothing) OrElse (Me.getBasicColorP().intValue() <> basicColor_.intValue()) Then
            changed = True
        End If
        MyBase.setBasicColorP(basicColor_)
        If changed Then
            Me.updateImage()
        End If
        End Sub
    

        Public Overloads Overrides Sub setAlpha(ByVal alpha As Integer)
        Dim changed As Boolean = False
        If Me.f_alphaP <> alpha Then
            changed = True
        End If
        MyBase.setAlpha(alpha)
        If changed Then
            Me.f_alphaProcessor = AlphaProcessor.getInstance()
            Me.updateImage()
        End If
        End Sub
    

        Public Overloads Overrides Sub nextRotation()
        MyBase.nextRotation()
        Me.updateImage()
        End Sub
    

        Public Overloads Overrides Sub previousRotation()
        MyBase.previousRotation()
        Me.updateImage()
        End Sub
    

        Public Overloads Sub updateImage()
        Dim canvasSurface As Canvas = Me.f_canvasSurfaceArray(Me.f_bufferedImageIndex)
        canvasSurface.save()
        Me.f_imageRotationUtil.rotateImageCanvasSurfaceClear(Me.f_originalImage, Me.f_twoImages(Me.f_bufferedImageIndex), canvasSurface, CInt(Me.f_angleInfo.getAngle()) + 90)
        Me.f_alphaProcessor.setAlpha(Me.f_imageModifierUtil, Me.f_originalImage, Me.f_twoImages(Me.f_bufferedImageIndex), Me.f_alphaP)
        Me.f_imageRotationUtil.drawImage(Me.f_originalImage, Me.f_imageToShow, canvasSurface)
        canvasSurface.restore()
        Me.swap()
        End Sub
    

        Public Overloads Overrides Sub setFrame(ByVal index As Integer)
        MyBase.setFrame(index)
        Me.updateImage()
        End Sub
    

        Public Overridable Overloads Sub swap()
        Me.f_imageToShow = Me.f_twoImages(Me.f_bufferedImageIndex)
        If Me.f_bufferedImageIndex = 0 Then
            Me.f_bufferedImageIndex = 1
        Else
            Me.f_bufferedImageIndex = 0
        End If
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        graphics_.drawImage(Me.f_imageToShow, x, y, Me.f_anchor)
        End Sub
    End Class

End Namespace

