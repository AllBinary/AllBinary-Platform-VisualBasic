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

    Public Class ImageScaleUtil
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_imageCopyUtil As ImageCopyUtil
        Public f_gameFeatureFactory As GameFeatureFactory
        Public f_features As Features
        Public f_NO_COPY As String
        Public Shared f_instance As ImageScaleUtil

        Shared Sub New()
            ImageScaleUtil.f_instance = New ImageScaleUtil()
        End Sub

        Private Sub jfields_ImageScaleUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_imageCopyUtil = ImageCopyUtil.getInstance()
            Me.f_gameFeatureFactory = GameFeatureFactory.getInstance()
            Me.f_features = Features.getInstance()
            Me.f_NO_COPY = "SWT should not copy images after initial loading as the alpha is not honored"
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageScaleUtil
        Return ImageScaleUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ImageScaleUtil()
        End Sub
    

        Public Overridable Overloads Function createImage2(ByVal imageCache_ As ImageCache, ByVal originalImage As Image, ByVal scaleNominatorX As Single, ByVal scaleDenominatorX As Single, ByVal scaleNominatorY As Single, ByVal scaleDenominatorY As Single, ByVal cached As Boolean) As Image
        Return Me.createImage3(imageCache_, originalImage, scaleNominatorX, scaleDenominatorX, scaleNominatorY, scaleDenominatorY, cached, True)
        End Function
    

        Public Overridable Overloads Function createImage3(ByVal imageCache_ As ImageCache, ByVal originalImage As Image, ByVal scaleNominatorX As Single, ByVal scaleDenominatorX As Single, ByVal scaleNominatorY As Single, ByVal scaleDenominatorY As Single, ByVal cached As Boolean, ByVal mutable As Boolean) As Image
        If Not (Me.f_features.isFeature(Me.f_gameFeatureFactory.f_POST_IMAGE_LOADING_MODIFICATION)) Then
            Me.f_logUtil.putF(Me.f_NO_COPY, Me, Me.f_commonStrings.f_CONSTRUCTOR)
            Return originalImage
        End If
        Dim width As Integer = originalImage.getWidth()
        Dim height As Integer = originalImage.getHeight()
        Dim scaleX As Single = scaleNominatorX / scaleDenominatorX
        Dim scaleY As Single = scaleNominatorY / scaleDenominatorY
        Dim scaledImage As Image = Me.f_imageCopyUtil.createImageWH(originalImage, JR.d2i((scaleX * width)), JR.d2i((scaleY * height)), mutable)
        Return scaledImage
        End Function
    

        Public Overridable Overloads Sub scale2(ByVal originalImage As Image, ByVal originalImageArray As Image(), ByVal ximageToShowArray As Image(), ByVal unused As Integer, ByVal scaleX As Single, ByVal scaleY As Single, ByVal maxScaleX As Single, ByVal maxScaleY As Single)
        Me.scale(originalImage, originalImageArray, ximageToShowArray, unused, scaleX, scaleY, maxScaleX, maxScaleY, True)
        End Sub
    

        Public Overridable Overloads Sub scale(ByVal originalImage As Image, ByVal originalImageArray As Image(), ByVal ximageToShowArray As Image(), ByVal unused As Integer, ByVal scaleX As Single, ByVal scaleY As Single, ByVal maxScaleX As Single, ByVal maxScaleY As Single, ByVal mutable As Boolean)
        Dim width As Integer = originalImage.getWidth()
        Dim height As Integer = originalImage.getHeight()
        Dim scaledImage As Image = Me.f_imageCopyUtil.createImageWH(originalImage, JR.d2i((scaleX * width)), JR.d2i((scaleY * height)), mutable)
        originalImageArray(0) = scaledImage
        End Sub
    End Class

End Namespace

