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

    Public Class ImageSwtRotationUtil
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_imageUtil As ImageUtil
        Public f_gameFeatureFactory As GameFeatureFactory
        Public f_features As Features
        Public f_NO_COPY As String
        Public Shared f_instance As ImageSwtRotationUtil

        Shared Sub New()
            ImageSwtRotationUtil.f_instance = New ImageSwtRotationUtil()
        End Sub

        Private Sub jfields_ImageSwtRotationUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_imageUtil = ImageUtil.getInstance()
            Me.f_gameFeatureFactory = GameFeatureFactory.getInstance()
            Me.f_features = Features.getInstance()
            Me.f_NO_COPY = "SWT should not copy images after initial loading as the alpha is not honored"
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageSwtRotationUtil
        Return ImageSwtRotationUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ImageSwtRotationUtil()
        End Sub
    

        Public Overridable Overloads Function getRotatedImage(ByVal bufferedImage As Image, ByVal totalAngle As Integer) As Image
        If Not (Me.f_features.isFeature(Me.f_gameFeatureFactory.f_POST_IMAGE_LOADING_MODIFICATION)) Then
            Me.f_logUtil.putF(Me.f_NO_COPY, Me, Me.f_commonStrings.f_CONSTRUCTOR)
            Return bufferedImage
        End If
        Return bufferedImage
        End Function
    

        Public Overloads Function getRotatedImage2(ByVal bufferedImage As Image, ByVal newBufferedImage As Image, ByVal gc_ As GC, ByVal angle As Single) As Image
        If Not (Me.f_features.isFeature(Me.f_gameFeatureFactory.f_POST_IMAGE_LOADING_MODIFICATION)) Then
            Me.f_logUtil.putF(Me.f_NO_COPY, Me, Me.f_commonStrings.f_CONSTRUCTOR)
            Return bufferedImage
        End If
        Return bufferedImage
        End Function
    

        Public Overridable Overloads Function rotateImage(ByVal originalSwtImage As Image, ByVal newSwtImage As Image, ByVal gc_ As GC, ByVal totalAngle As Integer) As Image
        Return Me.getRotatedImage2(originalSwtImage, newSwtImage, gc_, totalAngle)
        End Function
    

        Public Overridable Overloads Function getRotatedImageSWT(ByVal bufferedImage As Image, ByVal newSwtImage As Image, ByVal gc_ As GC, ByVal totalAngle As Integer) As Image
        Return Me.getRotatedImage2(bufferedImage, newSwtImage, gc_, totalAngle)
        End Function
    

        Public Overridable Overloads Function getRotatedImages(ByVal bufferedImage As Image, ByVal numberOfFrames As Integer, ByVal totalAngle As Integer) As Image()
        Dim bufferedImageArray As Image() = New Image((numberOfFrames) - 1) {}
        Dim angle As Integer = 0
        Dim size As Integer = bufferedImageArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            angle = (totalAngle \ size) * index
            bufferedImageArray(index) = Me.getRotatedImage(bufferedImage, angle)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return bufferedImageArray
        End Function
    

        Public Overridable Overloads Function createSpriteImage(ByVal bufferedImageArray As Image()) As Image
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
        Dim firstBufferedImage As Image = bufferedImageArray(0)
        Dim imageData_ As ImageData = firstBufferedImage.getImageData()
        Dim bufferedImage As Image = Me.f_imageUtil.create(imageData_.f_width * columns, imageData_.f_height * rows)
        Dim gc_ As GC = New GC(bufferedImage)
        gc_.setAntialias(SWT.f_ON)
        gc_.setInterpolation(SWT.f_HIGH)
        Dim columnIndex As Integer = 0
        Dim rowIndex As Integer = 0
        Dim nextBufferedImage As Image = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            If ((index \ 9) <> 0) AndAlso ((index Mod 9) = 0) Then
                rowIndex += 1
                columnIndex = 0
            End If
            nextBufferedImage = bufferedImageArray(index)
            imageData_ = nextBufferedImage.getImageData()
            gc_.drawImage(bufferedImage, 0, 0, bufferedImage.getBounds().f_width, bufferedImage.getBounds().f_height, imageData_.f_width * columnIndex, imageData_.f_height * rowIndex, imageData_.f_width, imageData_.f_height)
            columnIndex += 1
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        gc_.dispose()
        Return bufferedImage
        End Function
    End Class

End Namespace

