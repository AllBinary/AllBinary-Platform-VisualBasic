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

    Public Class AllBinaryJ2SEImageRotationAnimation
        Inherits ImageBaseRotationAnimation
        Public f_imageRotationUtil As ImageRotationUtil
        Public f_imageModifierUtil As ImageModifierUtil
        Public f_realOriginalImage As Image
        Public f_originalImageArray As Image()
        Public f_twoImages As Image()
        Public f_imageToShow As Image
        Public f_bufferedImageIndex As Integer
        Public f_lastScaleX As Single
        Public f_lastScaleY As Single
        Public f_scaleX As Single
        Public f_scaleY As Single
        Public f_maxScaleX As Single
        Public f_maxScaleY As Single
        Public f_alphaProcessor As ModifierBaseProcessor
        Public f_setColorProcessor As ModifierBaseProcessor
        Public f_changeColorProcessor As ModifierBaseProcessor
        Public f_scaleProcessor As ScaleBaseProcessor

        Private Sub jfields_AllBinaryJ2SEImageRotationAnimation()
            Me.f_imageRotationUtil = ImageRotationUtil.getInstance()
            Me.f_imageModifierUtil = ImageModifierUtil.getInstanceOrCreate()
            Me.f_originalImageArray = New Image((1) - 1) {}
            Me.f_twoImages = New Image((2) - 1) {}
            Me.f_lastScaleX = 1.0F
            Me.f_lastScaleY = 1.0F
            Me.f_scaleX = 1.0F
            Me.f_scaleY = 1.0F
            Me.f_alphaProcessor = ModifierBaseProcessor.getInstance()
            Me.f_setColorProcessor = ModifierBaseProcessor.getInstance()
            Me.f_changeColorProcessor = ModifierBaseProcessor.getInstance()
            Me.f_scaleProcessor = ScaleProcessor.getInstance()
        End Sub
    

        Public Sub New(ByVal originalImage As Image, ByVal image_ As Image, ByVal angleInfo_ As AngleInfo, ByVal totalAngle As Short, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(image_, angleInfo_, totalAngle, animationBehavior_)
            Me.jfields_AllBinaryJ2SEImageRotationAnimation()
        
        Me.f_realOriginalImage = originalImage
        Me.f_originalImageArray(0) = originalImage
        Me.f_imageToShow = image_
        Me.f_twoImages(0) = image_
        Me.f_twoImages(1) = ImageCopyUtil.getInstance().createImageForRotation(image_)
        End Sub
    

        Public Overloads Overrides Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        Dim changed As Boolean = False
        If (Me.getBasicColorP() Is Nothing) OrElse (Me.getBasicColorP().intValue() <> basicColor_.intValue()) Then
            changed = True
        End If
        MyBase.setBasicColorP(basicColor_)
        If changed Then
            Me.f_setColorProcessor = SetColorProcessor.getInstance()
            Me.updateImage()
        End If
        End Sub
    

        Public Overloads Overrides Sub changeBasicColor(ByVal basicColor_ As BasicColor)
        Dim changed As Boolean = False
        If (Me.getChangeBasicColor() Is Nothing) OrElse (Me.getChangeBasicColor().intValue() <> basicColor_.intValue()) Then
            changed = True
        End If
        MyBase.changeBasicColor(basicColor_)
        If changed Then
            Me.f_changeColorProcessor = ChangeColorProcessor.getInstance()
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
    

        Public Overloads Overrides Sub setScale(ByVal scaleX As Single, ByVal scaleY As Single)
        Me.f_scaleX = scaleX
        Me.f_scaleY = scaleY
        If (Me.f_scaleX <> Me.f_lastScaleX) OrElse (Me.f_scaleY <> Me.f_lastScaleY) Then
            Me.f_scaleProcessor.update(Me.f_realOriginalImage, Me.f_originalImageArray, Me.f_twoImages, Me.f_bufferedImageIndex, Me.f_scaleX, Me.f_scaleY, Me.f_maxScaleX, Me.f_maxScaleY)
            Me.updateImage()
        End If
        Me.f_lastScaleX = Me.f_scaleX
        Me.f_lastScaleY = Me.f_scaleY
        End Sub
    

        Public Overloads Overrides Sub setMaxScale(ByVal maxScaleX As Single, ByVal maxScaleY As Single)
        Me.f_maxScaleX = maxScaleX
        Me.f_maxScaleY = maxScaleY
        Me.f_scaleProcessor.update(Me.f_realOriginalImage, Me.f_originalImageArray, Me.f_twoImages, Me.f_bufferedImageIndex, Me.f_scaleX, Me.f_scaleY, Me.f_maxScaleX, Me.f_maxScaleY)
        Me.updateImage()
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
        Me.f_imageRotationUtil.rotateImage(Me.f_originalImageArray(0), Me.f_twoImages(Me.f_bufferedImageIndex), CInt(Me.f_angleInfo.getAngle()) + 90)
        Me.f_alphaProcessor.updateAlpha(Me.f_imageModifierUtil, NullImage.f_NULL_IMAGE, Me.f_twoImages(Me.f_bufferedImageIndex), 0, Me.f_alphaP)
        Me.f_setColorProcessor.updateColor(Me.f_imageModifierUtil, NullImage.f_NULL_IMAGE, Me.f_twoImages(Me.f_bufferedImageIndex), 0, Me.f_basicColor)
        Me.f_changeColorProcessor.updateColor(Me.f_imageModifierUtil, NullImage.f_NULL_IMAGE, Me.f_twoImages(Me.f_bufferedImageIndex), 0, Me.f_changeBasicColorP)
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
    

        Public Overloads Overrides Sub close()
        MyBase.close()
        Dim disposalUtil_ As DisposalUtil = DisposalUtil.getInstance()
        Dim size2 As Integer = Me.f_twoImages.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size2
            disposalUtil_.disposeImage(Me.f_twoImages(index))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim size As Integer = Me.f_originalImageArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            disposalUtil_.disposeImage(Me.f_originalImageArray(index))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        disposalUtil_.disposeImage(Me.f_realOriginalImage)
        disposalUtil_.disposeImage(Me.f_imageToShow)
        End Sub
    

        Public Overloads Overrides Sub finalize()
        MyBase.finalize()
        Dim disposalUtil_ As DisposalUtil = DisposalUtil.getInstance()
        Dim size2 As Integer = Me.f_twoImages.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size2
            disposalUtil_.disposeImage(Me.f_twoImages(index))
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Dim size As Integer = Me.f_originalImageArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            disposalUtil_.disposeImage(Me.f_originalImageArray(index))
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        disposalUtil_.disposeImage(Me.f_realOriginalImage)
        disposalUtil_.disposeImage(Me.f_imageToShow)
        End Sub
    End Class

End Namespace

